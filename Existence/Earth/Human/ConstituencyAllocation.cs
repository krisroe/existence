using System;
using System.Collections.Generic;
using System.Linq;

namespace Existence.Earth.Human.Politics
{
    /// <summary>
    /// one constituency's population for <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/>
    /// </summary>
    /// <param name="Name">the constituency's name, which has to be different from every other's</param>
    /// <param name="Population">what the seats are shared out by, such as the population or the citizen population,
    /// 0 or more</param>
    public sealed record ConstituencyPopulation(string Name, long Population);

    /// <summary>
    /// one constituency's part of a constituency allocation
    /// </summary>
    public class ConstituencySeatAllocation
    {
        public string Name { get; set; } = null!;

        public long Population { get; set; }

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
        /// <see cref="QuotaSeats"/>, plus one with <see cref="RemainderSeat"/>
        /// </summary>
        public int Seats { get; set; }

        /// <summary>
        /// <see cref="Population"/> divided by <see cref="Seats"/>, keeping the fraction, or null with no seats. For a
        /// group of single-seat electorates, as in New Zealand, it's the population each electorate should have, which
        /// New Zealand's law calls the quota for that group
        /// </summary>
        public decimal? PopulationPerSeat { get; set; }
    }

    /// <summary>
    /// result of sharing out seats among constituencies
    /// </summary>
    public class ConstituencyAllocation
    {
        /// <summary>
        /// the constituencies' populations added up
        /// </summary>
        public long Population { get; set; }

        /// <summary>
        /// the seats shared out, which some methods work out rather than being given
        /// </summary>
        public int NumberOfSeats { get; set; }

        /// <summary>
        /// the population each seat is worth, keeping the fraction: for
        /// <see cref="SeatDistributions.CalculateHareConstituencyAllocation"/> <see cref="Population"/> divided by the
        /// seats (a Hare quota), and for <see cref="SeatDistributions.CalculateFixedConstituencyQuotaAllocation"/> the
        /// fixed constituency's population divided by its seats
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
        /// each constituency's seats, in the order given
        /// </summary>
        public List<ConstituencySeatAllocation> Constituencies { get; set; } = new List<ConstituencySeatAllocation>();
    }

    public static partial class SeatDistributions
    {
        /// <summary>
        /// shares out seats among constituencies by their populations the way Northern Cyprus does under article
        /// 52(1)(A) of its Elections and Referendum Law (5/1976): the quota is the total population divided by the seats,
        /// keeping the fraction (a Hare quota), each constituency gets a seat for each whole quota of its population, and
        /// the seats left go one each to the constituencies with the largest remainders. There is no minimum number of
        /// seats for a constituency. Remainders are compared exactly, as whole numbers, and a tie for the last remainder
        /// seat goes to the constituency given first, where Northern Cyprus draws lots
        /// </summary>
        /// <param name="NumberOfSeats">the seats to share out, 1 or more</param>
        /// <param name="Constituencies">each constituency's population, with at least one more than 0</param>
        public static ConstituencyAllocation CalculateHareConstituencyAllocation(int NumberOfSeats, IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            if (NumberOfSeats < 1) throw new ArgumentException($"there have to be 1 or more seats, not {NumberOfSeats}", nameof(NumberOfSeats));
            long lPopulation = CheckConstituencyPopulations(Constituencies);

            //population / quota = population * seats / total population, so the whole quotas and remainders are worked
            //out exactly in whole numbers, with each remainder as population * seats modulo the total population
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, NumberOfSeats = NumberOfSeats, Quota = (decimal)lPopulation / NumberOfSeats };
            List<long> remainderNumerators = new List<long>();
            foreach (ConstituencyPopulation next in Constituencies)
            {
                long lScaled = checked(next.Population * NumberOfSeats);
                int iQuotaSeats = checked((int)(lScaled / lPopulation));
                remainderNumerators.Add(lScaled % lPopulation);
                ret.Constituencies.Add(new ConstituencySeatAllocation
                {
                    Name = next.Name,
                    Population = next.Population,
                    QuotaSeats = iQuotaSeats,
                    Remainder = (decimal)(lScaled % lPopulation) / NumberOfSeats,
                    Seats = iQuotaSeats,
                });
            }
            ret.RemainderSeats = NumberOfSeats - ret.Constituencies.Sum(c => c.QuotaSeats);

