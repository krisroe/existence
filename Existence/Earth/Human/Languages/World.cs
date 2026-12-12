using System;
using Existence.Earth.Alphabet;
using Existence.Earth.Countries;
using Existence.Earth.Human;
using Existence.Time;

namespace Existence.Earth.Languages
{
    public enum OfficialLanguageContext
    {
        UnitedNations,
        Vatican,
    }

    public class OfficialLanguageOfAttribute : Attribute
    {
        public OfficialLanguageContext[] Contexts { get; set; }
        public OfficialLanguageOfAttribute(params OfficialLanguageContext[] Contexts)
        {
            this.Contexts = Contexts;
        }
    }

    /// <summary>
    /// the kind of law that makes a language official
    /// </summary>
    /// <remarks>
    /// a law counts when it calls the language the official, principal, national, or state language,
    /// national and state only count when no other language is made official alongside it.
    /// </remarks>
    public enum OfficialLanguageLawSource
    {
        Constitution,

        /// <summary>
        /// the national constitution does not specify, but the constitutions of the country's sub-entities do
        /// </summary>
        ConstitutionSubEntity,

        /// <summary>
        /// a previous constitution that was suspended or replaced without a legitimate successor specifying official languages, e.g. afghanistan's 2004 constitution
        /// </summary>
        ConstitutionPrevious,

        /// <summary>
        /// no single codified constitution, the language is set by a law with constitutional standing, e.g. israel's basic laws
        /// </summary>
        ConstitutionUncodified,

        /// <summary>
        /// ordinary law passed by a legislature
        /// </summary>
        Statute,

        /// <summary>
        /// no law declares the language official, but procedural codes (administrative, court) require proceedings to be conducted in it
        /// </summary>
        ProceduralRequirement,
    }

    /// <summary>
    /// can be applied more than once when official languages come from different sources, e.g. India: Hindi (constitution), English (statute)
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class OfficialLanguageByLawAttribute : Attribute
    {
        public OfficialLanguageLawSource Source { get; set; }
        public WorldLanguages Language { get; set; }
        public OfficialLanguageByLawAttribute(OfficialLanguageLawSource Source, WorldLanguages Language)
        {
            this.Source = Source;
            this.Language = Language;
        }
    }

    /// <summary>
    /// the language is given official status by law, without being the sole or main official language
    /// e.g. dependencies (<see cref="Countries.ExecutivePowerTypes.Dependency"/>) and new zealand (māori)
    /// for more than one language, see <see cref="OfficialStatusLanguagesByLawAttribute"/>
    /// </summary>
    public class OfficialStatusLanguageByLawAttribute : Attribute
    {
        public OfficialLanguageLawSource Source { get; set; }
        public WorldLanguages Language { get; set; }
        public OfficialStatusLanguageByLawAttribute(OfficialLanguageLawSource Source, WorldLanguages Language)
        {
            this.Source = Source;
            this.Language = Language;
        }
    }

    /// <summary>
    /// the languages are given official status by law, without being the sole or main official languages
    /// e.g. kosovo (turkish, bosnian, romani)
    /// </summary>
    public class OfficialStatusLanguagesByLawAttribute : Attribute
    {
        public OfficialLanguageLawSource Source { get; set; }
        public WorldLanguages[] Languages { get; set; }
        public OfficialStatusLanguagesByLawAttribute(OfficialLanguageLawSource Source, params WorldLanguages[] Languages)
        {
            this.Source = Source;
            this.Languages = Languages;
        }
    }

    public class OfficialLanguagesByLawAttribute : Attribute
    {
        public OfficialLanguageLawSource Source { get; set; }
        public WorldLanguages[] Languages { get; set; }
        public OfficialLanguagesByLawAttribute(OfficialLanguageLawSource Source, params WorldLanguages[] Languages)
        {
            this.Source = Source;
            this.Languages = Languages;
        }
    }

    /// <summary>
    /// languages the government works in, where no language is designated as official
    /// </summary>
    public class GovernmentWorkingLanguagesAttribute : Attribute
    {
        public WorldLanguages[] Languages { get; set; }
        public GovernmentWorkingLanguagesAttribute(params WorldLanguages[] Languages)
        {
            this.Languages = Languages;
        }
    }

    /// <summary>
    /// no main official language at the national level, MainLanguages are those used by at least 10% of the population
    /// other languages can still have official status, see <see cref="OfficialStatusLanguageByLawAttribute"/>
    /// </summary>
    public class NoOfficialLanguageByLawAttribute : Attribute
    {
        public WorldLanguages[] MainLanguages { get; set; }
        public NoOfficialLanguageByLawAttribute(params WorldLanguages[] MainLanguages)
        {
            this.MainLanguages = MainLanguages;
        }
    }

    /// <summary>
    /// rough percentages are comprehension of recorded speech or written text, ~70-85% (speech) is the usual line between dialect and separate language
    /// </summary>
    public enum LevelOfIntelligibility
    {
        /// <summary>
        /// 90%+, converse freely, differences are accent, some vocabulary, spelling
        /// </summary>
        Full,

        /// <summary>
        /// 70-90%, conversation works with some effort or adjustment
        /// </summary>
        High,

        /// <summary>
        /// 40-70%, get the gist but miss detail
        /// </summary>
        Partial,

        /// <summary>
        /// under 40%, isolated words and cognates only
        /// </summary>
        Limited,
    }

    /// <summary>
    /// speakers of this language understand the spoken Languages at Level
    /// one directional, symmetric pairs carry the attribute on both languages
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class MutuallyIntelligibleSpokenWithAttribute : Attribute
    {
        public LevelOfIntelligibility Level { get; set; }
        public WorldLanguages[] Languages { get; set; }
        public MutuallyIntelligibleSpokenWithAttribute(LevelOfIntelligibility Level, params WorldLanguages[] Languages)
        {
            this.Level = Level;
            this.Languages = Languages;
        }
    }

    /// <summary>
    /// readers of this language written in Script understand the Languages written in the same Script at Level
    /// one directional, symmetric pairs carry the attribute on both languages
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class MutuallyIntelligibleWrittenWithAttribute : Attribute
    {
        public WritingScripts Script { get; set; }
        public LevelOfIntelligibility Level { get; set; }
        public WorldLanguages[] Languages { get; set; }
        public MutuallyIntelligibleWrittenWithAttribute(WritingScripts Script, LevelOfIntelligibility Level, params WorldLanguages[] Languages)
        {
            this.Script = Script;
            this.Level = Level;
            this.Languages = Languages;
        }
    }

    /// <summary>
    /// readers of this language written in Script understand this same language written in the other Scripts at Level
    /// mostly a matter of whether readers are taught the other scripts, rather than how close the scripts are
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class MutuallyIntelligibleWrittenAcrossScriptsAttribute : Attribute
    {
        public WritingScripts Script { get; set; }
        public LevelOfIntelligibility Level { get; set; }
        public WritingScripts[] Scripts { get; set; }
        public MutuallyIntelligibleWrittenAcrossScriptsAttribute(WritingScripts Script, LevelOfIntelligibility Level, params WritingScripts[] Scripts)
        {
            this.Script = Script;
            this.Level = Level;
            this.Scripts = Scripts;
        }
    }

    public class NumberOfSpeakersAttribute : NumberOfPeopleAttribute
    {
        public NumberOfSpeakersAttribute(long LowEstimate, long HighEstimate) : base(LowEstimate, HighEstimate)
        {
        }
    }

    public class NumberOfFluentSpeakersAttribute : NumberOfSpeakersAttribute
    {
        public NumberOfFluentSpeakersAttribute(long LowEstimate, long HighEstimate) : base(LowEstimate, HighEstimate)
        {
        }
    }

    public class NumberOfNativeSpeakersAttribute : NumberOfSpeakersAttribute
    {
        public NumberOfNativeSpeakersAttribute(long LowEstimate, long HighEstimate) : base(LowEstimate, HighEstimate)
        {
        }
    }

    public class NumberOfSomewhatFunctionalSpeakers : NumberOfSpeakersAttribute
    {
        public NumberOfSomewhatFunctionalSpeakers(long LowEstimate, long HighEstimate) : base(LowEstimate, HighEstimate)
        {
        }
    }

    /// <summary>
    /// the year the last known native speaker of the language died,
    /// a range when only an estimate is known (e.g. <see cref="WorldLanguages.Latin"/>)
    /// </summary>
    public class LastKnownNativeSpeakerDiedAttribute : YearRangeAttribute
    {
        public LastKnownNativeSpeakerDiedAttribute(int Year) : base(Year, Year)
        {
        }

        public LastKnownNativeSpeakerDiedAttribute(int StartYear, int EndYear) : base(StartYear, EndYear)
        {
        }
    }

    /// <summary>
    /// the year the last known fluent speaker of the language died, a range when only an estimate is known
    /// can come before <see cref="LastKnownNativeSpeakerDiedAttribute"/> when the last native speakers had lost fluency,
    /// or after it when second language speakers outlived them
    /// </summary>
    public class LastKnownFluentSpeakerDiedAttribute : YearRangeAttribute
    {
        public LastKnownFluentSpeakerDiedAttribute(int Year) : base(Year, Year)
        {
        }

        public LastKnownFluentSpeakerDiedAttribute(int StartYear, int EndYear) : base(StartYear, EndYear)
        {
        }
    }

    /// <summary>
    /// why a language has no native speakers: what has happened to it since its last known native speaker died (<see cref="LastKnownNativeSpeakerDiedAttribute"/>),
    /// or that it never had any (<see cref="NeverHadNativeSpeakers"/>), in which case no native speaker death date applies
    /// </summary>
    public enum NoNativeSpeakersStatus
    {
        /// <summary>
        /// no one speaks or is learning to speak the language, it survives only in recordings and documentation
        /// </summary>
        Extinct,

        /// <summary>
        /// the language is being taught and learned again, with second language speakers but no native speakers yet
        /// sustained instruction (school programs, courses) is producing a growing number of learners who can use the language
        /// </summary>
        Revitalizing,

        /// <summary>
        /// like <see cref="Revitalizing"/>, but only a handful of teachers and learners, working mostly from recordings and documentation,
        /// without sustained instruction producing new speakers who can use the language
        /// </summary>
        RevitalizingLimited,

        /// <summary>
        /// the language never stopped being learned as a second language (liturgy, scholarship, education), without any effort to bring back native speakers
        /// e.g. <see cref="WorldLanguages.Latin"/>
        /// </summary>
        ContinuedAsSecondLanguage,

        /// <summary>
        /// the language was only ever learned as a second language, so there was never a native speaker to lose
        /// and <see cref="LastKnownNativeSpeakerDiedAttribute"/> does not apply, e.g. <see cref="WorldLanguages.Polari"/>
        /// </summary>
        NeverHadNativeSpeakers,
    }

    /// <summary>
    /// explains the current status of a language with no native speakers, either none remaining (e.g. extinct or revitalizing) or never any
    /// </summary>
    public class NoNativeSpeakersStatusAttribute : Attribute
    {
        public NoNativeSpeakersStatus Status { get; set; }
        public NoNativeSpeakersStatusAttribute(NoNativeSpeakersStatus Status)
        {
            this.Status = Status;
        }
    }

    /// <summary>
    /// the direction a language's number of speakers is moving, over roughly the past 10-20 years and the expected next 20
    /// </summary>
    public enum SpeakerTrend
    {
        /// <summary>
        /// growing by more than about 5% a decade
        /// </summary>
        Growing,

        /// <summary>
        /// changing by less than about 5% a decade in either direction
        /// </summary>
        Stable,

        /// <summary>
        /// shrinking by more than about 5% a decade
        /// </summary>
        Shrinking,

        /// <summary>
        /// strong forces are known to be acting on the language, but their net effect on the number of speakers cannot be measured,
        /// e.g. because reliable data is not available (<see cref="WorldLanguages.Uyghur"/>)
        /// </summary>
        Unclear,
    }

    /// <summary>
    /// specific reasons driving a <see cref="SpeakerTrend"/>, only listed when one stands out, each one pulls in a single direction
    /// (fertility, population momentum, language shift and language policy are split by direction), so conflicting forces can be listed together in one attribute,
    /// for <see cref="SpeakerTrend.Stable"/> they are the forces that offset each other (e.g. low fertility offset by immigration),
    /// for <see cref="SpeakerTrend.Unclear"/> they are the forces known to be acting on the language
    /// </summary>
    [Flags]
    public enum SpeakerTrendDrivers
    {
        /// <summary>
        /// no specific reason
        /// </summary>
        None = 0,

        /// <summary>
        /// more than about 2.1 children per woman in the speaker population, so each generation is larger than the last
        /// </summary>
        FertilityAboveReplacement = 1,

        /// <summary>
        /// fewer than about 2.1 children per woman in the speaker population, so each generation is smaller than the last
        /// </summary>
        FertilityBelowReplacement = 2,

        /// <summary>
        /// a young speaker population keeps growing for decades after fertility falls below replacement,
        /// because many people are still entering their childbearing years
        /// </summary>
        PopulationMomentumIncreasing = 4,

        /// <summary>
        /// an old speaker population keeps shrinking, with deaths outnumbering births, even if fertility were to recover to replacement,
        /// because few people are left in their childbearing years
        /// </summary>
        PopulationMomentumDecreasing = 8,

        /// <summary>
        /// speakers of other languages, or their children, switching to this language
        /// </summary>
        LanguageShiftTowards = 16,

        /// <summary>
        /// speakers of this language, or their children, switching to another language
        /// </summary>
        LanguageShiftAway = 32,

        /// <summary>
        /// people learning it as a second language, through schooling, use as a lingua franca, or economic pull
        /// </summary>
        SecondLanguageLearning = 64,

        /// <summary>
        /// immigrants and their children learning the language where it is spoken, or speakers arriving from elsewhere
        /// </summary>
        Immigration = 128,

        /// <summary>
        /// speakers leaving the places where the language is spoken, often shifting to another language within a generation or two
        /// </summary>
        Emigration = 256,

        /// <summary>
        /// official status, schooling in the language, or other government promotion of it
        /// </summary>
        LanguagePolicyTowards = 512,

        /// <summary>
        /// government promotion of another language in place of this one (e.g. as the language of schooling or broadcasting),
        /// without restricting this language outright (that is <see cref="Suppression"/>)
        /// </summary>
        LanguagePolicyAway = 1024,

