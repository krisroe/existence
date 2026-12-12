using System;

namespace Existence.Earth.Languages
{
    public enum WorldLanguageFamilies
    {
        IndoEuropean,
        SinoTibetan,
        NigerCongo,
        AfroAsiatic,
        Austronesian,
        Dravidian,
        Turkic,
        Japonic,
        Austroasiatic,
        KraDai,
        Koreanic,
        Uralic,
        Mongolic,
        HmongMien,
        Quechuan,
        NaDene,
        Siouan,
        Iroquoian,
        EskimoAleut,
        MixeZoquean,
        Yokutsan,
        Salishan,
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
}
