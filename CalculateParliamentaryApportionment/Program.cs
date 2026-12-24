using Existence.Earth.FieldsOfStudy.Mathematics;
using Existence.Earth.Human.Politics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

namespace CalculateParliamentaryApportionment
{
    /// <summary>
    /// reads the inputs of <see cref="SeatDistributions.CalculateDHondtParliamentarySeatDistributionSingleDistrict"/> or
    /// <see cref="SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrict"/> from the Input
    /// element of an XML file, and writes the resulting seat distribution back to the same file. Method is exactly
    /// D'Hondt or Sainte-Laguë. Each Party element gets AboveThreshold and Seats attributes, plus BaseSeats for D'Hondt,
    /// and everything else goes in the Output element. Those attributes and the Output element are ignored when reading
    /// and regenerated on every run, so only Id, Name and Votes need to be filled in. Id is the party's number: 1 for
    /// the party with the most votes, then 2, 3 and so on as the votes go down, each used once, so a party with more
    /// votes always has a lower ID. Parties with the same votes can be in either order, and the lower ID wins a tie
    /// between them. The seats are worked out by ID. The file looks like this before it is
    /// first run, with SurplusVoteAgreements being optional, and FirstDivisor being optional and only for Sainte-Laguë
    /// (leave it out for plain Sainte-Laguë, or use 7/5 for Norway's modified Sainte-Laguë). For mixed-member
    /// proportional, as in New Zealand, give each party that won electorates an ElectorateSeats attribute, also only for
    /// Sainte-Laguë; then each party also gets ListSeats, OverhangSeats and TotalSeats attributes, and the Output element
    /// gets NumberOfMembers.
    /// For national minority lists, as in Serbia, give each one a MinorityList="true" attribute, only for D'Hondt; they
    /// qualify whatever their votes. An optional MinorityListQuotientBonus element, also only for D'Hondt, is the
    /// percentage the quotients of minority lists below the threshold are raised by, such as 35 for Serbia; each
    /// minority list then also gets a QuotientBonus attribute saying whether it got the bonus.
    /// Ballots that aren't votes for a party go in optional InvalidAndBlankVotes, InvalidVotes and BlankVotes elements,
    /// with InvalidAndBlankVotes for a count that doesn't separate them, so it can't be used with the other two. Each
    /// has a required RelevantToCalculation attribute saying whether those ballots count toward the electoral threshold,
    /// as in Serbia, where it is a percentage of everyone who voted, rather than only of the party votes. With any of
    /// them the Output element gets TotalVotes, the party votes plus all of those ballots whether relevant or not, which
    /// is for information and doesn't affect the seats, and ElectoralThresholdVotes, the votes the threshold is a
    /// percentage of. For each one with RelevantToCalculation="true" the Output element also gets an empty element of
    /// the same name with a RelevantToResult attribute saying whether any party's seats change when the seats are worked
    /// out again without those ballots. InvalidAndBlankVotes gets one too, for working them out without any invalid or
    /// blank ballots, when InvalidVotes and BlankVotes are both relevant.
    /// The ElectoralThreshold element can have a Scope attribute saying where the threshold is applied with constituencies:
    /// Constituency, the default, applies it to each constituency's own votes, as in Spain, and National, only for D'Hondt
    /// and Hare (Cyprus), to the votes of each national party in all the constituencies, as in Northern Cyprus, where the
    /// parties that pass it qualify in every constituency. Hare (Cyprus) is always national. With National, invalid and
    /// blank votes can't have RelevantToCalculation="true", and each NationalParty element also gets AboveThreshold. It
    /// can also have a Comparison attribute, AtLeast, the default, or MoreThan, only for D'Hondt and Hare (Cyprus), for a
    /// threshold a party has to exceed, as in Northern Cyprus, where parties with five percent or less win no seats.
    /// With D'Hondt a Party element can have an Independent="true" attribute for an independent candidate, whose votes
    /// are only divided by 1, so it can win at most one seat, who isn't subject to the threshold and gets no AboveThreshold
    /// attribute, and who can't be in a surplus vote agreement. Ties still go to the party with the lower ID, though
    /// Northern Cyprus draws lots.
    /// The ElectoralThreshold element can have a Base attribute, an <see cref="ElectoralThresholdBase"/> saying what the
    /// threshold is a percentage of. It explains the RelevantToCalculation attributes rather than replacing them, so
    /// they have to agree.
    /// It can also have a BaseLaw attribute with what the law says the threshold is a percentage of, which can be less
    /// specific than Base. It is for information, so it is left as it is and not used.
    /// Optional TurnoutBase and TurnoutRaw elements, which go together, are the number turnout is a percentage of and the
    /// number included in turnout. Each has a required Meaning attribute saying where the number comes from, which is a
    /// <see cref="TurnoutBaseMeaning"/> or <see cref="TurnoutRawMeaning"/>. They are for information and don't affect the
    /// seats. With them the Output element gets TurnoutPercentage, rounded to 2 decimal places.
    /// Optional ValidBallots and InvalidBallots elements, which go where the invalid and blank votes do, are the numbers of
    /// valid and invalid ballots, only for information. Each has a required RelevantToCalculation attribute that has to be
    /// false, and they are left as they are and not used, not even in TotalVotes. They are for where votes and ballots
    /// count different things, as in Northern Cyprus, where a ballot can have up to 50 votes, one for each seat in the
    /// whole Assembly, and a constituency's lists get votes from ballots cast in every constituency. With constituencies,
    /// the national Output element gets each added up over the constituencies that have it, with RelevantToCalculation
    /// false, after the invalid and blank votes.
    /// An optional RulesChanges element has text explaining changes to the rules since the previous election. It is for
    /// information, so it is left as it is and not used.
    /// An optional empty NoRulesChanges element says there were no changes to the rules since the previous election. It is
    /// for information, so it is left as it is and not used. It shouldn't be used with a RulesChanges element.
    /// An optional RandomnessRules element has text explaining where the law leaves the result to chance, such as drawing
    /// lots for a tie, which this program doesn't do: ties always go to the party with the lower ID. It is for
    /// information, so it is left as it is and not used.
    /// An optional VacantSeats element has a Count attribute, the number of seats in the legislature that exist in law but
    /// that the election doesn't fill and nobody holds, and an Explanation attribute saying why, as with the Turkish
    /// Cypriot seats of the Cypriot House of Representatives. They aren't part of any NumberOfSeats, and the element is
    /// for information, so it is left as it is and not used.
    /// A Party element, or with constituencies a NationalParty element, can have a SingleIssue attribute with the one
    /// issue a single-issue party stands for. It is for information, so it is left as it is and not used.
    /// For an election whose seats are worked out separately in each constituency, as in Spain, the Input element has a
    /// Constituencies element with a Constituency element for each, with a Name attribute, holding the NumberOfSeats,
    /// Parties, SurplusVoteAgreements, MinorityListQuotientBonus, invalid and blank votes and turnout elements that
    /// otherwise go in the Input element. The Method, FirstDivisor, ElectoralThreshold and IncludePerformance elements
    /// stay in the Input element and apply to every constituency. The Input element also has a NationalParties element
    /// with a NationalParty element, with Id and Name attributes, for each party across the constituencies. A
    /// constituency's Party element belongs to the national party its optional NationalParty attribute names, or the one
    /// with its own name without one, and every national party needs at least one. National party IDs go from 1 for the
    /// most votes across all constituencies, and constituency party IDs carry on from there, constituency by
    /// constituency in the order listed, each constituency's going down by its own votes. A Constituency element's
    /// optional CalculationMethod attribute, a <see cref="ConstituencyCalculationMethod"/>, says how its seats are worked
    /// out, and is Proportional without it. A WinnerTakeAll constituency has no electoral threshold, and its Party
    /// elements can't have MinorityList or ElectorateSeats attributes, nor the constituency SurplusVoteAgreements or
    /// MinorityListQuotientBonus elements. Each constituency gets its party attributes, only Seats for WinnerTakeAll,
    /// and its own Output element, last inside the Constituency element, with only TurnoutPercentage, TotalVotes, the
    /// RelevantToResult elements, which are always false with no threshold, and PartyVotes for WinnerTakeAll. Each
    /// NationalParty element gets Votes and Seats attributes, and the Output element after the Input element gets the
    /// national TotalVotes and PartyVotes, InvalidVotes, BlankVotes and InvalidAndBlankVotes, each added up over the
    /// constituencies that have it and left out when none does, and Performance, which times only the Proportional
    /// constituencies. Each of InvalidVotes, BlankVotes and InvalidAndBlankVotes gets a RelevantToResult attribute when
    /// any constituency has one, true when it is true in any constituency, even if the national seats come out the same,
    /// and InvalidAndBlankVotes is then there without a total when the constituencies don't give one. When every
    /// constituency has turnout, it also gets TurnoutBase and TurnoutRaw added up over the constituencies, with the
    /// Meaning attributes they all have to share, and TurnoutPercentage from them.
    /// The Method element needs an Algorithms attribute, a comma-separated list of the ways to work out the seats:
    /// D'Hondt: Base (<see cref="SeatDistributions.CalculateDHondtParliamentarySeatDistributionSingleDistrict"/>)
    /// Sainte-Laguë:
    ///  OrderedSeats (<see cref="SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrict"/>),
    ///  QuotientTable (<see cref="SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrictUsingQuotientTable"/>)
    ///  DivisorRounding (<see cref="SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrictUsingDivisorRounding"/>)
    /// Algorithms run in the order listed, and with more than one they have to give the same results, except
    /// that DivisorRounding doesn't give out seats in order, so OrderedSeats is only compared between the others. The
    /// results written are from the first algorithm listed that gives out seats in order, or the first one if none does.
    /// Hare (Cyprus): Base (<see cref="SeatDistributions.CalculateCyprusParliamentarySeatDistribution"/>)
    ///
    /// D'Hondt and Hare (Cyprus) need a Quota element, which says how the quota for seats from whole quotas is worked
    /// out: D'Hondt's base seats and Cyprus's first allocation. Its Divides attribute is a <see cref="QuotaVotes"/>
    /// saying which votes are divided by the seats, and its RoundDown attribute says whether the fraction is left out.
    /// D'Hondt has always used &lt;Quota Divides="PartyAboveThresholdVotes" RoundDown="false" /&gt;, and Cyprus's law
    /// sets &lt;Quota Divides="ValidVotes" RoundDown="true" /&gt;. For D'Hondt the quota only changes how many seats are
    /// base seats, never the result, though a rounded-down one can give out more base seats than there are, which
    /// fails. Hare (Cyprus) needs RoundDown="true", and with
    /// PartyAboveThresholdVotes applies the electoral threshold before the first allocation. Sainte-Laguë gives no
    /// seats from whole quotas, so it can't have one.
    ///
    /// Hare (Cyprus) is how Cyprus elects its House of Representatives: each constituency first gives a seat for each
    /// whole Hare quota (its valid votes divided by its seats, rounded down), then the unused votes are pooled nationally
    /// for a second allocation, and a third gives out what's left by the largest unused votes. It works with or without
    /// constituencies, which have to have at least 2 seats. ElectoralThreshold is the percentage of the valid votes needed
    /// for the second allocation, 3.6 for Cyprus, and an optional RemainingSeatsElectoralThreshold element the percentage
    /// needed for a third allocation seat, 7.2 for Cyprus, the same as ElectoralThreshold without it. A Party element can
    /// have an Independent="true" attribute for an independent candidate, who can only win a seat in the first allocation;
    /// with constituencies, all of a national party's lists have to agree on it. Invalid and blank votes can't have
    /// RelevantToCalculation="true", since the thresholds are percentages of the valid votes, and FirstDivisor,
    /// SurplusVoteAgreements, MinorityList, MinorityListQuotientBonus, ElectorateSeats and CalculationMethod aren't for
    /// it. With IncludePerformance, the whole calculation, across all the constituencies, is timed as Base. Each Party element gets AboveThreshold (left out for independents),
    /// FirstAllocationSeats, FirstAllocationRemainder, SecondAllocationSeats and ThirdAllocationSeats (only for parties
    /// in the second allocation) and Seats attributes, and the Output element for it gets PartyVotes, Quota and
    /// UnfilledSeatsAfterFirstAllocation. Without constituencies the Party elements also get InSecondAllocation and
    /// SecondAllocationRemainder and the Output element SecondAllocationVotes, SecondAllocationQuota (only when the first
    /// allocation left seats unfilled) and UnfilledSeatsAfterSecondAllocation, which with constituencies go on the
    /// NationalParty elements and the national Output element, along with the national party's first allocation totals
    /// and a PlacedSeats element listing which constituency each second and third allocation seat was placed in.
    ///
    /// IncludePerformance element (optional)
    /// 
    /// When specified, adds a Performance element to the Output element with how long each
    /// algorithm took in milliseconds whenever the element is there. Its UntimedRuns attribute
    /// (0 or more) is how many times all the algorithms run first without being timed, so the timing doesn't include the
    /// one-time cost of compiling the code. Its StartupQuietPeriodTicks attribute (0 or more) is how long to wait before
    /// those runs, and its PostUntimedRunsTicks attribute (0 or more) is how long to wait after them, both in ticks (100 ns).
    /// See <see cref="PerformanceRuns"/> for why neither matches what .NET
    /// waits for. Its TimedRuns attribute (1 or more) is how many times each is then timed, taking turns. The time
    /// written is each algorithm's median, which for an even number of timed runs is the average of the two middle times.
    /// 
    /// IncludePerformance supports an EnvironmentVariables element with .NET settings to run with. When environment variables
    /// are specified, the program runs a copy of itself to do the work, passing in the environment variables.
    ///  DOTNET_TieredCompilation (true/false)
    ///  DOTNET_TieredPGO (true/false)
    ///  DOTNET_ReadyToRun (true/false)
    ///  DOTNET_TC_CallCountingDelayMs (0 or more, converted to hex)
    ///  DOTNET_TC_CallCountThreshold (1 or more, converted to hex)
    ///
    /// The file's name says what kind of file it is. Everything above is for an election file, whose name ends in
    /// <see cref="ElectionFileSuffix"/>. A file whose name ends in <see cref="ConstituencyAllocationFileSuffix"/> is a
    /// constituency allocation: how the seats are shared out among the constituencies. Its name starts with the date it
    /// took effect, written yyyy-MM-dd, then <see cref="VersionSeparator"/> and a version, 1 or more, such as
    /// 1873-03-04-v1, since there can be more than one change taking effect on a date, as when an apportionment was
    /// changed again before it took effect; the last version is what elections from then until the next date use. An
    /// optional LawEnacted element, written yyyy-MM-dd, is when the law it comes from was enacted, which can't be after
    /// the date it took effect. A file named for the same date and version with
    /// <see cref="ConstituencyAllocationEquivalentInfix"/> and ending in .xml works out the same seats another way, and
    /// one with <see cref="ConstituencyAllocationAlternateInfix"/> and ending in .xml is what would have happened another
    /// way or with other populations, whose official seats are the ones it would have had; nothing refers to
    /// either, except that an alternate constituency election can refer to an alternate one.
    /// Its top element is ConstituencyAllocation, and its Input
    /// element has a Method element, a Basis element whose Meaning attribute is a <see cref="PopulationMeaning"/>
    /// saying what the populations count, and a Constituencies element with a Constituency element for each, with a
    /// Name attribute, a Population element and an optional OfficialSeats element with the seats the authorities
    /// announced, which the seats worked out have to match. The constituencies are sorted by population, largest first,
    /// keeping the order given among equal ones, which decides a tie for the last remainder seat, and the file is saved
    /// with them in that order. An optional PreviousConstituencyAllocation element, whose Date attribute, written
    /// yyyy-MM-dd, and optional Version attribute, the last version of the date without it, name the constituency
    /// allocation in the same folder just before this one, scheduled or ad hoc: the version before of the same date for
    /// a version 2 or more, which has to have one, and one of an earlier date for a version 1. It
    /// can't have a constituency this one doesn't, and gives each constituency whose seats changed since then a Delta
    /// element after its OfficialSeats element, which the program fills in with the seats gained, or lost when
    /// negative, counting a constituency new since then, as a state admitted since, as having had none. With it there
    /// has to be a PreviousScheduledConstituencyAllocation element, whose Date and Version attributes name the scheduled
    /// constituency allocation before this one, the one PreviousConstituencyAllocation names or the one reached from it
    /// through the ad hoc ones' PreviousConstituencyAllocation elements, which gives each constituency whose seats
    /// changed since then a ScheduledAllocationDelta element after its Delta element, filled in the same way.
    /// A file whose name ends in <see cref="ConstituencyAllocationAdHocFileSuffix"/> is an ad hoc constituency
    /// allocation, such as seats added for a state admitted between censuses, with no populations and nothing worked
    /// out. Its Input element has the Method AdHoc, NumberOfSeats, a PreviousConstituencyAllocation element and a
    /// Constituencies element with a Constituency element for each, with a Name attribute, an OfficialSeats element,
    /// which add up to NumberOfSeats, and a Delta element when its seats changed, which has to be the change since the
    /// previous constituency allocation. The program only checks it, leaving it as it is. Elections and other
    /// constituency allocations refer to a date and version, which can have a scheduled or an ad hoc file but not both.
    /// A file whose name ends in <see cref="ConstituencyElectionFileSuffix"/> is a United States presidential election,
    /// whose electoral votes come from a constituency allocation, checked as described in ConstituencyElection.cs.
    /// The Method of a scheduled one is one of:
    /// Hare (<see cref="SeatDistributions.CalculateHareConstituencyAllocation"/>), as in Northern Cyprus and Spain,
    ///  which needs NumberOfSeats, all the seats. A constituency can have an InitialSeats element, the seats it gets
    ///  before any are shared out by population, as each Spanish province starts with 2, or a FixedSeats element, the
    ///  seats it always gets, which leaves it out of the sharing, as Ceuta and Melilla have 1 each
    /// FixedConstituencyQuota (<see cref="SeatDistributions.CalculateFixedConstituencyQuotaAllocation"/>), as in New
    ///  Zealand, where each constituency is a group of single-seat electorates and the total is worked out, so it can't
    ///  have NumberOfSeats; instead exactly one constituency, the South Island, has a FixedSeats element, and none can
    ///  have InitialSeats
    /// Huntington-Hill (<see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/>), the method of
    ///  equal proportions, as in the United States House of Representatives since the 1940 census, which needs
    ///  NumberOfSeats, all the seats, and can't have InitialSeats, since every constituency gets its first seat and
    ///  each seat after that goes by priority value. A constituency can have a FixedSeats element instead of a
    ///  Population, the seats it gets outside the sharing, as Arizona and New Mexico got 1 each under the 1910 census
    /// Webster (<see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/>), the method of major fractions,
    ///  as in the United States House of Representatives after the 1910 and 1930 censuses, which is the same as
    ///  Huntington-Hill but for its priority values
    /// Hamilton (<see cref="SeatDistributions.CalculateHamiltonAllocation"/>), as in the United States House of
    ///  Representatives from 1850 to 1890, which needs NumberOfSeats and can't have InitialSeats, but can have
    ///  FixedSeats instead of a Population, as with Huntington-Hill; a
    ///  constituency with less than a quota gets 1 seat out of the remainder seats, and a MinimumSeat attribute
    /// Hamilton with majority fractions (<see cref="SeatDistributions.CalculateHamiltonWithMajorityFractionsAllocation"/>),
    ///  the way the House minority in 1900 got to the 386 Representatives of 1901, which needs NumberOfSeats, the seats
    ///  shared out before a seat is added for each remainder of more than half a quota that got no remainder seat, and
    ///  can't have InitialSeats or FixedSeats. A constituency with less than a quota gets 1 seat out of the remainder
    ///  seats, and the Output's NumberOfSeats includes the added seats, with MajorityFractionSeats saying how many, and
    ///  a constituency gets MinimumSeat and MajorityFractionSeat attributes when it got such a seat
    /// The Output element after it gets the total Population, NumberOfSeats, SeatsByPopulation, Quota, RemainderSeats, a
    /// LastRemainderSeatTie element when equal remainders were split by Hare's last remainder seat, and a Constituency
    /// element for each, most seats first and then by name, with InitialSeats when it has some, FixedSeats, or else QuotaSeats, Remainder and
    /// RemainderSeat, and Seats and, when it has seats, PopulationPerSeat attributes. For Hare with remainder seats it
    /// also gets a LastRemainderSeat element, the constituency closest to losing a seat, a RunnerUp element, the one
    /// closest to gaining one, with the RemainderGap between them and the PopulationToMoveForRunnerUp from the one to the
    /// other that would move the seat, and a RemainderOrder element ranking the constituencies without fixed seats by
    /// their remainders. There is no next seat, as an election has, since another seat changes the quota, which can
    /// reorder the remainders. For FixedConstituencyQuota each constituency without fixed seats also gets
    /// HalfQuotaMargin and HalfQuotaMarginInQuotas attributes, how far its remainder is above half a quota, or below it
    /// when negative. Huntington-Hill and Webster have no Quota, RemainderSeats or remainders. Instead they get a
    /// LastPrioritySeat element, the last seat given out, with the PopulationToLoseLastSeat its state could have had fewer to lose it, a
    /// NextPrioritySeat element, the seat another one would go to, with the PopulationToGainNextSeat its state would
    /// have needed more to take the last seat, a LastPrioritySeatTie element when they have exactly equal priority
    /// values, and a PriorityOrder element with a Seat element for each seat given out by priority, and each
    /// constituency gets the PriorityValue of its last seat given by priority and the NextPriorityValue of its next
    /// one. Its other elements, such as Source,
    /// LargestRemainders, RemainderRounding, RandomnessRules and Deadline, the Basis element's text and BaseLaw
    /// attribute, and a Constituency element's OfficialName attribute, are for information and left as they are. An
    /// election can have a ConstituencyAllocation element in its Input element, whose Date attribute, written
    /// yyyy-MM-dd, names the constituency allocation file in the same folder that its seats come from. That file is
    /// checked, and with constituencies the election needs the same constituencies with the seats it works out, or
    /// without them, as in New Zealand, the parties' ElectorateSeats have to add up to its NumberOfSeats.
    ///
    /// <code>
    /// &lt;Election&gt;
    ///   &lt;Input&gt;
    ///     &lt;Method Algorithms="OrderedSeats,QuotientTable,DivisorRounding"&gt;Sainte-Laguë&lt;/Method&gt;
    ///     &lt;IncludePerformance StartupQuietPeriodTicks="0" UntimedRuns="0" PostUntimedRunsTicks="0" TimedRuns="21"&gt;
    ///       &lt;EnvironmentVariables DOTNET_TieredCompilation="false" DOTNET_ReadyToRun="false" /&gt;
    ///     &lt;/IncludePerformance&gt;
    ///     &lt;FirstDivisor Numerator="7" Denominator="5" /&gt;
    ///     &lt;NumberOfSeats&gt;120&lt;/NumberOfSeats&gt;
    ///     &lt;ElectoralThreshold&gt;3.25&lt;/ElectoralThreshold&gt;
    ///     &lt;Parties&gt;
    ///       &lt;Party Id="2" Name="Party1" Votes="1000" ElectorateSeats="1" /&gt;
    ///       &lt;Party Id="1" Name="Party2" Votes="2000" /&gt;
    ///     &lt;/Parties&gt;
    ///     &lt;SurplusVoteAgreements&gt;
    ///       &lt;SurplusVoteAgreement Party1="Party1" Party2="Party2" /&gt;
    ///     &lt;/SurplusVoteAgreements&gt;
    ///   &lt;/Input&gt;
    /// &lt;/Election&gt;
    /// </code>
    /// </summary>
    public partial class Program
    {
        /// <summary>
        /// the end of the name of an election file, such as 1912-12-12.election.xml, whose seats are worked out by
        /// party
        /// </summary>
        public const string ElectionFileSuffix = ".election.xml";

