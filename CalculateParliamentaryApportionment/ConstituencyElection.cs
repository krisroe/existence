using Existence.Earth.Countries.UnitedStates;
using Existence.Earth.Human.Politics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace CalculateParliamentaryApportionment
{
    /// <summary>
    /// checks a constituency election file, a United States presidential election, whose name is the date of the
    /// election, written yyyy-MM-dd, then <see cref="ConstituencyElectionFileSuffix"/>. Each constituency, a state,
    /// gives its electoral votes to the parties of the candidates who won them, and the file records where the votes
    /// should have gone as well as what the electors did. Its top element is ConstituencyElection, and its Input
    /// element has:
    ///  a ConstituencyAllocation element, whose Date attribute and optional Version attribute name the constituency
    ///   allocation in the same folder that the electoral votes come from, as an election file's does
    ///  an ElectoralVotes element, whose AddedToEachConstituency attribute is the votes each constituency of the
    ///   constituency allocation has on top of its seats, 2 for a state's Senators
    ///  an OtherConstituency element for each constituency with electoral votes but no seats in the constituency
    ///   allocation, with Name and Votes attributes and an optional NoMoreThanLeast attribute, true when it can't have
    ///   more votes than the constituency with the fewest, as the District of Columbia under the Twenty-third Amendment
    ///  a Candidates element with a Candidate element for each, most ElectorVotes first, so the winner is first, with
    ///   a Name attribute from <see cref="UnitedStatesPoliticians"/>, an optional RunningMate attribute, also from
    ///   <see cref="UnitedStatesPoliticians"/>, the candidate for Vice President on the ticket, which needs
    ///   ConstituencyVotes, an optional Party attribute from <see cref="PoliticalParties"/>, an optional
    ///   ConstituencyVotes attribute, the electoral votes the constituencies gave the candidate's party, which needs
    ///   Party, an ElectorVotes attribute, the votes the electors actually cast for the candidate, faithless ones
    ///   included, an optional WonPopularVote attribute, true for at most one, and an optional Incumbent attribute,
    ///   true for at most one, the sitting President running for reelection. A candidate who only got faithless
    ///   electors' votes has no ConstituencyVotes, and has a Party only if they were on the ticket, for President or
    ///   Vice President, where they got them. The ConstituencyVotes add up to all the electoral votes less any
    ///   UnpledgedElectors, and the ElectorVotes to all the electoral votes less any ElectorAbstentions
    ///  a Constituencies element with a Constituency element for each constituency of the constituency allocation and
    ///   each OtherConstituency, with a Name attribute and an attribute for each party it gave votes to, named for the
    ///   party, with the votes, 1 or more, adding up to the constituency's electoral votes: its seats plus
    ///   AddedToEachConstituency, or its OtherConstituency's Votes, less any UnpledgedElectors. The parties go most
    ///   votes first, and alphabetically when equal, as in &lt;Constituency Name="Maine" Democratic="3" Republican="1" /&gt;.
    ///   An optional UnpledgedElectors attribute, after the parties, is how many of its electors the voters chose
    ///   pledged to no candidate, as in Alabama and Mississippi in 1960, 1 or more and no more than its electoral
    ///   votes; their votes go to no party here, and to whoever they voted for in ElectorVotes. An optional
    ///   ElectorAbstentions attribute, after the parties, is how many of its electors didn't vote for anyone, 1 or
    ///   more and no more than its electoral votes; their votes still go to the parties here, as where they should
    ///   have gone, but not to any candidate's ElectorVotes, so the ElectorVotes and all the constituencies'
    ///   ElectorAbstentions add up to all the electoral votes. An optional FaithlessElectors attribute, after the
    ///   parties, is how many of its electors voted for someone other than the candidate they were pledged to, 1 or
    ///   more; with its ElectorAbstentions it can't be more than its pledged electors, its electoral votes less its
    ///   UnpledgedElectors. All the constituencies' FaithlessElectors have to be at least the faithless votes the
    ///   candidates show: the ElectorVotes the candidates with ConstituencyVotes fell short of them, less the
    ///   ElectorAbstentions, and the ElectorVotes of the candidates without ConstituencyVotes, less the
    ///   UnpledgedElectors. They can be more, as when two electors pledged to different candidates swap. An optional
    ///   DisputedConstituencyVotes attribute, after the parties, is how many of its electoral votes were disputed, 1
    ///   or more and no more than its electoral votes, as Florida's, Louisiana's, South Carolina's and one of Oregon's
    ///   in 1876; the parties have its votes as Congress counted them
    /// A file named for the same date with <see cref="ConstituencyElectionAlternateInfix"/> and ending in .xml, such
    /// as 1876-11-07.constituencyelection.alternate.hamilton-292seats.xml, is what would have happened another way,
    /// checked the same way; its ConstituencyAllocation element can have an Alternate attribute, with a Version
    /// attribute, naming the alternate constituency allocation of that date and version it comes from, the part of
    /// its name between <see cref="ConstituencyAllocationAlternateInfix"/> and .xml.
    /// The program only checks it, leaving it as it is
    /// </summary>
    public partial class Program
    {
        /// <summary>
        /// the end of the name of a constituency election file, such as 2024-11-05.constituencyelection.xml, a United
        /// States presidential election, whose constituencies give the candidates their electoral votes
        /// </summary>
        public const string ConstituencyElectionFileSuffix = ".constituencyelection.xml";

        /// <summary>
        /// in the name of a constituency election file that is an alternate version of the one of the same date, in the
        /// form 1876-11-07.constituencyelection.alternate.description.xml, what would have happened another way
        /// </summary>
        public const string ConstituencyElectionAlternateInfix = ".constituencyelection.alternate.";

        private const string ConstituencyElectionElement = "ConstituencyElection";
        private const string ElectoralVotesElement = "ElectoralVotes";
        private const string AddedToEachConstituencyAttribute = "AddedToEachConstituency";
        private const string OtherConstituencyElement = "OtherConstituency";
        private const string NoMoreThanLeastAttribute = "NoMoreThanLeast";
        private const string CandidatesElement = "Candidates";
        private const string CandidateElement = "Candidate";
        private const string PartyAttribute = "Party";
        private const string ConstituencyVotesAttribute = "ConstituencyVotes";
        private const string ElectorVotesAttribute = "ElectorVotes";
        private const string WonPopularVoteAttribute = "WonPopularVote";
        private const string RunningMateAttribute = "RunningMate";
        private const string IncumbentAttribute = "Incumbent";
        private const string ElectorAbstentionsAttribute = "ElectorAbstentions";
        private const string UnpledgedElectorsAttribute = "UnpledgedElectors";
        private const string FaithlessElectorsAttribute = "FaithlessElectors";
        private const string DisputedConstituencyVotesAttribute = "DisputedConstituencyVotes";
        private const string AlternateAttribute = "Alternate";

        /// <summary>
        /// whether a file is a constituency election, by its name: ending in <see cref="ConstituencyElectionFileSuffix"/>,
        /// or an alternate one, with <see cref="ConstituencyElectionAlternateInfix"/> and ending in .xml
        /// </summary>
        private static bool IsConstituencyElectionFile(string sPath) => Path.GetFileName(sPath).EndsWith(ConstituencyElectionFileSuffix, StringComparison.OrdinalIgnoreCase) || IsAlternateConstituencyElectionFile(sPath);

        /// <summary>
        /// whether a file is an alternate constituency election, by its name: with
        /// <see cref="ConstituencyElectionAlternateInfix"/> and ending in .xml
        /// </summary>
        private static bool IsAlternateConstituencyElectionFile(string sPath)
        {
            string sFileName = Path.GetFileName(sPath);
            return sFileName.Contains(ConstituencyElectionAlternateInfix, StringComparison.OrdinalIgnoreCase) && sFileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// checks a constituency election file, described on <see cref="Program"/>'s ConstituencyElection.cs part
        /// </summary>
        /// <returns>0, since a problem is an exception</returns>
        private static int RunConstituencyElection(string sPath, XDocument doc, XElement input)
        {
            if (doc.Root!.Name != ConstituencyElectionElement) throw new FormatException($"a constituency election file has to have a {ConstituencyElectionElement} element at the top, not {doc.Root.Name}");
            string sFileName = Path.GetFileName(sPath);
            bool bAlternate = IsAlternateConstituencyElectionFile(sPath);
            string sDate = bAlternate ? sFileName[..sFileName.IndexOf(ConstituencyElectionAlternateInfix, StringComparison.OrdinalIgnoreCase)] : sFileName[..^ConstituencyElectionFileSuffix.Length];
            if (!DateTime.TryParseExact(sDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                throw new FormatException($"the name of a constituency election file has to be the date of the election, written {DateFormat}, then {ConstituencyElectionFileSuffix}, or {ConstituencyElectionAlternateInfix} and a description and .xml, not {sFileName}");
            (AllocationVersion version, ConstituencyAllocation a) = ReadElectionConstituencyAllocation(sPath, GetRequiredElement(input, ConstituencyAllocationElement), bAlternate);
            Dictionary<string, int> electoralVotes = ReadElectoralVotes(input, a, version);
            int iElectoralVotes = electoralVotes.Values.Sum();
            (Dictionary<string, (string Name, int Votes)> parties, int iElectorVotes) = ReadCandidates(input);
            Dictionary<string, int> partyVotes = parties.Keys.ToDictionary(p => p, _ => 0);
            HashSet<string> seen = new HashSet<string>();
            int iAbstentions = 0;
            int iUnpledged = 0;
            int iFaithless = 0;
            foreach (XElement next in GetRequiredElement(input, ConstituenciesElement).Elements(ConstituencyElement))
            {
                string sName = (string)GetRequiredAttribute(next, NameAttribute);
                if (!seen.Add(sName)) throw new FormatException($"there's more than one Constituency {sName}");
                if (!electoralVotes.TryGetValue(sName, out int iConstituencyElectoralVotes)) throw new FormatException($"Constituency {sName} isn't in the constituency allocation of {version} or an {OtherConstituencyElement}");
                int iVotes = 0;
                (string Party, int Votes)? previous = null;
                int iConstituencyAbstentions = ReadElectorCount(next, sName, ElectorAbstentionsAttribute, iConstituencyElectoralVotes);
                int iConstituencyUnpledged = ReadElectorCount(next, sName, UnpledgedElectorsAttribute, iConstituencyElectoralVotes);
                int iConstituencyFaithless = ReadElectorCount(next, sName, FaithlessElectorsAttribute, iConstituencyElectoralVotes);
                ReadElectorCount(next, sName, DisputedConstituencyVotesAttribute, iConstituencyElectoralVotes);
                if (iConstituencyFaithless + iConstituencyAbstentions > iConstituencyElectoralVotes - iConstituencyUnpledged)
                    throw new FormatException($"Constituency {sName} has {iConstituencyFaithless} {FaithlessElectorsAttribute} and {iConstituencyAbstentions} {ElectorAbstentionsAttribute}, more than its {iConstituencyElectoralVotes - iConstituencyUnpledged} pledged electors");
                iAbstentions += iConstituencyAbstentions;
                iUnpledged += iConstituencyUnpledged;
                iFaithless += iConstituencyFaithless;
                foreach (XAttribute attribute in next.Attributes().Where(at => at.Name != NameAttribute && at.Name != ElectorAbstentionsAttribute && at.Name != UnpledgedElectorsAttribute && at.Name != FaithlessElectorsAttribute && at.Name != DisputedConstituencyVotesAttribute))
                {
                    string sParty = attribute.Name.LocalName;
                    if (!parties.ContainsKey(sParty)) throw new FormatException($"Constituency {sName} gives votes to {sParty}, which isn't the {PartyAttribute} of a {CandidateElement} with {ConstituencyVotesAttribute}");
                    int iPartyVotes = (int)attribute;
                    if (iPartyVotes < 1) throw new FormatException($"Constituency {sName} gives {sParty} {iPartyVotes} votes, but it leaves out a party it gives none");
                    if (previous is (string sPrevious, int iPrevious) && (iPartyVotes > iPrevious || (iPartyVotes == iPrevious && string.CompareOrdinal(sParty, sPrevious) < 0)))
                        throw new FormatException($"Constituency {sName} has to list its parties by votes, most first, and alphabetically when equal, so {sParty} goes before {sPrevious}");
                    previous = (sParty, iPartyVotes);
                    iVotes += iPartyVotes;
                    partyVotes[sParty] += iPartyVotes;
                }
                if (iVotes + iConstituencyUnpledged != iConstituencyElectoralVotes)
                    throw new FormatException($"Constituency {sName} gives {iVotes} votes{(iConstituencyUnpledged == 0 ? "" : $" and has {iConstituencyUnpledged} {UnpledgedElectorsAttribute}")}, but it has {iConstituencyElectoralVotes} electoral votes");
            }
            int iConstituencyVotes = parties.Values.Sum(p => p.Votes);
            if (iConstituencyVotes + iUnpledged != iElectoralVotes)
                throw new FormatException($"the candidates' {ConstituencyVotesAttribute} add up to {iConstituencyVotes}{(iUnpledged == 0 ? "" : $" and the constituencies' {UnpledgedElectorsAttribute} to {iUnpledged}")}, but there are {iElectoralVotes} electoral votes");
            if (iElectorVotes + iAbstentions != iElectoralVotes)
                throw new FormatException($"the candidates' {ElectorVotesAttribute} add up to {iElectorVotes}{(iAbstentions == 0 ? "" : $" and the constituencies' {ElectorAbstentionsAttribute} to {iAbstentions}")}, but there are {iElectoralVotes} electoral votes");
            List<string> missing = electoralVotes.Keys.Where(k => !seen.Contains(k)).ToList();
            if (missing.Count > 0) throw new FormatException($"the election doesn't have {string.Join(", ", missing)}, which {(missing.Count == 1 ? "has" : "have")} electoral votes");
            foreach ((string sParty, (string sName, int iVotes)) in parties)
            {
                if (partyVotes[sParty] != iVotes) throw new FormatException($"Candidate {sName} has {ConstituencyVotesAttribute} of {iVotes}, but the constituencies give {sParty} {partyVotes[sParty]}");
            }
            List<(int? ConstituencyVotes, int ElectorVotes)> votes = GetRequiredElement(input, CandidatesElement).Elements(CandidateElement)
                .Select(c => ((int?)c.Attribute(ConstituencyVotesAttribute), (int)c.Attribute(ElectorVotesAttribute)!)).ToList();
            int iShortfall = votes.Where(v => v.ConstituencyVotes != null).Sum(v => Math.Max(0, v.ConstituencyVotes!.Value - v.ElectorVotes)) - iAbstentions;
            int iOffTicket = votes.Where(v => v.ConstituencyVotes == null).Sum(v => v.ElectorVotes) - iUnpledged;
            int iLeastFaithless = Math.Max(iShortfall, iOffTicket);
            if (iFaithless < iLeastFaithless)
                throw new FormatException($"the candidates' votes show at least {iLeastFaithless} faithless electors, but the constituencies' {FaithlessElectorsAttribute} add up to {iFaithless}");
            return 0;
        }

        /// <summary>
        /// reads the constituency allocation a constituency election's ConstituencyAllocation element points to: the
        /// scheduled or ad hoc one of its date and version, or, for an alternate constituency election, the alternate
        /// one its Alternate attribute names, which needs a Version attribute
        /// </summary>
        /// <param name="bAlternate">whether the constituency election is an alternate one</param>
        /// <returns>the allocation's date and version, and the allocation</returns>
        private static (AllocationVersion Version, ConstituencyAllocation Allocation) ReadElectionConstituencyAllocation(string sPath, XElement reference, bool bAlternate)
        {
            string? sAlternate = (string?)reference.Attribute(AlternateAttribute);
            if (sAlternate == null)
            {
                (AllocationVersion version, ConstituencyAllocation a, _, _) = ReadReferencedConstituencyAllocation(sPath, reference);
                return (version, a);
            }
            if (!bAlternate) throw new FormatException($"only an alternate constituency election's {ConstituencyAllocationElement} can have an {AlternateAttribute} attribute");
            (string sDate, DateTime date, int? iVersion) = ReadReference(reference);
            if (iVersion == null) throw new FormatException($"{ConstituencyAllocationElement} with an {AlternateAttribute} attribute needs a {VersionAttribute} attribute");
            string sAllocationPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(sPath))!, $"{sDate}{VersionSeparator}{iVersion}{ConstituencyAllocationAlternateInfix}{sAlternate}.xml");
            if (!File.Exists(sAllocationPath)) throw new FormatException($"there's no alternate constituency allocation {Path.GetFileName(sAllocationPath)}");
            XElement input = GetRequiredElement(XDocument.Load(sAllocationPath).Root!, InputElement);
            try
            {
                return (new AllocationVersion(sDate, date, iVersion.Value), ReadConstituencyAllocation(input, false));
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
            {
                throw new FormatException($"{sAllocationPath}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// reads an optional attribute of a constituency counting some of its electors or electoral votes, 1 or more
        /// and no more than its electoral votes
        /// </summary>
        /// <returns>the electors, or 0 without the attribute</returns>
        private static int ReadElectorCount(XElement constituency, string sName, string sAttribute, int iElectoralVotes)
        {
            XAttribute? attribute = constituency.Attribute(sAttribute);
            if (attribute == null) return 0;
            int iElectors = (int)attribute;
            if (iElectors < 1 || iElectors > iElectoralVotes) throw new FormatException($"Constituency {sName} has to have {sAttribute} of 1 to its {iElectoralVotes} electoral votes, not {iElectors}, or leave it out");
            return iElectors;
        }

        /// <summary>
        /// reads the electoral votes of each constituency: its seats in the constituency allocation plus the
        /// ElectoralVotes element's AddedToEachConstituency, and the Votes of each OtherConstituency
        /// </summary>
        /// <returns>the electoral votes by constituency name</returns>
        private static Dictionary<string, int> ReadElectoralVotes(XElement input, ConstituencyAllocation a, AllocationVersion version)
        {
            int iAdded = (int)GetRequiredAttribute(GetRequiredElement(input, ElectoralVotesElement), AddedToEachConstituencyAttribute);
            if (iAdded < 0) throw new FormatException($"{AddedToEachConstituencyAttribute} can't be less than 0, not {iAdded}");
            Dictionary<string, int> electoralVotes = a.Constituencies.ToDictionary(c => c.Name, c => c.Seats + iAdded);
            int iLeast = electoralVotes.Values.Min();
            foreach (XElement other in input.Elements(OtherConstituencyElement))
            {
                string sName = (string)GetRequiredAttribute(other, NameAttribute);
                int iVotes = (int)GetRequiredAttribute(other, VotesAttribute);
                if (iVotes < 1) throw new FormatException($"{OtherConstituencyElement} {sName} has to have {VotesAttribute} of 1 or more, not {iVotes}");
                if (((bool?)other.Attribute(NoMoreThanLeastAttribute) ?? false) && iVotes > iLeast)
                    throw new FormatException($"{OtherConstituencyElement} {sName} has {iVotes} votes, more than the {iLeast} of the constituency with the fewest in the constituency allocation of {version}");
                if (!electoralVotes.TryAdd(sName, iVotes)) throw new FormatException($"{OtherConstituencyElement} {sName} is already in the constituency allocation of {version} or another {OtherConstituencyElement}");
            }
            return electoralVotes;
        }

        /// <summary>
        /// reads and checks the candidates: their names, running mates and parties, and their order
        /// </summary>
        /// <returns>the candidates with ConstituencyVotes, by party, with their names and ConstituencyVotes, and
        /// their ElectorVotes added up</returns>
        private static (Dictionary<string, (string Name, int Votes)> Parties, int ElectorVotes) ReadCandidates(XElement input)
        {
            Dictionary<string, (string Name, int Votes)> parties = new Dictionary<string, (string Name, int Votes)>();
            HashSet<string> names = new HashSet<string>();
            int iElectorVotes = 0;
            int? iPreviousElectorVotes = null;
            string? sPopularVoteWinner = null;
            string? sIncumbent = null;
            Dictionary<string, string> runningMates = new Dictionary<string, string>();
            foreach (XElement candidate in GetRequiredElement(input, CandidatesElement).Elements(CandidateElement))
            {
                string sName = (string)GetRequiredAttribute(candidate, NameAttribute);
                if (!Enum.GetNames<UnitedStatesPoliticians>().Contains(sName)) throw new FormatException($"Candidate {sName} isn't in {nameof(UnitedStatesPoliticians)}");
                if (!names.Add(sName)) throw new FormatException($"there's more than one Candidate {sName}");
                string? sParty = (string?)candidate.Attribute(PartyAttribute);
                if (sParty != null && !Enum.GetNames<PoliticalParties>().Contains(sParty)) throw new FormatException($"Candidate {sName}'s {PartyAttribute} {sParty} isn't in {nameof(PoliticalParties)}");
                int? iVotes = (int?)candidate.Attribute(ConstituencyVotesAttribute);
                int iElector = (int)GetRequiredAttribute(candidate, ElectorVotesAttribute);
                if (iVotes != null)
                {
                    if (sParty == null) throw new FormatException($"Candidate {sName} has {ConstituencyVotesAttribute}, so it needs a {PartyAttribute}");
                    if (iVotes < 1) throw new FormatException($"Candidate {sName} has to have {ConstituencyVotesAttribute} of 1 or more, not {iVotes}, or leave it out");
                    if (!parties.TryAdd(sParty, (sName, iVotes.Value))) throw new FormatException($"Candidates {parties[sParty].Name} and {sName} can't both have {ConstituencyVotesAttribute} for {sParty}");
                }
                string? sRunningMate = (string?)candidate.Attribute(RunningMateAttribute);
                if (sRunningMate != null)
                {
                    if (!Enum.GetNames<UnitedStatesPoliticians>().Contains(sRunningMate)) throw new FormatException($"Candidate {sName}'s {RunningMateAttribute} {sRunningMate} isn't in {nameof(UnitedStatesPoliticians)}");
                    if (iVotes == null) throw new FormatException($"Candidate {sName} has a {RunningMateAttribute}, so it needs {ConstituencyVotesAttribute}");
                    if (sRunningMate == sName) throw new FormatException($"Candidate {sName} can't be its own {RunningMateAttribute}");
                    if (!runningMates.TryAdd(sRunningMate, sName)) throw new FormatException($"Candidates {runningMates[sRunningMate]} and {sName} can't both have {sRunningMate} as {RunningMateAttribute}");
                }
                if (iElector < (iVotes == null ? 1 : 0)) throw new FormatException($"Candidate {sName} has to have {ElectorVotesAttribute} of {(iVotes == null ? "1 or more without " + ConstituencyVotesAttribute : "0 or more")}, not {iElector}");
                if (iElector > iPreviousElectorVotes) throw new FormatException($"the candidates have to be listed by {ElectorVotesAttribute}, most first, so Candidate {sName} goes earlier");
                iPreviousElectorVotes = iElector;
                iElectorVotes += iElector;
                if ((bool?)candidate.Attribute(WonPopularVoteAttribute) ?? false)
                {
                    if (sPopularVoteWinner != null) throw new FormatException($"Candidates {sPopularVoteWinner} and {sName} can't both have {WonPopularVoteAttribute} true");
                    sPopularVoteWinner = sName;
                }
                if ((bool?)candidate.Attribute(IncumbentAttribute) ?? false)
                {
                    if (sIncumbent != null) throw new FormatException($"Candidates {sIncumbent} and {sName} can't both have {IncumbentAttribute} true");
                    sIncumbent = sName;
                }
            }
            return (parties, iElectorVotes);
        }
    }
}
