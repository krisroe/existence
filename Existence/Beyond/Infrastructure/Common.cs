
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Existence.Beyond.JudgmentDay;
using Existence.Earth;
using Existence.Earth.FieldsOfStudy.Psychology;
using Existence.Earth.Human.People;
using Existence.Earth.Human.Politics;
using Existence.Logic.Random;
using Existence.Time;

namespace Existence.Beyond.Infrastructure
{
    public enum VersionHistory
    {
        [BeyondObjectVersion(1, 0, 0, 0)]
        [YearDate(2025, 10, 25)]
        FixMissingVersionHistoryAddCorrectnessForThumbOnTheScale,

        [BeyondObjectVersion(1, 1, 0, 0)]
        [YearDate(2026, 11, 2)]
        AddNoneAndComplicatedCorrectness,
    }

    internal class ZLevelAttribute : Attribute
    {
        internal ZLevel ZLevel { get; set; }
        internal ZLevelAttribute(ZLevel ZLevel)
        {
            this.ZLevel = ZLevel;
        }
    }
    internal class CosmicZLevelAttribute : ZLevelAttribute
    {
        internal CosmicZLevelAttribute(ZLevel CosmicZLevel) : base(CosmicZLevel) { }
    }
    internal class PersonalZLevelAttribute : ZLevelAttribute
    {
        internal PersonalZLevelAttribute(ZLevel PersonalZLevel) : base(PersonalZLevel) { }
    }

    internal enum ZLevel
    {
        Zero = 0,
        One = 1,
        Two = 2,
        Four = 4,
    }


    internal enum PlaceType
    {
        Home,
        Church,
        School,
    }

    public enum EmotionalCapacity
    {
        None,
        Minimal,
        Developed,
        Normal
    }

    internal enum CosmicProcess
    {
        RealityManipulation
    }

    internal enum CosmicResponsibility
    {
        Irresponsible,
        Responsible
    }

    internal enum CosmicTimeScale
    {
        HumanShortTerm,
        HumanLongTerm,
    }

    internal enum CosmicTimeInterval
    {
        Days,
        Months,
    }

    internal class CosmicPayday
    {
        internal CosmicPayday(int Amount, string Reason)
        {
            this.Amount = Amount;
            this.Reason = Reason;
        }
        internal int Amount { get; set; }
        internal string Reason { get; set; }
    }

    internal class CosmicCharity
    {
        internal CosmicCharity(int Amount, int Target, string Reason)
        {
            this.Amount = Amount;
            this.Target = Target;
            this.Reason = Reason;
        }
        internal int Amount { get; set; }
        internal int Target { get; set; }
        internal string Reason { get; set; }
    }

    internal class IsReleasedAttribute : Attribute
    {
        internal bool IsReleased { get; set; }
        internal IsReleasedAttribute(bool IsReleased)
        {
            this.IsReleased = IsReleased;
        }
    }

    internal class ExplanationAttribute : SingularObjectAttribute
    {
        internal string Explanation { get; set; }
        internal ExplanationAttribute(string explanation)
        {
            Explanation = explanation;
        }
    }


    internal class BeyondObjectVersionAttribute : Attribute
    {
        internal Version Version { get; set; }
        internal BeyondObjectVersionAttribute(int Major, int Minor, int Build, int Revision)
        {
            this.Version = new Version(Major, Minor, Build, Revision);
        }
    }

    internal class TimelessPurposeAttribute : Attribute
    {
        internal string Purpose { get; set; }
        internal TimelessPurposeAttribute(string Purpose)
        {
            this.Purpose = Purpose;
        }
    }

    internal class CosmicProcessResponsibilityAttribute : Attribute
    {
        internal CosmicResponsibility Responsibility { get; set; }
        internal CosmicProcess Process { get; set; }
        internal CosmicProcessResponsibilityAttribute(CosmicProcess Process, CosmicResponsibility Responsibility)
        {
            this.Process = Process;
            this.Responsibility = Responsibility;
        }
    }
    
