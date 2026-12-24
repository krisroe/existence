using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ApportionmentProgram = CalculateParliamentaryApportionment.Program;

namespace Existence.Tests
{
    /// <summary>
    /// tests constituency election files, United States presidential elections whose constituencies give the
    /// candidates electoral votes that come from a constituency allocation
    /// </summary>
    [TestClass]
    public class PresidentialElectionTest
    {
        private const string AllocationFileName = "2026-01-01" + ApportionmentProgram.VersionSeparator + "1" + ApportionmentProgram.ConstituencyAllocationFileSuffix;
        private const string ElectionFileName = "2026-11-03" + ApportionmentProgram.ConstituencyElectionFileSuffix;

        /// <summary>
        /// 10 seats, 6 for the Capital and 4 for the Coast, by the Hare quota
        /// </summary>
        private static XDocument Allocation()
        {
            return new XDocument(new XElement("ConstituencyAllocation", new XElement("Input",
                new XElement("Method", "Hare"),
                new XElement("NumberOfSeats", 10),
                new XElement("Basis", new XAttribute("Meaning", "Population")),
                new XElement("Constituencies",
                    new XElement("Constituency", new XAttribute("Name", "Capital"), new XElement("Population", 6000), new XElement("OfficialSeats", 6)),
                    new XElement("Constituency", new XAttribute("Name", "Coast"), new XElement("Population", 4000), new XElement("OfficialSeats", 4))))));
        }

        /// <summary>
        /// an election with 17 electoral votes: the Capital's 8 and the Coast's 6, their seats plus 2 each, and the
        /// Federal District's 3. The Republican gets 10, the Capital's 8 and 2 of the Coast's, and the Democrat 7
        /// </summary>
        private static XDocument Election()
        {
            return new XDocument(new XElement("ConstituencyElection", new XElement("Input",
                new XElement("ConstituencyAllocation", new XAttribute("Date", "2026-01-01")),
                new XElement("ElectoralVotes", new XAttribute("AddedToEachConstituency", 2)),
                new XElement("OtherConstituency", new XAttribute("Name", "Federal District"), new XAttribute("Votes", 3), new XAttribute("NoMoreThanLeast", true)),
                new XElement("Candidates",
                    new XElement("Candidate", new XAttribute("Name", "TrumpDonald"), new XAttribute("RunningMate", "VanceJD"), new XAttribute("Party", "Republican"), new XAttribute("ConstituencyVotes", 10), new XAttribute("ElectorVotes", 10), new XAttribute("WonPopularVote", true)),
                    new XElement("Candidate", new XAttribute("Name", "HarrisKamala"), new XAttribute("RunningMate", "WalzTim"), new XAttribute("Party", "Democratic"), new XAttribute("ConstituencyVotes", 7), new XAttribute("ElectorVotes", 7))),
                new XElement("Constituencies",
                    new XElement("Constituency", new XAttribute("Name", "Capital"), new XAttribute("Republican", 8)),
                    new XElement("Constituency", new XAttribute("Name", "Coast"), new XAttribute("Democratic", 4), new XAttribute("Republican", 2)),
                    new XElement("Constituency", new XAttribute("Name", "Federal District"), new XAttribute("Democratic", 3))))));
        }

        private static XElement Candidate(XDocument election, string sName) => election.Descendants("Candidate").Single(c => (string)c.Attribute("Name")! == sName);

        private static XElement Constituency(XDocument election, string sName) => election.Descendants("Constituency").Single(c => (string)c.Attribute("Name")! == sName);

        /// <summary>
        /// runs the program on an election file in a folder with the constituency allocation
        /// </summary>
        /// <returns>the exit code and what was written to standard error</returns>
        private static (int ExitCode, string Error) Run(XDocument election, string sFileName = ElectionFileName)
        {
            string sFolder = Path.Combine(Path.GetTempPath(), $"Fakeland-{Guid.NewGuid():N}");
            Directory.CreateDirectory(sFolder);
            TextWriter original = Console.Error;
            StringWriter error = new StringWriter();
            try
            {
                Allocation().Save(Path.Combine(sFolder, AllocationFileName));
                string sPath = Path.Combine(sFolder, sFileName);
                election.Save(sPath);
                Console.SetError(error);
                int iExitCode = ApportionmentProgram.Main(new[] { sPath });
                Assert.IsTrue(XNode.DeepEquals(election, XDocument.Load(sPath)), "the program changed the file");
                return (iExitCode, error.ToString());
            }
            finally
            {
                Console.SetError(original);
                Directory.Delete(sFolder, true);
            }
        }