        /// <summary>
        /// the end of the name of a constituency allocation file, such as 1912-12-12.constituencyallocation.xml, whose
        /// seats are shared out among the constituencies
        /// </summary>
        public const string ConstituencyAllocationFileSuffix = ".constituencyallocation.xml";

        /// <summary>
        /// the end of the name of an ad hoc constituency allocation file, such as
        /// 1912-12-12.constituencyallocation.adhoc.xml, whose seats are changed for some constituencies, as a state
        /// admitted between censuses gets its seats, rather than shared out by population
        /// </summary>
        public const string ConstituencyAllocationAdHocFileSuffix = ".constituencyallocation.adhoc.xml";

        /// <summary>
        /// the end of the name of a government formation file, such as 1912-12-12.governmentformation.xml, which
        /// records the parties' seats after the election its Election attribute names and at the formation of a
        /// government, which of them are in it, and how they voted in the confidence vote. Nothing here calculates one;
        /// the tests check it adds up
        /// </summary>
        public const string GovernmentFormationFileSuffix = ".governmentformation.xml";

        /// <summary>
        /// in the name of a constituency allocation file that is an alternate version of the one of the same date, in
        /// the form 1912-12-12.constituencyallocation.alternate.method.x-seats-with-final-numbers.xml, what would have
        /// happened another way or with other populations, so its official seats are the ones it would have had, not
        /// the actual ones, which no election or other constituency allocation refers to; the name ends in .xml
        /// </summary>
        public const string ConstituencyAllocationAlternateInfix = ".constituencyallocation.alternate.";

        /// <summary>
        /// in the name of a constituency allocation file that works out the same seats as the one of the same date
        /// another way, such as 1912-12-12.constituencyallocation.equivalent.method.x-seats.xml, so its official seats
        /// are the actual ones, which no election or other constituency allocation refers to; the name ends in .xml
        /// </summary>
        public const string ConstituencyAllocationEquivalentInfix = ".constituencyallocation.equivalent.";

        private const string InputElement = "Input";
        private const string OutputElement = "Output";
        private const string MethodElement = "Method";
        private const string FirstDivisorElement = "FirstDivisor";
        private const string NumberOfSeatsElement = "NumberOfSeats";
        private const string ElectoralThresholdElement = "ElectoralThreshold";
        private const string PartiesElement = "Parties";
        private const string SurplusVoteAgreementsElement = "SurplusVoteAgreements";
        private const string PartyElement = "Party";
        private const string SurplusVoteAgreementElement = "SurplusVoteAgreement";
        private const string RecipientElement = "Recipient";
        private const string IdAttribute = nameof(PoliticalPartyVotes.Id);
        private const string NameAttribute = "Name";
        private const string RankAttribute = "Rank";
        private const string VotesAttribute = "Votes";
        private const string AboveThresholdAttribute = "AboveThreshold";
        private const string SeatsAttribute = "Seats";
        private const string Party1Attribute = "Party1";
        private const string Party2Attribute = "Party2";
        private const string NumeratorAttribute = "Numerator";
        private const string DenominatorAttribute = "Denominator";
        private const string ElectorateSeatsAttribute = nameof(SainteLagueSeatDistribution.ElectorateSeats);
        private const string MinorityListAttribute = "MinorityList";
        private const string QuotientBonusAttribute = "QuotientBonus";
        private const string MinorityListQuotientBonusElement = "MinorityListQuotientBonus";
        private const string InvalidAndBlankVotesElement = "InvalidAndBlankVotes";
        private const string InvalidVotesElement = "InvalidVotes";
        private const string BlankVotesElement = "BlankVotes";
        private const string RelevantToCalculationAttribute = "RelevantToCalculation";
        private const string RelevantToResultAttribute = "RelevantToResult";
        private const string TotalVotesElement = "TotalVotes";
        private const string TurnoutBaseElement = "TurnoutBase";
        private const string TurnoutRawElement = "TurnoutRaw";
        private const string ValidBallotsElement = "ValidBallots";
        private const string InvalidBallotsElement = "InvalidBallots";

        /// <summary>
        /// the elements for numbers of ballots that are only for information, which no calculation uses
        /// </summary>
        private static readonly string[] BallotsElements = new[] { ValidBallotsElement, InvalidBallotsElement };
        private const string TurnoutPercentageElement = "TurnoutPercentage";
        private const string MeaningAttribute = "Meaning";
        private const string BaseAttribute = "Base";
        private const string DHondtMethod = "D'Hondt";
        private const string SainteLagueMethod = "Sainte-Laguë";
        private const string AlgorithmsAttribute = "Algorithms";
        private const string IncludePerformanceElement = "IncludePerformance";
        private const string PerformanceElement = "Performance";
        private const string AlgorithmElement = "Algorithm";
        private const string MillisecondsAttribute = "MedianMilliseconds";
        private const string BaseAlgorithm = "Base";
        private const string OrderedSeatsAlgorithm = "OrderedSeats";
        private const string QuotientTableAlgorithm = "QuotientTable";
        private const string DivisorRoundingAlgorithm = "DivisorRounding";
        private const string ConstituenciesElement = "Constituencies";
        private const string ConstituencyElement = "Constituency";
        private const string NationalPartiesElement = "NationalParties";
        private const string NationalPartyElement = "NationalParty";
        private const string NationalPartyAttribute = "NationalParty";
        private const string CalculationMethodAttribute = "CalculationMethod";
        private const string HareCyprusMethod = "Hare (Cyprus)";
        private const string RemainingSeatsElectoralThresholdElement = "RemainingSeatsElectoralThreshold";
        private const string IndependentAttribute = "Independent";
        private const string FirstAllocationSeatsAttribute = nameof(CyprusSeatDistribution.FirstAllocationSeats);
        private const string FirstAllocationRemainderAttribute = "FirstAllocationRemainder";
        private const string InSecondAllocationAttribute = "InSecondAllocation";
        private const string SecondAllocationSeatsAttribute = nameof(CyprusSeatDistribution.SecondAllocationSeats);
        private const string SecondAllocationRemainderAttribute = "SecondAllocationRemainder";
        private const string ThirdAllocationSeatsAttribute = nameof(CyprusSeatDistribution.ThirdAllocationSeats);
        private const string QuotaElement = "Quota";
        private const string DividesAttribute = nameof(QuotaDefinition.Divides);
        private const string RoundDownAttribute = nameof(QuotaDefinition.RoundDown);
        private const string ScopeAttribute = "Scope";
        private const string ComparisonAttribute = "Comparison";
        private const string ConstituencyAllocationElement = "ConstituencyAllocation";
        private const string DateAttribute = "Date";
        private const string DateFormat = "yyyy-MM-dd";
        private const string HareMethod = "Hare";
        private const string FixedConstituencyQuotaMethod = "FixedConstituencyQuota";
        private const string HuntingtonHillMethod = "Huntington-Hill";
        private const string WebsterMethod = "Webster";
        private const string HamiltonMethod = "Hamilton";
        private const string HamiltonWithMajorityFractionsMethod = "Hamilton with majority fractions";
        private const string PriorityOrderElement = "PriorityOrder";
        private const string SeatElement = "Seat";
        private const string BasisElement = "Basis";
        private const string PopulationElement = "Population";
        private const string OfficialSeatsElement = "OfficialSeats";
        private const string FixedSeatsElement = "FixedSeats";
        private const string InitialSeatsElement = "InitialSeats";
        private const string PreviousConstituencyAllocationElement = "PreviousConstituencyAllocation";
        private const string PreviousScheduledConstituencyAllocationElement = "PreviousScheduledConstituencyAllocation";
        private const string DeltaElement = "Delta";
        private const string ScheduledAllocationDeltaElement = "ScheduledAllocationDelta";
        private const string AdHocMethod = "AdHoc";
        private const string LawEnactedElement = "LawEnacted";
        private const string VersionAttribute = "Version";

        /// <summary>
        /// between the date and the version at the start of a constituency allocation file's name, such as
        /// 1912-12-12-v1.constituencyallocation.xml
        /// </summary>
        public const string VersionSeparator = "-v";

        /// <summary>
        /// what a constituency allocation's populations count, from the Meaning attribute of its Basis element
        /// </summary>
        private enum PopulationMeaning
        {
            /// <summary>
            /// everyone living in the constituency
            /// </summary>
            Population,

            /// <summary>
            /// the citizens, of voting age or not, as in Northern Cyprus
            /// </summary>
            CitizenPopulation,

            /// <summary>
            /// the registered voters
            /// </summary>
            RegisteredVoters,

            /// <summary>
            /// the population split by which roll its electors chose, as in New Zealand, where the Māori electoral
            /// population is the people of Māori descent times the share of Māori electors on the Māori roll, and the
            /// General electoral population is everyone else
            /// </summary>
            ElectoralPopulation,

            /// <summary>
            /// the population the United States House of Representatives is apportioned by: each state's residents, and
            /// in some censuses the federal employees living overseas, with their dependents, counted in their home
            /// states, and up to the 1930 census less the Indians not taxed. The District of Columbia and the territories
            /// aren't included
            /// </summary>
            ApportionmentPopulation,
        }

        /// <summary>
        /// where the electoral threshold is applied when there are constituencies
        /// </summary>
        private enum ElectoralThresholdScope
        {
            /// <summary>
            /// in each constituency, to its own votes, as in Spain
            /// </summary>
            Constituency,

            /// <summary>
            /// to the national votes, with the parties that pass it qualifying in every constituency, as in Northern Cyprus
            /// </summary>
            National,
        }

        /// <summary>
        /// the parties that passed an electoral threshold applied nationally
        /// </summary>
        /// <param name="Qualifying">the names of the national parties that passed it</param>
        /// <param name="Independents">the names of the national parties that are independents, who aren't subject to
        /// it</param>
        private sealed record NationalThreshold(HashSet<string> Qualifying, HashSet<string> Independents);
        private const string PlacedSeatElement = "PlacedSeat";
        private const string ConstituencyAttribute = "Constituency";

        /// <summary>
        /// the party attributes only <see cref="HareCyprusMethod"/> writes, which the other methods remove
        /// </summary>
        private static readonly string[] CyprusPartyAttributes = new[] { FirstAllocationSeatsAttribute, FirstAllocationRemainderAttribute, InSecondAllocationAttribute, SecondAllocationSeatsAttribute, SecondAllocationRemainderAttribute, ThirdAllocationSeatsAttribute };

        /// <summary>
        /// the party attributes only D'Hondt or Sainte-Laguë write, which <see cref="HareCyprusMethod"/> removes
        /// </summary>
        private static readonly string[] DivisorMethodPartyAttributes = new[] { QuotientBonusAttribute, nameof(DHondtSeatDistribution.BaseSeats), nameof(SainteLagueSeatDistribution.ListSeats), nameof(SainteLagueSeatDistribution.OverhangSeats), nameof(SainteLagueSeatDistribution.TotalSeats) };

        /// <summary>
        /// how a constituency's seats are worked out
        /// </summary>
        private enum ConstituencyCalculationMethod
        {
            /// <summary>
            /// shared out among the parties by the method in the Method element
            /// </summary>
            Proportional,

            /// <summary>
            /// all to the party with the most votes, as in Ceuta and Melilla, with the lower ID winning a tie
            /// </summary>
            WinnerTakeAll,
        }

        /// <summary>
        /// a constituency whose seats all go to the party with the most votes
        /// </summary>
        /// <param name="Element">the Constituency element</param>
        /// <param name="Winner">the name of the party with the most votes</param>
        /// <param name="NumberOfSeats">the constituency's seats, which all go to <paramref name="Winner"/></param>
        /// <param name="Turnout">the turnout, or null if it isn't given</param>
        /// <param name="RelevantToResult">whether each relevant kind of invalid or blank vote changed the result, which
        /// with no electoral threshold is always false</param>
        private sealed record WinnerTakeAllConstituency(XElement Element, string Winner, int NumberOfSeats, Turnout? Turnout, IReadOnlyDictionary<string, bool> RelevantToResult);

        /// <summary>
        /// the elements that, with constituencies, go in each Constituency element rather than in the Input element
        /// </summary>
        private static readonly string[] ConstituencyElements = new[] { NumberOfSeatsElement, PartiesElement, SurplusVoteAgreementsElement, MinorityListQuotientBonusElement, InvalidAndBlankVotesElement, InvalidVotesElement, BlankVotesElement, TurnoutBaseElement, TurnoutRawElement, ValidBallotsElement, InvalidBallotsElement };

        /// <summary>
        /// votes whose seats are worked out on their own: the whole election, or one constituency
        /// </summary>
        /// <param name="Name">the constituency, or null for the whole election</param>
        /// <param name="Element">the element with the parties, seats, invalid and blank votes and turnout: the Input
        /// element for the whole election, or a Constituency element</param>
        /// <param name="Available">how to run each algorithm the method has, given the invalid and blank votes that
        /// count toward the electoral threshold</param>
        /// <param name="Turnout">the turnout, or null if it isn't given</param>
        /// <param name="RelevantVotes">the invalid and blank votes with RelevantToCalculation="true", by element name</param>
        /// <param name="InvalidAndBlankVotesInElectoralThreshold">all of <paramref name="RelevantVotes"/> added up</param>
        private sealed record District(string? Name, XElement Element, Dictionary<string, Func<long, SeatDistributionBase>> Available, Turnout? Turnout, IReadOnlyDictionary<string, long> RelevantVotes, long InvalidAndBlankVotesInElectoralThreshold);

        /// <summary>
        /// how many times to run the algorithms when including performance, and how long to wait along the way. The
        /// waits are in ticks of 100 nanoseconds, so 10,000 ticks is a millisecond. Neither wait lines up with what .NET
        /// actually waits for before switching to optimized code (tiered compilation, with the default settings):
        /// - StartupQuietPeriodTicks: .NET only starts counting calls once about 100 milliseconds have passed without
        ///   any method being compiled for the first time, and that clock restarts every time one is. Waiting before
        ///   the first run happens before most of the algorithms' code has been compiled at all, so the first untimed
        ///   run compiles it and restarts .NET's clock after this wait is already over. Calls made before .NET starts
        ///   counting don't count, so what really gets past its quiet period is enough untimed runs.
        /// - PostUntimedRunsTicks: once counting starts, a method is queued to be compiled with optimizations after
        ///   about 30 calls, which happens on a background thread. With Dynamic PGO, on by default, it goes through
        ///   that twice, first to an instrumented version that records how it's used and then to the final one. This
        ///   wait only gives compiles that are already queued time to finish. It can't get a method there that hasn't
        ///   been called enough, such as the top-level method of each algorithm, which is called just once a run. Those
        ///   only get there with more untimed runs. A long wait can also make the timed runs slower, since the CPU
        ///   may slow down and its caches go cold while idle, which is why the waits keep the CPU busy instead
        /// The 100 milliseconds and 30 calls are what <see cref="CallCountingDelayMsVariable"/> and
        /// <see cref="CallCountThresholdVariable"/> change. Two other things often matter more: Dynamic PGO
        /// (<see cref="TieredPGOVariable"/>) adds its instrumented stage, and the .NET libraries themselves (List,
        /// Dictionary, LINQ, decimal and so on) come precompiled as ReadyToRun code (<see cref="ReadyToRunVariable"/>),
        /// which isn't fully optimized and is only replaced through tiered compilation. Turning off
        /// <see cref="TieredCompilationVariable"/> and <see cref="ReadyToRunVariable"/> together compiles everything
        /// fully optimized the first time it runs, so hardly any untimed runs are needed
        /// </summary>
        /// <param name="UntimedRuns">how many times to run all the algorithms before timing them, 0 or more</param>
        /// <param name="TimedRuns">how many times to time each algorithm, 1 or more</param>
        /// <param name="StartupQuietPeriodTicks">ticks to wait before the first run, 0 or more</param>
        /// <param name="PostUntimedRunsTicks">ticks to wait between the untimed and timed runs, 0 or more</param>
        /// <param name="EnvironmentVariables">.NET settings to run with, by environment variable, in the order given, with
        /// on and off as 1 and 0. Settings left out stay as they are</param>
        private sealed record PerformanceRuns(int UntimedRuns, int TimedRuns, long StartupQuietPeriodTicks, long PostUntimedRunsTicks, IReadOnlyDictionary<string, int> EnvironmentVariables);

        /// <summary>
        /// whether .NET first compiles methods quickly and later again with optimizations. When off, methods are compiled
        /// with optimizations the first time
        /// </summary>
        private const string TieredCompilationVariable = "DOTNET_TieredCompilation";

        /// <summary>
        /// whether .NET records how methods are used before compiling them with optimizations (Dynamic PGO)
        /// </summary>
        private const string TieredPGOVariable = "DOTNET_TieredPGO";

        /// <summary>
        /// whether .NET uses the precompiled code that comes with assemblies such as its own libraries. When off, that
        /// code is compiled when it runs, like the program's
        /// </summary>
        private const string ReadyToRunVariable = "DOTNET_ReadyToRun";

        /// <summary>
        /// milliseconds .NET waits without new methods being compiled before it starts counting calls
        /// </summary>
        private const string CallCountingDelayMsVariable = "DOTNET_TC_CallCountingDelayMs";

        /// <summary>
        /// calls before .NET queues a method to be compiled with optimizations
        /// </summary>
        private const string CallCountThresholdVariable = "DOTNET_TC_CallCountThreshold";

        /// <summary>
        /// the environment variables the EnvironmentVariables element can set: whether each is an on/off switch, written
        /// true or false, or else a whole number, and the lowest whole number it can be
        /// </summary>
        private static readonly Dictionary<string, (bool IsSwitch, int Minimum)> SupportedEnvironmentVariables = new Dictionary<string, (bool IsSwitch, int Minimum)>
        {
            [TieredCompilationVariable] = (true, 0),
            [TieredPGOVariable] = (true, 0),
            [ReadyToRunVariable] = (true, 0),
            [CallCountingDelayMsVariable] = (false, 0),
            [CallCountThresholdVariable] = (false, 1),
        };

        private const string EnvironmentVariablesElement = "EnvironmentVariables";

        /// <summary>
        /// set in the environment of a copy of this program started to apply tiered compilation settings, so a copy
        /// that still doesn't have them fails rather than starting another copy
        /// </summary>
        private const string RelaunchedEnvironmentVariable = "CalculateParliamentaryApportionment_Relaunched";

        /// <summary>
        /// algorithms that don't give out seats in order, so they leave <see cref="SeatDistributionBase.OrderedSeats"/>
        /// empty
        /// </summary>
        private static readonly HashSet<string> UnorderedAlgorithms = new HashSet<string> { DivisorRoundingAlgorithm };

        /// <summary>
        /// the result of running one algorithm
        /// </summary>
        /// <param name="Name">the algorithm</param>
        /// <param name="Results">the seat distribution it worked out for each district, in order</param>
        /// <param name="Elapsed">the median of its timed runs, each covering all the districts, or null if performance
        /// isn't included</param>
        private sealed record AlgorithmResult(string Name, List<SeatDistributionBase> Results, TimeSpan? Elapsed);

