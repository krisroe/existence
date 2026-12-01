using Existence.Earth.FieldsOfStudy.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Existence.Earth.Human.Politics
{
    /// <summary>
    /// one constituency's votes for <see cref="SeatDistributions.CalculateCyprusParliamentarySeatDistribution"/>
    /// </summary>
    /// <param name="Name">the constituency's name, which has to be different from every other's</param>
    /// <param name="NumberOfSeats">the constituency's seats, at least 2</param>
    /// <param name="Parties">the votes for each list in the constituency, identified by its national party's ID and
    /// name, with at most one list per national party. A national party that didn't stand in the constituency is left
    /// out, so it can't be given a seat there</param>
    public sealed record CyprusConstituencyVotes(string Name, int NumberOfSeats, IReadOnlyList<PoliticalPartyVotes> Parties);

    /// <summary>
    /// the round of a Cyprus seat distribution that gives out a seat after the first
    /// </summary>
    public enum CyprusAllocation
    {
        /// <summary>
        /// the second allocation, from whole quotas of the unused votes pooled nationally
        /// </summary>
        Second,

        /// <summary>
        /// the third allocation, of the seats left after the second, by the largest unused votes left after it
        /// </summary>
        Third,
    }

    /// <summary>
    /// a seat from the second or third allocation, placed in a constituency
    /// </summary>
    /// <param name="Allocation">the allocation that gave out the seat</param>
    /// <param name="PoliticalParty">the national party that got the seat</param>
    /// <param name="Constituency">the constituency the seat was placed in</param>
    public sealed record CyprusPlacedSeat(CyprusAllocation Allocation, string PoliticalParty, string Constituency);

    /// <summary>
    /// one constituency's part of a Cyprus seat distribution. The dictionaries are by national party, for each party with
    /// a list in the constituency, in the order of <see cref="CyprusSeatDistribution.Seats"/>
    /// </summary>
    public class CyprusConstituencySeatDistribution
    {
        public string Name { get; set; } = null!;

        public int NumberOfSeats { get; set; }

        /// <summary>
        /// the constituency's valid votes
        /// </summary>
        public long PartyVotes { get; set; }

        /// <summary>
        /// the constituency's electoral quota: its valid votes divided by its seats, leaving out the fraction (a Hare
        /// quota, rounded down)
        /// </summary>
        public long Quota { get; set; }

        /// <summary>
        /// seats the first allocation left unfilled, which the second and third allocations fill
        /// </summary>
        public int UnfilledSeatsAfterFirstAllocation { get; set; }

        /// <summary>
        /// seats from whole quotas of each list's votes, with at most one for an independent
        /// </summary>
        public Dictionary<string, int> FirstAllocationSeats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// each list's votes not used by its first allocation seats
        /// </summary>
        public Dictionary<string, long> FirstAllocationRemainders { get; set; } = new Dictionary<string, long>();

        /// <summary>
        /// second allocation seats placed in the constituency, for each party in the second allocation with a list here
        /// </summary>
        public Dictionary<string, int> SecondAllocationSeats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// third allocation seats placed in the constituency, for each party in the second allocation with a list here
        /// </summary>
        public Dictionary<string, int> ThirdAllocationSeats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// each list's seats from all three allocations
        /// </summary>
        public Dictionary<string, int> Seats { get; set; } = new Dictionary<string, int>();
    }

    /// <summary>
    /// result of distributing parliamentary seats the way Cyprus does. The national dictionaries are by party, in the
    /// order the parties were given
    /// </summary>
    public class CyprusSeatDistribution
    {
        /// <summary>
        /// the valid votes across all constituencies, which the electoral thresholds are percentages of
        /// </summary>
        public long PartyVotes { get; set; }

        /// <summary>
        /// parties, other than independents, below the electoral threshold, in the order given. Some of them can still
        /// be in the second allocation, if fewer than two parties reached the threshold; see
        /// <see cref="SecondAllocationParties"/>
        /// </summary>
        public List<string> PoliticalPartiesBelowElectoralThreshold { get; set; } = new List<string>();

        /// <summary>
        /// the parties in the second allocation, in the order given: those that reached the electoral threshold, or if
        /// fewer than two did, the two with the most votes
        /// </summary>
        public List<string> SecondAllocationParties { get; set; } = new List<string>();

        /// <summary>
        /// each party's first allocation seats across all constituencies
        /// </summary>
        public Dictionary<string, int> FirstAllocationSeats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// each party's votes not used by its first allocation seats, across all constituencies
        /// </summary>
        public Dictionary<string, long> FirstAllocationRemainders { get; set; } = new Dictionary<string, long>();

        /// <summary>
        /// seats the first allocation left unfilled across all constituencies
        /// </summary>
        public int UnfilledSeatsAfterFirstAllocation { get; set; }

        /// <summary>
        /// the first allocation remainders of the parties in the second allocation, added up
        /// </summary>
        public long SecondAllocationVotes { get; set; }

        /// <summary>
        /// the second allocation's electoral quota: <see cref="SecondAllocationVotes"/> divided by
        /// <see cref="UnfilledSeatsAfterFirstAllocation"/>, leaving out the fraction. Null when the first allocation
        /// filled every seat
        /// </summary>
        public long? SecondAllocationQuota { get; set; }

        /// <summary>
        /// seats from whole second allocation quotas of each second allocation party's first allocation remainder
        /// </summary>
        public Dictionary<string, int> SecondAllocationSeats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// each second allocation party's first allocation remainder not used by its second allocation seats
        /// </summary>
        public Dictionary<string, long> SecondAllocationRemainders { get; set; } = new Dictionary<string, long>();

        /// <summary>
        /// seats the second allocation left unfilled, which the third allocation fills
        /// </summary>
        public int UnfilledSeatsAfterSecondAllocation { get; set; }

        /// <summary>
        /// each second allocation party's seats from the third allocation
        /// </summary>
        public Dictionary<string, int> ThirdAllocationSeats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// each party's seats from all three allocations
        /// </summary>
        public Dictionary<string, int> Seats { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// each constituency's results, in the order given
        /// </summary>
        public List<CyprusConstituencySeatDistribution> Constituencies { get; set; } = new List<CyprusConstituencySeatDistribution>();

        /// <summary>
        /// the second and third allocation seats in the order they were placed in constituencies
        /// </summary>
        public List<CyprusPlacedSeat> PlacedSeats { get; set; } = new List<CyprusPlacedSeat>();
    }

    public static partial class SeatDistributions
    {
        /// <summary>
        /// distributes seats the way Cyprus elects its House of Representatives, under articles 32 and 33 of the law on
        /// electing its members (72/1979), with the 3.6% and 7.2% of 181(I)/2015:
        /// - First allocation, in each constituency: the electoral quota is the valid votes divided by the seats,
        ///   leaving out the fraction (a Hare quota), and each list gets a seat for each whole quota of its votes. An
        ///   independent gets one seat if its votes reach the quota. <paramref name="Quota"/> can change what the quota
        ///   divides.
        /// - Second allocation, nationally: the parties that reached <paramref name="ElectoralThreshold"/> of the valid
        ///   votes take part, or if fewer than two did, the two with the most votes. Those below the threshold can then
        ///   only win one seat in it. Their unused votes from all constituencies are added up and divided by the
        ///   unfilled seats, leaving out the fraction, for a second quota, and each party gets a seat for each whole
        ///   second quota of its unused votes.
        /// - Third allocation: the seats still unfilled go one each, in order, to the second allocation parties that
        ///   reached <paramref name="RemainingSeatsElectoralThreshold"/>, by the most unused votes left after the second
        ///   allocation. The law doesn't say what happens with more seats than such parties, so they go round again.
        /// Seats from the second allocation are then placed in constituencies with unfilled seats. The parties take
        /// turns, by their national unused votes from the first allocation, highest first, each placing a seat in the
        /// constituency where it has the most unused votes, or if that has no unfilled seat, the next most, and so on.
        /// On a party's next turn it starts from the constituency after the one it last placed a seat in, going back to
        /// the start of its list after the end, until all its seats are placed. Each third allocation seat is then
        /// placed in the order given out, starting again from the party's constituency with the most unused votes,
        /// which is what reproduces the official placement of the 2026 election. Ties between parties go to the one
        /// with the lower ID, so more votes, which the law doesn't cover, and ties between a party's constituencies go
        /// to the one given first
        /// </summary>
        /// <param name="Parties">national votes for each party, with IDs from 1 for the most votes. Each party's votes
        /// have to add up its lists' votes in <paramref name="Constituencies"/></param>
        /// <param name="Constituencies">votes for each list in each constituency</param>
        /// <param name="ElectoralThreshold">percentage of the valid votes a party needs to take part in the second
        /// allocation, 36/10 for Cyprus</param>
        /// <param name="RemainingSeatsElectoralThreshold">percentage of the valid votes a party in the second
        /// allocation needs for a third allocation seat, 72/10 for Cyprus</param>
        /// <param name="Independents">IDs of independent candidates, who can only win a seat in the first allocation.
        /// Their votes still count toward the electoral thresholds, and toward the quotas when they divide the valid
        /// votes. Null if there are none</param>
        /// <param name="Quota">how each constituency's first allocation quota is worked out, or null for the law's
        /// <see cref="QuotaDefinition.CyprusDefault"/>. With <see cref="QuotaVotes.PartyAboveThresholdVotes"/> the
        /// electoral threshold is applied before the first allocation, so only the lists of parties that reached it,
        /// and no independents, count toward the quota and win seats from it. The quota has to be rounded down, since
        /// the unused votes the second allocation adds up are whole votes. The second allocation's quota is always
        /// rounded down, as the law says</param>
        /// <param name="ElectoralThresholdComparison">whether a party needs at least each electoral threshold or more
        /// than it. Cyprus's law says a party has to have gathered the percentage, so at least</param>
        public static CyprusSeatDistribution CalculateCyprusParliamentarySeatDistribution(IReadOnlyList<PoliticalPartyVotes> Parties, IReadOnlyList<CyprusConstituencyVotes> Constituencies, SimpleFraction ElectoralThreshold, SimpleFraction RemainingSeatsElectoralThreshold, IEnumerable<int>? Independents = null, QuotaDefinition? Quota = null, ElectoralThresholdComparison ElectoralThresholdComparison = ElectoralThresholdComparison.AtLeast)
        {
            Quota ??= QuotaDefinition.CyprusDefault;
            if (!Quota.RoundDown) throw new ArgumentException("the first allocation quota has to be rounded down, since the unused votes the second allocation adds up are whole votes", nameof(Quota));
            Election e = new Election(Parties);
            CheckThreshold(ElectoralThreshold, nameof(ElectoralThreshold));
            CheckThreshold(RemainingSeatsElectoralThreshold, nameof(RemainingSeatsElectoralThreshold));
            HashSet<Party> independents = new HashSet<Party>();
            foreach (int iId in Independents ?? Enumerable.Empty<int>())
            {
                Party party = e.FindParty(iId) ?? throw new ArgumentException($"independent ID {iId} isn't a party", nameof(Independents));
                if (!independents.Add(party)) throw new ArgumentException($"{party.Name} is an independent more than once", nameof(Independents));
            }
            if (Constituencies.Count == 0) throw new ArgumentException("there are no constituencies", nameof(Constituencies));

            //the lists in each constituency, by party
            string Where(CyprusConstituencyVotes c) => Constituencies.Count == 1 ? "" : $"constituency {c.Name}: ";
            List<Dictionary<Party, long>> lists = new List<Dictionary<Party, long>>();
            Dictionary<Party, long> nationalVotes = e.Parties.ToDictionary(p => p, p => 0L);
            HashSet<string> constituencyNames = new HashSet<string>();
            foreach (CyprusConstituencyVotes c in Constituencies)
            {
                if (!constituencyNames.Add(c.Name)) throw new ArgumentException($"constituency {c.Name} is given more than once", nameof(Constituencies));
                if (c.NumberOfSeats < 2) throw new ArgumentException($"{Where(c)}a constituency needs at least 2 seats, since the law gives the seat of a single-seat one to the list with the most votes, which isn't supported", nameof(Constituencies));
                Dictionary<Party, long> votes = new Dictionary<Party, long>();
                foreach (PoliticalPartyVotes next in c.Parties)
                {
                    Party party = e.FindParty(next.Id) ?? throw new ArgumentException($"{Where(c)}{next.Name} has ID {next.Id}, which isn't a party", nameof(Constituencies));
                    if (party.Name != next.Name) throw new ArgumentException($"{Where(c)}{next.Name} has ID {next.Id}, which is {party.Name}", nameof(Constituencies));
                    if (next.Votes < 0) throw new ArgumentException($"{Where(c)}{next.Name} has negative votes", nameof(Constituencies));
                    if (!votes.TryAdd(party, next.Votes)) throw new ArgumentException($"{Where(c)}{next.Name} has more than one list", nameof(Constituencies));
                    nationalVotes[party] = checked(nationalVotes[party] + next.Votes);
                }
                lists.Add(votes);
            }
            foreach (Party next in e.Parties)
            {
                if (nationalVotes[next] != next.Votes) throw new ArgumentException($"{next.Name} has {next.Votes} votes, but its lists add up to {nationalVotes[next]}", nameof(Parties));
            }

            CyprusSeatDistribution r = new CyprusSeatDistribution { PartyVotes = e.Parties.Sum(p => p.Votes) };
            if (r.PartyVotes <= 0) throw new ArgumentException("there are no votes", nameof(Parties));

            //the parties that reached the electoral threshold, which with PartyAboveThresholdVotes are the only ones in the
            //first allocation
            List<Party> parties = e.Parties.Where(p => !independents.Contains(p)).ToList();
            HashSet<Party> aboveThreshold = parties.Where(p => IsAtElectoralThreshold(p.Votes, r.PartyVotes, ElectoralThreshold, ElectoralThresholdComparison)).ToHashSet();
            bool IsInFirstAllocation(Party p) => Quota.Divides == QuotaVotes.ValidVotes || aboveThreshold.Contains(p);

            //first allocation, in each constituency
            List<int> unfilled = new List<int>();
            Dictionary<Party, long> remainders = e.Parties.ToDictionary(p => p, p => 0L);
            for (int i = 0; i < Constituencies.Count; i++)
            {
                CyprusConstituencyVotes c = Constituencies[i];
                Dictionary<Party, long> votes = lists[i];
                CyprusConstituencySeatDistribution cr = new CyprusConstituencySeatDistribution { Name = c.Name, NumberOfSeats = c.NumberOfSeats, PartyVotes = votes.Values.Sum() };
                long lQuotaVotes = votes.Where(p => IsInFirstAllocation(p.Key)).Sum(p => p.Value);
                if (lQuotaVotes < c.NumberOfSeats) throw new InvalidOperationException($"{Where(c)}the {lQuotaVotes} votes the quota divides are fewer than the {c.NumberOfSeats} seats, so the quota would be 0");
                cr.Quota = lQuotaVotes / c.NumberOfSeats;
                int iSeats = 0;
                foreach (Party next in e.Parties.Where(votes.ContainsKey))
                {
                    long lSeats = IsInFirstAllocation(next) ? votes[next] / cr.Quota : 0;
                    if (independents.Contains(next)) lSeats = Math.Min(lSeats, 1);
                    long lRemainder = votes[next] - lSeats * cr.Quota;
                    cr.FirstAllocationSeats[next.Name] = (int)lSeats;
                    cr.FirstAllocationRemainders[next.Name] = lRemainder;
                    next.Seats += (int)lSeats;
                    remainders[next] += lRemainder;
                    iSeats += (int)lSeats;
                }
                //the quota is rounded down, so in theory the whole quotas can add up to more than the seats
                if (iSeats > c.NumberOfSeats) throw new InvalidOperationException($"{Where(c)}the first allocation gives out {iSeats} seats, more than the {c.NumberOfSeats} there are, which the law doesn't cover");
                cr.UnfilledSeatsAfterFirstAllocation = c.NumberOfSeats - iSeats;
                unfilled.Add(cr.UnfilledSeatsAfterFirstAllocation);
                r.Constituencies.Add(cr);
            }
            foreach (Party next in e.Parties)
            {
                r.FirstAllocationSeats[next.Name] = next.Seats;
                r.FirstAllocationRemainders[next.Name] = remainders[next];
            }
            r.UnfilledSeatsAfterFirstAllocation = unfilled.Sum();

            //second allocation, nationally. A party above the threshold has more votes than any below it, so when fewer
            //than two parties reached it, the two with the most votes include any that did
            r.PoliticalPartiesBelowElectoralThreshold.AddRange(parties.Where(p => !aboveThreshold.Contains(p)).Select(p => p.Name));
            HashSet<Party> secondAllocation = aboveThreshold.Count >= 2 ? aboveThreshold : parties.OrderBy(p => p.Id).Take(2).ToHashSet();
            List<Party> inSecondAllocation = parties.Where(secondAllocation.Contains).ToList();
            r.SecondAllocationParties.AddRange(inSecondAllocation.Select(p => p.Name));
            r.SecondAllocationVotes = inSecondAllocation.Sum(p => remainders[p]);
            Dictionary<Party, int> secondSeats = inSecondAllocation.ToDictionary(p => p, p => 0);
            Dictionary<Party, long> secondRemainders = inSecondAllocation.ToDictionary(p => p, p => remainders[p]);
            if (r.UnfilledSeatsAfterFirstAllocation > 0)
            {
                long lQuota = r.SecondAllocationVotes / r.UnfilledSeatsAfterFirstAllocation;
                if (lQuota == 0) throw new InvalidOperationException($"the second allocation's quota would be 0, since its parties have {r.SecondAllocationVotes} unused votes for {r.UnfilledSeatsAfterFirstAllocation} unfilled seats");
                r.SecondAllocationQuota = lQuota;
                foreach (Party next in inSecondAllocation)
                {
                    long lSeats = remainders[next] / lQuota;
                    if (!aboveThreshold.Contains(next)) lSeats = Math.Min(lSeats, 1); //only a party above the threshold can win a second seat
                    secondSeats[next] = (int)lSeats;
                    secondRemainders[next] = remainders[next] - lSeats * lQuota;
                }
                int iSecondSeats = secondSeats.Values.Sum();
                if (iSecondSeats > r.UnfilledSeatsAfterFirstAllocation) throw new InvalidOperationException($"the second allocation gives out {iSecondSeats} seats, more than the {r.UnfilledSeatsAfterFirstAllocation} unfilled, which the law doesn't cover");
            }
            foreach (Party next in inSecondAllocation)
            {
                r.SecondAllocationSeats[next.Name] = secondSeats[next];
                r.SecondAllocationRemainders[next.Name] = secondRemainders[next];
            }
            r.UnfilledSeatsAfterSecondAllocation = r.UnfilledSeatsAfterFirstAllocation - secondSeats.Values.Sum();

            //third allocation, of what's left, one seat each by the most unused votes left
            List<Party> eligible = inSecondAllocation.Where(p => IsAtElectoralThreshold(p.Votes, r.PartyVotes, RemainingSeatsElectoralThreshold, ElectoralThresholdComparison)).OrderByDescending(p => secondRemainders[p]).ThenBy(p => p.Id).ToList();
            if (r.UnfilledSeatsAfterSecondAllocation > 0 && eligible.Count == 0) throw new InvalidOperationException($"{r.UnfilledSeatsAfterSecondAllocation} seats are left after the second allocation, but no party in it reached the {(decimal)RemainingSeatsElectoralThreshold.Numerator / RemainingSeatsElectoralThreshold.Denominator}% needed for them");
            List<Party> thirdSeats = Enumerable.Range(0, r.UnfilledSeatsAfterSecondAllocation).Select(i => eligible[i % eligible.Count]).ToList();
            foreach (Party next in inSecondAllocation) r.ThirdAllocationSeats[next.Name] = thirdSeats.Count(p => p == next);

            //placing the second and third allocation seats in constituencies, where each party goes through its
            //constituencies by its unused votes there, highest first
            Dictionary<Party, List<int>> byRemainder = inSecondAllocation.ToDictionary(p => p, p => Enumerable.Range(0, Constituencies.Count)
                .Where(i => lists[i].ContainsKey(p))
                .OrderByDescending(i => r.Constituencies[i].FirstAllocationRemainders[p.Name])
                .ThenBy(i => i)
                .ToList());
            Dictionary<Party, int> nextConstituency = inSecondAllocation.ToDictionary(p => p, p => 0);
            List<int[]> placed = r.Constituencies.Select(c => new int[2]).ToList();
            void Place(Party party, CyprusAllocation allocation)
            {
                List<int> constituencies = byRemainder[party];
                for (int i = 0; i < constituencies.Count; i++)
                {
                    int iIndex = (nextConstituency[party] + i) % constituencies.Count;
                    int iConstituency = constituencies[iIndex];
                    if (unfilled[iConstituency] > 0)
                    {
                        unfilled[iConstituency]--;
                        CyprusConstituencySeatDistribution cr = r.Constituencies[iConstituency];
                        Dictionary<string, int> seats = allocation == CyprusAllocation.Second ? cr.SecondAllocationSeats : cr.ThirdAllocationSeats;
                        seats[party.Name] = seats.GetValueOrDefault(party.Name) + 1;
                        r.PlacedSeats.Add(new CyprusPlacedSeat(allocation, party.Name, cr.Name));
                        nextConstituency[party] = iIndex + 1;
                        return;
                    }
                }
                throw new InvalidOperationException($"{party.Name} has a seat from the {allocation.ToString().ToLowerInvariant()} allocation, but none of the constituencies where it has a list has an unfilled seat left");
            }

            List<Party> turns = inSecondAllocation.OrderByDescending(p => remainders[p]).ThenBy(p => p.Id).ToList();
            Dictionary<Party, int> toPlace = new Dictionary<Party, int>(secondSeats);
            while (turns.Any(p => toPlace[p] > 0))
            {
                foreach (Party next in turns.Where(p => toPlace[p] > 0))
                {
                    Place(next, CyprusAllocation.Second);
                    toPlace[next]--;
                }
            }
            foreach (Party next in thirdSeats)
            {
                nextConstituency[next] = 0;
                Place(next, CyprusAllocation.Third);
            }

            //totals
            for (int i = 0; i < Constituencies.Count; i++)
            {
                CyprusConstituencySeatDistribution cr = r.Constituencies[i];
                foreach (Party next in e.Parties.Where(lists[i].ContainsKey))
                {
                    if (secondAllocation.Contains(next))
                    {
                        cr.SecondAllocationSeats[next.Name] = cr.SecondAllocationSeats.GetValueOrDefault(next.Name);
                        cr.ThirdAllocationSeats[next.Name] = cr.ThirdAllocationSeats.GetValueOrDefault(next.Name);
                    }
                    cr.Seats[next.Name] = cr.FirstAllocationSeats[next.Name] + cr.SecondAllocationSeats.GetValueOrDefault(next.Name) + cr.ThirdAllocationSeats.GetValueOrDefault(next.Name);
                }
                //the placed seats were added in placement order, so put them in party order
                cr.SecondAllocationSeats = e.Parties.Where(p => cr.SecondAllocationSeats.ContainsKey(p.Name)).ToDictionary(p => p.Name, p => cr.SecondAllocationSeats[p.Name]);
                cr.ThirdAllocationSeats = e.Parties.Where(p => cr.ThirdAllocationSeats.ContainsKey(p.Name)).ToDictionary(p => p.Name, p => cr.ThirdAllocationSeats[p.Name]);
            }
            foreach (Party next in e.Parties)
                r.Seats[next.Name] = next.Seats + r.SecondAllocationSeats.GetValueOrDefault(next.Name) + r.ThirdAllocationSeats.GetValueOrDefault(next.Name);
            return r;
        }

        /// <summary>
        /// checks an electoral threshold has a numerator that isn't negative and a positive denominator
        /// </summary>
        private static void CheckThreshold(SimpleFraction threshold, string sParameter)
        {
            if (threshold.Numerator < 0 || threshold.Denominator <= 0) throw new ArgumentException($"the electoral threshold {threshold} must have a numerator that isn't negative and a positive denominator", sParameter);
        }
    }
}
