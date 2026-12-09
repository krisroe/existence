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

        /// <summary>
        /// after a date at the start of a constituency allocation file's name, for its first version
        /// </summary>
        private const string V1 = ApportionmentProgram.VersionSeparator + "1";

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

        private static (int ExitCode, string Error, XDocument Document) RunAllocation(XDocument allocation) => RunInFolder((AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, allocation));

        /// <summary>
        /// runs the program on a constituency allocation file of a folder under its own name, with the earlier
        /// constituency allocations, scheduled or ad hoc, its PreviousConstituencyAllocation and
        /// PreviousScheduledConstituencyAllocation elements lead to, which it needs for its deltas
        /// </summary>
        /// <returns>the exit code, what was written to standard error, and the file afterwards</returns>
        private static (int ExitCode, string Error, XDocument Document) RunCountryAllocation(string sFolder, string sFileName)
        {
            List<(string FileName, XDocument Document)> files = new List<(string FileName, XDocument Document)>();
            Queue<string> pending = new Queue<string>(new[] { sFileName });
            while (pending.TryDequeue(out string? sNext))
            {
                if (files.Any(f => f.FileName == sNext)) continue;
                XDocument doc = XDocument.Load(Path.Combine(sFolder, sNext));
                files.Add((sNext, doc));
                foreach (string sElement in new[] { "PreviousConstituencyAllocation", "PreviousScheduledConstituencyAllocation" })
                {
                    XElement? reference = doc.Root!.Element("Input")!.Element(sElement);
                    if (reference == null) continue;
                    string sStem = (string)reference.Attribute("Date")! + ApportionmentProgram.VersionSeparator + (string)reference.Attribute("Version")!;
                    string sAdHoc = sStem + ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix;
                    pending.Enqueue(File.Exists(Path.Combine(sFolder, sAdHoc)) ? sAdHoc : sStem + ApportionmentProgram.ConstituencyAllocationFileSuffix);
                }
            }
            return RunInFolder(files.ToArray());
        }

        /// <summary>
        /// an ad hoc constituency allocation file, changing seats since the constituency allocation of a date
        /// </summary>
        /// <param name="sPrevious">the date of the previous constituency allocation, or null to leave it out</param>
        /// <param name="constituencies">each constituency's name, official seats and, if not null, delta</param>
        private static XDocument AdHocAllocation(string? sPrevious, int iNumberOfSeats, params (string Name, int OfficialSeats, int? Delta)[] constituencies)
        {
            return new XDocument(new XElement("ConstituencyAllocation", new XElement("Input",
                sPrevious == null ? null : new XElement("PreviousConstituencyAllocation", new XAttribute("Date", sPrevious)),
                new XElement("Method", "AdHoc"),
                new XElement("NumberOfSeats", iNumberOfSeats),
                new XElement("Constituencies", constituencies.Select(c => new XElement("Constituency",
                    new XAttribute("Name", c.Name),
                    new XElement("OfficialSeats", c.OfficialSeats),
                    c.Delta == null ? null : new XElement("Delta", c.Delta)))))));
        }

        /// <summary>
        /// a Hare constituency allocation file with optional links to the previous constituency allocation and the
        /// previous scheduled one
        /// </summary>
        private static XDocument LinkedAllocation(string? sPrevious, string? sPreviousScheduled, int iNumberOfSeats, params (string Name, long Population, int? OfficialSeats)[] constituencies)
        {
            XDocument ret = Allocation(iNumberOfSeats, constituencies);
            XElement method = ret.Root!.Element("Input")!.Element("Method")!;
            if (sPreviousScheduled != null) method.AddBeforeSelf(new XElement("PreviousScheduledConstituencyAllocation", new XAttribute("Date", sPreviousScheduled)));
            if (sPrevious != null) ret.Root!.Element("Input")!.AddFirst(new XElement("PreviousConstituencyAllocation", new XAttribute("Date", sPrevious)));
            return ret;
        }

        private static int? InputConstituencyValue(XDocument doc, string sName, string sElement) => (int?)doc.Root!.Element("Input")!.Element("Constituencies")!.Elements("Constituency").Single(c => (string)c.Attribute("Name")! == sName).Element(sElement);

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
            (int iExitCode, string sError, XDocument doc) = RunCountryAllocation(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "CyprusNorthTurkish"), "2026-10-10" + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix);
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
        [DataRow(AllocationDate, 5, 0L, "Constituency Capital has 5 seats, but the constituency allocation of 2026-01-01-v1 gives it 6")]
        [DataRow(AllocationDate, 6, 100L, "the constituency allocation of 2026-01-01-v1 has Highlands, which the election doesn't")]
        [DataRow("2026-01-02", 6, 0L, "there's no .constituencyallocation.xml or .constituencyallocation.adhoc.xml constituency allocation for 2026-01-02")]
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
                (AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, Allocation(10, constituencies.ToArray())));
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
            const string sAllocation = "2024-10-23-v1.constituencyallocation.xml";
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
            string sAllocation = sDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix;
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
            XDocument allocation = XDocument.Load(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "Spain", "2023-05-30-v1.constituencyallocation.xml"));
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
        [DataRow(4, "the parties' ElectorateSeats add up to 6, but the constituency allocation of 2026-01-01-v1 has 5")]
        public void ValidateElectorateSeatsConstituencyAllocation(int iLiberalElectorates, string? sExpectedError)
        {
            FakeElection e = new FakeElection
            {
                Method = FakeElection.SainteLague,
                Constituencies = { new FakeConstituency("New Zealand", 20, new FakeParty(Liberals, 500) { ElectorateSeats = iLiberalElectorates }, new FakeParty(Conservatives, 400) { ElectorateSeats = 2 }) },
            };
            XDocument election = e.ToSingleDistrictXml();
            election.Root!.Element("Input")!.Add(new XElement("ConstituencyAllocation", new XAttribute("Date", AllocationDate)));
            FakeElectionResult r = FakeElection.Run(election, (AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, FixedAllocation("South", 2, ("North", 1600), ("South", 1000))));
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

        /// <summary>
        /// the scheduled constituency allocation of 2020-01-01, 6 seats for the Capital and 4 for the Coast, and two ad
        /// hoc ones after it: 2021-01-01 gives the newly admitted Island 1 seat, and 2022-01-01 gives the Coast 1 more
        /// </summary>
        private static (string FileName, XDocument Document)[] AdHocHistory() => new[]
        {
            ("2020-01-01" + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, Allocation(10, ("Capital", 6000, 6), ("Coast", 4000, 4))),
            ("2021-01-01" + V1 + ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix, AdHocAllocation("2020-01-01", 11, ("Capital", 6, null), ("Coast", 4, null), ("Island", 1, 1))),
            ("2022-01-01" + V1 + ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix, AdHocAllocation("2021-01-01", 12, ("Capital", 6, null), ("Coast", 5, 1), ("Island", 1, null))),
        };

        /// <summary>
        /// validates the deltas of a scheduled constituency allocation after ad hoc ones: 6 seats for the Capital, 4
        /// for the Coast and 2 for the Island, so Delta, since the ad hoc one of 2022-01-01, is -1 for the Coast and 1
        /// for the Island, and ScheduledAllocationDelta, since the scheduled one of 2020-01-01, is 2 for the Island
        /// </summary>
        [TestMethod]
        public void ValidateDeltasAfterAdHocAllocations()
        {
            XDocument allocation = LinkedAllocation("2022-01-01", "2020-01-01", 12, ("Capital", 6000, 6), ("Coast", 4000, 4), ("Island", 2000, 2));
            (int iExitCode, string sError, XDocument doc) = RunInFolder(new[] { (AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, allocation) }.Concat(AdHocHistory()).ToArray());
            Assert.AreEqual(0, iExitCode, sError);
            Assert.IsNull(InputConstituencyValue(doc, "Capital", "Delta"));
            Assert.IsNull(InputConstituencyValue(doc, "Capital", "ScheduledAllocationDelta"));
            Assert.AreEqual(-1, InputConstituencyValue(doc, "Coast", "Delta"));
            Assert.IsNull(InputConstituencyValue(doc, "Coast", "ScheduledAllocationDelta"));
            Assert.AreEqual(1, InputConstituencyValue(doc, "Island", "Delta"));
            Assert.AreEqual(2, InputConstituencyValue(doc, "Island", "ScheduledAllocationDelta"));
            //ScheduledAllocationDelta goes right after Delta
            XElement island = doc.Root!.Element("Input")!.Element("Constituencies")!.Elements("Constituency").Single(c => (string)c.Attribute("Name")! == "Island");
            CollectionAssert.AreEqual(new[] { "Population", "OfficialSeats", "Delta", "ScheduledAllocationDelta" }, island.Elements().Select(e => e.Name.LocalName).ToArray());
        }

        /// <summary>
        /// validates a scheduled constituency allocation's links to the previous constituency allocation and the
        /// previous scheduled one, with a scheduled one of 2019-01-01 before the history too
        /// </summary>
        [TestMethod]
        [DataRow("2022-01-01", null, "PreviousConstituencyAllocation needs PreviousScheduledConstituencyAllocation")]
        [DataRow(null, "2020-01-01", "PreviousScheduledConstituencyAllocation needs PreviousConstituencyAllocation")]
        [DataRow("2022-01-01", "2021-01-01", "PreviousScheduledConstituencyAllocation has to be a scheduled constituency allocation, not the ad hoc one of 2021-01-01-v1")]
        [DataRow("2022-01-01", "2019-01-01", "PreviousScheduledConstituencyAllocation has to be 2020-01-01-v1, the scheduled constituency allocation PreviousConstituencyAllocation leads to, not 2019-01-01-v1")]
        [DataRow("2020-01-01", "2019-01-01", "PreviousScheduledConstituencyAllocation has to be 2020-01-01-v1, the scheduled constituency allocation PreviousConstituencyAllocation leads to, not 2019-01-01-v1")]
        [DataRow("2018-01-01", "2018-01-01", "there's no .constituencyallocation.xml or .constituencyallocation.adhoc.xml constituency allocation for 2018-01-01")]
        public void ValidateScheduledLinkErrors(string? sPrevious, string? sPreviousScheduled, string sExpectedError)
        {
            XDocument allocation = LinkedAllocation(sPrevious, sPreviousScheduled, 12, ("Capital", 6000, 6), ("Coast", 4000, 4), ("Island", 2000, 2));
            (int iExitCode, string sError, _) = RunInFolder(new[] { (AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, allocation) }
                .Concat(AdHocHistory())
                .Append(("2019-01-01" + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, Allocation(10, ("Capital", 6000, 6), ("Coast", 4000, 4))))
                .ToArray());
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// validates an ad hoc constituency allocation that is right: the ad hoc ones of the history, which are only
        /// checked and left as they are
        /// </summary>
        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        public void ValidateAdHocAllocation(int iIndex)
        {
            (string FileName, XDocument Document)[] history = AdHocHistory();
            string sBefore = history[iIndex].Document.ToString();
            (int iExitCode, string sError, XDocument doc) = RunInFolder(new[] { history[iIndex] }.Concat(history.Where((_, i) => i != iIndex)).ToArray());
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(sBefore, doc.ToString());
        }

        /// <summary>
        /// validates what's wrong with an ad hoc constituency allocation of 2026-01-01 after the history, which would
        /// otherwise give the Island 2 seats
        /// </summary>
        [TestMethod]
        [DataRow("Delta", "Constituency Island has a Delta of 2, but its seats changed by 1 since the constituency allocation of 2022-01-01-v1")]
        [DataRow("MissingDelta", "Constituency Island has a Delta of 0, but its seats changed by 1 since the constituency allocation of 2022-01-01-v1")]
        [DataRow("ZeroDelta", "Constituency Coast has a Delta of 0, which it leaves out when its seats don't change")]
        [DataRow("NumberOfSeats", "the constituencies' OfficialSeats add up to 13, but NumberOfSeats is 14")]
        [DataRow("NoPrevious", "Input is missing the PreviousConstituencyAllocation element")]
        [DataRow("LaterPrevious", "PreviousConstituencyAllocation has to be before this constituency allocation's date, not 2026-01-01-v1")]
        [DataRow("DroppedConstituency", "the constituency allocation of 2022-01-01-v1 has Island, which this one doesn't")]
        [DataRow("Population", "Population isn't for AdHoc, which only has each constituency's OfficialSeats and Delta")]
        [DataRow("Basis", "Basis isn't for AdHoc, which has no populations")]
        [DataRow("PreviousScheduled", "PreviousScheduledConstituencyAllocation isn't for AdHoc")]
        [DataRow("Method", "Method for an ad hoc constituency allocation can only be AdHoc, not \"Hamilton\"")]
        [DataRow("Both", "there can't be both a .constituencyallocation.xml and a .constituencyallocation.adhoc.xml constituency allocation for 2022-01-01-v1")]
        public void ValidateAdHocErrors(string sCase, string sExpectedError)
        {
            (string Name, int OfficialSeats, int? Delta)[] constituencies = sCase switch
            {
                "Delta" => new (string, int, int?)[] { ("Capital", 6, null), ("Coast", 5, null), ("Island", 2, 2) },
                "MissingDelta" => new (string, int, int?)[] { ("Capital", 6, null), ("Coast", 5, null), ("Island", 2, null) },
                "ZeroDelta" => new (string, int, int?)[] { ("Capital", 6, null), ("Coast", 5, 0), ("Island", 2, 1) },
                "DroppedConstituency" => new (string, int, int?)[] { ("Capital", 6, null), ("Coast", 5, null) },
                _ => new (string, int, int?)[] { ("Capital", 6, null), ("Coast", 5, null), ("Island", 2, 1) },
            };
            int iSeats = constituencies.Sum(c => c.OfficialSeats) + (sCase == "NumberOfSeats" ? 1 : 0);
            XDocument allocation = AdHocAllocation(sCase switch { "NoPrevious" => null, "LaterPrevious" => "2026-01-01", _ => "2022-01-01" }, iSeats, constituencies);
            XElement input = allocation.Root!.Element("Input")!;
            if (sCase == "Population") input.Element("Constituencies")!.Element("Constituency")!.AddFirst(new XElement("Population", 6000));
            if (sCase == "Basis") input.Add(new XElement("Basis", new XAttribute("Meaning", "Population")));
            if (sCase == "PreviousScheduled") input.AddFirst(new XElement("PreviousScheduledConstituencyAllocation", new XAttribute("Date", "2020-01-01")));
            if (sCase == "Method") input.Element("Method")!.Value = "Hamilton";
            List<(string FileName, XDocument Document)> files = new List<(string FileName, XDocument Document)> { (AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix, allocation) };
            files.AddRange(AdHocHistory());
            if (sCase == "Both") files.Add(("2022-01-01" + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, Allocation(12, ("Capital", 6000, null), ("Coast", 5000, null), ("Island", 1000, null))));
            (int iExitCode, string sError, _) = RunInFolder(files.ToArray());
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// validates that only an ad hoc constituency allocation file can have the AdHoc method
        /// </summary>
        [TestMethod]
        public void ValidateAdHocMethodNeedsAdHocFileName()
        {
            (int iExitCode, string sError, _) = RunInFolder((AllocationDate + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix, AdHocAllocation("2022-01-01", 13, ("Capital", 6, null), ("Coast", 5, null), ("Island", 2, 1))));
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, $"Method AdHoc is only for a file whose name ends in {ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix}");
        }

        /// <summary>
        /// validates the United States House after the 1870 census: the Act of May 30, 1872 gave 9 states 1 more
        /// Representative each on top of the 283 of the Act of February 2, 1872, and the apportionment of 1882, under the
        /// 1880 census, gave New York 34, 1 more than the 33 it had then and 2 more than the 32 of February 1872, and
        /// Colorado 1, as it had since its admission in 1876, so it changed since the scheduled apportionment of 1872
        /// but not since the ad hoc one of 1876
        /// </summary>
        [TestMethod]
        public void ValidateUnitedStates1872()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sFolder = Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "UnitedStates");
            (int iExitCode, string sError, _) = RunCountryAllocation(sFolder, "1873-03-04" + ApportionmentProgram.VersionSeparator + "2" + ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix);
            Assert.AreEqual(0, iExitCode, sError);
            (iExitCode, sError, XDocument doc) = RunCountryAllocation(sFolder, "1883-03-04" + V1 + ApportionmentProgram.ConstituencyAllocationFileSuffix);
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(1, InputConstituencyValue(doc, "New York", "Delta"));
            Assert.AreEqual(2, InputConstituencyValue(doc, "New York", "ScheduledAllocationDelta"));
            Assert.IsNull(InputConstituencyValue(doc, "Colorado", "Delta"));
            Assert.AreEqual(1, InputConstituencyValue(doc, "Colorado", "ScheduledAllocationDelta"));
            IEnumerable<XElement> constituencies = doc.Root!.Element("Input")!.Element("Constituencies")!.Elements("Constituency");
            Assert.AreEqual(325 - 293, constituencies.Sum(c => (int?)c.Element("Delta") ?? 0));
            Assert.AreEqual(325 - 283, constituencies.Sum(c => (int?)c.Element("ScheduledAllocationDelta") ?? 0));
        }

        private static string FileName(string sDate, int iVersion, bool bAdHoc = false) => sDate + ApportionmentProgram.VersionSeparator + iVersion + (bAdHoc ? ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix : ApportionmentProgram.ConstituencyAllocationFileSuffix);

        /// <summary>
        /// two versions taking effect on 2020-01-01: the scheduled one, 6 seats for the Capital and 4 for the Coast,
        /// and an ad hoc one after it giving the newly admitted Island 1 seat
        /// </summary>
        private static (string FileName, XDocument Document)[] VersionHistory()
        {
            XDocument adHoc = AdHocAllocation("2020-01-01", 11, ("Capital", 6, null), ("Coast", 4, null), ("Island", 1, 1));
            adHoc.Root!.Element("Input")!.Element("PreviousConstituencyAllocation")!.SetAttributeValue("Version", 1);
            return new[]
            {
                (FileName("2020-01-01", 1), Allocation(10, ("Capital", 6000, 6), ("Coast", 4000, 4))),
                (FileName("2020-01-01", 2, true), adHoc),
            };
        }

        /// <summary>
        /// validates versions of one date: a reference without a Version is to the date's last version, so the
        /// scheduled allocation of 2026-01-01 after them has Delta 1 for the Island since version 2, and
        /// ScheduledAllocationDelta 2 since version 1, and an election pointing to the date gets version 2's seats
        /// </summary>
        [TestMethod]
        public void ValidateVersionsOfOneDate()
        {
            XDocument allocation = LinkedAllocation("2020-01-01", "2020-01-01", 12, ("Capital", 6000, 6), ("Coast", 4000, 4), ("Island", 2000, 2));
            allocation.Root!.Element("Input")!.Element("PreviousScheduledConstituencyAllocation")!.SetAttributeValue("Version", 1);
            (int iExitCode, string sError, XDocument doc) = RunInFolder(new[] { (FileName(AllocationDate, 1), allocation) }.Concat(VersionHistory()).ToArray());
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(1, InputConstituencyValue(doc, "Island", "Delta"));
            Assert.AreEqual(2, InputConstituencyValue(doc, "Island", "ScheduledAllocationDelta"));

            (string FileName, XDocument Document)[] history = VersionHistory();
            (iExitCode, sError, _) = RunInFolder(new[] { history[1] }.Concat(history.Take(1)).ToArray());
            Assert.AreEqual(0, iExitCode, sError);

            FakeElection e = new FakeElection
            {
                Method = FakeElection.SainteLague,
                Constituencies = { new FakeConstituency("Capital", 6, P(Liberals, 600), P(Conservatives, 400)), new FakeConstituency("Coast", 4, P(Liberals, 300), P(Conservatives, 500)), new FakeConstituency("Island", 1, P(Liberals, 100), P(Conservatives, 50)) },
            };
            XDocument election = e.ToXml();
            election.Root!.Element("Input")!.Add(new XElement("ConstituencyAllocation", new XAttribute("Date", "2020-01-01")));
            FakeElectionResult r = FakeElection.Run(election, history);
            Assert.AreEqual(0, r.ExitCode, r.Error);
        }

        /// <summary>
        /// validates what's wrong with the versions of a constituency allocation, an ad hoc version 2 of 2020-01-01
        /// giving the Island 1 seat
        /// </summary>
        [TestMethod]
        [DataRow("EarlierDate", "PreviousConstituencyAllocation has to be 2020-01-01-v1, the version before this one, not 2019-01-01-v1")]
        [DataRow("SameVersion", "PreviousConstituencyAllocation has to be 2020-01-01-v1, the version before this one, not 2020-01-01-v2")]
        [DataRow("MissingVersion", "there's no .constituencyallocation.xml or .constituencyallocation.adhoc.xml constituency allocation for 2020-01-01-v3")]
        [DataRow("ZeroVersion", "Version for PreviousConstituencyAllocation has to be 1 or more, not \"0\"")]
        [DataRow("NoVersionInName", "the name of a constituency allocation file has to start with the date it took effect, written yyyy-MM-dd, then -v and its version")]
        public void ValidateVersionErrors(string sCase, string sExpectedError)
        {
            (string FileName, XDocument Document)[] history = VersionHistory();
            XElement previous = history[1].Document.Root!.Element("Input")!.Element("PreviousConstituencyAllocation")!;
            switch (sCase)
            {
                case "EarlierDate": previous.SetAttributeValue("Date", "2019-01-01"); break;
                case "SameVersion": previous.SetAttributeValue("Version", 2); break;
                case "MissingVersion": previous.SetAttributeValue("Version", 3); break;
                case "ZeroVersion": previous.SetAttributeValue("Version", 0); break;
                case "NoVersionInName": history[1].FileName = "2020-01-01" + ApportionmentProgram.ConstituencyAllocationAdHocFileSuffix; break;
            }
            (int iExitCode, string sError, _) = RunInFolder(new[] { history[1], history[0], (FileName("2019-01-01", 1), Allocation(10, ("Capital", 6000, 6), ("Coast", 4000, 4))) });
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// validates that a scheduled version 2 or more needs a PreviousConstituencyAllocation, pointing to version 1
        /// </summary>
        [TestMethod]
        public void ValidateLaterVersionNeedsPrevious()
        {
            (int iExitCode, string sError, _) = RunInFolder((FileName(AllocationDate, 2), Allocation(10, ("Capital", 6000, 6), ("Coast", 4000, 4))));
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, "version 2 needs PreviousConstituencyAllocation, pointing to version 1");
        }

        /// <summary>
        /// validates the optional LawEnacted element, when the law a constituency allocation comes from was enacted,
        /// which can't be after 2026-01-01, when it took effect, for a scheduled allocation and an ad hoc one
        /// </summary>
        [TestMethod]
        [DataRow(false, "2025-06-30", null)]
        [DataRow(false, "2026-01-01", null)]
        [DataRow(false, "2026-01-02", "LawEnacted can't be after 2026-01-01, when this constituency allocation took effect, not 2026-01-02")]
        [DataRow(false, "2026-1-1", "LawEnacted has to be a date written yyyy-MM-dd, not \"2026-1-1\"")]
        [DataRow(true, "2025-06-30", null)]
        [DataRow(true, "2026-01-02", "LawEnacted can't be after 2026-01-01, when this constituency allocation took effect, not 2026-01-02")]
        public void ValidateLawEnacted(bool bAdHoc, string sLawEnacted, string? sExpectedError)
        {
            XDocument allocation = bAdHoc
                ? AdHocAllocation("2022-01-01", 13, ("Capital", 6, null), ("Coast", 5, null), ("Island", 2, 1))
                : Allocation(10, ("Capital", 6000, 6), ("Coast", 4000, 4));
            allocation.Root!.Element("Input")!.AddFirst(new XElement("LawEnacted", sLawEnacted));
            (int iExitCode, string sError, _) = RunInFolder(new[] { (FileName(AllocationDate, 1, bAdHoc), allocation) }.Concat(AdHocHistory()).ToArray());
            if (sExpectedError == null)
            {
                Assert.AreEqual(0, iExitCode, sError);
            }
            else
            {
                Assert.AreEqual(1, iExitCode);
                StringAssert.Contains(sError, sExpectedError);
            }
        }

        /// <summary>
        /// validates fixed seats with methods that share every seat by population: the Island gets 2 seats outside
        /// the sharing and has no population, and the other 10 of the 12 go 6 to the Capital and 4 to the Coast
        /// </summary>
        [TestMethod]
        [DataRow("Webster")]
        [DataRow("Huntington-Hill")]
        [DataRow("Hamilton")]
        [DataRow("Hamilton with majority fractions")]
        public void ValidateFixedSeatsSharingByPopulation(string sMethod)
        {
            XDocument allocation = Allocation(12, ("Capital", 6000, 6), ("Coast", 4000, 4));
            XElement input = allocation.Root!.Element("Input")!;
            input.Element("Method")!.Value = sMethod;
            input.Element("Constituencies")!.AddFirst(new XElement("Constituency", new XAttribute("Name", "Island"), new XElement("FixedSeats", 2), new XElement("OfficialSeats", 2)));
            (int iExitCode, string sError, XDocument doc) = RunAllocation(allocation);
            Assert.AreEqual(0, iExitCode, sError);
            XElement island = OutputConstituency(doc, "Island");
            Assert.AreEqual(2, (int)island.Attribute("FixedSeats")!);
            Assert.AreEqual(2, (int)island.Attribute("Seats")!);
            Assert.IsNull(island.Attribute("PopulationPerSeat"));
            XElement output = doc.Root!.Element("Output")!;
            Assert.AreEqual(12, (int)output.Element("NumberOfSeats")!);
            Assert.AreEqual(10000L, (long)output.Element("Population")!);
            //the fixed one goes last in the saved input
            Assert.AreEqual("Island", (string)doc.Root!.Element("Input")!.Element("Constituencies")!.Elements("Constituency").Last().Attribute("Name")!);
        }

        /// <summary>
        /// validates that with a method sharing every seat by population a constituency with FixedSeats can't have a
        /// Population
        /// </summary>
        [TestMethod]
        public void ValidateFixedSeatsWithoutPopulation()
        {
            XDocument allocation = Allocation(12, ("Capital", 6000, 6), ("Coast", 4000, 4), ("Island", 500, 2));
            XElement input = allocation.Root!.Element("Input")!;
            input.Element("Method")!.Value = "Webster";
            input.Element("Constituencies")!.Elements("Constituency").Last().Add(new XElement("FixedSeats", 2));
            (int iExitCode, string sError, _) = RunAllocation(allocation);
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, "Constituency Island has FixedSeats, so it isn't shared seats by population and can't have a Population with Webster");
        }

        /// <summary>
        /// validates the United States House under the 1910 census: New Mexico, admitted in January 1912 with 2
        /// Representatives, had 1 from 1913 under the Act of August 8, 1911, which gave it and Arizona 1 each outside
        /// the 433 shared out by population, making 435
        /// </summary>
        [TestMethod]
        public void ValidateUnitedStates1913()
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sFolder = Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "UnitedStates");
            (int iExitCode, string sError, XDocument doc) = RunCountryAllocation(sFolder, FileName("1913-03-04", 1));
            Assert.AreEqual(0, iExitCode, sError);
            Assert.AreEqual(435, (int)doc.Root!.Element("Output")!.Element("NumberOfSeats")!);
            Assert.AreEqual(-1, InputConstituencyValue(doc, "New Mexico", "Delta"));
            Assert.AreEqual(1, InputConstituencyValue(doc, "New Mexico", "ScheduledAllocationDelta"));
            Assert.IsNull(InputConstituencyValue(doc, "Arizona", "Delta"));
            Assert.AreEqual(1, InputConstituencyValue(doc, "Arizona", "ScheduledAllocationDelta"));
        }
    }
}
