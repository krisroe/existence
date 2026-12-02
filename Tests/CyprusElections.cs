using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using static Existence.Tests.Fakeland;

namespace Existence.Tests
{
    /// <summary>
    /// tests CalculateParliamentaryApportionment with Hare (Cyprus), the way Cyprus elects its House of
    /// Representatives: a Hare quota in each constituency, then the unused votes pooled nationally for a second
    /// allocation, then a third for what's left
    /// </summary>
    [TestClass]
    public class CyprusElectionTest
    {
        private static FakeParty P(string sName, long lVotes) => new FakeParty(sName, lVotes);

        /// <summary>
        /// each party's seats in each constituency
        /// </summary>
        private static Dictionary<string, int> Seats(params (string Party, int Seats)[] seats) => seats.ToDictionary(s => s.Party, s => s.Seats);

        /// <summary>
        /// a made-up election worked out by hand, with Cyprus's thresholds:
        /// First allocation, every quota 1000: Capital (10 seats, 10,000 votes) gives Liberals 4, Conservatives 3 and
        /// Socialists 1, leaving 2 unfilled; the Coast (6 seats, 6,000 votes) gives Conservatives 2, Liberals 1 and
        /// Socialists 1, leaving 2; the Highlands (4 seats, 4,000 votes) give Regionalists 1, leaving 3.
        /// Second allocation, of the 7 unfilled: of the 20,000 votes, 3.6% is 720, so all but the Cheaters (200) take
        /// part, with unused votes of Conservatives 1500, Liberals 1300, Nationalists 1300, Socialists 900, Regionalists
        /// 900 and Pirates 900, 6800 in all, for a quota of 6800 / 7 = 971. Conservatives, Liberals and Nationalists get
        /// one each, leaving 529, 329 and 329.
        /// Third allocation, of the 4 left: 7.2% is 1440, which leaves out the Nationalists (1300) and the Pirates (900),
        /// even though the Pirates have as many unused votes as anyone, so the seats go to the Socialists (900), the
        /// Regionalists (900, a tie the Socialists win with more votes), the Conservatives (529) and the Liberals (329).
        /// Placing them: the Conservatives (most unused votes) take the Highlands (their most unused votes, 900), the
        /// Liberals (1300, a tie they win with more votes than the Nationalists) the Highlands too (700), and the
        /// Nationalists the Capital (700). Then the Socialists take the Capital (500), the Regionalists the last
        /// Highlands seat, and the Conservatives and Liberals, whose constituencies with more unused votes are full,
        /// the Coast
        /// </summary>
        private static FakeElection HandWorked() => new FakeElection
        {
            Method = FakeElection.HareCyprus,
            ElectoralThreshold = 3.6m,
            RemainingSeatsElectoralThreshold = 7.2m,
            Constituencies =
            {
                new FakeConstituency("Capital", 10, P(Liberals, 4300), P(Conservatives, 3100), P(Socialists, 1500), P(Nationalists, 700), P(Pirates, 400)),
                new FakeConstituency("Coast", 6, P(Conservatives, 2500), P(Liberals, 1300), P(Socialists, 1100), P(Nationalists, 600), P(Pirates, 300), P(Cheaters, 200)),
                new FakeConstituency("Highlands", 4, P(Regionalists, 1900), P(Conservatives, 900), P(Liberals, 700), P(Socialists, 300), P(Pirates, 200)),
            },
        };

