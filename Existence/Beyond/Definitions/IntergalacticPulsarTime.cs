using Existence.Beyond.Infrastructure;
using Existence.Time;
using System;

namespace Existence.Beyond.Definitions
{
    /// <summary>
    /// version history for intergalactic pulsar time and future related concepts
    /// </summary>
    public enum VersionHistory
    {
        /// <summary>
        /// created
        /// </summary>
        [BeyondObjectVersion(1, 0, 0, 0)]
        [YearDate(2026, 12, 11)]
        IntergalacticPulsarTimeCodeFileUnderVersionControl,

        /// <summary>
        /// add acronym information for new concepts
        /// </summary>
        [BeyondObjectVersion(1, 1, 0, 0)]
        [YearDate(2026, 12, 23)]
        AddUPSAndIPTAndUniformResourceLocatorOrIdentifierAcronyms,
    }

    /// <summary>
    /// Alien civilizations have the ability to synchronize time by using a common visible pulsar
    /// (ideally a highly stable millisecond pulsar). The period of the chosen pulsar would be used as a 
    /// fundamental time unit. A civilization could broadcast time signals by referencing the number of 
    /// pulses after a reference epoch.
    /// 
    /// It is possible to enter a different level of consciousness and use logical and intuitive reasoning
    /// with respect to a hypothetical civilization using such a timekeepting system. This could, for
    /// instance, be used to interpret song lyrics with respect to such a civilization.
    /// </summary>
    internal class IntergalacticPulsarTimeAttribute : Attribute
    {
        public IntergalacticPulsarTimeAttribute()
        {
        }

        /// <summary>
        /// one feature of intergalactic pulsar time communication is an attempt to format lines
        /// of text in consistent width, such as with text in a fixed width font using a fixed
        /// number of characters. This is a communication format used in intergalactic
        /// pulsar time communication mechanisms.
        /// </summary>
        public static class FixedLengthText { }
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
        public static class Pulsar { }
        public static class Time { }
    }

    internal class LinkURX
    {
        public static class Uniform { }
        public static class Resource { }
        public static class LocatorOrIdentifier { }
    }
}
