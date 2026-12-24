
using Existence.Earth.FieldsOfStudy.Mathematics;
using System;

namespace Existence.Earth.Time
{
    /// <summary>
    /// time periods ordered from shorter to longer
    /// </summary>
    public enum TimePeriods
    {
        /// <summary>
        /// seconds
        /// </summary>
        Seconds,
        /// <summary>
        /// minutes
        /// </summary>
        Minutes,
        /// <summary>
        /// hours
        /// </summary>
        Hours,
        /// <summary>
        /// days
        /// </summary>
        Days,
        /// <summary>
        /// months
        /// </summary>
        Months,
        /// <summary>
        /// years
        /// </summary>
        Years,
        /// <summary>
        /// millions of years
        /// </summary>
        MillionsOfYears,
    }

    public class TimePeriodAttribute : Attribute
    {
        public TimePeriods Period { get; set; }
        public TimePeriodAttribute(TimePeriods Period)
        {
            this.Period = Period;
        }
    }

    public static class TimeStatic
    {
        public const int UNKNOWN_TIME_PERIOD = -1;
    }

    public class AgeAttribute : NumberAttribute
    {
        public TimePeriods Period { get; set; }
        public int Age
        {
            get
            {
                return base.Number;
            }
            set
            {
                base.Number = value;
            }
        }
        public AgeAttribute(int Age, TimePeriods Period) : base(Age)
        {
            if (Age < TimeStatic.UNKNOWN_TIME_PERIOD) throw new ArgumentOutOfRangeException(nameof(Age));
            this.Period = Period;
        }
    }

    public class ApproximateAgeInYearsAttribute : Attribute
    {
        public int StartAge { get; set; }
        public int EndAge { get; set; }
        public ApproximateAgeInYearsAttribute(int StartAge, int EndAge)
        {
            if (StartAge < TimeStatic.UNKNOWN_TIME_PERIOD) throw new ArgumentOutOfRangeException(nameof(StartAge));
            if (EndAge < TimeStatic.UNKNOWN_TIME_PERIOD) throw new ArgumentOutOfRangeException(nameof(EndAge));
            this.StartAge = StartAge;
            this.EndAge = EndAge;
        }
        public ApproximateAgeInYearsAttribute(int Age)
        {
            if (Age < TimeStatic.UNKNOWN_TIME_PERIOD) throw new ArgumentOutOfRangeException(nameof(Age));
            StartAge = EndAge = Age;
        }
    }
}