        /// <summary>
        /// government restriction of the language, in schools, media or public life
        /// </summary>
        Suppression = 2048,

        /// <summary>
        /// a deliberate effort to bring back an endangered language (immersion schools, courses, community programs)
        /// </summary>
        Revitalization = 4096,
    }

    /// <summary>
    /// shared base for the speaker trend attributes, a language uses either <see cref="SpeakerTrendAttribute"/>
    /// or <see cref="NativeSpeakerTrendAttribute"/> and <see cref="FluentSpeakerTrendAttribute"/>, never both,
    /// optionally alongside <see cref="SpeakerTrendDriverAttribute"/> when forces pull the language in different directions
    /// </summary>
    public abstract class SpeakerTrendAttributeBase : Attribute
    {
        public SpeakerTrend Trend { get; set; }
        public SpeakerTrendDrivers Drivers { get; set; }
        protected SpeakerTrendAttributeBase(SpeakerTrend Trend, SpeakerTrendDrivers Drivers)
        {
            this.Trend = Trend;
            this.Drivers = Drivers;
        }
    }

    /// <summary>
    /// the general trend of a language when its native and fluent speaker counts are moving in the same direction,
    /// left off when the trend has not been looked into yet, <see cref="SpeakerTrend.Unclear"/> is for when it has been and no direction can be given
    /// </summary>
    public class SpeakerTrendAttribute : SpeakerTrendAttributeBase
    {
        public SpeakerTrendAttribute(SpeakerTrend Trend, SpeakerTrendDrivers Drivers = SpeakerTrendDrivers.None) : base(Trend, Drivers)
        {
        }
    }

    /// <summary>
    /// one force acting on a language's number of speakers and the direction it pulls, applied once per direction when forces pull
    /// in different directions (e.g. <see cref="WorldLanguages.Welsh"/>, where language policy adds speakers and language shift removes them),
    /// the overall result goes in <see cref="SpeakerTrendAttribute"/> (or <see cref="NativeSpeakerTrendAttribute"/> and <see cref="FluentSpeakerTrendAttribute"/>)
    /// <see cref="Country"/> is where the force applies, when it applies in only one of the places the language is spoken
    /// (e.g. <see cref="WorldLanguages.Persian"/>, with fertility above replacement in afghanistan and below replacement in iran),
    /// or null when it applies everywhere (attribute parameters can't be nullable, so leave it out to get null)
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class SpeakerTrendDriverAttribute : SpeakerTrendAttributeBase
    {
        public CountryLikeThings? Country { get; set; }
        public SpeakerTrendDriverAttribute(SpeakerTrend Trend, SpeakerTrendDrivers Drivers) : base(Trend, Drivers)
        {
        }
        public SpeakerTrendDriverAttribute(SpeakerTrend Trend, SpeakerTrendDrivers Drivers, CountryLikeThings Country) : this(Trend, Drivers)
        {
            this.Country = Country;
        }
    }

    /// <summary>
    /// the trend in native speakers (<see cref="NumberOfNativeSpeakersAttribute"/>), used instead of <see cref="SpeakerTrendAttribute"/>
    /// when native and fluent speakers are moving in different directions (e.g. <see cref="WorldLanguages.Irish"/>)
    /// </summary>
    public class NativeSpeakerTrendAttribute : SpeakerTrendAttributeBase
    {
        public NativeSpeakerTrendAttribute(SpeakerTrend Trend, SpeakerTrendDrivers Drivers = SpeakerTrendDrivers.None) : base(Trend, Drivers)
        {
        }
    }

    /// <summary>
    /// the trend in fluent speakers (<see cref="NumberOfFluentSpeakersAttribute"/>), used instead of <see cref="SpeakerTrendAttribute"/>
    /// when native and fluent speakers are moving in different directions (e.g. <see cref="WorldLanguages.Irish"/>)
    /// </summary>
    public class FluentSpeakerTrendAttribute : SpeakerTrendAttributeBase
    {
        public FluentSpeakerTrendAttribute(SpeakerTrend Trend, SpeakerTrendDrivers Drivers = SpeakerTrendDrivers.None) : base(Trend, Drivers)
        {
        }
    }

