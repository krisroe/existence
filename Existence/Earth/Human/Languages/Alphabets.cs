using Existence.Earth.Alphabet;
using Existence.Earth.FieldsOfStudy.Mathematics;
using Existence.Earth.Languages;

namespace Existence.Earth.Human.Languages
{
    /// <summary>
    /// Designed in the early 1950s, largely by the linguist Jean-Paul Vinay for ICAO. Words were chosen so that English, French, and
    /// Spanish speakers could all say and recognize them. This is a more interoperable system for military communication than a single language alphabet
    /// 
    /// Relevant organizations:
    /// North Atlantic Treaty Organization (NATO). Developed/adopted the military phonetic alphabet for use among its member nations.
    /// International Telecommunication Union (ITU). Standardized the alphabet for international aviation.
    /// International Maritime Organization (IMO). Standardized its use in international telecommunications.
    /// International Civil Aviation Organization (ICAO). Adopted it for international maritime communications.
    /// 
    /// The ITU and IMO use different words for digits (compound Latinate prefix-number format)
    /// </summary>
    public static class AlphabetNato
    {
        /// <summary>
        /// spelling is purposeful. Speakers of many languages might not know that "ph" is said like "f".
        /// pronounced AL-fah
        /// </summary>
        public static class Alfa { }

        /// <summary>
        /// pronounced BRAH-voh
        /// </summary>
        public static class Bravo { }

        /// <summary>
        /// pronounced CHAR-lee or SHAR-lee (French speakers)
        /// </summary>
        public static class Charlie { }

        /// <summary>
        /// pronounced DELL-tah
        /// </summary>
        public static class Delta { }

        /// <summary>
        /// pronounced ECK-oh
        /// </summary>
        public static class Echo { }

        /// <summary>
        /// pronounced FOKS-trot
        /// </summary>
        public static class Foxtrot { }

        public static class Golf { }

        /// <summary>
        /// pronounced ho-TELL
        /// </summary>
        public static class Hotel { }

        /// <summary>
        /// pronounced IN-dee-ah
        /// </summary>
        public static class India { }

        /// <summary>
        /// Spelling is purposeful. Some French speakers might treat a single final "t" as silent.
        /// pronounced JEW-lee-ETT
        /// </summary>
        public static class Juliett { }

        /// <summary>
        /// pronounced KEY-loh
        /// </summary>
        public static class Kilo { }

        /// <summary>
        /// pronounced LEE-mah
        /// </summary>
        public static class Lima { }

        public static class Mike { }

        /// <summary>
        /// pronounced no-VEM-ber
        /// </summary>
        public static class November { }

        /// <summary>
        /// pronounced OSS-cah
        /// </summary>
        public static class Oscar { }

        /// <summary>
        /// pronounced pah-PAH (French style stress on the last syllable)
        /// Syllable stress is frequently mistaken by English speakers (PAH-pah)
        /// </summary>
        public static class Papa { }

        /// <summary>
        /// pronounced keh-BECK
        /// </summary>
        public static class Quebec { }

        /// <summary>
        /// pronounced ROW-me-oh
        /// </summary>
        public static class Romeo { }

        /// <summary>
        /// pronounced see-AIR-rah
        /// </summary>
        public static class Sierra { }

        /// <summary>
        /// pronounced TANG-go
        /// </summary>
        public static class Tango { }

        /// <summary>
        /// pronounced YOU-nee-form or OO-nee-form
        /// </summary>
        public static class Uniform { }

        /// <summary>
        /// pronounced VIK-tah
        /// </summary>
        public static class Victor { }

        /// <summary>
        /// pronounced WISS-key
        /// </summary>
        public static class Whiskey { }

        /// <summary>
        /// pronounced ECKS-ray
        /// </summary>
        [AlsoKnownAs("X-ray")]
        public static class Xray { }

        /// <summary>
        /// pronounced YANG-key
        /// </summary>
        public static class Yankee { }

        /// <summary>
        /// pronounced ZOO-loo
        /// </summary>
        public static class Zulu { }

        /// <summary>
        /// pronounced ZEE-ro
        /// </summary>
        [Number(0)]
        public static class Zero { }

        [CompoundLatinatePrefixNumber]
        [Number(0)]
        public static class Nadazero { }

        [Number(1)]
        public static class One { }

        [CompoundLatinatePrefixNumber]
        [Number(1)]
        public static class Unaone { }

        [Number(2)]
        public static class Two { }

        [CompoundLatinatePrefixNumber]
        [Number(2)]
        public static class Bissotwo { }

        /// <summary>
        /// Many non-native English speakers pronounce "three" more similarly to "sree". 
        /// To avoid confusion, it is pronounced "tree" (like the tree in a forest), avoiding the th phoneme that does not exist in many languages.
        /// </summary>
        [Number(3)]
        public static class Three { }

        [CompoundLatinatePrefixNumber]
        [Number(3)]
        public static class Terrathree { }

        /// <summary>
        /// pronounced FOW-er, separating the syllables disambiguates from "for" which only has one syllable
        /// </summary>
        [Number(4)]
        public static class Four { }

        [CompoundLatinatePrefixNumber]
        [Number(4)]
        public static class Kartefour { }

        [Number(5)]
        public static class Five { }

        [CompoundLatinatePrefixNumber]
        [Number(5)]
        public static class Pantafive { }

        [Number(6)]
        public static class Six { }

        [CompoundLatinatePrefixNumber]
        [Number(6)]
        public static class Soxisix { }

        /// <summary>
        /// pronounced SEV-en
        /// </summary>
        [Number(7)]
        public static class Seven { }

        [CompoundLatinatePrefixNumber]
        [Number(7)]
        public static class Setteseven { }

        [Number(8)]
        public static class Eight { }

        [CompoundLatinatePrefixNumber]
        [Number(8)]
        public static class Oktoeight { }

        /// <summary>
        /// pronounced NIN-er, adding the letter R prevents confusion with German "nein"
        /// </summary>
        [Number(9)]
        public static class Nine { }

        [CompoundLatinatePrefixNumber]
        [Number(9)]
        public static class Novenine { }

        /// <summary>
        /// pronounced HUN-dred
        /// </summary>
        [Number(100)]
        public static class Hundred { }

        /// <summary>
        /// pronounced TOU-sand, with the same replaced phoneme as <see cref="Three"/>
        /// </summary>
        [Number(1000)]
        public static class Thousand { }

        /// <summary>
        /// pronounced DAY-see-mal, the United States Federal Aviation Administration uses "point" instead. This represents a decimal point
        /// in a number such as a frequency.
        /// </summary>
        public static class Decimal { }
    }
}