        /// <summary>
        /// validates the hand-worked election: the seats in each constituency and nationally, the numbers along the way
        /// and the order the seats were placed in
        /// </summary>
        [TestMethod]
        public void ValidateHandWorkedElection()
        {
            FakeElectionResult r = HandWorked().Run();
            Assert.AreEqual(0, r.ExitCode, r.Error);
            CollectionAssert.AreEquivalent(Seats((Liberals, 4), (Conservatives, 3), (Socialists, 2), (Nationalists, 1), (Pirates, 0)), r.Seats("Capital"));
            CollectionAssert.AreEquivalent(Seats((Conservatives, 3), (Liberals, 2), (Socialists, 1), (Nationalists, 0), (Pirates, 0), (Cheaters, 0)), r.Seats("Coast"));
            CollectionAssert.AreEquivalent(Seats((Regionalists, 2), (Conservatives, 1), (Liberals, 1), (Socialists, 0), (Pirates, 0)), r.Seats("Highlands"));
            CollectionAssert.AreEquivalent(Seats((Conservatives, 7), (Liberals, 7), (Socialists, 3), (Regionalists, 2), (Nationalists, 1), (Pirates, 0), (Cheaters, 0)), r.NationalSeats());

            foreach (string sConstituency in new[] { "Capital", "Coast", "Highlands" })
                Assert.AreEqual(1000L, (long)r.ConstituencyOutput(sConstituency).Element("Quota")!, sConstituency);
            Assert.AreEqual(3, (int)r.ConstituencyOutput("Highlands").Element("UnfilledSeatsAfterFirstAllocation")!);
            Assert.AreEqual(700L, (long)r.Party("Highlands", Liberals).Attribute("FirstAllocationRemainder")!);
            Assert.AreEqual(7, (int)r.Output.Element("UnfilledSeatsAfterFirstAllocation")!);
            Assert.AreEqual(6800L, (long)r.Output.Element("SecondAllocationVotes")!);
            Assert.AreEqual(971L, (long)r.Output.Element("SecondAllocationQuota")!);
            Assert.AreEqual(4, (int)r.Output.Element("UnfilledSeatsAfterSecondAllocation")!);

            XElement pirates = r.NationalParty(Pirates);
            Assert.AreEqual(true, (bool?)pirates.Attribute("AboveThreshold"));
            Assert.AreEqual(true, (bool?)pirates.Attribute("InSecondAllocation"));
            Assert.AreEqual(900L, (long?)pirates.Attribute("SecondAllocationRemainder"), "as many unused votes as the Socialists, but below 7.2%");
            Assert.AreEqual(0, (int?)pirates.Attribute("ThirdAllocationSeats"));
            XElement cheaters = r.NationalParty(Cheaters);
            Assert.AreEqual(false, (bool?)cheaters.Attribute("AboveThreshold"));
            Assert.AreEqual(false, (bool?)cheaters.Attribute("InSecondAllocation"));
            Assert.IsNull(cheaters.Attribute("SecondAllocationSeats"));
            Assert.IsNull(r.Party("Coast", Cheaters).Attribute("SecondAllocationSeats"), "only parties in the second allocation get its seats");
            Assert.AreEqual(529L, (long?)r.NationalParty(Conservatives).Attribute("SecondAllocationRemainder"));

            string[] placed = r.Output.Element("PlacedSeats")!.Elements("PlacedSeat").Select(s => $"{(string)s.Attribute("Allocation")!} {(string)s.Attribute("PoliticalParty")!} {(string)s.Attribute("Constituency")!}").ToArray();
            CollectionAssert.AreEqual(new[]
            {
                $"Second {Conservatives} Highlands",
                $"Second {Liberals} Highlands",
                $"Second {Nationalists} Capital",
                $"Third {Socialists} Capital",
                $"Third {Regionalists} Highlands",
                $"Third {Conservatives} Coast",
                $"Third {Liberals} Coast",
            }, placed);
        }

