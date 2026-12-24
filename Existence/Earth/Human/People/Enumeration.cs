using System;
using Existence.Earth.Countries;
using Existence.Earth.FieldsOfStudy.Cosmology.Astrology;
using Existence.Time;

namespace Existence.Earth.Human.People
{
    public class MarriedAttribute : Attribute
    {
        public bool IsMarried { get; set; }
        public MarriedAttribute(bool IsMarried)
        {
            this.IsMarried = IsMarried;
        }
    }

    public class InRelationshipWithAttribute : Attribute
    {
        PeopleEnumerated Person { get; set; }
        Level Level { get; set; }
        public InRelationshipWithAttribute(PeopleEnumerated p)
        {
            Person = p;
        }
        public InRelationshipWithAttribute(PeopleEnumerated p, Level l) : this(p)
        {
            Level = l;
        }
    }

    public class SexAttribute : Attribute
    {
        public Sexes Sex { get; set; }
        public SexAttribute(Sexes Sex)
        {
            this.Sex = Sex;
        }
    }

    public class SexAndGenderAttribute : Attribute
    {
        public Sexes SexAndGender { get; set; }
        public SexAndGenderAttribute(Sexes SexAndGender)
        {
            this.SexAndGender = SexAndGender;
        }
    }

    public enum Sexes
    {
        Female,
        Male
    }

    public class GenderAttribute : Attribute
    {
        public Gender Gender { get; set; }
        public GenderAttribute(Gender Gender)
        {
            this.Gender = Gender;
        }
    }

    public enum Gender
    {
        Female,
        Male,
        Nonbinary,
    }

    /// <summary>
    /// occupation held by a human
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class HumanOccupationAttribute : Attribute
    {
        /// <summary>
        /// the occupation
        /// </summary>
        public HumanOccupation Occupation { get; set; }

        /// <summary>
        /// country the occupation is held for, where it applies to a country (e.g. a prime minister)
        /// </summary>
        public CountryLikeThings? Country { get; set; }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="Occupation">the occupation</param>
        public HumanOccupationAttribute(HumanOccupation Occupation)
        {
            this.Occupation = Occupation;
            this.Country = null;
        }

        /// <summary>
        /// constructor for an occupation held for a country
        /// </summary>
        /// <param name="Occupation">the occupation</param>
        /// <param name="Country">country the occupation is held for</param>
        public HumanOccupationAttribute(HumanOccupation Occupation, CountryLikeThings Country)
        {
            this.Occupation = Occupation;
            this.Country = Country;
        }
    }

    /// <summary>
    /// occupations that can be held by humans
    /// </summary>
    /// <remarks>named general to specific (e.g. ScientistNuclear) so related occupations sort together</remarks>
    public enum HumanOccupation
    {
        Accountant,

        Agronomist,

        EngineerSoftware,

        GuardSecurity,

        /// <summary>
        /// head of a country who holds authority above the head of government and the elected head of state
        /// (e.g. the Supreme Leader of Iran)
        /// </summary>
        LeaderOfCountrySupreme,

        /// <summary>
        /// head of government of a country
        /// </summary>
        MinisterPrimeOfCountry,

        NurseVeterinary,

        ScientistNuclear,

        WorkerAgricultural,

        WorkerSocial,
    }

    /// <summary>
    /// a person who was retired, optionally with the occupation they retired from
    /// </summary>
    /// <remarks>
    /// used instead of <see cref="HumanOccupationAttribute"/>, which is for an occupation the person currently holds
    /// </remarks>
    public class RetiredAttribute : Attribute
    {
        /// <summary>
        /// occupation the person retired from, if known
        /// </summary>
        public HumanOccupation? FormerOccupation { get; set; }

        /// <summary>
        /// constructor for when the former occupation is unknown
        /// </summary>
        public RetiredAttribute()
        {
            this.FormerOccupation = null;
        }

        /// <summary>
        /// constructor for when the former occupation is known
        /// </summary>
        /// <param name="FormerOccupation">occupation the person retired from</param>
        public RetiredAttribute(HumanOccupation FormerOccupation)
        {
            this.FormerOccupation = FormerOccupation;
        }
    }

    /// <summary>
    /// a person who was a student
    /// </summary>
    /// <remarks>
    /// kept separate from <see cref="HumanOccupationAttribute"/>; use <see cref="StudentUniversityAttribute"/> for a university student
    /// </remarks>
    public class StudentAttribute : Attribute
    {
    }

    /// <summary>
    /// a person who was a university student
    /// </summary>
    public class StudentUniversityAttribute : StudentAttribute
    {
    }

    public enum Level
    {
        None,
        Serious,
    }

    public class PeopleEnumeratedAttribute : Attribute
    {
        public PeopleEnumerated Person { get; set; }
        public PeopleEnumeratedAttribute(PeopleEnumerated Person)
        {
            this.Person = Person;
        }
    }

    /// <summary>
    /// people important enough to have their own enumeration value
    /// </summary>
    public enum PeopleEnumerated
    {
        [BirthDate(1932, 2, 26)]
        [DeathDate(2003, 9, 12)]
        [Sex(Sexes.Male)]
        CashJohnny,

        [BirthDate(1943, 12, 31)]
        [DeathDate(1997, 10, 12)]
        [Sex(Sexes.Male)]
        DenverJohn,

        [BirthDate(1918, 9, 2)]
        [DeathDate(1998, 9, 2)]
        [Sex(Sexes.Male)]
        DruryAllen,

        [BirthDate(1958, 12, 29)]
        [Sex(Sexes.Female)]
        DuninElonka,

        [BirthDate(1930, 5, 31)]
        [DeathDate(2026, 12, 22)]
        [Sex(Sexes.Male)]
        EastwoodClint,

        [BirthDate(1949, 5, 9)]
        [Sex(Sexes.Male)]
        JoelBilly,

        [BirthDate(1947, 3, 25)]
        [Sex(Sexes.Male)]
        JohnElton,

        [BirthDate(1946, 9, 5)]
        [DeathDate(1991, 11, 24)]
        [Sex(Sexes.Male)]
        MercuryFreddie,

        [BirthDate(1903, 6, 25)]
        [DeathDate(1950, 1, 21)]
        [Sex(Sexes.Male)]
        OrwellGeorge,

        [BirthDate(1955, 1, 17)]
        [Sex(Sexes.Male)]
        ParolinPietro,

        /// <summary>
        /// pope Leo XIV
        /// </summary>
        [BirthDate(1955, 9, 14)]
        [Sex(Sexes.Male)]
        PrevostRobertFrancis,

        [AstrologicalSign(AstrologicalSigns.Sagittarius)]
        [BirthDate(1980, 12, 6)]
        [SexAndGender(Sexes.Male)]
        RoweChris,

        [AstrologicalSign(AstrologicalSigns.Capricorn)]
        [BirthDate(1982, 12, 31)]
        [Sex(Sexes.Female)]
        RoweSonya,

        [AstrologicalSign(AstrologicalSigns.Sagittarius)]
        [BirthDate(1989, 12, 13)]
        [SexAndGender(Sexes.Female)]
        SwiftTaylor,

        [BirthDate(1955, 10, 11)]
        [Sex(Sexes.Male)]
        ZuppiMatteo,
    }

    public enum MoviesEnumerated
    {
        AvengersDoomsday,
        ChocolateWar,
        Sneakers,
        Wargames,
    }
}