    internal class CosmicTimeScaleAttribute : Attribute
    {
        internal CosmicTimeScale TimeScale { get; set; }
        internal CosmicTimeInterval Interval { get; set; }
        internal CosmicTimeScaleAttribute(CosmicTimeScale TimeScale, CosmicTimeInterval Interval)
        {
            this.TimeScale = TimeScale;
            this.Interval = Interval;
        }
    }
   
    internal abstract class SubmissionBase
    {
        internal virtual List<LevelJustification> GetLevelJustifications()
        {
            throw new InvalidOperationException();
        }
        internal virtual List<TimelessChange>? GetTimelessChanges()
        {
            return null;
        }
    }

    internal abstract class JudgmentDayBase
    {
        internal virtual List<LevelJustification> GetLevelJustifications()
        {
            throw new InvalidOperationException();
        }
        internal virtual List<CosmicCharity>? GetCosmicCharity()
        {
            return null;
        }
        internal virtual List<TimelessChange>? GetTimelessChanges()
        {
            return null;
        }
        internal virtual List<MissingInformation>? GetMissingInformation()
        {
            throw new InvalidOperationException();
        }
    }

    internal abstract class ThumbOnTheScaleBase
    {
        internal virtual List<LevelJustification> GetLevelJustifications()
        {
            throw new InvalidOperationException();
        }
        internal virtual List<TimelessChange>? GetTimelessChanges()
        {
            return null;
        }
        internal virtual List<MissingInformation>? GetMissingInformation()
        {
            throw new InvalidOperationException();
        }
        internal virtual List<MistakeInformation>? GetMistakeInformation()
        {
            return null;
        }
    }

    internal class MissingInformation
    {
        internal string Info { get; set; }
        internal MissingInformation(string Info)
        {
            this.Info = Info;
        }
    }
    internal class MistakeInformation
    {
        internal string Info { get; set; }
        internal MistakeInformation(string Info)
        {
            this.Info = Info;
        }
    }

    internal abstract class CosmicCharityBase
    {
        internal abstract List<CosmicCharity> GetCosmicCharity();
    }

    internal abstract class CosmicPaydayBase
    {
        internal abstract List<CosmicPayday> GetCosmicPayday();
    }

    internal class TerminalEvent
    {
        internal string EventName { get; set; }
        internal BaseEvent[] PreviousEvents { get; set; }
        internal TerminalEvent(string EventName, params BaseEvent[] PreviousEvents)
        {
            this.EventName = EventName;
            this.PreviousEvents = PreviousEvents;
        }
    }

    public class BaseEvent
    {
        internal string EventName { get; set; }

        internal BaseEvent(string EventName)
        {
            this.EventName = EventName;
        }
    }

    public class MultiEvent : BaseEvent
    {
        public IList<BaseEvent> Events;
        public MultiEvent(string EventName, BaseEvent[] Events) : base(EventName)
        {
            List<BaseEvent> baseEvents = new List<BaseEvent>(Events);
            RandomLogic.RandomType randomValue = (RandomLogic.RandomType)RandomNumberGenerator.GetInt32(0, 4);
            RandomLogic.LinqHandling linqHandling = (RandomLogic.LinqHandling)RandomNumberGenerator.GetInt32(0, 3);
            this.Events = RandomLogic.DoFisherYatesKnuthRandomizer(baseEvents, null, randomValue, linqHandling);
        }
    }

    public class LessonEvent : BaseEvent
    {
        public LessonEvent(string EventName) : base(EventName)
        {
        }
    }

    public class OrderedEvents
    {
        public BaseEvent? PreviousEvent { get; set; }
        public LinkedList<BaseEvent> ChainedEvents { get; set; }
        public OrderedEvents(BaseEvent? PreviousEvent, IEnumerable<BaseEvent> OrderedEvents)
        {
            this.PreviousEvent = PreviousEvent;
            ChainedEvents = new LinkedList<BaseEvent>();
            foreach (BaseEvent next in OrderedEvents)
            {
                ChainedEvents.AddLast(next);
            }
            if (ChainedEvents.Count == 0) throw new InvalidOperationException();
        }
        public BaseEvent[] GetEventsAsArray()
        {
            BaseEvent[] ret = new BaseEvent[ChainedEvents.Count];
            int i = 0;
            var enumerator= ChainedEvents.GetEnumerator();
            while (enumerator.MoveNext())
            {
                ret[i] = enumerator.Current;
                i++;
            }
            return ret;
        }
    }

