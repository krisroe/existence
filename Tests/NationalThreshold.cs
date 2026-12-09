using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using static Existence.Tests.Fakeland;

namespace Existence.Tests
{
    /// <summary>
    /// tests the D'Hondt options Northern Cyprus needs: an electoral threshold applied nationally, one a party has to
    /// exceed, and independents who can win at most one seat
    /// </summary>
    [TestClass]
    public class NationalThresholdTest
    {
        private static FakeParty P(string sName, long lVotes) => new FakeParty(sName, lVotes);

        /// <summary>
        /// validates where a 10% threshold is applied. In the Highlands the Regionalists have 25% of the votes, so they
        /// pass a threshold applied there and win a seat, but nationally they have 250 of 3,000 votes, 8.3%, so they fail
        /// a threshold applied nationally and their seat goes to the Liberals. The Pirates, with 9% everywhere, fail
        /// either way
        /// </summary>
        [TestMethod]
        [DataRow("Constituency", 3, 1, 1)]
        [DataRow("National", 3, 2, 0)]
        public void ValidateThresholdScope(string sScope, int iConservatives, int iLiberals, int iRegionalists)
        {
            FakeElection e = new FakeElection
            {
                ElectoralThreshold = 10,
                ElectoralThresholdScope = sScope,
                Constituencies =
                {
                    new FakeConstituency("Capital", 5, P(Liberals, 500), P(Conservatives, 410), P(Pirates, 90)),
                    new FakeConstituency("Coast", 5, P(Conservatives, 500), P(Liberals, 410), P(Pirates, 90)),
                    new FakeConstituency("Highlands", 5, P(Conservatives, 400), P(Liberals, 260), P(Regionalists, 250), P(Pirates, 90)),
                },
            };
            FakeElectionResult r = e.Run();
            Assert.AreEqual(0, r.ExitCode, r.Error);
            CollectionAssert.AreEquivalent(new Dictionary<string, int> { [Conservatives] = iConservatives, [Liberals] = iLiberals, [Regionalists] = iRegionalists, [Pirates] = 0 }, r.Seats("Highlands"));
            bool isNational = sScope == "National";
            Assert.AreEqual(!isNational, (bool?)r.Party("Highlands", Regionalists).Attribute("AboveThreshold"));
            Assert.AreEqual(isNational ? false : null, (bool?)r.NationalParty(Regionalists).Attribute("AboveThreshold"), "only a national threshold is on the national parties");
            Assert.AreEqual(isNational ? true : null, (bool?)r.NationalParty(Liberals).Attribute("AboveThreshold"));
        }