        /// <summary>
        /// validates the first allocation example that Cyprus's press gives: 140,000 valid votes for 19 seats is a quota
        /// of 7,368, leaving out the fraction, and a list with 40,000 votes gets 5 seats with 3,160 votes unused. Without
        /// constituencies the second allocation's quota, 14,744 unused votes for 2 seats, is 7,372, more than any party
        /// has left, so the third allocation gives the 2 seats to the Liberals (5,528) and Nationalists (5,264)
        /// </summary>
        [TestMethod]
        public void ValidateQuotaExampleWithoutConstituencies()
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.HareCyprus,
                ElectoralThreshold = 3.6m,
                RemainingSeatsElectoralThreshold = 7.2m,
                Constituencies = { new FakeConstituency("Nicosia", 19, P(Conservatives, 40000), P(Liberals, 35000), P(Socialists, 30000), P(Nationalists, 20000), P(Pirates, 15000)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(0, r.ExitCode, r.Error);
            XElement conservatives = r.Party(null, Conservatives);
            Assert.AreEqual(5, (int)conservatives.Attribute("FirstAllocationSeats")!);
            Assert.AreEqual(3160L, (long)conservatives.Attribute("FirstAllocationRemainder")!);
            Assert.AreEqual(7368L, (long)r.Output.Element("Quota")!);
            Assert.AreEqual(7372L, (long)r.Output.Element("SecondAllocationQuota")!);
            Assert.IsNull(r.Output.Element("PlacedSeats"), "without constituencies there is nowhere else to place them");
            Dictionary<string, int> seats = new[] { Conservatives, Liberals, Socialists, Nationalists, Pirates }.ToDictionary(p => p, p => (int)r.Party(null, p).Attribute("Seats")!);
            CollectionAssert.AreEquivalent(Seats((Conservatives, 5), (Liberals, 5), (Socialists, 4), (Nationalists, 3), (Pirates, 2)), seats);
            Assert.AreEqual(1, (int)r.Party(null, Liberals).Attribute("ThirdAllocationSeats")!);
        }

        /// <summary>
        /// validates the law's rule for when fewer than two parties reach the electoral threshold: the two with the most
        /// votes take part in the second allocation, and one below the threshold can only win one seat in it. The
        /// Liberals' 2,700 unused votes are three of the second allocation's 900 quotas, but they only get one seat, and
        /// the other two go to the Conservatives, the only party above the threshold for the remaining seats, placed
        /// where the Capital's seats have run out
        /// </summary>
        [TestMethod]
        public void ValidateFewerThanTwoPartiesAboveThreshold()
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.HareCyprus,
                ElectoralThreshold = 50,
                Constituencies =
                {
                    new FakeConstituency("Capital", 3, P(Conservatives, 2000), P(Liberals, 900), P(Socialists, 100)),
                    new FakeConstituency("Coast", 3, P(Conservatives, 2000), P(Liberals, 900), P(Socialists, 100)),
                    new FakeConstituency("Highlands", 3, P(Conservatives, 2000), P(Liberals, 900), P(Socialists, 100)),
                },
            };
            FakeElectionResult r = e.Run();
            Assert.AreEqual(0, r.ExitCode, r.Error);
            XElement liberals = r.NationalParty(Liberals);
            Assert.AreEqual(false, (bool?)liberals.Attribute("AboveThreshold"));
            Assert.AreEqual(true, (bool?)liberals.Attribute("InSecondAllocation"));
            Assert.AreEqual(1, (int)liberals.Attribute("SecondAllocationSeats")!);
            Assert.AreEqual(false, (bool?)r.NationalParty(Socialists).Attribute("InSecondAllocation"));
            Assert.AreEqual(900L, (long)r.Output.Element("SecondAllocationQuota")!);
            Assert.AreEqual(2, (int)r.NationalParty(Conservatives).Attribute("ThirdAllocationSeats")!);
            CollectionAssert.AreEquivalent(Seats((Conservatives, 2), (Liberals, 1), (Socialists, 0)), r.Seats("Capital"));
            CollectionAssert.AreEquivalent(Seats((Conservatives, 3), (Liberals, 0), (Socialists, 0)), r.Seats("Coast"));
            CollectionAssert.AreEquivalent(Seats((Conservatives, 3), (Liberals, 0), (Socialists, 0)), r.Seats("Highlands"));
        }

