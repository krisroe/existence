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
        /// <see cref="Population"/> divided by the seats, keeping the fraction (a Hare quota)
        /// </summary>
        public decimal Quota { get; set; }

        /// <summary>
        /// seats given out by the largest remainders, after the seats from whole quotas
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
            if (Constituencies.Count == 0) throw new ArgumentException("there are no constituencies", nameof(Constituencies));
            HashSet<string> names = new HashSet<string>();
            foreach (ConstituencyPopulation next in Constituencies)
            {
                if (!names.Add(next.Name)) throw new ArgumentException($"{next.Name} is a constituency more than once", nameof(Constituencies));
                if (next.Population < 0) throw new ArgumentException($"{next.Name} has a population of {next.Population}, which can't be less than 0", nameof(Constituencies));
            }
            long lPopulation = checked(Constituencies.Sum(c => c.Population));
            if (lPopulation == 0) throw new ArgumentException("the constituencies have no population", nameof(Constituencies));

            //population / quota = population * seats / total population, so the whole quotas and remainders are worked
            //out exactly in whole numbers, with each remainder as population * seats modulo the total population
            ConstituencyAllocation ret = new ConstituencyAllocation { Population = lPopulation, Quota = (decimal)lPopulation / NumberOfSeats };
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
            return ret;
        }
    }
}
