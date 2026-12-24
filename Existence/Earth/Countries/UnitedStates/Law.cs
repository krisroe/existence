using System;
using Existence.Earth.Human.People;
using Existence.Time;

namespace Existence.Earth.Countries.UnitedStates
{
    public enum FederalGovernmentBranches
    {
        Executive,
        Judicial,
        Legislative
    }

    public enum StateLawSubjects
    {
        Abortion,
        PhotoVoterID,
    }

    public enum BallotInitiativeSubjects
    {
        Abortion,
        BallotInitiatives,
        BallotInitiativesLimitation,
        ElderlyPeople,
        PrimaryElections,
        RankedChoiceVoting,
        PhotoIdentificationNeededForVoting,
        IdentificationNeededForVoting,
        NonCitizenVoting,
        StateExecutiveElections,
        PublicEducationGovernance,
        LocalGovernmentOrganization,
        StateSymbols,
        ReligionInPublicSchools,
        PoliticsInPublicSchools,
        CampaignFinance,
        VehicleAndDriverRegulations,
        RaceAndEthnicityIssues,
        ConstitutionalRights,
        ConstitutionalRightsGuns,
        ConstitutionalRightsProtectedGroups,
        HigherEducationGovernance,
        AffirmativeAction,
        EarlyVoting,
        ElectionAdministrationAndGovernance,
        AbsenteeAndMailVoting,
        CriminalSentencing,
        ImmigrationPolicy,
        AthleticsAndSports,
        LGBTQIssues,
        TransgenderIssues,
        SexAndGenderIssues,
        LawEnforcementOfficersAndDepartments,
        PublicEducationFunding,
        FirearmsPolicy,
        LocalGovernmentFinanceAndTaxes,
        PublicEconomicInvestmentPolicy,
        ParksLandAndNaturalAreaConservation,
        WaterIrrigationPolicy,
        BondIssues,
        FloodInfrastructureAndManagement,
        SewageAndStormwater,
        StormInfrastructure,
        PollutionWasteAndRecyclingPolicy,
        HousingAssistancePrograms,
        BudgetStabilizationFunds,
        HigherEducationFunding,
        VaccinationsAndDiseasePolicy,
        HealthcareGovernance,
        HealthcareFacilityFunding,
        PublicHealthInsurance,
        TaxAndRevenueAdministration,
        RevenueAndSpendingLimits,
        BallotMeasureSupermajorityRequirements,
        BusinessRegulations,
        LandUseAndDevelopmentPolicy,
        AdministrativePowersAndRulemaking,
        StateExecutiveBranchStructure,
        RecallProcess,
        FossilFuelEnergy,
        RightToHuntAndFish,
        RedistrictingPolicy,
        MidCycleRedistricting,
        EarlyChildhoodEducation,
        PublicAssistancePrograms,
        DrugCrimePolicy,
        RestrictedUseFunds,
        WildfireManagement,
        AgriculturePolicy,
        ForestryAndTimber,
        StateJudicialSelection,
        StateLegislativeProcessesAndSessions,
        HousingDevelopmentFunding,
        BondIssueRequirements,
        StateLegislativeAuthority,
        MarijuanaRecreational,
        MarijuanaPersonalCultivation,
        DrugLegalization,
        EnglishLanguagePolicy,
        CriminalTrials,
        BailPolicy,
        LocalGovernmentOfficialsAndElections,
        StateLegislativeVoteRequirements,
        StateJudiciaryOversight,
        MinimumWage,
        CrimeVictimsRights,
        CollectiveBargaining,
        ReligionRelatedPolicy,
        FamilyRelatedPolicy,
        VotingRightsForPersonsWithCriminalConvictions,
        ResidencyVotingRequirements,
        TermLengths,
        DeathPenalty,
        VetoPowers,
        StateJudiciaryStructure,
        PrivateElectionFunding,
        FederalFunds,
        EmergencyPowers,
        SalariesOfGovernmentOfficials,
        StateExecutivePowersAndDuties,
        VeteransPolicy,
        ExecutiveOfficialTermLimits,
        PublicEmployeeRetirementFunds,
        DrinkingWaterSystems,
        EminentDomain,
        CivilService,
        PublicSchoolTeachersAndStaff,
        AgeLimitsForOfficials,
        PublicWorksLaborAndContracting,
        LaborDisputesAndStrikes,
        OpenMeetingsAndPublicInformation,
        VoterRegistration,
        RevenueAllocation,
        StateConstitutionalConventions,
        StateLegislativeTermLimits,
        GamblingPolicy,
        AdministrativeOrganization,
        ConstitutionalWordingChanges,
        PardonsAndCommutations,
        Taxes,
        TaxesBusiness,
        TaxesFoodAndBeverage,
        TaxesFuel,
        TaxesIncome,
        TaxesProperty,
        TaxesPropertyHomesteadExemptions,
        TaxesPropertyExemptions,
        TaxesSales,
        TaxesAndFeesTransportation,
    }