    internal class PoliticalPhilosophyEvent : BaseEvent
    {
        internal PoliticalPhilosophies Philosophy { get; set; }
        internal PoliticalPhilosophyEvent(PoliticalPhilosophies Philosophy, string Event) : base(Event)
        {
            this.Philosophy = Philosophy;
        }
    }

    internal class VoteEvent : BaseEvent
    {
        internal int? Who { get; set; }
        internal bool? Won { get; set; }
        internal VoteEvent(int? Who, string What, bool? Won) : base(What)
        {
            this.Who = Who;
            this.Won = Won;
        }
    }

    internal class VotedAtLocationAttribute : Attribute
    {
        public int Location { get; set; }
        public VotedAtLocationAttribute(int Location)
        {
            this.Location = Location;
        }
    }

    public class SongEvent : BaseEvent
    {
        internal SongEvent(string SongName) : base(SongName)
        {
        }
    }

    internal class TimelessSongEvent : BaseEvent
    {
        internal int Owner { get; set; }
        internal TimelessSongEvent(string SongName, int Owner) : base(SongName)
        {
            this.Owner = Owner;
        }
    }

    /// <summary>
    /// rewriting lyrics for funny or satirical purposes
    /// </summary>
    internal class ParodySongEvent : SongEvent
    {
        internal string Source { get; set; }
        internal PeopleEnumerated Parodyer { get; set; }
        internal ParodySongEvent(PeopleEnumerated Parodyer, string SongName, string Source) : base(SongName)
        {
            this.Parodyer = Parodyer;
            this.Source = Source;
        }
    }

    /// <summary>
    /// rewriting lyrics for serious or artistic purposes
    /// </summary>
    internal class ContrafactumSongEvent : SongEvent
    {
        internal string Source { get; set; }
        internal PeopleEnumerated Contrafactumer { get; set; }
        internal ContrafactumSongEvent(PeopleEnumerated Contrafactumer, string SongName, string Source) : base(SongName)
        {
            this.Contrafactumer = Contrafactumer;
            this.Source = Source;
        }
    }

    public class OriginalSongEvent : SongEvent
    {
        internal OriginalSongEvent(string SongName) : base(SongName)
        {
        }
    }

    internal enum SongInterpretationLevel
    {
        ModernHuman,
        IntergalacticPulsarTime,
        PostIntergalacticPulsarTime,
    }

    internal class SongInterpretationLevelsAttribute : Attribute
    {
        internal SongInterpretationLevel[] Levels { get; set; }

        internal SongInterpretationLevelsAttribute(params SongInterpretationLevel[] Levels)
        {
            this.Levels = Levels;
        }
    }

    internal class CosmicRequest : Attribute
    {
        internal string Request { get; set; }
        internal CosmicRequest(string Request)
        {
            this.Request = Request;
        }
    }

    internal class DefiningCharacteristicsAttribute : Attribute
    {
        internal string[] Characteristics { get; set; }
        internal DefiningCharacteristicsAttribute(params string[] Characteristics)
        {
            this.Characteristics = Characteristics;
        }
    }

    internal class CatchPhraseAttribute : Attribute
    {
        internal string CatchPhrase { get; set; }
        internal CatchPhraseAttribute(string CatchPhrase)
        {
            this.CatchPhrase = CatchPhrase;
        }
    }

    internal class TimelessChange
    {
        internal string Description { get; set; }
        internal TimelessChange(string Description)
        {
            this.Description = Description;
        }
    }

    internal class SomeoneSaidSomethingAndIFoundOutViaHearsay : BaseEvent
    {
        internal int PersonWhoSaidIt { get; set; }
        internal int PersonWhoToldMe { get; set; }
        internal int Location { get; set; }
        internal SomeoneSaidSomethingAndIFoundOutViaHearsay(string WhatWasSaid, int PersonWhoSaidIt, int PersonWhoToldMe, int Location) : base(WhatWasSaid)
        {
            this.PersonWhoSaidIt = PersonWhoSaidIt;
            this.PersonWhoToldMe = PersonWhoToldMe;
            this.Location = Location;
        }
    }

