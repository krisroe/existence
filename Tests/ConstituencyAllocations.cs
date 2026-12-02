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
            XDocument allocation = XDocument.Load(Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "CyprusNorthTurkish", "2026-10-10.constituencyallocation.xml"));
            (int iExitCode, string sError, XDocument doc) = RunAllocation(allocation);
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
        [DataRow("Method", "D'Hondt", "Method for a constituency allocation can only be Hare, not \"D'Hondt\"")]
        [DataRow("Basis", "Voters", "Meaning for Basis can only be Population, CitizenPopulation, RegisteredVoters, not \"Voters\"")]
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
        /// validates that an election can only point to a constituency allocation when it has constituencies
        /// </summary>
        [TestMethod]
        public void ValidateConstituencyAllocationNeedsConstituencies()
        {
            FakeElection e = new FakeElection { Constituencies = { new FakeConstituency("Capital", 5, P(Liberals, 500), P(Conservatives, 400)) } };
            XDocument election = e.ToSingleDistrictXml();
            election.Root!.Element("Input")!.Add(new XElement("ConstituencyAllocation", new XAttribute("Date", AllocationDate)));
            FakeElectionResult r = FakeElection.Run(election);
            Assert.AreEqual(1, r.ExitCode);
            StringAssert.Contains(r.Error, "ConstituencyAllocation is only for Constituencies");
        }
    }
}
