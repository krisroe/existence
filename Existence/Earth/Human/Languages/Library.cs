using System;
using Existence.Earth.Alphabet;
using Existence.Earth.Countries;
using Existence.Earth.Human;
using Existence.Time;

namespace Existence.Earth.Languages
{
    /// <summary>
    /// the genealogical family of a <see cref="WorldLanguages"/> value
    /// </summary>
    public class LanguageFamilyAttribute : Attribute
    {
        public WorldLanguageFamilies Family { get; set; }
        public LanguageFamilyAttribute(WorldLanguageFamilies Family)
        {
            this.Family = Family;
        }
    }

    /// <summary>
    /// a creole (or expanded pidgin) whose vocabulary comes mainly from the Lexifier, linguists differ on whether creoles belong to the lexifier's family,
    /// so <see cref="LanguageFamilyAttribute"/> is not applied
    /// </summary>
    public class CreoleAttribute : Attribute
    {
        public WorldLanguages Lexifier { get; set; }
        public CreoleAttribute(WorldLanguages Lexifier)
        {
            this.Lexifier = Lexifier;
        }
    }

    /// <summary>
    /// a cryptolect, or secret language: a way of speaking that a group uses so that outsiders cannot follow what is said
    /// it is usually not a full language of its own, speakers keep the grammar of the BaseLanguage, the everyday language around them,
    /// and swap in vocabulary outsiders do not know, borrowed from another language, made up, or disguised by changing the shape of base language words
    /// typically used by marginalized, itinerant or criminal groups and trades
    /// speakers grow up in the base language and learn the secret vocabulary alongside it, so they rarely have native speakers of their own
    /// <see cref="LanguageFamilyAttribute"/> is still applied, following the family of the BaseLanguage whose grammar it keeps
    /// </summary>
    public class CryptolectAttribute : Attribute
    {
        public WorldLanguages BaseLanguage { get; set; }
        public CryptolectAttribute(WorldLanguages BaseLanguage)
        {
            this.BaseLanguage = BaseLanguage;
        }
    }

    /// <summary>
    /// the same concept as <see cref="CryptolectAttribute"/>, which is the term used on <see cref="WorldLanguages"/> values
    /// </summary>
    public class SecretLanguageAttribute : CryptolectAttribute
    {
        public SecretLanguageAttribute(WorldLanguages BaseLanguage) : base(BaseLanguage)
        {
        }
    }

    /// <summary>
    /// a language deliberately created by a person or group rather than descended from an earlier language
    /// </summary>
    public class ConstructedAttribute : Attribute
    {
        public int YearCreated { get; set; }
        public ConstructedAttribute(int YearCreated)
        {
            this.YearCreated = YearCreated;
        }
    }

    /// <summary>
    /// a language with no demonstrated relatives
    /// </summary>
    public class IsolateAttribute : Attribute
    {
    }

    public enum WritingDirections
    {
        /// <summary>
        /// characters run left to right in horizontal lines, lines progress top to bottom
        /// </summary>
        LeftToRight,

        /// <summary>
        /// characters run right to left in horizontal lines, numbers and embedded left to right text still run left to right
        /// </summary>
        RightToLeft,

        /// <summary>
        /// characters run top to bottom in vertical columns, columns progress right to left (Chinese, Japanese, Korean)
        /// </summary>
        TopToBottomColumnsRightToLeft,

        /// <summary>
        /// characters run top to bottom in vertical columns, columns progress left to right (Mongolian)
        /// </summary>
        TopToBottomColumnsLeftToRight,
    }

    public class WritingScriptDirectionAttribute : Attribute
    {
        public WritingDirections Direction { get; set; }
        public WritingScriptDirectionAttribute(WritingDirections Direction)
        {
            this.Direction = Direction;
        }
    }

    /// <summary>
    /// the directions a script can be written in, most commonly used first
    /// </summary>
    public class WritingScriptDirectionsAttribute : Attribute
    {
        public WritingDirections[] Directions { get; set; }
        public WritingScriptDirectionsAttribute(params WritingDirections[] Directions)
        {
            this.Directions = Directions;
        }
    }

    public class UnicodeEncodingDetailAttribute : TextAttribute
    {
        public string Detail
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
            }
        }
        public UnicodeEncodingDetailAttribute(string Detail) : base(Detail)
        {
        }
    }

    /// <summary>
    /// the scripts a language can be written in, most commonly used first
    /// </summary>
    public class WrittenInScriptsAttribute : Attribute
    {
        public WritingScripts[] Scripts { get; set; }
        public WrittenInScriptsAttribute(params WritingScripts[] Scripts)
        {
            this.Scripts = Scripts;
        }
    }

    /// <summary>
    /// no known writing system of its own, e.g. only recorded in linguists' phonetic transcriptions
    /// </summary>
    public class WritingSystemUnknownAttribute : Attribute
    {
    }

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
        /// <summary>
        /// the countries' constitution is the source of the officialness, and none of the special constitutional conditions apply
        /// </summary>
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
    /// applied to alphabet values using the compound Latinate prefix-number format
    /// </summary>
    public class CompoundLatinatePrefixNumberAttribute : Attribute
    {
    }
}
