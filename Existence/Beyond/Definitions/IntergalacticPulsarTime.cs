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
        [BeyondObjectVersion(1, 0, 0, 0)]
        [YearDate(2026, 12, 11)]
        IntergalacticPulsarTimeCodeFileUnderVersionControl,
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
        /// number of characters. Perhaps this is a communication format used in intergalactic
        /// pulsar time communication mechanisms.
        /// </summary>
        public static class FixedLengthText { }
    }
}