        /// <summary>
        /// validates that a party with exactly the threshold, the Pirates' 100 of 1,000 votes for 10%, passes when it
        /// needs at least the threshold and fails when it has to exceed it, as in Northern Cyprus. Failing, their seat
        /// goes to the Liberals
        /// </summary>
        [TestMethod]
        [DataRow(null, 5, 1)]
        [DataRow("AtLeast", 5, 1)]
        [DataRow("MoreThan", 6, 0)]
        public void ValidateThresholdComparison(string? sComparison, int iLiberals, int iPirates)
        {
            FakeElection e = new FakeElection
            {
                ElectoralThreshold = 10,
                ElectoralThresholdComparison = sComparison,
                Constituencies = { new FakeConstituency("Capital", 10, P(Liberals, 500), P(Conservatives, 400), P(Pirates, 100)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(0, r.ExitCode, r.Error);
            Assert.AreEqual(iPirates == 1, (bool?)r.Party(null, Pirates).Attribute("AboveThreshold"));
            Assert.AreEqual(iLiberals, (int)r.Party(null, Liberals).Attribute("Seats")!);
            Assert.AreEqual(4, (int)r.Party(null, Conservatives).Attribute("Seats")!);
            Assert.AreEqual(iPirates, (int)r.Party(null, Pirates).Attribute("Seats")!);
        }

        /// <summary>
        /// validates that an independent's votes are only divided by 1, so the Pacifists' 2,500 votes win them one seat
        /// rather than two, the second going to the Conservatives, and that the next seat can't go to them either.
        /// Running for a party, the Pacifists win two
        /// </summary>
        [TestMethod]
        [DataRow(true, 3, 1, 1)]
        [DataRow(false, 3, 2, 0)]
        public void ValidateIndependent(bool isIndependent, int iLiberals, int iPacifists, int iConservatives)
        {
            FakeElection e = new FakeElection
            {
                ElectoralThreshold = 5,
                Constituencies = { new FakeConstituency("Capital", 5, P(Liberals, 3000), P(Pacifists, 2500) with { Independent = isIndependent }, P(Conservatives, 1000)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(0, r.ExitCode, r.Error);
            Dictionary<string, int> seats = new[] { Liberals, Pacifists, Conservatives }.ToDictionary(p => p, p => (int)r.Party(null, p).Attribute("Seats")!);
            CollectionAssert.AreEquivalent(new Dictionary<string, int> { [Liberals] = iLiberals, [Pacifists] = iPacifists, [Conservatives] = iConservatives }, seats);
            Assert.AreEqual(isIndependent ? null : true, (bool?)r.Party(null, Pacifists).Attribute("AboveThreshold"));
            if (isIndependent)
            {
                Assert.AreEqual(1, (int)r.Party(null, Pacifists).Attribute("BaseSeats")!, "one whole quota of 1,300, and no more for an independent");
                Assert.AreEqual(Liberals, (string)r.Output.Element("NextOrderedSeat")!.Attribute("PoliticalParty")!);
            }
        }

        /// <summary>
        /// validates the 23 January 2022 election to Northern Cyprus's Assembly of the Republic in the CountryLikeThings folder
        /// against the official seats in every district, and each district's seats against the constituency allocation of
        /// 29 November 2021 it points to. The Communal Democracy Party's 4.4% is below the national 5%
        /// threshold, so it doesn't qualify anywhere
        /// </summary>
        [TestMethod]
        public void ValidateNorthernCyprus2022()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !System.IO.Directory.Exists(System.IO.Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = System.IO.Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sFolder = System.IO.Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "CyprusNorthTurkish");
            const string sAllocation = "2021-11-29-v1.constituencyallocation.xml";
            FakeElectionResult r = FakeElection.Run(XDocument.Load(System.IO.Path.Combine(sFolder, "2022-01-23.election.xml")), (sAllocation, XDocument.Load(System.IO.Path.Combine(sFolder, sAllocation))));
            Assert.AreEqual(0, r.ExitCode, r.Error);

            string[] parties = { "National Unity Party", "Republican Turkish Party", "Democratic Party", "People's Party", "Rebirth Party" };
            Dictionary<string, int[]> official = new Dictionary<string, int[]>
            {
                ["Lefkoşa"] = new[] { 7, 6, 1, 1, 1 },
                ["Gazimağusa"] = new[] { 6, 4, 1, 1, 1 },
                ["Girne"] = new[] { 5, 4, 1, 1, 0 },
                ["Güzelyurt"] = new[] { 2, 1, 0, 0, 0 },
                ["İskele"] = new[] { 3, 2, 0, 0, 0 },
                ["Lefke"] = new[] { 1, 1, 0, 0, 0 },
            };
            foreach ((string sDistrict, int[] seats) in official)
            {
                Dictionary<string, int> actual = r.Seats(sDistrict);
                for (int i = 0; i < parties.Length; i++) Assert.AreEqual(seats[i], actual.GetValueOrDefault(parties[i]), $"{sDistrict}, {parties[i]}");
                Assert.AreEqual(seats.Sum(), actual.Values.Sum(), $"{sDistrict}: only the five parties win seats");
            }
            Assert.AreEqual(false, (bool?)r.NationalParty("Communal Democracy Party").Attribute("AboveThreshold"));
            Assert.AreEqual(5113984L, (long)r.Output.Element("PartyVotes")!, "the six district reports' Geçerli Oy Toplamı added up");
            Assert.AreEqual(105412L, (long)r.Output.Element("ValidBallots")!, "the six district reports' valid ballots added up");
            Assert.AreEqual(11593L, (long)r.Output.Element("InvalidBallots")!, "the six district reports' invalid ballots added up");
        }

        /// <summary>
        /// validates that ValidBallots and InvalidBallots are only for information: with every method, the file comes out
        /// the same as without them apart from the elements themselves, which are left as they are, and they aren't in
        /// TotalVotes, which only comes from invalid and blank votes
        /// </summary>
        [TestMethod]
        [DataRow(FakeElection.DHondt)]
        [DataRow(FakeElection.SainteLague)]
        [DataRow(FakeElection.HareCyprus)]
        public void ValidateBallotsAreOnlyInformation(string sMethod)
        {
            FakeElection Make(bool withBallots) => new FakeElection
            {
                Method = sMethod,
                ElectoralThreshold = 5,
                Constituencies =
                {
                    new FakeConstituency("North", 5, P(Liberals, 500), P(Conservatives, 300), P(Socialists, 200))
                    {
                        ValidBallots = withBallots ? new FakeBallots(40, false) : null,
                        InvalidBallots = withBallots ? new FakeBallots(3, false) : null,
                    },
                    new FakeConstituency("South", 4, P(Conservatives, 450), P(Socialists, 350), P(Pirates, 100))
                    {
                        ValidBallots = withBallots ? new FakeBallots(30, false) : null,
                    },
                },
            };
            FakeElectionResult with = Make(true).Run();
            FakeElectionResult without = Make(false).Run();
            Assert.AreEqual(0, with.ExitCode, with.Error);
            Assert.AreEqual(0, without.ExitCode, without.Error);
            Assert.AreEqual(3L, (long)with.Constituency("North").Element("InvalidBallots")!, "left as it is");
            Assert.AreEqual(70L, (long)with.Output.Element("ValidBallots")!, "added up nationally");
            Assert.AreEqual(3L, (long)with.Output.Element("InvalidBallots")!, "added up over the constituencies that have it");
            Assert.AreEqual(false, (bool?)with.Output.Element("ValidBallots")!.Attribute("RelevantToCalculation"));
            Assert.AreEqual(false, (bool?)with.Output.Element("InvalidBallots")!.Attribute("RelevantToCalculation"));
            Assert.IsFalse(with.Document.Descendants("TotalVotes").Any(), "ballots aren't invalid or blank votes");
            XDocument stripped = new XDocument(with.Document);
            foreach (XElement next in stripped.Descendants().Where(x => x.Name == "ValidBallots" || x.Name == "InvalidBallots").ToList()) next.Remove();
            Assert.AreEqual(without.Document.ToString(), stripped.ToString());
        }

        /// <summary>
        /// validates that ballots that aren't only for information, or aren't where they belong, are rejected
        /// </summary>
        [TestMethod]
        [DataRow("Relevant", "Constituency North: ValidBallots is only for information, so RelevantToCalculation has to be false")]
        [DataRow("Negative", "Constituency North: InvalidBallots can't be negative, not -3")]
        [DataRow("NoRelevantToCalculation", "ValidBallots is missing the RelevantToCalculation attribute")]
        [DataRow("InInput", "with Constituencies, ValidBallots goes in each Constituency rather than in Input")]
        public void ValidateBadBallotsAreRejected(string sCase, string sExpectedError)
        {
            FakeElection e = new FakeElection
            {
                ElectoralThreshold = 5,
                Constituencies =
                {
                    new FakeConstituency("North", 5, P(Liberals, 500), P(Conservatives, 300))
                    {
                        ValidBallots = sCase == "Relevant" ? new FakeBallots(40, true) : null,
                        InvalidBallots = sCase == "Negative" ? new FakeBallots(-3, false) : null,
                    },
                    new FakeConstituency("South", 4, P(Conservatives, 450), P(Socialists, 350)),
                },
            };
            XDocument doc = e.ToXml();
            XElement input = doc.Root!.Element("Input")!;
            if (sCase == "NoRelevantToCalculation") input.Element("Constituencies")!.Element("Constituency")!.Element("NumberOfSeats")!.AddAfterSelf(new XElement("ValidBallots", 40));
            if (sCase == "InInput") input.Add(new XElement("ValidBallots", new XAttribute("RelevantToCalculation", false), 70));
            FakeElectionResult r = FakeElection.Run(doc);
            Assert.AreEqual(1, r.ExitCode, "the input should have been rejected");
            StringAssert.Contains(r.Error, sExpectedError);
            Assert.IsNull(r.Document.Root!.Element("Output"), "the file should be left unchanged");
        }

        /// <summary>
        /// validates that the new options are rejected where they don't apply
        /// </summary>
        [TestMethod]
        [DataRow("NationalWithSainteLague", "Scope=\"National\" for ElectoralThreshold is only for D'Hondt and Hare (Cyprus)")]
        [DataRow("MoreThanWithSainteLague", "Comparison=\"MoreThan\" for ElectoralThreshold is only for D'Hondt and Hare (Cyprus)")]
        [DataRow("BadScope", "Scope for ElectoralThreshold can only be Constituency, National, not \"Regional\"")]
        [DataRow("NationalWithRelevantVotes", "Constituency North: with Scope=\"National\" for ElectoralThreshold, RelevantToCalculation can't be true")]
        [DataRow("IndependentInAgreement", "Pirates + Liberals is a surplus vote agreement with an independent")]
        public void ValidateBadInputIsRejected(string sCase, string sExpectedError)
        {
            FakeElection e = new FakeElection
            {
                Method = sCase.EndsWith("WithSainteLague") ? FakeElection.SainteLague : FakeElection.DHondt,
                ElectoralThreshold = 3,
                ElectoralThresholdScope = sCase switch
                {
                    "NationalWithSainteLague" or "NationalWithRelevantVotes" => "National",
                    "BadScope" => "Regional",
                    _ => null,
                },
                ElectoralThresholdComparison = sCase == "MoreThanWithSainteLague" ? "MoreThan" : null,
                Constituencies =
                {
                    new FakeConstituency("North", 5, P(Liberals, 500), P(Conservatives, 300), P(Pirates, 200) with { Independent = sCase == "IndependentInAgreement" })
                    {
                        BlankVotes = sCase == "NationalWithRelevantVotes" ? new FakeBallots(10, true) : null,
                        SurplusVoteAgreements = sCase == "IndependentInAgreement" ? new List<(string, string)> { (Pirates, Liberals) } : new List<(string, string)>(),
                    },
                    new FakeConstituency("South", 4, P(Conservatives, 450), P(Socialists, 350)),
                },
            };
            FakeElectionResult r = e.Run();
            Assert.AreEqual(1, r.ExitCode, "the input should have been rejected");
            StringAssert.Contains(r.Error, sExpectedError);
            Assert.IsNull(r.Document.Root!.Element("Output"), "the file should be left unchanged");
        }
    }
}