        /// <summary>
        /// validates that an independent's votes count toward the quota and thresholds, that it wins at most one seat,
        /// however many quotas it has, and that it doesn't take part in the second allocation
        /// </summary>
        [TestMethod]
        public void ValidateIndependent()
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.HareCyprus,
                ElectoralThreshold = 3.6m,
                Constituencies = { new FakeConstituency("Capital", 5, P(Conservatives, 2300), P(Pacifists, 2100) with { Independent = true }, P(Liberals, 600)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(0, r.ExitCode, r.Error);
            Assert.AreEqual(1000L, (long)r.Output.Element("Quota")!);
            XElement pacifists = r.Party(null, Pacifists);
            Assert.AreEqual(1, (int)pacifists.Attribute("Seats")!);
            Assert.AreEqual(1100L, (long)pacifists.Attribute("FirstAllocationRemainder")!);
            Assert.IsNull(pacifists.Attribute("AboveThreshold"));
            Assert.AreEqual(false, (bool?)pacifists.Attribute("InSecondAllocation"));
            Assert.AreEqual(900L, (long)r.Output.Element("SecondAllocationVotes")!, "the independent's unused votes don't count");
            Assert.AreEqual(3, (int)r.Party(null, Conservatives).Attribute("Seats")!);
            Assert.AreEqual(1, (int)r.Party(null, Liberals).Attribute("Seats")!);
        }

        /// <summary>
        /// validates what the first allocation's quota divides. Dividing the valid votes, as the law does, the quota is
        /// 5,500 / 5 = 1,100 and the Pirates, below the 25% threshold, still win a seat with a whole quota. Dividing only
        /// the votes of parties above the threshold, the quota is 4,400 / 5 = 880, the Pirates win nothing, and the seat
        /// left after the second allocation (quota 880, more than either party's unused 540 and 340) goes to the
        /// Conservatives
        /// </summary>
        [TestMethod]
        [DataRow("ValidVotes", 1100L, 2, 2, 1)]
        [DataRow("PartyAboveThresholdVotes", 880L, 3, 2, 0)]
        public void ValidateFirstAllocationQuotaDivides(string sDivides, long lQuota, int iConservatives, int iLiberals, int iPirates)
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.HareCyprus,
                ElectoralThreshold = 25,
                Quota = (sDivides, true),
                Constituencies = { new FakeConstituency("Capital", 5, P(Conservatives, 2300), P(Liberals, 2100), P(Pirates, 1100)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(0, r.ExitCode, r.Error);
            Assert.AreEqual(lQuota, (long)r.Output.Element("Quota")!);
            Assert.AreEqual(false, (bool?)r.Party(null, Pirates).Attribute("AboveThreshold"));
            Dictionary<string, int> seats = new[] { Conservatives, Liberals, Pirates }.ToDictionary(p => p, p => (int)r.Party(null, p).Attribute("Seats")!);
            CollectionAssert.AreEquivalent(Seats((Conservatives, iConservatives), (Liberals, iLiberals), (Pirates, iPirates)), seats);
        }

        /// <summary>
        /// validates that seats left after the second allocation with no party above the threshold for them fail,
        /// leaving the file unchanged
        /// </summary>
        [TestMethod]
        public void ValidateNoPartyForRemainingSeatsIsRejected()
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.HareCyprus,
                ElectoralThreshold = 3.6m,
                RemainingSeatsElectoralThreshold = 40,
                Constituencies = { new FakeConstituency("Capital", 4, P(Conservatives, 1500), P(Liberals, 1500), P(Socialists, 1000)) },
            };
            FakeElectionResult r = FakeElection.Run(e.ToSingleDistrictXml());
            Assert.AreEqual(1, r.ExitCode);
            StringAssert.Contains(r.Error, "1 seats are left after the second allocation, but no party in it reached the 40% needed for them");
            Assert.IsNull(r.Document.Root!.Element("Output"));
        }