    /// <summary>
    /// Languages are grouped into one value when they are largely mutually intelligible and use the same writing system
    /// (<see cref="WorldLanguages.Indonesian"/> includes Malay, <see cref="WorldLanguages.Persian"/> includes Dari).
    /// They are separate values when they are not largely mutually intelligible (<see cref="WorldLanguages.Mandarin"/> and
    /// <see cref="WorldLanguages.Cantonese"/>) or use different writing systems (<see cref="WorldLanguages.Hindi"/> and
    /// <see cref="WorldLanguages.Urdu"/>, Persian and Tajik).
    /// That rule can be broken when a country's law gives a language primary legal status, e.g. <see cref="WorldLanguages.Bosnian"/>,
    /// <see cref="WorldLanguages.Croatian"/> and <see cref="WorldLanguages.Serbian"/>. The boundaries of this exception are not settled yet.
    ///
    /// Values are ordered primarily by the current number of fluent speakers (<see cref="NumberOfFluentSpeakersAttribute"/>), most first.
    /// Speaker counts are hard to pin down, so the high end of the range is usually the number that matters. When two languages have a
    /// similar number of fluent speakers, the number of native speakers (<see cref="NumberOfNativeSpeakersAttribute"/>, also generally the
    /// high end) can decide between them. The order does not have to be exact, as long as the general pattern of more speakers higher up holds.
    /// Ordering gets harder near the bottom, where many small languages sit close together and the counts are least reliable.
    /// When a language has no fluent speakers, the number of native speakers is the only number left to order by.
    /// A language that never had native speakers (<see cref="NoNativeSpeakersStatus.NeverHadNativeSpeakers"/>) but is still used
    /// is ordered with the living languages by its number of speakers.
    /// Languages with no speakers at all come last, ordered by the year the last known native speaker died
    /// (<see cref="LastKnownNativeSpeakerDiedAttribute"/>), most recent first. Those dates can be ambiguous (a range of years), and the last
    /// fluent speaker (<see cref="LastKnownFluentSpeakerDiedAttribute"/>) can die in a different year than the last native speaker,
    /// so that part of the order is the least settled.
    /// </summary>
    [TODO("Ladino/Bukhori, Get all languages supported by Google Translate on this list, all wikipedia wikis would be better but any improvement is valuable")]
    public enum WorldLanguages
    {
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(1500000000, 1900000000)] //1.5-1.9 billion
        [NumberOfNativeSpeakers(380000000, 400000000)] //380-400 million
        [OfficialLanguageOf(OfficialLanguageContext.UnitedNations)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Latin)]
        English,

        [LanguageFamily(WorldLanguageFamilies.SinoTibetan)]
        [NumberOfFluentSpeakers(1100000000, 1300000000)] //1.1-1.3 billion
        [NumberOfNativeSpeakers(940000000, 1000000000)] //0.94-1 billion
        [OfficialLanguageOf(OfficialLanguageContext.UnitedNations)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Cantonese)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [WrittenInScripts(WritingScripts.HanSimplified, WritingScripts.HanTraditional)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.HanTraditional, LevelOfIntelligibility.Partial, WorldLanguages.Cantonese)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.HanSimplified, LevelOfIntelligibility.High, WritingScripts.HanTraditional)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.HanTraditional, LevelOfIntelligibility.High, WritingScripts.HanSimplified)]
        Mandarin,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(600000000, 700000000)] //600-700 million
        [NumberOfNativeSpeakers(345000000, 370000000)] //345-370 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.Urdu)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Bhojpuri)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Maithili)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftTowards)]
        [WrittenInScripts(WritingScripts.Devanagari)]
        Hindi,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(590000000, 600000000)] //590-600 million
        [NumberOfNativeSpeakers(495000000, 500000000)] //495-500 million
        [OfficialLanguageOf(OfficialLanguageContext.UnitedNations)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Portuguese, WorldLanguages.Italian)]
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.PopulationMomentumIncreasing, CountryLikeThings.Mexico)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement, CountryLikeThings.Mexico)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.Immigration, CountryLikeThings.UnitedStates)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.UnitedStates)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.Immigration, CountryLikeThings.Spain)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement, CountryLikeThings.Spain)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftTowards, CountryLikeThings.Guatemala)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards, CountryLikeThings.Peru)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards, CountryLikeThings.Bolivia)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Portuguese)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Italian)]
        Spanish,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(390000000, 460000000)] //390-460 million
        [NumberOfNativeSpeakers(360000000, 400000000)] //360-400 million
        [OfficialLanguageOf(OfficialLanguageContext.UnitedNations)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Arabic,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(300000000, 390000000)] //300-390 million
        [NumberOfNativeSpeakers(80000000, 90000000)] //80-90 million
        [OfficialLanguageOf(OfficialLanguageContext.UnitedNations)]
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning, CountryLikeThings.Zaire)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning | SpeakerTrendDrivers.LanguageShiftTowards, CountryLikeThings.IvoryCoast)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning, CountryLikeThings.Cameroon)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.Immigration, CountryLikeThings.France)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement, CountryLikeThings.France)]
        [WrittenInScripts(WritingScripts.Latin)]
        French,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(260000000, 290000000)] //260-290 million
        [NumberOfNativeSpeakers(230000000, 250000000)] //230-250 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Assamese)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.PopulationMomentumIncreasing)]
        [WrittenInScripts(WritingScripts.Bengali)]
        Bengali,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(260000000, 285000000)] //260-285 million
        [NumberOfNativeSpeakers(150000000, 160000000)] //150-160 million
        [OfficialLanguageOf(OfficialLanguageContext.UnitedNations)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Ukrainian)]
        [SpeakerTrend(SpeakerTrend.Shrinking)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.Immigration, CountryLikeThings.Russia)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration, CountryLikeThings.Russia)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.LanguagePolicyAway, CountryLikeThings.Ukraine)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguagePolicyAway, CountryLikeThings.Latvia)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguagePolicyAway, CountryLikeThings.Estonia)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration, CountryLikeThings.Kazakhstan)]
        [WrittenInScripts(WritingScripts.Cyrillic)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Cyrillic, LevelOfIntelligibility.Partial, WorldLanguages.Ukrainian)]
        Russian,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(255000000, 280000000)] //255-280 million
        [NumberOfNativeSpeakers(235000000, 250000000)] //235-250 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Spanish)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Italian)]
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftTowards, CountryLikeThings.Angola)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.SecondLanguageLearning, CountryLikeThings.Mozambique)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.PopulationMomentumIncreasing, CountryLikeThings.Brazil)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement, CountryLikeThings.Brazil)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement, CountryLikeThings.Portugal)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Spanish)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Italian)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Galician)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Galician)]
        Portuguese,

        /// <summary>
        /// grouping with Malay
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(250000000, 270000000)] //250-270 million
        [NumberOfNativeSpeakers(60000000, 70000000)] //60-70 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Arabic)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Latin, LevelOfIntelligibility.Limited, WritingScripts.Arabic)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Arabic, LevelOfIntelligibility.Full, WritingScripts.Latin)]
        Indonesian,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(230000000, 270000000)] //230-270 million
        [NumberOfNativeSpeakers(70000000, 100000000)] //70-100 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.Hindi)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Urdu,

        /// <summary>
        /// includes iranian persian (farsi) and dari (afghanistan), excludes <see cref="Tajik"/> (cyrillic script)
        /// ISO 639-3 fas macrolanguage (pes, prs)
        /// speaker numbers may include tajik speakers, check before relying on them
        /// fertility pulls in both directions: high in afghanistan (dari), below replacement in iran, where speakers of other languages
        /// (azerbaijani, kurdish, and others) also shift to persian, the only language of schooling
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(125000000, 140000000)] //125-140 million
        [NumberOfNativeSpeakers(75000000, 80000000)] //75-80 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Tajik)]
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement, CountryLikeThings.Afghanistan)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.LanguagePolicyTowards, CountryLikeThings.Iran)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement, CountryLikeThings.Iran)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Persian,

        [LanguageFamily(WorldLanguageFamilies.Japonic)]
        [NumberOfFluentSpeakers(121000000, 127000000)] //121-127 million
        [NumberOfNativeSpeakers(120000000, 125000000)] //120-125 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.PopulationMomentumDecreasing)]
        [WrittenInScripts(WritingScripts.Kanji, WritingScripts.Hiragana, WritingScripts.Katakana)]
        Japanese,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.PennsylvaniaDutch)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Plautdietsch)]
        [NumberOfFluentSpeakers(90000000, 135000000)] //90-135 million
        [NumberOfNativeSpeakers(75000000, 80000000)] //75-80 million
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Immigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        German,

        [LanguageFamily(WorldLanguageFamilies.NigerCongo)]
        [NumberOfFluentSpeakers(80000000, 120000000)] //80-120 million
        [NumberOfNativeSpeakers(16000000, 20000000)] //16-20 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Latin)]
        Swahili,

        [LanguageFamily(WorldLanguageFamilies.SinoTibetan)]
        [NumberOfFluentSpeakers(90000000, 110000000)] //90-110 million
        [NumberOfNativeSpeakers(85000000, 100000000)] //85-100 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Mandarin)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration | SpeakerTrendDrivers.LanguagePolicyAway)]
        [WrittenInScripts(WritingScripts.HanTraditional, WritingScripts.HanSimplified)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.HanTraditional, LevelOfIntelligibility.Full, WorldLanguages.Mandarin)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.HanTraditional, LevelOfIntelligibility.High, WritingScripts.HanSimplified)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.HanSimplified, LevelOfIntelligibility.High, WritingScripts.HanTraditional)]
        Cantonese,

        [LanguageFamily(WorldLanguageFamilies.Austroasiatic)]
        [NumberOfFluentSpeakers(88000000, 95000000)] //88-95 million
        [NumberOfNativeSpeakers(85000000, 90000000)] //85-90 million
        [SpeakerTrend(SpeakerTrend.Growing)]
        [WrittenInScripts(WritingScripts.Latin)]
        Vietnamese,

        [LanguageFamily(WorldLanguageFamilies.Turkic)]
        [NumberOfFluentSpeakers(88000000, 93000000)] //88-93 million
        [NumberOfNativeSpeakers(85000000, 88000000)] //85-88 million
        [SpeakerTrend(SpeakerTrend.Stable)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.Immigration)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Turkish,

        /// <summary>
        /// pakistan (punjab province), shahmukhi script, ISO 639-3 pnb
        /// boundary with saraiki and hindko is debated
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(88000000, 95000000)] //88-95 million
        [NumberOfNativeSpeakers(85000000, 90000000)] //85-90 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.PunjabiEasternIndia)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Arabic)]
        PunjabiWesternPakistan,

        /// <summary>
        /// fertility above replacement is borderline
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(85000000, 100000000)] //85-100 million
        [NumberOfNativeSpeakers(84000000, 95000000)] //84-95 million
        [SpeakerTrend(SpeakerTrend.Unclear, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Javanese)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Latin, LevelOfIntelligibility.Limited, WritingScripts.Javanese)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Javanese, LevelOfIntelligibility.Full, WritingScripts.Latin)]
        Javanese,

        [LanguageFamily(WorldLanguageFamilies.Dravidian)]
        [NumberOfFluentSpeakers(85000000, 100000000)] //85-100 million
        [NumberOfNativeSpeakers(82000000, 95000000)] //82-95 million
        [SpeakerTrend(SpeakerTrend.Stable)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Telugu)]
        Telugu,

        /// <summary>
        /// made compulsory in schools in Maharashtra Compulsory Teaching and Learning of Marathi Language in Schools Act, 2020
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(86000000, 90000000)] //86-90 million
        [NumberOfNativeSpeakers(83000000, 85000000)] //83-85 million
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards | SpeakerTrendDrivers.Immigration)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Devanagari)]
        Marathi,

        [LanguageFamily(WorldLanguageFamilies.KraDai)]
        [NumberOfFluentSpeakers(80000000, 100000000)] //80-100 million
        [NumberOfNativeSpeakers(60000000, 70000000)] //60-70 million
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftTowards)]
        [WrittenInScripts(WritingScripts.Thai)]
        Thai,

        /// <summary>
        /// nigerian pidgin, naija, English-based pidgin/creole, ISO 639-3 pcm
        /// the most widely spoken language in nigeria, used across ethnic lines, and a native language for a growing number of people in cities such as lagos, warri and port harcourt
        /// no official status and no settled orthography, the naija langwej akedemi has proposed a standard
        /// closely related to the pidgins of cameroon and ghana
        /// </summary>
        [Creole(WorldLanguages.English)]
        [NumberOfFluentSpeakers(75000000, 120000000)] //75-120 million
        [NumberOfNativeSpeakers(5000000, 10000000)] //5-10 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.English)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Latin)]
        EnglishPidginNigeria,
        
        [LanguageFamily(WorldLanguageFamilies.Dravidian)]
        [NumberOfFluentSpeakers(85000000, 90000000)] //85-90 million
        [NumberOfNativeSpeakers(75000000, 80000000)] //75-80 million
        [SpeakerTrend(SpeakerTrend.Stable)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards, CountryLikeThings.India)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.India)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.Emigration, CountryLikeThings.SriLanka)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.Singapore)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.Malaysia)]
        [WrittenInScripts(WritingScripts.Tamil)]
        Tamil,

        [LanguageFamily(WorldLanguageFamilies.Koreanic)]
        [NumberOfFluentSpeakers(78000000, 82000000)] //78-82 million
        [NumberOfNativeSpeakers(77000000, 80000000)] //77-80 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.PopulationMomentumDecreasing)]
        [WrittenInScripts(WritingScripts.Hangul)]
        Korean,

        /// <summary>
        /// chadic branch of afro-asiatic, northern nigeria and southern niger, widely used as a lingua franca across west africa, ISO 639-3 hau
        /// written in latin (boko) and also in arabic script (ajami)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(80000000, 100000000)] //80-100 million
        [NumberOfNativeSpeakers(50000000, 60000000)] //50-60 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Arabic)]
        Hausa,

        /// <summary>
        /// includes filipino, the national language of the philippines, which is standardised tagalog
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(75000000, 80000000)] //75-80 million
        [NumberOfNativeSpeakers(28000000, 30000000)] //28-30 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Latin)]
        Tagalog,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(67000000, 72000000)] //67-72 million
        [NumberOfNativeSpeakers(64000000, 67000000)] //64-67 million
        [OfficialLanguageOf(OfficialLanguageContext.Vatican)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Spanish)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Portuguese)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.PopulationMomentumDecreasing | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Spanish, WorldLanguages.Portuguese)]
        Italian,

        /// <summary>
        /// afghanistan, pakistan (khyber pakhtunkhwa, balochistan), written in an extended perso-arabic alphabet, ISO 639-3 pus
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(60000000, 70000000)] //60-70 million
        [NumberOfNativeSpeakers(55000000, 65000000)] //55-65 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Pashto,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(60000000, 65000000)] //60-65 million
        [NumberOfNativeSpeakers(56000000, 60000000)] //56-60 million
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.PopulationMomentumIncreasing)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Gujarati)]
        Gujarati,

        /// <summary>
        /// karnataka in india, with speakers in neighbouring maharashtra, tamil nadu, andhra pradesh, telangana, kerala and goa, ISO 639-3 kan
        /// the official language of karnataka and one of the 22 languages of india's eighth schedule, declared a classical language of india in 2008
        /// the halmidi inscription (about the 5th century) is the oldest known kannada inscription, followed by a large medieval literature,
        /// including jain poets and the 12th century vachana poetry of the lingayat movement
        /// its script and the <see cref="WritingScripts.Telugu"/> script descend from the same parent and look very much alike,
        /// the spoken languages are related but not readily mutually intelligible
        /// bengaluru draws large numbers of migrants who often do not learn kannada, which has led to state rules requiring kannada in schools and on signs
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Dravidian)]
        [NumberOfFluentSpeakers(59000000, 66000000)] //59-66 million
        [NumberOfNativeSpeakers(44000000, 50000000)] //44-50 million
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.LanguagePolicyTowards | SpeakerTrendDrivers.FertilityBelowReplacement)]
        [WrittenInScripts(WritingScripts.Kannada)]
        Kannada,

        /// <summary>
        /// western bihar, eastern uttar pradesh and northwestern jharkhand in india, and the madhesh region of nepal, ISO 639-3 bho
        /// an eastern indo-aryan language of the bihari group with <see cref="Maithili"/> and magahi, closer to <see cref="Bengali"/> than to <see cref="Hindi"/> in its grammar,
        /// but india's census files it under hindi because it is not one of the 22 languages of the eighth schedule
        /// (about 50.6 million people named it as their mother tongue in 2011); <see cref="Hindi"/>'s native speaker numbers here leave those speakers out
        /// speakers mostly read, write and go to school in hindi, and use bhojpuri for speech, music and film; an additional official language of jharkhand since 2018
        /// carried by 19th century indentured labourers to mauritius, fiji, guyana, trinidad and suriname, where it survives to varying degrees
        /// historically written in kaithi, now in devanagari
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Hindi)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Maithili)]
        [NumberOfFluentSpeakers(50000000, 63000000)] //50-63 million
        [NumberOfNativeSpeakers(50000000, 63000000)] //50-63 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Devanagari)]
        Bhojpuri,

        /// <summary>
        /// volta-niger branch of niger-congo, southwestern nigeria, benin and togo, ISO 639-3 yor
        /// tonal, written in latin with diacritics marking tone
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NigerCongo)]
        [NumberOfFluentSpeakers(48000000, 55000000)] //48-55 million
        [NumberOfNativeSpeakers(42000000, 48000000)] //42-48 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        Yoruba,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(55000000, 60000000)] //55-60 million
        [NumberOfNativeSpeakers(33000000, 38000000)] //33-38 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Geez)]
        Amharic,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(40000000, 50000000)] //40-50 million
        [NumberOfNativeSpeakers(37000000, 45000000)] //37-45 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [WrittenInScripts(WritingScripts.Latin)]
        Oromo,

        /// <summary>
        /// burma, a lolo-burmese (sino-tibetan) language, ISO 639-3 mya
        /// spoken as a second language by many of burma's ethnic minorities (shan, karen, kachin, chin, mon, rakhine and others)
        /// strongly diglossic, the formal written register differs from everyday speech in grammar particles and vocabulary
        /// rakhine (arakanese) and the tavoyan and intha dialects are sometimes counted as separate languages
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.SinoTibetan)]
        [NumberOfFluentSpeakers(43000000, 50000000)] //43-50 million
        [NumberOfNativeSpeakers(33000000, 38000000)] //33-38 million
        [WrittenInScripts(WritingScripts.Myanmar)]
        Burmese,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(41000000, 48000000)] //41-48 million
        [NumberOfNativeSpeakers(40000000, 45000000)] //40-45 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Polish,

        /// <summary>
        /// odisha in india, with speakers in neighbouring west bengal, jharkhand, chhattisgarh and andhra pradesh, ISO 639-3 ory (macrolanguage ori)
        /// an eastern indo-aryan language, the official language of odisha and one of the 22 languages of india's eighth schedule, declared a classical language of india in 2014
        /// spelled oriya in english until 2011
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(38000000, 45000000)] //38-45 million
        [NumberOfNativeSpeakers(37000000, 42000000)] //37-42 million
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.PopulationMomentumIncreasing | SpeakerTrendDrivers.FertilityBelowReplacement)]
        [WrittenInScripts(WritingScripts.Odia)]
        Odia,

        /// <summary>
        /// volta-niger branch of niger-congo, southeastern nigeria, ISO 639-3 ibo
        /// tonal, many dialects, written in latin (standard orthography based on the onwu alphabet)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NigerCongo)]
        [NumberOfFluentSpeakers(32000000, 42000000)] //32-42 million
        [NumberOfNativeSpeakers(30000000, 40000000)] //30-40 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        Igbo,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [FluentSpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [NativeSpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [NumberOfFluentSpeakers(40000000, 50000000)] //40-50 million
        [NumberOfNativeSpeakers(30000000, 35000000)] //30-35 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Russian)]
        [WrittenInScripts(WritingScripts.Cyrillic)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Cyrillic, LevelOfIntelligibility.High, WorldLanguages.Russian)]
        Ukrainian,

        /// <summary>
        /// uzbekistan, a karluk turkic language, ISO 639-3 uzb (macrolanguage), northern uzbek uzn and southern uzbek uzs
        /// includes southern uzbek, spoken by about 3-4 million people in northern afghanistan and written there in
        /// <see cref="WritingScripts.Arabic"/>; it could be split out like <see cref="PunjabiWesternPakistan"/>
        /// uzbekistan adopted <see cref="WritingScripts.Latin"/> in 1993 but the switch from <see cref="WritingScripts.Cyrillic"/>
        /// is still unfinished, and cyrillic is widely used in print, signs and by older readers
        /// also spoken by large minorities in tajikistan, kyrgyzstan, kazakhstan, turkmenistan and xinjiang
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Turkic)]
        [NumberOfFluentSpeakers(40000000, 50000000)] //40-50 million
        [NumberOfNativeSpeakers(35000000, 45000000)] //35-45 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Uyghur)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Cyrillic, WritingScripts.Arabic)]
        Uzbek,

        /// <summary>
        /// india (punjab state) and diaspora, gurmukhi script, ISO 639-3 pan
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(35000000, 40000000)] //35-40 million
        [NumberOfNativeSpeakers(33000000, 37000000)] //33-37 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.PunjabiWesternPakistan)]
        [WrittenInScripts(WritingScripts.Gurmukhi)]
        PunjabiEasternIndia,

        /// <summary>
        /// kerala, lakshadweep and mahé (puducherry) in india, and the large keralite diaspora in the persian gulf states, ISO 639-3 mal
        /// the official language of kerala and one of the 22 languages of india's eighth schedule, declared a classical language of india in 2013
        /// split from <see cref="Tamil"/> around the 9th-13th centuries, and has absorbed far more sanskrit vocabulary than tamil
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Dravidian)]
        [NumberOfFluentSpeakers(36000000, 40000000)] //36-40 million
        [NumberOfNativeSpeakers(35000000, 38000000)] //35-38 million
        [SpeakerTrend(SpeakerTrend.Stable)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards | SpeakerTrendDrivers.Immigration)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Malayalam)]
        Malayalam,

        /// <summary>
        /// sindh province in pakistan, and india (mostly descendants of hindu sindhis who left sindh at partition in 1947, in gujarat, maharashtra and rajasthan), ISO 639-3 snd
        /// an indo-aryan language, a provincial official language of sindh, and one of the 22 languages of india's eighth schedule (added in 1967) though it has no state of its own in india
        /// written in pakistan in a perso-arabic alphabet standardized under british rule in 1853, with extra letters for sindhi sounds; in india in both that alphabet and devanagari
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(32000000, 40000000)] //32-40 million
        [NumberOfNativeSpeakers(30000000, 36000000)] //30-36 million
        [SpeakerTrend(SpeakerTrend.Growing)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement, CountryLikeThings.Pakistan)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.India)]
        [WrittenInScripts(WritingScripts.Arabic, WritingScripts.Devanagari)]
        Sindhi,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(28000000, 32000000)] //28-32 million
        [NumberOfNativeSpeakers(24000000, 26000000)] //24-26 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Romanian,

        /// <summary>
        /// nepal, an indo-aryan language, ISO 639-3 npi, also called gorkhali or khaskura
        /// the lingua franca of nepal, spoken natively by about 45% of nepalis and as a second language by most of the rest
        /// also spoken in india (sikkim, where it is official, the darjeeling hills of west bengal, and parts of the northeast),
        /// where it is a scheduled language under the eighth schedule of the constitution, and in bhutan by the lhotshampa
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(25000000, 32000000)] //25-32 million
        [NumberOfNativeSpeakers(16000000, 20000000)] //16-20 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Devanagari)]
        Nepali,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(27000000, 29000000)] //27-29 million
        [NumberOfNativeSpeakers(23000000, 24000000)] //23-24 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Afrikaans)]
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Immigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Afrikaans)]
        Dutch,

        /// <summary>
        /// the berber languages of north africa, an afroasiatic branch, under the name used for them in law. official
        /// in morocco (2011) and algeria (2016), ISO 639-5 ber for the family. not a single language: the main varieties
        /// are tashelhit, central atlas tamazight, and tarifit in morocco, kabyle, chaoui, and mozabite in algeria, and
        /// tamasheq (tuareg) in the sahara, with intelligibility between them ranging from high to limited, and they could
        /// be split into separate entries. morocco's IRCAM promotes a standard moroccan amazigh written in neo-tifinagh;
        /// kabyle is mostly written in latin; arabic script is also used. speaker estimates vary widely because many
        /// berbers have shifted to arabic
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(22000000, 30000000)] //22-30 million
        [NumberOfNativeSpeakers(20000000, 28000000)] //20-28 million
        [WrittenInScripts(WritingScripts.Tifinagh, WritingScripts.Latin, WritingScripts.Arabic)]
        Tamazight,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(22000000, 26000000)] //22-26 million
        [NumberOfNativeSpeakers(20000000, 24000000)] //20-24 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        Somali,

        /// <summary>
        /// assam in india, also a lingua franca across much of northeastern india, ISO 639-3 asm
        /// an eastern indo-aryan language, the official language of assam and one of the 22 languages of india's eighth schedule, declared a classical language of india in 2024
        /// written in the eastern nagari script it shares with <see cref="Bengali"/>, with a few letters of its own
        /// partly intelligible with bengali, the two have a long and politically charged history over language and identity in assam;
        /// many descendants of bengali-speaking muslim migrants (the na-asamiya) now report assamese as their mother tongue
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Bengali)]
        [NumberOfFluentSpeakers(20000000, 25000000)] //20-25 million
        [NumberOfNativeSpeakers(15000000, 18000000)] //15-18 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.PopulationMomentumIncreasing)]
        [WrittenInScripts(WritingScripts.Bengali)]
        Assamese,

        /// <summary>
        /// northern bihar (mithila) in india and the madhesh province of nepal, ISO 639-3 mai
        /// an eastern indo-aryan language of the bihari group with <see cref="Bhojpuri"/> and magahi, added to india's eighth schedule in 2003,
        /// after which india's census counted it separately from <see cref="Hindi"/>; the second most spoken language of nepal after <see cref="Nepali"/>
        /// a literary tradition going back to the poet vidyapati (14th-15th century), historically written in its own tirhuta (mithilakshar) script, now mostly in devanagari
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Bhojpuri)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Hindi)]
        [NumberOfFluentSpeakers(17000000, 22000000)] //17-22 million
        [NumberOfNativeSpeakers(17000000, 21000000)] //17-21 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Devanagari)]
        Maithili,

        /// <summary>
        /// isan, northeastern thailand, a lao language that thai linguists and the thai state treat as a dialect of thai, ISO 639-3 tts
        /// spoken intelligibility with <see cref="LaoLaos"/> is very high, it is split by writing system since isan is now written in <see cref="WritingScripts.Thai"/>
        /// (the traditional tai noi script fell out of use in the 20th century) and lao in <see cref="WritingScripts.Lao"/>
        /// nearly all speakers are bilingual in <see cref="Thai"/>, which has strongly influenced its vocabulary, especially among younger speakers
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.KraDai)]
        [NumberOfFluentSpeakers(18000000, 22000000)] //18-22 million
        [NumberOfNativeSpeakers(13000000, 16000000)] //13-16 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.LaoLaos)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Thai)]
        [WrittenInScripts(WritingScripts.Thai)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Thai, LevelOfIntelligibility.Partial, WorldLanguages.Thai)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Thai, LevelOfIntelligibility.Partial, WritingScripts.Lao)]
        LaoIsanThailand,

        /// <summary>
        /// sri lanka, an indo-aryan language that has been separate from the languages of the indian mainland for over two thousand years, ISO 639-3 sin
        /// strongly diglossic, the literary written register differs a great deal from everyday speech
        /// spoken natively by about three quarters of sri lankans, official alongside <see cref="Tamil"/>
        /// dhivehi (maldives) is its closest relative
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(18000000, 20000000)] //18-20 million
        [NumberOfNativeSpeakers(16000000, 17000000)] //16-17 million
        [WrittenInScripts(WritingScripts.Sinhala)]
        Sinhala,

        /// <summary>
        /// cambodia, also spoken by the khmer krom of southern vietnam, northern khmer speakers in northeastern thailand, and the diaspora
        /// in the united states (long beach, lowell) and france, ISO 639-3 khm
        /// the official language of cambodia under the 1993 constitution (article 5), the most-spoken austroasiatic language after <see cref="Vietnamese"/>
        /// unlike its neighbours <see cref="Thai"/>, <see cref="LaoLaos"/> and <see cref="Vietnamese"/>, it is not tonal
        /// has many sanskrit and pali loanwords, and has lent many words to thai and lao
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austroasiatic)]
        [NumberOfFluentSpeakers(17000000, 19000000)] //17-19 million
        [NumberOfNativeSpeakers(16000000, 18000000)] //16-18 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Khmer)]
        Khmer,

        /// <summary>
        /// south africa and namibia, a west germanic language that developed from 17th century <see cref="Dutch"/> at the cape, ISO 639-3 afr
        /// standardised in the late 19th and early 20th centuries, replaced dutch as an official language of south africa in 1925
        /// native speakers are split roughly evenly between white afrikaners and coloured south africans, and it is the main lingua franca of namibia,
        /// where it was official until independence in 1990
        /// dutch speakers understand it more easily than afrikaans speakers understand dutch, because afrikaans has simplified dutch grammar
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(15000000, 23000000)] //15-23 million
        [NumberOfNativeSpeakers(6500000, 7200000)] //6.5-7.2 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Dutch)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Dutch)]
        Afrikaans,

        /// <summary>
        /// senegal, the gambia, and southwestern mauritania, atlantic branch of niger-congo, ISO 639-3 wol
        /// the main lingua franca of senegal, spoken natively by about 40% of senegalese and as a second language by most of the rest,
        /// and the main language of urban gambia. gambian wolof differs slightly from senegalese (urban dakar) wolof, which borrows heavily from <see cref="French"/>
        /// written in latin with an orthography set by senegalese decree (1971, revised 1985), and also in an arabic-based script (wolofal) with a long religious tradition
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NigerCongo)]
        [NumberOfFluentSpeakers(15000000, 22000000)] //15-22 million
        [NumberOfNativeSpeakers(5500000, 7000000)] //5.5-7 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.LanguageShiftTowards | SpeakerTrendDrivers.SecondLanguageLearning)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Arabic)]
        Wolof,

        [LanguageFamily(WorldLanguageFamilies.Uralic)]
        [NumberOfFluentSpeakers(13000000, 15000000)] //13-15 million
        [NumberOfNativeSpeakers(12000000, 13000000)] //12-13 million
        [SpeakerTrend(SpeakerTrend.Shrinking)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration, CountryLikeThings.Hungary)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration, CountryLikeThings.Romania)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.Slovakia)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration, CountryLikeThings.Serbia)]
        [WrittenInScripts(WritingScripts.Latin)]
        Hungarian,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(13000000, 15000000)] //13-15 million
        [NumberOfNativeSpeakers(12000000, 13000000)] //12-13 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Greek)]
        Greek,

        /// <summary>
        /// kreyol ayisyen, French-based creole, ISO 639-3 hat
        /// the largest creole language, spoken by nearly all of haiti plus a large diaspora in the united states, canada, france and the dominican republic
        /// standard orthography from 1979 (made official in 1980)
        /// intelligibility with <see cref="French"/> is limited, and with the indian ocean creoles (<see cref="FrenchCreoleMauritius"/>) is low because they formed separately
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(12000000, 13000000)] //12-13 million
        [NumberOfNativeSpeakers(12000000, 13000000)] //12-13 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleAntilles, WorldLanguages.FrenchCreoleGuiana, WorldLanguages.FrenchCreoleLouisiana)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.French)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleHaiti,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(11000000, 13000000)] //11-13 million
        [NumberOfNativeSpeakers(9000000, 10000000)] //9-10 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement | SpeakerTrendDrivers.Immigration)]
        [WrittenInScripts(WritingScripts.Hebrew)]
        Hebrew,

        /// <summary>
        /// azerbaijan, north azerbaijani, an oghuz turkic language, ISO 639-3 azj
        /// written in <see cref="WritingScripts.Latin"/> since 1991 (after arabic until 1929, a first latin alphabet 1929-1939, and cyrillic 1939-1991)
        /// south azerbaijani (ISO 639-3 azb), spoken by 15-20 million people in northwestern iran, is highly intelligible with it
        /// but written in <see cref="WritingScripts.Arabic"/>, so by the grouping rule it is a separate language, not yet added
        /// also spoken in georgia and in dagestan (russia), where it is one of the republic's official languages
        /// partially intelligible with <see cref="Turkish"/>, more so for azerbaijanis because of exposure to turkish media
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Turkic)]
        [NumberOfFluentSpeakers(11000000, 13000000)] //11-13 million
        [NumberOfNativeSpeakers(9000000, 11000000)] //9-11 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Turkish)]
        [WrittenInScripts(WritingScripts.Latin)]
        AzerbaijaniNorthAzerbaijan,

        /// <summary>
        /// China - Xinjiang, also spoken by minorities in kazakhstan, kyrgyzstan and uzbekistan and by the diaspora in turkey, ISO 639-3 uig
        /// karluk branch of turkic, its closest relative is <see cref="Uzbek"/>
        /// official in the xinjiang uyghur autonomous region alongside <see cref="Mandarin"/>, but since the late 2010s schooling in xinjiang has moved
        /// largely to mandarin and uyghur-language teaching and publishing have been cut back
        /// uyghur fertility was historically above replacement, but birth rates in xinjiang fell sharply around 2017-2019 under enforced birth control,
        /// and current uyghur fertility is not reliably known, so no fertility driver is given and the overall trend is unclear
        /// written in a reformed <see cref="WritingScripts.Arabic"/> alphabet (uyghur ereb yéziqi) in china that writes all vowels, in
        /// <see cref="WritingScripts.Cyrillic"/> in central asia, and in a <see cref="WritingScripts.Latin"/> alphabet (uyghur latin yéziqi) mostly online and in the diaspora
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Turkic)]
        [NumberOfFluentSpeakers(11000000, 12000000)] //11-12 million
        [NumberOfNativeSpeakers(10000000, 11500000)] //10-11.5 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Uzbek)]
        [SpeakerTrend(SpeakerTrend.Unclear, SpeakerTrendDrivers.Suppression)]
        [WrittenInScripts(WritingScripts.Arabic, WritingScripts.Cyrillic, WritingScripts.Latin)]
        Uyghur,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(10500000, 11500000)] //10.5-11.5 million
        [NumberOfNativeSpeakers(10000000, 10700000)] //10-10.7 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Slovak)]
        [SpeakerTrend(SpeakerTrend.Stable)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Slovak)]
        Czech,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(10000000, 12000000)] //10-12 million
        [NumberOfNativeSpeakers(9000000, 10000000)] //9-10 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Norwegian)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Danish)]
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Immigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Norwegian, WorldLanguages.Danish)]
        Swedish,

        /// <summary>
        /// tajikistan, uzbekistan (samarkand, bukhara), variety of persian written in cyrillic since 1940, ISO 639-3 tgk
        /// bukhori is a jewish dialect of tajik
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(9000000, 11000000)] //9-11 million
        [NumberOfNativeSpeakers(8000000, 10000000)] //8-10 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Persian)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Cyrillic)]
        Tajik,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(8000000, 10000000)] //8-10 million
        [NumberOfNativeSpeakers(7000000, 8000000)] //7-8 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Geez)]
        Tigrinya,

        /// <summary>
        /// pakistan (balochistan), iran (sistan and baluchestan) and southwestern afghanistan (nimruz, helmand), a northwestern iranian language, ISO 639-3 bal (macrolanguage)
        /// main varieties are eastern (pakistan's sulaiman hills), southern (makran, coastal pakistan and iran) and western (rakhshani, afghanistan, iran, and the north of pakistani balochistan),
        /// with partial intelligibility between eastern and the others; also spoken by communities in oman, the gulf states and turkmenistan
        /// written in an extended <see cref="WritingScripts.Arabic"/> script, with no single agreed standard
        /// no national official status anywhere, regional official status under afghanistan's 2004 constitution
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(8000000, 10000000)] //8-10 million
        [NumberOfNativeSpeakers(7000000, 9000000)] //7-9 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Balochi,

        /// <summary>
        /// andorra, spain (catalonia, valencia, balearic islands, la franja in aragon), france (roussillon), and
        /// alghero in sardinia, a romance language, ISO 639-3 cat. the sole official language of andorra, and
        /// co-official with <see cref="Spanish"/> in catalonia, the balearic islands, and valencia. valencian is
        /// the name used in valencia, where its own academy (AVL) sets a standard that differs only slightly from the
        /// institut d'estudis catalans standard. most closely related to occitan. suppressed in public life under
        /// franco, revived since the 1980s through immersion schooling in catalonia. nearly all native speakers
        /// also speak spanish or french. not an official language of the european union, though it can be used in
        /// some of its institutions
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [FluentSpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards | SpeakerTrendDrivers.SecondLanguageLearning)]
        [NativeSpeakerTrend(SpeakerTrend.Stable)]
        [NumberOfFluentSpeakers(9000000, 10000000)] //9-10 million
        [NumberOfNativeSpeakers(4000000, 4500000)] //4-4.5 million
        [WrittenInScripts(WritingScripts.Latin)]
        Catalan,

        /// <summary>
        /// the quechuan languages of the andes, under the name used for them in the laws of peru and bolivia, ISO 639-3 que (macrolanguage, over 40 codes)
        /// not a single language: quechua I (central peru: ancash, huánuco, junín, pasco) and quechua II (southern peru, bolivia, argentina's santiago del estero,
        /// northern peru, and kichwa in ecuador and colombia) have limited intelligibility between them, and quechua II is itself split, so like <see cref="Tamazight"/>
        /// it could be split into separate entries; southern quechua (cusco-collao and ayacucho-chanka, ISO 639-3 quz, quy) has the most speakers
        /// the administrative lingua franca of the inca empire, then used by the spanish church for evangelisation
        /// peru made it official in 1975, the first american country to give an indigenous language official status
        /// written in <see cref="WritingScripts.Latin"/>, the peruvian standard uses three vowels (a, i, u), and five-vowel spellings are still common
        /// speaker numbers have been falling as speakers shift to <see cref="Spanish"/>
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Quechuan)]
        [NumberOfFluentSpeakers(7000000, 9000000)] //7-9 million
        [NumberOfNativeSpeakers(6000000, 8000000)] //6-8 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Quechua,

        /// <summary>
        /// bulgaria, a south slavic language, ISO 639-3 bul. old church slavonic, the first slavic literary
        /// language, was based on a south slavic dialect around thessaloniki, and the cyrillic alphabet was developed
        /// in the first bulgarian empire in the late 9th century. modern bulgarian has lost noun cases and the
        /// infinitive and has a postposed definite article, features it shares with <see cref="Macedonian"/> (part of
        /// the same dialect continuum) and other balkan languages. the standard is based on eastern dialects.
        /// also spoken by bulgarian minorities in ukraine and moldova (bessarabia), and as a second language by most
        /// of bulgaria's turkish and roma minorities. an official language of the european union since 2007
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(8000000, 9000000)] //8-9 million
        [NumberOfNativeSpeakers(7000000, 8000000)] //7-8 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Macedonian)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Cyrillic)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Cyrillic, LevelOfIntelligibility.High, WorldLanguages.Macedonian)]
        Bulgarian,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(7500000, 9000000)] //7.5-9 million
        [NumberOfNativeSpeakers(6500000, 8000000)] //6.5-8 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.Bosnian, WorldLanguages.Croatian)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Cyrillic, WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Full, WorldLanguages.Bosnian, WorldLanguages.Croatian)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Cyrillic, LevelOfIntelligibility.Full, WorldLanguages.Bosnian)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Cyrillic, LevelOfIntelligibility.Full, WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Latin, LevelOfIntelligibility.Full, WritingScripts.Cyrillic)]
        Serbian,

        /// <summary>
        /// turkmenistan, an oghuz turkic language, ISO 639-3 tuk
        /// written in <see cref="WritingScripts.Latin"/> in turkmenistan since 1993 (cyrillic before that), and in <see cref="WritingScripts.Arabic"/>
        /// by the turkmen of northeastern iran (about 1-2 million) and northwestern afghanistan (about 1.5 million)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Turkic)]
        [NumberOfFluentSpeakers(7000000, 9000000)] //7-9 million
        [NumberOfNativeSpeakers(6500000, 8000000)] //6.5-8 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Arabic, WritingScripts.Cyrillic)]
        Turkmen,

        /// <summary>
        /// albania, kosovo, north macedonia, an indo-european language forming its own branch, ISO 639-3 sqi.
        /// two main dialect groups, gheg in the north (and kosovo and north macedonia) and tosk in the south, about
        /// as far apart as the boundary between dialects and separate languages. the standard language, set by the
        /// 1972 Congress of Orthography, is based mainly on tosk. the latin alphabet was adopted at the 1908
        /// Congress of Manastir. arbëresh (italy) and arvanitika (greece) are old tosk varieties
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(7000000, 8000000)] //7-8 million
        [NumberOfNativeSpeakers(6000000, 7500000)] //6-7.5 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Albanian,

        /// <summary>
        /// armenia, an indo-european language forming its own branch, ISO 639-3 hye
        /// two standard forms, eastern armenian (armenia, iran, russia) and western armenian (the diaspora descended from ottoman armenians,
        /// in lebanon, syria, france, the united states), which are largely mutually intelligible but differ in pronunciation, some grammar,
        /// and orthography (see <see cref="WritingScripts.Armenian"/>); western armenian is classed as endangered
        /// more than half of all armenian speakers live outside armenia
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(6000000, 7000000)] //6-7 million
        [NumberOfNativeSpeakers(5000000, 6500000)] //5-6.5 million
        [WrittenInScripts(WritingScripts.Armenian)]
        Armenian,

        /// <summary>
        /// paraguay, a tupi-guarani (tupian) language, ISO 639-3 grn (macrolanguage), paraguayan guarani gug
        /// spoken by most paraguayans, of all backgrounds, the only indigenous language of the americas spoken by a majority of a country's non-indigenous population;
        /// official alongside <see cref="Spanish"/> under paraguay's 1992 constitution, and everyday speech often mixes the two (jopara)
        /// also spoken in argentina (corrientes, where it is co-official by provincial law, and misiones) and brazil (mato grosso do sul)
        /// includes eastern bolivian guarani (chiriguano, ISO 639-3 gui), named in bolivia's constitution, which is partially intelligible with paraguayan guarani
        /// and could be split out; mbyá, kaiwá and the other guarani languages of brazil and paraguay are not grouped in
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Tupian)]
        [NumberOfFluentSpeakers(6000000, 7000000)] //6-7 million
        [NumberOfNativeSpeakers(4500000, 6000000)] //4.5-6 million
        [WrittenInScripts(WritingScripts.Latin)]
        Guarani,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(6000000, 6500000)] //6-6.5 million
        [NumberOfNativeSpeakers(5500000, 6000000)] //5.5-6 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Norwegian)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Swedish)]
        [SpeakerTrend(SpeakerTrend.Stable)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Norwegian, WorldLanguages.Swedish)]
        Danish,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(5500000, 6500000)] //5.5-6.5 million
        [NumberOfNativeSpeakers(5000000, 5600000)] //5-5.6 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.Bosnian, WorldLanguages.Serbian)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Full, WorldLanguages.Bosnian, WorldLanguages.Serbian)]
        Croatian,

        /// <summary>
        /// the tibetan plateau in china (the tibet autonomous region, qinghai, and western sichuan, gansu and yunnan), and the exile community in india and nepal, ISO 639-3 bod, adx, khg
        /// groups central tibetan (ü-tsang, including the lhasa standard), amdo tibetan and khams tibetan, which are often not mutually intelligible in speech
        /// but share classical tibetan as a written language, like <see cref="Pashayi"/> and <see cref="Tamazight"/> they could be split into separate entries
        /// related tibetic languages not counted here include dzongkha (the national language of bhutan), ladakhi and balti
        /// tibeto-burman branch of sino-tibetan, with <see cref="Burmese"/>
        /// since the late 2010s china has moved tibetan children into mandarin-medium boarding schools and cut back tibetan-language teaching,
        /// while urban tibetans shift to <see cref="Mandarin"/>, reliable figures on the effect are not available
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.SinoTibetan)]
        [NumberOfFluentSpeakers(5000000, 6000000)] //5-6 million
        [NumberOfNativeSpeakers(5000000, 6000000)] //5-6 million
        [SpeakerTrend(SpeakerTrend.Unclear, SpeakerTrendDrivers.Suppression | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Tibetan)]
        Tibetan,

        /// <summary>
        /// slovakia, a west slavic language, ISO 639-3 slk
        /// highly intelligible with <see cref="Czech"/>, helped by the shared czechoslovak state (1918-1992) and czech media still widely followed in slovakia,
        /// slovaks tend to understand czech more easily than the reverse
        /// also spoken by minorities in serbia (vojvodina, where it is one of the province's official languages), hungary, romania and the czech republic
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(5500000, 6000000)] //5.5-6 million
        [NumberOfNativeSpeakers(5000000, 5200000)] //5-5.2 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Czech)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Czech)]
        Slovak,

        /// <summary>
        /// finland, a finnic (uralic) language, ISO 639-3 fin
        /// a national language of finland alongside <see cref="Swedish"/>, spoken natively by about 85% of finns, and learned by most swedish-speaking finns
        /// also spoken in sweden by the sweden finns, where it is one of five national minority languages, and in russian karelia
        /// meänkieli (sweden, ISO 639-3 fit) and kven (norway, fkv) are close relatives with their own standards and are not grouped in
        /// related to <see cref="Estonian"/>; <see cref="Hungarian"/> is a distant relative in the same family, not intelligible
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Uralic)]
        [NumberOfFluentSpeakers(5500000, 6000000)] //5.5-6 million
        [NumberOfNativeSpeakers(5000000, 5400000)] //5-5.4 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Estonian)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Estonian)]
        Finnish,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(5300000, 5600000)] //5.3-5.6 million
        [NumberOfNativeSpeakers(5000000, 5300000)] //5-5.3 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Danish, WorldLanguages.Swedish)]
        [SpeakerTrend(SpeakerTrend.Stable, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Immigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Full, WorldLanguages.Danish)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Swedish)]
        Norwegian,

        /// <summary>
        /// hmong, a hmong-mien language, ISO 639-3 hmn (macrolanguage), the chuanqiandian cluster of the hmongic branch
        /// spoken in southern china (guizhou, yunnan, sichuan, guangxi), northern vietnam, laos and northern thailand, and by a refugee diaspora
        /// that left laos after 1975, mainly in the united states (about 220,000-240,000 home speakers), france, australia and french guiana
        /// includes the two main varieties in the diaspora, hmong daw (white hmong, mww) and mong leng (green hmong, hnj), which are highly intelligible,
        /// and the hmong varieties of china, where they are classed as part of the miao language;
        /// the wider hmongic branch (miao), including hmu and xong which are not intelligible with it, has about 9 million speakers
        /// written mostly in <see cref="WritingScripts.Latin"/>, the romanized popular alphabet (RPA, laos 1953) in the diaspora, laos and thailand,
        /// a pinyin-based orthography in china, and a vietnamese-based orthography in vietnam; tone is marked by a final consonant letter in RPA;
        /// <see cref="WritingScripts.PahawhHmong"/> is used by a minority
        /// no official status in any country
        /// speaker numbers depend on how much of china's miao is counted
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.HmongMien)]
        [NumberOfFluentSpeakers(4200000, 5500000)] //4.2-5.5 million
        [NumberOfNativeSpeakers(4000000, 5000000)] //4-5 million
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.PahawhHmong)]
        Hmong,

        /// <summary>
        /// laos, ISO 639-3 lao
        /// many ethnic minorities in laos speak it as a second language
        /// see <see cref="LaoIsanThailand"/>, which is spoken in thailand by several times as many people
        /// partially intelligible with <see cref="Thai"/>, helped by thai television being widely watched in laos
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.KraDai)]
        [NumberOfFluentSpeakers(6000000, 7500000)] //6-7.5 million
        [NumberOfNativeSpeakers(3500000, 4500000)] //3.5-4.5 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.LaoIsanThailand)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Thai)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Lao)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Lao, LevelOfIntelligibility.Partial, WritingScripts.Thai)]
        LaoLaos,

        /// <summary>
        /// mongolia, khalkha standard, ISO 639-3 khk
        /// traditional script taught in schools since the 1990s and required alongside cyrillic in official documents from 2025, if readers become fluent in it the split from <see cref="MongolianInnerChina"/> may no longer hold
        /// buryat and oirat/kalmyk are not grouped in
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Mongolic)]
        [NumberOfFluentSpeakers(3300000, 3600000)] //3.3-3.6 million
        [NumberOfNativeSpeakers(3200000, 3400000)] //3.2-3.4 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.MongolianInnerChina)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Cyrillic, WritingScripts.Mongolian)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Cyrillic, LevelOfIntelligibility.Limited, WritingScripts.Mongolian)]
        MongolianKhalkhaMongolia,

        /// <summary>
        /// lithuania, an east baltic language, ISO 639-3 lit
        /// known for keeping many archaic indo-european features, including a pitch accent and a rich noun case system
        /// related to <see cref="Latvian"/> but not mutually intelligible with it
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(3000000, 3200000)] //3-3.2 million
        [NumberOfNativeSpeakers(2800000, 3000000)] //2.8-3 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Lithuanian,

        [LanguageFamily(WorldLanguageFamilies.AfroAsiatic)]
        [NumberOfFluentSpeakers(2500000, 3200000)] //2.5-3.2 million
        [NumberOfNativeSpeakers(2300000, 3000000)] //2.3-3 million
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        Afar,

        /// <summary>
        /// inner mongolia in china, standard based on chakhar, traditional script, ISO 639-3 mvf
        /// speaker estimates vary widely because of the shift to chinese
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Mongolic)]
        [NumberOfFluentSpeakers(2500000, 3200000)] //2.5-3.2 million
        [NumberOfNativeSpeakers(2300000, 3000000)] //2.3-3 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.MongolianKhalkhaMongolia)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Suppression)]
        [WrittenInScripts(WritingScripts.Mongolian)]
        MongolianInnerChina,

        /// <summary>
        /// language of the roma, an indo-aryan language that left northern india around the 6th-10th centuries and
        /// reached europe through persia, armenia, and the byzantine empire, ISO 639-3 rom (a macrolanguage).
        /// heavily influenced by greek. spoken across europe with the largest numbers in romania, bulgaria, serbia,
        /// north macedonia, slovakia, hungary, and turkey. main dialect groups are balkan (rmn, e.g. arli, spoken
        /// in kosovo and north macedonia), vlax (rmy, e.g. kalderash, gurbet, with heavy romanian influence),
        /// carpathian or central (rmc), northern including sinte (rmo) and baltic (rml); intelligibility between
        /// groups ranges from high to partial. no single standard, usually written in the latin alphabet of the
        /// country, cyrillic in some balkan countries. many roma have shifted to the majority language, so speaker
        /// estimates are uncertain and much lower than the roma population (10-12 million in europe)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(2500000, 4000000)] //2.5-4 million
        [NumberOfNativeSpeakers(2000000, 3500000)] //2-3.5 million
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Cyrillic)]
        Romani,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(2500000, 3000000)] //2.5-3 million
        [NumberOfNativeSpeakers(2000000, 2700000)] //2-2.7 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Full, WorldLanguages.Croatian, WorldLanguages.Serbian)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin, WritingScripts.Cyrillic)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Full, WorldLanguages.Croatian, WorldLanguages.Serbian)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Cyrillic, LevelOfIntelligibility.Full, WorldLanguages.Serbian)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Latin, LevelOfIntelligibility.High, WritingScripts.Cyrillic)]
        [MutuallyIntelligibleWrittenAcrossScripts(WritingScripts.Cyrillic, LevelOfIntelligibility.Full, WritingScripts.Latin)]
        Bosnian,

        /// <summary>
        /// slovenia, a south slavic language, ISO 639-3 slv
        /// has an unusually large number of dialects for its size (often counted as 40-50), and keeps the dual number
        /// also spoken by minorities in italy (friuli-venezia giulia), austria (carinthia, styria) and hungary
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(2300000, 2500000)] //2.3-2.5 million
        [NumberOfNativeSpeakers(2000000, 2300000)] //2-2.3 million
        [SpeakerTrend(SpeakerTrend.Stable)]
        [WrittenInScripts(WritingScripts.Latin)]
        Slovene,

        /// <summary>
        /// galicia in northwestern spain, a romance language, ISO 639-3 glg
        /// galician and <see cref="Portuguese"/> descend from medieval galician-portuguese and are still highly intelligible;
        /// reintegrationists regard galician as a variety of portuguese and write it in portuguese spelling, but the official standard
        /// of the royal galician academy (RAG) uses a spelling closer to <see cref="Spanish"/>
        /// co-official with spanish in galicia under its statute of autonomy (1981), also spoken in neighbouring parts of asturias, león and zamora
        /// nearly all speakers also speak spanish, and the share who use it as their main language has been falling, especially in cities and among younger people
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(2200000, 2600000)] //2.2-2.6 million
        [NumberOfNativeSpeakers(1800000, 2200000)] //1.8-2.2 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Portuguese)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.High, WorldLanguages.Portuguese)]
        Galician,

        /// <summary>
        /// north macedonia, a south slavic language, ISO 639-3 mkd. standardized in 1945 on the basis of west-central
        /// dialects (prilep, bitola, veles), written in its own cyrillic alphabet. part of a dialect continuum with
        /// <see cref="Bulgarian"/>, with high mutual intelligibility; bulgaria has long regarded it as a dialect of bulgarian, a
        /// dispute that has held up north macedonia's EU accession talks. also widely understood by serbian speakers.
        /// spoken as a second language by most of north macedonia's albanian and other minorities
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(2000000, 2500000)] //2-2.5 million
        [NumberOfNativeSpeakers(1400000, 1700000)] //1.4-1.7 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.Bulgarian)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Cyrillic)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Cyrillic, LevelOfIntelligibility.High, WorldLanguages.Bulgarian)]
        Macedonian,

        /// <summary>
        /// latvia, an east baltic language, ISO 639-3 lvs (standard latvian; lav is the macrolanguage including latgalian)
        /// latgalian, spoken in eastern latvia, has its own written standard and is protected by the official language law as a historical variety of latvian
        /// fluent speaker numbers include most of latvia's russian-speaking minority, who learn it as a second language
        /// related to <see cref="Lithuanian"/> but not mutually intelligible with it
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(2000000, 2200000)] //2-2.2 million
        [NumberOfNativeSpeakers(1300000, 1500000)] //1.3-1.5 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.FertilityBelowReplacement | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Latvian,

        /// <summary>
        /// the altiplano around lake titicaca, bolivia (la paz, oruro, potosí), southern peru (puno, tacna, moquegua) and northern chile, ISO 639-3 aym (macrolanguage)
        /// the largest of the aymaran languages; its relatives jaqaru and kawki are spoken by a few hundred people in lima region, peru
        /// central (bolivian) and southern (peruvian) aymara are highly intelligible and grouped here
        /// written in <see cref="WritingScripts.Latin"/>, with a unified alphabet adopted by bolivia and peru in the 1980s
        /// long in contact with <see cref="Quechua"/>, with which it shares much vocabulary
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Aymaran)]
        [NumberOfFluentSpeakers(1700000, 2200000)] //1.7-2.2 million
        [NumberOfNativeSpeakers(1500000, 2000000)] //1.5-2 million
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Aymara,

        /// <summary>
        /// estonia, a finnic (uralic) language, ISO 639-3 ekk (standard estonian; est is the macrolanguage including võro)
        /// võro and seto in the southeast are sometimes counted as separate languages, and võro has its own written standard
        /// fluent speaker numbers include part of estonia's russian-speaking minority, who learn it as a second language
        /// related to <see cref="Finnish"/>; estonians, especially in the north, understand finnish better than finns understand estonian,
        /// helped by finnish television being widely watched in soviet-era estonia
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Uralic)]
        [NumberOfFluentSpeakers(1100000, 1300000)] //1.1-1.3 million
        [NumberOfNativeSpeakers(1000000, 1100000)] //1-1.1 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Finnish)]
        [SpeakerTrend(SpeakerTrend.Stable)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Finnish)]
        Estonian,

        /// <summary>
        /// kreol morisien, French-based creole, ISO 639-3 mfe
        /// home language of most of mauritius, standard orthography from 2011, taught in schools since 2012
        /// includes rodriguan creole, spoken on rodrigues (an autonomous island of mauritius, about 43,000 people)
        /// rodriguan has some differences in vocabulary and pronunciation, keeps some older features, and has fewer bhojpuri borrowings,
        /// but is nearly fully intelligible with the creole of the main island, and has no separate ISO code
        /// largely mutually intelligible with <see cref="FrenchCreoleSeychelles"/>, which is kept separate because of its constitutional status in seychelles
        /// intelligibility with <see cref="French"/> is limited for French speakers but higher in the other direction because most Mauritians know some French
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(1200000, 1300000)] //1.2-1.3 million
        [NumberOfNativeSpeakers(1000000, 1150000)] //1-1.15 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.FrenchCreoleSeychelles)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleReunion)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.FrenchCreoleAntilles, WorldLanguages.FrenchCreoleLouisiana)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.French)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleMauritius,

        /// <summary>
        /// antillean creole, kréyòl, French-based creole of the lesser antilles, ISO 639-3 gcf (guadeloupe, martinique) and acf (saint lucia, dominica)
        /// atlantic (caribbean) branch of the French creoles, formed on the french sugar islands in the 17th and 18th centuries
        /// dominica and saint lucia changed hands between france and britain several times before becoming british for good (1763 and 1814),
        /// and the creole outlived french there as the everyday language under english rule
        /// the two ISO codes are kept as one language here because the varieties are highly intelligible, the differences are mostly vocabulary,
        /// with english loanwords in saint lucia and dominica and french ones in guadeloupe and martinique
        /// no official status, french is the only official language of france (constitution article 2), and dominica and saint lucia
        /// have no official language by law, english is used in practice
        /// saint lucia has moved furthest towards recognition, with a kwéyòl version of the national anthem and a national language policy bringing it into schools
        /// speaker estimates vary widely (some cite figures in the millions, which are not credible), these ranges include the antillean diaspora in metropolitan france
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(1100000, 1500000)] //1.1-1.5 million
        [NumberOfNativeSpeakers(900000, 1200000)] //0.9-1.2 million
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.FrenchCreoleGuiana)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleHaiti, WorldLanguages.FrenchCreoleLouisiana)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.FrenchCreoleMauritius, WorldLanguages.FrenchCreoleSeychelles, WorldLanguages.FrenchCreoleReunion)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.French)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleAntilles,

        /// <summary>
        /// Vietnam - northern provinces (lạng sơn, cao bằng), with smaller communities in china and the diaspora, ISO 639-3 nut
        /// central tai branch of kra-dai, close to tày (largely mutually intelligible with it) and to the zhuang languages of southern china
        /// written in a <see cref="WritingScripts.Latin"/> tày-nùng alphabet based on vietnamese spelling (1961), and traditionally in sawndip, chinese-derived characters
        /// not to be confused with the unrelated <see cref="Nung"/> (anong) of yunnan and myanmar, which is tibeto-burman
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.KraDai)]
        [NumberOfFluentSpeakers(900000, 1100000)] //0.9-1.1 million
        [NumberOfNativeSpeakers(850000, 1000000)] //0.85-1 million
        [WrittenInScripts(WritingScripts.Latin)]
        Nùng,

        /// <summary>
        /// kreol renyone, French-based creole of reunion (an overseas department of france), ISO 639-3 rcf
        /// the oldest of the indian ocean creoles, settled from 1665 with a long early period of small farms in which french settlers
        /// lived closely with malagasy and other workers, so its grammar is closer to <see cref="French"/> and some linguists call it a semi-creole
        /// speech runs along a continuum from basilectal creole to near-French
        /// no settled standard orthography, competing systems include Lekritir 77, KWZ and Tangol
        /// no official status, french is the only official language of france (constitution article 2), regional languages are recognised as heritage only (article 75-1)
        /// formed separately from <see cref="FrenchCreoleMauritius"/>, so the two are only partially intelligible despite being neighbours
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(750000, 850000)]
        [NumberOfNativeSpeakers(600000, 750000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleMauritius, WorldLanguages.FrenchCreoleSeychelles)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.FrenchCreoleAntilles, WorldLanguages.FrenchCreoleLouisiana)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.French)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleReunion,

        /// <summary>
        /// euskara, the basque country and navarre in spain and the french basque country (labourd, lower navarre, soule), ISO 639-3 eus
        /// the only surviving pre-indo-european language of western europe, with no demonstrated relatives
        /// co-official with <see cref="Spanish"/> in the basque autonomous community and the basque-speaking zone of navarre under their statutes of autonomy,
        /// no official status in france
        /// standard basque (euskara batua) was set by the basque language academy (euskaltzaindia) from 1968, the dialects can differ a great deal
        /// suppressed in public life under franco, revived since the 1980s through basque-medium schooling, so many speakers learned it as a second language
        /// </summary>
        [Isolate]
        [FluentSpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.Revitalization | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [NativeSpeakerTrend(SpeakerTrend.Stable)]
        [NumberOfFluentSpeakers(850000, 950000)]
        [NumberOfNativeSpeakers(400000, 500000)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.Revitalization | SpeakerTrendDrivers.LanguagePolicyTowards, CountryLikeThings.Spain)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway, CountryLikeThings.France)]
        [WrittenInScripts(WritingScripts.Latin)]
        Basque,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(700000, 950000)]
        [NumberOfNativeSpeakers(600000, 750000)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Hebrew)]
        Yiddish,

        /// <summary>
        /// eastern afghanistan (laghman, kunar, nangarhar, kapisa, kabul), a dardic (indo-aryan) language, ISO 639-3 aee, glh, dda and psh for its four main varieties
        /// the varieties are only partially intelligible with each other and are grouped here under the name used in afghanistan's 2004 constitution,
        /// like <see cref="Tamazight"/> they could be split into separate entries
        /// rarely written, with a small literature and school materials in <see cref="WritingScripts.Arabic"/> script; nearly all speakers also speak <see cref="Pashto"/> or <see cref="Persian"/>
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(450000, 650000)]
        [NumberOfNativeSpeakers(400000, 600000)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Pashayi,

        /// <summary>
        /// samoa and american samoa, also spoken by the large diaspora in new zealand, australia and the united states, ISO 639-3 smo
        /// samoic branch of polynesian, more closely related to <see cref="Maori"/> and <see cref="MaoriCookIslands"/> than to <see cref="Tongan"/>
        /// declared an official language of samoa by the samoan language commission act 2014, english is also used in government, courts and schools
        /// has a formal register (tautala lelei, with t and n) and an everyday colloquial register (tautala leaga, which replaces them with k and ng)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(450000, 550000)]
        [NumberOfNativeSpeakers(400000, 510000)]
        [WrittenInScripts(WritingScripts.Latin)]
        Samoan,

        /// <summary>
        /// wales, with a small community in patagonia (y wladfa, chubut province, argentina), ISO 639-3 cym
        /// the trend is unclear because the two main sources disagree: the census counted fewer speakers aged 3 and over in 2021 (about 538,000, 17.8%)
        /// than in 2011 (about 562,000, 19.0%), while the annual population survey reports far more people who say they can speak welsh, and a rise
        /// welsh-medium schooling and the welsh government's cymraeg 2050 target of a million speakers add learners, while the traditional heartlands
        /// in the north and west lose speakers to language shift and to young people moving away
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(300000, 560000)]
        [NumberOfNativeSpeakers(150000, 250000)]
        [SpeakerTrend(SpeakerTrend.Unclear)]
        [SpeakerTrendDriver(SpeakerTrend.Growing, SpeakerTrendDrivers.LanguagePolicyTowards | SpeakerTrendDrivers.Revitalization)]
        [SpeakerTrendDriver(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway | SpeakerTrendDrivers.Emigration)]
        [WrittenInScripts(WritingScripts.Latin)]
        Welsh,

        /// <summary>
        /// southern france, the occitan valleys of italy's piedmont, and the val d'aran in catalonia, a romance language, ISO 639-3 oci
        /// includes aranese, the variety of gascon spoken in the val d'aran (about 4,000-5,000 speakers), which catalonia's 2006 statute of autonomy
        /// makes official throughout catalonia as "the occitan language, called aranese in aran"; grouped here because the dialects are largely intelligible
        /// main dialects are provençal, languedocien, gascon, limousin, auvergnat and vivaro-alpine; written with the classical norm (based on alibert, 1935)
        /// or, for provençal, the mistralian norm based on french spelling
        /// no official status in france (constitution article 2), the medieval language of the troubadours, it declined sharply in the 20th century,
        /// most native speakers are elderly, and speaker estimates vary widely
        /// closely related to <see cref="Catalan"/>
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(200000, 500000)]
        [NumberOfNativeSpeakers(100000, 200000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Catalan)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Occitan,

        /// <summary>
        /// plautdietsch, mennonite low german, ISO 639-3 pdt
        /// an east low german language that formed among mennonites in the vistula delta (now poland) from the 16th century, with dutch and frisian influence,
        /// carried to the russian empire (chortitza 1789, molotschna 1804), then to canada (1870s) and from there to mexico (1922), paraguay (1927),
        /// bolivia and belize (1950s), with smaller groups in the united states, brazil and argentina, and many russian mennonite descendants in germany
        /// most speakers are old colony and other conservative mennonites, who use standard <see cref="German"/> for church and scripture,
        /// so speaker estimates vary widely
        /// not intelligible with <see cref="PennsylvaniaDutch"/>, which comes from high (palatine) german
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.German)]
        [NumberOfFluentSpeakers(300000, 450000)]
        [NumberOfNativeSpeakers(300000, 400000)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        Plautdietsch,

        /// <summary>
        /// pennsylvania dutch, deitsch, the united states (pennsylvania, ohio, indiana and other amish and old order mennonite settlements) and ontario, ISO 639-3 pdc
        /// "dutch" comes from deitsch (german), it is not related to <see cref="Dutch"/> beyond both being west germanic
        /// developed from the palatine german dialects of 18th century immigrants to pennsylvania, with heavy english borrowing
        /// spoken by nearly all old order amish and old order mennonites, who use standard <see cref="German"/> for scripture and hymns;
        /// the number of speakers grows with those communities, without immigration or a revitalization program
        /// no standard spelling, writers use german-based or english-based spellings
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.German)]
        [NumberOfFluentSpeakers(300000, 400000)]
        [NumberOfNativeSpeakers(300000, 380000)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        PennsylvaniaDutch,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(350000, 400000)]
        [NumberOfNativeSpeakers(320000, 360000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Faroese)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Faroese)]
        Icelandic,

        /// <summary>
        /// the pamir languages, a group within the eastern iranian branch, under the name used for them in afghanistan's 2004 constitution
        /// spoken in the pamir mountains of afghanistan (badakhshan), tajikistan (gorno-badakhshan), pakistan (gilgit-baltistan, chitral) and china (tashkurgan, xinjiang)
        /// not a single language, the main ones are shughni (ISO 639-3 sgh, with rushani and bartangi), wakhi (wbl), sarikoli (srh), yazghulami (yah),
        /// ishkashimi and sanglechi (sgy), and munji (mnj), with limited intelligibility between them, so like <see cref="Tamazight"/> they could be split into separate entries
        /// mostly unwritten, written in <see cref="WritingScripts.Cyrillic"/> in tajikistan, <see cref="WritingScripts.Arabic"/> in afghanistan and pakistan, and <see cref="WritingScripts.Latin"/> in some materials
        /// nearly all speakers also speak <see cref="Persian"/> or <see cref="Tajik"/>, the main written language of the region
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(200000, 300000)]
        [NumberOfNativeSpeakers(200000, 300000)]
        [WrittenInScripts(WritingScripts.Cyrillic, WritingScripts.Arabic, WritingScripts.Latin)]
        Pamiri,

        /// <summary>
        /// the nuristani languages, a separate branch of indo-iranian alongside indo-aryan and iranian, under the name used for them in afghanistan's 2004 constitution
        /// spoken in nuristan and neighbouring parts of kunar and laghman in eastern afghanistan, with a small community (kamkata-viri, as kati) in chitral, pakistan
        /// not a single language, the main ones are kamkata-viri (ISO 639-3 bsh), ashkun (ask), waigali (wbk), vasi-vari or prasuni (prn) and tregami (trm),
        /// which are not mutually intelligible, so like <see cref="Tamazight"/> they could be split into separate entries
        /// rarely written, with a few materials in <see cref="WritingScripts.Arabic"/> script; most speakers also speak <see cref="Pashto"/> or <see cref="Persian"/>
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(120000, 220000)]
        [NumberOfNativeSpeakers(100000, 200000)]
        [WrittenInScripts(WritingScripts.Arabic)]
        Nuristani,

        /// <summary>
        /// tonga, also spoken by the diaspora in new zealand, australia and the united states, ISO 639-3 ton
        /// tongic branch of polynesian with <see cref="Niuean"/>
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(170000, 200000)]
        [NumberOfNativeSpeakers(150000, 180000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Niuean)]
        [WrittenInScripts(WritingScripts.Latin)]
        Tongan,

        /// <summary>
        /// guianese creole, kriyòl gwiyanè, French-based creole of french guiana (an overseas department of france), ISO 639-3 gcr
        /// atlantic (caribbean) branch of the French creoles, closely related to <see cref="FrenchCreoleAntilles"/>, with more portuguese and amerindian vocabulary
        /// also spoken by small communities in neighbouring brazil (amapá) and suriname
        /// the lingua franca of a very mixed population, so many of its speakers learn it as a second language, some alongside another creole such as <see cref="FrenchCreoleHaiti"/>
        /// no official status, french is the only official language of france (constitution article 2), regional languages are recognised as heritage only (article 75-1)
        /// speaker estimates vary widely between sources
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(150000, 250000)]
        [NumberOfNativeSpeakers(60000, 135000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.FrenchCreoleAntilles)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleHaiti)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.French)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleGuiana,

        /// <summary>
        /// belizean kriol, English-based creole, ISO 639-3 bzj
        /// western caribbean branch of the English creoles, closely related to jamaican patois and the miskito coast creole of nicaragua,
        /// formed among enslaved africans brought to the 18th century british logwood and mahogany camps of the bay of honduras
        /// the lingua franca of belize across ethnic lines, many speakers of spanish, garifuna and the mayan languages also speak it
        /// 49% of the population (about 181,000 people) were able to speak it in the 2022 census, behind english (75.5%) and spanish (54%)
        /// no official status, belize has no official language by law, english is used in practice
        /// standard orthography from the national kriol council (founded 1995), dictionary from 2007
        /// speech runs along a continuum from basilectal kriol to belizean english, native speaker estimates vary widely
        /// a large diaspora lives in the united states
        /// </summary>
        [Creole(WorldLanguages.English)]
        [NumberOfFluentSpeakers(200000, 280000)]
        [NumberOfNativeSpeakers(100000, 160000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.English, WorldLanguages.EnglishCreoleLeewardIslands)]
        [WrittenInScripts(WritingScripts.Latin)]
        EnglishCreoleBelize,

        /// <summary>
        /// antiguan and barbudan creole, leeward caribbean creole, English-based creole, ISO 639-3 aig
        /// eastern caribbean branch of the English creoles, spoken in antigua and barbuda, saint kitts and nevis, montserrat and anguilla,
        /// each island with its own variety (north and south antiguan, barbudan, kittitian, montserratian, anguillan), all covered by the one ISO code
        /// the main home language of about two thirds of antigua and barbuda (estimated from the 2011 census), where nearly everyone also speaks english,
        /// speech runs along a continuum from basilectal creole to standard english
        /// the home language of the large majority in saint kitts and nevis
        /// no official status, antigua and barbuda and saint kitts and nevis have no official language by law, english is used in practice
        /// a large diaspora lives in the united kingdom and the united states
        /// speaker figures are old (ethnologue, 2001-2011)
        /// </summary>
        [Creole(WorldLanguages.English)]
        [NumberOfFluentSpeakers(150000, 220000)]
        [NumberOfNativeSpeakers(120000, 160000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.English, WorldLanguages.EnglishCreoleBelize)]
        [WrittenInScripts(WritingScripts.Latin)]
        EnglishCreoleLeewardIslands,

        /// <summary>
        /// kreol seselwa, French-based creole, ISO 639-3 crs
        /// an offshoot of <see cref="FrenchCreoleMauritius"/>, brought by settlers and enslaved people from ile de france (mauritius) from 1770,
        /// separated after seychelles became a british colony of its own in 1814
        /// by the grouping rule it would sit inside <see cref="FrenchCreoleMauritius"/>, but is kept separate because the constitution of seychelles gives it national language status
        /// standard orthography from 1981, used as a medium of early schooling
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(100000, 115000)]
        [NumberOfNativeSpeakers(90000, 100000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.High, WorldLanguages.FrenchCreoleMauritius)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleReunion)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.FrenchCreoleAntilles, WorldLanguages.FrenchCreoleLouisiana)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.French)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleSeychelles,

        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [FluentSpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.Revitalization | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [NativeSpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [NumberOfFluentSpeakers(150000, 200000)]
        [NumberOfNativeSpeakers(40000, 80000)]
        [WrittenInScripts(WritingScripts.Latin)]
        Irish,

        /// <summary>
        /// new zealand, te reo māori, written with macrons for long vowels, ISO 639-3 mri
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [FluentSpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.Revitalization | SpeakerTrendDrivers.LanguagePolicyTowards)]
        [NumberOfFluentSpeakers(150000, 190000)]
        [NumberOfNativeSpeakers(20000, 50000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.MaoriCookIslands)]
        [WrittenInScripts(WritingScripts.Latin)]
        [AlsoKnownAs("Māori")]
        Maori,

        [LanguageFamily(WorldLanguageFamilies.NaDene)]
        [NumberOfFluentSpeakers(120000, 170000)]
        [NumberOfNativeSpeakers(100000, 120000)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Navajo,

        /// <summary>
        /// ireland, britain and the united states, the language of the irish travellers, ISO 639-3 sth
        /// a secret language (cryptolect) with <see cref="English"/> (hiberno-english) grammar and much of its vocabulary taken from <see cref="Irish"/>
        /// and deliberately disguised by reversing words, swapping or adding sounds, and switching syllables
        /// unusual among cryptolects because traveller children learn it at home alongside english, so it has native speakers
        /// kuno meyer and other 19th century scholars traced the disguised vocabulary to irish, some of it preserves older irish forms, so the language is likely several centuries old
        /// often kept hidden from outsiders, so speaker counts are rough; ireland recognized irish travellers as an ethnic minority in 2017
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [AlsoKnownAs("Gammon")]
        [Cryptolect(WorldLanguages.English)]
        [NumberOfFluentSpeakers(30000, 86000)]
        [NumberOfNativeSpeakers(30000, 86000)]
        [WrittenInScripts(WritingScripts.Latin)]
        Shelta,

        /// <summary>
        /// faroe islands, also spoken by faroese living in denmark, ISO 639-3 fao
        /// west nordic, its closest living relative is <see cref="Icelandic"/>. written faroese is fairly readable for icelanders, but
        /// pronunciation has drifted much further from the spelling, so speech is hard to follow
        /// the written standard was created in 1846 by v. u. hammershaimb, with an etymological spelling closer to old norse than to how it is spoken
        /// recognized as the principal language by the 1948 home rule act, <see cref="Danish"/> must still be taught and may be used in public affairs
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [NumberOfFluentSpeakers(65000, 75000)]
        [NumberOfNativeSpeakers(60000, 70000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.Icelandic)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.FertilityAboveReplacement)]
        [WrittenInScripts(WritingScripts.Latin)]
        [MutuallyIntelligibleWrittenWith(WritingScripts.Latin, LevelOfIntelligibility.Partial, WorldLanguages.Icelandic)]
        Faroese,

        /// <summary>
        /// scotland, mainly the highlands and western isles
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [FluentSpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.Revitalization)]
        [NativeSpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [NumberOfFluentSpeakers(57000, 70000)]
        [NumberOfNativeSpeakers(20000, 35000)]
        [WrittenInScripts(WritingScripts.Latin)]
        GaelicScottish,

        /// <summary>
        /// greenland, also spoken by greenlanders in denmark, ISO 639-3 kal
        /// the sole official language of greenland since the 2009 self-government act, <see cref="Danish"/> is still widely used in government, business and higher education
        /// the standard language is based on west greenlandic, east greenlandic (tunumiisut) and the inuktun of the far northwest (thule) are distinct varieties
        /// the most-spoken eskimo-aleut language, part of the inuit dialect continuum that runs across arctic canada to alaska's iñupiaq
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.EskimoAleut)]
        [NumberOfFluentSpeakers(50000, 57000)]
        [NumberOfNativeSpeakers(45000, 50000)]
        [SpeakerTrend(SpeakerTrend.Stable)]
        [WrittenInScripts(WritingScripts.Latin)]
        [AlsoKnownAs("Kalaallisut")]
        Greenlandic,

        /// <summary>
        /// most successful constructed (planned) language in the world. Created in 1887.
        /// </summary>
        [Constructed(1887)]
        [NumberOfFluentSpeakers(10000, 100000)]
        [NumberOfNativeSpeakers(1000, 2000)]
        [WrittenInScripts(WritingScripts.Latin)]
        Esperanto,

        /// <summary>
        /// cook islands (rarotongan), also spoken in new zealand and australia by the diaspora, ISO 639-3 rar
        /// closely related to new zealand <see cref="Maori"/> but a separate language
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(15000, 22000)]
        [NumberOfNativeSpeakers(10000, 15000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Maori)]
        [WrittenInScripts(WritingScripts.Latin)]
        MaoriCookIslands,

        /// <summary>
        /// hawaii, ISO 639-3 haw
        /// eastern polynesian, closely related to <see cref="Maori"/>, <see cref="MaoriCookIslands"/> and tahitian
        /// an official language of the state of hawaii, alongside english, under the 1978 amendments to the state constitution (article XV, section 4)
        /// banned as a medium of instruction in schools in 1896, by the 1980s native speakers were mostly elderly, apart from the small community on ni'ihau
        /// revived through pūnana leo preschools (from 1984) and hawaiian immersion schools, so most native speakers are now immersion-raised children and young adults
        /// the census counts about 18,000 people who speak it at home, many of them learners, native speaker estimates vary widely
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(5000, 18000)]
        [NumberOfNativeSpeakers(1000, 2000)]
        [SpeakerTrend(SpeakerTrend.Growing, SpeakerTrendDrivers.Revitalization)]
        [WrittenInScripts(WritingScripts.Latin)]
        [AlsoKnownAs("ʻŌlelo Hawaiʻi")]
        Hawaiian,

        /// <summary>
        /// Alaska Native language, spoken mainly in western Alaska.
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.EskimoAleut)]
        [NumberOfSpeakers(10000, 13000)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        [AlsoKnownAs("Yup'ik")]
        Yupik,

        /// <summary>
        /// louisiana creole, kouri-vini, French-based creole, ISO 639-3 lou
        /// atlantic (caribbean) branch of the French creoles, closest to <see cref="FrenchCreoleHaiti"/>
        /// formed among enslaved africans (many from senegambia) in 18th century french louisiana, then reinforced by
        /// the 1809-1810 arrival of about 10,000 refugees from saint-domingue (haiti) by way of cuba
        /// severely endangered, mostly elderly speakers in st martin, st landry, pointe coupee and nearby parishes, speaker estimates vary widely
        /// revitalisation since the 2010s under the kouri-vini name with a standard orthography, dictionary by valdman et al. (1998)
        /// no official status, louisiana has no official language, CODOFIL (1968) promotes french and more recently creole
        /// not the same as cajun french (louisiana french), which descends from acadian french and is a variety of <see cref="French"/>, not a creole
        /// many speakers have used both and the boundary between them can blur
        /// </summary>
        [Creole(WorldLanguages.French)]
        [NumberOfFluentSpeakers(6000, 10000)]
        [NumberOfNativeSpeakers(4000, 8000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.FrenchCreoleHaiti, WorldLanguages.FrenchCreoleAntilles)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.FrenchCreoleMauritius, WorldLanguages.FrenchCreoleSeychelles, WorldLanguages.FrenchCreoleReunion)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Limited, WorldLanguages.French)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        FrenchCreoleLouisiana,

        /// <summary>
        /// niue, vagahau niue, most speakers live in new zealand, ISO 639-3 niu
        /// tongic branch of polynesian, closer to <see cref="Tongan"/> than to new zealand <see cref="Maori"/>
        /// endangered, use is declining in the new zealand diaspora
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Austronesian)]
        [NumberOfFluentSpeakers(6000, 9000)]
        [NumberOfNativeSpeakers(4000, 7000)]
        [MutuallyIntelligibleSpokenWith(LevelOfIntelligibility.Partial, WorldLanguages.Tongan)]
        [WrittenInScripts(WritingScripts.Latin)]
        Niuean,

        /// <summary>
        /// China - Xinjiang (around Hotan, Kashgar and Yarkand), ISO 639-3 aib
        /// a secret language (cryptolect) of the äynu (abdal), a small, historically stigmatized and itinerant group, used so outsiders cannot follow
        /// <see cref="Uyghur"/> grammar with mostly <see cref="Persian"/> core vocabulary, so it is classed as turkic, some linguists call it a mixed language
        /// speakers use ordinary uyghur at home and among outsiders, so it is learned alongside uyghur rather than as a first language, used mostly by older men
        /// the äynu are not a recognized ethnic group in china and are counted as uyghurs
        /// not to be confused with the unrelated <see cref="Ainu"/> of japan
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Turkic)]
        [Cryptolect(WorldLanguages.Uyghur)]
        [NumberOfSpeakers(2000, 7000)]
        [WritingSystemUnknown]
        [AlsoKnownAs("Aynu")]
        Äynu,

        /// <summary>
        /// Athabaskan family, spoken in Arizona, New Mexico.
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NaDene)]
        [NumberOfSpeakers(2000, 3000)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Apache,

        /// <summary>
        /// Siouan language family
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Siouan)]
        [NumberOfSpeakers(2000, 2000)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Lakota,

        /// <summary>
        /// Significant revitalization efforts, including language immersion schools in Oklahoma and North Carolina.
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Iroquoian)]
        [NumberOfSpeakers(1500, 2000)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.CherokeeSyllabary, WritingScripts.Latin)]
        Cherokee,

        /// <summary>
        /// China - Yunnan (gongshan, along the nu river) and Myanmar - Kachin State, ISO 639-3 nun
        /// nungish branch of tibeto-burman, closely related to rawang
        /// in china most anong have shifted to lisu, leaving a few hundred speakers, the number of speakers in myanmar is uncertain because
        /// they are often counted with the rawang
        /// written in a <see cref="WritingScripts.Latin"/> alphabet
        /// not to be confused with the unrelated <see cref="Nùng"/> of vietnam, which is kra-dai
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.SinoTibetan)]
        [NumberOfNativeSpeakers(400, 10000)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        [AlsoKnownAs("Anong")]
        Nung,

        /// <summary>
        /// Siouan language family
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Siouan)]
        [NumberOfSpeakers(290, 300)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Dakota,

        /// <summary>
        /// less than 100 fluent speakers
        /// Hello: Hąąp
        /// Thank you: Wąąkšhą
        /// Ho-Chunk people (self-name): Hoocąk
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Siouan)]
        [NumberOfSpeakers(100, 100)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        HoChunk,

        /// <summary>
        /// britain, a secret language (cryptolect) used mostly by gay men from about the 1930s to the 1960s, ISO 639-3 pld
        /// <see cref="English"/> grammar with vocabulary from <see cref="Italian"/>, romani, <see cref="Yiddish"/>, thieves' cant, back slang, circus, theatre and sailors' slang
        /// let speakers recognize each other and talk in public while homosexuality was a crime in england and wales (until 1967)
        /// lost its secrecy when the bbc radio comedy round the horne (1965-1968) brought it to a national audience, and declined after decriminalization
        /// some words passed into british english (naff, zhoosh); since the 2000s it has had a small revival as heritage, but no reliable count of speakers exists
        /// placed with the smallest living languages rather than with the languages whose last native speaker has died
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [AlsoKnownAs("Parlyaree")]
        [Cryptolect(WorldLanguages.English)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.NeverHadNativeSpeakers)]
        [WrittenInScripts(WritingScripts.Latin)]
        Polari,

        /// <summary>
        /// Japan - Hokkaido, ISO 639-3 ain
        /// usually treated as an isolate, hokkaido, sakhalin and kuril ainu are sometimes counted as separate languages of a small ainu family,
        /// sakhalin and kuril ainu are extinct
        /// assimilation policies from the meiji era on pushed the ainu to <see cref="Japanese"/>, by the late 20th century only a few elderly native speakers
        /// remained, and whether any are still alive is unclear
        /// japan recognized the ainu as an indigenous people in 2008 and passed the ainu promotion act in 2019, which supports the language but does not make it official
        /// revitalization through classes, radio lessons, dictionaries and the upopoy national ainu museum (2020), with a small number of second language speakers
        /// written in <see cref="WritingScripts.Katakana"/>, with small katakana for final consonants (Katakana Phonetic Extensions block), and in <see cref="WritingScripts.Latin"/>
        /// </summary>
        [Isolate]
        [NumberOfFluentSpeakers(10, 100)]
        [NumberOfNativeSpeakers(0, 10)]
        [WrittenInScripts(WritingScripts.Katakana, WritingScripts.Latin)]
        Ainu,

        /// <summary>
        /// USA - Alaska (Eagle, Fairbanks) and Canada - Yukon (Dawson City), ISO 639-3 haa
        /// athabaskan, one of alaska's 20 official alaska native languages under the 2014 state law, closest to gwich'in
        /// fewer than a dozen first language speakers, all elderly, with a small second language community taught in dawson city by the tr'ondëk hwëch'in
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NaDene)]
        [NumberOfNativeSpeakers(5, 12)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        [AlsoKnownAs("Han")]
        Hän,

        /// <summary>
        /// USA - Alaska (Nikolai, Telida, McGrath), ISO 639-3 kuu
        /// athabaskan, one of alaska's 20 official alaska native languages under the 2014 state law, also called kolchan
        /// about 40 speakers in the 1990s, documented by ray and sally collins and later in andrej kibrik's grammar, fewer than 5 native speakers reported by 2020
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NaDene)]
        [NumberOfNativeSpeakers(2, 15)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        UpperKuskokwim,

        /// <summary>
        /// Mexico. Apparently the remaining two native speakers are reported to no longer speak to each other
        /// Language family: Mixe–Zoquean
        /// Chance of "Hidden" Native speakers: Extremely unlikely
        /// Speaker names: Manuel Segovia, Isidro Velázquez (also seen as Isidro Velásquez)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.MixeZoquean)]
        [NumberOfNativeSpeakers(2, 2)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WrittenInScripts(WritingScripts.Latin)]
        Ayapaneco,

        /// <summary>
        /// Peru: Amadeo García García
        /// Language family: Isolate (no known relatives)
        /// Chance of "Hidden" Native speakers: Very unlikely, though small remote chance
        /// </summary>
        [Isolate]
        [NumberOfNativeSpeakers(1, 1)]
        [SpeakerTrend(SpeakerTrend.Shrinking, SpeakerTrendDrivers.LanguageShiftAway)]
        [WritingSystemUnknown]
        Taushiro,

        /// <summary>
        /// USA - Alaska (Innoko River, the village of Holikachuk moved to Grayling in the 1960s), ISO 639-3 hoi
        /// Last known fluent speaker: Wilson "Tiny" Deacon
        /// Last known native speaker: Mary Deacon
        /// athabaskan, one of alaska's 20 official alaska native languages under the 2014 state law, one of the least documented
        /// revitalization rests on james kari's short 1978 dictionary and a learning course built by 7000 languages (Elizabeth Keating and linguist Giulia Oliverio)
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NaDene)]
        [LastKnownFluentSpeakerDied(2012)]
        [LastKnownNativeSpeakerDied(2022, 2023)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.RevitalizingLimited)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WrittenInScripts(WritingScripts.Latin)]
        Holikachuk,

        /// <summary>
        /// USA - California
        /// Last known native speaker: Marie Wilcox
        /// She did not maintain fluency thoughout her entire life, she lost fluency and gained it back later
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Yokutsan)]
        [LastKnownNativeSpeakerDied(2021)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.RevitalizingLimited)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WrittenInScripts(WritingScripts.Latin)]
        Wukchumni,

        /// <summary>
        /// USA - North Dakota
        /// Last known native speaker: Edwin Benson
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Siouan)]
        [LastKnownNativeSpeakerDied(2016)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.RevitalizingLimited)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WrittenInScripts(WritingScripts.Latin)]
        Mandan,

        /// <summary>
        /// USA (Washington State)
        /// Last known native speaker: Hazel Sampson
        /// actively taught and culturally alive.
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.Salishan)]
        [LastKnownNativeSpeakerDied(2014)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.Revitalizing)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WrittenInScripts(WritingScripts.Latin)]
        Klallam,

        /// <summary>
        /// Andaman Islands, India
        /// Last Known Native Speaker: Boa Sr.
        /// One of the clearest modern examples of language extinction.
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.GreatAndamanese)]
        [LastKnownNativeSpeakerDied(2010)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.Extinct)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WritingSystemUnknown]
        Bo,

        /// <summary>
        /// USA  - Alaska
        /// Last Known Native Speaker: Marie Smith Jones
        /// Revitalization is active. Language learners but no native speakers.
        /// The revival depends on a very small group, most notably Guillaume Leduey, a French learner who taught himself from archives.
        /// There's no steady flow of new learners.
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NaDene)]
        [LastKnownNativeSpeakerDied(2008)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.RevitalizingLimited)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WrittenInScripts(WritingScripts.Latin)]
        Eyak,

        /// <summary>
        /// Caucasus/Turkey
        /// Last Known Native Speaker: Tevfik Esenç
        /// well-documented by linguists like Georges Dumézil (1898–1986).
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.NorthwestCaucasian)]
        [LastKnownNativeSpeakerDied(1992)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.Extinct)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WritingSystemUnknown]
        Ubykh,

        /// <summary>
        /// USA - California
        /// Last Known Native Speaker: Laura Fish Somersal
        /// not given <see cref="LanguageFamilyAttribute"/> or <see cref="IsolateAttribute"/>: usually treated as an isolate, but a relationship with
        /// the extinct yuki language of california (yuki-wappo) has been proposed and is still debated, and it is sometimes placed in the disputed hokan grouping
        /// </summary>
        [LastKnownNativeSpeakerDied(1990)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.Extinct)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WritingSystemUnknown]
        Wappo,

        /// <summary>
        /// USA - California
        /// Last Known Native Speaker: Ishi
        /// One of the earliest and best-documented "last speaker" cases
        /// not given <see cref="LanguageFamilyAttribute"/> or <see cref="IsolateAttribute"/>: yana and its dialects (northern, central and southern yana, and yahi, ishi's dialect)
        /// make up the small yanan family, which is often placed in the disputed hokan grouping, so it is either a one-language family or an isolate depending on
        /// whether the dialects are counted as separate languages
        /// </summary>
        [LastKnownNativeSpeakerDied(1916)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.Extinct)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [WritingSystemUnknown]
        Yana,

        /// <summary>
        /// vulgar latin vs classical latin (modern speakers are trained on the older classical latin)
        /// most functional latin speakers today are academics
        /// the pope(s)' latin capabilities are functional, not conversational
        /// There might not have been any true native speakers of classical latin, as it was an artificial, formal, high register langue, 
        /// maybe some aristocratic or elites might have gotten the closest
        /// </summary>
        [LanguageFamily(WorldLanguageFamilies.IndoEuropean)]
        [LastKnownNativeSpeakerDied(800, 900)]
        [NoNativeSpeakersStatus(NoNativeSpeakersStatus.ContinuedAsSecondLanguage)]
        [NumberOfFluentSpeakers(0, 0)]
        [NumberOfNativeSpeakers(0, 0)]
        [NumberOfSomewhatFunctionalSpeakers(1000, 5000)]
        [OfficialLanguageOf(OfficialLanguageContext.Vatican)]
        [WrittenInScripts(WritingScripts.Latin)]
        Latin,
    }

    public static class World
    {
        public static class English
        {
            public static class Countries
            {
                public static class UnitedStates { }
                public static class UnitedKingdom { }
                public static class Australia { }
            }
        }
        public static class French
        {
            public static class Diplomacy { }
        }

        public static class Swedish
        {
            public static class Embassy
            {
                public static class Universal { }
            }
        }

        public static class Arabic
        {
            public static class Religion
            {
                public static class Islam
                {
                    public static class Person
                    {
                        public static class Muslim { }
                    }
                    public static class Divided
                    {
                        public static class Sunni { }
                        public static class Shiite { }
                    }
                }
            }
        }

        public static class Spanish
        {
            public static class Influenza { }
            public static class Flu { }
            public static class Epidemic { }
            public static class Over { }
        }

        public static class Vietnamese
        {
            public static class War { }
            public static class Over { }
            public static class Communism { }
            public static class Won { }
        }

        public static class Korean
        {
            public static class War { }
            public static class Over { }
            public static class Standstill { }
            public static class North
            {
                public static class Place { }
                public static class To { }
                public static class Live { }
                public static class Terrible
                {
                    public static class Trying { }
                    public static class To { }
                    public static class Acquire { }
                    public static class Ballistic { }
                    public static class Nuclear { }
                    public static class Weapons { }
                }
            }
            public static class South
            {
                public static class Good { }
                public static class Place { }
                public static class To { }
                public static class Live { }
                public static class Because { }
                public static class Capitalism { }
            }
        }

        public static class War
        {
            public static class World
            {
                public static class First
                {
                    public static class Entente
                    {
                        public static class Italy { }
                        public static class Russia { }
                        public static class UnitedKingdom { }
                    }
                    public static class Won { }
                    public static class Over { }
                    public static class CentralPowers
                    {
                        public static class Germany
                        {
                            public static class Result { }
                            public static class Weimar { }
                            public static class Republic { }
                            public static class Hyperinflation { }
                        }
                        public static class Austria { }
                        public static class Hungary { }
                        public static class Ottoman { }
                        public static class Empire { }
                    }

                }
                public static class Second
                {
                    public static class Over { }
                    public static class Allies { }
                    public static class Won { }
                    public static class Beat { }
                    public static class Axis { }
                    public static class Bloodiest { }
                    public static class War { }
                    public static class On { }
                    public static class Earth { }
                }
            }
        }
    }
}