    internal class SomeoneTouchedSomeoneElse : BaseEvent
    {
        internal int TouchingPerson { get; set; }
        internal int TouchedPerson { get; set; }
        internal SomeoneTouchedSomeoneElse(string Description, int TouchingPerson, int TouchedPerson) : base(Description)
        {
            this.TouchingPerson = TouchingPerson;
            this.TouchedPerson = TouchedPerson;
        }
    }

    internal class SomeoneFeltEmotion : BaseEvent
    {
        internal int Who { get; set; }
        internal SomeoneFeltEmotion(string Description, int Who, Emotions Emotion) : base(Description)
        {
            this.Who = Who;
        }
    }

    internal class DeathEvent : BaseEvent
    {
        internal int Who { get; set; }
        internal DateTime Date { get; set; }
        internal CausesOfDeath Cause { get; set; }
        internal DeathEvent(string Description, int Who, int Year, int Month, int Day, CausesOfDeath Cause) : base(Description)
        {
            this.Who = Who;
            this.Date = new DateTime(Year, Month, Day);
            this.Cause = Cause;
        }
    }
    internal class MindDeathEvent : DeathEvent
    {
        internal MindDeathEvent(string Description, int Who, int Year, int Month, int Day, CausesOfDeath Cause)
            : base(Description, Who, Year, Month, Day, Cause)
        {
        }
    }
    internal class BodyDeathEvent : DeathEvent
    {
        internal BodyDeathEvent(string Description, int Who, int Year, int Month, int Day, CausesOfDeath Cause)
            : base(Description, Who, Year, Month, Day, Cause)
        {
        }
    }

    internal class Pet
    {
        /// <summary>
        /// integer value representing the pet
        /// </summary>
        internal int? PetValue { get; set; }
        internal PetTypes PetType { get; set; }
        internal List<string> Names { get; set; }
        internal TruthClassification TruthClass { get; set; }
        internal string? DefiningCharacteristics { get; set; }
        internal string? CatchPhrase { get; set; }
        internal PetEyeColors[]? EyeColors { get; set; }
        internal Sexes? Sex { get; set; }
        internal int? BirthYear { get; set; }

        internal Pet(string Name, PetTypes PetType, TruthClassification TruthClass) : this(null, Name, PetType, TruthClass)
        {
        }

        internal Pet(int? PetValue, string Name, PetTypes PetType, TruthClassification TruthClass)
        {
            if (string.IsNullOrEmpty(Name))
            {
                throw new InvalidOperationException();
            }
            this.PetValue = PetValue;
            this.Names = new List<string>() { Name };
            this.PetType = PetType;
            this.TruthClass = TruthClass;
        }
    }

    internal class TruthClassificationAttribute : Attribute
    {
        internal TruthClassification TruthClass { get; set; }
        internal TruthClassificationAttribute(TruthClassification TruthClass)
        {
            this.TruthClass = TruthClass;
        }
    }

    internal enum TruthClassification
    {
        Fictional,
        Nonfictional,
        Metaphorical,
    }

    internal class FloatingTimelineAttribute : Attribute
    {
        internal int Year { get; set; }
        internal FloatingTimelineAttribute(int Year)
        {
            this.Year = Year;
        }
    }


    internal class PetGraveyard
    {
        internal TruthClassification TruthClass { get; set; }
        internal List<Pet> Pets { get; set; }
        internal PetGraveyard(TruthClassification TruthClass)
        {
            this.TruthClass = TruthClass;
            this.Pets = new List<Pet>();
        }
        internal void AddPet(Pet Pet)
        {
            //metaphorical pets can go in any type of pet graveyard
            //fictional pets can be in only fictional pet graveyards
            //nonfictional pets can be in only nonfictional pet graveyards
            bool allowed = false;
            if (this.TruthClass == TruthClassification.Nonfictional)
            {
                allowed = Pet.TruthClass == TruthClassification.Nonfictional || Pet.TruthClass == TruthClassification.Metaphorical;
            }
            else if (this.TruthClass == TruthClassification.Fictional)
            {
                allowed = Pet.TruthClass == TruthClassification.Fictional || Pet.TruthClass == TruthClassification.Metaphorical;
            }
            else if (this.TruthClass == TruthClassification.Metaphorical)
            {
                allowed = Pet.TruthClass == TruthClassification.Metaphorical;
            }
            else
            {
                throw new InvalidOperationException();
            }
            if (!allowed)
            {
                throw new InvalidOperationException();
            }
            this.Pets.Add(Pet);
        }
    }