        /// <summary>
        /// validates that what isn't for Hare (Cyprus) is rejected, as are its own extras with other methods
        /// </summary>
        [TestMethod]
        [DataRow("FirstDivisor", "FirstDivisor isn't for Hare (Cyprus)")]
        [DataRow("SurplusVoteAgreements", "Constituency North: SurplusVoteAgreements isn't for Hare (Cyprus)")]
        [DataRow("MinorityListQuotientBonus", "Constituency North: MinorityListQuotientBonus isn't for Hare (Cyprus)")]
        [DataRow("MinorityList", "Constituency North: MinorityList isn't for Hare (Cyprus)")]
        [DataRow("ElectorateSeats", "Constituency North: ElectorateSeats isn't for Hare (Cyprus)")]
        [DataRow("WinnerTakeAll", "Constituency South: CalculationMethod isn't for Hare (Cyprus)")]
        [DataRow("RelevantBlankVotes", "Constituency North: for Hare (Cyprus) the electoral thresholds are percentages of the valid votes")]
        [DataRow("SingleSeat", "constituency South: a constituency needs at least 2 seats")]
        [DataRow("TwoLists", "Constituency North: Liberals has more than one list")]
        [DataRow("IndependentDisagrees", "some of Pirates's lists have Independent=\"true\" and some don't")]
        [DataRow("IndependentWithSainteLague", "Independent is only for D'Hondt and Hare (Cyprus)")]
        [DataRow("RemainingSeatsWithDHondt", "RemainingSeatsElectoralThreshold is only for Hare (Cyprus)")]
        [DataRow("QuotaNotRoundedDown", "the first allocation quota has to be rounded down")]
        [DataRow("NoQuota", "Input is missing the Quota element")]
        [DataRow("BadDivides", "Divides for Quota can only be PartyAboveThresholdVotes, ValidVotes, not \"Votes\"")]
        [DataRow("NoQuotaWithDHondt", "Input is missing the Quota element")]
        [DataRow("ConstituencyScope", "Scope for ElectoralThreshold can only be National for Hare (Cyprus)")]
        [DataRow("QuotaWithSainteLague", "Constituency North: Quota isn't for Sainte-Laguë, which gives no seats from whole quotas")]
        public void ValidateBadInputIsRejected(string sCase, string sExpectedError)
        {
            FakeElection e = new FakeElection
            {
                Method = sCase.EndsWith("WithDHondt") ? FakeElection.DHondt : sCase.EndsWith("WithSainteLague") ? FakeElection.SainteLague : FakeElection.HareCyprus,
                ElectoralThreshold = 3.6m,
                RemainingSeatsElectoralThreshold = sCase == "RemainingSeatsWithDHondt" ? 7.2m : null,
                ElectoralThresholdScope = sCase == "ConstituencyScope" ? "Constituency" : null,
                Quota = sCase switch
                {
                    "QuotaNotRoundedDown" => ("ValidVotes", false),
                    "QuotaWithSainteLague" => ("PartyAboveThresholdVotes", false),
                    _ => null,
                },
                Constituencies =
                {
                    new FakeConstituency("North", 5, P(Liberals, 500), P(Conservatives, 300), P(Socialists, 200) with { NationalParty = sCase == "TwoLists" ? Liberals : null }, P(Pirates, 100) with { Independent = sCase is "IndependentDisagrees" or "IndependentWithSainteLague" }),
                    new FakeConstituency("South", 4, P(Conservatives, 450), P(Socialists, 350), P(Pirates, 100)) { WinnerTakeAll = sCase == "WinnerTakeAll" },
                },
            };
            XDocument doc = e.ToXml();
            XElement input = doc.Root!.Element("Input")!;
            XElement north = input.Element("Constituencies")!.Elements("Constituency").First();
            XElement Party(string sName) => north.Element("Parties")!.Elements("Party").Single(p => (string)p.Attribute("Name")! == sName);
            switch (sCase)
            {
                case "FirstDivisor":
                    input.Add(new XElement("FirstDivisor", new XAttribute("Numerator", 7), new XAttribute("Denominator", 5)));
                    break;
                case "SurplusVoteAgreements":
                    north.Add(new XElement("SurplusVoteAgreements", new XElement("SurplusVoteAgreement", new XAttribute("Party1", Liberals), new XAttribute("Party2", Socialists))));
                    break;
                case "MinorityListQuotientBonus":
                    north.Add(new XElement("MinorityListQuotientBonus", 35));
                    break;
                case "MinorityList":
                    Party(Pirates).SetAttributeValue("MinorityList", true);
                    break;
                case "ElectorateSeats":
                    Party(Pirates).SetAttributeValue("ElectorateSeats", 1);
                    break;
                case "RelevantBlankVotes":
                    north.Element("NumberOfSeats")!.AddAfterSelf(new XElement("BlankVotes", new XAttribute("RelevantToCalculation", true), 10));
                    break;
                case "SingleSeat":
                    input.Element("Constituencies")!.Elements("Constituency").Last().Element("NumberOfSeats")!.Value = "1";
                    break;
                case "NoQuota":
                case "NoQuotaWithDHondt":
                    input.Element("Quota")!.Remove();
                    break;
                case "BadDivides":
                    input.Element("Quota")!.SetAttributeValue("Divides", "Votes");
                    break;
            }
            FakeElectionResult r = FakeElection.Run(doc);
            Assert.AreEqual(1, r.ExitCode, "the input should have been rejected");
            StringAssert.Contains(r.Error, sExpectedError);
            Assert.IsNull(r.Document.Root!.Element("Output"), "the file should be left unchanged");
        }

