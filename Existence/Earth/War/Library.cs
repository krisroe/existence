using System;
using Existence.Earth.Countries;
using Existence.Time;
namespace Existence.Earth.War.Library
{
    public class AssassinatedAttribute : Attribute
    {
        /// <summary>
        /// country where the assassination took place
        /// </summary>
        public CountryLikeThings? Country { get; set; }

        /// <summary>
        /// city where the assassination took place
        /// </summary>
        public WorldCities? City { get; set; }

        /// <summary>
        /// year of the attack, only set when it differs from the date of death (e.g. the target died of their wounds later)
        /// </summary>
        public int? Year { get; set; }

        /// <summary>
        /// month of the attack, only set when it differs from the date of death
        /// </summary>
        public int? Month { get; set; }

        /// <summary>
        /// day of the attack, only set when it differs from the date of death
        /// </summary>
        public int? Day { get; set; }

        /// <summary>
        /// constructor for when the country is unknown
        /// </summary>
        public AssassinatedAttribute()
        {
            this.City = null;
            this.Country = null;
            this.Year = null;
            this.Month = null;
            this.Day = null;
        }

        /// <summary>
        /// constructor for when the country is known but the city is unclear
        /// </summary>
        /// <param name="Country">country where the assassination took place</param>
        public AssassinatedAttribute(CountryLikeThings Country)
        {
            this.Country = Country;
        }

        /// <summary>
        /// constructor for when the country and city are clear
        /// </summary>
        /// <param name="Country">country where the assassination took place</param>
        /// <param name="City">city where the assassination took place</param>
        public AssassinatedAttribute(CountryLikeThings Country, WorldCities City)
        {
            this.Country = Country;
            this.City = City;
        }

        /// <summary>
        /// constructor for when the country is known but the city is unclear, and the attack happened on a different date than the death
        /// </summary>
        /// <param name="Country">country where the assassination took place</param>
        /// <param name="Year">year of the attack</param>
        /// <param name="Month">month of the attack</param>
        /// <param name="Day">day of the attack</param>
        public AssassinatedAttribute(CountryLikeThings Country, int Year, int Month, int Day) : this(Country)
        {
            this.Year = Year;
            this.Month = Month;
            this.Day = Day;
        }

        /// <summary>
        /// constructor for when the country and city are clear, and the attack happened on a different date than the death
        /// </summary>
        /// <param name="Country">country where the assassination took place</param>
        /// <param name="City">city where the assassination took place</param>
        /// <param name="Year">year of the attack</param>
        /// <param name="Month">month of the attack</param>
        /// <param name="Day">day of the attack</param>
        public AssassinatedAttribute(CountryLikeThings Country, WorldCities City, int Year, int Month, int Day) : this(Country, City)
        {
            this.Year = Year;
            this.Month = Month;
            this.Day = Day;
        }
    }

    /// <summary>
    /// an assassination attempt the target survived; the date is the date of the attempt
    /// </summary>
    /// <remarks>may be applied more than once, and alongside <see cref="AssassinatedAttribute"/> when a later attempt succeeded</remarks>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class AssassinationAttemptAttribute : YearDateAttribute
    {
        /// <summary>
        /// country where the assassination attempt took place
        /// </summary>
        public CountryLikeThings? Country { get; set; }

        /// <summary>
        /// city where the assassination attempt took place
        /// </summary>
        public WorldCities? City { get; set; }

        /// <summary>
        /// constructor for when the country is unknown
        /// </summary>
        /// <param name="Year">year of the attempt</param>
        /// <param name="Month">month of the attempt</param>
        /// <param name="Day">day of the attempt</param>
        public AssassinationAttemptAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
            this.City = null;
            this.Country = null;
        }

        /// <summary>
        /// constructor for when the country is known but the city is unclear
        /// </summary>
        /// <param name="Year">year of the attempt</param>
        /// <param name="Month">month of the attempt</param>
        /// <param name="Day">day of the attempt</param>
        /// <param name="Country">country where the assassination attempt took place</param>
        public AssassinationAttemptAttribute(int Year, int Month, int Day, CountryLikeThings Country) : this(Year, Month, Day)
        {
            this.Country = Country;
        }