        /// <summary>
        /// entry point
        /// </summary>
        /// <param name="args">the path of the XML file, whose name says what kind of file it is: ending in
        /// <see cref="ElectionFileSuffix"/> or <see cref="ConstituencyAllocationFileSuffix"/></param>
        /// <returns>0 on success, 1 on failure, in which case the file is left unchanged</returns>
        public static int Main(string[] args)
        {
            int rc;
            if (args.Length == 1)
            {
                string sPath = args[0];
                try
                {
                    bool bAllocation = IsConstituencyAllocationFile(sPath);
                    bool bConstituencyElection = IsConstituencyElectionFile(sPath);
                    if (!bAllocation && !bConstituencyElection && !sPath.EndsWith(ElectionFileSuffix, StringComparison.OrdinalIgnoreCase))
                        throw new FormatException($"the file name has to end in {ElectionFileSuffix} or {ConstituencyAllocationFileSuffix} or {ConstituencyAllocationAdHocFileSuffix} or {ConstituencyElectionFileSuffix}, or have {ConstituencyAllocationEquivalentInfix}, {ConstituencyAllocationAlternateInfix} or {ConstituencyElectionAlternateInfix} and end in .xml");
                    XDocument doc = XDocument.Load(sPath);
                    XElement input = GetRequiredElement(doc.Root!, InputElement);
                    if (bConstituencyElection)
                    {
                        rc = RunConstituencyElection(sPath, doc, input);
                    }
                    else if (bAllocation)
                    {
                        rc = IsAdHocConstituencyAllocationFile(sPath)
                            ? RunAdHocConstituencyAllocation(sPath, doc, input)
                            : RunConstituencyAllocation(sPath, doc, input);
                    }
                    else
                    {
                        XElement method = GetRequiredElement(input, MethodElement);
                        string sMethod = (string)method;
                        PerformanceRuns? performance = ReadPerformanceRuns(input);
                        CheckBallots(input);
                        XElement? constituencies = input.Element(ConstituenciesElement);
                        CheckConstituencyAllocation(sPath, input, constituencies);
                        rc = sMethod == HareCyprusMethod
                            ? RunCyprusMethod(sPath, doc, input, method, performance, constituencies)
                            : RunDivisorMethod(sPath, doc, input, method, sMethod, performance, constituencies);
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or XmlException or ArgumentException or InvalidOperationException or FormatException or OverflowException or Win32Exception)
                {
                    Console.Error.WriteLine($"{sPath}: {ex.Message}");
                    rc = 1;
                }
            }
            else
            {
                Console.Error.WriteLine($"usage: CalculateParliamentaryApportionment <path of a *{ElectionFileSuffix}, *{ConstituencyAllocationFileSuffix}, *{ConstituencyAllocationAdHocFileSuffix}, *{ConstituencyElectionFileSuffix}, *{ConstituencyAllocationEquivalentInfix}*.xml, *{ConstituencyAllocationAlternateInfix}*.xml or *{ConstituencyElectionAlternateInfix}*.xml file>");
                rc = 1;
            }
            return rc;
        }

        /// <summary>
        /// works out the seats with D'Hondt or Sainte-Laguë, each district on its own, and writes them to the file
        /// </summary>
        /// <param name="sMethod">the method from the Method element</param>
        /// <param name="performance">how many times to run the algorithms, or null if performance isn't included</param>
        /// <param name="constituencies">the Constituencies element, or null without constituencies</param>
        /// <returns>0 on success, or the exit code of a copy started for the tiered compilation settings</returns>
        private static int RunDivisorMethod(string sPath, XDocument doc, XElement input, XElement method, string sMethod, PerformanceRuns? performance, XElement? constituencies)
        {
            if (input.Element(RemainingSeatsElectoralThresholdElement) != null) throw new FormatException($"{RemainingSeatsElectoralThresholdElement} is only for {HareCyprusMethod}");
            if (sMethod != DHondtMethod && input.Descendants(PartyElement).Any(p => p.Attribute(IndependentAttribute) != null)) throw new FormatException($"{IndependentAttribute} is only for {DHondtMethod} and {HareCyprusMethod}");
            if (sMethod != DHondtMethod && ReadElectoralThresholdScope(input) == ElectoralThresholdScope.National) throw new FormatException($"{ScopeAttribute}=\"{ElectoralThresholdScope.National}\" for {ElectoralThresholdElement} is only for {DHondtMethod} and {HareCyprusMethod}");
            if (sMethod != DHondtMethod && ReadElectoralThresholdComparison(input) != ElectoralThresholdComparison.AtLeast) throw new FormatException($"{ComparisonAttribute}=\"{ReadElectoralThresholdComparison(input)}\" for {ElectoralThresholdElement} is only for {DHondtMethod} and {HareCyprusMethod}");
            List<District> districts;
            List<WinnerTakeAllConstituency> winnerTakeAll = new List<WinnerTakeAllConstituency>();
            NationalThreshold? nationalThreshold = null;
            if (constituencies == null)
            {
                if (input.Element(NationalPartiesElement) != null) throw new FormatException($"{NationalPartiesElement} is only for {ConstituenciesElement}");
                districts = [ReadDistrict(input, input, null, sMethod, 0, null)];
            }
            else
            {
                //without constituencies the election's own votes are the national votes, so this only matters with them
                if (ReadElectoralThresholdScope(input) == ElectoralThresholdScope.National) nationalThreshold = ReadNationalThreshold(input, constituencies);
                districts = ReadConstituencies(input, constituencies, sMethod, winnerTakeAll, nationalThreshold);
            }
            List<string> algorithms = ReadAlgorithms(method, sMethod, districts[0].Available.Keys);

            //the input has been checked by now, so a copy started for the tiered compilation settings only fails
            //on something that happens while calculating
            int? copyExitCode = RelaunchIfNeeded(sPath, performance);
            int rc;
            if (copyExitCode == null)
            {
                List<AlgorithmResult> results = RunAlgorithms(algorithms, districts, performance);
                AlgorithmResult verified = GetVerifiedResults(districts, results);
                SaveOutput(sPath, doc, input, GenerateOutputXElementDivisorMethod(input, constituencies, districts, winnerTakeAll, nationalThreshold, verified, performance, results));
                rc = 0;
            }
            else //the copy did the work and wrote any error itself
            {
                rc = copyExitCode.Value;
            }
            return rc;
        }

        /// <summary>
        /// after the D'Hondt or Sainte-Laguë calculation, writes the results to the party elements, and with
        /// constituencies to each Constituency element's own Output element and the NationalParty elements, and builds the
        /// Output element that goes after the Input element, with the Performance element last when performance is
        /// included
        /// </summary>
        /// <param name="constituencies">the Constituencies element, or null without constituencies</param>
        /// <param name="districts">the Proportional constituencies, or the whole election without constituencies</param>
        /// <param name="winnerTakeAll">the WinnerTakeAll constituencies</param>
        /// <param name="nationalThreshold">the parties that pass a national electoral threshold, or null without one</param>
        /// <param name="verified">the results every algorithm agreed on</param>
        /// <param name="performance">how many times the algorithms ran, or null if performance isn't included</param>
        /// <param name="results">every algorithm's results, with how long each took</param>
        /// <returns>the Output element</returns>
        private static XElement GenerateOutputXElementDivisorMethod(XElement input, XElement? constituencies, List<District> districts, List<WinnerTakeAllConstituency> winnerTakeAll, NationalThreshold? nationalThreshold, AlgorithmResult verified, PerformanceRuns? performance, List<AlgorithmResult> results)
        {
            List<Dictionary<string, bool>> relevance = districts.Zip(verified.Results).Select(p => FindRelevanceToResult(p.First, verified.Name, p.Second)).ToList();
            XElement output;
            SeatDistributionBase r;
            if (constituencies == null)
            {
                r = verified.Results[0];
                WritePartyResults(input, r);
                output = BuildOutput(input, r, districts[0].Turnout, relevance[0]);
            }
            else
            {
                for (int i = 0; i < districts.Count; i++)
                {
                    District d = districts[i];
                    r = verified.Results[i];
                    WritePartyResults(d.Element, r);
                    d.Element.Element(OutputElement)?.Remove();
                    d.Element.Add(BuildOutput(d.Element, r, d.Turnout, relevance[i]));
                }
                foreach (WinnerTakeAllConstituency w in winnerTakeAll) WriteWinnerTakeAllResults(w);
                output = WriteNationalResults(input, constituencies, districts, verified.Results, winnerTakeAll, relevance.Cast<IReadOnlyDictionary<string, bool>>().Concat(winnerTakeAll.Select(w => w.RelevantToResult)).ToList());
                if (nationalThreshold != null)
                {
                    foreach (XElement next in GetRequiredElement(input, NationalPartiesElement).Elements(NationalPartyElement))
                    {
                        string sParty = (string)GetRequiredAttribute(next, NameAttribute);
                        next.SetAttributeValue(AboveThresholdAttribute, nationalThreshold.Independents.Contains(sParty) ? null : nationalThreshold.Qualifying.Contains(sParty));
                    }
                }
            }
            if (performance != null) output.Add(BuildPerformance(performance, results.Select(a => (a.Name, a.Elapsed!.Value))));
            return output;
        }

        /// <summary>
        /// a constituency, or the whole election without constituencies, read for <see cref="HareCyprusMethod"/>
        /// </summary>
        /// <param name="Element">the Constituency element, or the Input element without constituencies</param>
        /// <param name="Votes">the votes of each list, by national party</param>
        /// <param name="Parties">the Party elements by national party</param>
        private sealed record CyprusDistrict(XElement Element, CyprusConstituencyVotes Votes, Dictionary<string, XElement> Parties);

        /// <summary>
        /// works out the seats with <see cref="HareCyprusMethod"/>, with or without constituencies, and writes them to the
        /// file. With performance the whole calculation, across all the constituencies, is timed as its only algorithm,
        /// Base, the same way as for <see cref="RunDivisorMethod"/>
        /// </summary>
        /// <param name="method">the Method element</param>
        /// <param name="performance">how many times to run the calculation, or null if performance isn't included</param>
        /// <param name="constituencies">the Constituencies element, or null without constituencies</param>
        /// <returns>0 on success, or the exit code of a copy started for the tiered compilation settings</returns>
        private static int RunCyprusMethod(string sPath, XDocument doc, XElement input, XElement method, PerformanceRuns? performance, XElement? constituencies)
        {
            List<string> algorithms = ReadAlgorithms(method, HareCyprusMethod, new[] { BaseAlgorithm });
            if (input.Element(FirstDivisorElement) != null) throw new FormatException($"{FirstDivisorElement} isn't for {HareCyprusMethod}");
            SimpleFraction electoralThreshold = SimpleFraction.FromDecimal((decimal)GetRequiredElement(input, ElectoralThresholdElement));
            XElement? remaining = input.Element(RemainingSeatsElectoralThresholdElement);
            SimpleFraction remainingSeatsElectoralThreshold = remaining == null ? electoralThreshold : SimpleFraction.FromDecimal((decimal)remaining);
            QuotaDefinition quota = ReadQuota(input);
            ElectoralThresholdComparison comparison = ReadElectoralThresholdComparison(input);
            if (ReadElectoralThresholdScope(input) != ElectoralThresholdScope.National && GetRequiredElement(input, ElectoralThresholdElement).Attribute(ScopeAttribute) != null)
                throw new FormatException($"{ScopeAttribute} for {ElectoralThresholdElement} can only be {ElectoralThresholdScope.National} for {HareCyprusMethod}, whose thresholds are national");

            List<PoliticalPartyVotes> nationalParties;
            List<CyprusDistrict> districts = new List<CyprusDistrict>();
            if (constituencies == null)
            {
                if (input.Element(NationalPartiesElement) != null) throw new FormatException($"{NationalPartiesElement} is only for {ConstituenciesElement}");
                nationalParties = ReadParties(input);
                CheckIds(nationalParties, 1);
                districts.Add(ReadCyprusDistrict(input, input, "", nationalParties));
            }
            else
            {
                List<(XElement Element, string Name)> read = new List<(XElement Element, string Name)>();
                nationalParties = ReadConstituencies(input, constituencies, (next, sName, parties, iFirstId) =>
                {
                    if (next.Attribute(CalculationMethodAttribute) != null) throw new FormatException($"{CalculationMethodAttribute} isn't for {HareCyprusMethod}");
                    read.Add((next, sName));
                });
                foreach ((XElement element, string sName) in read)
                {
                    try
                    {
                        districts.Add(ReadCyprusDistrict(input, element, sName, nationalParties));
                    }
                    catch (FormatException ex)
                    {
                        throw new FormatException($"{ConstituencyElement} {sName}: {ex.Message}", ex);
                    }
                }
            }
            List<int> independents = ReadIndependents(districts, nationalParties);
            List<CyprusConstituencyVotes> votes = districts.Select(d => d.Votes).ToList();

            //the input has been checked by now, so a copy started for the tiered compilation settings only fails
            //on something that happens while calculating
            int? copyExitCode = RelaunchIfNeeded(sPath, performance);
            int rc;
            if (copyExitCode == null)
            {
                List<(CyprusSeatDistribution Result, TimeSpan? Elapsed)> runs = RunTimed(algorithms.Count, i => SeatDistributions.CalculateCyprusParliamentarySeatDistribution(nationalParties, votes, electoralThreshold, remainingSeatsElectoralThreshold, independents, quota, comparison), performance);
                SaveOutput(sPath, doc, input, GenerateOutputXElementCyprusMethod(input, constituencies, districts, nationalParties, independents, runs[0].Result, performance, algorithms.Zip(runs, (a, run) => (a, run.Elapsed))));
                rc = 0;
            }
            else //the copy did the work and wrote any error itself
            {
                rc = copyExitCode.Value;
            }
            return rc;
        }

        /// <summary>
        /// after the <see cref="HareCyprusMethod"/> calculation, writes the results to the party elements, and with
        /// constituencies to each Constituency element's own Output element and the NationalParty elements, and builds the
        /// Output element that goes after the Input element, with the Performance element last when performance is
        /// included
        /// </summary>
        /// <param name="constituencies">the Constituencies element, or null without constituencies</param>
        /// <param name="districts">the constituencies, or the whole election without constituencies</param>
        /// <param name="nationalParties">the national parties, or the parties without constituencies</param>
        /// <param name="independents">the IDs of the independent candidates</param>
        /// <param name="r">the seat distribution</param>
        /// <param name="performance">how many times the calculation ran, or null if performance isn't included</param>
        /// <param name="timings">the algorithm with how long it took, or null if performance isn't included</param>
        /// <returns>the Output element</returns>
        private static XElement GenerateOutputXElementCyprusMethod(XElement input, XElement? constituencies, List<CyprusDistrict> districts, List<PoliticalPartyVotes> nationalParties, List<int> independents, CyprusSeatDistribution r, PerformanceRuns? performance, IEnumerable<(string Name, TimeSpan? Elapsed)> timings)
        {
            HashSet<string> independentNames = nationalParties.Where(p => independents.Contains(p.Id)).Select(p => p.Name).ToHashSet();
            XElement output;
            if (constituencies == null)
            {
                CyprusDistrict d = districts[0];
                foreach ((string sParty, XElement party) in d.Parties)
                {
                    WriteCyprusPartyResults(party, sParty, r.Constituencies[0], r, independentNames.Contains(sParty));
                    WriteCyprusNationalPartyResults(party, sParty, r);
                }
                output = new XElement(OutputElement,
                    BuildCyprusConstituencyOutput(input, r.Constituencies[0]).Elements(),
                    BuildCyprusSecondAllocationOutput(r));
            }
            else
            {
                foreach ((CyprusDistrict d, CyprusConstituencySeatDistribution cr) in districts.Zip(r.Constituencies))
                {
                    foreach ((string sParty, XElement party) in d.Parties) WriteCyprusPartyResults(party, sParty, cr, r, independentNames.Contains(sParty));
                    d.Element.Element(OutputElement)?.Remove();
                    d.Element.Add(BuildCyprusConstituencyOutput(d.Element, cr));
                }
                foreach (XElement next in GetRequiredElement(input, NationalPartiesElement).Elements(NationalPartyElement))
                {
                    string sParty = (string)GetRequiredAttribute(next, NameAttribute);
                    next.SetAttributeValue(VotesAttribute, nationalParties.Single(p => p.Name == sParty).Votes);
                    next.SetAttributeValue(SeatsAttribute, r.Seats[sParty]);
                    next.SetAttributeValue(AboveThresholdAttribute, independentNames.Contains(sParty) ? null : !r.PoliticalPartiesBelowElectoralThreshold.Contains(sParty));
                    next.SetAttributeValue(FirstAllocationSeatsAttribute, r.FirstAllocationSeats[sParty]);
                    next.SetAttributeValue(FirstAllocationRemainderAttribute, r.FirstAllocationRemainders[sParty]);
                    WriteCyprusNationalPartyResults(next, sParty, r);
                }
                List<XElement> all = constituencies.Elements(ConstituencyElement).ToList();
                Turnout? turnout = SumTurnout(all);
                output = new XElement(OutputElement,
                    turnout == null ? null : new XElement(TurnoutBaseElement, new XAttribute(MeaningAttribute, turnout.BaseMeaning), turnout.Base),
                    turnout == null ? null : new XElement(TurnoutRawElement, new XAttribute(MeaningAttribute, turnout.RawMeaning), turnout.Raw),
                    turnout == null ? null : new XElement(TurnoutPercentageElement, turnout.Percentage),
                    all.Any(HasInvalidOrBlankVotes) ? new XElement(TotalVotesElement, checked(r.PartyVotes + all.Sum(GetInvalidAndBlankVotes))) : null,
                    InvalidAndBlankVotesOutputElements.Select(n => SumElement(all, n)),
                    BallotsElements.Select(n => SumBallots(all, n)),
                    new XElement(nameof(CyprusSeatDistribution.PartyVotes), r.PartyVotes),
                    new XElement(nameof(CyprusSeatDistribution.UnfilledSeatsAfterFirstAllocation), r.UnfilledSeatsAfterFirstAllocation),
                    BuildCyprusSecondAllocationOutput(r),
                    new XElement(nameof(CyprusSeatDistribution.PlacedSeats), r.PlacedSeats.Select(s => new XElement(PlacedSeatElement,
                        new XAttribute(nameof(CyprusPlacedSeat.Allocation), s.Allocation),
                        new XAttribute(nameof(CyprusPlacedSeat.PoliticalParty), s.PoliticalParty),
                        new XAttribute(ConstituencyAttribute, s.Constituency)))));
            }
            if (performance != null) output.Add(BuildPerformance(performance, timings.Select(t => (t.Name, t.Elapsed!.Value))));
            return output;
        }

        /// <summary>
        /// reads a constituency, or the whole election without constituencies, for <see cref="HareCyprusMethod"/>,
        /// rejecting what isn't for it. Each list is identified by its national party, which can only have one list in it
        /// </summary>
        /// <param name="district">the Constituency element, or the Input element without constituencies</param>
        /// <param name="sName">the constituency's name, or empty without constituencies</param>
        /// <param name="nationalParties">the national parties, or the parties without constituencies</param>
        private static CyprusDistrict ReadCyprusDistrict(XElement input, XElement district, string sName, List<PoliticalPartyVotes> nationalParties)
        {
            foreach (string sElement in new[] { SurplusVoteAgreementsElement, MinorityListQuotientBonusElement })
            {
                if (district.Element(sElement) != null) throw new FormatException($"{sElement} isn't for {HareCyprusMethod}");
            }
            List<XElement> partyElements = GetRequiredElement(district, PartiesElement).Elements(PartyElement).ToList();
            foreach (string sAttribute in new[] { MinorityListAttribute, ElectorateSeatsAttribute })
            {
                if (partyElements.Any(p => p.Attribute(sAttribute) != null)) throw new FormatException($"{sAttribute} isn't for {HareCyprusMethod}");
            }
            if (ReadRelevantInvalidAndBlankVotes(district).Count > 0) throw new FormatException($"for {HareCyprusMethod} the electoral thresholds are percentages of the valid votes, so {RelevantToCalculationAttribute} can't be true");
            CheckElectoralThresholdBase(input, district);
            ReadTurnout(district);

            Dictionary<string, int> ids = nationalParties.ToDictionary(p => p.Name, p => p.Id);
            Dictionary<string, XElement> parties = new Dictionary<string, XElement>();
            List<PoliticalPartyVotes> votes = new List<PoliticalPartyVotes>();
            foreach (XElement next in partyElements)
            {
                //without constituencies a party is its own national party
                string sParty = district == input ? (string)GetRequiredAttribute(next, NameAttribute) : GetNationalParty(next);
                if (!parties.TryAdd(sParty, next)) throw new FormatException($"{sParty} has more than one list");
                votes.Add(new PoliticalPartyVotes(ids[sParty], sParty, (long)GetRequiredAttribute(next, VotesAttribute)));
            }
            return new CyprusDistrict(district, new CyprusConstituencyVotes(sName, (int)GetRequiredElement(district, NumberOfSeatsElement), votes), parties);
        }

        /// <summary>
        /// reads the Independent attributes of the lists, where every list of a national party has to agree
        /// </summary>
        /// <returns>the IDs of the national parties that are independents</returns>
        private static List<int> ReadIndependents(List<CyprusDistrict> districts, List<PoliticalPartyVotes> nationalParties)
        {
            Dictionary<string, bool> independent = new Dictionary<string, bool>();
            foreach ((string sParty, XElement party) in districts.SelectMany(d => d.Parties))
            {
                bool isIndependent = (bool?)party.Attribute(IndependentAttribute) == true;
                if (independent.TryGetValue(sParty, out bool previous) && previous != isIndependent) throw new FormatException($"some of {sParty}'s lists have {IndependentAttribute}=\"true\" and some don't");
                independent[sParty] = isIndependent;
            }
            return nationalParties.Where(p => independent[p.Name]).Select(p => p.Id).ToList();
        }

        /// <summary>
        /// sets a list's <see cref="HareCyprusMethod"/> attributes from its constituency's results, replacing any
        /// existing ones and removing those only D'Hondt or Sainte-Laguë write
        /// </summary>
        /// <param name="sParty">the list's national party</param>
        /// <param name="isIndependent">whether the list is an independent, which gets no AboveThreshold attribute</param>
        private static void WriteCyprusPartyResults(XElement party, string sParty, CyprusConstituencySeatDistribution cr, CyprusSeatDistribution r, bool isIndependent)
        {
            foreach (string sAttribute in DivisorMethodPartyAttributes) party.SetAttributeValue(sAttribute, null);
            party.SetAttributeValue(AboveThresholdAttribute, isIndependent ? null : !r.PoliticalPartiesBelowElectoralThreshold.Contains(sParty));
            party.SetAttributeValue(FirstAllocationSeatsAttribute, cr.FirstAllocationSeats[sParty]);
            party.SetAttributeValue(FirstAllocationRemainderAttribute, cr.FirstAllocationRemainders[sParty]);
            party.SetAttributeValue(SecondAllocationSeatsAttribute, cr.SecondAllocationSeats.TryGetValue(sParty, out int iSecond) ? iSecond : null);
            party.SetAttributeValue(ThirdAllocationSeatsAttribute, cr.ThirdAllocationSeats.TryGetValue(sParty, out int iThird) ? iThird : null);
            party.SetAttributeValue(SeatsAttribute, cr.Seats[sParty]);
        }

        /// <summary>
        /// sets a party's national <see cref="HareCyprusMethod"/> attributes about the second and third allocations,
        /// replacing any existing ones. The seats from them are only there for a party in the second allocation, and
        /// the remainder after it too. On a Party element without constituencies these replace the constituency's
        /// </summary>
        private static void WriteCyprusNationalPartyResults(XElement party, string sParty, CyprusSeatDistribution r)
        {
            bool isInSecondAllocation = r.SecondAllocationParties.Contains(sParty);
            party.SetAttributeValue(InSecondAllocationAttribute, isInSecondAllocation);
            party.SetAttributeValue(SecondAllocationSeatsAttribute, isInSecondAllocation ? r.SecondAllocationSeats[sParty] : null);
            party.SetAttributeValue(SecondAllocationRemainderAttribute, isInSecondAllocation ? r.SecondAllocationRemainders[sParty] : null);
            party.SetAttributeValue(ThirdAllocationSeatsAttribute, isInSecondAllocation ? r.ThirdAllocationSeats[sParty] : null);
        }

        /// <summary>
        /// builds a constituency's Output element for <see cref="HareCyprusMethod"/>, with TurnoutPercentage only when it
        /// has turnout and TotalVotes only when it has invalid or blank votes
        /// </summary>
        /// <param name="district">the Constituency element, or the Input element without constituencies</param>
        private static XElement BuildCyprusConstituencyOutput(XElement district, CyprusConstituencySeatDistribution cr)
        {
            Turnout? turnout = ReadTurnout(district);
            return new XElement(OutputElement,
                turnout == null ? null : new XElement(TurnoutPercentageElement, turnout.Percentage),
                HasInvalidOrBlankVotes(district) ? new XElement(TotalVotesElement, checked(cr.PartyVotes + GetInvalidAndBlankVotes(district))) : null,
                new XElement(nameof(CyprusConstituencySeatDistribution.PartyVotes), cr.PartyVotes),
                new XElement(QuotaElement, cr.Quota),
                new XElement(nameof(CyprusConstituencySeatDistribution.UnfilledSeatsAfterFirstAllocation), cr.UnfilledSeatsAfterFirstAllocation));
        }

        /// <summary>
        /// builds the national Output elements about the second allocation for <see cref="HareCyprusMethod"/>, with
        /// SecondAllocationQuota only when the first allocation left seats unfilled
        /// </summary>
        private static IEnumerable<XElement> BuildCyprusSecondAllocationOutput(CyprusSeatDistribution r)
        {
            yield return new XElement(nameof(CyprusSeatDistribution.SecondAllocationVotes), r.SecondAllocationVotes);
            if (r.SecondAllocationQuota != null) yield return new XElement(nameof(CyprusSeatDistribution.SecondAllocationQuota), r.SecondAllocationQuota);
            yield return new XElement(nameof(CyprusSeatDistribution.UnfilledSeatsAfterSecondAllocation), r.UnfilledSeatsAfterSecondAllocation);
        }

        /// <summary>
        /// reads the inputs of one district and gets how to work out its seats with each algorithm the method has.
        /// The method, first divisor and electoral threshold come from the Input element, and everything else from
        /// the district's own element
        /// </summary>
        /// <param name="input">the Input element</param>
        /// <param name="district">the Input element for the whole election, or a Constituency element</param>
        /// <param name="sName">the constituency, or null for the whole election</param>
        /// <param name="sMethod">the method from the Method element</param>
        /// <param name="iIdOffset">what to take off each party's ID so the district's IDs start from 1, which is 0 for
        /// the whole election</param>
        /// <param name="nationalThreshold">the parties that passed an electoral threshold applied nationally, or null to
        /// apply it to the district's own votes</param>
        private static District ReadDistrict(XElement input, XElement district, string? sName, string sMethod, int iIdOffset, NationalThreshold? nationalThreshold)
        {
            List<PoliticalPartyVotes> parties = ReadParties(district).Select(p => p with { Id = p.Id - iIdOffset }).ToList();
            List<(int, int)> agreements = ReadSurplusVoteAgreements(district, parties);
            int iNumberOfSeats = (int)GetRequiredElement(district, NumberOfSeatsElement);
            SimpleFraction electoralThreshold = SimpleFraction.FromDecimal((decimal)GetRequiredElement(input, ElectoralThresholdElement));
            XElement? firstDivisor = input.Element(FirstDivisorElement);
            Dictionary<int, int>? electorateSeats = ReadElectorateSeats(district, parties);
            List<int> minorityLists = ReadMinorityLists(district, parties);
            XElement? minorityListQuotientBonus = district.Element(MinorityListQuotientBonusElement);
            Dictionary<string, long> relevantVotes = ReadRelevantInvalidAndBlankVotes(district);
            CheckElectoralThresholdBase(input, district);
            Turnout? turnout = ReadTurnout(district);
            Dictionary<string, Func<long, SeatDistributionBase>> available;
            if (sMethod == DHondtMethod)
            {
                if (firstDivisor != null) throw new FormatException($"{FirstDivisorElement} is only for {SainteLagueMethod}");
                if (electorateSeats != null) throw new FormatException($"{ElectorateSeatsAttribute} is only for {SainteLagueMethod}");
                SimpleFraction? bonus = minorityListQuotientBonus == null ? null : SimpleFraction.FromDecimal((decimal)minorityListQuotientBonus);
                QuotaDefinition quota = ReadQuota(input);
                ElectoralThresholdComparison comparison = ReadElectoralThresholdComparison(input);
                List<(XElement Element, PoliticalPartyVotes Votes)> partyElements = GetRequiredElement(district, PartiesElement).Elements(PartyElement).Zip(parties).ToList();
                List<int> independents = partyElements.Where(p => (bool?)p.Element.Attribute(IndependentAttribute) == true).Select(p => p.Votes.Id).ToList();
                List<int>? nationallyQualifying = null;
                if (nationalThreshold != null)
                {
                    //the threshold is a percentage of all the national votes, which the seats would change without
                    if (relevantVotes.Count > 0) throw new FormatException($"with {ScopeAttribute}=\"{ElectoralThresholdScope.National}\" for {ElectoralThresholdElement}, {RelevantToCalculationAttribute} can't be true");
                    nationallyQualifying = partyElements.Where(p => nationalThreshold.Qualifying.Contains(GetNationalParty(p.Element))).Select(p => p.Votes.Id).ToList();
                }
                available = new Dictionary<string, Func<long, SeatDistributionBase>>
                {
                    [BaseAlgorithm] = lInvalidAndBlankVotes => SeatDistributions.CalculateDHondtParliamentarySeatDistributionSingleDistrict(parties, agreements, iNumberOfSeats, electoralThreshold, minorityLists, bonus, lInvalidAndBlankVotes, quota, comparison, nationallyQualifying, independents),
                };
            }
            else if (sMethod == SainteLagueMethod)
            {
                if (input.Element(QuotaElement) != null) throw new FormatException($"{QuotaElement} isn't for {SainteLagueMethod}, which gives no seats from whole quotas");
                if (minorityLists.Count > 0) throw new FormatException($"{MinorityListAttribute} is only for {DHondtMethod}");
                if (minorityListQuotientBonus != null) throw new FormatException($"{MinorityListQuotientBonusElement} is only for {DHondtMethod}");
                SimpleFraction? fraction = firstDivisor == null ? null : new SimpleFraction(
                    (long)GetRequiredAttribute(firstDivisor, NumeratorAttribute),
                    (long)GetRequiredAttribute(firstDivisor, DenominatorAttribute));
                available = new Dictionary<string, Func<long, SeatDistributionBase>>
                {
                    [OrderedSeatsAlgorithm] = lInvalidAndBlankVotes => SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrict(parties, agreements, iNumberOfSeats, electoralThreshold, fraction, electorateSeats, lInvalidAndBlankVotes),
                    [QuotientTableAlgorithm] = lInvalidAndBlankVotes => SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrictUsingQuotientTable(parties, agreements, iNumberOfSeats, electoralThreshold, fraction, electorateSeats, lInvalidAndBlankVotes),
                    [DivisorRoundingAlgorithm] = lInvalidAndBlankVotes => SeatDistributions.CalculateSainteLagueParliamentarySeatDistributionSingleDistrictUsingDivisorRounding(parties, agreements, iNumberOfSeats, electoralThreshold, fraction, electorateSeats, lInvalidAndBlankVotes),
                };
            }
            else
            {
                throw new FormatException($"{MethodElement} must be {DHondtMethod}, {SainteLagueMethod} or {HareCyprusMethod}, not {sMethod}");
            }
            return new District(sName, district, available, turnout, relevantVotes, checked(relevantVotes.Values.Sum()));
        }

        /// <summary>
        /// reads the NationalParties element and each Constituency element in the Constituencies element. National
        /// party IDs go from 1 for the national party with the most votes across all constituencies, and constituency
        /// party IDs carry on from there, constituency by constituency in the order listed, with a party with more votes
        /// in its constituency having a lower ID. Each constituency party belongs to the national party named by its
        /// NationalParty attribute, or by its own name without one, and each national party needs at least one. Each
        /// constituency's optional CalculationMethod attribute says how its seats are worked out, Proportional without
        /// it, and at least one constituency has to be Proportional
        /// </summary>
        /// <param name="sMethod">the method from the Method element</param>
        /// <param name="winnerTakeAll">gets the WinnerTakeAll constituencies, in the order listed</param>
        /// <param name="nationalThreshold">the parties that passed an electoral threshold applied nationally, or null to
        /// apply it in each constituency</param>
        /// <returns>the Proportional constituencies, in the order listed</returns>
        private static List<District> ReadConstituencies(XElement input, XElement constituencies, string sMethod, List<WinnerTakeAllConstituency> winnerTakeAll, NationalThreshold? nationalThreshold)
        {
            List<District> ret = new List<District>();
            ReadConstituencies(input, constituencies, (next, sName, parties, iFirstId) =>
            {
                ConstituencyCalculationMethod calculationMethod = next.Attribute(CalculationMethodAttribute) == null ? ConstituencyCalculationMethod.Proportional : ReadEnum<ConstituencyCalculationMethod>(next, CalculationMethodAttribute);
                switch (calculationMethod)
                {
                    case ConstituencyCalculationMethod.Proportional:
                        ret.Add(ReadDistrict(input, next, sName, sMethod, iFirstId - 1, nationalThreshold));
                        break;
                    case ConstituencyCalculationMethod.WinnerTakeAll:
                        winnerTakeAll.Add(ReadWinnerTakeAll(next, parties));
                        break;
                    default:
                        throw new InvalidOperationException($"unexpected {CalculationMethodAttribute} {calculationMethod}");
                }
            });
            if (ret.Count == 0) throw new FormatException($"at least one {ConstituencyElement} has to be {nameof(ConstituencyCalculationMethod.Proportional)}");
            return ret;
        }

        /// <summary>
        /// reads the NationalParties element and checks each Constituency element in the Constituencies element, the
        /// part that doesn't depend on the method. National party IDs go from 1 for the national party with the most
        /// votes across all constituencies, and constituency party IDs carry on from there, constituency by constituency
        /// in the order listed, with a party with more votes in its constituency having a lower ID. Each constituency
        /// party belongs to the national party named by its NationalParty attribute, or by its own name without one, and
        /// each national party needs at least one
        /// </summary>
        /// <param name="readConstituency">reads the rest of a constituency, given its Constituency element, its name, its
        /// parties as listed, with their IDs checked, and the ID of its party with the most votes. A FormatException it
        /// throws gets the constituency's name added</param>
        /// <returns>the national parties as listed, with their votes across all constituencies</returns>
        private static List<PoliticalPartyVotes> ReadConstituencies(XElement input, XElement constituencies, Action<XElement, string, List<PoliticalPartyVotes>, int> readConstituency)
        {
            foreach (string sElement in ConstituencyElements)
            {
                if (input.Element(sElement) != null) throw new FormatException($"with {ConstituenciesElement}, {sElement} goes in each {ConstituencyElement} rather than in {InputElement}");
            }

            List<PoliticalPartyVotes> nationalParties = new List<PoliticalPartyVotes>();
            Dictionary<string, long> nationalVotes = new Dictionary<string, long>();
            foreach (XElement next in GetRequiredElement(input, NationalPartiesElement).Elements(NationalPartyElement))
            {
                string sParty = (string)GetRequiredAttribute(next, NameAttribute);
                if (!nationalVotes.TryAdd(sParty, 0)) throw new FormatException($"{sParty} is listed more than once in {NationalPartiesElement}");
                nationalParties.Add(new PoliticalPartyVotes((int)GetRequiredAttribute(next, IdAttribute), sParty, 0));
            }

            HashSet<string> names = new HashSet<string>();
            HashSet<string> used = new HashSet<string>();
            int iNextId = nationalParties.Count + 1;
            foreach (XElement next in constituencies.Elements(ConstituencyElement))
            {
                string sName = (string)GetRequiredAttribute(next, NameAttribute);
                if (!names.Add(sName)) throw new FormatException($"{sName} is listed more than once in {ConstituenciesElement}");
                try
                {
                    List<PoliticalPartyVotes> parties = ReadParties(next);
                    CheckIds(parties, iNextId);
                    foreach ((XElement party, PoliticalPartyVotes votes) in GetRequiredElement(next, PartiesElement).Elements(PartyElement).Zip(parties))
                    {
                        string sNationalParty = GetNationalParty(party);
                        if (!nationalVotes.ContainsKey(sNationalParty)) throw new FormatException($"{votes.Name}'s national party {sNationalParty} isn't in {NationalPartiesElement}");
                        nationalVotes[sNationalParty] = checked(nationalVotes[sNationalParty] + votes.Votes);
                        used.Add(sNationalParty);
                    }
                    readConstituency(next, sName, parties, iNextId);
                    iNextId += parties.Count;
                }
                catch (FormatException ex)
                {
                    throw new FormatException($"{ConstituencyElement} {sName}: {ex.Message}", ex);
                }
            }

            string? sUnused = nationalParties.Select(p => p.Name).FirstOrDefault(n => !used.Contains(n));
            if (sUnused != null) throw new FormatException($"national party {sUnused} has no party in any {ConstituencyElement}");
            List<PoliticalPartyVotes> ret = nationalParties.Select(p => p with { Votes = nationalVotes[p.Name] }).ToList();
            try
            {
                CheckIds(ret, 1);
            }
            catch (FormatException ex)
            {
                throw new FormatException($"{NationalPartiesElement}: {ex.Message}", ex);
            }
            SumTurnout(constituencies.Elements(ConstituencyElement).ToList()); //checks the constituencies agree on what turnout counts
            return ret;
        }

        /// <summary>
        /// reads a WinnerTakeAll constituency, which has no electoral threshold, so none of the proportional extras
        /// </summary>
        /// <param name="constituency">the Constituency element</param>
        /// <param name="parties">the constituency's parties, with their IDs already checked</param>
        private static WinnerTakeAllConstituency ReadWinnerTakeAll(XElement constituency, List<PoliticalPartyVotes> parties)
        {
            string sMethod = nameof(ConstituencyCalculationMethod.WinnerTakeAll);
            foreach (string sElement in new[] { SurplusVoteAgreementsElement, MinorityListQuotientBonusElement })
            {
                if (constituency.Element(sElement) != null) throw new FormatException($"{sElement} isn't for {sMethod}");
            }
            foreach (string sAttribute in new[] { MinorityListAttribute, ElectorateSeatsAttribute })
            {
                if (GetRequiredElement(constituency, PartiesElement).Elements(PartyElement).Any(p => p.Attribute(sAttribute) != null)) throw new FormatException($"{sAttribute} isn't for {sMethod}");
            }
            int iNumberOfSeats = (int)GetRequiredElement(constituency, NumberOfSeatsElement);
            if (iNumberOfSeats <= 0) throw new FormatException($"{NumberOfSeatsElement} must be positive, not {iNumberOfSeats}");
            if (parties.Count == 0) throw new FormatException($"{sMethod} needs at least one party");
            Dictionary<string, bool> relevance = GetRelevanceToResultElements(ReadRelevantInvalidAndBlankVotes(constituency).Keys).ToDictionary(n => n, n => false);

            //the IDs go down by votes, so the lowest is the most votes and wins a tie
            string sWinner = parties.MinBy(p => p.Id)!.Name;
            return new WinnerTakeAllConstituency(constituency, sWinner, iNumberOfSeats, ReadTurnout(constituency), relevance);
        }

        /// <summary>
        /// sets the Seats attribute of each party in a WinnerTakeAll constituency, replacing any existing one, and replaces
        /// its Output element with one with TurnoutPercentage when it has turnout, TotalVotes when it has invalid or blank
        /// votes, the RelevantToResult elements when any are relevant to the calculation, and PartyVotes
        /// </summary>
        private static void WriteWinnerTakeAllResults(WinnerTakeAllConstituency w)
        {
            long lPartyVotes = 0;
            foreach (XElement next in GetRequiredElement(w.Element, PartiesElement).Elements(PartyElement))
            {
                next.SetAttributeValue(SeatsAttribute, (string)GetRequiredAttribute(next, NameAttribute) == w.Winner ? w.NumberOfSeats : 0);
                lPartyVotes = checked(lPartyVotes + (long)GetRequiredAttribute(next, VotesAttribute));
            }
            w.Element.Element(OutputElement)?.Remove();
            w.Element.Add(new XElement(OutputElement,
                w.Turnout == null ? null : new XElement(TurnoutPercentageElement, w.Turnout.Percentage),
                HasInvalidOrBlankVotes(w.Element) ? new XElement(TotalVotesElement, checked(lPartyVotes + GetInvalidAndBlankVotes(w.Element))) : null,
                BuildRelevanceToResult(w.RelevantToResult),
                new XElement(nameof(SeatDistributionBase.PartyVotes), lPartyVotes)));
        }

        /// <summary>
        /// checks that party IDs go from <paramref name="iFirstId"/> up, each used once, with a party with more votes
        /// having a lower ID
        /// </summary>
        private static void CheckIds(List<PoliticalPartyVotes> parties, int iFirstId)
        {
            List<PoliticalPartyVotes> byId = parties.OrderBy(p => p.Id).ToList();
            for (int i = 0; i < byId.Count; i++)
            {
                if (byId[i].Id != iFirstId + i) throw new FormatException($"the IDs have to go from {iFirstId} to {iFirstId + byId.Count - 1}, one for each party, but {byId[i].Name} has ID {byId[i].Id}");
                if (i > 0 && byId[i].Votes > byId[i - 1].Votes) throw new FormatException($"{byId[i].Name} (ID {byId[i].Id}) has more votes than {byId[i - 1].Name} (ID {byId[i - 1].Id}), but a party with more votes needs a lower ID");
            }
        }

        /// <summary>
        /// gets the national party a constituency's Party element belongs to: its NationalParty attribute, or its name
        /// without one
        /// </summary>
        private static string GetNationalParty(XElement party)
        {
            return (string?)party.Attribute(NationalPartyAttribute) ?? (string)GetRequiredAttribute(party, NameAttribute);
        }

        /// <summary>
        /// sets the Votes and Seats attributes of each NationalParty element, replacing any existing ones, and builds the
        /// national Output element, with votes and seats across all constituencies. The Output element has TurnoutBase,
        /// TurnoutRaw and TurnoutPercentage, added up over the constituencies, only when every constituency has turnout,
        /// TotalVotes only when any has invalid or blank votes, and InvalidVotes, BlankVotes, InvalidAndBlankVotes,
        /// ValidBallots and InvalidBallots, each added up over the constituencies that have it, only when any has it
        /// </summary>
        /// <param name="districts">the Proportional constituencies</param>
        /// <param name="results">the seat distribution of each of <paramref name="districts"/></param>
        /// <param name="winnerTakeAll">the WinnerTakeAll constituencies</param>
        /// <param name="relevance">whether each relevant kind of invalid or blank vote changed the result, for every
        /// constituency</param>
        private static XElement WriteNationalResults(XElement input, XElement constituencies, List<District> districts, List<SeatDistributionBase> results, List<WinnerTakeAllConstituency> winnerTakeAll, List<IReadOnlyDictionary<string, bool>> relevance)
        {
            List<XElement> all = constituencies.Elements(ConstituencyElement).ToList();
            Dictionary<string, long> votes = new Dictionary<string, long>();
            Dictionary<string, int> seats = new Dictionary<string, int>();
            foreach (XElement next in all)
            {
                foreach (XElement party in GetRequiredElement(next, PartiesElement).Elements(PartyElement))
                {
                    string sNationalParty = GetNationalParty(party);
                    votes[sNationalParty] = checked(votes.GetValueOrDefault(sNationalParty) + (long)GetRequiredAttribute(party, VotesAttribute));
                }
            }
            foreach ((District d, SeatDistributionBase r) in districts.Zip(results))
            {
                foreach (XElement party in GetRequiredElement(d.Element, PartiesElement).Elements(PartyElement))
                {
                    string sNationalParty = GetNationalParty(party);
                    seats[sNationalParty] = seats.GetValueOrDefault(sNationalParty) + r.Seats.GetValueOrDefault((string)GetRequiredAttribute(party, NameAttribute));
                }
            }
            foreach (WinnerTakeAllConstituency w in winnerTakeAll)
            {
                XElement winner = GetRequiredElement(w.Element, PartiesElement).Elements(PartyElement).First(p => (string)GetRequiredAttribute(p, NameAttribute) == w.Winner);
                string sNationalParty = GetNationalParty(winner);
                seats[sNationalParty] = seats.GetValueOrDefault(sNationalParty) + w.NumberOfSeats;
            }
            foreach (XElement next in GetRequiredElement(input, NationalPartiesElement).Elements(NationalPartyElement))
            {
                string sNationalParty = (string)GetRequiredAttribute(next, NameAttribute);
                next.SetAttributeValue(VotesAttribute, votes[sNationalParty]);
                next.SetAttributeValue(SeatsAttribute, seats.GetValueOrDefault(sNationalParty));
                next.SetAttributeValue(AboveThresholdAttribute, null);
                foreach (string sAttribute in CyprusPartyAttributes) next.SetAttributeValue(sAttribute, null);
            }

            Turnout? turnout = SumTurnout(all);
            long lPartyVotes = votes.Values.Sum();
            return new XElement(OutputElement,
                turnout == null ? null : new XElement(TurnoutBaseElement, new XAttribute(MeaningAttribute, turnout.BaseMeaning), turnout.Base),
                turnout == null ? null : new XElement(TurnoutRawElement, new XAttribute(MeaningAttribute, turnout.RawMeaning), turnout.Raw),
                turnout == null ? null : new XElement(TurnoutPercentageElement, turnout.Percentage),
                all.Any(HasInvalidOrBlankVotes) ? new XElement(TotalVotesElement, checked(lPartyVotes + all.Sum(GetInvalidAndBlankVotes))) : null,
                InvalidAndBlankVotesOutputElements.Select(n => BuildNationalInvalidOrBlankVotes(all, n, relevance)),
                BallotsElements.Select(n => SumBallots(all, n)),
                new XElement(nameof(SeatDistributionBase.PartyVotes), lPartyVotes));
        }

        /// <summary>
        /// builds a national InvalidVotes, BlankVotes or InvalidAndBlankVotes element, with the total from
        /// <see cref="SumElement"/> and a RelevantToResult attribute when any constituency has one, which is true when it
        /// is in any constituency, even if the national seats come out the same. InvalidAndBlankVotes can have the
        /// attribute without a total, when the constituencies give invalid and blank votes separately
        /// </summary>
        /// <param name="relevance">whether each relevant kind of invalid or blank vote changed the result, for every
        /// constituency</param>
        /// <returns>the element, or null if there is neither a total nor a RelevantToResult attribute</returns>
        private static XElement? BuildNationalInvalidOrBlankVotes(List<XElement> constituencies, string sName, List<IReadOnlyDictionary<string, bool>> relevance)
        {
            XElement? ret = SumElement(constituencies, sName);
            List<bool> relevant = relevance.Where(r => r.ContainsKey(sName)).Select(r => r[sName]).ToList();
            if (relevant.Count > 0)
            {
                ret ??= new XElement(sName);
                ret.SetAttributeValue(RelevantToResultAttribute, relevant.Contains(true));
            }
            return ret;
        }

        /// <summary>
        /// adds up an element across the constituencies that have it, such as InvalidVotes
        /// </summary>
        /// <param name="constituencies">the Constituency elements</param>
        /// <param name="sName">the element to add up</param>
        /// <returns>an element with the same name and the total, or null if no constituency has it</returns>
        private static XElement? SumElement(List<XElement> constituencies, string sName)
        {
            List<long> values = constituencies.Select(c => c.Element(sName)).OfType<XElement>().Select(e => (long)e).ToList();
            return values.Count == 0 ? null : new XElement(sName, checked(values.Sum()));
        }

        /// <summary>
        /// builds a national ValidBallots or InvalidBallots element, with the total from <see cref="SumElement"/> and a
        /// RelevantToCalculation attribute that is false, as it is in every constituency
        /// </summary>
        /// <param name="sName">the element to add up</param>
        /// <returns>the element, or null if no constituency has it</returns>
        private static XElement? SumBallots(List<XElement> constituencies, string sName)
        {
            XElement? ret = SumElement(constituencies, sName);
            ret?.Add(new XAttribute(RelevantToCalculationAttribute, false));
            return ret;
        }

        /// <summary>
        /// checks the optional ValidBallots and InvalidBallots elements of the whole election, or of each constituency,
        /// which are only for information. Each needs a RelevantToCalculation attribute that is false and a number that
        /// isn't negative. With constituencies they go in each Constituency element, and in the Input element they're
        /// rejected along with the other elements that belong in a constituency
        /// </summary>
        /// <param name="input">the Input element</param>
        private static void CheckBallots(XElement input)
        {
            XElement? constituencies = input.Element(ConstituenciesElement);
            IEnumerable<XElement> districts = constituencies == null ? new[] { input } : constituencies.Elements(ConstituencyElement);
            foreach (XElement district in districts)
            {
                foreach (string sName in BallotsElements)
                {
                    XElement? element = district.Element(sName);
                    if (element != null)
                    {
                        string sWhere = district == input ? "" : $"{ConstituencyElement} {(string?)district.Attribute(NameAttribute)}: ";
                        if ((bool)GetRequiredAttribute(element, RelevantToCalculationAttribute)) throw new FormatException($"{sWhere}{sName} is only for information, so {RelevantToCalculationAttribute} has to be false");
                        long lBallots = (long)element;
                        if (lBallots < 0) throw new FormatException($"{sWhere}{sName} can't be negative, not {lBallots}");
                    }
                }
            }
        }

        /// <summary>
        /// reads the optional Scope attribute of the ElectoralThreshold element, an <see cref="ElectoralThresholdScope"/>,
        /// which is Constituency without it
        /// </summary>
        private static ElectoralThresholdScope ReadElectoralThresholdScope(XElement input)
        {
            XElement threshold = GetRequiredElement(input, ElectoralThresholdElement);
            return threshold.Attribute(ScopeAttribute) == null ? ElectoralThresholdScope.Constituency : ReadEnum<ElectoralThresholdScope>(threshold, ScopeAttribute);
        }

        /// <summary>
        /// reads the optional Comparison attribute of the ElectoralThreshold element, an
        /// <see cref="ElectoralThresholdComparison"/>, which is AtLeast without it
        /// </summary>
        private static ElectoralThresholdComparison ReadElectoralThresholdComparison(XElement input)
        {
            XElement threshold = GetRequiredElement(input, ElectoralThresholdElement);
            return threshold.Attribute(ComparisonAttribute) == null ? ElectoralThresholdComparison.AtLeast : ReadEnum<ElectoralThresholdComparison>(threshold, ComparisonAttribute);
        }

        /// <summary>
        /// works out which national parties pass an electoral threshold applied nationally: each national party's votes,
        /// added up over its lists in every constituency, as a percentage of all the votes in every constituency. A
        /// national party is an independent when its lists have Independent="true", and independents aren't subject to
        /// the threshold. The national parties' IDs are checked later, along with the rest of the constituencies
        /// </summary>
        private static NationalThreshold ReadNationalThreshold(XElement input, XElement constituencies)
        {
            SimpleFraction threshold = SimpleFraction.FromDecimal((decimal)GetRequiredElement(input, ElectoralThresholdElement));
            ElectoralThresholdComparison comparison = ReadElectoralThresholdComparison(input);
            Dictionary<string, long> votes = new Dictionary<string, long>();
            HashSet<string> independents = new HashSet<string>();
            foreach (XElement party in constituencies.Elements(ConstituencyElement).SelectMany(c => GetRequiredElement(c, PartiesElement).Elements(PartyElement)))
            {
                string sNationalParty = GetNationalParty(party);
                votes[sNationalParty] = checked(votes.GetValueOrDefault(sNationalParty) + (long)GetRequiredAttribute(party, VotesAttribute));
                if ((bool?)party.Attribute(IndependentAttribute) == true) independents.Add(sNationalParty);
            }
            long lTotal = votes.Values.Sum();
            HashSet<string> qualifying = votes.Where(p => !independents.Contains(p.Key) && SeatDistributions.PassesElectoralThreshold(p.Value, lTotal, threshold, comparison)).Select(p => p.Key).ToHashSet();
            return new NationalThreshold(qualifying, independents);
        }

        /// <summary>
        /// reads the Quota element, which says how the quota for seats from whole quotas is worked out, with a
        /// required Divides attribute, a <see cref="QuotaVotes"/>, and a required RoundDown attribute
        /// </summary>
        private static QuotaDefinition ReadQuota(XElement input)
        {
            XElement quota = GetRequiredElement(input, QuotaElement);
            return new QuotaDefinition(ReadEnum<QuotaVotes>(quota, DividesAttribute), (bool)GetRequiredAttribute(quota, RoundDownAttribute));
        }

        /// <summary>
        /// reads the Algorithms attribute of the Method element, a comma-separated list of the algorithms to run in order
        /// </summary>
        /// <param name="sMethod">the method, for error messages</param>
        /// <param name="available">the algorithms the method has</param>
        private static List<string> ReadAlgorithms(XElement method, string sMethod, ICollection<string> available)
        {
            List<string> ret = ((string)GetRequiredAttribute(method, AlgorithmsAttribute)).Split(',', StringSplitOptions.TrimEntries).ToList();
            HashSet<string> seen = new HashSet<string>();
            foreach (string sAlgorithm in ret)
            {
                if (!available.Contains(sAlgorithm)) throw new FormatException($"{AlgorithmsAttribute} for {sMethod} can only have {string.Join(", ", available)}, not \"{sAlgorithm}\"");
                if (!seen.Add(sAlgorithm)) throw new FormatException($"{AlgorithmsAttribute} has {sAlgorithm} more than once");
            }
            return ret;
        }

        /// <summary>
        /// reads the optional IncludePerformance element. Performance is included whenever the element is there, whatever
        /// its inner text, and then it needs UntimedRuns (0 or more), TimedRuns (1 or more), StartupQuietPeriodTicks (0
        /// or more) and PostUntimedRunsTicks (0 or more) attributes. It can also have an EnvironmentVariables element
        /// </summary>
        /// <returns>how many times to run the algorithms, or null if performance isn't included</returns>
        private static PerformanceRuns? ReadPerformanceRuns(XElement input)
        {
            PerformanceRuns? ret = null;
            XElement? element = input.Element(IncludePerformanceElement);
            if (element != null)
            {
                ret = new PerformanceRuns(
                    checked((int)ReadAtLeast(element, nameof(PerformanceRuns.UntimedRuns), 0)),
                    checked((int)ReadAtLeast(element, nameof(PerformanceRuns.TimedRuns), 1)),
                    ReadAtLeast(element, nameof(PerformanceRuns.StartupQuietPeriodTicks), 0),
                    ReadAtLeast(element, nameof(PerformanceRuns.PostUntimedRunsTicks), 0),
                    ReadEnvironmentVariables(element));
            }
            return ret;
        }

        /// <summary>
        /// reads a required whole-number attribute that has to be at least <paramref name="lMinimum"/>
        /// </summary>
        private static long ReadAtLeast(XElement element, string sName, long lMinimum)
        {
            long ret = (long)GetRequiredAttribute(element, sName);
            if (ret < lMinimum) throw new FormatException($"{sName} must be {lMinimum} or more, not {ret}");
            return ret;
        }

        /// <summary>
        /// reads the optional EnvironmentVariables element inside IncludePerformance, whose attributes are named after
        /// the environment variables in <see cref="SupportedEnvironmentVariables"/>. Switches are written true or false
        /// and the others as ordinary whole numbers, which are converted to the way .NET reads them
        /// </summary>
        /// <returns>the settings by environment variable, in the order given, with on and off as 1 and 0; empty if the
        /// element isn't there</returns>
        private static Dictionary<string, int> ReadEnvironmentVariables(XElement performance)
        {
            Dictionary<string, int> ret = new Dictionary<string, int>();
            XElement? element = performance.Element(EnvironmentVariablesElement);
            foreach (XAttribute next in element?.Attributes() ?? Enumerable.Empty<XAttribute>())
            {
                string sName = next.Name.LocalName;
                if (!SupportedEnvironmentVariables.TryGetValue(sName, out (bool IsSwitch, int Minimum) supported))
                    throw new FormatException($"{EnvironmentVariablesElement} can only have {string.Join(", ", SupportedEnvironmentVariables.Keys)}, not {sName}");
                ret[sName] = supported.IsSwitch ? ((bool)next ? 1 : 0) : checked((int)ReadAtLeast(element!, sName, supported.Minimum));
            }
            return ret;
        }

        /// <summary>
        /// .NET reads its compilation settings from the environment once, when it starts, so changing them for this
        /// process is too late. When the settings asked for aren't the ones this process started with, this starts a
        /// copy of the program with them in its environment, on the same file, and waits for it. The copy does all the
        /// work, so this process mustn't have changed the file. .NET reads these environment variables as hexadecimal,
        /// so 30 is written as 1E, and on and off as 1 and 0
        /// </summary>
        /// <returns>the copy's exit code, or null if this process already has the settings and should go on</returns>
        private static int? RelaunchIfNeeded(string sPath, PerformanceRuns? performance)
        {
            int? ret = null;
            IReadOnlyDictionary<string, int> wanted = performance?.EnvironmentVariables ?? new Dictionary<string, int>();
            if (wanted.Any(p => ParseHex(Environment.GetEnvironmentVariable(p.Key)) != p.Value))
            {
                if (Environment.GetEnvironmentVariable(RelaunchedEnvironmentVariable) != null)
                    throw new InvalidOperationException("the copy of the program started with the compilation settings didn't get them");

                //when run with "dotnet program.dll" the process is dotnet, so the program has to be passed to it
                string sProcessPath = Environment.ProcessPath ?? throw new InvalidOperationException("can't find this program to start a copy of it");
                ProcessStartInfo start = new ProcessStartInfo(sProcessPath) { UseShellExecute = false };
                if (Path.GetFileNameWithoutExtension(sProcessPath).Equals("dotnet", StringComparison.OrdinalIgnoreCase)) start.ArgumentList.Add(typeof(Program).Assembly.Location);
                start.ArgumentList.Add(sPath);
                foreach (KeyValuePair<string, int> next in wanted) start.Environment[next.Key] = next.Value.ToString("X");
                start.Environment[RelaunchedEnvironmentVariable] = "1";
                using Process copy = Process.Start(start) ?? throw new InvalidOperationException("couldn't start a copy of the program");
                copy.WaitForExit();
                ret = copy.ExitCode;
            }
            return ret;
        }

        /// <summary>
        /// reads a whole number written in hexadecimal, with or without 0x in front, the way .NET reads its settings
        /// from the environment
        /// </summary>
        /// <returns>the number, or null if there isn't one</returns>
        private static int? ParseHex(string? sValue)
        {
            string? sDigits = sValue?.Trim();
            if (sDigits != null && sDigits.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) sDigits = sDigits[2..];
            int? ret = int.TryParse(sDigits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int iValue) ? iValue : null;
            return ret;
        }

        /// <summary>
        /// waits by keeping the CPU busy rather than sleeping, which is accurate to well under a millisecond, where a
        /// sleep can run over by as much as 15 milliseconds on Windows, and keeps the CPU from slowing down
        /// </summary>
        /// <param name="lTicks">how long to wait, in ticks of 100 nanoseconds</param>
        private static void Wait(long lTicks)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (stopwatch.Elapsed.Ticks < lTicks) Thread.SpinWait(10);
        }

