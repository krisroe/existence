using Existence.Beyond.Infrastructure;
using Existence.Earth.Alphabet;
using Existence.Time;
using System;

namespace Existence.Earth.Countries
{
    public enum ReferendumChoice
    {
        Yes = 1,
        No = 2
    }

    public class ReferendumChoiceAttribute : Attribute
    {
        public ReferendumChoice ReferendumChoice { get; set; }
        public ReferendumChoiceAttribute(ReferendumChoice ReferendumChoice)
        {
            this.ReferendumChoice = ReferendumChoice;
        }
    }

    public class PoliticianAttribute : Attribute
    {
        public int Politician { get; set; }
        public PoliticianAttribute(int Politician)
        {
            this.Politician = Politician;
        }
    }

    /// <summary>
    /// a leader of the political party. Apply once per leader, for parties with co-leaders
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class PoliticalPartyLeaderAttribute : Attribute
    {
        public int Politician { get; set; }
        public PoliticalPartyLeaderAttribute(int Politician)
        {
            this.Politician = Politician;
        }
    }

    /// <summary>
    /// the long-lived party a political party or faction in a particular election belongs to, independent of the
    /// merging and joint listing that takes place from one election to the next
    /// </summary>
    public class PoliticalPartyFranchiseAttribute : Attribute
    {
        public int PoliticalPartyFranchise { get; set; }
        public PoliticalPartyFranchiseAttribute(int PoliticalPartyFranchise)
        {
            this.PoliticalPartyFranchise = PoliticalPartyFranchise;
        }
    }

    /// <summary>
    /// the joint list the political party ran on with other parties
    /// </summary>
    public class JointListAttribute : Attribute
    {
        public int JointList { get; set; }
        public JointListAttribute(int JointList)
        {
            this.JointList = JointList;
        }
    }

    /// <summary>
    /// political parties that share something, such as one side of a surplus vote agreement. Apply once per group,
    /// e.g. once for each side of the agreement
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class PoliticalPartiesAttribute : Attribute
    {
        public int[] PoliticalParties { get; set; }
        public PoliticalPartiesAttribute(params int[] PoliticalParties)
        {
            this.PoliticalParties = PoliticalParties;
        }
    }

    /// <summary>
    /// percentage of the vote the political party got on its own list. Parties on a joint list have no vote
    /// percentage of their own; the joint list has a JointListVotePercentage instead
    /// </summary>
    public class VotePercentageAttribute : Attribute
    {
        public decimal Percentage { get; set; }
        public VotePercentageAttribute(double Percentage)
        {
            this.Percentage = (decimal)Percentage;
        }
    }

    /// <summary>
    /// percentage of the vote a joint list of several political parties got. Not a subclass of
    /// VotePercentageAttribute, so that vote percentages of joint lists and of parties are kept apart
    /// </summary>
    public class JointListVotePercentageAttribute : Attribute
    {
        public decimal Percentage { get; set; }
        public JointListVotePercentageAttribute(double Percentage)
        {
            this.Percentage = (decimal)Percentage;
        }
    }

    /// <summary>
    /// rough approximation of the percentage of the vote a political party on a joint list got, since votes are cast for
    /// the joint list as a whole. Calculated as the party's number of seats divided by the joint list's number of seats,
    /// times the joint list's JointListVotePercentage, rounded to two decimal places. Leftover seats are left out of both
    /// seat counts, since a leftover seat goes to whichever party is next on the list rather than reflecting the votes
    /// behind each party. e.g. a party with 3 of a joint list's 4 seats before leftover seats, on a joint list with 3.75%
    /// of the vote, gets 3 / 4 * 3.75 = 2.81. Not a subclass of VotePercentageAttribute, so that approximations aren't
    /// mixed in with actual results
    /// </summary>
    public class RoughJointListVotePercentageAttribute : Attribute
    {
        public decimal Percentage { get; set; }
        public RoughJointListVotePercentageAttribute(double Percentage)
        {
            this.Percentage = (decimal)Percentage;
        }
    }