    internal class CorrespondsToAttribute : Attribute
    {
        internal int Who { get; set; }
        internal CorrespondsToAttribute(int Who)
        {
            this.Who = Who;
        }
    }

    internal class LevelJustification
    {
    }

    internal class NumberJustification : LevelJustification
    {
        internal int Number;
        internal string Object;
        internal string Explanation;
        public NumberJustification(int Number, string Object, string Explanation)
        {
            this.Number = Number;
            this.Object = Object;
            this.Explanation = Explanation;
        }
    }

    internal class AccomplishmentJustification : LevelJustification
    {
        internal string Accomplishment { get; set; }
        internal AccomplishmentJustification(string Accomplishment)
        {
            this.Accomplishment = Accomplishment;
        }
    }

    internal class ProofJustification : LevelJustification
    {
        internal string Proved { get; set; }
        internal ProofJustification(string Proved)
        {
            this.Proved = Proved;
        }
    }

    internal class DocumentationJustification : LevelJustification
    {
        internal string Thing { get; set; }
        public DocumentationJustification(string Thing)
        {
            this.Thing = Thing;
        }
    }

    internal class DocumentsJustification : LevelJustification
    {
        internal string[] Documents { get; set; }
        internal DocumentsJustification(params string[] Documents)
        {
            this.Documents = Documents;
        }
    }

    internal class Meme
    {
    }

    internal class MemeJustification : LevelJustification
    {
        internal Meme Meme { get; set; }
        internal MemeJustificationType Justification { get; set; }
        public MemeJustification(Meme Meme, MemeJustificationType Justification)
        {
            this.Meme = Meme;
            this.Justification = Justification;
        }
    }

    internal enum MemeJustificationType
    {
        InterpretMemeMeaning
    }

    internal class ReleaseProgramJustification : LevelJustification
    {
        internal string Program { get; set; }
        internal string Purpose { get; set; }
        public ReleaseProgramJustification(string Program, string Purpose)
        {
            this.Program = Program;
            this.Purpose = Purpose;
        }
    }

    internal class ReleaseSongJustification : LevelJustification
    {
        internal SongEvent? Song { get; set; }
        internal ImportantSongs? ImportantSong { get; set; }
        internal SongJustificationType Justification { get; set; }
        internal ReleaseSongJustification(SongEvent Song, SongJustificationType Justification)
        {
            this.Song = Song;
            this.ImportantSong = null;
            this.Justification = Justification;
        }
        internal ReleaseSongJustification(ImportantSongs ImportantSong, SongJustificationType Justification)
        {
            this.Song = null;
            this.ImportantSong = ImportantSong;
            this.Justification = Justification;
        }
    }
    internal enum SongJustificationType
    {
        ReleaseSong,
        ReleaseSongMeaning,
        InterpretSongMeaning,
    }

    internal class MaleSiblingCountAttribute : SiblingCountAttribute
    {
        internal MaleSiblingCountAttribute(int MinCount, int MaxCount) : base(MinCount, MaxCount, Sexes.Male)
        {
        }
    }

    internal class FemaleSiblingCountAttribute : SiblingCountAttribute
    {
        internal FemaleSiblingCountAttribute(int MinCount, int MaxCount) : base(MinCount, MaxCount, Sexes.Female)
        {

        }
    }

    internal class SiblingCountAttribute : Attribute
    {
        internal int MinCount { get; set; }
        internal int MaxCount { get; set; }
        internal Sexes Sex { get; set; }
        internal SiblingCountAttribute(int MinCount, int MaxCount, Sexes Sex)
        {
            this.MinCount = MinCount;
            this.MaxCount = MaxCount;
            this.Sex = Sex;
        }
    }

