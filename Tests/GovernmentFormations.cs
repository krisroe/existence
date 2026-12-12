using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Existence.Earth.Countries.Israel.Politics;
using ApportionmentProgram = CalculateParliamentaryApportionment.Program;

namespace Existence.Tests
{
    /// <summary>
    /// tests the government formation files in the CountryLikeThings folder
    /// </summary>
    [TestClass]
    public class GovernmentFormationTest
    {
        /// <summary>
        /// validates every <see cref="ApportionmentProgram.GovernmentFormationFileSuffix"/> file: each party's seats
        /// after the election match the election file it names (none for a party that didn't run on its own), its
        /// seats at formation are those plus its seat changes, its votes for, against, abstaining and absent add up to
        /// its seats at formation, no party is both InGovernment and ConfidenceAndSupply, a party with a SingleMember has
        /// 1 seat at formation, the parties' votes add up to the confidence vote's totals, which add up to the
        /// election's seats, and an Israeli PrimeMinister or SingleMember is an <see cref="IsraeliPoliticians"/> value
        /// </summary>
        [TestMethod]
        public void ValidateGovernmentFormations()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string[] files = Directory.GetFiles(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings"), "*" + ApportionmentProgram.GovernmentFormationFileSuffix, SearchOption.AllDirectories);
            Assert.IsTrue(files.Length > 0, "no government formation files found");
            foreach (string sFile in files)
            {
                string sName = Path.GetFileName(sFile);
                bool bIsrael = Path.GetFileName(Path.GetDirectoryName(sFile)) == "Israel";
                XElement root = XDocument.Load(sFile).Root!;
                XDocument election = XDocument.Load(Path.Combine(Path.GetDirectoryName(sFile)!, (string)root.Attribute("Election")!));
                XElement input = election.Root!.Element("Input")!;
                Dictionary<string, int> electionSeats = input.Element("Parties")!.Elements("Party").ToDictionary(p => (string)p.Attribute("Name")!, p => (int)p.Attribute("Seats")!);
                Dictionary<string, int> seatChanges = new Dictionary<string, int>();
                foreach (XElement change in root.Element("SeatChanges")?.Elements("SeatChange") ?? Enumerable.Empty<XElement>())
                {
                    int iSeats = (int)change.Attribute("Seats")!;
                    string sFrom = (string)change.Attribute("FromParty")!, sTo = (string)change.Attribute("ToParty")!;
                    seatChanges[sFrom] = seatChanges.GetValueOrDefault(sFrom) - iSeats;
                    seatChanges[sTo] = seatChanges.GetValueOrDefault(sTo) + iSeats;
                }

                List<XElement> parties = root.Element("Parties")!.Elements("Party").ToList();
                HashSet<string> names = new HashSet<string>();
                foreach (XElement party in parties)
                {
                    string sParty = (string)party.Attribute("Name")!;
                    Assert.IsTrue(names.Add(sParty), $"{sName}: {sParty} is listed twice");
                    int iAfterElection = (int)party.Attribute("SeatsAfterElection")!;
                    int iAtFormation = (int)party.Attribute("SeatsAtFormation")!;
                    Assert.AreEqual(electionSeats.GetValueOrDefault(sParty), iAfterElection, $"{sName}: {sParty}'s seats after the election don't match the election");
                    Assert.AreEqual(iAfterElection + seatChanges.GetValueOrDefault(sParty), iAtFormation, $"{sName}: {sParty}'s seats at formation aren't its seats after the election plus its seat changes");
                    Assert.AreEqual(iAtFormation, Votes(party).Sum(), $"{sName}: {sParty}'s votes for, against, abstaining and absent don't add up to its seats at formation");
                    Assert.IsTrue(iAtFormation > 0 || iAfterElection > 0, $"{sName}: {sParty} had no seats after the election or at formation");
                    Assert.IsFalse((bool?)party.Attribute("InGovernment") == true && (bool?)party.Attribute("ConfidenceAndSupply") == true, $"{sName}: {sParty} can't be both in the government and giving it confidence and supply from outside");
                    string? sSingleMember = (string?)party.Attribute("SingleMember");
                    if (sSingleMember != null)
                    {
                        Assert.AreEqual(1, iAtFormation, $"{sName}: {sParty} has a SingleMember but not 1 seat at formation");
                        if (bIsrael) Assert.IsTrue(IsIsraeliPolitician(sSingleMember), $"{sName}: {sParty}'s SingleMember {sSingleMember} isn't an {nameof(IsraeliPoliticians)} value");
                    }
                }
                foreach (KeyValuePair<string, int> kvp in electionSeats.Where(kvp => kvp.Value > 0))
                    Assert.IsTrue(names.Contains(kvp.Key), $"{sName}: {kvp.Key} won seats in the election but isn't listed");
                foreach (string sParty in seatChanges.Keys)
                    Assert.IsTrue(names.Contains(sParty), $"{sName}: {sParty} has seat changes but isn't listed");
                Assert.IsTrue(parties.Any(p => (bool?)p.Attribute("InGovernment") == true), $"{sName}: no party is in the government");
                string sPrimeMinister = (string)root.Attribute("PrimeMinister")!;
                if (bIsrael) Assert.IsTrue(IsIsraeliPolitician(sPrimeMinister), $"{sName}: PrimeMinister {sPrimeMinister} isn't an {nameof(IsraeliPoliticians)} value");

                int iNumberOfSeats = (int)input.Element("NumberOfSeats")!;
                Assert.AreEqual(iNumberOfSeats, parties.Sum(p => (int)p.Attribute("SeatsAfterElection")!), $"{sName}: the seats after the election don't add up to the election's seats");
                Assert.AreEqual(iNumberOfSeats, parties.Sum(p => (int)p.Attribute("SeatsAtFormation")!), $"{sName}: the seats at formation don't add up to the election's seats");
                int[] totals = Votes(root.Element("ConfidenceVote")!);
                Assert.AreEqual(iNumberOfSeats, totals.Sum(), $"{sName}: the confidence vote's totals don't add up to the election's seats");
                for (int i = 0; i < totals.Length; i++)
                    Assert.AreEqual(totals[i], parties.Sum(p => Votes(p)[i]), $"{sName}: the parties' {VoteAttributes[i]} don't add up to the confidence vote's");
            }
        }

        private static readonly string[] VoteAttributes = { "VotesFor", "VotesAgainst", "Abstained", "Absent" };

        private static bool IsIsraeliPolitician(string s) => Enum.IsDefined(typeof(IsraeliPoliticians), s);

        private static int[] Votes(XElement e) => VoteAttributes.Select(s => (int)e.Attribute(s)!).ToArray();
    }
}