        /// <summary>
        /// runs the algorithms in rounds, each round running all of them in order. Without performance there is just
        /// one round. With performance there is a wait of <see cref="PerformanceRuns.StartupQuietPeriodTicks"/> first,
        /// then <see cref="PerformanceRuns.UntimedRuns"/> untimed rounds, so the timed runs don't include compiling code
        /// the first time it runs, including code the algorithms share, then a wait of
        /// <see cref="PerformanceRuns.PostUntimedRunsTicks"/>, and then <see cref="PerformanceRuns.TimedRuns"/> timed rounds. Taking turns this way spreads a slow moment across
        /// the algorithms. Each algorithm's result comes from its first run, timed or not, and its time is the median
        /// of its timed runs
        /// </summary>
        /// <param name="algorithms">the algorithms to run, in order</param>
        /// <param name="districts">the districts to run each algorithm on, all of them in one run</param>
        /// <param name="performance">how many times to run the algorithms, or null if performance isn't included</param>
        private static List<AlgorithmResult> RunAlgorithms(List<string> algorithms, List<District> districts, PerformanceRuns? performance)
        {
            List<(List<SeatDistributionBase> Result, TimeSpan? Elapsed)> runs = RunTimed(algorithms.Count, i =>
            {
                List<SeatDistributionBase> result = new List<SeatDistributionBase>(districts.Count);
                foreach (District d in districts) result.Add(RunAlgorithm(d, algorithms[i]));
                return result;
            }, performance);
            return algorithms.Zip(runs, (a, run) => new AlgorithmResult(a, run.Result, run.Elapsed)).ToList();
        }