    public class  BallotInitiativeSubjectAttribute : SingularObjectAttribute
    {
        public BallotInitiativeSubjects Subject { get; set; }
        public BallotInitiativeSubjectAttribute(BallotInitiativeSubjects Subject)
        {
            this.Subject = Subject;
        }
    }

    public class BallotInitiativeSubjectsAttribute : Attribute
    {
        public BallotInitiativeSubjects[] Subjects { get; set; }
        public BallotInitiativeSubjectsAttribute(params BallotInitiativeSubjects[] Subjects)
        {
            this.Subjects = Subjects;
        }
    }

    public class StateLawSubjectAttribute : Attribute
    {
        public StateLawSubjects Subject { get; set; }
        public StateLawSubjectAttribute(StateLawSubjects Subject)
        {
            this.Subject = Subject;
        }
    }

    public class CourtCaseDecidedAttribute : YearDateAttribute
    {
        public CourtCaseDecidedAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class CourtCaseOralArgumentAttribute : YearDateAttribute
    {
        public CourtCaseOralArgumentAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public class LawEnactedAttribute : YearDateAttribute
    {
        public LawEnactedAttribute(int Year, int Month, int Day) : base(Year, Month, Day)
        {
        }
    }

    public enum UnitedStatesPoliticians
    {
        [Gender(Gender.Male)]
        AdamsJohn,

        [Gender(Gender.Male)]
        AgnewSpiro,

        [Gender(Gender.Male)]
        ArthurChester,

        [Gender(Gender.Male)]
        BarkleyAlben,

        [Gender(Gender.Male)]
        BentsenLloyd,

        [Gender(Gender.Male)]
        BidenJoe,

        [Gender(Gender.Male)]
        BlaineJames,

        [Gender(Gender.Male)]
        BrickerJohn,

        [Gender(Gender.Male)]
        BrownSherrod,

        [Gender(Gender.Male)]
        BrowneHarry,

        [Gender(Gender.Male)]
        BryanCharles,

        [Gender(Gender.Male)]
        BryanWilliam,

        [Gender(Gender.Male)]
        [Child((int)UnitedStatesPoliticians.BushGeorgeW)]
        BushGeorgeHW,

        [Gender(Gender.Male)]
        [Father((int)UnitedStatesPoliticians.BushGeorgeHW)]
        BushGeorgeW,

        [Gender(Gender.Male)]
        ByrdHarry,

        [Gender(Gender.Male)]
        CarterJimmy,

        [Gender(Gender.Male)]
        CheneyDick,

        [Gender(Gender.Female)]
        CollinsSusan,

        [Gender(Gender.Male)]
        ClevelandGrover,

        [Gender(Gender.Male)]
        ClintonBill,

        [Gender(Gender.Female)]
        ClintonHillary,

        [Gender(Gender.Male)]
        CoolidgeCalvin,

        [Gender(Gender.Male)]
        CornynJohn,

        [Gender(Gender.Male)]
        CoxJames,

        [Gender(Gender.Male)]
        CurtisCharles,

        [Gender(Gender.Male)]
        DavisHenry,

        [Gender(Gender.Male)]
        DavisJohn,

        [Gender(Gender.Male)]
        DawesCharles,

        [Gender(Gender.Male)]
        DeweyThomas,

        [Gender(Gender.Male)]
        DoleBob,

        [Gender(Gender.Male)]
        DukakisMichael,

        [Gender(Gender.Male)]
        EdwardsJohn,

        [Gender(Gender.Male)]
        EisenhowerDwight,

        [Gender(Gender.Male)]
        ElSayedAbdul,

        [Gender(Gender.Female)]
        EmersonJoAnn,

        [Gender(Gender.Male)]
        EnglishWilliam,

        [Gender(Gender.Male)]
        FairbanksCharles,

        [Gender(Gender.Female)]
        FerraroGeraldine,

        [Gender(Gender.Male)]
        FieldJames,

        [Gender(Gender.Male)]
        FordGerald,

        [Gender(Gender.Male)]
        FrankenAl,

        [Gender(Gender.Male)]
        GarfieldJames,

        [Gender(Gender.Male)]
        GarnerJohn,

        [Gender(Gender.Male)]
        GoldwaterBarry,

        [Gender(Gender.Male)]
        GoodeVirgil,

        [Gender(Gender.Male)]
        GoreAl,

        [Gender(Gender.Male)]
        GrahamDarline,

        [Gender(Gender.Male)]
        GrahamLindsey,

        [Gender(Gender.Male)]
        HancockWinfield,

        [Gender(Gender.Male)]
        HardingWarren,

        [Gender(Gender.Female)]
        HarrisKamala,

        [Gender(Gender.Male)]
        JayJohn,

        [Gender(Gender.Male)]
        JeffersonThomas,

        [Gender(Gender.Male)]
        JeffordsJim,

        [Gender(Gender.Male)]
        HarrisonBenjamin,

        [Gender(Gender.Male)]
        HayesRutherford,

        [Gender(Gender.Male)]
        HendricksThomas,

        [Gender(Gender.Male)]
        HobartGarret,

        [Gender(Gender.Male)]
        HooverHerbert,

        [Gender(Gender.Male)]
        HospersJohn,

        [Gender(Gender.Male)]
        HughesCharles,

        [Gender(Gender.Male)]
        HumphreyHubert,

        [Gender(Gender.Male)]
        JacksonTroy,

        [Gender(Gender.Male)]
        JohnsonGary,

        [Gender(Gender.Male)]
        JohnsonHiram,

        [Gender(Gender.Male)]
        JohnsonLyndon,

        [Gender(Gender.Male)]
        JonesWalter,

        [Gender(Gender.Male)]
        KaineTim,

        [Gender(Gender.Male)]
        KasichJohn,

        [Gender(Gender.Male)]
        KefauverEstes,

        [Gender(Gender.Male)]
        KempJack,

        [Gender(Gender.Male)]
        KennedyJohn,

        [Gender(Gender.Male)]
        KernJohn,

        [Gender(Gender.Male)]
        KerryJohn,

        [Gender(Gender.Male)]
        KingAngus,

        [Gender(Gender.Male)]
        KnoxFrank,

        [Gender(Gender.Male)]
        LaFolletteRobert,

        [Gender(Gender.Male)]
        LandonAlf,

        [Gender(Gender.Male)]
        LeMayCurtis,

        [Gender(Gender.Male)]
        LiebermanJoe,

        [Gender(Gender.Male)]
        LodgeHenryCabot,

        [Gender(Gender.Male)]
        LoganJohn,

        [Gender(Gender.Male)]
        MarshallThomas,

        [Gender(Gender.Male)]
        McCainJohn,

        [Gender(Gender.Male)]
        McGovernGeorge,

        [Gender(Gender.Male)]
        McKinleyWilliam,

        [Gender(Gender.Male)]
        McNaryCharles,

        [Gender(Gender.Male)]
        MillerWilliam,

        [Gender(Gender.Male)]
        MondaleWalter,

        [Gender(Gender.Male)]
        MortonLevi,

        [Gender(Gender.Male)]
        MuskieEdmund,

        [Gender(Gender.Male)]
        NixonRichard,

        [Gender(Gender.Male)]
        ObamaBarack,

        [Gender(Gender.Female)]
        PalinSarah,

        [Gender(Gender.Male)]
        ParkerAlton,

        [Gender(Gender.Male)]
        PaulRon,

        [Gender(Gender.Male)]
        PaxtonKen,

        [Gender(Gender.Female)]
        PeltolaMary,

        [Gender(Gender.Male)]
        PenceMike,

        [Gender(Gender.Male)]
        PlatnerGraham,

        [Gender(Gender.Male)]
        PowellColin,

        [Gender(Gender.Male)]
        QuayleDan,

        [Gender(Gender.Male)]
        ReaganRonald,

        [Gender(Gender.Male)]
        ReidWhitelaw,

        [Gender(Gender.Male)]
        RobinsonJoseph,

        [Gender(Gender.Male)]
        RogersMike,

        [Gender(Gender.Male)]
        RomneyMitt,

        [Gender(Gender.Male)]
        RooseveltFranklin,

        [Gender(Gender.Male)]
        RooseveltTheodore,

        [Gender(Gender.Male)]
        RyanPaul,

        [Gender(Gender.Male)]
        SandersBernie,

        [Gender(Gender.Male)]
        SewallArthur,

        [Gender(Gender.Male)]
        ShelbyRichard,

        [Gender(Gender.Male)]
        ShermanJames,

        [Gender(Gender.Male)]
        ShriverSargent,

        [Gender(Gender.Female)]
        SinemaKyrsten,

        [Gender(Gender.Male)]
        SmithAl,

        [Gender(Gender.Male)]
        SparkmanJohn,

        [Gender(Gender.Female)]
        SpottedEagleFaith,

        [Gender(Gender.Male)]
        StevensonAdlaiI,

        [Gender(Gender.Male)]
        StevensonAdlaiII,

        /// <summary>
        /// has had to face nonserious doppelganger candidate
        /// </summary>
        [Gender(Gender.Male)]
        SullivanDan,

        [Gender(Gender.Male)]
        TaftWilliam,

        [Gender(Gender.Male)]
        TalaricoJames,

        [Gender(Gender.Male)]
        ThurmanAllen,

        [Gender(Gender.Male)]
        ThurmondStrom,

        [Gender(Gender.Male)]
        TildenSamuel,

        [Gender(Gender.Male)]
        TrumanHarry,

        [Gender(Gender.Male)]
        TrumpDonald,

        [Gender(Gender.Male)]
        TsongasPaul,

        [Gender(Gender.Male)]
        VanceJD,

        [Gender(Gender.Male)]
        WalkerScott,

        [Gender(Gender.Male)]
        WallaceGeorge,

        [Gender(Gender.Male)]
        WallaceHenry,

        [Gender(Gender.Male)]
        WalzTim,

        [Gender(Gender.Male)]
        WarrenEarl,

        [Gender(Gender.Male)]
        WashingtonGeorge,

        [Gender(Gender.Male)]
        WeaverJames,

        [Gender(Gender.Male)]
        WebsterDaniel,

        [Gender(Gender.Male)]
        WheelerBurton,

        [Gender(Gender.Male)]
        WheelerWilliam,

        [Gender(Gender.Male)]
        WillkieWendell,

        [Gender(Gender.Male)]
        WilsonWoodrow,

        [Gender(Gender.Male)]
        WrightFielding,
    }
}
