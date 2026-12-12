using System;
using Existence.Earth.Alphabet;

namespace Existence.Earth.Languages
{
    /// <summary>
    /// genealogical families of <see cref="WorldLanguages"/> values, applied with <see cref="LanguageFamilyAttribute"/> only where membership is not disputed
    /// creoles, isolates and constructed languages are marked with <see cref="CreoleAttribute"/>, <see cref="IsolateAttribute"/> and <see cref="ConstructedAttribute"/> instead
    /// </summary>
    [TODO("families with no WorldLanguages value yet: nilo-saharan (unity disputed), mande (sometimes counted in niger-congo), mayan, uto-aztecan, oto-manguean, arawakan, cariban, algic, kartvelian, northeast caucasian, tungusic, pama-nyungan, trans-new guinea and the other papuan families, khoe-kwadi, tuu, kx'a")]
    public enum WorldLanguageFamilies
    {
        IndoEuropean,

        /// <summary>
        /// also called trans-himalayan, the traditional split into chinese and tibeto-burman is debated
        /// </summary>
        SinoTibetan,

        /// <summary>
        /// unity disputed, especially the outer branches (mande, dogon, ijoid); glottolog uses the narrower atlantic-congo, which all current members belong to
        /// </summary>
        NigerCongo,

        /// <summary>
        /// also spelled afroasiatic, formerly hamito-semitic
        /// </summary>
        AfroAsiatic,

        Austronesian,
        Dravidian,

        /// <summary>
        /// sometimes placed in the rejected altaic grouping
        /// </summary>
        Turkic,

        /// <summary>
        /// japanese and the ryukyuan languages, sometimes placed in the rejected altaic grouping
        /// </summary>
        Japonic,

        Austroasiatic,

        /// <summary>
        /// also called tai-kadai
        /// </summary>
        KraDai,

        /// <summary>
        /// korean and jeju, korean is often called an isolate when jeju is counted as a dialect
        /// </summary>
        Koreanic,

        Uralic,

        /// <summary>
        /// sometimes placed in the rejected altaic grouping
        /// </summary>
        Mongolic,

        HmongMien,

        /// <summary>
        /// a link with <see cref="Aymaran"/> (quechumaran) is disputed, the shared vocabulary may come from long contact
        /// </summary>
        Quechuan,

        /// <summary>
        /// aymara, jaqaru and kawki, see <see cref="Quechuan"/>
        /// </summary>
        Aymaran,

        Tupian,

        /// <summary>
        /// also called athabaskan-eyak-tlingit, a link to ket in siberia (dene-yeniseian) is proposed but not established
        /// </summary>
        NaDene,

        Siouan,
        Iroquoian,
        EskimoAleut,
        MixeZoquean,

        /// <summary>
        /// placed in the disputed penutian grouping
        /// </summary>
        Yokutsan,

        Salishan,

        /// <summary>
        /// andamanese as a whole is not a family, the ongan languages of the southern andamans are unrelated
        /// </summary>
        GreatAndamanese,

        NorthwestCaucasian,
    }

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
}
