using System;
using System.Collections.Generic;
using System.Linq;

namespace Existence.Earth.Human.Politics
{
    /// <summary>
    /// one constituency's population for <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/>,
    /// <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/>, <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/> or
    /// <see cref="SeatDistributions.CalculateFixedConstituencyQuotaAllocation"/>
    /// </summary>
    /// <param name="Name">the constituency's name, which has to be different from every other's</param>
    /// <param name="Population">what the seats are shared out by, such as the population or the citizen population,
    /// 0 or more</param>
    /// <param name="InitialSeats">seats the constituency gets before any are shared out by population, 0 or more, as
    /// with the 2 every Spanish province starts with. Only for
    /// <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/></param>
    /// <param name="FixedSeats">the seats the constituency always gets, 0 or more, or null when its seats depend on its
    /// population. A constituency can't have both these and <paramref name="InitialSeats"/></param>
    public sealed record ConstituencyPopulation(string Name, long Population, int InitialSeats = 0, int? FixedSeats = null);

    /// <summary>
    /// one constituency's part of a constituency allocation
    /// </summary>
    public class ConstituencySeatAllocation
    {
        public string Name { get; set; } = null!;

        public long Population { get; set; }

        /// <summary>
        /// seats the constituency got before any were shared out by population
        /// </summary>
        public int InitialSeats { get; set; }

        /// <summary>
        /// the seats the constituency always gets, or null when its seats depend on its population. A constituency
        /// with fixed seats gets no <see cref="QuotaSeats"/>, <see cref="Remainder"/> or <see cref="RemainderSeat"/>
        /// </summary>
        public int? FixedSeats { get; set; }

        /// <summary>
        /// seats from whole quotas of the population
        /// </summary>
        public int QuotaSeats { get; set; }

        /// <summary>
        /// the population not used by <see cref="QuotaSeats"/>: the population less <see cref="QuotaSeats"/> quotas
        /// </summary>
        public decimal Remainder { get; set; }

