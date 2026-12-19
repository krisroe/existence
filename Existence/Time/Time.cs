using System;
using Existence.Earth.Alphabet;
using Existence.Earth.FieldsOfStudy.Biology;
using Existence.Earth.War;

namespace Existence.Time
{
    public class TimeChangeMinutesAttribute : TimeMinutesAttribute
    {
        public TimeChangeMinutesAttribute(int Minutes, int Seconds) : base(Minutes, Seconds)
        {
        }
    }

    public class TimeDurationMinutesAttribute : TimeMinutesAttribute
    {
        public TimeDurationMinutesAttribute(int Minutes, int Seconds) : base(Minutes, Seconds)
        {
        }
    }

    public class TimeMinutesAttribute : Attribute
    {
        public int Minutes { get; set; }
        public int Seconds { get; set; }
        public TimeMinutesAttribute(int Minutes, int Seconds)
        {
            this.Minutes = Minutes;
            this.Seconds = Seconds;
        }
    }

    /// <summary>
    /// year according to gregorian / julian numbering / ISO 8601 numbering
    /// </summary>
    public class YearAttribute : Attribute
    {
        public int Year { get; set; }
        public YearAttribute(int Year)
        {
            this.Year = Year;
        }
    }

    public class StartYearAttribute : YearAttribute
    {
        public StartYearAttribute(int Year) : base(Year)
        {
        }
    }

    public class YearRangeAttribute : Attribute
    {
        public int StartYear { get; set; }
        public int EndYear { get; set; }
        public YearRangeAttribute(int StartYear, int EndYear)
        {
            this.StartYear = StartYear;
            this.EndYear = EndYear;
        }
    }

    public class YearListAttribute : Attribute
    {
        public int[] Years { get; set; }
        public YearListAttribute(params int[] Years)
        {
            this.Years = Years;
        }
    }