        /// <summary>
        /// runs each of a number of algorithms in rounds, as described for <see cref="RunAlgorithms"/>, timing them
        /// </summary>
        /// <param name="iAlgorithms">how many algorithms there are</param>
        /// <param name="run">runs the algorithm with the given index, on everything it covers</param>
        /// <param name="performance">how many times to run the algorithms, or null if performance isn't included</param>
        /// <returns>each algorithm's result from its first run, and the median of its timed runs, or null if
        /// performance isn't included</returns>
        private static List<(T Result, TimeSpan? Elapsed)> RunTimed<T>(int iAlgorithms, Func<int, T> run, PerformanceRuns? performance)
        {
            int iUntimedRuns = performance?.UntimedRuns ?? 1;
            int iTimedRuns = performance?.TimedRuns ?? 0;
            T[] results = new T[iAlgorithms];
            List<TimeSpan>[] elapsed = Enumerable.Range(0, iAlgorithms).Select(i => new List<TimeSpan>()).ToArray();
            if (performance != null) Wait(performance.StartupQuietPeriodTicks);
            for (int iRun = 0; iRun < iUntimedRuns + iTimedRuns; iRun++)
            {
                if (performance != null && iRun == iUntimedRuns) Wait(performance.PostUntimedRunsTicks);
                for (int i = 0; i < iAlgorithms; i++)
                {
                    Stopwatch stopwatch = Stopwatch.StartNew();
                    T result = run(i);
                    stopwatch.Stop();
                    if (iRun == 0) results[i] = result;
                    if (iRun >= iUntimedRuns) elapsed[i].Add(stopwatch.Elapsed);
                }
            }
            return results.Select((r, i) => (r, performance == null ? (TimeSpan?)null : GetMedian(elapsed[i]))).ToList();
        }

        /// <summary>
        /// runs an algorithm on a district, naming the constituency in any error
        /// </summary>
        private static SeatDistributionBase RunAlgorithm(District d, string sAlgorithm) => RunAlgorithm(d, sAlgorithm, d.InvalidAndBlankVotesInElectoralThreshold);

        /// <summary>
        /// runs an algorithm on a district with different invalid and blank votes counting toward the electoral
        /// threshold, naming the constituency in any error
        /// </summary>
        private static SeatDistributionBase RunAlgorithm(District d, string sAlgorithm, long lInvalidAndBlankVotes)
        {
            SeatDistributionBase ret;
            try
            {
                ret = d.Available[sAlgorithm](lInvalidAndBlankVotes);
            }
            catch (ArgumentException ex) when (d.Name != null)
            {
                throw new ArgumentException($"{ConstituencyElement} {d.Name}: {ex.Message}", ex);
            }
            catch (InvalidOperationException ex) when (d.Name != null)
            {
                throw new InvalidOperationException($"{ConstituencyElement} {d.Name}: {ex.Message}", ex);
            }
            return ret;
        }

        /// <summary>
        /// gets the median time: the middle one for an odd number of times, or the average of the two middle ones for
        /// an even number
        /// </summary>
        private static TimeSpan GetMedian(List<TimeSpan> times)
        {
            List<TimeSpan> sorted = times.Order().ToList();
            int iMiddle = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[iMiddle] : (sorted[iMiddle - 1] + sorted[iMiddle]) / 2;
        }

        /// <summary>
        /// checks that all the algorithms give the same results in each district, comparing what gets written to the
        /// file. The ordered seats are only compared between algorithms that both give out seats in order
        /// </summary>
        /// <returns>the algorithm whose results to write for each district, the first that gives out seats in order, or
        /// the first algorithm if none does</returns>
        private static AlgorithmResult GetVerifiedResults(List<District> districts, List<AlgorithmResult> results)
        {
            AlgorithmResult expected = results.FirstOrDefault(a => !UnorderedAlgorithms.Contains(a.Name)) ?? results[0];
            foreach (AlgorithmResult next in results.Where(a => a != expected))
            {
                bool compareOrderedSeats = !UnorderedAlgorithms.Contains(expected.Name) && !UnorderedAlgorithms.Contains(next.Name);
                for (int i = 0; i < districts.Count; i++)
                {
                    string? sDifference = FindDifference(districts[i].Element, expected.Results[i], next.Results[i], compareOrderedSeats);
                    if (sDifference != null) throw new InvalidOperationException($"{(districts[i].Name == null ? "" : $"{ConstituencyElement} {districts[i].Name}: ")}the {expected.Name} and {next.Name} algorithms give different {sDifference}");
                }
            }
            return expected;
        }

        /// <summary>
        /// compares two results by the party attributes and Output element they would write
        /// </summary>
        /// <param name="compareOrderedSeats">whether to compare the ordered seats</param>
        /// <returns>what's different, or null if they're the same</returns>
        private static string? FindDifference(XElement input, SeatDistributionBase expected, SeatDistributionBase actual, bool compareOrderedSeats)
        {
            XElement expectedInput = new XElement(input);
            XElement actualInput = new XElement(input);
            WritePartyResults(expectedInput, expected);
            WritePartyResults(actualInput, actual);
            foreach ((XElement nextExpected, XElement nextActual) in GetRequiredElement(expectedInput, PartiesElement).Elements(PartyElement).Zip(GetRequiredElement(actualInput, PartiesElement).Elements(PartyElement)))
            {
                if (!XNode.DeepEquals(nextExpected, nextActual)) return $"results for {(string?)nextExpected.Attribute(NameAttribute)}";
            }

            XElement expectedOutput = BuildOutput(input, expected, null, null);
            XElement actualOutput = BuildOutput(input, actual, null, null);
            if (!compareOrderedSeats)
            {
                expectedOutput.Element(nameof(SeatDistributionBase.OrderedSeats))?.Remove();
                actualOutput.Element(nameof(SeatDistributionBase.OrderedSeats))?.Remove();
            }
            foreach (XName next in expectedOutput.Elements().Select(e => e.Name).Union(actualOutput.Elements().Select(e => e.Name)))
            {
                if (!XNode.DeepEquals(expectedOutput.Element(next), actualOutput.Element(next))) return next.LocalName;
            }
            return null;
        }