    internal class MeAttribute : Attribute
    {
    }

    internal static class TimelessStatic
    {
        internal const string TO_BE_DETERMINED = "*";
    }

    public enum ThumbOnTheScaleAmount
    {
        None = 0,
        Half = 1,
        Full = 2
    }

    public enum ThumbOnTheScaleImportance
    {
        High = 0,
        Medium = 1,
        Low = 2
    }

    public enum Correctness
    {
        /// <summary>
        /// correctness not specified
        /// </summary>
        None = 0,
        /// <summary>
        /// fundamentally correct
        /// </summary>
        Correct = 1,
        /// <summary>
        /// fundamentally incorrect
        /// </summary>
        Incorrect = 2,
        /// <summary>
        /// too early to tell
        /// </summary>
        Future = 3,
        /// <summary>
        /// neither fundamentally correct nor fundamentally incorrect, requires significant explanation
        /// </summary>
        Complicated = 4,
        /// <summary>
        /// it is impossible to tell whether the correctness was any correct or any incorrect or a mixture of the two
        /// </summary>
        Indeterminate = 5,
    }

    internal class ThumbOnTheScaleAttribute : Attribute
    {
        public int Target { get; set; }
        public ThumbOnTheScaleAmount Amount { get; set; }
        public ThumbOnTheScaleImportance Importance { get; set;  }
        public int Prediction { get; set; }
        public int Winner { get; set; }
        public Correctness PredictionCorrectness { get; set; }
        public Correctness ThumbOnTheScaleHindsightCorrectness { get; set; }
        public string? Explanation { get; set; }
        public ThumbOnTheScaleAttribute(int Target, 
                                        ThumbOnTheScaleAmount Amount, 
                                        ThumbOnTheScaleImportance Importance, 
                                        int Prediction, 
                                        int Winner, 
                                        Correctness PredictionCorrectness, 
                                        Correctness ThumbOnTheScaleHindsightCorrectness)
        {
            this.Target = Target;
            this.Amount = Amount;
            this.Importance = Importance;
            this.Prediction = Prediction;
            this.Winner = Winner;
            this.PredictionCorrectness = PredictionCorrectness;
            this.ThumbOnTheScaleHindsightCorrectness = ThumbOnTheScaleHindsightCorrectness;
        }
        public ThumbOnTheScaleAttribute(int Target, 
                                        ThumbOnTheScaleAmount Amount,
                                        ThumbOnTheScaleImportance Importance,
                                        int Prediction,
                                        int Winner,
                                        Correctness PredictionCorrectness,
                                        Correctness ThumbOnTheScaleHindsightCorrectness,
                                        string Explanation)
            : this(Target, Amount, Importance, Prediction, Winner, PredictionCorrectness, ThumbOnTheScaleHindsightCorrectness)
        {
            this.Explanation = Explanation;
        }
    }

    public class JudgableReligionsAttribute : Attribute
    {
        public int[] Religions { get; set; }
        public JudgableReligionsAttribute(params int[] Religions)
        {
            this.Religions = Religions;
        }
    }

    public class ReligionAttribute : Attribute
    {
        public int Religion { get; set; }
        public ReligionAttribute(int Religion)
        {
            this.Religion = Religion;
        }
    }

    public class PersonAttribute : Attribute
    {
        public int Person { get; set; }
        public PersonAttribute(int Person)
        {
            this.Person = Person;
        }
    }

    public class WitnessAttribute : Attribute
    {
        public int Witness { get; set; }
        public WitnessAttribute(int Witness)
        {
            this.Witness = Witness;
        }
    }

    public class CoworkerAttribute : Attribute
    {
        public int Coworker { get; set; }
        public CoworkerAttribute(int Coworker)
        {
            this.Coworker = Coworker;
        }
    }

    public class SinTypeAttribute : SingularObjectAttribute
    {
        public SinType SinType { get; set; }
        public SinTypeAttribute(SinType SinType)
        {
            this.SinType = SinType;
        }
    }

