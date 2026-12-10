
using Existence.Time;

namespace Existence.Earth.Countries.UnitedStates
{
    public enum PoliticalParties
    {
        [FirstPastThePostMeansTwoPartySystem]
        Republican,
        [FirstPastThePostMeansTwoPartySystem]
        Democratic,
        /// <summary>
        /// minor but stable
        /// </summary>
        Libertarian,
        /// <summary>
        /// minor but stable
        /// </summary>
        Green,
        /// <summary>
        /// George Wallace's party, which won five states in 1968
        /// </summary>
        AmericanIndependent,
        /// <summary>
        /// the Dixiecrats, Strom Thurmond's party in 1948, which ran as the Democratic Party in four Southern states
        /// </summary>
        StatesRightsDemocratic,
        /// <summary>
        /// Theodore Roosevelt's party in 1912, the Bull Moose Party, and the separate party of the same name Robert
        /// La Follette ran for in 1924
        /// </summary>
        Progressive,
        /// <summary>
        /// the People's Party, the Populists, whose candidate won four states in 1892
        /// </summary>
        Populist,
    }

    public static class PotentialNewStates
    {
        public static class DelicatePoliticalBalancePreventsAddingStatesUnlessFavorsNeitherSide { }
        public static class WashingtonDC
        {
            public static class HaveElectoralCollegeVotes { }
        }
        public static class PuertoRico
        {
            public static class CurrentlyACommonwealth { }

            /// <summary>
            /// Statehood:        620,782 (58.61% of valid votes)
            /// Free Association: 313,259 (29.57% of valid votes)
            /// Independence:     125,171 (11.82% of valid votes)
            /// Invalid votes:     23,141
            /// Blank votes:      181,200
            /// Note: "Commonwealth" was NOT an option for this referendum, caused many voters to return blank/invalid ballots
            /// </summary>
            [YearDate(2024, 11, 5)]
            public static class NonBindingReferendum { }
        }
    }
}