        /// <summary>
        /// whether the constituency got a seat for its remainder
        /// </summary>
        public bool RemainderSeat { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHamiltonAllocation"/> and
        /// <see cref="SeatDistributions.CalculateHamiltonWithMajorityFractionsAllocation"/>, whether the
        /// constituency got a seat because its population was less than a quota, as every state gets at least one,
        /// instead of by its remainder
        /// </summary>
        public bool MinimumSeat { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHamiltonWithMajorityFractionsAllocation"/>, whether the
        /// constituency got a seat added for a remainder of more than half a quota that got no remainder seat
        /// </summary>
        public bool MajorityFractionSeat { get; set; }

        /// <summary>
        /// <see cref="FixedSeats"/>, or <see cref="InitialSeats"/> plus <see cref="QuotaSeats"/>, plus one with
        /// <see cref="RemainderSeat"/>
        /// </summary>
        public int Seats { get; set; }

        /// <summary>
        /// <see cref="Population"/> divided by <see cref="Seats"/>, keeping the fraction, or null with no seats. For a
        /// group of single-seat electorates, as in New Zealand, it's the population each electorate should have, which
        /// New Zealand's law calls the quota for that group
        /// </summary>
        public decimal? PopulationPerSeat { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateFixedConstituencyQuotaAllocation"/>, how far
        /// <see cref="Remainder"/> is above half a quota, in population, or below it when less than 0, or null for the
        /// fixed constituency and for other methods. More than 0 got a remainder seat; 0, exactly half, didn't. Each
        /// constituency is rounded on its own and the quota comes from the fixed constituency alone, so it's how much
        /// the constituency's population could fall before losing its remainder seat, or would have to grow to get one
        /// </summary>
        public decimal? HalfQuotaMargin { get; set; }

        /// <summary>
        /// <see cref="HalfQuotaMargin"/> in quotas rather than population: the fraction of the quotient less a half
        /// </summary>
        public decimal? HalfQuotaMarginInQuotas { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/> or <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/>, the priority value of the
        /// last seat the constituency got by priority, rounded to 2 decimal places, or null when it only has the seat
        /// every constituency gets first, or for other methods
        /// </summary>
        public decimal? PriorityValue { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/> or <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/>, the priority value of the
        /// constituency's next seat, which it would get with more seats in all, rounded to 2 decimal places, or null for
        /// other methods
        /// </summary>
        public decimal? NextPriorityValue { get; set; }
    }

    /// <summary>
    /// one seat given out by priority, for <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/> or
    /// <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/>
    /// </summary>
    /// <param name="SeatNumber">which seat it is of all the seats, counting the first seat each constituency gets, so
    /// the first given out by priority is the one after those</param>
    /// <param name="Name">the constituency that got it</param>
    /// <param name="ConstituencySeat">which of the constituency's seats it is, 2 or more</param>
    /// <param name="PriorityValue">the constituency's population divided by the square root of n(n + 1) for
    /// Huntington-Hill, or by n + ½ for Webster, where n is <paramref name="ConstituencySeat"/> less 1, rounded to 2
    /// decimal places</param>
    public sealed record PrioritySeat(int SeatNumber, string Name, int ConstituencySeat, decimal PriorityValue);

    /// <summary>
    /// result of sharing out seats among constituencies
    /// </summary>
    public class ConstituencyAllocation
    {
        /// <summary>
        /// the constituencies' populations added up, including those with fixed seats
        /// </summary>
        public long Population { get; set; }

        /// <summary>
        /// all the seats, which some methods work out rather than being given
        /// </summary>
        public int NumberOfSeats { get; set; }

        /// <summary>
        /// the seats given out by population: <see cref="NumberOfSeats"/> less the initial and fixed seats, such as
        /// Spain's 248
        /// </summary>
        public int SeatsByPopulation { get; set; }

        /// <summary>
        /// the population each seat is worth, keeping the fraction: for
        /// <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/> the population of the constituencies
        /// without fixed seats divided by <see cref="SeatsByPopulation"/> (a Hare quota), and for
        /// <see cref="SeatDistributions.CalculateFixedConstituencyQuotaAllocation"/> the fixed constituency's population
        /// divided by its seats
        /// </summary>
        public decimal Quota { get; set; }

        /// <summary>
        /// seats given out for remainders, after the seats from whole quotas: by the largest remainders for
        /// <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/>, or for each remainder of more than half
        /// a quota for <see cref="SeatDistributions.CalculateFixedConstituencyQuotaAllocation"/>
        /// </summary>
        public int RemainderSeats { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHamiltonWithMajorityFractionsAllocation"/>, the seats added for
        /// remainders of more than half a quota that got no remainder seat, which <see cref="NumberOfSeats"/> includes
        /// </summary>
        public int MajorityFractionSeats { get; set; }

        /// <summary>
        /// when constituencies with exactly equal remainders were split by the last remainder seat, some getting a
        /// remainder seat and some not, all of them in the order given, with the seats going to those given first;
        /// otherwise empty
        /// </summary>
        public List<string> LastRemainderSeatTie { get; set; } = new List<string>();

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/>, the constituencies without fixed
        /// seats from the largest remainder to the smallest, with equal ones in the order given, so the first
        /// <see cref="RemainderSeats"/> got remainder seats; empty for other methods
        /// </summary>
        public List<ConstituencySeatAllocation> RemainderOrder { get; set; } = new List<ConstituencySeatAllocation>();

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/> with remainder seats, the
        /// constituency that got the last one, with the smallest remainder that won a seat: the one closest to losing
        /// a seat. Otherwise null
        /// </summary>
        public string? LastRemainderSeat { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/> with remainder seats, the
        /// constituency with the largest remainder that didn't get a seat: the one closest to gaining a seat. This
        /// isn't the constituency that would get the seat after <see cref="NumberOfSeats"/>, since another seat makes
        /// the quota smaller, raising large constituencies' remainders more than small ones', which can reorder them or
        /// even take a seat away (the Alabama paradox). Otherwise null
        /// </summary>
        public string? RunnerUp { get; set; }

        /// <summary>
        /// the <see cref="LastRemainderSeat"/>'s remainder less the <see cref="RunnerUp"/>'s, in population, 0 for a
        /// tie, or null without them
        /// </summary>
        public decimal? RemainderGap { get; set; }

        /// <summary>
        /// the fewest people who, moving from the <see cref="LastRemainderSeat"/> to the <see cref="RunnerUp"/>,
        /// would move a seat from the one to the other, or null without them or when the last remainder seat's
        /// constituency doesn't have that many people. The total population, and so the quota, stays the same, so it's
        /// exact, though it's only one way the seat could move: when populations grow or shrink unevenly, the quota
        /// changes and every remainder moves in proportion to its constituency's population (the population paradox)
        /// </summary>
        public long? PopulationToMoveForRunnerUp { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/> or <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/>, the seats given out by
        /// priority, highest priority value first; empty for other methods
        /// </summary>
        public List<PrioritySeat> PriorityOrder { get; set; } = new List<PrioritySeat>();

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/> or <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/> with seats given
        /// out by priority, the last of them, with the lowest priority value that won a seat. Otherwise null
        /// </summary>
        public PrioritySeat? LastPrioritySeat { get; set; }

        /// <summary>
        /// for <see cref="SeatDistributions.CalculateHuntingtonHillConstituencyAllocation"/> or <see cref="SeatDistributions.CalculateWebsterConstituencyAllocation"/>, the seat that
        /// would be given out after <see cref="NumberOfSeats"/>, with the highest priority value that didn't win one. Unlike the
        /// Hare method, adding a seat doesn't change any priority value, so this is the seat another one would go to.
        /// Its <see cref="PrioritySeat.SeatNumber"/> is <see cref="NumberOfSeats"/> plus 1. Otherwise null
        /// </summary>
        public PrioritySeat? NextPrioritySeat { get; set; }

        /// <summary>
        /// when the <see cref="LastPrioritySeat"/> and <see cref="NextPrioritySeat"/> have exactly equal priority
        /// values, every constituency whose last seat or next seat has that value, in the order given, with the seats
        /// going to those given first; otherwise empty
        /// </summary>
        public List<string> LastPrioritySeatTie { get; set; } = new List<string>();

        /// <summary>
        /// the fewest people fewer the <see cref="LastPrioritySeat"/>'s constituency could have had, with every other
        /// population the same, for its last seat to go to the <see cref="NextPrioritySeat"/>'s constituency instead,
        /// or null without them
        /// </summary>
        public long? PopulationToLoseLastSeat { get; set; }

        /// <summary>
        /// the fewest people more the <see cref="NextPrioritySeat"/>'s constituency would have needed, with every
        /// other population the same, to take the <see cref="LastPrioritySeat"/> from its constituency, or null
        /// without them
        /// </summary>
        public long? PopulationToGainNextSeat { get; set; }

        /// <summary>
        /// each constituency's seats, in the order given
        /// </summary>
        public List<ConstituencySeatAllocation> Constituencies { get; set; } = new List<ConstituencySeatAllocation>();
    }

    public static partial class SeatDistributions
    {
        /// <summary>
        /// shares out seats among constituencies by their populations by the Hare quota and largest remainders, the way
        /// Northern Cyprus does under article 52(1)(A) of its Elections and Referendum Law (5/1976) and Spain under
        /// article 162 of its electoral law (Ley Orgánica 5/1985). Constituencies with fixed seats, as Ceuta and Melilla
        /// have 1 each, get them and are otherwise left out, and every other constituency first gets its initial seats,
        /// as each Spanish province starts with 2. The seats left are shared out by population: the quota is the
        /// population of the constituencies without fixed seats divided by those seats, keeping the fraction (a Hare
        /// quota), each such constituency gets a seat for each whole quota of its population, and the seats still left
        /// go one each to those with the largest remainders. Remainders are compared exactly, as whole numbers, and a tie
        /// for the last remainder seat goes to the constituency given first, where Northern Cyprus draws lots
        /// </summary>
        /// <param name="NumberOfSeats">all the seats, including the initial and fixed ones, which have to leave 1 or more
        /// to share out by population</param>
        /// <param name="Constituencies">each constituency's population, with at least one without fixed seats more than
        /// 0</param>
        public static ConstituencyAllocation CalculateHareConstituencyAllocation(int NumberOfSeats, IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            if (NumberOfSeats < 1) throw new ArgumentException($"there have to be 1 or more seats, not {NumberOfSeats}", nameof(NumberOfSeats));
            long lPopulation = CheckConstituencyPopulations(Constituencies);
            List<int> shared = Enumerable.Range(0, Constituencies.Count).Where(i => Constituencies[i].FixedSeats == null).ToList();
            long lSharedPopulation = checked(shared.Sum(i => Constituencies[i].Population));
            if (lSharedPopulation == 0) throw new ArgumentException("the constituencies without fixed seats have no population", nameof(Constituencies));
            int iSeatsByPopulation = checked(NumberOfSeats - Constituencies.Sum(c => c.InitialSeats) - Constituencies.Sum(c => c.FixedSeats ?? 0));
            if (iSeatsByPopulation < 1) throw new ArgumentException($"the {NumberOfSeats} seats leave {iSeatsByPopulation} after the initial and fixed seats, and there have to be 1 or more to share out by population", nameof(NumberOfSeats));

            //population / quota = population * seats / total population, so the whole quotas and remainders are worked
            //out exactly in whole numbers, with each remainder as population * seats modulo the total population
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, NumberOfSeats = NumberOfSeats, SeatsByPopulation = iSeatsByPopulation, Quota = (decimal)lSharedPopulation / iSeatsByPopulation };
            long[] remainderNumerators = new long[Constituencies.Count];
            foreach (ConstituencyPopulation next in Constituencies)
            {
                if (next.FixedSeats is int iFixedSeats)
                {
                    ret.Constituencies.Add(new ConstituencySeatAllocation { Name = next.Name, Population = next.Population, FixedSeats = iFixedSeats, Seats = iFixedSeats });
                }
                else
                {
                    long lScaled = checked(next.Population * iSeatsByPopulation);
                    int iQuotaSeats = checked((int)(lScaled / lSharedPopulation));
                    remainderNumerators[ret.Constituencies.Count] = lScaled % lSharedPopulation;
                    ret.Constituencies.Add(new ConstituencySeatAllocation
                    {
                        Name = next.Name,
                        Population = next.Population,
                        InitialSeats = next.InitialSeats,
                        QuotaSeats = iQuotaSeats,
                        Remainder = (decimal)(lScaled % lSharedPopulation) / iSeatsByPopulation,
                        Seats = checked(next.InitialSeats + iQuotaSeats),
                    });
                }
            }
            ret.RemainderSeats = iSeatsByPopulation - ret.Constituencies.Sum(c => c.QuotaSeats);

            //largest remainder first, and the constituency given first among equal ones. Each remainder is less than a
            //quota, so there are fewer remainder seats than constituencies sharing them
            List<int> ranked = shared.OrderByDescending(i => remainderNumerators[i]).ThenBy(i => i).ToList();
            for (int i = 0; i < ret.RemainderSeats; i++)
            {
                ConstituencySeatAllocation winner = ret.Constituencies[ranked[i]];
                winner.RemainderSeat = true;
                winner.Seats++;
            }
            if (ret.RemainderSeats > 0)
            {
                long lLastRemainder = remainderNumerators[ranked[ret.RemainderSeats - 1]];
                List<int> tied = ranked.Where(i => remainderNumerators[i] == lLastRemainder).ToList();

                //it's only a tie for the last seat when a constituency with the same remainder missed out
                if (tied.Any(i => !ret.Constituencies[i].RemainderSeat)) ret.LastRemainderSeatTie = tied.OrderBy(i => i).Select(i => ret.Constituencies[i].Name).ToList();

                //there are fewer remainder seats than constituencies sharing them, so there is always a runner-up. x people
                //moving from the last to the runner-up lower the one's remainder numerator by x * seats and raise the
                //other's by as much, which overtakes it once 2 * x * seats is more than the gap, or equals it when the
                //runner-up is given first and so wins a tie
                int iLast = ranked[ret.RemainderSeats - 1];
                int iRunnerUp = ranked[ret.RemainderSeats];
                long lGap = lLastRemainder - remainderNumerators[iRunnerUp];
                long lStep = checked(2L * iSeatsByPopulation);
                long lToMove = iRunnerUp < iLast ? (lGap + lStep - 1) / lStep : lGap / lStep + 1;
                ret.LastRemainderSeat = ret.Constituencies[iLast].Name;
                ret.RunnerUp = ret.Constituencies[iRunnerUp].Name;
                ret.RemainderGap = (decimal)lGap / iSeatsByPopulation;
                ret.PopulationToMoveForRunnerUp = lToMove <= Constituencies[iLast].Population ? lToMove : null;
            }
            ret.RemainderOrder = ranked.Select(i => ret.Constituencies[i]).ToList();
            SetPopulationPerSeat(ret);
            return ret;
        }

        /// <summary>
        /// shares out seats among constituencies by their populations by the Hamilton method. The quota is the whole population
        /// divided by the seats, keeping the fraction, and each constituency gets a seat for each whole quota of its population.
        /// One with less than a quota gets one seat anyway (all constituencies get at least one seat). Those minimum seats
        /// come out of the seats left, which then go one each to the other constituencies with the largest remainders. Remainders
        /// are compared exactly, as whole numbers, and a tie for the last remainder seat goes to the constituency given first.
        /// 
        /// If the majority fraction extension is used, after the remainder seats are given out, every constituency whose remainder
        /// is more than half a quota and got no remainder seat gets one more.
        /// </summary>
        /// <param name="NumberOfSeats">number of seats</param>
        /// <param name="Constituencies">list of constituencies</param>
        /// <param name="addMajorityFractions">whether to extend the algorithm to include majority fractions</param>
        public static ConstituencyAllocation CalculateHamiltonAllocation(int NumberOfSeats, IReadOnlyList<ConstituencyPopulation> Constituencies, bool addMajorityFractions)
        {
            if (NumberOfSeats < 1) throw new ArgumentException($"there have to be 1 or more seats, not {NumberOfSeats}", nameof(NumberOfSeats));
            long lPopulation = CheckConstituencyPopulations(Constituencies);
            foreach (ConstituencyPopulation next in Constituencies)
            {
                if (next.InitialSeats != 0 || next.FixedSeats != null) throw new ArgumentException($"{next.Name} has initial or fixed seats, which Hamilton can't have", nameof(Constituencies));
            }
            if (lPopulation == 0) throw new ArgumentException("the constituencies have no population", nameof(Constituencies));

            //population / quota = population * seats / total population, so the whole quotas and remainders are worked
            //out exactly in whole numbers, with each remainder as population * seats modulo the total population, which
            //is more than half a quota when twice it is more than the total population
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, SeatsByPopulation = NumberOfSeats, Quota = (decimal)lPopulation / NumberOfSeats };
            long[] remainderNumerators = new long[Constituencies.Count];
            for (int i = 0; i < Constituencies.Count; i++)
            {
                ConstituencyPopulation constituencyPop = Constituencies[i];
                long lScaled = checked(constituencyPop.Population * NumberOfSeats);
                int iQuotaSeats = checked((int)(lScaled / lPopulation));
                long remainderNumerator = lScaled % lPopulation;
                remainderNumerators[i] = remainderNumerator;
                ret.Constituencies.Add(new ConstituencySeatAllocation
                {
                    Name = constituencyPop.Name,
                    Population = constituencyPop.Population,
                    QuotaSeats = iQuotaSeats,
                    Remainder = (decimal)remainderNumerator / NumberOfSeats,
                    MinimumSeat = iQuotaSeats == 0,
                    Seats = Math.Max(iQuotaSeats, 1),
                });
            }
            ret.RemainderSeats = NumberOfSeats - ret.Constituencies.Sum(c => c.Seats);
            if (ret.RemainderSeats < 0) throw new ArgumentException($"the {NumberOfSeats} seats are fewer than the whole quotas and minimum seats, {NumberOfSeats - ret.RemainderSeats}", nameof(NumberOfSeats));

            //the constituencies with minimum seats don't share the remainder seats. Largest remainder first, and the
            //constituency given first among equal ones
            List<int> ranked = Enumerable.Range(0, Constituencies.Count).Where(i => !ret.Constituencies[i].MinimumSeat).OrderByDescending(i => remainderNumerators[i]).ThenBy(i => i).ToList();
            if (ret.RemainderSeats > ranked.Count) throw new ArgumentException($"the {NumberOfSeats} seats leave more remainder seats than constituencies to get them", nameof(NumberOfSeats));
            for (int i = 0; i < ret.RemainderSeats; i++)
            {
                int rankIndex = ranked[i];
                ConstituencySeatAllocation constituencySeatAllocation = ret.Constituencies[rankIndex];
                constituencySeatAllocation.RemainderSeat = true;
                constituencySeatAllocation.Seats++;
            }
            if (ret.RemainderSeats > 0)
            {
                long lLastRemainder = remainderNumerators[ranked[ret.RemainderSeats - 1]];
                List<int> tied = ranked.Where(i => remainderNumerators[i] == lLastRemainder).ToList();
                if (tied.Any(i => !ret.Constituencies[i].RemainderSeat)) ret.LastRemainderSeatTie = tied.OrderBy(i => i).Select(i => ret.Constituencies[i].Name).ToList();
                ret.LastRemainderSeat = ret.Constituencies[ranked[ret.RemainderSeats - 1]].Name;
                if (ret.RemainderSeats < ranked.Count)
                {
                    ret.RunnerUp = ret.Constituencies[ranked[ret.RemainderSeats]].Name;
                    ret.RemainderGap = (decimal)(lLastRemainder - remainderNumerators[ranked[ret.RemainderSeats]]) / NumberOfSeats;
                }
            }
            foreach (int i in ranked)
            {
                ConstituencySeatAllocation next = ret.Constituencies[i];
                long remainderNumerator = remainderNumerators[i];
                if (addMajorityFractions && !next.RemainderSeat && remainderNumerator > lPopulation - remainderNumerator)
                {
                    next.MajorityFractionSeat = true;
                    next.Seats++;
                    ret.MajorityFractionSeats++;
                }
            }
            ret.NumberOfSeats = NumberOfSeats + ret.MajorityFractionSeats;
            ret.RemainderOrder = ranked.Select(i => ret.Constituencies[i]).ToList();
            SetPopulationPerSeat(ret);
            return ret;
        }

        /// <summary>
        /// shares out seats among constituencies by their populations the way New Zealand works out how many electorates
        /// there are under sections 35(3) and 45(3) of its Electoral Act 1993, where each constituency is a group of
        /// single-seat electorates: the North Island's General electorates, the South Island's and the Māori electorates.
        /// One constituency, the South Island, has fixed seats, 16, and its population divided by them, keeping the
        /// fraction, is the quota. Every other constituency's population is divided by that quota, and it gets the
        /// whole number of the quotient, plus one when the fraction is more than a half; exactly a half is left out. The
        /// total number of seats is whatever that adds up to. The fractions are compared exactly, as whole numbers, and a
        /// constituency can get no seats, as New Zealand's law allows for the Māori electorates
        /// </summary>
        /// <param name="Constituencies">each constituency's population, with exactly one with fixed seats, 1 or more,
        /// and a population of more than 0, and none with initial seats</param>
        public static ConstituencyAllocation CalculateFixedConstituencyQuotaAllocation(IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            long lPopulation = CheckConstituencyPopulations(Constituencies);
            List<ConstituencyPopulation> fixedConstituencies = Constituencies.Where(c => c.FixedSeats != null).ToList();
            if (fixedConstituencies.Count != 1) throw new ArgumentException($"there has to be exactly one constituency with fixed seats, not {fixedConstituencies.Count}", nameof(Constituencies));
            ConstituencyPopulation fixedConstituency = fixedConstituencies[0];
            int iFixedSeats = fixedConstituency.FixedSeats!.Value;
            if (iFixedSeats < 1) throw new ArgumentException($"the fixed constituency {fixedConstituency.Name} has to have 1 or more seats, not {iFixedSeats}", nameof(Constituencies));
            long lFixedPopulation = fixedConstituency.Population;
            if (lFixedPopulation == 0) throw new ArgumentException($"the fixed constituency {fixedConstituency.Name} has no population, so there is no quota", nameof(Constituencies));
            ConstituencyPopulation? initial = Constituencies.FirstOrDefault(c => c.InitialSeats != 0);
            if (initial != null) throw new ArgumentException($"{initial.Name} has initial seats, which a fixed constituency quota can't have", nameof(Constituencies));

            //population / quota = population * fixed seats / fixed population, so the whole quotas and fractions are
            //worked out exactly in whole numbers, with each fraction as population * fixed seats modulo the fixed
            //population, which is more than a half when twice it is more than the fixed population
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, Quota = (decimal)lFixedPopulation / iFixedSeats };
            foreach (ConstituencyPopulation next in Constituencies)
            {
                if (next == fixedConstituency)
                {
                    ret.Constituencies.Add(new ConstituencySeatAllocation { Name = next.Name, Population = next.Population, FixedSeats = iFixedSeats, Seats = iFixedSeats });
                }
                else
                {
                    long lScaled = checked(next.Population * iFixedSeats);
                    int iQuotaSeats = checked((int)(lScaled / lFixedPopulation));
                    long lFraction = lScaled % lFixedPopulation;
                    bool bRemainderSeat = checked(2 * lFraction) > lFixedPopulation;
                    ret.Constituencies.Add(new ConstituencySeatAllocation
                    {
                        Name = next.Name,
                        Population = next.Population,
                        QuotaSeats = iQuotaSeats,
                        Remainder = (decimal)lFraction / iFixedSeats,
                        RemainderSeat = bRemainderSeat,
                        Seats = bRemainderSeat ? checked(iQuotaSeats + 1) : iQuotaSeats,
                        HalfQuotaMargin = (decimal)checked(2 * lFraction - lFixedPopulation) / checked(2L * iFixedSeats),
                        HalfQuotaMarginInQuotas = (decimal)checked(2 * lFraction - lFixedPopulation) / checked(2 * lFixedPopulation),
                    });
                }
            }
            ret.NumberOfSeats = checked(ret.Constituencies.Sum(c => c.Seats));
            ret.SeatsByPopulation = ret.NumberOfSeats - iFixedSeats;
            ret.RemainderSeats = ret.Constituencies.Count(c => c.RemainderSeat);
            SetPopulationPerSeat(ret);
            return ret;
        }

        /// <summary>
        /// shares out seats among constituencies by their populations by the Huntington-Hill method, the method of equal
        /// proportions, the way the United States House of Representatives has been apportioned among the states since
        /// the 1940 census under 2 U.S.C. 2a. Every constituency first gets 1 seat, as the Constitution gives every state
        /// at least one, and each seat after that goes to the constituency with the highest priority value: its
        /// population divided by the square root of n(n + 1), where n is the seats it has so far. That rounds each
        /// quotient at the geometric mean of the two whole numbers around it. Priority values are compared exactly, by
        /// comparing their squares as whole numbers, and a tie goes to the constituency given first; the law doesn't say
        /// how to break one
        /// </summary>
        /// <param name="NumberOfSeats">all the seats, at least one for each constituency</param>
        /// <param name="Constituencies">each constituency's population, more than 0, with no initial or fixed
        /// seats</param>
        public static ConstituencyAllocation CalculateHuntingtonHillConstituencyAllocation(int NumberOfSeats, IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            return CalculatePriorityConstituencyAllocation(NumberOfSeats, Constituencies, PriorityMethod.HuntingtonHill);
        }

        /// <summary>
        /// shares out seats among constituencies by their populations by the Webster method, the method of major
        /// fractions, the way the United States House of Representatives was apportioned among the states after the 1910
        /// and 1930 censuses (and the 1840 one). It's the Sainte-Laguë method with every constituency first getting 1
        /// seat, as the Constitution gives every state at least one, and each seat after that going to the constituency
        /// with the highest priority value: its population divided by n + ½, where n is the seats it has so far. That
        /// rounds each quotient at the arithmetic mean of the two whole numbers around it, so a state gets a seat for a
        /// major fraction, more than half, of the population per seat. Priority values are compared exactly, by
        /// comparing populations times 2n + 1 as whole numbers, and a tie goes to the constituency given first
        /// </summary>
        /// <param name="NumberOfSeats">all the seats, at least one for each constituency</param>
        /// <param name="Constituencies">each constituency's population, more than 0, with no initial or fixed
        /// seats</param>
        public static ConstituencyAllocation CalculateWebsterConstituencyAllocation(int NumberOfSeats, IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            return CalculatePriorityConstituencyAllocation(NumberOfSeats, Constituencies, PriorityMethod.Webster);
        }

        /// <summary>
        /// how a priority value divides a constituency's population when it has n seats
        /// </summary>
        private enum PriorityMethod
        {
            /// <summary>
            /// by the square root of n(n + 1), the geometric mean of n and n + 1
            /// </summary>
            HuntingtonHill,

            /// <summary>
            /// by n + ½, the arithmetic mean of n and n + 1
            /// </summary>
            Webster,
        }

        /// <summary>
        /// shares out seats by priority values: every constituency first gets 1 seat, and each seat after that goes to
        /// the constituency whose next seat has the highest priority value, the one given first among equal ones
        /// </summary>
        private static ConstituencyAllocation CalculatePriorityConstituencyAllocation(int NumberOfSeats, IReadOnlyList<ConstituencyPopulation> Constituencies, PriorityMethod method)
        {
            string sMethod = method == PriorityMethod.Webster ? "Webster" : "Huntington-Hill";
            long lPopulation = CheckConstituencyPopulations(Constituencies);
            foreach (ConstituencyPopulation next in Constituencies)
            {
                if (next.Population == 0) throw new ArgumentException($"{next.Name} has no population, and every constituency needs some for the {sMethod} method", nameof(Constituencies));
                if (next.InitialSeats != 0 || next.FixedSeats != null) throw new ArgumentException($"{next.Name} has initial or fixed seats, which the {sMethod} method can't have", nameof(Constituencies));
            }
            if (NumberOfSeats < Constituencies.Count) throw new ArgumentException($"there have to be at least as many seats as constituencies, {Constituencies.Count}, not {NumberOfSeats}", nameof(NumberOfSeats));

            int ComparePriority(long lPopulationA, int iHeldA, long lPopulationB, int iHeldB) => SeatDistributions.ComparePriority(method, lPopulationA, iHeldA, lPopulationB, iHeldB);
            decimal PriorityValue(long lPopulation, int iHeld) => SeatDistributions.PriorityValue(method, lPopulation, iHeld);
            int[] seats = Enumerable.Repeat(1, Constituencies.Count).ToArray();
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, NumberOfSeats = NumberOfSeats, SeatsByPopulation = NumberOfSeats - Constituencies.Count };
            for (int iSeat = Constituencies.Count + 1; iSeat <= NumberOfSeats; iSeat++)
            {
                int i = HighestPriority(method, Constituencies, seats);
                ret.PriorityOrder.Add(new PrioritySeat(iSeat, Constituencies[i].Name, seats[i] + 1, PriorityValue(Constituencies[i].Population, seats[i])));
                seats[i]++;
            }
            int iNext = HighestPriority(method, Constituencies, seats);
            ret.NextPrioritySeat = new PrioritySeat(NumberOfSeats + 1, Constituencies[iNext].Name, seats[iNext] + 1, PriorityValue(Constituencies[iNext].Population, seats[iNext]));
            for (int i = 0; i < Constituencies.Count; i++)
            {
                ret.Constituencies.Add(new ConstituencySeatAllocation
                {
                    Name = Constituencies[i].Name,
                    Population = Constituencies[i].Population,
                    Seats = seats[i],
                    PriorityValue = seats[i] == 1 ? null : PriorityValue(Constituencies[i].Population, seats[i] - 1),
                    NextPriorityValue = PriorityValue(Constituencies[i].Population, seats[i]),
                });
            }
            if (ret.PriorityOrder.Count > 0)
            {
                ret.LastPrioritySeat = ret.PriorityOrder[^1];
                int iLast = Enumerable.Range(0, Constituencies.Count).Single(i => Constituencies[i].Name == ret.LastPrioritySeat.Name);
                long lLast = Constituencies[iLast].Population;
                long lNext = Constituencies[iNext].Population;
                int iLastHeld = seats[iLast] - 1;
                int iNextHeld = seats[iNext];
                if (ComparePriority(lLast, iLastHeld, lNext, iNextHeld) == 0)
                {
                    ret.LastPrioritySeatTie = Enumerable.Range(0, Constituencies.Count)
                        .Where(i => (seats[i] > 1 && ComparePriority(Constituencies[i].Population, seats[i] - 1, lLast, iLastHeld) == 0) || ComparePriority(Constituencies[i].Population, seats[i], lLast, iLastHeld) == 0)
                        .Select(i => Constituencies[i].Name).ToList();
                }

                //the next seat's constituency takes the last seat when its priority value is higher, or equal when it's
                //given first, and a constituency's other priority values don't matter, since the last seat had the lowest
                //of those that won and the next seat the highest of those that didn't
                bool NextWins(long lLastPopulation, long lNextPopulation)
                {
                    int iCompare = ComparePriority(lNextPopulation, iNextHeld, lLastPopulation, iLastHeld);
                    return iCompare > 0 || (iCompare == 0 && iNext < iLast);
                }
                ret.PopulationToLoseLastSeat = SmallestTrue(0, lLast, x => NextWins(lLast - x, lNext));
                ret.PopulationToGainNextSeat = SmallestTrue(0, checked(lLast * (iNextHeld + 1)), x => NextWins(lLast, checked(lNext + x)));
            }
            SetPopulationPerSeat(ret);
            return ret;
        }

        /// <summary>
        /// the constituency whose next seat has the highest priority value, the one given first among equal ones
        /// </summary>
        private static int HighestPriority(PriorityMethod method, IReadOnlyList<ConstituencyPopulation> Constituencies, int[] seats)
        {
            int iBest = 0;
            for (int i = 1; i < Constituencies.Count; i++)
            {
                if (ComparePriority(method, Constituencies[i].Population, seats[i], Constituencies[iBest].Population, seats[iBest]) > 0) iBest = i;
            }
            return iBest;
        }

        /// <summary>
        /// compares the priority values of two constituencies' next seats exactly. For Huntington-Hill, population a
        /// divided by the square root of a(a + 1) seats held against the same for b, by comparing a's population squared
        /// times b's held seats times one more with the same for b. For Webster, population a divided by a + ½ seats held
        /// against the same for b, by comparing a's population times 2b + 1 with b's times 2a + 1
        /// </summary>
        /// <returns>less than 0 when a's is lower, 0 when equal and more than 0 when higher</returns>
        private static int ComparePriority(PriorityMethod method, long lPopulationA, int iHeldA, long lPopulationB, int iHeldB)
        {
            Int128 a, b;
            if (method == PriorityMethod.Webster)
            {
                a = (Int128)lPopulationA * (2 * iHeldB + 1);
                b = (Int128)lPopulationB * (2 * iHeldA + 1);
            }
            else
            {
                a = (Int128)lPopulationA * lPopulationA * iHeldB * (iHeldB + 1);
                b = (Int128)lPopulationB * lPopulationB * iHeldA * (iHeldA + 1);
            }
            return a.CompareTo(b);
        }

        /// <summary>
        /// a priority value, for display, rounded to 2 decimal places
        /// </summary>
        private static decimal PriorityValue(PriorityMethod method, long lPopulation, int iHeld)
        {
            return method == PriorityMethod.Webster
                ? Math.Round((decimal)lPopulation / (iHeld + 0.5m), 2)
                : Math.Round((decimal)(lPopulation / Math.Sqrt((double)iHeld * (iHeld + 1))), 2);
        }

        /// <summary>
        /// the smallest whole number from lLow to lHigh for which a test that is false and then true is true, or null
        /// when it's false all the way to lHigh
        /// </summary>
        private static long? SmallestTrue(long lLow, long lHigh, Func<long, bool> test)
        {
            if (!test(lHigh)) return null;
            while (lLow < lHigh)
            {
                long lMiddle = lLow + (lHigh - lLow) / 2;
                if (test(lMiddle)) lHigh = lMiddle;
                else lLow = lMiddle + 1;
            }
            return lLow;
        }

        /// <summary>
        /// checks there is at least one constituency, each with its own name, a population of 0 or more, initial seats of
        /// 0 or more, fixed seats of 0 or more if any, and not both initial and fixed seats
        /// </summary>
        /// <returns>the populations added up</returns>
        private static long CheckConstituencyPopulations(IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            if (Constituencies.Count == 0) throw new ArgumentException("there are no constituencies", nameof(Constituencies));
            HashSet<string> names = new HashSet<string>();
            foreach (ConstituencyPopulation next in Constituencies)
            {
                if (!names.Add(next.Name)) throw new ArgumentException($"{next.Name} is a constituency more than once", nameof(Constituencies));
                if (next.Population < 0) throw new ArgumentException($"{next.Name} has a population of {next.Population}, which can't be less than 0", nameof(Constituencies));
                if (next.InitialSeats < 0) throw new ArgumentException($"{next.Name} has {next.InitialSeats} initial seats, which can't be less than 0", nameof(Constituencies));
                if (next.FixedSeats < 0) throw new ArgumentException($"{next.Name} has {next.FixedSeats} fixed seats, which can't be less than 0", nameof(Constituencies));
                if (next.FixedSeats != null && next.InitialSeats != 0) throw new ArgumentException($"{next.Name} can't have both initial and fixed seats", nameof(Constituencies));
            }
            return checked(Constituencies.Sum(c => c.Population));
        }

        private static void SetPopulationPerSeat(ConstituencyAllocation allocation)
        {
            foreach (ConstituencySeatAllocation next in allocation.Constituencies)
            {
                next.PopulationPerSeat = next.Seats == 0 ? null : (decimal)next.Population / next.Seats;
            }
        }
    }
}