        /// <summary>
        /// reads each party's Id, Name and Votes. The IDs themselves are checked when the seats are worked out: they have
        /// to go from 1 up to the number of parties, each used once, with a party with more votes having a lower ID
        /// </summary>
        /// <returns>the parties in the order they're listed</returns>
        private static List<PoliticalPartyVotes> ReadParties(XElement input)
        {
            List<PoliticalPartyVotes> ret = new List<PoliticalPartyVotes>();
            HashSet<string> names = new HashSet<string>();
            foreach (XElement next in GetRequiredElement(input, PartiesElement).Elements(PartyElement))
            {
                string sParty = (string)GetRequiredAttribute(next, NameAttribute);
                if (!names.Add(sParty)) throw new FormatException($"{sParty} is listed more than once in {PartiesElement}");
                ret.Add(new PoliticalPartyVotes((int)GetRequiredAttribute(next, IdAttribute), sParty, (long)GetRequiredAttribute(next, VotesAttribute)));
            }
            return ret;
        }

        /// <summary>
        /// reads the ElectorateSeats attribute of each party that has one, which is an input rather than a result
        /// </summary>
        /// <param name="parties">the parties from <see cref="ReadParties"/></param>
        /// <returns>the electorates each party won, by party ID, or null if no party has the attribute</returns>
        private static Dictionary<int, int>? ReadElectorateSeats(XElement input, List<PoliticalPartyVotes> parties)
        {
            Dictionary<int, int>? ret = null;
            Dictionary<string, int> ids = parties.ToDictionary(p => p.Name, p => p.Id);
            foreach (XElement next in GetRequiredElement(input, PartiesElement).Elements(PartyElement))
            {
                XAttribute? seats = next.Attribute(ElectorateSeatsAttribute);
                if (seats != null)
                {
                    ret ??= new Dictionary<int, int>();
                    ret[ids[(string)GetRequiredAttribute(next, NameAttribute)]] = (int)seats;
                }
            }
            return ret;
        }

        /// <summary>
        /// reads the IDs of the parties with MinorityList="true", an input rather than a result
        /// </summary>
        /// <param name="parties">the parties from <see cref="ReadParties"/></param>
        /// <returns>the minority lists' IDs in the order they're listed, empty if there are none</returns>
        private static List<int> ReadMinorityLists(XElement input, List<PoliticalPartyVotes> parties)
        {
            Dictionary<string, int> ids = parties.ToDictionary(p => p.Name, p => p.Id);
            return GetRequiredElement(input, PartiesElement).Elements(PartyElement)
                .Where(p => (bool?)p.Attribute(MinorityListAttribute) == true)
                .Select(p => ids[(string)GetRequiredAttribute(p, NameAttribute)])
                .ToList();
        }

        /// <summary>
        /// the elements for ballots that aren't votes for a party
        /// </summary>
        private static readonly string[] InvalidAndBlankVotesElements = new[] { InvalidAndBlankVotesElement, InvalidVotesElement, BlankVotesElement };

        /// <summary>
        /// whether the input has any of the elements for ballots that aren't votes for a party
        /// </summary>
        private static bool HasInvalidOrBlankVotes(XElement input) => InvalidAndBlankVotesElements.Any(n => input.Element(n) != null);

        /// <summary>
        /// reads the optional InvalidAndBlankVotes, InvalidVotes and BlankVotes elements, each with a required
        /// RelevantToCalculation attribute, where InvalidAndBlankVotes can't be used with the other two
        /// </summary>
        /// <returns>the ballots with RelevantToCalculation="true", which count toward the electoral threshold, by element
        /// name, empty if there are none</returns>
        private static Dictionary<string, long> ReadRelevantInvalidAndBlankVotes(XElement input)
        {
            if (input.Element(InvalidAndBlankVotesElement) != null && (input.Element(InvalidVotesElement) != null || input.Element(BlankVotesElement) != null))
                throw new FormatException($"{InvalidAndBlankVotesElement} can't be used with {InvalidVotesElement} or {BlankVotesElement}");

            Dictionary<string, long> ret = new Dictionary<string, long>();
            foreach (string sName in InvalidAndBlankVotesElements)
            {
                XElement? element = input.Element(sName);
                if (element != null)
                {
                    long lVotes = (long)element;
                    if (lVotes < 0) throw new FormatException($"{sName} can't be negative, not {lVotes}");
                    if ((bool)GetRequiredAttribute(element, RelevantToCalculationAttribute)) ret[sName] = lVotes;
                }
            }
            return ret;
        }

        /// <summary>
        /// the elements for ballots that aren't votes for a party, in the order they go in an Output element
        /// </summary>
        private static readonly string[] InvalidAndBlankVotesOutputElements = new[] { InvalidVotesElement, BlankVotesElement, InvalidAndBlankVotesElement };

        /// <summary>
        /// gets which elements get a RelevantToResult attribute, in the order they go in an Output element: each relevant
        /// one, plus InvalidAndBlankVotes when invalid and blank votes are both relevant but given separately
        /// </summary>
        /// <param name="names">the names of the elements with RelevantToCalculation="true"</param>
        private static List<string> GetRelevanceToResultElements(IEnumerable<string> names)
        {
            HashSet<string> relevant = names.ToHashSet();
            bool both = relevant.Contains(InvalidVotesElement) && relevant.Contains(BlankVotesElement);
            return InvalidAndBlankVotesOutputElements.Where(n => relevant.Contains(n) || (n == InvalidAndBlankVotesElement && both)).ToList();
        }

        /// <summary>
        /// works out whether each relevant kind of invalid or blank vote changed the result, by working out the seats
        /// again without those votes: InvalidVotes or BlankVotes on its own, and InvalidAndBlankVotes for all of them.
        /// The result changed if any party's seats did
        /// </summary>
        /// <param name="sAlgorithm">the algorithm that gave <paramref name="r"/></param>
        /// <param name="r">the seats with all the votes</param>
        /// <returns>whether the result changed, by element name, for the elements from
        /// <see cref="GetRelevanceToResultElements"/></returns>
        private static Dictionary<string, bool> FindRelevanceToResult(District d, string sAlgorithm, SeatDistributionBase r)
        {
            Dictionary<string, bool> ret = new Dictionary<string, bool>();
            foreach (string sName in GetRelevanceToResultElements(d.RelevantVotes.Keys))
            {
                long lVotes = sName == InvalidAndBlankVotesElement ? 0 : d.InvalidAndBlankVotesInElectoralThreshold - d.RelevantVotes[sName];
                ret[sName] = HaveDifferentSeats(r, RunAlgorithm(d, sAlgorithm, lVotes));
            }
            return ret;
        }

        /// <summary>
        /// whether any party has different seats in two results, including total seats under mixed-member proportional
        /// </summary>
        private static bool HaveDifferentSeats(SeatDistributionBase a, SeatDistributionBase b)
        {
            static bool Differ(Dictionary<string, int> x, Dictionary<string, int> y) => x.Keys.Union(y.Keys).Any(k => x.GetValueOrDefault(k) != y.GetValueOrDefault(k));
            return Differ(a.Seats, b.Seats) || (a is SainteLagueSeatDistribution sa && b is SainteLagueSeatDistribution sb && Differ(sa.TotalSeats, sb.TotalSeats));
        }

        /// <summary>
        /// builds an empty element with a RelevantToResult attribute for each of <paramref name="relevance"/>, in the
        /// order they go in an Output element
        /// </summary>
        /// <param name="relevance">whether the result changed, by element name, or null for none</param>
        private static IEnumerable<XElement> BuildRelevanceToResult(IReadOnlyDictionary<string, bool>? relevance)
        {
            return InvalidAndBlankVotesOutputElements.Where(n => relevance?.ContainsKey(n) == true).Select(n => new XElement(n, new XAttribute(RelevantToResultAttribute, relevance![n])));
        }

        /// <summary>
        /// gets all the ballots in the InvalidAndBlankVotes, InvalidVotes and BlankVotes elements, whether or not they
        /// count toward the electoral threshold. They are validated by
        /// <see cref="ReadRelevantInvalidAndBlankVotes"/>
        /// </summary>
        private static long GetInvalidAndBlankVotes(XElement input) => InvalidAndBlankVotesElements.Sum(n => (long?)input.Element(n) ?? 0);

        /// <summary>
        /// what the electoral threshold is a percentage of
        /// </summary>
        private enum ElectoralThresholdBase
        {
            /// <summary>
            /// votes for all parties
            /// </summary>
            PartyVotes,

            /// <summary>
            /// ballots found in the ballot boxes, valid or not
            /// </summary>
            BallotsInBoxes,

            /// <summary>
            /// votes for all parties plus blank ballots, but not invalid ones, as in Spain, where the law counts blank
            /// ballots as valid votes
            /// </summary>
            PartyVotesAndBlanks,
        }

        /// <summary>
        /// checks that the ElectoralThreshold element's optional Base attribute agrees with which invalid and blank votes
        /// are relevant: none for party votes, all of them, with at least one given, for ballots in boxes, and blank
        /// votes, given separately, but not invalid votes for party votes and blanks
        /// </summary>
        /// <param name="input">the Input element, for the ElectoralThreshold element</param>
        /// <param name="district">the element with the invalid and blank votes: the Input element, or a Constituency
        /// element</param>
        private static void CheckElectoralThresholdBase(XElement input, XElement district)
        {
            XElement threshold = GetRequiredElement(input, ElectoralThresholdElement);
            if (threshold.Attribute(BaseAttribute) != null)
            {
                ElectoralThresholdBase thresholdBase = ReadEnum<ElectoralThresholdBase>(threshold, BaseAttribute);
                List<bool> relevant = InvalidAndBlankVotesElements.Select(n => district.Element(n)).OfType<XElement>().Select(e => (bool)GetRequiredAttribute(e, RelevantToCalculationAttribute)).ToList();
                bool? IsRelevant(string sElement)
                {
                    XElement? element = district.Element(sElement);
                    return element == null ? null : (bool)GetRequiredAttribute(element, RelevantToCalculationAttribute);
                }
                bool agrees = thresholdBase switch
                {
                    ElectoralThresholdBase.PartyVotes => !relevant.Contains(true),
                    ElectoralThresholdBase.BallotsInBoxes => relevant.Count > 0 && !relevant.Contains(false),
                    ElectoralThresholdBase.PartyVotesAndBlanks => IsRelevant(BlankVotesElement) == true && IsRelevant(InvalidVotesElement) != true,
                    _ => throw new InvalidOperationException($"unexpected {BaseAttribute} {thresholdBase}"),
                };
                if (!agrees) throw new FormatException($"{BaseAttribute}=\"{thresholdBase}\" for {ElectoralThresholdElement} doesn't agree with the {RelevantToCalculationAttribute} attributes of the invalid and blank votes");
            }
        }

        /// <summary>
        /// what the TurnoutBase element counts
        /// </summary>
        private enum TurnoutBaseMeaning
        {
            /// <summary>
            /// people on the voter list
            /// </summary>
            RegisteredVoters,
        }

        /// <summary>
        /// what the TurnoutRaw element counts
        /// </summary>
        private enum TurnoutRawMeaning
        {
            /// <summary>
            /// people recorded on the voter list as having come to vote, such as by signing it, whether or not they cast a
            /// ballot
            /// </summary>
            VotersSignedIn,

            /// <summary>
            /// ballots found in the ballot boxes, valid or not
            /// </summary>
            BallotsInBoxes,

            /// <summary>
            /// valid, invalid and blank votes added together, where the source only gives those rather than a count of
            /// voters or of ballots in boxes
            /// </summary>
            TotalVotes,
        }

        /// <summary>
        /// reads a required attribute that has to be the name of one of the values of an enum
        /// </summary>
        private static T ReadEnum<T>(XElement element, string sAttribute) where T : struct, Enum
        {
            string sValue = (string)GetRequiredAttribute(element, sAttribute);
            string[] names = Enum.GetNames<T>(); //parsing on its own would also allow numbers
            if (!names.Contains(sValue)) throw new FormatException($"{sAttribute} for {element.Name} can only be {string.Join(", ", names)}, not \"{sValue}\"");
            return Enum.Parse<T>(sValue);
        }