        /// <summary>
        /// constructor for when the country and city are clear
        /// </summary>
        /// <param name="Year">year of the attempt</param>
        /// <param name="Month">month of the attempt</param>
        /// <param name="Day">day of the attempt</param>
        /// <param name="Country">country where the assassination attempt took place</param>
        /// <param name="City">city where the assassination attempt took place</param>
        public AssassinationAttemptAttribute(int Year, int Month, int Day, CountryLikeThings Country, WorldCities City) : this(Year, Month, Day, Country)
        {
            this.City = City;
        }
    }

    /// <summary>
    /// contains the outcome of a hostage situation
    /// </summary>
    public class HostageOutcomeAttribute : Attribute
    {
        /// <summary>
        /// outcome type
        /// </summary>
        public HostageOutcome Outcome { get; set; }

        /// <summary>
        /// country where the outcome took place (general rule being this is where the transfer away from the hostage-taker took place)
        /// 1. Released body or released alive, this is where the transfer happened
        /// 2. Remains identified: This is where the remains were found
        /// 3. Recovered or rescued: This is where the recovery or rescue tookplace
        /// </summary>
        public CountryLikeThings? Country { get; set; }

        /// <summary>
        /// city where the outcome took place
        /// </summary>
        /// <remarks>see country documentation for the rules around city assignment</remarks>
        public WorldCities? City { get; set; }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="Outcome">outcome of the hostage situation</param>
        public HostageOutcomeAttribute(HostageOutcome Outcome)
        {
            this.Outcome = Outcome;
            this.Country = null;
            this.City = null;
        }

        /// <summary>
        /// constructor for a country
        /// </summary>
        /// <param name="Outcome">outcome of the hostage situation</param>
        /// <param name="Country">country where the outcome took place</param>
        public HostageOutcomeAttribute(HostageOutcome Outcome, CountryLikeThings Country) : this(Outcome)
        {
            this.Country = Country;
        }

        /// <summary>
        /// constructor for a country and city
        /// </summary>
        /// <param name="Outcome">outcome of the hostage situation</param>
        /// <param name="Country">country where the outcome took place</param>
        /// <param name="City">city where the outcome took place</param>
        public HostageOutcomeAttribute(HostageOutcome Outcome, CountryLikeThings Country, WorldCities City) : this (Outcome, Country)
        {
            this.City = City;
        }

    }

    /// <summary>
    /// how a hostage situation ended for a hostage
    /// </summary>
    public enum HostageOutcome
    {
        /// <summary>
        /// the hostage-taker handed over the body of a hostage who died in captivity
        /// </summary>
        ReleasedBody,

        /// <summary>
        /// the hostage-taker freed the hostage alive
        /// </summary>
        ReleasedAlive,

        /// <summary>
        /// remains were identified as the hostage's
        /// </summary>
        RemainsIdentified,

        /// <summary>
        /// the body of a hostage who died in captivity was recovered by force or by search, without being handed over by the hostage-taker
        /// </summary>
        RecoveredBody,

        /// <summary>
        /// the body was recovered, and the hostage had been killed by the forces opposing the hostage-taker (normally the side
        /// trying to free the hostage) rather than by the hostage-taker
        /// </summary>
        RecoveredBodyKilledByOpponentOfHostageTaker,

        /// <summary>
        /// the hostage was freed alive by force, in a rescue operation
        /// </summary>
        RescuedAlive,
    }

    /// <summary>
    /// category of a military rank
    /// </summary>
    public enum MilitaryRankCategory
    {
        /// <summary>
        /// enlisted personnel below the non-commissioned officer ranks
        /// </summary>
        Enlisted,

        /// <summary>
        /// non-commissioned officer
        /// </summary>
        NonCommissionedOfficer,

        /// <summary>
        /// commissioned officer
        /// </summary>
        Officer,
    }

    /// <summary>
    /// category of a military rank (enlisted, non-commissioned officer, officer)
    /// </summary>
    public class MilitaryRankCategoryAttribute : Attribute
    {
        public MilitaryRankCategory Category { get; set; }
        public MilitaryRankCategoryAttribute(MilitaryRankCategory Category)
        {
            this.Category = Category;
        }
    }

    /// <summary>
    /// a Palestinian militant
    /// </summary>
    public class PalestinianMilitantAttribute : Attribute
    {
    }

    /// <summary>
    /// a target who was killed during a war, where it is not known whether they were the target of an assassination
    /// or a casualty of the wider fighting
    /// </summary>
    /// <remarks>
    /// deliberately does not inherit from <see cref="AssassinatedAttribute"/>
    /// </remarks>
    public class KilledButMayHaveBeenWarOrAssassinationCasualtyAttribute : Attribute
    {
        /// <summary>
        /// country where the death took place
        /// </summary>
        public CountryLikeThings? Country { get; set; }

        /// <summary>
        /// city where the death took place
        /// </summary>
        public WorldCities? City { get; set; }

        /// <summary>
        /// constructor for when the country is unknown
        /// </summary>
        public KilledButMayHaveBeenWarOrAssassinationCasualtyAttribute()
        {
            this.Country = null;
            this.City = null;
        }

        /// <summary>
        /// constructor for when the country is known but the city is unclear
        /// </summary>
        /// <param name="Country">country where the death took place</param>
        public KilledButMayHaveBeenWarOrAssassinationCasualtyAttribute(CountryLikeThings Country) : this()
        {
            this.Country = Country;
        }

        /// <summary>
        /// constructor for when the country and city are known
        /// </summary>
        /// <param name="Country">country where the death took place</param>
        /// <param name="City">city where the death took place</param>
        public KilledButMayHaveBeenWarOrAssassinationCasualtyAttribute(CountryLikeThings Country, WorldCities City) : this(Country)
        {
            this.City = City;
        }
    }

    /// <summary>
    /// a target who was killed by the party trying to assassinate them, but not in an assassination
    /// (e.g. killed in a chance encounter rather than a planned strike)
    /// </summary>
    /// <remarks>
    /// deliberately does not inherit from <see cref="AssassinatedAttribute"/> so that it is not treated as an assassination
    /// </remarks>
    public class AssassinatedButNotActuallyAssassinatedAttribute : Attribute
    {
        /// <summary>
        /// country where the death took place
        /// </summary>
        public CountryLikeThings? Country { get; set; }

        /// <summary>
        /// city where the death took place
        /// </summary>
        public WorldCities? City { get; set; }

        /// <summary>
        /// constructor for when the country is unknown
        /// </summary>
        public AssassinatedButNotActuallyAssassinatedAttribute()
        {
            this.Country = null;
            this.City = null;
        }

        /// <summary>
        /// constructor for when the country is known but the city is unclear
        /// </summary>
        /// <param name="Country">country where the death took place</param>
        public AssassinatedButNotActuallyAssassinatedAttribute(CountryLikeThings Country) : this()
        {
            this.Country = Country;
        }

        /// <summary>
        /// constructor for when the country and city are known
        /// </summary>
        /// <param name="Country">country where the death took place</param>
        /// <param name="City">city where the death took place</param>
        public AssassinatedButNotActuallyAssassinatedAttribute(CountryLikeThings Country, WorldCities City) : this(Country)
        {
            this.City = City;
        }
    }

    /// <summary>
    /// a target who was captured alive by the forces pursuing them rather than killed
    /// </summary>
    /// <remarks>
    /// not an assassination or assassination attempt
    /// </remarks>
    public class CapturedAttribute : YearDateAttribute
    {
        /// <summary>
        /// country where the capture took place
        /// </summary>
        public CountryLikeThings Country { get; set; }

        /// <summary>
        /// city where the capture took place, null when it is not reported or the capture took place on a boundary between cities
        /// </summary>
        public WorldCities? City { get; set; }

        /// <summary>
        /// constructor for when the city is not reported or unclear
        /// </summary>
        /// <param name="Year">year of the capture</param>
        /// <param name="Month">month of the capture</param>
        /// <param name="Day">day of the capture</param>
        /// <param name="Country">country where the capture took place</param>
        public CapturedAttribute(int Year, int Month, int Day, CountryLikeThings Country) : base(Year, Month, Day)
        {
            this.Country = Country;
            this.City = null;
        }

        /// <summary>
        /// constructor for when the city is known
        /// </summary>
        /// <param name="Year">year of the capture</param>
        /// <param name="Month">month of the capture</param>
        /// <param name="Day">day of the capture</param>
        /// <param name="Country">country where the capture took place</param>
        /// <param name="City">city where the capture took place</param>
        public CapturedAttribute(int Year, int Month, int Day, CountryLikeThings Country, WorldCities City) : this(Year, Month, Day, Country)
        {
            this.City = City;
        }
    }

    /// <summary>
    /// a person where it has not been confirmed whether they are still alive
    /// </summary>
    public class UnclearIfStillAliveAttribute : Attribute
    {
    }

    /// <summary>
    /// range of how many targets on a list could have survived
    /// </summary>
    /// <remarks>
    /// the low end is the number of targets marked as surviving with an appropriate attribute;
    /// the high end adds the targets marked <see cref="UnclearIfStillAliveAttribute"/>
    /// </remarks>
    public class SurvivorCountRangeAttribute : Attribute
    {
        /// <summary>
        /// number of targets known to have survived
        /// </summary>
        public int Low { get; set; }

        /// <summary>
        /// number of targets who could have survived, counting those whose fate is unconfirmed
        /// </summary>
        public int High { get; set; }

        public SurvivorCountRangeAttribute(int Low, int High)
        {
            this.Low = Low;
            this.High = High;
        }
    }
}
