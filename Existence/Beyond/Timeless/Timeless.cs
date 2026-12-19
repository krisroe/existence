using Existence.Beyond.Infrastructure;
using Existence.Beyond.JudgmentDay;
using Existence.Earth;
using Existence.Earth.Alphabet;
using Existence.Earth.Code;
using Existence.Earth.Countries;
using Existence.Earth.Countries.UnitedStates;
using Existence.Earth.FieldsOfStudy.Mathematics;
using Existence.Earth.Human;
using Existence.Earth.Human.People;
using Existence.Earth.Human.Personal;
using Existence.Earth.Human.Politics;
using Existence.Earth.Religions;
using Existence.Earth.Time;
using Existence.Logic;
using Existence.Personal;
using Existence.Personal.Infrastructure;
using Existence.Song;
using Existence.Time;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Existence.Beyond.Timeless
{
    internal class Timeless
    {
        private enum VersionHistory
        {
            /// <summary>
            /// first try. Set immutable characteristics, repository structure, last name,
            /// first nuclear family information. Note: There is not actually a contradiction
            /// involving my favorite color even though it looks that way.
            /// </summary>
            [BeyondObjectVersion(1, 0, 0, 0)]
            [PersonalFirst("Timeless Information")]
            [YearDate(2025, 3, 7)]
            Created,

            [BeyondObjectVersion(1, 1, 0, 0)]
            [YearDate(2025, 3, 8)]
            ReworkSexEnum,

            [BeyondObjectVersion(1, 2, 0, 0)]
            [YearDate(2025, 3, 10)]
            AddMyMothersMindAndBodyDeathDates,

            [BeyondObjectVersion(1, 3, 0, 0)]
            [YearDate(2025, 3, 10)]
            AddMothersPetGraveyardWithPersonalOwnership,

            /// <summary>
            /// restructure into self and humanity sections
            /// Add precise birth date/city/name information (evidence I am not any pope)
            /// Add I am the pope song I created and own with timeless purpose
            /// add second nuclear family
            /// </summary>
            [BeyondObjectVersion(2, 0, 0, 0)]
            [YearDate(2025, 3, 22)]
            IAmThePopeRelatedChanges,

            /// <summary>
            /// add generic self, change interesting humans to relevant humans
            /// </summary>
            [BeyondObjectVersion(3, 0, 0, 0)]
            [YearDate(2025, 3, 22)]
            AddGenericSelf,

            /// <summary>
            /// internalize, add timeless pet graveyard and pet house
            /// </summary>
            [BeyondObjectVersion(4, 0, 0, 0)]
            [YearDate(2025, 3, 24)]
            AddPetHouse,

            /// <summary>
            /// reorganize static data (more timeless) and nonstatic data (less timeless)
            /// instantiate my mother's pet graveyard and pet house
            /// </summary>
            [BeyondObjectVersion(4, 1, 0, 0)]
            [YearDate(2025, 3, 25)]
            PetHouseStaticVsNonStaticData,

            /// <summary>
            /// new version because of family unit reorganization
            /// </summary>
            [BeyondObjectVersion(5, 0, 0, 0)]
            [YearDate(2025, 3, 28)]
            SingleParentFamilyUnitAddEmployersAddShortNameAndPoliticalPhilosophy,

            [BeyondObjectVersion(5, 1, 0, 0)]
            [YearDate(2025, 3, 30)]
            UsePreciseBirthDateObject,

            [BeyondObjectVersion(5, 2, 0, 0)]
            [YearDate(2025, 4, 5)]
            AddJudgableReligions,

            [BeyondObjectVersion(5, 3, 0, 0)]
            [YearDate(2025, 4, 6)]
            AddChoirDirectorsAndArrangements,

            [BeyondObjectVersion(5, 4, 0, 0)]
            [YearDate(2025, 4, 6)]
            MarkChoirDirectorsAsChurchChoirDirectors,

            [BeyondObjectVersion(5, 5, 0, 0)]
            [YearDate(2025, 4, 12)]
            HumanityCalendars,

            [BeyondObjectVersion(5, 6, 0, 0)]
            [YearDate(2025, 4, 13)]
            HumanityLunisolarCalendar,

            [BeyondObjectVersion(5, 7, 0, 0)]
            [YearDate(2025, 4, 17)]
            HumanityReligionLevelOneAbrahamic,

            [BeyondObjectVersion(5, 8, 0, 0)]
            [YearDate(2025, 5, 8)]
            JesusIsDistinctFromThePopeAndI,

            [BeyondObjectVersion(5, 9, 0, 0)]
            [YearDate(2025, 5, 12)]
            TwoWorkplacesDetails,

            [BeyondObjectVersion(5, 9, 1, 0)]
            [YearDate(2026, 10, 20)]
            CapitalizationFixForBirthdatePreciseAttributeNowBirthDatePrecise,

            /// <summary>
            /// I got overzealous here and made some rash changes to versioned files
            /// </summary>
            [BeyondObjectVersion(5, 9, 2, 0)]
            [YearDate(2026, 10, 22, Hour: 18, Minute: 46)]
            PoliticalPhilosophiesAttributeAndPoliticalPhilosophiesAndPoliticalPhilosophiesFlagsEnumerationsChangedNamespace,

            /// <summary>
            /// I got overzealous here and made some rash changes to versioned files
            /// </summary>
            [BeyondObjectVersion(6, 0, 0, 0)]
            [YearDate(2026, 10, 22, Hour: 19, Minute : 27)]
            FixTestPetHouseUnitTest,

            [BeyondObjectVersion(7, 0, 0, 0)]
            [YearDate(2026, 10, 23)]
            FourFavoriteNumbersAndNoTattoosForSelf,

            [BeyondObjectVersion(7, 0, 1, 0)]
            [YearDate(2026, 10, 25)]
            RenameHumanGenderToGender,

            [BeyondObjectVersion(7, 1, 0, 0)]
            [YearDate(2026, 10, 28, Hour: 20, Minute: 20)]
            EnumerateHumanFathersSiblings,

            [Explanation("Backdated explanation for my generic human mother's number range for male and female sibilings")]
            [Explanation("Add generic human father's number range for male and female siblings (ibid and second brother has timeless-relevant interaction)")]
            [Explanation("Mother as single parent phase is missing a Me (I don't think I intended a female me to be a possibility)")]
            [Explanation("Mother was secondary undocumented owner of pet graveyard since added to timeless, now switched to primary owner with me secondary")]
            [BeyondObjectVersion(7, 2, 0, 0)]
            [YearDate(2026, 10, 28, Hour: 20, Minute: 53)]
            AddMaleAndFemaleSiblingCountsForMyGenericHumanSelfsFather,

            [Explanation("Placed judgable religions next to political philosophy")]
            [Explanation("Simplified sex and gender to use combined sex+gender attribute")]
            [Explanation("Added musical instrument of piano to generic and primary human selfs")]
            [Explanation("Added musical instrument of piano to myself and sibling in first family unit")]
            [Explanation("Added musical instruments of clarinet and piano to myself in second family unit")]
            [Explanation("Added musical instrument of percussion to my sister in second family unit")]
            [Explanation("Added musical instruments of clarinet and piano to my children first family unit")]
            [BeyondObjectVersion(7, 3, 0, 0)]
            [YearDate(2026, 11, 18)]
            AddMusicalInstruments,

            [BeyondObjectVersion(7, 4, 0, 0)]
            [YearDate(2026, 12, 18)]
            AddTaylorSwiftToEnumeratedPeopleAndCorrectCapitalizationOfMindDeathDateAndBodyDeathDateAttributes,
        }

        /// <summary>
        /// static constructor
        /// </summary>
        static Timeless()
        {
            new MyMothersPetGraveyard();
            new PetHouse();
        }

        [HumanSpeciesType(HomoSpecies.HomoSapiens)]
        [Archetypes(Archetypes.Programmer)]
        [PoliticalPhilosophies(PoliticalPhilosophies.Libertarian)]
        [JudgableReligions((int)WorldReligions.Atheism, (int)WorldReligions.MyPersonalReligion, (int)ChristianDenominations.LutheranELCA)]
        [MusicalInstrument(MusicalInstruments.Piano)]
        [FavoriteColor(KnownColor.Transparent)]
        [FavoriteNumbers(24865, 4, 22, 9501)]
        [SexAndGender(Sexes.Male)]
        [BirthDatePrecise(1980, 12, 6, 12, 53)]
        [Birthplace((int)CountryLikeThings.UnitedStates, (int)USCities.WisconsinMadison)]
        [ShortName("Chris Rowe")]
        [BirthName("Christopher Scott Rowe")]
        [HasTattoo(false)]
        public class HumanSelf
        {
            public const int YEAR_Z_DEVIATION = 2024;

            [SourceCodeRepositoryUser(CloudRepositoryGitProvider.GitHub, "krisroe")]
            public static class Repositories
            {
                [RepositoryName("existence")]
                public static class Existence { }

                [RepositoryName("musicnotes")]
                public static class Music { }
            }

            [LastName("Rowe")]
            public static class FamilyUnits
            {
                [MarriageDate(1976, 6, 26)]
                [FamilyUnit(FamilyUnitType.NuclearFamily)]
                [Religion((int)ChristianDenominations.Lutheran)]
                public static class v1
                {
                    [BirthDate(1952, 2, 18)]
                    [MindDeathDate(2024, 7, 21)]
                    [BodyDeathDate(2024, 7, 21)]
                    public class Mother
                    {
                        public static class SiblingsByAgeDescending
                        {
                            public static class Mother { }
                            public static class Sister1 { }
                            public static class Brother { }
                            public static class Sister2 { }
                        }
                    }

                    [FavoriteColor(KnownColor.Green)]
                    [BirthDate(1952, 7, 4)]
                    public class Father
                    {
                        public static class SiblingsByAgeDescending
                        {
                            public static class Brother1 { }
                            public static class Father { }
                            public static class Sister1 { }
                            public static class Brother2 { }
                            public static class Sister2 { }
                            public static class Brother3 { }
                            public static class Sister3 { }
                            public static class Sister4 { }
                        }
                    }

                    [FavoriteColor(KnownColor.Red)]
                    [MusicalInstrument(MusicalInstruments.Piano)]
                    public class Brother { }

                    [BirthDate(1982, 12, 31)]
                    [MusicalInstrument(MusicalInstruments.Piano)]
                    public class Sister { }
                }

                [FamilyUnit(FamilyUnitType.SingleParentFamily)]
                public class v2
                {
                    public class Mother { }
                    [Description("Financial Support, Regular Visitation")]
                    public class Father { }

                    [PoliticalPhilosophies(PoliticalPhilosophies.Conservative, PoliticalPhilosophies.Libertarian)]
                    [MusicalInstruments(MusicalInstruments.Clarinet, MusicalInstruments.Piano)]
                    public class Brother { }

                    [MusicalInstrument(MusicalInstruments.Percussion)]
                    public class Sister { }
                }

                [MarriageDate(2007, 4, 28)]
                [FamilyUnit(FamilyUnitType.NuclearFamily)]
                [Religion((int)ChristianDenominations.Episcopal)]
                public static class v3
                {
                    [BirthDate(1973, 7, 18)]
                    [Sex(Sexes.Female)]
                    public class Spouse1 { }

                    [Arrangement(ImportantSongs.WadeInTheWater, ArrangementType.SoloVoiceAndPiano)]
                    public class Spouse2 { }

                    [BirthDate(2011, 6, 28)]
                    [MusicalInstrument(MusicalInstruments.Piano)]
                    public class Sister { }

                    [BirthDate(2013, 4, 11)]
                    [MusicalInstrument(MusicalInstruments.Clarinet)]
                    public class Brother { }
                }
            }

            public static class ChurchChoirDirectors
            {
                [ChoirType(ChoirType.Childrens)]
                [Sex(Sexes.Female)]
                public static class v1 { }

                [ChoirType(ChoirType.Adult)]
                [Sex(Sexes.Male)]
                public static class v2 { }

                [ChoirType(ChoirType.Adult)]
                [Sex(Sexes.Male)]
                public static class v3 { }

                [ChoirType(ChoirType.Adult)]
                [Arrangement(ImportantSongs.CanticleOfTheTurning, ArrangementType.SATBVoiceAndPiano)]
                [Sex(Sexes.Female)]
                public static class v4 { }
            }

            public static class Employers
            {
                [StartDate(2003, 5, 5)]
                public static class EpicSystemsCorporation { }

                [AlsoKnownAs("Paradigm")]
                [StartDate(2008, 2, 21)]
                public static class WTSParadigm { }
            }

            public class Songs
            {
                [TimelessPurpose("Detect/validate truth/untruth")]
                [Owners((int)PeopleEnumerated.RoweChris)]
                [Creators((int)PeopleEnumerated.RoweChris)]
                public class IAmThePope { }
            }
        }

        [TruthClassification(TruthClassification.Nonfictional)]
        [Description("Pet Graveyard for Pets My Mother Took Care of")]
        [Owners(2025, 3, 10, 2026, 10, 28, (int)FamilyMembersGeneric.Myself, (int)FamilyMembersGeneric.MyMother)]
        [Owners(2026, 10, 28, int.MaxValue, 0, 0, (int)FamilyMembersGeneric.MyMother, (int)FamilyMembersGeneric.Myself)]
        [GoalOwner((int)FamilyMembersGeneric.MyMother)]
        public class MyMothersPetGraveyard
        {
            public List<Pet> FinalRestingPlacePets;
            public MyMothersPetGraveyard()
            {
                FinalRestingPlacePets = new List<Pet>() //death order
                {
                    PetHouse.NonFictionalPetMapping[PetHouse.SPIKE_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.PRINCE_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.TEDDY_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.TIGGER_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.SNOWBALL_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.GRETEL_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.ELSIE_NAME],
                    PetHouse.NonFictionalPetMapping[PetHouse.SNOWFLAKE_NAME]
                };
            }
        }

        [BeyondOwner((int)FamilyMembersGeneric.Myself)]
        [TruthClassification(TruthClassification.Fictional)]
        [Description("Comic Strip with Former Family Pets as Characters")]
        [FloatingTimeline(1990)]
        [HumanOwner((int)FamilyMembersGeneric.MyFirstbornChild)]
        public class PetHouse
        {
            //pet house order
            public const string ELSIE_NAME = "Elsie";
            public const string SNOWFLAKE_NAME = "Snowflake";
            public const string TIGGER_NAME = "Tigger";
            public const string GRETEL_NAME = "Gretel";
            public const string SNOWBALL_NAME = "Snowball";
            public const string TED_NAME = "Ted";
            public const string TEDDY_NAME = "Teddy";
            public const string PRINCE_NAME = "Prince";
            public const string SPIKE_NAME = "Spike";

            public static string[] PETHOUSE_MAIN_CHARACTER_ORDER = new string[]
            {
                ELSIE_NAME,
                SNOWFLAKE_NAME,
                TIGGER_NAME,
                GRETEL_NAME,
                SNOWBALL_NAME,
                TED_NAME,
                PRINCE_NAME,
                SPIKE_NAME
            };
            public static string[] PETHOUSE_ORIGIN_SONG_PET_ORDER = new string[]
            {
                ELSIE_NAME,
                TED_NAME,
                SNOWFLAKE_NAME,
                SNOWBALL_NAME,
                TIGGER_NAME,
                GRETEL_NAME,
                PRINCE_NAME
            };

            /// <summary>
            /// mapping from pet name to fictional pet version
            /// </summary>
            public static readonly Dictionary<string, Pet> FictionalPetMapping;

            /// <summary>
            /// mapping from pet name to nonfictional pet version
            /// </summary>
            public static readonly Dictionary<string, Pet> NonFictionalPetMapping;

            /// <summary>
            /// pet house litters (mother and litter members)
            /// </summary>
            public static readonly List<Tuple<Pet, List<Pet>>> LittersMotherAndKittens;

            /// <summary>
            /// primary origin song
            /// </summary>
            public static readonly TimelessSongEvent InspirationalOriginSongPrimary;

            /// <summary>
            /// secondary origin songs
            /// </summary>
            public static readonly List<TimelessSongEvent> InspirationalSongSecondary;

            /// <summary>
            /// mapping from origin songs to pets
            /// </summary>
            static readonly Dictionary<TimelessSongEvent, List<Pet>> SongsToPets;

            /// <summary>
            /// main character pets
            /// </summary>
            public List<Pet> MainCharacterPets { get; set; }

            private static void HandlePetHousePet(TruthClassification truthClass, Tuple<string, string, string, Sexes, int?, PetTypes> petInfo, List<Pet> fictionalLitter, List<Pet> nonfictionalLitter)
            {
                string n = petInfo.Item1;
                Pet p = new Pet(petInfo.Item1, petInfo.Item6, truthClass);
                if (n == TED_NAME) p.Names.Add(TEDDY_NAME);
                Dictionary<string, Pet> mapping;
                List<Pet> litter;
                if (truthClass == TruthClassification.Fictional)
                {
                    mapping = FictionalPetMapping;
                    litter = fictionalLitter;
                }
                else
                {
                    mapping = NonFictionalPetMapping;
                    litter = nonfictionalLitter;
                }
                foreach (string nextName in p.Names)
                {
                    mapping[n] = p;
                }
                if (petInfo.Item5.HasValue) //only the child kittens have birth year specified
                {
                    p.BirthYear = 1990;
                    litter.Add(p);
                }
                if (n == SNOWBALL_NAME)
                {
                    p.EyeColors = [PetEyeColors.Blue, PetEyeColors.Green];
                }
                else if (n == TED_NAME)
                {
                    p.CatchPhrase = "What was that noise?";
                }
            }

            /// <summary>
            /// static constructor
            /// </summary>
            static PetHouse()
            {
                InspirationalOriginSongPrimary = new TimelessSongEvent(TimelessStatic.TO_BE_DETERMINED, (int)FamilyMembersGeneric.Myself);
                InspirationalSongSecondary = new List<TimelessSongEvent>()
                {
                    new TimelessSongEvent(TimelessStatic.TO_BE_DETERMINED, (int)FamilyMembersGeneric.Myself),
                    new TimelessSongEvent(TimelessStatic.TO_BE_DETERMINED, (int)FamilyMembersGeneric.Myself),
                };
                SongsToPets = new Dictionary<TimelessSongEvent, List<Pet>>();
                FictionalPetMapping = new Dictionary<string, Pet>(8);
                NonFictionalPetMapping = new Dictionary<string, Pet>(8);
                List<Tuple<string, string, string, Sexes, int?, PetTypes>> petInfo = new List<Tuple<string, string, string, Sexes, int?, PetTypes>>()
                {
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.ELSIE_NAME, "Fatness", "Fatness, eats refrigerators and restaurants", Sexes.Female, 1990, PetTypes.Cat),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.SNOWFLAKE_NAME, "Chased human hands causing falls off table", "Makes Potions, time travel, steals Ted's food", Sexes.Female, 1990, PetTypes.Cat),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.TIGGER_NAME, "Temporarily escaped the house", "Drives impossibly fast, friendly", Sexes.Female, 1990, PetTypes.Cat),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.GRETEL_NAME, "Red spot", "Smart, mathematical talent, red spot", Sexes.Female, 1990, PetTypes.Cat),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.SNOWBALL_NAME, "Odd-eyed", "Cooks healthy", Sexes.Female, null, PetTypes.Cat),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.TED_NAME, "Confused", "Confused, stupid, becomes smart when defending food from Snowflake", Sexes.Male, null, PetTypes.Dog),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.PRINCE_NAME, "Looked like a prince with blanket around neck", "Painfully colorful wardrobe", Sexes.Male, null, PetTypes.Dog),
                    new Tuple<string, string, string, Sexes, int?, PetTypes>(PetHouse.SPIKE_NAME, string.Empty, "Curmudgeonly", Sexes.Male, null, PetTypes.Cat)
                };
                List<Pet> fictionalLitter = new List<Pet>();
                List<Pet> nonFictionalLitter = new List<Pet>();
                foreach (var nextPet in petInfo)
                {
                    HandlePetHousePet(TruthClassification.Fictional, nextPet, fictionalLitter, nonFictionalLitter);
                    HandlePetHousePet(TruthClassification.Nonfictional, nextPet, fictionalLitter, nonFictionalLitter);
                }
                LittersMotherAndKittens = new List<Tuple<Pet, List<Pet>>>(2)
                {
                    new Tuple<Pet, List<Pet>>(FictionalPetMapping[PetHouse.SNOWBALL_NAME], fictionalLitter),
                    new Tuple<Pet, List<Pet>>(NonFictionalPetMapping[PetHouse.SNOWBALL_NAME], nonFictionalLitter),
                };
                List<Pet> pets = SongsToPets[InspirationalOriginSongPrimary] = new List<Pet>();
                foreach (string n in PETHOUSE_ORIGIN_SONG_PET_ORDER)
                {
                    pets.Add(NonFictionalPetMapping[n]);
                }
                SongsToPets[InspirationalSongSecondary[0]] = new List<Pet>()
                {
                    NonFictionalPetMapping[ELSIE_NAME],
                };
                SongsToPets[InspirationalSongSecondary[1]] = new List<Pet>()
                {
                    NonFictionalPetMapping[TED_NAME],
                };
            }

            /// <summary>
            /// instance constructor
            /// </summary>
            public PetHouse()
            {
                MainCharacterPets = new List<Pet>();
                foreach (string n in PETHOUSE_MAIN_CHARACTER_ORDER)
                {
                    MainCharacterPets.Add(FictionalPetMapping[n]);
                }
            }
        }

        [HumanSpeciesType(HomoSpecies.HomoSapiens)]
        [Archetypes(Archetypes.Programmer)]
        [FavoriteColor(KnownColor.Transparent)]
        [PoliticalPhilosophies(PoliticalPhilosophies.Libertarian)]
        [JudgableReligions((int)WorldReligions.Atheism, (int)WorldReligions.MyPersonalReligion, (int)WorldReligions.Christianity)]
        [FavoriteNumberRange(1, 20000, 29999)]
        [SecondFavoriteNumber(4)]
        [ThirdFavoriteNumber(22)]
        [FavoriteNumberRange(4, 9000, 9999)]
        [SexAndGender(Sexes.Male)]
        [MusicalInstrument(MusicalInstruments.Piano)]
        public class GenericHumanSelf
        {
            public static class FamilyUnits
            {
                [Marriage]
                [FamilyUnit(FamilyUnitType.NuclearFamily)]
                [Religion((int)WorldReligions.Christianity)]
                public class example1
                {
                    /// <summary>
                    /// 0 female and 0 male siblings would have led to completely different situation
                    /// </summary>
                    [FemaleSiblingCount(1, 2)]
                    [MaleSiblingCount(1, 1)]
                    [Sex(Sexes.Female)]
                    public class Parent1 { }

                    /// <summary>
                    /// male sibling #2 has timeless-relevant interaction
                    /// </summary>
                    [FemaleSiblingCount(1, 4)]
                    [MaleSiblingCount(2, 3)]
                    [Sex(Sexes.Male)]
                    public class Parent2 { }

                    [FavoriteColor(KnownColor.Red)]
                    [FemaleSiblingCount(1, 1)]
                    [MaleSiblingCount(0, 0)]
                    [Me]
                    public class Brother { }
                }

                public static class example2
                {
                    public class Mother { }
                    [Description("Financial Support, Regular Visitation")]
                    public class Father { }
                    [PoliticalPhilosophyFlags(PoliticalPhilosophiesFlags.Liberal | 
                                              PoliticalPhilosophiesFlags.Conservative |
                                              PoliticalPhilosophiesFlags.Libertarian)]
                    [Me]
                    public class Brother { }
                    public class Sister { }
                }

                [MarriageDateRange(Humanity.YEAR_OF_FIRST_NATION_DE_JURE_LEGAL_HOMOSEXUAL_MARRIAGE,
                                   HumanSelf.YEAR_Z_DEVIATION)]
                [FamilyUnit(FamilyUnitType.NuclearFamily)]
                [Religion((int)WorldReligions.Christianity)]
                public static class example3
                {
                    public class SpouseOlder { }

                    [Me]
                    [Arrangement(ImportantSongs.WadeInTheWater, ArrangementType.SoloVoiceAndPiano)]
                    public class SpouseYounger { }

                    [Sex(Sexes.Female)]
                    public class SiblingOlder { }

                    [Sex(Sexes.Male)]
                    public class SiblingYounger { }
                }
            }

            public static class ChurchChoirDirectors
            {
                [Arrangement(ImportantSongs.CanticleOfTheTurning, ArrangementType.SATBVoiceAndPiano)]
                [Sex(Sexes.Female)]
                public static class example1 { }
            }

            public static class Employers
            {
                [WorkplaceTypes(WorkplaceType.Technology, WorkplaceType.Medical)]
                public static class example1 { }

                [WorkplaceTypes(WorkplaceType.Technology, WorkplaceType.NonMedical)]
                public static class example2 { }
            }
        }

        [DistinctHumans(RelevantHumans.Self, RelevantHumans.ThePope, RelevantHumans.Jesus)]
        public class Humanity
        {
            public const int YEAR_OF_FIRST_NATION_DE_JURE_LEGAL_HOMOSEXUAL_MARRIAGE = 2001;

            public class Levels
            {
                public class v1
                {
                    public static WorldReligions[] Religions = [WorldReligions.Abrahamic];
                }
            }

            public class PrimaryCalendars
            {
                public const Calendars CIVIL = Calendars.ISO8601;
                public const Calendars SOLAR = Calendars.Gregorian;
                public const Calendars LUNAR = Calendars.Hijri;
                public const Calendars LUNISOLAR = Calendars.Hebrew;
            }

            public class TimeWaypoints
            {
                [YearDate(-1830, 7, 12)]
                [Description("Heliacal rising of Sirius observed in Egypt")]
                public class v1 { }

                [YearDate(-45, 1, 1)]
                [Description("Julian calendar took effect")]
                public class v2 { }

                [YearRange(-6, -4)]
                [Description("Birth of Jesus Christ")]
                public class v3 { }

                [YearDate(632, 6, 11)]
                [Description("Death of Mohammed")]
                public class v4 { }
            }
        }
    }

    /// <summary>
    /// indicates two humans are distinct
    /// </summary>
    public class DistinctHumansAttribute : Attribute
    {
        public RelevantHumans[] Humans { get; set; }
        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="Humans">interesting humans</param>
        public DistinctHumansAttribute(params RelevantHumans[] Humans)
        {
            this.Humans = Humans;
        }
    }

    /// <summary>
    /// interesting humans
    /// </summary>
    public enum RelevantHumans
    {
        /// <summary>
        /// myself
        /// </summary>
        Self = 0,
        /// <summary>
        /// the pope
        /// </summary>
        ThePope = 1,
        /// <summary>
        /// Jesus Christ
        /// </summary>
        Jesus = 2,
        /// <summary>
        /// Taylor Swift
        /// </summary>
        TaylorSwift = 3,
    }
}