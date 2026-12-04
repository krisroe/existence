using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using static Existence.Tests.Fakeland;
using ApportionmentProgram = CalculateParliamentaryApportionment.Program;

namespace Existence.Tests
{
    /// <summary>
    /// tests constituency allocation files, which share out the seats among the constituencies by population, and
    /// elections that point to them
    /// </summary>
    [TestClass]
    public class ConstituencyAllocationTest
    {
        private const string AllocationDate = "2026-01-01";

        private static FakeParty P(string sName, long lVotes) => new FakeParty(sName, lVotes);

        /// <summary>
        /// a constituency allocation file by the Hare quota and largest remainders
        /// </summary>
        /// <param name="constituencies">each constituency's name, population and, if not null, official seats</param>
        private static XDocument Allocation(int iNumberOfSeats, params (string Name, long Population, int? OfficialSeats)[] constituencies)
        {
            return new XDocument(new XElement("ConstituencyAllocation", new XElement("Input",
                new XElement("Method", "Hare"),
                new XElement("NumberOfSeats", iNumberOfSeats),
                new XElement("Basis", new XAttribute("Meaning", "Population")),
                new XElement("Constituencies", constituencies.Select(c => new XElement("Constituency",
                    new XAttribute("Name", c.Name),
                    new XElement("Population", c.Population),
                    c.OfficialSeats == null ? null : new XElement("OfficialSeats", c.OfficialSeats)))))));
        }

        /// <summary>
        /// runs CalculateParliamentaryApportionment on a file
        /// </summary>
        private static (int ExitCode, string Error) Run(string sPath)
        {
            TextWriter original = Console.Error;
            StringWriter error = new StringWriter();
            try
            {
                Console.SetError(error);
                return (ApportionmentProgram.Main(new[] { sPath }), error.ToString());
            }
            finally
            {
                Console.SetError(original);
            }
        }

        /// <summary>
        /// saves files in a new temporary folder, by name, and runs the program on the first, deleting the folder
        /// afterwards
        /// </summary>
        /// <returns>the exit code, what was written to standard error, and the first file afterwards</returns>
        private static (int ExitCode, string Error, XDocument Document) RunInFolder(params (string FileName, XDocument Document)[] files)
        {
            string sFolder = Path.Combine(Path.GetTempPath(), $"Fakeland-{Guid.NewGuid():N}");
            Directory.CreateDirectory(sFolder);
            try
            {
                foreach ((string sFileName, XDocument doc) in files) doc.Save(Path.Combine(sFolder, sFileName));
                string sPath = Path.Combine(sFolder, files[0].FileName);
                (int iExitCode, string sError) = Run(sPath);
                return (iExitCode, sError, XDocument.Load(sPath));
            }
            finally
            {
                Directory.Delete(sFolder, true);
            }
        }

        private static (int ExitCode, string Error, XDocument Document) RunAllocation(XDocument allocation) => RunInFolder((AllocationDate + ApportionmentProgram.ConstituencyAllocationFileSuffix, allocation));

        /// <summary>
        /// runs the program on a constituency allocation file of a folder under its own name, with the earlier
        /// constituency allocations its PreviousConstituencyAllocation elements lead to, which it needs for its deltas
        /// </summary>
        /// <returns>the exit code, what was written to standard error, and the file afterwards</returns>
        private static (int ExitCode, string Error, XDocument Document) RunCountryAllocation(string sFolder, string sFileName)
        {
            List<(string FileName, XDocument Document)> files = new List<(string FileName, XDocument Document)>();
            for (string? sNext = sFileName; sNext != null;)
            {
                XDocument doc = XDocument.Load(Path.Combine(sFolder, sNext));
                files.Add((sNext, doc));
                string? sPrevious = (string?)doc.Root!.Element("Input")!.Element("PreviousConstituencyAllocation")?.Attribute("Date");
                sNext = sPrevious == null ? null : sPrevious + ApportionmentProgram.ConstituencyAllocationFileSuffix;
            }
            return RunInFolder(files.ToArray());
        }

        private static XElement OutputConstituency(XDocument doc, string sName) => doc.Root!.Element("Output")!.Element("Constituencies")!.Elements("Constituency").Single(c => (string)c.Attribute("Name")! == sName);