    /// <summary>
    /// number of seats the political party won, either on its own list or as its share of a joint list's seats
    /// </summary>
    public class NumberOfSeatsAttribute : Attribute
    {
        public int NumberOfSeats { get; set; }
        public NumberOfSeatsAttribute(int NumberOfSeats)
        {
            this.NumberOfSeats = NumberOfSeats;
        }
    }

    /// <summary>
    /// number of seats the political party won from its party list, in a mixed-member proportional system. These top up
    /// its <see cref="NumberOfElectorateSeatsAttribute"/> seats to its proportional share of the vote, so
    /// <see cref="NumberOfSeatsAttribute"/> is the sum of the two
    /// </summary>
    public class NumberOfProportionalSeatsAttribute : Attribute
    {
        public int NumberOfSeats { get; set; }
        public NumberOfProportionalSeatsAttribute(int NumberOfSeats)
        {
            this.NumberOfSeats = NumberOfSeats;
        }
    }

    /// <summary>
    /// number of seats the political party won by winning electorates, in a mixed-member proportional system. See
    /// <see cref="NumberOfProportionalSeatsAttribute"/>
    /// </summary>
    public class NumberOfElectorateSeatsAttribute : Attribute
    {
        public int NumberOfSeats { get; set; }
        public NumberOfElectorateSeatsAttribute(int NumberOfSeats)
        {
            this.NumberOfSeats = NumberOfSeats;
        }
    }

    /// <summary>
    /// number of seats a joint list of several political parties won. Not a subclass of NumberOfSeatsAttribute, so
    /// that summing seats of parties doesn't count the joint list's seats again
    /// </summary>
    public class JointListNumberOfSeatsAttribute : Attribute
    {
        public int NumberOfSeats { get; set; }
        public JointListNumberOfSeatsAttribute(int NumberOfSeats)
        {
            this.NumberOfSeats = NumberOfSeats;
        }
    }

    /// <summary>
    /// minimum percentage of the vote a list needs to win seats in a parliament
    /// </summary>
    public class ParliamentaryElectoralThresholdAttribute : Attribute
    {
        public decimal Percentage { get; set; }
        public ParliamentaryElectoralThresholdAttribute(double Percentage)
        {
            this.Percentage = (decimal)Percentage;
        }
    }

    /// <summary>
    /// the political party's list fell below the electoral threshold and won no seats, so it has no
    /// <see cref="NumberOfSeatsAttribute"/>
    /// </summary>
    public class BelowElectoralThresholdAttribute : Attribute
    {
    }

    /// <summary>
    /// the political party is one of the two major parties in a country whose first past the post elections
    /// push it into a two party system, since a vote for a third party tends to help the voter's least favorite
    /// of the two major parties
    /// </summary>
    public class FirstPastThePostMeansTwoPartySystemAttribute : Attribute
    {
    }

    /// <summary>
    /// the political party or candidate withdrew from the election on this date, after entering it
    /// </summary>
    public class WithdrewAttribute : YearDateAttribute
    {
        public WithdrewAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    /// <summary>
    /// the political party didn't run on its own list in the election, but became its own faction in the parliament on
    /// this date by splitting from the list it ran on, so its seats are counted in that list's election results
    /// </summary>
    public class SplitFromListAfterElectionAttribute : YearDateAttribute
    {
        public SplitFromListAfterElectionAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    /// <summary>
    /// the politician was prime minister over the date range. EndDate is null while still in office
    /// </summary>
    public class PrimeMinisterAttribute : Attribute
    {
        public int Politician { get; set; }
        public StartDateAttribute StartDate { get; set; }
        public EndDateAttribute EndDate { get; set; }
        public PrimeMinisterAttribute(int Politician, int StartYear, int StartMonth, int StartDay)
        {
            this.Politician = Politician;
            this.StartDate = new StartDateAttribute(StartYear, StartMonth, StartDay);
        }
        public PrimeMinisterAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : this(Politician, StartYear, StartMonth, StartDay)
        {
            this.EndDate = new EndDateAttribute(EndYear, EndMonth, EndDay);
        }
    }