    public class YearMonthAttribute : Attribute
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public YearMonthAttribute(int Year, int Month)
        {
            this.Year = Year;
            this.Month = Month;
        }
    }

    public enum Seasons
    {
        Winter,
        Fall,
        Spring,
        Summer,
    }

    /// <summary>
    /// used for entities where their death date is known
    /// </summary>
    public class DeathDateUnknownAttribute : Attribute
    {
    }

    public class DeathdateSignificantEventAttribute : Attribute
    {
        public int SignificantEvent { get; set; }
        public DeathdateSignificantEventAttribute(int SignificantEvent)
        {
            this.SignificantEvent = SignificantEvent;
        }
    }

    public class ExecutedAttribute : Attribute
    {
    }

    public class CauseOfDeathAttribute : Attribute
    {
        public CausesOfDeath Cause { get; set; }
        public CauseOfDeathAttribute(CausesOfDeath Cause) 
        {
            this.Cause = Cause;
        }
    }

    public class ProposedCauseOfDeathAttribute : Attribute
    {
        public CausesOfDeath Cause { get; set; }
        public ProposedCauseOfDeathAttribute(CausesOfDeath Cause)
        {
            this.Cause = Cause;
        }
    }

    public enum CausesOfDeath
    {
        /// <summary>
        /// unknown cause of death
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// total brain oxygen deprevation
        /// </summary>
        AnoxicEvent,
        /// <summary>
        /// hit by a car
        /// </summary>
        HitByACar,
        /// <summary>
        /// natural causes
        /// </summary>
        NaturalCauses,
        /// <summary>
        /// blood/oxygen cut off to part of the brain
        /// </summary>
        Stroke,
    }

    public class MissingdateAttribute : YearDateAttribute
    {
        public MissingdateAttribute(int Year, int Month, int Day) : base(Year, Month, Day) { }
    }

    public class ProposedDeathDateAttribute : DeathDateAttribute
    {
        public string Explanation { get; set; }
        public ProposedDeathDateAttribute(int Year, int Month, int Day, string Explanation) : base(Year, Month, Day)
        {
            this.Explanation = Explanation;
        }
    }

    public class ProposedMindDeathDateAttribute : MindDeathDateAttribute
    {
        public ProposedMindDeathDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class ProposedBodyDeathDateAttribute : BodyDeathDateAttribute
    {
        public ProposedBodyDeathDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class DeathDateAttribute : YearDateAttribute
    {
        public Seasons? Season { get; set; }
        public DeathDateAttribute(int Year) : base(Year, 0, 0)
        {

        }
        public DeathDateAttribute(int Year, Seasons Season) : base(Year, 0, 0)
        {
            this.Season = Season;
        }

        public DeathDateAttribute(int Year, int Month) : base(Year, Month, 0) { }

        public DeathDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day) { }
    }

    public class MindDeathDateAttribute : DeathDateAttribute
    {
        public MindDeathDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class BodyDeathDateAttribute : DeathDateAttribute
    {
        public BodyDeathDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    /// <summary>
    /// date a death was first reported, used alongside <see cref="DeathDateAttribute"/> when the death itself can only be placed
    /// less precisely: the death took place on or before this date
    /// </summary>
    /// <remarks>
    /// deliberately does not inherit from <see cref="DeathDateAttribute"/>, so a lookup of the death date does not return it
    /// </remarks>
    public class DeathDateReportedAttribute : YearDateAttribute
    {
        /// <summary>
        /// true when the death took place overnight before the report: either on the report date or on the day before it
        /// </summary>
        public bool Overnight { get; set; }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="Year">year the death was reported</param>
        /// <param name="Month">month the death was reported</param>
        /// <param name="Day">day the death was reported</param>
        /// <param name="Overnight">true when the death took place overnight before the report</param>
        public DeathDateReportedAttribute(int Year, int Month, int Day, bool Overnight = false) : base(Year, Month, Day)
        {
            this.Overnight = Overnight;
        }
    }

    public class ApproximateBirthDateAttribute : BirthDateAttribute
    {
        public ApproximateBirthDateAttribute(int Year) : base(Year, 0, 0)
        {
        }
    }

    public class BirthdateUnknownAttribute : Attribute
    {
    }

    public class BirthDatePreciseAttribute : BirthDateAttribute
    {
        /// <summary>
        /// specifies birthdate
        /// </summary>
        /// <param name="Year">year</param>
        /// <param name="Month">month</param>
        /// <param name="Day">day</param>
        /// <param name="Hour">hour (24 hour clock)</param>
        /// <param name="Minute">minute</param>
        public BirthDatePreciseAttribute(int Year, int Month, int Day, int Hour, int Minute) : base(Year, Month, Day, Hour, Minute) { }
    }

    public class BirthDateAttribute : YearDateAttribute
    {
        public Seasons? Season { get; set; }
        public BirthDateAttribute(int Year) : base(Year) { }

        public BirthDateAttribute(int Year, Seasons Season) : base(Year)
        {
            this.Season = Season;
        }
        public BirthDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day) { }

        protected BirthDateAttribute(int Year, int Month, int Day, int Hour, int Minute) : base(Year, Month, Day, Hour, Minute) { }
    }

    public class BirthDateAttributeWithJulianAndGregorianCalendarsAttribute : Attribute
    {
        public BirthDateAttributeWithJulianAndGregorianCalendarsAttribute(int JulianYear, int JulianMonth, int JulianDay, int GregorianYear, int GregorianMonth, int GregorianDay)
        {
            JulianBirthDate = new BirthDateAttribute(JulianYear, JulianMonth, JulianDay);
            GregorianBirthDate = new BirthDateAttribute(GregorianYear, GregorianMonth, GregorianDay);
        }

        public BirthDateAttribute JulianBirthDate { get; set; }

        public BirthDateAttribute GregorianBirthDate { get; set; }

    }

    public class MarriageAttribute : Attribute
    {
    }

    public class MarriageDateRangeAttribute : YearRangeAttribute
    {
        public MarriageDateRangeAttribute(int StartYear, int EndYear) : base(StartYear, EndYear)
        {

        }
    }

    public class MarriageDateAttribute : YearDateAttribute
    {
        public MarriageDateAttribute(int Year) : base(Year) { }

        public MarriageDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day) { }
    }

    /// <summary>
    /// what finger a wedding ring is worn on
    /// </summary>
    public class WeddingRingFingerAttribute : Attribute
    {
        /// <summary>
        /// wedding ring finger
        /// </summary>
        public Fingers? WeddingRingFinger { get; set; }

        /// <summary>
        /// specifies the wedding ring finger
        /// </summary>
        /// <param name="WeddingRingFinger">wedding ring finger</param>
        public WeddingRingFingerAttribute(Fingers WeddingRingFinger)
        {
            this.WeddingRingFinger = WeddingRingFinger;
        }

        /// <summary>
        /// specifies no wedding ring
        /// </summary>
        public WeddingRingFingerAttribute()
        {
        }
    }

    public class SheGotPregnantTheFirstTimeWeTried : Attribute
    {
    }

    public class DivorcedAttribute : Attribute
    {
        public bool Divorced { get; set; }
        public DivorcedAttribute(bool Divorced)
        {
            this.Divorced = Divorced;
        }
    }

    public class ElectionDateAttribute : YearDateAttribute
    {
        public ElectionDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day) { }
    }

    /// <summary>
    /// the date the officials elected in the election take office
    /// </summary>
    public class PostElectionTakeOfficeDateAttribute : YearDateAttribute
    {
        public PostElectionTakeOfficeDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day) { }
    }

    public class YearDateAttribute : CalendarDateAttribute
    {
        public int Year { get; set; }
        public YearDateAttribute(int Year, int Month, int Day) : base(Month, Day)
        {
            this.Year = Year;
        }
        public YearDateAttribute(int Year) : base()
        {
            this.Year = Year;
        }

        /// <summary>
        /// specifies a date/time to the minute
        /// </summary>
        /// <param name="Year">year</param>
        /// <param name="Month">month</param>
        /// <param name="Day">day</param>
        /// <param name="Hour">hour</param>
        /// <param name="Minute">minute</param>
        public YearDateAttribute(int Year, int Month, int Day, int Hour, int Minute) : base(Month, Day, Hour, Minute)
        {
            this.Year = Year;
        }
    }

    public class StartDateAttribute : YearDateAttribute
    {
        public StartDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class EndDateAttribute : YearDateAttribute
    {
        public EndDateAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class CalendarDateAttribute : Attribute
    {
        public int? Month { get; set; }
        public int? Day { get; set; }
        public int? Hour { get; set; }
        public int? Minute { get; set; }

        public CalendarDateAttribute()
        {
            this.Month = null;
            this.Day = null;
            this.Hour = null;
            this.Minute = null;
        }

        public CalendarDateAttribute(int Month, int Day)
        {
            this.Month = Month;
            this.Day = Day;
            this.Hour = null;
            this.Minute = null;
        }
        public CalendarDateAttribute(int Month, int Day, int Hour, int Minute) : this(Month, Day)
        {
            this.Hour = Hour;
            this.Minute = Minute;
        }
    }

    internal class SpaceTimeContinuum
    {
        internal class Continuum
        {
            public static class Space { }
            public static class Time { }
        }
    }

    internal class LinkURX
    {
        public static class Uniform { }
        public static class Resource { }
        public static class LocatorOrIndentifier { }
    }

    internal class UPS
    {
        public static class U
        {
            public static class United { }
            public static class Universal { }
        }
        public static class P
        {
            public static class Postal { }
            public static class Parcel { }
        }
        public static class Service { }
    }

    internal class IPT
    {
        public static class Intergalactic { }
        public static class P
        {
            public static class Pulsar { }
            public static class Postal { }
            public static class Parcel { }
        }
        public static class Time { }
    }
}