        /// <summary>
        /// validates an election whose constituencies and candidates add up
        /// </summary>
        [TestMethod]
        public void ValidateConstituencyElection()
        {
            (int iExitCode, string sError) = Run(Election());
            Assert.AreEqual(0, iExitCode, sError);
        }

        /// <summary>
        /// validates a faithless elector: one of the Republican's electors, in the Capital, votes for someone who
        /// wasn't running, who has ElectorVotes but no ConstituencyVotes or Party
        /// </summary>
        [TestMethod]
        public void ValidateFaithlessElector()
        {
            XDocument election = Election();
            Candidate(election, "TrumpDonald").Attribute("ElectorVotes")!.Value = "9";
            election.Descendants("Candidates").Single().Add(new XElement("Candidate", new XAttribute("Name", "PowellColin"), new XAttribute("ElectorVotes", 1)));
            Constituency(election, "Capital").Add(new XAttribute("FaithlessElectors", 1));
            (int iExitCode, string sError) = Run(election);
            Assert.AreEqual(0, iExitCode, sError);
        }

        /// <summary>
        /// validates an elector abstaining: one of the Federal District's electors votes for no one, which counts
        /// for the Democrat in the district but not in the Democrat's ElectorVotes
        /// </summary>
        [TestMethod]
        public void ValidateElectorAbstention()
        {
            XDocument election = Election();
            Candidate(election, "HarrisKamala").Attribute("ElectorVotes")!.Value = "6";
            Constituency(election, "Federal District").Add(new XAttribute("ElectorAbstentions", 1));
            (int iExitCode, string sError) = Run(election);
            Assert.AreEqual(0, iExitCode, sError);
        }

        /// <summary>
        /// validates unpledged electors: the Coast chooses 2 of its 6 electors pledged to no one, who vote for someone
        /// who wasn't running, so the Coast gives the Democrat 4 and the Democrat has 2 fewer ConstituencyVotes
        /// </summary>
        [TestMethod]
        public void ValidateUnpledgedElectors()
        {
            XDocument election = Election();
            Constituency(election, "Coast").ReplaceAttributes(new XAttribute("Name", "Coast"), new XAttribute("Democratic", 4), new XAttribute("UnpledgedElectors", 2));
            Candidate(election, "TrumpDonald").Attribute("ConstituencyVotes")!.Value = "8";
            Candidate(election, "TrumpDonald").Attribute("ElectorVotes")!.Value = "8";
            election.Descendants("Candidates").Single().Add(new XElement("Candidate", new XAttribute("Name", "ByrdHarry"), new XAttribute("ElectorVotes", 2)));
            (int iExitCode, string sError) = Run(election);
            Assert.AreEqual(0, iExitCode, sError);
        }

        /// <summary>
        /// validates disputed votes: all of the Coast's 6 are disputed, still counted as Congress counted them
        /// </summary>
        [TestMethod]
        public void ValidateDisputedConstituencyVotes()
        {
            XDocument election = Election();
            Constituency(election, "Coast").Add(new XAttribute("DisputedConstituencyVotes", 6));
            (int iExitCode, string sError) = Run(election);
            Assert.AreEqual(0, iExitCode, sError);
        }