            //largest remainder first, and the constituency given first among equal ones. Each remainder is less than a
            //quota, so there are fewer remainder seats than constituencies
            List<int> ranked = Enumerable.Range(0, Constituencies.Count).OrderByDescending(i => remainderNumerators[i]).ThenBy(i => i).ToList();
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
            }
            SetPopulationPerSeat(ret);
            return ret;
        }

        /// <summary>
        /// shares out seats among constituencies by their populations the way New Zealand works out how many electorates
        /// there are under sections 35(3) and 45(3) of its Electoral Act 1993, where each constituency is a group of
        /// single-seat electorates: the North Island's General electorates, the South Island's and the Māori electorates.
        /// One constituency, the South Island, has a fixed number of seats, 16, and its population divided by them,
        /// keeping the fraction, is the quota. Every other constituency's population is divided by that quota, and it
        /// gets the whole number of the quotient, plus one when the fraction is more than a half; exactly a half is left
        /// out. The total number of seats is whatever that adds up to. The fractions are compared exactly, as whole
        /// numbers, and a constituency can get no seats, as New Zealand's law allows for the Māori electorates
        /// </summary>
        /// <param name="FixedConstituency">the name of the constituency with a fixed number of seats</param>
        /// <param name="FixedSeats">its seats, 1 or more</param>
        /// <param name="Constituencies">each constituency's population, including the fixed one's, which has to be more
        /// than 0</param>
        public static ConstituencyAllocation CalculateFixedConstituencyQuotaAllocation(string FixedConstituency, int FixedSeats, IReadOnlyList<ConstituencyPopulation> Constituencies)
        {
            if (FixedSeats < 1) throw new ArgumentException($"the fixed constituency has to have 1 or more seats, not {FixedSeats}", nameof(FixedSeats));
            long lPopulation = CheckConstituencyPopulations(Constituencies);
            ConstituencyPopulation fixedConstituency = Constituencies.FirstOrDefault(c => c.Name == FixedConstituency) ?? throw new ArgumentException($"the fixed constituency {FixedConstituency} isn't one of the constituencies", nameof(FixedConstituency));
            long lFixedPopulation = fixedConstituency.Population;
            if (lFixedPopulation == 0) throw new ArgumentException($"the fixed constituency {FixedConstituency} has no population, so there is no quota", nameof(Constituencies));

            //population / quota = population * fixed seats / fixed population, so the whole quotas and fractions are
            //worked out exactly in whole numbers, with each fraction as population * fixed seats modulo the fixed
            //population, which is more than a half when twice it is more than the fixed population
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, Quota = (decimal)lFixedPopulation / FixedSeats };
            foreach (ConstituencyPopulation next in Constituencies)
            {
                long lScaled = checked(next.Population * FixedSeats);
                int iQuotaSeats = checked((int)(lScaled / lFixedPopulation));
                long lFraction = lScaled % lFixedPopulation;
                bool bRemainderSeat = checked(2 * lFraction) > lFixedPopulation;
                ret.Constituencies.Add(new ConstituencySeatAllocation
                {
                    Name = next.Name,
                    Population = next.Population,
                    QuotaSeats = iQuotaSeats,
                    Remainder = (decimal)lFraction / FixedSeats,
                    RemainderSeat = bRemainderSeat,
                    Seats = bRemainderSeat ? checked(iQuotaSeats + 1) : iQuotaSeats,
                });
            }
            ret.NumberOfSeats = checked(ret.Constituencies.Sum(c => c.Seats));
            ret.RemainderSeats = ret.Constituencies.Count(c => c.RemainderSeat);
            SetPopulationPerSeat(ret);
            return ret;
        }

        /// <summary>
        /// checks there is at least one constituency, each with its own name and a population of 0 or more, and at least
        /// one with a population of more than 0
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
            }
            long ret = checked(Constituencies.Sum(c => c.Population));
            if (ret == 0) throw new ArgumentException("the constituencies have no population", nameof(Constituencies));
            return ret;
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