        /// <summary>
        /// the numbers turnout is worked out from
        /// </summary>
        /// <param name="Base">the number turnout is a percentage of, from the TurnoutBase element</param>
        /// <param name="Raw">the number included in turnout, from the TurnoutRaw element</param>
        /// <param name="BaseMeaning">what <paramref name="Base"/> counts</param>
        /// <param name="RawMeaning">what <paramref name="Raw"/> counts</param>
        private sealed record Turnout(long Base, long Raw, TurnoutBaseMeaning BaseMeaning, TurnoutRawMeaning RawMeaning)
        {
            /// <summary>
            /// the turnout percentage rounded to 2 decimal places
            /// </summary>
            public decimal Percentage => Math.Round(Raw * 100m / Base, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// reads the optional TurnoutBase and TurnoutRaw elements, which have to be given together. Their Meaning
        /// attributes are checked but otherwise only for information
        /// </summary>
        /// <param name="district">the element with the turnout: the Input element, or a Constituency element</param>
        /// <returns>the turnout, or null if the elements aren't there</returns>
        private static Turnout? ReadTurnout(XElement district)
        {
            Turnout? ret = null;
            XElement? turnoutBase = district.Element(TurnoutBaseElement);
            XElement? turnoutRaw = district.Element(TurnoutRawElement);
            if ((turnoutBase == null) != (turnoutRaw == null)) throw new FormatException($"{TurnoutBaseElement} and {TurnoutRawElement} have to be given together");
            if (turnoutBase != null && turnoutRaw != null)
            {
                TurnoutBaseMeaning baseMeaning = ReadEnum<TurnoutBaseMeaning>(turnoutBase, MeaningAttribute);
                TurnoutRawMeaning rawMeaning = ReadEnum<TurnoutRawMeaning>(turnoutRaw, MeaningAttribute);
                long lBase = (long)turnoutBase;
                long lRaw = (long)turnoutRaw;
                if (lBase <= 0) throw new FormatException($"{TurnoutBaseElement} must be positive, not {lBase}");
                if (lRaw < 0 || lRaw > lBase) throw new FormatException($"{TurnoutRawElement} must be from 0 to {TurnoutBaseElement} ({lBase}), not {lRaw}");
                ret = new Turnout(lBase, lRaw, baseMeaning, rawMeaning);
            }
            return ret;
        }

        /// <summary>
        /// adds up the turnout of all the constituencies, which have to agree on what their TurnoutBase and TurnoutRaw
        /// elements count
        /// </summary>
        /// <param name="constituencies">the Constituency elements</param>
        /// <returns>the national turnout, or null unless every constituency has turnout</returns>
        private static Turnout? SumTurnout(List<XElement> constituencies)
        {
            List<Turnout?> turnouts = constituencies.Select(ReadTurnout).ToList();
            Turnout? ret = null;
            if (turnouts.Count > 0 && !turnouts.Contains(null))
            {
                Turnout first = turnouts[0]!;
                Turnout? different = turnouts.FirstOrDefault(t => t!.BaseMeaning != first.BaseMeaning || t.RawMeaning != first.RawMeaning);
                if (different != null) throw new FormatException($"the national turnout can't add up constituencies whose {TurnoutBaseElement} and {TurnoutRawElement} count different things, such as {first.BaseMeaning} and {first.RawMeaning} with {different.BaseMeaning} and {different.RawMeaning}");
                ret = new Turnout(checked(turnouts.Sum(t => t!.Base)), checked(turnouts.Sum(t => t!.Raw)), first.BaseMeaning, first.RawMeaning);
            }
            return ret;
        }

        /// <summary>
        /// sets the result attributes of each party, replacing any existing ones. Parties below the electoral threshold
        /// get no seats, so they aren't in the seat dictionaries. BaseSeats is removed for a method without base seats,
        /// ListSeats, OverhangSeats and TotalSeats are removed without electorate seats, and QuotientBonus is only on
        /// minority lists when there is a minority list quotient bonus
        /// </summary>
        private static void WritePartyResults(XElement input, SeatDistributionBase r)
        {
            DHondtSeatDistribution? dHondt = r as DHondtSeatDistribution;
            SainteLagueSeatDistribution? mixedMember = r is SainteLagueSeatDistribution sainteLague && sainteLague.ElectorateSeats.Count > 0 ? sainteLague : null;
            bool hasBonus = input.Element(MinorityListQuotientBonusElement) != null;
            foreach (XElement next in GetRequiredElement(input, PartiesElement).Elements(PartyElement))
            {
                string sParty = (string)GetRequiredAttribute(next, NameAttribute);
                bool isAboveThreshold = r.Seats.ContainsKey(sParty);
                bool isMinorityList = (bool?)next.Attribute(MinorityListAttribute) == true;
                next.SetAttributeValue(AboveThresholdAttribute, (bool?)next.Attribute(IndependentAttribute) == true ? null : isAboveThreshold);
                next.SetAttributeValue(QuotientBonusAttribute, hasBonus && isMinorityList ? dHondt?.MinorityListsWithQuotientBonus.Contains(sParty) : null);
                next.SetAttributeValue(nameof(DHondtSeatDistribution.BaseSeats), dHondt?.BaseSeats.GetValueOrDefault(sParty));
                next.SetAttributeValue(SeatsAttribute, r.Seats.GetValueOrDefault(sParty));
                next.SetAttributeValue(nameof(SainteLagueSeatDistribution.ListSeats), mixedMember?.ListSeats.GetValueOrDefault(sParty));
                next.SetAttributeValue(nameof(SainteLagueSeatDistribution.OverhangSeats), mixedMember?.OverhangSeats.GetValueOrDefault(sParty));
                next.SetAttributeValue(nameof(SainteLagueSeatDistribution.TotalSeats), mixedMember?.TotalSeats.GetValueOrDefault(sParty));
                foreach (string sAttribute in CyprusPartyAttributes) next.SetAttributeValue(sAttribute, null);
            }
        }

        /// <summary>
        /// reads the surplus vote agreements, which name their parties, and gets them by party ID
        /// </summary>
        /// <param name="parties">the parties from <see cref="ReadParties"/></param>
        private static List<(int, int)> ReadSurplusVoteAgreements(XElement input, List<PoliticalPartyVotes> parties)
        {
            List<(int, int)> ret = new List<(int, int)>();
            Dictionary<string, int> ids = parties.ToDictionary(p => p.Name, p => p.Id);
            int GetId(XElement agreement, string sAttribute)
            {
                string sParty = (string)GetRequiredAttribute(agreement, sAttribute);
                return ids.TryGetValue(sParty, out int iId) ? iId : throw new FormatException($"surplus vote agreement party {sParty} isn't in {PartiesElement}");
            }

            XElement? agreements = input.Element(SurplusVoteAgreementsElement);
            if (agreements != null)
            {
                foreach (XElement next in agreements.Elements(SurplusVoteAgreementElement))
                    ret.Add((GetId(next, Party1Attribute), GetId(next, Party2Attribute)));
            }
            return ret;
        }

        /// <summary>
        /// builds the Output element, with TurnoutPercentage only when the input has turnout, TotalVotes and
        /// ElectoralThresholdVotes only when it has invalid or blank votes, Quota only for D'Hondt, NumberOfMembers only
        /// with electorate seats and AnnulledSurplusVoteAgreements only when there are any. An empty
        /// NextOrderedSeatIrrelevantBecausePartyHasOverhangSeat element comes last when the next seat would go to a party
        /// with overhang seats, which makes both NextOrderedSeat and VotesNeededForNextOrderedSeat irrelevant
        /// </summary>
        /// <param name="input">the element with the invalid and blank votes: the Input element, or a Constituency
        /// element</param>
        /// <param name="turnout">the turnout, or null to leave it out</param>
        /// <param name="relevance">whether each relevant kind of invalid or blank vote changed the result, from
        /// <see cref="FindRelevanceToResult"/>, or null to leave it out</param>
        private static XElement BuildOutput(XElement input, SeatDistributionBase r, Turnout? turnout, IReadOnlyDictionary<string, bool>? relevance)
        {
            return new XElement(OutputElement,
                turnout == null ? null : new XElement(TurnoutPercentageElement, turnout.Percentage),
                HasInvalidOrBlankVotes(input) ? new XElement(TotalVotesElement, checked(r.PartyVotes + GetInvalidAndBlankVotes(input))) : null,
                BuildRelevanceToResult(relevance),
                new XElement(nameof(SeatDistributionBase.PartyVotes), r.PartyVotes),
                HasInvalidOrBlankVotes(input) ? new XElement(nameof(SeatDistributionBase.ElectoralThresholdVotes), r.ElectoralThresholdVotes) : null,
                new XElement(nameof(SeatDistributionBase.QualifyingVotes), r.QualifyingVotes),
                r is DHondtSeatDistribution dHondt ? new XElement(nameof(DHondtSeatDistribution.Quota), dHondt.Quota) : null,
                r is SainteLagueSeatDistribution sainteLague && sainteLague.ElectorateSeats.Count > 0 ? new XElement(nameof(SainteLagueSeatDistribution.NumberOfMembers), sainteLague.NumberOfMembers) : null,
                r.AnnulledSurplusVoteAgreements.Count == 0 ? null : new XElement(nameof(SeatDistributionBase.AnnulledSurplusVoteAgreements),
                    r.AnnulledSurplusVoteAgreements.Select(a => new XElement(SurplusVoteAgreementElement, new XAttribute(Party1Attribute, a.Item1), new XAttribute(Party2Attribute, a.Item2)))),
                new XElement(nameof(SeatDistributionBase.OrderedSeatsByRecipient),
                    r.OrderedSeatsByRecipient.Select(p => new XElement(RecipientElement, new XAttribute(NameAttribute, p.Key), new XAttribute(SeatsAttribute, p.Value)))),
                new XElement(nameof(SeatDistributionBase.OrderedSeats),
                    r.OrderedSeats.Select(s => BuildOrderedSeat(nameof(OrderedSeat), s))),
                BuildOrderedSeat(nameof(SeatDistributionBase.NextOrderedSeat), r.NextOrderedSeat),
                new XElement(nameof(SeatDistributionBase.VotesNeededForNextOrderedSeat), r.VotesNeededForNextOrderedSeat),
                r is SainteLagueSeatDistribution { NextOrderedSeatIrrelevantBecausePartyHasOverhangSeat: true } ? new XElement(nameof(SainteLagueSeatDistribution.NextOrderedSeatIrrelevantBecausePartyHasOverhangSeat)) : null);
        }

        /// <summary>
        /// works out a constituency allocation file's seats and writes them to its Output element
        /// </summary>
        /// <returns>0, since a problem is an exception</returns>
        private static int RunConstituencyAllocation(string sPath, XDocument doc, XElement input)
        {
            if (doc.Root!.Name != ConstituencyAllocationElement) throw new FormatException($"a constituency allocation file has to have a {ConstituencyAllocationElement} element at the top, not {doc.Root.Name}");
            AllocationVersion file = ReadAllocationFileVersion(sPath);
            ConstituencyAllocation a = ReadConstituencyAllocation(input, false);
            CheckLawEnacted(input, file);
            WriteDeltas(sPath, input, a, file);

            //Huntington-Hill and Webster give seats out by priority, with no quota or remainders
            string sMethod = (string)GetRequiredElement(input, MethodElement);
            bool bPriority = sMethod == HuntingtonHillMethod || sMethod == WebsterMethod;
            SaveOutput(sPath, doc, input, new XElement(OutputElement,
                new XElement(PopulationElement, a.Population),
                new XElement(NumberOfSeatsElement, a.NumberOfSeats),
                new XElement(nameof(ConstituencyAllocation.SeatsByPopulation), a.SeatsByPopulation),
                bPriority ? null : new XElement(nameof(ConstituencyAllocation.Quota), a.Quota),
                bPriority ? null : new XElement(nameof(ConstituencyAllocation.RemainderSeats), a.RemainderSeats),
                sMethod != HamiltonWithMajorityFractionsMethod ? null : new XElement(nameof(ConstituencyAllocation.MajorityFractionSeats), a.MajorityFractionSeats),
                a.LastPrioritySeatTie.Count == 0 ? null : new XElement(nameof(ConstituencyAllocation.LastPrioritySeatTie),
                    a.LastPrioritySeatTie.Select(n => new XElement(ConstituencyElement, new XAttribute(NameAttribute, n)))),
                a.LastPrioritySeat == null ? null : BuildPrioritySeat(nameof(ConstituencyAllocation.LastPrioritySeat), a.LastPrioritySeat,
                    new XAttribute(nameof(ConstituencyAllocation.PopulationToLoseLastSeat), a.PopulationToLoseLastSeat!)),
                a.NextPrioritySeat == null ? null : BuildPrioritySeat(nameof(ConstituencyAllocation.NextPrioritySeat), a.NextPrioritySeat,
                    a.PopulationToGainNextSeat == null ? null : new XAttribute(nameof(ConstituencyAllocation.PopulationToGainNextSeat), a.PopulationToGainNextSeat)),
                a.PriorityOrder.Count == 0 ? null : new XElement(PriorityOrderElement, a.PriorityOrder.Select(s => BuildPrioritySeat(SeatElement, s))),
                a.LastRemainderSeatTie.Count == 0 ? null : new XElement(nameof(ConstituencyAllocation.LastRemainderSeatTie),
                    a.LastRemainderSeatTie.Select(n => new XElement(ConstituencyElement, new XAttribute(NameAttribute, n)))),
                a.LastRemainderSeat == null ? null : new XElement(nameof(ConstituencyAllocation.LastRemainderSeat),
                    new XAttribute(NameAttribute, a.LastRemainderSeat),
                    new XAttribute(nameof(ConstituencySeatAllocation.Remainder), a.Constituencies.Single(c => c.Name == a.LastRemainderSeat).Remainder)),
                a.RunnerUp == null ? null : new XElement(nameof(ConstituencyAllocation.RunnerUp),
                    new XAttribute(NameAttribute, a.RunnerUp),
                    new XAttribute(nameof(ConstituencySeatAllocation.Remainder), a.Constituencies.Single(c => c.Name == a.RunnerUp).Remainder),
                    new XAttribute(nameof(ConstituencyAllocation.RemainderGap), a.RemainderGap!),
                    a.PopulationToMoveForRunnerUp == null ? null : new XAttribute(nameof(ConstituencyAllocation.PopulationToMoveForRunnerUp), a.PopulationToMoveForRunnerUp)),
                a.RemainderOrder.Count == 0 ? null : new XElement(nameof(ConstituencyAllocation.RemainderOrder), a.RemainderOrder.Select((c, i) => new XElement(ConstituencyElement,
                    new XAttribute(RankAttribute, i + 1),
                    new XAttribute(NameAttribute, c.Name),
                    new XAttribute(nameof(ConstituencySeatAllocation.Remainder), c.Remainder),
                    new XAttribute(nameof(ConstituencySeatAllocation.RemainderSeat), c.RemainderSeat)))),
                //most seats first, then by name, compared by culture so accented names such as Ávila go with their letter
                new XElement(ConstituenciesElement, a.Constituencies.OrderByDescending(c => c.Seats).ThenBy(c => c.Name, StringComparer.InvariantCulture).Select(c => new XElement(ConstituencyElement,
                    new XAttribute(NameAttribute, c.Name),
                    c.FixedSeats == null ? null : new XAttribute(FixedSeatsElement, c.FixedSeats),
                    c.InitialSeats == 0 ? null : new XAttribute(InitialSeatsElement, c.InitialSeats),
                    c.FixedSeats != null || bPriority ? null : new XAttribute(nameof(ConstituencySeatAllocation.QuotaSeats), c.QuotaSeats),
                    c.FixedSeats != null || bPriority ? null : new XAttribute(nameof(ConstituencySeatAllocation.Remainder), c.Remainder),
                    c.FixedSeats != null || bPriority ? null : new XAttribute(nameof(ConstituencySeatAllocation.RemainderSeat), c.RemainderSeat),
                    !c.MinimumSeat ? null : new XAttribute(nameof(ConstituencySeatAllocation.MinimumSeat), c.MinimumSeat),
                    !c.MajorityFractionSeat ? null : new XAttribute(nameof(ConstituencySeatAllocation.MajorityFractionSeat), c.MajorityFractionSeat),
                    new XAttribute(SeatsAttribute, c.Seats),
                    c.PopulationPerSeat == null ? null : new XAttribute(nameof(ConstituencySeatAllocation.PopulationPerSeat), c.PopulationPerSeat),
                    c.PriorityValue == null ? null : new XAttribute(nameof(ConstituencySeatAllocation.PriorityValue), c.PriorityValue),
                    c.NextPriorityValue == null ? null : new XAttribute(nameof(ConstituencySeatAllocation.NextPriorityValue), c.NextPriorityValue),
                    c.HalfQuotaMargin == null ? null : new XAttribute(nameof(ConstituencySeatAllocation.HalfQuotaMargin), c.HalfQuotaMargin),
                    c.HalfQuotaMarginInQuotas == null ? null : new XAttribute(nameof(ConstituencySeatAllocation.HalfQuotaMarginInQuotas), c.HalfQuotaMarginInQuotas))))));
            return 0;
        }

        /// <summary>
        /// builds an element for a seat given out by priority
        /// </summary>
        /// <param name="sElement">the element's name</param>
        /// <param name="s">the seat</param>
        /// <param name="extra">another attribute to add, if not null</param>
        private static XElement BuildPrioritySeat(string sElement, PrioritySeat s, XAttribute? extra = null)
        {
            return new XElement(sElement,
                new XAttribute(nameof(PrioritySeat.SeatNumber), s.SeatNumber),
                new XAttribute(NameAttribute, s.Name),
                new XAttribute(nameof(PrioritySeat.ConstituencySeat), s.ConstituencySeat),
                new XAttribute(nameof(PrioritySeat.PriorityValue), s.PriorityValue),
                extra);
        }

        /// <summary>
        /// reads the Input element of a constituency allocation file and works out its seats. Its Method has to be
        /// <see cref="HareMethod"/>, which needs NumberOfSeats, <see cref="HuntingtonHillMethod"/> or
        /// <see cref="WebsterMethod"/>, which need it and can't have InitialSeats, and whose constituencies with
        /// FixedSeats have no Population (see <see cref="CalculateWithFixedSeats"/>),
        /// <see cref="HamiltonMethod"/> and <see cref="HamiltonWithMajorityFractionsMethod"/>, the same, or <see cref="FixedConstituencyQuotaMethod"/>, which
        /// can't have it and instead needs exactly one constituency with a FixedSeats element. It needs a Basis element
        /// whose Meaning attribute is a <see cref="PopulationMeaning"/>, and a Constituencies element with a Constituency
        /// element for each, with a Name attribute and a Population element. A constituency can have an InitialSeats
        /// element, only for Hare, or a FixedSeats element. Its optional OfficialSeats element is the seats the
        /// authorities announced, which have to be what this works out. An ad hoc one's Method has to be
        /// <see cref="AdHocMethod"/>, and only an ad hoc one's can be; see <see cref="ReadAdHocConstituencyAllocation"/>
        /// </summary>
        /// <param name="bAdHoc">whether the file is an ad hoc constituency allocation, by its name</param>
        private static ConstituencyAllocation ReadConstituencyAllocation(XElement input, bool bAdHoc)
        {
            string sMethod = (string)GetRequiredElement(input, MethodElement);
            if (bAdHoc != (sMethod == AdHocMethod))
                throw new FormatException(bAdHoc
                    ? $"{MethodElement} for an ad hoc constituency allocation can only be {AdHocMethod}, not \"{sMethod}\""
                    : $"{MethodElement} {AdHocMethod} is only for a file whose name ends in {ConstituencyAllocationAdHocFileSuffix}");
            if (bAdHoc) return ReadAdHocConstituencyAllocation(input);
            ReadEnum<PopulationMeaning>(GetRequiredElement(input, BasisElement), MeaningAttribute);
            //the constituencies go largest population first, keeping the order given among equal ones, and are put back
            //in that order so a saved file has them sorted. The order decides a tie for Hare's last remainder seat
            XElement constituenciesElement = GetRequiredElement(input, ConstituenciesElement);
            //with Hamilton, Huntington-Hill and Webster, a constituency with FixedSeats is left out of the sharing by
            //population and has no Population, so it goes after the others
            bool bDivisorOrHamilton = sMethod is HamiltonMethod or HamiltonWithMajorityFractionsMethod or HuntingtonHillMethod or WebsterMethod;
            foreach (XElement next in constituenciesElement.Elements(ConstituencyElement))
            {
                if (bDivisorOrHamilton && next.Element(FixedSeatsElement) != null && next.Element(PopulationElement) != null)
                    throw new FormatException($"Constituency {(string?)next.Attribute(NameAttribute)} has {FixedSeatsElement}, so it isn't shared seats by population and can't have a {PopulationElement} with {sMethod}");
            }
            List<XElement> constituencies = constituenciesElement.Elements(ConstituencyElement).OrderByDescending(c => bDivisorOrHamilton && c.Element(FixedSeatsElement) != null ? -1 : (long)GetRequiredElement(c, PopulationElement)).ToList();
            constituenciesElement.Elements(ConstituencyElement).Remove();
            constituenciesElement.Add(constituencies);
            List<ConstituencyPopulation> populations = constituencies.Select(c => new ConstituencyPopulation(
                (string)GetRequiredAttribute(c, NameAttribute),
                bDivisorOrHamilton && c.Element(FixedSeatsElement) != null ? 0 : (long)GetRequiredElement(c, PopulationElement),
                (int?)c.Element(InitialSeatsElement) ?? 0,
                (int?)c.Element(FixedSeatsElement))).ToList();
            ConstituencyAllocation ret;
            if (sMethod == HareMethod)
            {
                ret = SeatDistributions.CalculateHareConstituencyAllocation((int)GetRequiredElement(input, NumberOfSeatsElement), populations);
            }
            else if (sMethod == FixedConstituencyQuotaMethod)
            {
                if (input.Element(NumberOfSeatsElement) != null) throw new FormatException($"{NumberOfSeatsElement} isn't for {FixedConstituencyQuotaMethod}, which works it out");
                int iFixed = populations.Count(p => p.FixedSeats != null);
                if (iFixed != 1) throw new FormatException($"{FixedConstituencyQuotaMethod} needs exactly one Constituency with {FixedSeatsElement}, not {iFixed}");
                if (constituencies.Any(c => c.Element(InitialSeatsElement) != null)) throw new FormatException($"{InitialSeatsElement} is only for {HareMethod}");
                ret = SeatDistributions.CalculateFixedConstituencyQuotaAllocation(populations);
            }
            else if (sMethod == HamiltonMethod || sMethod == HamiltonWithMajorityFractionsMethod)
            {
                XElement? seatsElement = constituencies.Select(c => c.Element(InitialSeatsElement)).FirstOrDefault(e => e != null);
                if (seatsElement != null) throw new FormatException($"{seatsElement.Name} isn't for {sMethod}, which gives a constituency with less than a quota its seat");
                int iSeats = (int)GetRequiredElement(input, NumberOfSeatsElement);
                bool addMajorityFractions = sMethod == HamiltonWithMajorityFractionsMethod;
                ret = CalculateWithFixedSeats(iSeats, populations, (n, shared) => SeatDistributions.CalculateHamiltonAllocation(n, shared, addMajorityFractions));
            }
            else if (sMethod == HuntingtonHillMethod || sMethod == WebsterMethod)
            {
                XElement? seatsElement = constituencies.Select(c => c.Element(InitialSeatsElement)).FirstOrDefault(e => e != null);
                if (seatsElement != null) throw new FormatException($"{seatsElement.Name} isn't for {sMethod}, which gives every constituency its first seat");
                int iSeats = (int)GetRequiredElement(input, NumberOfSeatsElement);
                ret = CalculateWithFixedSeats(iSeats, populations, sMethod == WebsterMethod
                    ? SeatDistributions.CalculateWebsterConstituencyAllocation
                    : SeatDistributions.CalculateHuntingtonHillConstituencyAllocation);
            }
            else
            {
                throw new FormatException($"{MethodElement} for a constituency allocation can only be {HareMethod}, {HamiltonMethod}, {HamiltonWithMajorityFractionsMethod}, {FixedConstituencyQuotaMethod}, {HuntingtonHillMethod} or {WebsterMethod}, not \"{sMethod}\"");
            }
            for (int i = 0; i < constituencies.Count; i++)
            {
                ConstituencySeatAllocation result = ret.Constituencies[i];
                int? iOfficial = (int?)constituencies[i].Element(OfficialSeatsElement);
                if (iOfficial != null && iOfficial != result.Seats)
                {
                    string sTie = ret.LastRemainderSeatTie.Contains(result.Name) ? $", having tied for the last remainder seat with {string.Join(", ", ret.LastRemainderSeatTie.Where(n => n != result.Name))}, which the law may decide by drawing lots" : "";
                    throw new FormatException($"{result.Name} gets {result.Seats} seats, but its {OfficialSeatsElement} is {iOfficial}{sTie}");
                }
            }
            return ret;
        }

        /// <summary>
        /// works out a constituency allocation by a method that has no fixed seats of its own, Hamilton's,
        /// Huntington-Hill or Webster: the constituencies with FixedSeats, which come last, get them, as Arizona and New
        /// Mexico got 1 each outside the 433 shared out under the 1910 census, and the rest of the seats are shared out
        /// among the others
        /// </summary>
        /// <param name="iSeats">all the seats, the fixed ones included</param>
        /// <param name="populations">the constituencies, those with FixedSeats last</param>
        /// <param name="calculate">the method, given the seats to share out and the constituencies to share them</param>
        /// <returns>the allocation, with the constituencies in the order given and NumberOfSeats all the seats</returns>
        private static ConstituencyAllocation CalculateWithFixedSeats(int iSeats, List<ConstituencyPopulation> populations, Func<int, IReadOnlyList<ConstituencyPopulation>, ConstituencyAllocation> calculate)
        {
            List<ConstituencyPopulation> shared = populations.Where(p => p.FixedSeats == null).ToList();
            List<ConstituencyPopulation> fixedSeats = populations.Where(p => p.FixedSeats != null).ToList();
            if (fixedSeats.Count == 0) return calculate(iSeats, populations);
            ConstituencyPopulation? negative = fixedSeats.FirstOrDefault(p => p.FixedSeats < 1);
            if (negative != null) throw new FormatException($"{FixedSeatsElement} for {negative.Name} has to be 1 or more, not {negative.FixedSeats}");
            if (shared.Count == 0) throw new FormatException($"there have to be constituencies without {FixedSeatsElement} to share seats out among");
            int iFixed = fixedSeats.Sum(p => p.FixedSeats!.Value);
            ConstituencyAllocation ret = calculate(iSeats - iFixed, shared);
            ret.NumberOfSeats = iSeats;
            ret.Constituencies.AddRange(fixedSeats.Select(p => new ConstituencySeatAllocation { Name = p.Name, FixedSeats = p.FixedSeats, Seats = p.FixedSeats!.Value }));
            return ret;
        }

        /// <summary>
        /// checks an election's constituency seats against the constituency allocation its optional
        /// ConstituencyAllocation element points to by its Date attribute: the
        /// <see cref="ConstituencyAllocationFileSuffix"/> or <see cref="ConstituencyAllocationAdHocFileSuffix"/> file of
        /// that date in the election file's folder. With
        /// constituencies, the allocation needs the same constituencies, by name, each with the election's
        /// NumberOfSeats. Without them, as in New Zealand, where the allocation's constituencies are groups of
        /// single-seat electorates, the parties' ElectorateSeats have to add up to the allocation's seats
        /// </summary>
        /// <param name="constituencies">the election's Constituencies element, or null without constituencies</param>
        private static void CheckConstituencyAllocation(string sPath, XElement input, XElement? constituencies)
        {
            XElement? reference = input.Element(ConstituencyAllocationElement);
            if (reference != null)
            {
                List<int>? electorateSeats = constituencies != null ? null : input.Element(PartiesElement)?.Elements(PartyElement).Select(p => (int?)p.Attribute(ElectorateSeatsAttribute)).OfType<int>().ToList();
                if (constituencies == null && (electorateSeats == null || electorateSeats.Count == 0)) throw new FormatException($"{ConstituencyAllocationElement} is only for {ConstituenciesElement} or parties with {ElectorateSeatsAttribute}");
                (AllocationVersion version, ConstituencyAllocation a, _, _) = ReadReferencedConstituencyAllocation(sPath, reference);
                string sDate = version.ToString();
                if (constituencies == null)
                {
                    int iElectorateSeats = electorateSeats!.Sum();
                    if (iElectorateSeats != a.NumberOfSeats) throw new FormatException($"the parties' {ElectorateSeatsAttribute} add up to {iElectorateSeats}, but the constituency allocation of {sDate} has {a.NumberOfSeats}");
                }
                else
                {
                    Dictionary<string, int> allocated = a.Constituencies.ToDictionary(c => c.Name, c => c.Seats);
                    foreach (XElement next in constituencies.Elements(ConstituencyElement))
                    {
                        string sName = (string)GetRequiredAttribute(next, NameAttribute);
                        int iSeats = (int)GetRequiredElement(next, NumberOfSeatsElement);
                        if (!allocated.Remove(sName, out int iAllocated)) throw new FormatException($"Constituency {sName} isn't in the constituency allocation of {sDate}");
                        if (iSeats != iAllocated) throw new FormatException($"Constituency {sName} has {iSeats} seats, but the constituency allocation of {sDate} gives it {iAllocated}");
                    }
                    if (allocated.Count > 0) throw new FormatException($"the constituency allocation of {sDate} has {string.Join(", ", allocated.Keys)}, which the election doesn't");
                }
            }
        }

        /// <summary>
        /// reads and works out the constituency allocation an element points to by its Date attribute and optional
        /// Version attribute: the <see cref="ConstituencyAllocationFileSuffix"/> or
        /// <see cref="ConstituencyAllocationAdHocFileSuffix"/> file of that date and version in the folder of the file
        /// at sPath, or of that date's last version without a Version attribute
        /// </summary>
        /// <param name="sPath">the path of the file with the element</param>
        /// <param name="reference">the element with the Date attribute, written <see cref="DateFormat"/></param>
        /// <returns>the allocation's date and version, the allocation, whether it is ad hoc, and its Input element</returns>
        private static (AllocationVersion Version, ConstituencyAllocation Allocation, bool AdHoc, XElement Input) ReadReferencedConstituencyAllocation(string sPath, XElement reference)
        {
            (string sDate, DateTime date, int? iVersion) = ReadReference(reference);
            (string sAllocationPath, bool bAdHoc, int iFound) = FindConstituencyAllocationFile(sPath, sDate, iVersion);
            XElement input = GetRequiredElement(XDocument.Load(sAllocationPath).Root!, InputElement);
            try
            {
                return (new AllocationVersion(sDate, date, iFound), ReadConstituencyAllocation(input, bAdHoc), bAdHoc, input);
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
            {
                throw new FormatException($"{sAllocationPath}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// a constituency allocation's date, when it took effect, and its version, which orders those of the same date
        /// </summary>
        /// <param name="DateText">the date as written, <see cref="DateFormat"/></param>
        private sealed record AllocationVersion(string DateText, DateTime Date, int Version) : IComparable<AllocationVersion>
        {
            public int CompareTo(AllocationVersion? other) => other == null ? 1 : Date != other.Date ? Date.CompareTo(other.Date) : Version.CompareTo(other.Version);

            /// <summary>
            /// the date and version as a file name starts, such as 1873-03-04-v1
            /// </summary>
            public override string ToString() => $"{DateText}{VersionSeparator}{Version}";
        }

        /// <summary>
        /// reads the Date attribute of an element that points to a constituency allocation, and its optional Version
        /// attribute, 1 or more
        /// </summary>
        /// <returns>the date as written and parsed, and the version, or null for the date's last version</returns>
        private static (string DateText, DateTime Date, int? Version) ReadReference(XElement reference)
        {
            string sDate = (string)GetRequiredAttribute(reference, DateAttribute);
            if (!DateTime.TryParseExact(sDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                throw new FormatException($"{DateAttribute} for {reference.Name} has to be a date written {DateFormat}, not \"{sDate}\"");
            XAttribute? version = reference.Attribute(VersionAttribute);
            int? iVersion = null;
            if (version != null)
            {
                if (!int.TryParse(version.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int iParsed) || iParsed < 1)
                    throw new FormatException($"{VersionAttribute} for {reference.Name} has to be 1 or more, not \"{version.Value}\"");
                iVersion = iParsed;
            }
            return (sDate, date, iVersion);
        }

        /// <summary>
        /// reads the date and version a constituency allocation file's name starts with, such as 1873-03-04-v1 in
        /// 1873-03-04-v1.constituencyallocation.xml: the date it took effect, and which of that date's allocations it
        /// is, counting from 1
        /// </summary>
        private static AllocationVersion ReadAllocationFileVersion(string sPath)
        {
            string sFileName = Path.GetFileName(sPath);
            Match m = AllocationFileNameRegex().Match(sFileName);
            if (!m.Success || !DateTime.TryParseExact(m.Groups[1].Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                || !int.TryParse(m.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int iVersion) || iVersion < 1)
                throw new FormatException($"the name of a constituency allocation file has to start with the date it took effect, written {DateFormat}, then {VersionSeparator} and its version, 1 or more, such as 1873-03-04{VersionSeparator}1, not \"{sFileName}\"");
            return new AllocationVersion(m.Groups[1].Value, date, iVersion);
        }

        [GeneratedRegex(@"^(\d{4}-\d{2}-\d{2})-v(\d+)\.")]
        private static partial Regex AllocationFileNameRegex();

        /// <summary>
        /// finds a constituency allocation file in the folder of the file at sPath: of a date and version, or the last
        /// version of the date. Its name is the date and version followed by
        /// <see cref="ConstituencyAllocationFileSuffix"/> or <see cref="ConstituencyAllocationAdHocFileSuffix"/>, and a
        /// version can't have both
        /// </summary>
        /// <param name="iVersion">the version, or null for the last one</param>
        /// <returns>its path, whether it is ad hoc, and its version</returns>
        private static (string Path, bool AdHoc, int Version) FindConstituencyAllocationFile(string sPath, string sDate, int? iVersion)
        {
            string sFolder = Path.GetDirectoryName(Path.GetFullPath(sPath))!;
            List<(string Path, bool AdHoc, int Version)> found = new List<(string Path, bool AdHoc, int Version)>();
            foreach (string sFile in Directory.EnumerateFiles(sFolder, sDate + VersionSeparator + "*"))
            {
                string sName = Path.GetFileName(sFile);
                bool bAdHoc = sName.EndsWith(ConstituencyAllocationAdHocFileSuffix, StringComparison.OrdinalIgnoreCase);
                string sSuffix = bAdHoc ? ConstituencyAllocationAdHocFileSuffix : ConstituencyAllocationFileSuffix;
                if (!sName.EndsWith(sSuffix, StringComparison.OrdinalIgnoreCase)) continue;
                string sVersion = sName[(sDate.Length + VersionSeparator.Length)..^sSuffix.Length];
                if (int.TryParse(sVersion, NumberStyles.None, CultureInfo.InvariantCulture, out int iFound) && iFound >= 1) found.Add((sFile, bAdHoc, iFound));
            }
            foreach (IGrouping<int, (string Path, bool AdHoc, int Version)> g in found.GroupBy(f => f.Version).Where(g => g.Count() > 1))
                throw new FormatException($"there can't be both a {ConstituencyAllocationFileSuffix} and a {ConstituencyAllocationAdHocFileSuffix} constituency allocation for {sDate}{VersionSeparator}{g.Key}");
            if (found.Count == 0) throw new FormatException($"there's no {ConstituencyAllocationFileSuffix} or {ConstituencyAllocationAdHocFileSuffix} constituency allocation for {sDate}");
            if (iVersion == null) return found.MaxBy(f => f.Version);
            foreach ((string Path, bool AdHoc, int Version) f in found)
                if (f.Version == iVersion) return f;
            throw new FormatException($"there's no {ConstituencyAllocationFileSuffix} or {ConstituencyAllocationAdHocFileSuffix} constituency allocation for {sDate}{VersionSeparator}{iVersion}");
        }

        /// <summary>
        /// checks the constituency allocation a PreviousConstituencyAllocation element points to: it has to be the one
        /// just before this file's, the one of the same date and the version before when this file's version is 2 or
        /// more, and one of an earlier date when it is 1
        /// </summary>
        /// <param name="previous">the date and version the element points to</param>
        private static void CheckPreviousVersion(AllocationVersion file, XElement reference, AllocationVersion previous)
        {
            if (file.Version > 1 ? previous.Date != file.Date || previous.Version != file.Version - 1 : previous.Date >= file.Date)
                throw new FormatException(file.Version > 1
                    ? $"{reference.Name} has to be {file.DateText}{VersionSeparator}{file.Version - 1}, the version before this one, not {previous}"
                    : $"{reference.Name} has to be before this constituency allocation's date, not {previous}");
        }

        /// <summary>
        /// checks a constituency allocation's optional LawEnacted element, the date the law it comes from was enacted,
        /// written <see cref="DateFormat"/>, which can't be after the date it took effect
        /// </summary>
        private static void CheckLawEnacted(XElement input, AllocationVersion file)
        {
            XElement? enacted = input.Element(LawEnactedElement);
            if (enacted == null) return;
            if (!DateTime.TryParseExact(enacted.Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                throw new FormatException($"{LawEnactedElement} has to be a date written {DateFormat}, not \"{enacted.Value}\"");
            if (date > file.Date) throw new FormatException($"{LawEnactedElement} can't be after {file.DateText}, when this constituency allocation took effect, not {enacted.Value}");
        }

        /// <summary>
        /// works out each constituency's change in seats since an earlier constituency allocation, which can't have a
        /// constituency this one doesn't, by name. A constituency it doesn't have, as a state admitted since, counts as
        /// having had none, so the changes add up to the change in all the seats
        /// </summary>
        /// <param name="seats">this allocation's seats by constituency</param>
        /// <param name="earlier">the earlier allocation</param>
        /// <param name="version">the earlier allocation's date and version, for an error</param>
        /// <returns>the change for each of this allocation's constituencies, 0 when its seats didn't change</returns>
        private static Dictionary<string, int> FindSeatChanges(IReadOnlyDictionary<string, int> seats, ConstituencyAllocation earlier, AllocationVersion version)
        {
            Dictionary<string, int> earlierSeats = earlier.Constituencies.ToDictionary(c => c.Name, c => c.Seats);
            Dictionary<string, int> ret = seats.ToDictionary(p => p.Key, p =>
            {
                earlierSeats.Remove(p.Key, out int iEarlier);
                return p.Value - iEarlier;
            });
            if (earlierSeats.Count > 0) throw new FormatException($"the constituency allocation of {version} has {string.Join(", ", earlierSeats.Keys)}, which this one doesn't");
            return ret;
        }

        /// <summary>
        /// fills in a Delta element in each of a scheduled constituency allocation file's input constituencies, after
        /// its OfficialSeats element or at its end without one, with the seats it gained, or lost when negative, since
        /// the previous constituency allocation, scheduled or ad hoc, that the optional PreviousConstituencyAllocation
        /// element points to, and a ScheduledAllocationDelta element after that with the seats it gained or lost since
        /// the previous scheduled constituency allocation, that the PreviousScheduledConstituencyAllocation element
        /// points to, which there has to be with a PreviousConstituencyAllocation element and not without one. That has
        /// to be the one PreviousConstituencyAllocation points to when that is scheduled, or else the one reached from it
        /// through the ad hoc ones' PreviousConstituencyAllocation elements. PreviousConstituencyAllocation has to point
        /// to the allocation just before this one (see <see cref="CheckPreviousVersion"/>), which a version 2 or more
        /// has to have, and neither can have a constituency this one doesn't, by name. A constituency whose seats didn't
        /// change gets no Delta or ScheduledAllocationDelta, and none do without a previous allocation
        /// </summary>
        /// <param name="sPath">the path of the constituency allocation file</param>
        /// <param name="input">its Input element</param>
        /// <param name="a">its seats, worked out</param>
        /// <param name="file">its date and version</param>
        private static void WriteDeltas(string sPath, XElement input, ConstituencyAllocation a, AllocationVersion file)
        {
            List<XElement> constituencies = GetRequiredElement(input, ConstituenciesElement).Elements(ConstituencyElement).ToList();
            constituencies.Elements(DeltaElement).Remove();
            constituencies.Elements(ScheduledAllocationDeltaElement).Remove();
            XElement? reference = input.Element(PreviousConstituencyAllocationElement);
            XElement? scheduledReference = input.Element(PreviousScheduledConstituencyAllocationElement);
            if (reference == null)
            {
                if (scheduledReference != null) throw new FormatException($"{PreviousScheduledConstituencyAllocationElement} needs {PreviousConstituencyAllocationElement}");
                if (file.Version > 1) throw new FormatException($"version {file.Version} needs {PreviousConstituencyAllocationElement}, pointing to version {file.Version - 1}");
                return;
            }
            if (scheduledReference == null) throw new FormatException($"{PreviousConstituencyAllocationElement} needs {PreviousScheduledConstituencyAllocationElement}");
            (AllocationVersion previousVersion, ConstituencyAllocation previous, bool bPreviousAdHoc, XElement previousInput) = ReadReferencedConstituencyAllocation(sPath, reference);
            CheckPreviousVersion(file, reference, previousVersion);
            (AllocationVersion scheduledVersion, ConstituencyAllocation previousScheduled, bool bScheduledAdHoc, _) = ReadReferencedConstituencyAllocation(sPath, scheduledReference);
            if (bScheduledAdHoc) throw new FormatException($"{PreviousScheduledConstituencyAllocationElement} has to be a scheduled constituency allocation, not the ad hoc one of {scheduledVersion}");
            AllocationVersion expected = bPreviousAdHoc ? FindScheduledBefore(sPath, previousInput, previousVersion) : previousVersion;
            if (expected != scheduledVersion) throw new FormatException($"{PreviousScheduledConstituencyAllocationElement} has to be {expected}, the scheduled constituency allocation {PreviousConstituencyAllocationElement} leads to, not {scheduledVersion}");
            Dictionary<string, int> seats = a.Constituencies.ToDictionary(c => c.Name, c => c.Seats);
            Dictionary<string, int> deltas = FindSeatChanges(seats, previous, previousVersion);
            Dictionary<string, int> scheduledDeltas = FindSeatChanges(seats, previousScheduled, scheduledVersion);
            foreach (XElement next in constituencies)
            {
                string sName = (string)GetRequiredAttribute(next, NameAttribute);
                XElement? after = next.Element(OfficialSeatsElement);
                foreach ((string sElement, int iDelta) in new[] { (DeltaElement, deltas[sName]), (ScheduledAllocationDeltaElement, scheduledDeltas[sName]) })
                {
                    if (iDelta == 0) continue;
                    XElement delta = new XElement(sElement, iDelta);
                    if (after != null) after.AddAfterSelf(delta);
                    else next.Add(delta);
                    after = delta;
                }
            }
        }

        /// <summary>
        /// follows ad hoc constituency allocations' PreviousConstituencyAllocation elements back to a scheduled one
        /// </summary>
        /// <param name="sPath">the path of a file in the folder</param>
        /// <param name="adHocInput">the Input element of the ad hoc constituency allocation to start from</param>
        /// <param name="adHoc">its date and version</param>
        /// <returns>the scheduled one's date and version</returns>
        private static AllocationVersion FindScheduledBefore(string sPath, XElement adHocInput, AllocationVersion adHoc)
        {
            for (XElement input = adHocInput; ;)
            {
                (string sDate, DateTime date, int? iVersion) = ReadReference(GetRequiredElement(input, PreviousConstituencyAllocationElement));
                (string sNextPath, bool bAdHoc, int iFound) = FindConstituencyAllocationFile(sPath, sDate, iVersion);
                AllocationVersion next = new AllocationVersion(sDate, date, iFound);
                //each one has to be earlier, which also keeps this from going round in a circle
                if (next.CompareTo(adHoc) >= 0) throw new FormatException($"the ad hoc constituency allocation of {adHoc} has a {PreviousConstituencyAllocationElement} of {next}, which isn't before it");
                if (!bAdHoc) return next;
                input = GetRequiredElement(XDocument.Load(sNextPath).Root!, InputElement);
                adHoc = next;
            }
        }

        /// <summary>
        /// reads the Input element of an ad hoc constituency allocation, whose seats are changed for some
        /// constituencies rather than shared out by population. It needs NumberOfSeats, and a Constituencies element
        /// with a Constituency element for each, with a Name attribute and an OfficialSeats element, which add up to
        /// NumberOfSeats, and can't have a Basis element or a constituency with a Population, InitialSeats, FixedSeats or
        /// ScheduledAllocationDelta element
        /// </summary>
        /// <returns>the allocation, with only each constituency's seats and the number of seats</returns>
        private static ConstituencyAllocation ReadAdHocConstituencyAllocation(XElement input)
        {
            if (input.Element(BasisElement) != null) throw new FormatException($"{BasisElement} isn't for {AdHocMethod}, which has no populations");
            if (input.Element(PreviousScheduledConstituencyAllocationElement) != null) throw new FormatException($"{PreviousScheduledConstituencyAllocationElement} isn't for {AdHocMethod}");
            int iSeats = (int)GetRequiredElement(input, NumberOfSeatsElement);
            ConstituencyAllocation ret = new ConstituencyAllocation { NumberOfSeats = iSeats };
            HashSet<string> names = new HashSet<string>();
            foreach (XElement next in GetRequiredElement(input, ConstituenciesElement).Elements(ConstituencyElement))
            {
                string sName = (string)GetRequiredAttribute(next, NameAttribute);
                XElement? other = next.Element(PopulationElement) ?? next.Element(InitialSeatsElement) ?? next.Element(FixedSeatsElement) ?? next.Element(ScheduledAllocationDeltaElement);
                if (other != null) throw new FormatException($"{other.Name} isn't for {AdHocMethod}, which only has each constituency's {OfficialSeatsElement} and {DeltaElement}");
                if (!names.Add(sName)) throw new FormatException($"Constituency {sName} is there more than once");
                int iOfficial = (int)GetRequiredElement(next, OfficialSeatsElement);
                if (iOfficial < 0) throw new FormatException($"Constituency {sName} can't have {iOfficial} seats");
                ret.Constituencies.Add(new ConstituencySeatAllocation { Name = sName, Seats = iOfficial });
            }
            int iTotal = ret.Constituencies.Sum(c => c.Seats);
            if (iTotal != iSeats) throw new FormatException($"the constituencies' {OfficialSeatsElement} add up to {iTotal}, but {NumberOfSeatsElement} is {iSeats}");
            return ret;
        }

        /// <summary>
        /// checks an ad hoc constituency allocation file: its seats, by <see cref="ReadAdHocConstituencyAllocation"/>,
        /// its optional LawEnacted element, and its constituencies' Delta elements, which have to be the change in seats
        /// since the constituency allocation its PreviousConstituencyAllocation element points to, which it has to have,
        /// the one just before it (see <see cref="CheckPreviousVersion"/>), with no Delta when they didn't change. The
        /// file is left as it is
        /// </summary>
        /// <returns>0, since a problem is an exception</returns>
        private static int RunAdHocConstituencyAllocation(string sPath, XDocument doc, XElement input)
        {
            if (doc.Root!.Name != ConstituencyAllocationElement) throw new FormatException($"a constituency allocation file has to have a {ConstituencyAllocationElement} element at the top, not {doc.Root.Name}");
            AllocationVersion file = ReadAllocationFileVersion(sPath);
            ConstituencyAllocation a = ReadConstituencyAllocation(input, true);
            CheckLawEnacted(input, file);
            XElement reference = GetRequiredElement(input, PreviousConstituencyAllocationElement);
            (AllocationVersion previousVersion, ConstituencyAllocation previous, _, _) = ReadReferencedConstituencyAllocation(sPath, reference);
            CheckPreviousVersion(file, reference, previousVersion);
            Dictionary<string, int> changes = FindSeatChanges(a.Constituencies.ToDictionary(c => c.Name, c => c.Seats), previous, previousVersion);
            foreach (XElement next in GetRequiredElement(input, ConstituenciesElement).Elements(ConstituencyElement))
            {
                string sName = (string)GetRequiredAttribute(next, NameAttribute);
                XElement? delta = next.Element(DeltaElement);
                int iDelta = delta == null ? 0 : (int)delta;
                if (delta != null && iDelta == 0) throw new FormatException($"Constituency {sName} has a {DeltaElement} of 0, which it leaves out when its seats don't change");
                if (iDelta != changes[sName]) throw new FormatException($"Constituency {sName} has a {DeltaElement} of {iDelta}, but its seats changed by {changes[sName]} since the constituency allocation of {previousVersion}");
            }
            return 0;
        }

        /// <summary>
        /// whether a file is an ad hoc constituency allocation, by its name: ending in
        /// <see cref="ConstituencyAllocationAdHocFileSuffix"/>
        /// </summary>
        private static bool IsAdHocConstituencyAllocationFile(string sPath) => Path.GetFileName(sPath).EndsWith(ConstituencyAllocationAdHocFileSuffix, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// whether a file is a constituency allocation, by its name: ending in
        /// <see cref="ConstituencyAllocationFileSuffix"/> or <see cref="ConstituencyAllocationAdHocFileSuffix"/>, or an equivalent or alternate one with
        /// <see cref="ConstituencyAllocationEquivalentInfix"/> or <see cref="ConstituencyAllocationAlternateInfix"/> and
        /// ending in .xml
        /// </summary>
        private static bool IsConstituencyAllocationFile(string sPath)
        {
            string sFileName = Path.GetFileName(sPath);
            return sFileName.EndsWith(ConstituencyAllocationFileSuffix, StringComparison.OrdinalIgnoreCase)
                || IsAdHocConstituencyAllocationFile(sPath)
                || ((sFileName.Contains(ConstituencyAllocationEquivalentInfix, StringComparison.OrdinalIgnoreCase) || sFileName.Contains(ConstituencyAllocationAlternateInfix, StringComparison.OrdinalIgnoreCase))
                    && sFileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// replaces the Output element after the Input element, if there is one, with a new one and saves the file
        /// </summary>
        /// <param name="output">the new Output element</param>
        private static void SaveOutput(string sPath, XDocument doc, XElement input, XElement output)
        {
            doc.Root!.Element(OutputElement)?.Remove();
            input.AddAfterSelf(output);
            doc.Save(sPath);
        }

        /// <summary>
        /// builds the Performance element with each algorithm's time, which goes last in the Output element after the
        /// Input element
        /// </summary>
        /// <param name="performance">how many times the algorithms ran</param>
        /// <param name="results">the algorithms with how long each took</param>
        private static XElement BuildPerformance(PerformanceRuns performance, IEnumerable<(string Name, TimeSpan Elapsed)> results)
        {
            return new XElement(PerformanceElement,
                new XAttribute(nameof(PerformanceRuns.UntimedRuns), performance.UntimedRuns),
                new XAttribute(nameof(PerformanceRuns.TimedRuns), performance.TimedRuns),
                new XAttribute(nameof(PerformanceRuns.StartupQuietPeriodTicks), performance.StartupQuietPeriodTicks),
                new XAttribute(nameof(PerformanceRuns.PostUntimedRunsTicks), performance.PostUntimedRunsTicks),
                performance.EnvironmentVariables.Count == 0 ? null : new XElement(EnvironmentVariablesElement,
                    performance.EnvironmentVariables.Select(p => new XAttribute(p.Key, SupportedEnvironmentVariables[p.Key].IsSwitch ? p.Value == 1 : p.Value))),
                results.Select(a => new XElement(AlgorithmElement, new XAttribute(NameAttribute, a.Name), new XAttribute(MillisecondsAttribute, a.Elapsed.TotalMilliseconds))));
        }

        private static XElement BuildOrderedSeat(string sElement, OrderedSeat s)
        {
            return new XElement(sElement,
                new XAttribute(nameof(OrderedSeat.SeatNumber), s.SeatNumber),
                new XAttribute(nameof(OrderedSeat.PoliticalParty), s.PoliticalParty),
                new XAttribute(nameof(OrderedSeat.DivisorCalculation), s.DivisorCalculation),
                new XAttribute(nameof(OrderedSeat.Divisor), FormatDivisor(s.Divisor)),
                new XAttribute(nameof(OrderedSeat.Quotient), s.Quotient),
                s.Recipients.Select(p => new XElement(RecipientElement,
                    new XAttribute(NameAttribute, p.PoliticalParty),
                    //a party on its own has the same votes and seats as the seat, so its numbers would only repeat the seat's
                    s.Recipients.Count > 1 ? new XAttribute(nameof(OrderedSeatRecipient.DivisorCalculation), p.DivisorCalculation) : null,
                    s.Recipients.Count > 1 ? new XAttribute(nameof(OrderedSeatRecipient.Divisor), FormatDivisor(p.Divisor)) : null,
                    s.Recipients.Count > 1 ? new XAttribute(nameof(OrderedSeatRecipient.Quotient), p.Quotient) : null)));
        }

        /// <summary>
        /// writes a divisor already in lowest terms as a whole number when it is one, such as 3, or as a fraction such
        /// as 7/5
        /// </summary>
        private static string FormatDivisor(SimpleFraction Divisor)
        {
            return Divisor.Denominator == 1 ? Divisor.Numerator.ToString() : Divisor.ToString();
        }

        private static XElement GetRequiredElement(XElement parent, string sName)
        {
            return parent.Element(sName) ?? throw new FormatException($"{parent.Name} is missing the {sName} element");
        }

        private static XAttribute GetRequiredAttribute(XElement element, string sName)
        {
            return element.Attribute(sName) ?? throw new FormatException($"{element.Name} is missing the {sName} attribute");
        }
    }
}