    /// <summary>
    /// the politician acted as prime minister over the date range, without formally holding the office for at least
    /// part of it
    /// </summary>
    public class ActingPrimeMinisterAttribute : PrimeMinisterAttribute
    {
        public ActingPrimeMinisterAttribute(int Politician, int StartYear, int StartMonth, int StartDay) : base(Politician, StartYear, StartMonth, StartDay)
        {
        }
        public ActingPrimeMinisterAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : base(Politician, StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay)
        {
        }
    }

    /// <summary>
    /// the politician is the current prime minister
    /// </summary>
    public class CurrentPrimeMinisterAttribute : Attribute
    {
    }

    /// <summary>
    /// the politician was governor over the date range. EndDate is null while still in office
    /// </summary>
    public class GovernorAttribute : Attribute
    {
        public int Politician { get; set; }
        public StartDateAttribute StartDate { get; set; }
        public EndDateAttribute EndDate { get; set; }
        public GovernorAttribute(int Politician, int StartYear, int StartMonth, int StartDay)
        {
            this.Politician = Politician;
            this.StartDate = new StartDateAttribute(StartYear, StartMonth, StartDay);
        }
        public GovernorAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : this(Politician, StartYear, StartMonth, StartDay)
        {
            this.EndDate = new EndDateAttribute(EndYear, EndMonth, EndDay);
        }
    }

    /// <summary>
    /// the politician is the current governor
    /// </summary>
    public class CurrentGovernorAttribute : Attribute
    {
    }

    /// <summary>
    /// the politician formally held the office of prime minister over the date range, while someone else acted as
    /// prime minister
    /// </summary>
    public class PaperPrimeMinisterAttribute : PrimeMinisterAttribute
    {
        public PaperPrimeMinisterAttribute(int Politician, int StartYear, int StartMonth, int StartDay) : base(Politician, StartYear, StartMonth, StartDay)
        {
        }
        public PaperPrimeMinisterAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : base(Politician, StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay)
        {
        }
    }

    /// <summary>
    /// the politician was president over the date range. EndDate is null while still in office
    /// </summary>
    public class PresidentAttribute : Attribute
    {
        public int Politician { get; set; }
        public StartDateAttribute StartDate { get; set; }
        public EndDateAttribute EndDate { get; set; }
        public PresidentAttribute(int Politician, int StartYear, int StartMonth, int StartDay)
        {
            this.Politician = Politician;
            this.StartDate = new StartDateAttribute(StartYear, StartMonth, StartDay);
        }
        public PresidentAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : this(Politician, StartYear, StartMonth, StartDay)
        {
            this.EndDate = new EndDateAttribute(EndYear, EndMonth, EndDay);
        }
    }

    /// <summary>
    /// the politician acted as president over the date range, without formally holding the office for at least part
    /// of it
    /// </summary>
    public class ActingPresidentAttribute : PresidentAttribute
    {
        public ActingPresidentAttribute(int Politician, int StartYear, int StartMonth, int StartDay) : base(Politician, StartYear, StartMonth, StartDay)
        {
        }
        public ActingPresidentAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : base(Politician, StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay)
        {
        }
    }

    /// <summary>
    /// the politician formally held the office of president over the date range, while someone else acted as president
    /// </summary>
    public class PaperPresidentAttribute : PresidentAttribute
    {
        public PaperPresidentAttribute(int Politician, int StartYear, int StartMonth, int StartDay) : base(Politician, StartYear, StartMonth, StartDay)
        {
        }
        public PaperPresidentAttribute(int Politician, int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : base(Politician, StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay)
        {
        }
    }

    /// <summary>
    /// the politician is the current president
    /// </summary>
    public class CurrentPresidentAttribute : Attribute
    {
    }

    /// <summary>
    /// the factions a political party is split into
    /// </summary>
    public class FactionsAttribute : Attribute
    {
        public int[] Factions { get; set; }
        public FactionsAttribute(params int[] Factions)
        {
            this.Factions = Factions;
        }
    }

