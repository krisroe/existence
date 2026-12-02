using System;
using System.Collections.Generic;
using System.Linq;

namespace Existence.Earth.Human.Politics
{
    /// <summary>
    /// one constituency's population for <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/> or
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
    }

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
