using System;

namespace Existence.Earth.FieldsOfStudy.Cosmology.Astrology
{
    public enum AstrologicalSigns
    {
        [AstrologicalSymbol(AstrologySymbols.Ram)]
        Aries,

        [AstrologicalSymbol(AstrologySymbols.Bull)]
        Taurus,

        [AstrologicalSymbol(AstrologySymbols.Twins)]
        Gemini,

        [AstrologicalSymbol(AstrologySymbols.Crab)]
        Cancer,

        [AstrologicalSymbol(AstrologySymbols.Lion)]
        Leo,

        [AstrologicalSymbol(AstrologySymbols.Maiden)]
        Virgo,

        [AstrologicalSymbol(AstrologySymbols.Scales)]
        Libra,

        [AstrologicalSymbol(AstrologySymbols.Scorpion)]
        Scorpio,

        [AstrologicalSymbol(AstrologySymbols.Archer)]
        Sagittarius,

        [AstrologicalSymbol(AstrologySymbols.Goat)]
        Capricorn,

        [AstrologicalSymbol(AstrologySymbols.WaterCarrier)]
        Aquarius,

        [AstrologicalSymbol(AstrologySymbols.Fish)]
        Pisces
    }

    public enum AstrologicalRoles
    {
        Creator,
        Empath,
        Explorer,
        Initiator,
        Investigator,
        Mystic,
        Nurturer,
        Observer,
        Philosopher,
        Pioneer,
        Protector,
        Radiator,
        Transformer,
    }

    public enum AstrologySymbols
    {
        Ram,
        Bull, //ish
        Twins,
        Crab,
        Lion,
        Maiden,
        Virgin,
        Scales,
        Scorpion,
        Archer,
        Goat,
        WaterCarrier,
        Fish,
    }

    public class AstrologicalSymbolAttribute : Attribute
    {
        public AstrologySymbols Symbol { get; set; }
        public AstrologicalSymbolAttribute(AstrologySymbols symbol)
        {
            this.Symbol = symbol;
        }
    }

    /// <summary>
    /// represents the previous astronomical symbol of a sign as it changed through time
    /// </summary>
    public class PreviousAstrologicalSymbolAttribute : AstrologicalSymbolAttribute
    {
        /// <summary>
        /// date the astrological symbol changed
        /// </summary>
        public DateTime? ChangeDate { get; set; }

        /// <summary>
        /// symbol
        /// </summary>
        /// <param name="Symbol">symbol</param>
        /// <param name="ChangeDate">point in time at which one's astrological sign changes</param>
        public PreviousAstrologicalSymbolAttribute(AstrologySymbols Symbol, DateTime? ChangeDate) : base(Symbol)
        {
            this.Symbol = Symbol;
            this.ChangeDate = ChangeDate;
        }
    }

    public class AstrologicalSignAttribute : Attribute
    {
        public AstrologicalSigns Sign { get; set; }
        public AstrologicalSignAttribute(AstrologicalSigns Sign)
        {
            this.Sign = Sign;
        }
    }

    public enum AstrologicalPersonalities
    {
        /// <summary>
        /// associated with the mind, intellect, communication, curiosity, and social connection. 
        /// They represent the mental and relational dimension of the zodiac: how we think, exchange ideas, 
        /// process information, and connect with others.
        /// </summary>
        Air,

        /// <summary>
        /// associated with passion, vitality, creativity, courage, inspiration, and the impulse to act. 
        /// Fire represents the life force within us: what energizes us, motivates us, ignites our desires, 
        /// and moves us toward self-expression.
        /// </summary>
        Fire,

        /// <summary>
        /// associated with emotion, intuition, empathy, sensitivity, imagination, and the subconscious. 
        /// Water represents our inner world: how we feel, bond, nurture, remember, heal, 
        /// and experience the emotional dimensions of life.
        /// </summary>
        Water,

        /// <summary>
        /// represents the mind, intellect, communication, ideas, social connection, and freedom of thought.
        /// </summary>
        Wind,
    }
}