    /// <summary>
    /// political parties and factions from before an election that a grouping maps from, using the previous
    /// parliament's PoliticalParties and Factions enums. Takes the enum values themselves rather than ints, so that each
    /// value keeps its enum type and political parties can be told apart from factions. Not a subclass of
    /// PoliticalPartiesAttribute or FactionsAttribute, so that the two parliaments' entries aren't mixed
    /// </summary>
    public class BeforePoliticalPartiesAndFactionsAttribute : Attribute
    {
        public Enum[] PoliticalPartiesAndFactions { get; set; }
        public BeforePoliticalPartiesAndFactionsAttribute(params object[] PoliticalPartiesAndFactions)
        {
            this.PoliticalPartiesAndFactions = Array.ConvertAll(PoliticalPartiesAndFactions, o => (Enum)o);
        }
    }

    /// <summary>
    /// percentage of the vote a grouping's BeforePoliticalPartiesAndFactions got in the previous election, summing their
    /// VotePercentage, RoughJointListVotePercentage, or JointListVotePercentage for a joint list sitting as one party.
    /// Not a subclass of VotePercentageAttribute, since it isn't a result for the grouping itself
    /// </summary>
    public class BeforePreviousElectionVotePercentageAttribute : Attribute
    {
        public decimal Percentage { get; set; }
        public BeforePreviousElectionVotePercentageAttribute(double Percentage)
        {
            this.Percentage = (decimal)Percentage;
        }
    }

    /// <summary>
    /// the previous election's vote percentages applied to a grouping's AfterPoliticalPartiesAndFactions: each new
    /// political party or faction counts the previous-election percentages of the old ones it came from, and a new one
    /// with no previous-election counterpart counts nothing. A rough picture of where the previous election's votes land
    /// under the new alignment, not a result of the new election. Not a subclass of VotePercentageAttribute, since it
    /// isn't a result for the grouping itself
    /// </summary>
    public class AfterPreviousElectionVotePercentageAttribute : Attribute
    {
        public decimal Percentage { get; set; }
        public AfterPreviousElectionVotePercentageAttribute(double Percentage)
        {
            this.Percentage = (decimal)Percentage;
        }
    }

    /// <summary>
    /// political parties and factions from after an election that a grouping maps to, using the new parliament's
    /// PoliticalParties and Factions enums. Takes the enum values themselves rather than ints, so that each value keeps
    /// its enum type and political parties can be told apart from factions. Not a subclass of PoliticalPartiesAttribute
    /// or FactionsAttribute, so that the two parliaments' entries aren't mixed
    /// </summary>
    public class AfterPoliticalPartiesAndFactionsAttribute : Attribute
    {
        public Enum[] PoliticalPartiesAndFactions { get; set; }
        public AfterPoliticalPartiesAndFactionsAttribute(params object[] PoliticalPartiesAndFactions)
        {
            this.PoliticalPartiesAndFactions = Array.ConvertAll(PoliticalPartiesAndFactions, o => (Enum)o);
        }
    }

    /// <summary>
    /// the political party was in the government for the parliament's whole term, from when the government was formed
    /// until the next election
    /// </summary>
    public class GovernmentAttribute : Attribute
    {
    }

    /// <summary>
    /// the political party or faction was unambiguously in the opposition for the parliament's whole term, never joining
    /// the government or backing its coalition. Parties that only went into opposition partway through the term are
    /// SometimesInGovernment instead
    /// </summary>
    public class OppositionAttribute : Attribute
    {
    }

    /// <summary>
    /// the political party was in the government for only part of the parliament's term, because it joined late, left,
    /// or left and came back. Its time in the government is in its GovernmentTenure attributes
    /// </summary>
    public class SometimesInGovernmentAttribute : Attribute
    {
    }