        /// <summary>
        /// validates the allocation the Supreme Election Council announced on 10 October 2026 for Northern Cyprus's
        /// early general election of 6 December 2026: 3 seats are left after the whole quotas of 5,465.42 people, and go
        /// to İskele, Girne and Lefke, which have the largest remainders
        /// </summary>
        [TestMethod]
        public void ValidateNorthernCyprus2026()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            (int iExitCode, string sError, XDocument doc) = RunCountryAllocation(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "CyprusNorthTurkish"), "2026-10-10" + ApportionmentProgram.ConstituencyAllocationFileSuffix);
            Assert.AreEqual(0, iExitCode, sError);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual(273271L, (long)output.Element("Population")!);
            Assert.AreEqual(5465.42m, (decimal)output.Element("Quota")!);
            Assert.AreEqual(3, (int)output.Element("RemainderSeats")!);
            Assert.IsNull(output.Element("LastRemainderSeatTie"));
            Dictionary<string, (int Seats, bool RemainderSeat)> expected = new Dictionary<string, (int Seats, bool RemainderSeat)>
            {
                ["Lefkoşa"] = (16, false),
                ["Gazimağusa"] = (12, false),
                ["Girne"] = (12, true),
                ["İskele"] = (5, true),
                ["Güzelyurt"] = (3, false),
                ["Lefke"] = (2, true),
            };
            foreach (KeyValuePair<string, (int Seats, bool RemainderSeat)> next in expected)
            {
                XElement c = OutputConstituency(doc, next.Key);
                Assert.AreEqual(next.Value.Seats, (int)c.Attribute("Seats")!, next.Key);
                Assert.AreEqual(next.Value.RemainderSeat, (bool)c.Attribute("RemainderSeat")!, next.Key);
            }
        }

        /// <summary>
        /// validates the largest remainders: with a quota of 1,000 the whole quotas give 4, 3 and 2 seats, and the last
        /// seat goes to the Capital, whose remainder of 600 is the largest, though the Highlands have a remainder too
        /// </summary>
        [TestMethod]
        public void ValidateLargestRemainder()
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(Allocation(10, ("Capital", 4600, null), ("Coast", 3300, null), ("Highlands", 2100, null)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(1000m, (decimal)doc.Root!.Element("Output")!.Element("Quota")!);
            Assert.AreEqual("5,3,2", string.Join(",", new[] { "Capital", "Coast", "Highlands" }.Select(n => (int)OutputConstituency(doc, n).Attribute("Seats")!)));
            Assert.AreEqual(600m, (decimal)OutputConstituency(doc, "Capital").Attribute("Remainder")!);
            Assert.AreEqual(4, (int)OutputConstituency(doc, "Capital").Attribute("QuotaSeats")!);
        }

        /// <summary>
        /// validates the remainder order and runner-up: with a quota of 1,000 the Capital's remainder of 600 wins the
        /// last seat over the Coast's 300, a gap of 300, so moving 151 people from the Capital to the Coast leaves
        /// remainders of 449 and 451 and moves the seat, while 150 leaves a tie of 450, which the Capital, given first,
        /// still wins
        /// </summary>
        [TestMethod]
        [DataRow(0L, 5, 3)]
        [DataRow(150L, 5, 3)]
        [DataRow(151L, 4, 4)]
        public void ValidateRunnerUp(long lMoved, int iCapitalSeats, int iCoastSeats)
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(Allocation(10, ("Capital", 4600 - lMoved, null), ("Coast", 3300 + lMoved, null), ("Highlands", 2100, null)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(iCapitalSeats, (int)OutputConstituency(doc, "Capital").Attribute("Seats")!);
            Assert.AreEqual(iCoastSeats, (int)OutputConstituency(doc, "Coast").Attribute("Seats")!);
            if (lMoved != 0) return;
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual("Capital", (string)output.Element("LastRemainderSeat")!.Attribute("Name")!);
            XElement runnerUp = output.Element("RunnerUp")!;
            Assert.AreEqual("Coast", (string)runnerUp.Attribute("Name")!);
            Assert.AreEqual(300m, (decimal)runnerUp.Attribute("RemainderGap")!);
            Assert.AreEqual(151L, (long)runnerUp.Attribute("PopulationToMoveForRunnerUp")!);
            List<XElement> order = output.Element("RemainderOrder")!.Elements("Constituency").ToList();
            CollectionAssert.AreEqual(new[] { "Capital", "Coast", "Highlands" }, order.Select(c => (string)c.Attribute("Name")!).ToArray());
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, order.Select(c => (int)c.Attribute("Rank")!).ToArray());
            CollectionAssert.AreEqual(new[] { true, false, false }, order.Select(c => (bool)c.Attribute("RemainderSeat")!).ToArray());
        }

        /// <summary>
        /// validates the runner-up given before the last remainder seat's constituency, which wins a tie: the Coast's
        /// remainder of 600 beats the Capital's 300, so moving 150 people from the Coast to the Capital ties them at
        /// 450, which the Capital, given first, wins
        /// </summary>
        [TestMethod]
        [DataRow(0L, 4, 4)]
        [DataRow(149L, 4, 4)]
        [DataRow(150L, 5, 3)]
        public void ValidateRunnerUpGivenFirst(long lMoved, int iCapitalSeats, int iCoastSeats)
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(Allocation(10, ("Capital", 4300 + lMoved, null), ("Coast", 3600 - lMoved, null), ("Highlands", 2100, null)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(iCapitalSeats, (int)OutputConstituency(doc, "Capital").Attribute("Seats")!);
            Assert.AreEqual(iCoastSeats, (int)OutputConstituency(doc, "Coast").Attribute("Seats")!);
            if (lMoved == 0) Assert.AreEqual(150L, (long)doc.Root!.Element("Output")!.Element("RunnerUp")!.Attribute("PopulationToMoveForRunnerUp")!);
        }

        /// <summary>
        /// validates a tie for the last remainder seat: the Capital and the Coast both have remainders of 500, so the
        /// seat goes to the Capital, which is listed first, where Northern Cyprus would draw lots, and both are listed
        /// in LastRemainderSeatTie
        /// </summary>
        [TestMethod]
        public void ValidateLastRemainderSeatTie()
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(Allocation(10, ("Capital", 4500, null), ("Coast", 3500, null), ("Highlands", 2000, null)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(5, (int)OutputConstituency(doc, "Capital").Attribute("Seats")!);
            Assert.AreEqual(3, (int)OutputConstituency(doc, "Coast").Attribute("Seats")!);
            CollectionAssert.AreEqual(new[] { "Capital", "Coast" }, doc.Root!.Element("Output")!.Element("LastRemainderSeatTie")!.Elements("Constituency").Select(c => (string)c.Attribute("Name")!).ToArray());
        }

        /// <summary>
        /// validates that the seats worked out have to match OfficialSeats, saying so when it was a tie, and that the
        /// file is left unchanged
        /// </summary>
        [TestMethod]
        [DataRow(4600L, 3300L, "Capital gets 5 seats, but its OfficialSeats is 4")]
        [DataRow(4500L, 3500L, "Capital gets 5 seats, but its OfficialSeats is 4, having tied for the last remainder seat with Coast")]
        public void ValidateOfficialSeatsMismatch(long lCapital, long lCoast, string sExpectedError)
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(Allocation(10, ("Capital", lCapital, 4), ("Coast", lCoast, null), ("Highlands", 10000 - lCapital - lCoast, null)));
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
            Assert.IsNull(doc.Root!.Element("Output"));
        }

        /// <summary>
        /// validates the errors for a constituency allocation that can't be worked out
        /// </summary>
        [TestMethod]
        [DataRow("Method", "D'Hondt", "Method for a constituency allocation can only be Hare, Hamilton, Hamilton with majority fractions, FixedConstituencyQuota, Huntington-Hill or Webster, not \"D'Hondt\"")]
        [DataRow("Basis", "Voters", "Meaning for Basis can only be Population, CitizenPopulation, RegisteredVoters, ElectoralPopulation, ApportionmentPopulation, not \"Voters\"")]
        [DataRow("NumberOfSeats", "0", "there have to be 1 or more seats, not 0")]
        public void ValidateAllocationErrors(string sElement, string sValue, string sExpectedError)
        {
            XDocument allocation = Allocation(10, ("Capital", 4600, null), ("Coast", 3300, null));
            XElement element = allocation.Root!.Element("Input")!.Element(sElement)!;
            if (sElement == "Basis") element.SetAttributeValue("Meaning", sValue);
            else element.Value = sValue;
            (int iExitCode, string sError, _) = RunAllocation(allocation);
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// validates that a file has to say what kind it is by the end of its name
        /// </summary>
        [TestMethod]
        public void ValidateFileNameSuffix()
        {
            (int iExitCode, string sError, _) = RunInFolder(("2026-01-01.xml", Allocation(10, ("Capital", 4600, null))));
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, $"the file name has to end in {ApportionmentProgram.ElectionFileSuffix} or {ApportionmentProgram.ConstituencyAllocationFileSuffix}");
        }

        /// <summary>
        /// validates an election pointing to the constituency allocation its constituencies' seats come from. The
        /// allocation gives the Capital 6 seats and the Coast 4, which the election has to match
        /// </summary>
        /// <param name="sDate">the Date attribute of the election's ConstituencyAllocation element</param>
        /// <param name="iCapitalSeats">the Capital's seats in the election</param>
        /// <param name="lHighlands">the Highlands' population in the allocation, or 0 to leave them out</param>
        /// <param name="sExpectedError">the error, or null when the election matches the allocation</param>
        [TestMethod]
        [DataRow(AllocationDate, 6, 0L, null)]
        [DataRow(AllocationDate, 5, 0L, "Constituency Capital has 5 seats, but the constituency allocation of 2026-01-01 gives it 6")]
        [DataRow(AllocationDate, 6, 100L, "the constituency allocation of 2026-01-01 has Highlands, which the election doesn't")]
        [DataRow("2026-01-02", 6, 0L, "2026-01-02.constituencyallocation.xml")]
        [DataRow("2026-1-1", 6, 0L, "Date for ConstituencyAllocation has to be a date written yyyy-MM-dd, not \"2026-1-1\"")]
        [DataRow("../2026-01-01", 6, 0L, "Date for ConstituencyAllocation has to be a date written yyyy-MM-dd")]
        public void ValidateElectionConstituencyAllocation(string sDate, int iCapitalSeats, long lHighlands, string? sExpectedError)
        {
            FakeElection e = new FakeElection
            {
                Constituencies =
                {
                    new FakeConstituency("Capital", iCapitalSeats, P(Liberals, 500), P(Conservatives, 400)),
                    new FakeConstituency("Coast", 4, P(Conservatives, 500), P(Liberals, 400)),
                },
            };
            XDocument election = e.ToXml();
            election.Root!.Element("Input")!.Add(new XElement("ConstituencyAllocation", new XAttribute("Date", sDate)));
            List<(string Name, long Population, int? OfficialSeats)> constituencies = new List<(string Name, long Population, int? OfficialSeats)> { ("Capital", 6000, null), ("Coast", 4000, null) };
            if (lHighlands > 0) constituencies.Add(("Highlands", lHighlands, null));
            (int iExitCode, string sError, XDocument doc) = RunInFolder(
                ("2026-02-01" + ApportionmentProgram.ElectionFileSuffix, election),
                (AllocationDate + ApportionmentProgram.ConstituencyAllocationFileSuffix, Allocation(10, constituencies.ToArray())));
            if (sExpectedError == null)
            {
                Assert.AreEqual(0, iExitCode, sError);
                Assert.IsNotNull(doc.Root!.Element("Output"));
            }
            else
            {
                Assert.AreEqual(1, iExitCode);
                StringAssert.Contains(sError, sExpectedError);
            }
        }

        /// <summary>
        /// validates that an election can only point to a constituency allocation when it has constituencies or
        /// electorate seats
        /// </summary>
        [TestMethod]
        public void ValidateConstituencyAllocationNeedsConstituencies()
        {
            FakeElection e = new FakeElection { Constituencies = { new FakeConstituency("Capital", 5, P(Liberals, 500), P(Conservatives, 400)) } };
            XDocument election = e.ToSingleDistrictXml();
            election.Root!.Element("Input")!.Add(new XElement("ConstituencyAllocation", new XAttribute("Date", AllocationDate)));
            FakeElectionResult r = FakeElection.Run(election);
            Assert.AreEqual(1, r.ExitCode);
            StringAssert.Contains(r.Error, "ConstituencyAllocation is only for Constituencies or parties with ElectorateSeats");
        }

        /// <summary>
        /// a constituency allocation file where one constituency has a fixed number of seats, as in New Zealand
        /// </summary>
        /// <param name="sFixed">the constituency with <paramref name="iFixedSeats"/></param>
        /// <param name="constituencies">each constituency's name and population</param>
        private static XDocument FixedAllocation(string sFixed, int iFixedSeats, params (string Name, long Population)[] constituencies)
        {
            return new XDocument(new XElement("ConstituencyAllocation", new XElement("Input",
                new XElement("Method", "FixedConstituencyQuota"),
                new XElement("Basis", new XAttribute("Meaning", "ElectoralPopulation")),
                new XElement("Constituencies", constituencies.Select(c => new XElement("Constituency",
                    new XAttribute("Name", c.Name),
                    new XElement("Population", c.Population),
                    c.Name == sFixed ? new XElement("FixedSeats", iFixedSeats) : null))))));
        }

        /// <summary>
        /// validates the allocation behind New Zealand's electorates since 2024: the South Island's 16 General
        /// electorates give a quota of 70,037.0625, the North Island's quotient of 47.89 rounds up to 48 and the Māori
        /// quotient of 7.43 rounds down to 7, for 71 electorates, matching the Government Statistician's quotas
        /// </summary>
        [TestMethod]
        public void ValidateNewZealand2024()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sFolder = Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "NewZealand");
            const string sAllocation = "2024-10-23.constituencyallocation.xml";
            XDocument allocation = XDocument.Load(Path.Combine(sFolder, sAllocation));
            (int iExitCode, string sError, XDocument doc) = RunAllocation(allocation);
            Assert.AreEqual(0, iExitCode, sError);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual(71, (int)output.Element("NumberOfSeats")!);
            Assert.AreEqual(70037.0625m, (decimal)output.Element("Quota")!);
            Dictionary<string, (int Seats, decimal OfficialQuota)> expected = new Dictionary<string, (int Seats, decimal OfficialQuota)>
            {
                ["North Island General"] = (48, 69875m),
                ["South Island General"] = (16, 70037m),
                ["Māori"] = (7, 74367m),
            };
            foreach (KeyValuePair<string, (int Seats, decimal OfficialQuota)> next in expected)
            {
                XElement c = OutputConstituency(doc, next.Key);
                Assert.AreEqual(next.Value.Seats, (int)c.Attribute("Seats")!, next.Key);
                Assert.AreEqual(next.Value.OfficialQuota, Math.Round((decimal)c.Attribute("PopulationPerSeat")!), next.Key);
            }

            //the North Island's 48th electorate is 0.39 of a quota clear of the half-quota line, and the Māori
            //electorates are 0.07 of a quota, 4,709 people, short of an 8th
            XElement north = OutputConstituency(doc, "North Island General");
            Assert.AreEqual(0.39m, Math.Round((decimal)north.Attribute("HalfQuotaMarginInQuotas")!, 2));
            XElement maori = OutputConstituency(doc, "Māori");
            Assert.AreEqual(-0.07m, Math.Round((decimal)maori.Attribute("HalfQuotaMarginInQuotas")!, 2));
            Assert.AreEqual(-4709m, Math.Round((decimal)maori.Attribute("HalfQuotaMargin")!));
            Assert.IsNull(OutputConstituency(doc, "South Island General").Attribute("HalfQuotaMargin"));
            Assert.IsNull(output.Element("RemainderOrder"));
            Assert.IsNull(output.Element("RunnerUp"));

            //the 2026 election's 71 electorate seats come from it
            FakeElectionResult r = FakeElection.Run(XDocument.Load(Path.Combine(sFolder, "2026-11-07.election.xml")), (sAllocation, allocation));
            Assert.AreEqual(0, r.ExitCode, r.Error);
        }

        /// <summary>
        /// validates the rounding with a quota of 500 from the South's 1,000 people and 2 fixed seats: a fraction of
        /// exactly a half is left out, anything more gets a seat, and a constituency below half a quota gets none
        /// </summary>
        [TestMethod]
        [DataRow(1250L, 2, false, 0)]
        [DataRow(1251L, 3, true, 1)]
        public void ValidateFixedConstituencyQuotaRounding(long lNorth, int iNorthSeats, bool bRemainderSeat, int iHalfQuotaMargin)
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(FixedAllocation("South", 2, ("North", lNorth), ("South", 1000), ("Māori", 240)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(500m, (decimal)doc.Root!.Element("Output")!.Element("Quota")!);
            Assert.AreEqual(iNorthSeats + 2, (int)doc.Root!.Element("Output")!.Element("NumberOfSeats")!);
            XElement north = OutputConstituency(doc, "North");
            Assert.AreEqual(iNorthSeats, (int)north.Attribute("Seats")!);
            Assert.AreEqual(bRemainderSeat, (bool)north.Attribute("RemainderSeat")!);
            Assert.AreEqual((decimal)iHalfQuotaMargin, (decimal)north.Attribute("HalfQuotaMargin")!);
            XElement maori = OutputConstituency(doc, "Māori");
            Assert.AreEqual(0, (int)maori.Attribute("Seats")!);
            Assert.IsNull(maori.Attribute("PopulationPerSeat"));
        }

        /// <summary>
        /// validates the errors for the elements FixedConstituencyQuota needs and can't have
        /// </summary>
        [TestMethod]
        [DataRow("NumberOfSeats", "NumberOfSeats isn't for FixedConstituencyQuota, which works it out")]
        [DataRow("NoFixedSeats", "FixedConstituencyQuota needs exactly one Constituency with FixedSeats, not 0")]
        [DataRow("TwoFixedSeats", "FixedConstituencyQuota needs exactly one Constituency with FixedSeats, not 2")]
        [DataRow("InitialSeats", "InitialSeats is only for Hare")]
        public void ValidateFixedConstituencyQuotaErrors(string sCase, string sExpectedError)
        {
            XDocument allocation = FixedAllocation("South", 2, ("North", 1600), ("South", 1000));
            XElement input = allocation.Root!.Element("Input")!;
            List<XElement> constituencies = input.Element("Constituencies")!.Elements("Constituency").ToList();
            switch (sCase)
            {
                case "NumberOfSeats": input.Add(new XElement("NumberOfSeats", 5)); break;
                case "NoFixedSeats": constituencies[1].Element("FixedSeats")!.Remove(); break;
                case "TwoFixedSeats": constituencies[0].Add(new XElement("FixedSeats", 3)); break;
                case "InitialSeats": constituencies[0].Add(new XElement("InitialSeats", 1)); break;
            }
            (int iExitCode, string sError, _) = RunAllocation(allocation);
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// a constituency allocation file by a method that needs only NumberOfSeats, such as Hamilton or Webster
        /// </summary>
        private static XDocument MethodAllocation(string sMethod, int iNumberOfSeats, params (string Name, long Population)[] constituencies)
        {
            XDocument ret = Allocation(iNumberOfSeats, constituencies.Select(c => (c.Name, c.Population, (int?)null)).ToArray());
            ret.Root!.Element("Input")!.Element("Method")!.Value = sMethod;
            return ret;
        }

        /// <summary>
        /// validates where Hamilton, Hamilton with majority fractions, Webster and Huntington-Hill agree and disagree,
        /// with three constituencies whose populations divide evenly by the seats:
        /// 5000, 4950 and 3550 for 10 seats have a quota of 1350, and Hamilton gives the 2 seats left after the whole
        /// quotas, 3, 3 and 2, to the remainders of 0.70 and 0.67 quotas over 0.63, where Webster, rounding at a half
        /// with a divisor of 1415, gives 4, 3 and 3;
        /// 5000, 4950 and 4150 have a quota of 1410, and Hamilton gives the 2 seats left to the remainders of 0.94 and
        /// 0.55 quotas, so the second's 0.51, more than half, gets a seat added, making 11, as many as Webster gives;
        /// 5000, 4950 and 1650 have a quota of 1160, and Hamilton gives the 1 seat left to the third's remainder of 0.42
        /// quotas, less than half, which Webster doesn't, giving the first 5, but Huntington-Hill, kinder to small
        /// constituencies, does;
        /// 4650, 4600 and 750 have a quota of 1000, and the third gets a minimum seat, without its remainder of 0.75
        /// quotas, the largest, being ranked, so the 1 seat left goes to the first's 0.65, and the second's 0.60, more
        /// than half, gets a seat added
        /// </summary>
        [TestMethod]
        [DataRow("Hamilton", 10, 5000L, 4950L, 3550L, 4, 4, 2)]
        [DataRow("Webster", 10, 5000L, 4950L, 3550L, 4, 3, 3)]
        [DataRow("Hamilton", 10, 5000L, 4950L, 4150L, 4, 3, 3)]
        [DataRow("Hamilton with majority fractions", 10, 5000L, 4950L, 4150L, 4, 4, 3)]
        [DataRow("Webster", 11, 5000L, 4950L, 4150L, 4, 4, 3)]
        [DataRow("Hamilton", 10, 5000L, 4950L, 1650L, 4, 4, 2)]
        [DataRow("Hamilton with majority fractions", 10, 5000L, 4950L, 1650L, 4, 4, 2)]
        [DataRow("Webster", 10, 5000L, 4950L, 1650L, 5, 4, 1)]
        [DataRow("Huntington-Hill", 10, 5000L, 4950L, 1650L, 4, 4, 2)]
        [DataRow("Hamilton", 10, 4650L, 4600L, 750L, 5, 4, 1)]
        [DataRow("Hamilton with majority fractions", 10, 4650L, 4600L, 750L, 5, 5, 1)]
        public void ValidateApportionmentMethods(string sMethod, int iNumberOfSeats, long lA, long lB, long lC, int iA, int iB, int iC)
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(MethodAllocation(sMethod, iNumberOfSeats, ("A", lA), ("B", lB), ("C", lC)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(iA, (int)OutputConstituency(doc, "A").Attribute("Seats")!, "A");
            Assert.AreEqual(iB, (int)OutputConstituency(doc, "B").Attribute("Seats")!, "B");
            Assert.AreEqual(iC, (int)OutputConstituency(doc, "C").Attribute("Seats")!, "C");
            Assert.AreEqual(iA + iB + iC, (int)doc.Root!.Element("Output")!.Element("NumberOfSeats")!);
        }

        /// <summary>
        /// validates how Hamilton and Hamilton with majority fractions mark their seats, with 4650, 4600 and 750 for 10
        /// seats, a quota of 1000: C gets a minimum seat and no remainder seat although its remainder is the largest, A
        /// gets the 1 remainder seat, and with majority fractions B gets a seat added for its remainder of 0.60 quotas,
        /// but C doesn't for its 0.75, as its minimum seat already counts
        /// </summary>
        [TestMethod]
        [DataRow("Hamilton", 0)]
        [DataRow("Hamilton with majority fractions", 1)]
        public void ValidateHamiltonSeatKinds(string sMethod, int iMajorityFractionSeats)
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(MethodAllocation(sMethod, 10, ("A", 4650), ("B", 4600), ("C", 750)));
            Assert.AreEqual(0, iExitCode, sError);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual(1000m, (decimal)output.Element("Quota")!);
            Assert.AreEqual(1, (int)output.Element("RemainderSeats")!);
            Assert.AreEqual(10 + iMajorityFractionSeats, (int)output.Element("NumberOfSeats")!);
            Assert.AreEqual(sMethod == "Hamilton" ? null : iMajorityFractionSeats, (int?)output.Element("MajorityFractionSeats"));
            Assert.AreEqual("A", (string)output.Element("LastRemainderSeat")!.Attribute("Name")!);
            Assert.AreEqual("B", (string)output.Element("RunnerUp")!.Attribute("Name")!);
            XElement a = OutputConstituency(doc, "A"), b = OutputConstituency(doc, "B"), c = OutputConstituency(doc, "C");
            Assert.IsTrue((bool)a.Attribute("RemainderSeat")!);
            Assert.IsFalse((bool)b.Attribute("RemainderSeat")!);
            Assert.AreEqual(iMajorityFractionSeats == 1, (bool?)b.Attribute("MajorityFractionSeat") ?? false);
            Assert.IsTrue((bool)c.Attribute("MinimumSeat")!);
            Assert.IsFalse((bool)c.Attribute("RemainderSeat")!);
            Assert.IsNull(c.Attribute("MajorityFractionSeat"));
            Assert.IsNull(a.Attribute("MinimumSeat"));
        }

        /// <summary>
        /// validates Webster's tie for the last seat: 2000, 1000 and 1000 for 6 seats, where after A's third seat B and
        /// C have equal priority values of 666.67, and B, given first, gets the sixth seat
        /// </summary>
        [TestMethod]
        public void ValidateWebsterTie()
        {
            (int iExitCode, string sError, XDocument doc) = RunAllocation(MethodAllocation("Webster", 6, ("A", 2000), ("B", 1000), ("C", 1000)));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(3, (int)OutputConstituency(doc, "A").Attribute("Seats")!);
            Assert.AreEqual(2, (int)OutputConstituency(doc, "B").Attribute("Seats")!);
            Assert.AreEqual(1, (int)OutputConstituency(doc, "C").Attribute("Seats")!);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual("B", (string)output.Element("LastPrioritySeat")!.Attribute("Name")!);
            CollectionAssert.AreEqual(new[] { "B", "C" }, output.Element("LastPrioritySeatTie")!.Elements("Constituency").Select(e => (string)e.Attribute("Name")!).ToArray());
        }

        /// <summary>
        /// validates Spain's allocations under article 162 of the LOREG: 350 seats, Ceuta and Melilla fixed at 1, every
        /// province starting with 2 and the other 248 shared out by the Hare quota and largest remainders. Real Decreto
        /// 400/2023, on the populations of 1 January 2022, gave Cádiz 9 and Madrid 37; Real Decreto 806/2026, on those
        /// of 1 January 2025, moves one seat from Cádiz to Madrid. Every province's OfficialSeats is checked too.
        /// </summary>
        [TestMethod]
        [DataRow("2023-05-30", 47475420L, 9, true, 37)]
        [DataRow("2026-10-06", 49114494L, 8, false, 38)]
        public void ValidateSpain(string sDate, long lPopulation, int iCadiz, bool bCadizRemainderSeat, int iMadrid)
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sFolder = Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "Spain");
            string sAllocation = sDate + ApportionmentProgram.ConstituencyAllocationFileSuffix;
            XDocument allocation = XDocument.Load(Path.Combine(sFolder, sAllocation));
            (int iExitCode, string sError, XDocument doc) = RunCountryAllocation(sFolder, sAllocation);
            Assert.AreEqual(0, iExitCode, sError);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual(lPopulation, (long)output.Element("Population")!);
            Assert.AreEqual(350, (int)output.Element("NumberOfSeats")!);
            Assert.AreEqual(248, (int)output.Element("SeatsByPopulation")!);
            Assert.AreEqual(52, output.Element("Constituencies")!.Elements("Constituency").Count());
            XElement cadiz = OutputConstituency(doc, "Cádiz");
            Assert.AreEqual(iCadiz, (int)cadiz.Attribute("Seats")!);
            Assert.AreEqual(bCadizRemainderSeat, (bool)cadiz.Attribute("RemainderSeat")!);
            Assert.AreEqual(iMadrid, (int)OutputConstituency(doc, "Madrid").Attribute("Seats")!);
            XElement soria = OutputConstituency(doc, "Soria");
            Assert.AreEqual(2, (int)soria.Attribute("Seats")!);
            Assert.AreEqual(0, (int)soria.Attribute("QuotaSeats")!);
            foreach (string sCity in new[] { "Ceuta", "Melilla" })
            {
                XElement city = OutputConstituency(doc, sCity);
                Assert.AreEqual(1, (int)city.Attribute("FixedSeats")!, sCity);
                Assert.AreEqual(1, (int)city.Attribute("Seats")!, sCity);
                Assert.IsNull(city.Attribute("QuotaSeats"), sCity);
            }

            if (sDate == "2023-05-30")
            {
                //the 2023 election's constituencies match it
                FakeElectionResult r = FakeElection.Run(XDocument.Load(Path.Combine(sFolder, "2023-07-23.election.xml")), (sAllocation, allocation));
                Assert.AreEqual(0, r.ExitCode, r.Error);
            }
        }

        /// <summary>
        /// validates Spain's 2023 runner-up: Cádiz got the last remainder seat ahead of Badajoz, and moving the
        /// PopulationToMoveForRunnerUp from Cádiz to Badajoz moves a seat from the one to the other, while one fewer
        /// doesn't
        /// </summary>
        [TestMethod]
        public void ValidateSpain2023RunnerUp()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            XDocument allocation = XDocument.Load(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "Spain", "2023-05-30.constituencyallocation.xml"));
            allocation.Root!.Element("Output")?.Remove();
            foreach (XElement official in allocation.Descendants("OfficialSeats").ToList()) official.Remove();
            (int iExitCode, string sError, XDocument doc) = RunAllocation(allocation);
            Assert.AreEqual(0, iExitCode, sError);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual("Cádiz", (string)output.Element("LastRemainderSeat")!.Attribute("Name")!);
            Assert.AreEqual("Badajoz", (string)output.Element("RunnerUp")!.Attribute("Name")!);
            long lToMove = (long)output.Element("RunnerUp")!.Attribute("PopulationToMoveForRunnerUp")!;
            Assert.AreEqual(50, output.Element("RemainderOrder")!.Elements("Constituency").Count());
            int iCadiz = (int)OutputConstituency(doc, "Cádiz").Attribute("Seats")!;
            int iBadajoz = (int)OutputConstituency(doc, "Badajoz").Attribute("Seats")!;
            foreach (long lMoved in new[] { lToMove - 1, lToMove })
            {
                XDocument moved = new XDocument(allocation);
                XElement cadiz = moved.Descendants("Constituency").Single(c => (string)c.Attribute("Name")! == "Cádiz").Element("Population")!;
                XElement badajoz = moved.Descendants("Constituency").Single(c => (string)c.Attribute("Name")! == "Badajoz").Element("Population")!;
                cadiz.Value = ((long)cadiz - lMoved).ToString();
                badajoz.Value = ((long)badajoz + lMoved).ToString();
                (iExitCode, sError, doc) = RunAllocation(moved);
                Assert.AreEqual(0, iExitCode, sError);
                int iShift = lMoved == lToMove ? 1 : 0;
                Assert.AreEqual(iCadiz - iShift, (int)OutputConstituency(doc, "Cádiz").Attribute("Seats")!, $"moving {lMoved}");
                Assert.AreEqual(iBadajoz + iShift, (int)OutputConstituency(doc, "Badajoz").Attribute("Seats")!, $"moving {lMoved}");
            }
        }

        /// <summary>
        /// validates initial and fixed seats with the Hare quota: of 10 seats the Islands have 1 fixed, outside the
        /// population count, and the Capital and the Coast start with 2 each, leaving 5 to share out by the 5,000
        /// people of the two, a quota of 1,000, so the Capital's 3,600 people give 3 whole quotas and the Coast's 1,400
        /// give 1, and the last seat goes to the Capital's remainder of 600
        /// </summary>
        [TestMethod]
        public void ValidateInitialAndFixedSeats()
        {
            XDocument allocation = Allocation(10, ("Capital", 3600, null), ("Coast", 1400, null), ("Islands", 50000, null));
            List<XElement> constituencies = allocation.Root!.Element("Input")!.Element("Constituencies")!.Elements("Constituency").ToList();
            constituencies[0].Add(new XElement("InitialSeats", 2));
            constituencies[1].Add(new XElement("InitialSeats", 2));
            constituencies[2].Add(new XElement("FixedSeats", 1));
            (int iExitCode, string sError, XDocument doc) = RunAllocation(allocation);
            Assert.AreEqual(0, iExitCode, sError);
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual(55000L, (long)output.Element("Population")!);
            Assert.AreEqual(5, (int)output.Element("SeatsByPopulation")!);
            Assert.AreEqual(1000m, (decimal)output.Element("Quota")!);
            XElement capital = OutputConstituency(doc, "Capital");
            Assert.AreEqual(2, (int)capital.Attribute("InitialSeats")!);
            Assert.AreEqual(3, (int)capital.Attribute("QuotaSeats")!);
            Assert.IsTrue((bool)capital.Attribute("RemainderSeat")!);
            Assert.AreEqual(6, (int)capital.Attribute("Seats")!);
            Assert.AreEqual(3, (int)OutputConstituency(doc, "Coast").Attribute("Seats")!);
            XElement islands = OutputConstituency(doc, "Islands");
            Assert.AreEqual(1, (int)islands.Attribute("Seats")!);
            Assert.AreEqual(50000m, (decimal)islands.Attribute("PopulationPerSeat")!);
        }

        /// <summary>
        /// validates the errors for initial and fixed seats with the Hare quota
        /// </summary>
        [TestMethod]
        [DataRow("Both", "Capital can't have both initial and fixed seats")]
        [DataRow("NoneLeft", "the 5 seats leave 0 after the initial and fixed seats")]
        [DataRow("AllFixed", "the constituencies without fixed seats have no population")]
        public void ValidateInitialAndFixedSeatsErrors(string sCase, string sExpectedError)
        {
            XDocument allocation = Allocation(5, ("Capital", 3600, null), ("Coast", 1400, null));
            List<XElement> constituencies = allocation.Root!.Element("Input")!.Element("Constituencies")!.Elements("Constituency").ToList();
            switch (sCase)
            {
                case "Both": constituencies[0].Add(new XElement("InitialSeats", 2), new XElement("FixedSeats", 1)); break;
                case "NoneLeft": constituencies[0].Add(new XElement("InitialSeats", 3)); constituencies[1].Add(new XElement("FixedSeats", 2)); break;
                case "AllFixed": constituencies[0].Add(new XElement("FixedSeats", 3)); constituencies[1].Add(new XElement("FixedSeats", 1)); break;
            }
            (int iExitCode, string sError, _) = RunAllocation(allocation);
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// validates an election without constituencies, as in New Zealand, pointing to a constituency allocation of
        /// its electorates: 3 in the North (1,600 people at a quota of 500, 3.2 quotas) and 2 fixed in the South, so the
        /// parties' ElectorateSeats have to add up to 5
        /// </summary>
        [TestMethod]
        [DataRow(3, null)]
        [DataRow(4, "the parties' ElectorateSeats add up to 6, but the constituency allocation of 2026-01-01 has 5")]
        public void ValidateElectorateSeatsConstituencyAllocation(int iLiberalElectorates, string? sExpectedError)
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.SainteLague,
                Constituencies = { new FakeConstituency("New Zealand", 20, new FakeParty(Liberals, 500) { ElectorateSeats = iLiberalElectorates }, new FakeParty(Conservatives, 400) { ElectorateSeats = 2 }) },
            };
            XDocument election = e.ToSingleDistrictXml();
            election.Root!.Element("Input")!.Add(new XElement("ConstituencyAllocation", new XAttribute("Date", AllocationDate)));
            FakeElectionResult r = FakeElection.Run(election, (AllocationDate + ApportionmentProgram.ConstituencyAllocationFileSuffix, FixedAllocation("South", 2, ("North", 1600), ("South", 1000))));
            if (sExpectedError == null)
            {
                Assert.AreEqual(0, r.ExitCode, r.Error);
            }
            else
            {
                Assert.AreEqual(1, r.ExitCode);
                StringAssert.Contains(r.Error, sExpectedError);
            }
        }
    }
}