        /// <summary>
        /// validates that IncludePerformance times the whole Hare (Cyprus) calculation as Base, with a Performance element
        /// last in the national Output element, and changes nothing else, with and without constituencies
        /// </summary>
        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void ValidatePerformance(bool bConstituencies)
        {
            XDocument without = bConstituencies ? HandWorked().ToXml() : new FakeElection
            {
                Method = FakeElection.HareCyprus,
                ElectoralThreshold = 3.6m,
                RemainingSeatsElectoralThreshold = 7.2m,
                Constituencies = { new FakeConstituency("Nicosia", 19, P(Conservatives, 40000), P(Liberals, 35000), P(Socialists, 30000), P(Nationalists, 20000), P(Pirates, 15000)) },
            }.ToSingleDistrictXml();
            XDocument with = new XDocument(without);
            with.Root!.Element("Input")!.Element("Method")!.AddAfterSelf(new XElement("IncludePerformance",
                new XAttribute("StartupQuietPeriodTicks", 0), new XAttribute("UntimedRuns", 2), new XAttribute("PostUntimedRunsTicks", 0), new XAttribute("TimedRuns", 3)));
            FakeElectionResult r = FakeElection.Run(with);
            FakeElectionResult plain = FakeElection.Run(without);
            Assert.AreEqual(0, r.ExitCode, r.Error);
            Assert.AreEqual(0, plain.ExitCode, plain.Error);

            XElement performance = r.Output.Elements().Last();
            Assert.AreEqual("Performance", performance.Name.LocalName, "last in the Output element");
            Assert.AreEqual(2, (int)performance.Attribute("UntimedRuns")!);
            Assert.AreEqual(3, (int)performance.Attribute("TimedRuns")!);
            XElement algorithm = performance.Elements("Algorithm").Single();
            Assert.AreEqual("Base", (string)algorithm.Attribute("Name")!);
            Assert.IsTrue((double)algorithm.Attribute("MedianMilliseconds")! > 0);

            XDocument stripped = new XDocument(r.Document);
            stripped.Root!.Element("Input")!.Element("IncludePerformance")!.Remove();
            stripped.Root!.Element("Output")!.Element("Performance")!.Remove();
            Assert.AreEqual(plain.Document.ToString(), stripped.ToString());
        }