        /// <summary>
        /// validates a United States presidential election against the constituency allocation its electoral votes
        /// come from, without changing it
        /// </summary>
        [TestMethod]
        [DataRow("1876-11-07", "HayesRutherford", 2, 0, null)]
        [DataRow("1880-11-02", "GarfieldJames", 2, 0, null)]
        [DataRow("1884-11-04", "ClevelandGrover", 2, 0, null)]
        [DataRow("1888-11-06", "HarrisonBenjamin", 2, 0, "ClevelandGrover")]
        [DataRow("1892-11-08", "ClevelandGrover", 3, 0, "HarrisonBenjamin")]
        [DataRow("1896-11-03", "McKinleyWilliam", 2, 0, null)]
        [DataRow("1900-11-06", "McKinleyWilliam", 2, 0, "McKinleyWilliam")]
        [DataRow("1904-11-08", "RooseveltTheodore", 2, 0, "RooseveltTheodore")]
        [DataRow("1908-11-03", "TaftWilliam", 2, 0, null)]
        [DataRow("1912-11-05", "WilsonWoodrow", 3, 0, "TaftWilliam")]
        [DataRow("1916-11-07", "WilsonWoodrow", 2, 0, "WilsonWoodrow")]
        [DataRow("1920-11-02", "HardingWarren", 2, 0, null)]
        [DataRow("1924-11-04", "CoolidgeCalvin", 3, 0, "CoolidgeCalvin")]
        [DataRow("1928-11-06", "HooverHerbert", 2, 0, null)]
        [DataRow("1932-11-08", "RooseveltFranklin", 2, 0, "HooverHerbert")]
        [DataRow("1936-11-03", "RooseveltFranklin", 2, 0, "RooseveltFranklin")]
        [DataRow("1940-11-05", "RooseveltFranklin", 2, 0, "RooseveltFranklin")]
        [DataRow("1944-11-07", "RooseveltFranklin", 2, 0, "RooseveltFranklin")]
        [DataRow("1948-11-02", "TrumanHarry", 3, 0, "TrumanHarry")]
        [DataRow("1952-11-04", "EisenhowerDwight", 2, 0, null)]
        [DataRow("1956-11-06", "EisenhowerDwight", 3, 0, "EisenhowerDwight")]
        [DataRow("1960-11-08", "KennedyJohn", 3, 0, null)]
        [DataRow("1964-11-03", "JohnsonLyndon", 2, 0, "JohnsonLyndon")]
        [DataRow("1968-11-05", "NixonRichard", 3, 0, null)]
        [DataRow("1972-11-07", "NixonRichard", 3, 0, "NixonRichard")]
        [DataRow("1976-11-02", "CarterJimmy", 3, 0, "FordGerald")]
        [DataRow("1980-11-04", "ReaganRonald", 2, 0, "CarterJimmy")]
        [DataRow("1984-11-06", "ReaganRonald", 2, 0, "ReaganRonald")]
        [DataRow("1988-11-08", "BushGeorgeHW", 3, 0, null)]
        [DataRow("1992-11-03", "ClintonBill", 2, 0, "BushGeorgeHW")]
        [DataRow("1996-11-05", "ClintonBill", 2, 0, "ClintonBill")]
        [DataRow("2000-11-07", "BushGeorgeW", 2, 1, null)]
        [DataRow("2004-11-02", "BushGeorgeW", 3, 0, "BushGeorgeW")]
        [DataRow("2008-11-04", "ObamaBarack", 2, 0, null)]
        [DataRow("2012-11-06", "ObamaBarack", 2, 0, "ObamaBarack")]
        [DataRow("2016-11-08", "TrumpDonald", 7, 0, null)]
        [DataRow("2020-11-03", "BidenJoe", 2, 0, "TrumpDonald")]
        [DataRow("2024-11-05", "TrumpDonald", 2, 0, null)]
        public void ValidateUnitedStates(string sDate, string sWinner, int iCandidates, int iAbstentions, string? sIncumbent)
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sPath = Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "UnitedStates", sDate + ApportionmentProgram.ConstituencyElectionFileSuffix);
            string sBefore = File.ReadAllText(sPath);
            TextWriter original = Console.Error;
            StringWriter error = new StringWriter();
            try
            {
                Console.SetError(error);
                Assert.AreEqual(0, ApportionmentProgram.Main(new[] { sPath }), error.ToString());
            }
            finally
            {
                Console.SetError(original);
            }
            Assert.AreEqual(sBefore, File.ReadAllText(sPath));
            XDocument election = XDocument.Load(sPath);
            int iYear = int.Parse(sDate[..4]);
            Assert.AreEqual(iYear < 1892 ? 38 : iYear < 1896 ? 44 : iYear < 1908 ? 45 : iYear < 1912 ? 46 : iYear < 1960 ? 48 : iYear < 1964 ? 50 : 51, election.Descendants("Constituency").Count());
            Assert.AreEqual(sWinner, (string)election.Descendants("Candidate").First().Attribute("Name")!);
            Assert.AreEqual(iCandidates, election.Descendants("Candidate").Count());
            Assert.AreEqual(iAbstentions, election.Descendants("Constituency").Sum(c => (int?)c.Attribute("ElectorAbstentions") ?? 0));
            Assert.AreEqual(sIncumbent, (string?)election.Descendants("Candidate").SingleOrDefault(c => (bool?)c.Attribute("Incumbent") ?? false)?.Attribute("Name"));
            foreach (XElement ticket in election.Descendants("Candidate").Where(c => c.Attribute("ConstituencyVotes") != null)) Assert.IsNotNull(ticket.Attribute("RunningMate"), (string)ticket.Attribute("Name")!);
        }

        /// <summary>
        /// validates the errors of a constituency election
        /// </summary>
        [TestMethod]
        [DataRow("UnknownName", "Candidate TrumpDonaldJ isn't in UnitedStatesPoliticians")]
        [DataRow("UnknownParty", "Candidate TrumpDonald's Party Moose isn't in PoliticalParties")]
        [DataRow("ConstituencyVotesWithoutParty", "Candidate TrumpDonald has ConstituencyVotes, so it needs a Party")]
        [DataRow("SameParty", "Candidates TrumpDonald and HarrisKamala can't both have ConstituencyVotes for Republican")]
        [DataRow("NoVotesAtAll", "Candidate PowellColin has to have ElectorVotes of 1 or more without ConstituencyVotes, not 0")]
        [DataRow("CandidateOrder", "the candidates have to be listed by ElectorVotes, most first, so Candidate TrumpDonald goes earlier")]
        [DataRow("UnknownRunningMate", "Candidate TrumpDonald's RunningMate VanceJ isn't in UnitedStatesPoliticians")]
        [DataRow("RunningMateWithoutConstituencyVotes", "Candidate PowellColin has a RunningMate, so it needs ConstituencyVotes")]
        [DataRow("OwnRunningMate", "Candidate TrumpDonald can't be its own RunningMate")]
        [DataRow("SharedRunningMate", "Candidates TrumpDonald and HarrisKamala can't both have VanceJD as RunningMate")]
        [DataRow("TwoIncumbents", "Candidates TrumpDonald and HarrisKamala can't both have Incumbent true")]
        [DataRow("TwoPopularVoteWinners", "Candidates TrumpDonald and HarrisKamala can't both have WonPopularVote true")]
        [DataRow("ElectorVotesTotal", "the candidates' ElectorVotes add up to 16, but there are 17 electoral votes")]
        [DataRow("ConstituencyVotesTotal", "the candidates' ConstituencyVotes add up to 18, but there are 17 electoral votes")]
        [DataRow("AbstentionNotCounted", "the candidates' ElectorVotes add up to 17 and the constituencies' ElectorAbstentions to 1, but there are 17 electoral votes")]
        [DataRow("AbstentionsTooMany", "Constituency Federal District has to have ElectorAbstentions of 1 to its 3 electoral votes, not 4, or leave it out")]
        [DataRow("AbstentionsZero", "Constituency Federal District has to have ElectorAbstentions of 1 to its 3 electoral votes, not 0, or leave it out")]
        [DataRow("UnpledgedNotCounted", "Constituency Coast gives 6 votes and has 2 UnpledgedElectors, but it has 6 electoral votes")]
        [DataRow("UnpledgedTotal", "the candidates' ConstituencyVotes add up to 17 and the constituencies' UnpledgedElectors to 2, but there are 17 electoral votes")]
        [DataRow("UnpledgedTooMany", "Constituency Coast has to have UnpledgedElectors of 1 to its 6 electoral votes, not 7, or leave it out")]
        [DataRow("FaithlessNotMarked", "the candidates' votes show at least 1 faithless electors, but the constituencies' FaithlessElectors add up to 0")]
        [DataRow("FaithlessSwitchNotMarked", "the candidates' votes show at least 1 faithless electors, but the constituencies' FaithlessElectors add up to 0")]
        [DataRow("FaithlessTooMany", "Constituency Federal District has 2 FaithlessElectors and 2 ElectorAbstentions, more than its 3 pledged electors")]
        [DataRow("FaithlessZero", "Constituency Capital has to have FaithlessElectors of 1 to its 8 electoral votes, not 0, or leave it out")]
        [DataRow("DisputedTooMany", "Constituency Coast has to have DisputedConstituencyVotes of 1 to its 6 electoral votes, not 7, or leave it out")]
        [DataRow("DisputedZero", "Constituency Coast has to have DisputedConstituencyVotes of 1 to its 6 electoral votes, not 0, or leave it out")]
        [DataRow("ConstituencyTotal", "Constituency Capital gives 7 votes, but it has 8 electoral votes")]
        [DataRow("PartyOrder", "Constituency Coast has to list its parties by votes, most first, and alphabetically when equal, so Democratic goes before Republican")]
        [DataRow("TieOrder", "Constituency Coast has to list its parties by votes, most first, and alphabetically when equal, so Democratic goes before Republican")]
        [DataRow("PartyWithoutCandidate", "Constituency Coast gives votes to Libertarian, which isn't the Party of a Candidate with ConstituencyVotes")]
        [DataRow("ZeroPartyVotes", "Constituency Capital gives Democratic 0 votes, but it leaves out a party it gives none")]
        [DataRow("UnknownConstituency", "Constituency Island isn't in the constituency allocation of 2026-01-01-v1 or an OtherConstituency")]
        [DataRow("MissingConstituency", "the election doesn't have Coast, which has electoral votes")]
        [DataRow("PartyVotes", "Candidate TrumpDonald has ConstituencyVotes of 11, but the constituencies give Republican 10")]
        [DataRow("MoreThanLeast", "OtherConstituency Federal District has 7 votes, more than the 6 of the constituency with the fewest in the constituency allocation of 2026-01-01-v1")]
        [DataRow("OtherAlreadyAllocated", "OtherConstituency Coast is already in the constituency allocation of 2026-01-01-v1 or another OtherConstituency")]
        [DataRow("NoAddedVotes", "AddedToEachConstituency")]
        [DataRow("WrongTop", "a constituency election file has to have a ConstituencyElection element at the top, not Election")]
        public void ValidateConstituencyElectionErrors(string sCase, string sExpectedError)
        {
            XDocument election = Election();
            XElement trump = Candidate(election, "TrumpDonald");
            XElement harris = Candidate(election, "HarrisKamala");
            XElement coast = Constituency(election, "Coast");
            XElement other = election.Descendants("OtherConstituency").Single();
            switch (sCase)
            {
                case "UnknownName": trump.Attribute("Name")!.Value = "TrumpDonaldJ"; break;
                case "UnknownParty": trump.Attribute("Party")!.Value = "Moose"; break;
                case "ConstituencyVotesWithoutParty": trump.Attribute("Party")!.Remove(); break;
                case "SameParty": harris.Attribute("Party")!.Value = "Republican"; break;
                case "NoVotesAtAll": election.Descendants("Candidates").Single().Add(new XElement("Candidate", new XAttribute("Name", "PowellColin"), new XAttribute("ElectorVotes", 0))); break;
                case "CandidateOrder": trump.Remove(); election.Descendants("Candidates").Single().Add(trump); break;
                case "UnknownRunningMate": trump.SetAttributeValue("RunningMate", "VanceJ"); break;
                case "RunningMateWithoutConstituencyVotes": election.Descendants("Candidates").Single().Add(new XElement("Candidate", new XAttribute("Name", "PowellColin"), new XAttribute("RunningMate", "KempJack"), new XAttribute("ElectorVotes", 0))); break;
                case "OwnRunningMate": trump.SetAttributeValue("RunningMate", "TrumpDonald"); break;
                case "SharedRunningMate": trump.SetAttributeValue("RunningMate", "VanceJD"); harris.SetAttributeValue("RunningMate", "VanceJD"); break;
                case "TwoIncumbents": trump.SetAttributeValue("Incumbent", true); harris.SetAttributeValue("Incumbent", true); break;
                case "TwoPopularVoteWinners": harris.SetAttributeValue("WonPopularVote", true); break;
                case "ElectorVotesTotal": trump.Attribute("ElectorVotes")!.Value = "9"; break;
                case "ConstituencyVotesTotal": trump.Attribute("ConstituencyVotes")!.Value = "11"; break;
                case "AbstentionNotCounted": Constituency(election, "Federal District").Add(new XAttribute("ElectorAbstentions", 1)); break;
                case "AbstentionsTooMany": Constituency(election, "Federal District").Add(new XAttribute("ElectorAbstentions", 4)); break;
                case "AbstentionsZero": Constituency(election, "Federal District").Add(new XAttribute("ElectorAbstentions", 0)); break;
                case "UnpledgedNotCounted": coast.Add(new XAttribute("UnpledgedElectors", 2)); break;
                case "UnpledgedTotal": coast.ReplaceAttributes(new XAttribute("Name", "Coast"), new XAttribute("Democratic", 4), new XAttribute("UnpledgedElectors", 2)); break;
                case "UnpledgedTooMany": coast.Add(new XAttribute("UnpledgedElectors", 7)); break;
                case "FaithlessNotMarked": trump.Attribute("ElectorVotes")!.Value = "9"; election.Descendants("Candidates").Single().Add(new XElement("Candidate", new XAttribute("Name", "PowellColin"), new XAttribute("ElectorVotes", 1))); break;
                case "FaithlessSwitchNotMarked": trump.Attribute("ElectorVotes")!.Value = "9"; harris.Attribute("ElectorVotes")!.Value = "8"; break;
                case "FaithlessTooMany": harris.Attribute("ElectorVotes")!.Value = "5"; Constituency(election, "Federal District").Add(new XAttribute("ElectorAbstentions", 2), new XAttribute("FaithlessElectors", 2)); break;
                case "FaithlessZero": Constituency(election, "Capital").Add(new XAttribute("FaithlessElectors", 0)); break;
                case "DisputedTooMany": coast.Add(new XAttribute("DisputedConstituencyVotes", 7)); break;
                case "DisputedZero": coast.Add(new XAttribute("DisputedConstituencyVotes", 0)); break;
                case "ConstituencyTotal": Constituency(election, "Capital").Attribute("Republican")!.Value = "7"; break;
                case "PartyOrder": coast.ReplaceAttributes(new XAttribute("Name", "Coast"), new XAttribute("Republican", 2), new XAttribute("Democratic", 4)); break;
                case "TieOrder": coast.ReplaceAttributes(new XAttribute("Name", "Coast"), new XAttribute("Republican", 3), new XAttribute("Democratic", 3)); break;
                case "PartyWithoutCandidate": coast.ReplaceAttributes(new XAttribute("Name", "Coast"), new XAttribute("Democratic", 4), new XAttribute("Libertarian", 2)); break;
                case "ZeroPartyVotes": Constituency(election, "Capital").Add(new XAttribute("Democratic", 0)); break;
                case "UnknownConstituency": coast.AddAfterSelf(new XElement("Constituency", new XAttribute("Name", "Island"), new XAttribute("Republican", 1))); break;
                case "MissingConstituency": coast.Remove(); break;
                case "PartyVotes": trump.Attribute("ConstituencyVotes")!.Value = "11"; harris.Attribute("ConstituencyVotes")!.Value = "6"; break;
                case "MoreThanLeast": other.Attribute("Votes")!.Value = "7"; break;
                case "OtherAlreadyAllocated": other.Attribute("Name")!.Value = "Coast"; break;
                case "NoAddedVotes": election.Descendants("ElectoralVotes").Single().Attribute("AddedToEachConstituency")!.Remove(); break;
                case "WrongTop": election.Root!.Name = "Election"; break;
                default: Assert.Fail($"unknown case {sCase}"); break;
            }
            (int iExitCode, string sError) = Run(election);
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, sExpectedError);
        }

        /// <summary>
        /// validates the 1876 United States presidential election as it was and its alternates: without the Act of May
        /// 30, 1872, Hayes and Tilden tie, and with the 292 seats apportioned by Hamilton's method, Tilden wins
        /// </summary>
        [TestMethod]
        [DataRow("1876-11-07.constituencyelection.xml", 185, 184)]
        [DataRow("1876-11-07.constituencyelection.alternate.without-may-1872-act.xml", 180, 180)]
        [DataRow("1876-11-07.constituencyelection.alternate.hamilton-292seats.xml", 184, 185)]
        public void ValidateUnitedStates1876(string sFileName, int iHayes, int iTilden)
        {
            string? sDirectory = AppContext.BaseDirectory;
            while (sDirectory != null && !Directory.Exists(Path.Combine(sDirectory, "CalculateParliamentaryApportionment"))) sDirectory = Path.GetDirectoryName(sDirectory);
            Assert.IsNotNull(sDirectory, "couldn't find the CalculateParliamentaryApportionment folder");
            string sPath = Path.Combine(sDirectory, "CalculateParliamentaryApportionment", "CountryLikeThings", "UnitedStates", sFileName);
            string sBefore = File.ReadAllText(sPath);
            TextWriter original = Console.Error;
            StringWriter error = new StringWriter();
            try
            {
                Console.SetError(error);
                Assert.AreEqual(0, ApportionmentProgram.Main(new[] { sPath }), error.ToString());
            }
            finally
            {
                Console.SetError(original);
            }
            Assert.AreEqual(sBefore, File.ReadAllText(sPath));
            XDocument election = XDocument.Load(sPath);
            Assert.AreEqual(iHayes, (int)Candidate(election, "HayesRutherford").Attribute("ElectorVotes")!);
            Assert.AreEqual(iTilden, (int)Candidate(election, "TildenSamuel").Attribute("ElectorVotes")!);
        }

        /// <summary>
        /// validates an alternate constituency election's name, and that only it can point to an alternate
        /// constituency allocation, which needs a version and has to exist
        /// </summary>
        [TestMethod]
        [DataRow("2026-11-03.constituencyelection.alternate.what-if.xml", null, null, null)]
        [DataRow("2026-11-03.constituencyelection.alternate.what-if.xml", "made-up", "1", "there's no alternate constituency allocation 2026-01-01-v1.constituencyallocation.alternate.made-up.xml")]
        [DataRow("2026-11-03.constituencyelection.alternate.what-if.xml", "made-up", null, "ConstituencyAllocation with an Alternate attribute needs a Version attribute")]
        [DataRow("2026-11-03.constituencyelection.xml", "made-up", "1", "only an alternate constituency election's ConstituencyAllocation can have an Alternate attribute")]
        [DataRow("2026-11.constituencyelection.alternate.what-if.xml", null, null, "the name of a constituency election file has to be the date of the election")]
        public void ValidateAlternateConstituencyElection(string sFileName, string? sAlternate, string? sVersion, string? sExpectedError)
        {
            XDocument election = Election();
            XElement reference = election.Descendants("ConstituencyAllocation").Single();
            if (sAlternate != null) reference.Add(new XAttribute("Alternate", sAlternate));
            if (sVersion != null) reference.Add(new XAttribute("Version", sVersion));
            (int iExitCode, string sError) = Run(election, sFileName);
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
        /// validates that a constituency election file's name has to be a date
        /// </summary>
        [TestMethod]
        public void ValidateConstituencyElectionFileName()
        {
            (int iExitCode, string sError) = Run(Election(), "2026-11" + ApportionmentProgram.ConstituencyElectionFileSuffix);
            Assert.AreEqual(1, iExitCode);
            StringAssert.Contains(sError, "the name of a constituency election file has to be the date of the election, written yyyy-MM-dd, then .constituencyelection.xml, or .constituencyelection.alternate. and a description and .xml, not 2026-11.constituencyelection.xml");
        }
    }
}