    /// <summary>
    /// a stretch of time the political party was in the government. Apply once per stretch. EndDate is null if the party
    /// was still in the government at the next election
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class GovernmentTenureAttribute : Attribute
    {
        public StartDateAttribute StartDate { get; set; }
        public EndDateAttribute EndDate { get; set; }
        public GovernmentTenureAttribute(int StartYear, int StartMonth, int StartDay)
        {
            this.StartDate = new StartDateAttribute(StartYear, StartMonth, StartDay);
        }
        public GovernmentTenureAttribute(int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : this(StartYear, StartMonth, StartDay)
        {
            this.EndDate = new EndDateAttribute(EndYear, EndMonth, EndDay);
        }
    }

    /// <summary>
    /// a stretch of time the political party stayed in the coalition, backing the government in parliament, without
    /// being in the government itself. Apply once per stretch. EndDate is null if this was still the case at the next
    /// election. Not a subclass of GovernmentTenureAttribute, so that time outside the government isn't counted as
    /// time in it
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class CoalitionOutsideGovernmentAttribute : Attribute
    {
        public StartDateAttribute StartDate { get; set; }
        public EndDateAttribute EndDate { get; set; }
        public CoalitionOutsideGovernmentAttribute(int StartYear, int StartMonth, int StartDay)
        {
            this.StartDate = new StartDateAttribute(StartYear, StartMonth, StartDay);
        }
        public CoalitionOutsideGovernmentAttribute(int StartYear, int StartMonth, int StartDay, int EndYear, int EndMonth, int EndDay) : this(StartYear, StartMonth, StartDay)
        {
            this.EndDate = new EndDateAttribute(EndYear, EndMonth, EndDay);
        }
    }

    /// <summary>
    /// the political party was in the governing coalition when the government was formed, but not for the parliament's
    /// whole term. Parties in it for the whole term are Government instead
    /// </summary>
    public class InGovernmentCoalitionAtStartAttribute : Attribute
    {
    }

    /// <summary>
    /// the political party was in the governing coalition when the next election was held, cooperating with the
    /// government and not trying to bring it down, whether or not it had ministers
    /// </summary>
    public class InGovernmentCoalitionAtNextElectionAttribute : Attribute
    {
    }

    /// <summary>
    /// the political party had ministers in the government when the next election was held
    /// </summary>
    public class InGovernmentExecutiveAtNextElectionAttribute : Attribute
    {
    }

    public class IncumbentAttribute : Attribute
    {
        public int? Politician { get; set; }
        public IncumbentAttribute()
        {
        }
        public IncumbentAttribute(int Politician)
        {
            this.Politician = Politician;
        }
    }

    /// <summary>
    /// why the politician holding the office didn't run in the election to fill it
    /// </summary>
    public enum IncumbentNotRunningReason
    {
        /// <summary>
        /// barred by a legal limit on consecutive terms, including a ban on any immediate reelection, which also covers a
        /// politician who inherited the office without winning an election for it
        /// </summary>
        TermLimited,

        /// <summary>
        /// no term limit stood in the way, and the politician chose not to run, whether voluntarily or under pressure
        /// </summary>
        DeclinedToRun,
    }

    /// <summary>
    /// the politician holding the office didn't run in the election. Use instead of IncumbentAttribute, which is for an
    /// incumbent who ran
    /// </summary>
    public class IncumbentNotRunningAttribute : Attribute
    {
        public int Politician { get; set; }
        public IncumbentNotRunningReason Reason { get; set; }
        public IncumbentNotRunningAttribute(int Politician, IncumbentNotRunningReason Reason)
        {
            this.Politician = Politician;
            this.Reason = Reason;
        }
    }

    /// <summary>
    /// the politician lost the election and did not publicly concede
    /// </summary>
    public class DidNotConcedeAttribute : Attribute
    {
        public int Politician { get; set; }
        public DidNotConcedeAttribute(int Politician)
        {
            this.Politician = Politician;
        }
    }

    /// <summary>
    /// what I personally rooted for in the election, such as a politician, a party, or one of a question's options.
    /// Rooting is not a meaningless activity
    /// </summary>
    public class IRootedForAttribute : Attribute
    {
        public int Target { get; set; }
        public string? Explanation { get; set; }
        public IRootedForAttribute(int Target, string? Explanation = null)
        {
            this.Target = Target;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// the politician I personally voted for in the election
    /// </summary>
    public class IVotedForPoliticianAttribute : Attribute
    {
        public int Politician { get; set; }
        public string Explanation { get; set; }
        public IVotedForPoliticianAttribute(int Politician, string Explanation = null)
        {
            this.Politician = Politician;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// generic rooting for something (rooting is not a meaningless activity)
    /// </summary>
    public class IRootedForThis : Attribute
    {
    }

    /// <summary>
    /// the politician I personally predicted would win the election
    /// </summary>
    public class IPredictedElectionWinnerAttribute : Attribute
    {
        public int Winner { get; set; }
        public Correctness Correctness { get; set; }
        public string? Explanation { get; set; }
        public IPredictedElectionWinnerAttribute(int Politician, Correctness Correctness, string? Explanation = null)
        {
            this.Winner = Politician;
            this.Correctness = Correctness;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// the number of legislature seats I personally predicted each of the two parties would hold after the election
    /// </summary>
    public class IPredictedTwoPartyLegislativeElectionAttribute : Attribute
    {
        public int Party1 { get; set; }
        public int Seats1 { get; set; }
        public int Party2 { get; set; }
        public int Seats2 { get; set; }
        public Correctness Correctness { get; set; }
        public string Explanation { get; set; }
        public IPredictedTwoPartyLegislativeElectionAttribute(int Party1, int Seats1, int Party2, int Seats2, Correctness Correctness, string Explanation)
        {
            this.Party1 = Party1;
            this.Seats1 = Seats1;
            this.Party2 = Party2;
            this.Seats2 = Seats2;
            this.Correctness = Correctness;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// I personally made a mistake in how I voted, judged by what I should have known at the time
    /// </summary>
    public class IMadeAVotingMistakeAttribute : Attribute
    {
        public string Explanation { get; set; }
        public IMadeAVotingMistakeAttribute(string Explanation)
        {
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// number of seats I personally predicted the political party would win. Not a subclass of NumberOfSeatsAttribute,
    /// so that summing seats of parties doesn't count predictions as results
    /// </summary>
    public class NumberOfSeatsIPredictedAttribute : Attribute
    {
        public int NumberOfSeats { get; set; }
        public Correctness Correctness { get; set; }
        public string? Explanation { get; set; }
        public NumberOfSeatsIPredictedAttribute(int NumberOfSeats, Correctness Correctness, string? Explanation = null)
        {
            this.NumberOfSeats = NumberOfSeats;
            this.Correctness = Correctness;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// number of seats I personally predicted a joint list of several political parties would win. Not a subclass of
    /// NumberOfSeatsIPredictedAttribute, so that summing predicted seats of parties doesn't count the joint list's seats
    /// again
    /// </summary>
    public class JointListNumberOfSeatsIPredictedAttribute : Attribute
    {
        public int NumberOfSeats { get; set; }
        public JointListNumberOfSeatsIPredictedAttribute(int NumberOfSeats)
        {
            this.NumberOfSeats = NumberOfSeats;
        }
    }

    /// <summary>
    /// the politician who appears likely to win while the result isn't final yet
    /// </summary>
    public class LikelyElectionWinnerAttribute : Attribute
    {
        public int Winner { get; set; }
        public LikelyElectionWinnerAttribute(int Winner)
        {
            this.Winner = Winner;
        }
    }

    public class ElectionWinnerAttribute : Attribute
    {
        public int Winner { get; set; }
        public ElectionWinnerAttribute(int Winner)
        {
            this.Winner = Winner;
        }
    }

    /// <summary>
    /// the losing politician did not publicly concede, but reportedly conceded in private
    /// </summary>
    public class OnlyConcededPrivatelyAttribute : Attribute
    {
        public int Politician { get; set; }
        public string ToWho { get; set; }
        public string AllegedWords { get; set; }
        public OnlyConcededPrivatelyAttribute(int Politician, string ToWho, string AllegedWords)
        {
            this.Politician = Politician;
            this.ToWho = ToWho;
            this.AllegedWords = AllegedWords;
        }
    }

    /// <summary>
    /// the losing politician publicly conceded
    /// </summary>
    public abstract class ConcessionAttribute : Attribute
    {
        public int Politician { get; set; }
        protected ConcessionAttribute(int Politician)
        {
            this.Politician = Politician;
        }
    }

    /// <summary>
    /// the losing politician publicly conceded on election night
    /// </summary>
    public class ElectionNightConcessionAttribute : ConcessionAttribute
    {
        public ElectionNightConcessionAttribute(int Politician) : base(Politician)
        {
        }
    }

    /// <summary>
    /// the losing politician publicly conceded after election night, on this date
    /// </summary>
    public class LaterConcessionAttribute : ConcessionAttribute
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public LaterConcessionAttribute(int Politician, int Year, int Month, int Day) : base(Politician)
        {
            this.Year = Year;
            this.Month = Month;
            this.Day = Day;
        }
    }

    /// <summary>
    /// the losing politician fled the country after the election without conceding. Not a subclass of
    /// ConcessionAttribute, since it isn't a concession
    /// </summary>
    public class LoserFledCountryAttribute : Attribute
    {
        public int Politician { get; set; }
        public LoserFledCountryAttribute(int Politician)
        {
            this.Politician = Politician;
        }
    }

    /// <summary>
    /// the two major candidates in an election that hasn't been decided yet. Replace with HeadToHeadElectionResult once it is
    /// </summary>
    public class HeadToHeadElectionCandidatesAttribute : Attribute
    {
        public int Candidate1 { get; set; }
        public int Candidate2 { get; set; }
        public HeadToHeadElectionCandidatesAttribute(int Candidate1, int Candidate2)
        {
            this.Candidate1 = Candidate1;
            this.Candidate2 = Candidate2;
        }
    }

    /// <summary>
    /// decimal isn't a valid attribute parameter type, so the results are passed in as doubles and stored as decimals
    /// </summary>
    public class HeadToHeadElectionResultAttribute : Attribute
    {
        public int Winner { get; set; }
        public decimal WinnerResult { get; set; }
        public int Loser { get; set; }
        public decimal LoserResult { get; set; }
        public HeadToHeadElectionResultAttribute(int Winner, double WinnerResult, int Loser, double LoserResult)
        {
            this.Winner = Winner;
            this.WinnerResult = (decimal)WinnerResult;
            this.Loser = Loser;
            this.LoserResult = (decimal)LoserResult;
        }
    }

    /// <summary>
    /// the election switched control of the legislative chamber to the party
    /// </summary>
    public class LegislativeChamberSwitchedControlAttribute : Attribute
    {
        public int Party { get; set; }
        public LegislativeChamberSwitchedControlAttribute(int Party)
        {
            this.Party = Party;
        }
    }

    /// <summary>
    /// total number of seats in the legislature
    /// </summary>
    public class TotalLegislatureSeatsAttribute : Attribute
    {
        public int Count { get; set; }
        public TotalLegislatureSeatsAttribute(int Count)
        {
            this.Count = Count;
        }
    }

    /// <summary>
    /// number of legislature seats each of the two parties holds after an election where every seat was up, and the
    /// change from before it
    /// </summary>
    public class TwoPartyLegislatureResultAllSeatsAttribute : Attribute
    {
        public int Party1 { get; set; }
        public int SeatCount1 { get; set; }
        public int Delta1 { get; set; }
        public int Party2 { get; set; }
        public int SeatCount2 { get; set; }
        public int Delta2 { get; set; }
        public string? Explanation { get; set; }
        public TwoPartyLegislatureResultAllSeatsAttribute(int Party1, int SeatCount1, int Delta1, int Party2, int SeatCount2, int Delta2, string? Explanation = null)
        {
            this.Party1 = Party1;
            this.SeatCount1 = SeatCount1;
            this.Delta1 = Delta1;
            this.Party2 = Party2;
            this.SeatCount2 = SeatCount2;
            this.Delta2 = Delta2;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// number of legislature seats each of the two parties holds after an election where only some of the seats were
    /// up, and the change from before it. Seat counts are for the whole legislature, SeatsUp is how many were up for
    /// election. Not a subclass of TwoPartyLegislatureResultAllSeatsAttribute, so that partial elections aren't mixed
    /// in with elections for every seat
    /// </summary>
    public class TwoPartyLegislatureResultPartialSeatsAttribute : Attribute
    {
        public int Party1 { get; set; }
        public int SeatCount1 { get; set; }
        public int Delta1 { get; set; }
        public int Party2 { get; set; }
        public int SeatCount2 { get; set; }
        public int Delta2 { get; set; }
        public int SeatsUp { get; set; }
        public string? Explanation { get; set; }
        public TwoPartyLegislatureResultPartialSeatsAttribute(int Party1, int SeatCount1, int Delta1, int Party2, int SeatCount2, int Delta2, int SeatsUp, string? Explanation = null)
        {
            this.Party1 = Party1;
            this.SeatCount1 = SeatCount1;
            this.Delta1 = Delta1;
            this.Party2 = Party2;
            this.SeatCount2 = SeatCount2;
            this.Delta2 = Delta2;
            this.SeatsUp = SeatsUp;
            this.Explanation = Explanation;
        }
    }

    /// <summary>
    /// number of legislature seats each of the two parties holds going into an upcoming election, and how many seats
    /// are up for election
    /// </summary>
    public class UpcomingTwoPartyLegislativeElectionAttribute : Attribute
    {
        public int Party1 { get; set; }
        public int CurrentSeats1 { get; set; }
        public int Party2 { get; set; }
        public int CurrentSeats2 { get; set; }
        public int SeatsUp { get; set; }
        public UpcomingTwoPartyLegislativeElectionAttribute(int Party1, int CurrentSeats1, int Party2, int CurrentSeats2, int SeatsUp)
        {
            this.Party1 = Party1;
            this.CurrentSeats1 = CurrentSeats1;
            this.Party2 = Party2;
            this.CurrentSeats2 = CurrentSeats2;
            this.SeatsUp = SeatsUp;
        }
    }

    /// <summary>
    /// first round of a runoff election; the winner and loser are the top two finishers, who most likely advance to the second round
    /// (unless one of them dies or steps down). decimal isn't a valid attribute parameter type, so the results are passed in as doubles and stored as decimals
    /// </summary>
    public class AmbiguousRunoffElectionResultAttribute : Attribute
    {
        public int FirstPlace { get; set; }
        public decimal FirstPlacePercentage { get; set; }
        public int SecondPlace { get; set; }
        public decimal SecondPlacePercentage { get; set; }
        public int? ThirdPlace { get; set; }
        public decimal? ThirdPlacePercentage { get; set; }
        public AmbiguousRunoffElectionResultAttribute(int Winner, double WinnerResult, int Loser, double LoserResult)
        {
            this.FirstPlace = Winner;
            this.FirstPlacePercentage = (decimal)WinnerResult;
            this.SecondPlace = Loser;
            this.SecondPlacePercentage = (decimal)LoserResult;
        }
        public AmbiguousRunoffElectionResultAttribute(int Winner, double WinnerResult, int Loser, double LoserResult, int ThirdPlace, double ThirdPlaceResult) : this(Winner, WinnerResult, Loser, LoserResult)
        {
            this.ThirdPlace = ThirdPlace;
            this.ThirdPlacePercentage = (decimal)ThirdPlaceResult;
        }
    }

    /// <summary>
    /// percentages of the total votes cast that were valid, invalid (null), and blank. decimal isn't a valid attribute parameter type,
    /// so the percentages are passed in as doubles and stored as decimals
    /// </summary>
    public class VoteValidityAttribute : Attribute
    {
        public decimal ValidPercentage { get; set; }
        public decimal InvalidPercentage { get; set; }
        public decimal BlankPercentage { get; set; }
        public VoteValidityAttribute(double validPercent, double invalidPercent, double blankPercent)
        {
            this.ValidPercentage = (decimal)validPercent;
            this.InvalidPercentage = (decimal)invalidPercent;
            this.BlankPercentage = (decimal)blankPercent;
        }
    }

    /// <summary>
    /// the candidate was barred from appearing on the ballot, and their party ran the replacement candidate instead
    /// </summary>
    public class CandidateBarredAttribute : Attribute
    {
        public int BarredCandidate { get; set; }
        public int ReplacementCandidate { get; set; }
        public string Explanation { get; set; }
        public CandidateBarredAttribute(int barredCandidate, int replacement, string explanation)
        {
            this.BarredCandidate = barredCandidate;
            this.ReplacementCandidate = replacement;
            this.Explanation = explanation;
        }
    }

    public class IdeologyAttribute : TextAttribute
    {
        public string Ideology
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
            }
        }
        public IdeologyAttribute(string Ideology): base(Ideology)
        {
        }
    }
}