        /// <summary>
        /// validates that running on a file that already has results gives the same file, and that changing its method
        /// to D'Hondt replaces the Hare (Cyprus) results rather than leaving them alongside
        /// </summary>
        [TestMethod]
        public void ValidateRunningAgainGivesTheSameFile()
        {
            FakeElectionResult first = HandWorked().Run();
            Assert.AreEqual(0, first.ExitCode, first.Error);
            FakeElectionResult second = FakeElection.Run(first.Document);
            Assert.AreEqual(0, second.ExitCode, second.Error);
            Assert.AreEqual(first.Document.ToString(), second.Document.ToString());

            XDocument doc = new XDocument(first.Document);
            XElement input = doc.Root!.Element("Input")!;
            input.Element("Method")!.Value = FakeElection.DHondt;
            input.Element("RemainingSeatsElectoralThreshold")!.Remove();
            FakeElectionResult dHondt = FakeElection.Run(doc);
            Assert.AreEqual(0, dHondt.ExitCode, dHondt.Error);
            Assert.IsFalse(dHondt.Document.Descendants().Any(x => x.Attribute("FirstAllocationSeats") != null || x.Attribute("InSecondAllocation") != null));
            Assert.IsFalse(dHondt.Document.Descendants("NationalParty").Any(x => x.Attribute("AboveThreshold") != null));
        }

        /// <summary>
        /// validates the 2026 election to the House of Representatives in the CountryLikeThings folder against the official
        /// result in every constituency, including where the three third allocation seats were placed: the National
        /// Popular Front and the Democratic Party in Nicosia and the Democratic Rally in Limassol
        /// </summary>
        [TestMethod]
        public void ValidateCyprus2026()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            FakeElectionResult r = FakeElection.Run(XDocument.Load(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "CyprusSouthGreek", "2026-05-24.election.xml")));
            Assert.AreEqual(0, r.ExitCode, r.Error);

            const string DISY = "Democratic Rally", AKEL = "AKEL – Left – Social Alliance", ELAM = "National Popular Front", DIKO = "Democratic Party", ALMA = "ALMA – Citizens for Cyprus", Direct = "Direct Democracy Cyprus";
            string[] parties = { DISY, AKEL, ELAM, DIKO, ALMA, Direct };
            Dictionary<string, int[]> official = new Dictionary<string, int[]>
            {
                ["Nicosia"] = new[] { 5, 5, 3, 3, 2, 1 },
                ["Limassol"] = new[] { 4, 3, 2, 1, 1, 1 },
                ["Famagusta"] = new[] { 3, 3, 2, 1, 1, 1 },
                ["Larnaca"] = new[] { 2, 2, 1, 1, 0, 0 },
                ["Paphos"] = new[] { 2, 1, 0, 1, 0, 1 },
                ["Kyrenia"] = new[] { 1, 1, 0, 1, 0, 0 },
            };
            foreach ((string sConstituency, int[] seats) in official)
            {
                Dictionary<string, int> actual = r.Seats(sConstituency);
                for (int i = 0; i < parties.Length; i++) Assert.AreEqual(seats[i], actual[parties[i]], $"{sConstituency}, {parties[i]}");
                Assert.AreEqual(seats.Sum(), actual.Values.Sum(), $"{sConstituency}: only the six parties win seats");
            }
            Assert.AreEqual(4203L, (long)r.Output.Element("SecondAllocationQuota")!);
            string[] third = r.Output.Element("PlacedSeats")!.Elements("PlacedSeat").Where(s => (string)s.Attribute("Allocation")! == "Third").Select(s => $"{(string)s.Attribute("PoliticalParty")!} {(string)s.Attribute("Constituency")!}").ToArray();
            CollectionAssert.AreEqual(new[] { $"{ELAM} Nicosia", $"{DIKO} Nicosia", $"{DISY} Limassol" }, third);
        }
    }
}