    public class SinTypesAttribute : Attribute
    {
        public SinType[] SinTypes { get; set; }
        public SinTypesAttribute(params SinType[] SinTypes)
        {
            this.SinTypes = SinTypes;
        }
    }

    public class IsDisqualifyingSin : Attribute
    {
    }

    public enum SinType
    {
        ActingOutsideTheRules,
        AdHominim,
        Arrogance,
        BackhandedCompliments,
        BadHabit,
        BadParenting,
        BreakingDoctorsOrders,
        BreakingTheLaw,

        /// <summary>
        /// breaking the rules. This makes no difference between de jure and
        /// de facto rules.
        /// </summary>
        BreakingTheRules,

        Cheating,
        CrudeLanguage,
        Cruelty,
        CuttingInLine,
        Deceit,
        DefianceOfAuthority,
        Disorder,
        Disrespect,
        DisrespectOfReligion,
        Disruption,
        DoingWhatYouThinkYoureSupposedToDo,
        Domination,
        EjectedFromClassroom,
        Elitism,
        EmbarrassingBehavior,
        ExaggeratedSelfImportance,
        ExposePersonalInformation,
        ExposeSickness,
        FactCheckingMistake,
        FailureToDistinguishFactAndFiction,
        Fake911Call,
        FalseAccusation,
        FindSomethingInappropriateFunny,
        FlippantRemarks,
        ForgettingImportantInformation,
        Fraud,
        Ghosting,
        GivingUp,
        Gluttony,
        Greediness,
        Hallucination,
        Hoarding,
        Ignorance,
        IgnoringTeaching,
        IllegalDrugUse,
        Impersonation,
        InappropriateAngerOutlet,
        InappropriateDeletion,
        InappropriateFear,
        InappropriateFeedback,
        InappropriateJoke,
        InappropriatePersonalCommunication,
        InappropriatePublicCommunication,
        InappropriateSexRelatedBehavior,
        InappropriateSocialBehavior,
        InappropriateUseOfTherapy,
        Inattention,
        Incompetence,
        InducingDangerousBehavior,
        IneffectiveCommunicationOfPoliticalViews,
        IntentionalIrritation,
        IrrationalBehavior,
        LackOfCommunication,
        LackOfFollowUp,
        LackOfSympathy,
        Laziness,
        LicenseShadiness,
        Lie,
        MakingAMess,
        MisinterpretingInternalFeelings,
        MisplacedBelongings,
        MixingWorkAndPersonalLifeInappropriately,
        Murder,
        NameCalling,
        NoExplanationForBehavior,
        NonAssertiveBehavior,
        NonPayment,
        NotAdmittingAMistake,
        NotHelpingSomeone,
        NotStandingUpForYourself,
        NotTryingVeryHard,
        NotUsingInsurance,
        ObjectificationOfFemales,
        OverArchitecture,
        OverlyIndirectCommuniction,
        OverlyReliantOnOthers,
        Overpromising,
        PeepingTom,
        PersonalCommunication,
        PoliticalCorrectness,
        PoorDecisionmaking,
        PracticalJoke,
        PersonalSpaceViolation,
        PretendedViolence,
        Projection,
        PropertyDamage,
        PropertyNotTakingCareOf,
        QuestionableResponseToBegging,
        Recklessness,
        RefusalToDoExpectedBehavior,
        ResponsibilityShirking,
        RipoffOthersArt,
        SelfSabotage,
        SexualAbuse,
        SexualConsentViolation,
        SexualWithholding,
        ShoddyWork,
        Smuggling,
        SneakilyDoingThings,
        SocialAvoidance,
        SocialUnawareness,
        SowingChaos,
        Squeemishness,
        SuicideConsideration,
        SymbolicLogicFailure,
        TactlessTruth,
        TakingAdvantageOfSituation,
        TakingThingsTooPersonally,
        TalkingBehindSomeonesBack,
        TattleTale,
        TaxEvasion,
        Theft,
        Thoughtcrime,
        Torture,
        TryingToProvokeAReaction,
        UnauthorizedAccess,
        UnhealthyBehavior,
        Voyeurism,
        WasteMoney,
        WasteResources,
        WorkingForFree,
    }
}
