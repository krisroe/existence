using System;
using Existence.Earth.Alphabet;

namespace Existence.Earth.Languages
{
    /// <summary>
    /// writing systems that can be used to write a <see cref="WorldLanguages"/> value
    /// </summary>
    public enum WritingScripts
    {
        [UnicodeEncodingDetail("Fully encoded. Letters with several diacritics (Navajo ą́, Ho-Chunk ą) may have no precomposed character and need a base letter plus combining marks, so rendering depends on the font.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Latin,

        [UnicodeEncodingDetail("Fully encoded. Serbian and Macedonian italic and cursive letter shapes differ from Russian for the same code points, so correct display needs a font aware of the text's language.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Cyrillic,

        [UnicodeEncodingDetail("Fully encoded. Modern monotonic Greek is in the Greek and Coptic block, polytonic (ancient and pre-1982) accented letters are in the separate Greek Extended block.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Greek,

        /// <summary>
        /// including its adaptations, Perso-Arabic (Persian, Urdu Nastaliq), Shahmukhi (Punjabi), Jawi (Malay)
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Letters are stored once and their joined forms are chosen when rendering. Nastaliq (Urdu) is a font style, not a separate encoding.")]
        [WritingScriptDirection(WritingDirections.RightToLeft)]
        Arabic,

        [UnicodeEncodingDetail("Fully encoded. Vowel points (niqqud) and cantillation marks are combining characters added after the letter.")]
        [WritingScriptDirection(WritingDirections.RightToLeft)]
        Hebrew,

        /// <summary>
        /// ethiopic, used for Amharic and Tigrinya
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded across the Ethiopic block plus the Ethiopic Supplement, Extended, Extended-A and Extended-B blocks. Each syllable is its own precomposed character.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Geez,

        [UnicodeEncodingDetail("Fully encoded. Conjunct consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Devanagari,

        /// <summary>
        /// also used for Assamese
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Conjunct consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Bengali,

        /// <summary>
        /// odisha, its rounded letter tops are said to come from writing on palm leaves, where straight horizontal strokes would split the leaf
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Conjunct consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Odia,

        /// <summary>
        /// punjabi in india
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Subjoined consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Gurmukhi,

        [UnicodeEncodingDetail("Fully encoded. Conjunct consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Gujarati,

        [UnicodeEncodingDetail("Fully encoded. Syllables are stored as consonant plus vowel sign sequences rather than single characters, an encoding model some Tamil users have criticised in favour of the syllabic TACE16 standard.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Tamil,

        [UnicodeEncodingDetail("Fully encoded. Conjunct consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Telugu,

        /// <summary>
        /// karnataka, descends from the same parent as the <see cref="Telugu"/> script and looks very much like it
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Conjunct consonants are formed from letter sequences when rendering, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Kannada,

        /// <summary>
        /// tibet, an abugida descended from the brahmi scripts of india, traditionally created in the 7th century by thonmi sambhota,
        /// also used for dzongkha (bhutan), ladakhi, balti and sikkimese
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Stacked consonant clusters are stored as a base letter followed by subjoined consonant characters, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Tibetan,

        /// <summary>
        /// kerala, a 1971 spelling reform simplified many conjunct consonants, but the traditional forms are still common in print and fonts
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Chillu letters (vowelless final consonants) were given their own code points in Unicode 5.1 (2008), before which they were written as a consonant plus virama plus zero width joiner, so the same word can be stored two ways. Whether conjuncts appear in traditional or reformed shapes depends on the font.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Malayalam,

        [UnicodeEncodingDetail("Fully encoded. Words are written without spaces between them, so line breaking and word search need a dictionary rather than just the encoding.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Thai,

        /// <summary>
        /// laos, a close relative of the <see cref="Thai"/> script with simplified spelling
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Like Thai, words are written without spaces between them, and some historical letters for Pali and Sanskrit loanwords were only added in Unicode 12 (2019).")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Lao,

        /// <summary>
        /// cambodia, an abugida descended from the pallava script of southern india, old khmer script is the ancestor of the <see cref="Thai"/> and <see cref="Lao"/> scripts
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded in the Khmer block plus the Khmer Symbols block. A consonant written below another (a subscript, or coeng) is stored as the invisible COENG sign followed by the consonant, and words are written without spaces between them.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Khmer,

        /// <summary>
        /// aksara jawa / hanacaraka
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded, added in Unicode 5.2 (2009). Font support is still limited.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Javanese,

        /// <summary>
        /// mainland china, singapore
        /// </summary>
        [UnicodeEncodingDetail("Not complete. Rare characters (place names, personal names, historical texts) are still being added in new CJK extension blocks, e.g. biáng in Unicode 13 (2020).")]
        [WritingScriptDirections(WritingDirections.LeftToRight, WritingDirections.TopToBottomColumnsRightToLeft)]
        HanSimplified,

        /// <summary>
        /// taiwan, hong kong, macau
        /// </summary>
        [UnicodeEncodingDetail("Not complete. Rare characters are still being added in new CJK extension blocks. Hong Kong Cantonese characters were long handled by the separate HKSCS supplement.")]
        [WritingScriptDirections(WritingDirections.LeftToRight, WritingDirections.TopToBottomColumnsRightToLeft)]
        HanTraditional,

        /// <summary>
        /// japanese form of han characters
        /// </summary>
        [UnicodeEncodingDetail("Not complete. Han unification gives Chinese, Japanese and Korean variants of a character one code point, so Japanese shapes need a Japanese font or variation selectors, and some characters in Japanese name registries are not encoded.")]
        [WritingScriptDirections(WritingDirections.LeftToRight, WritingDirections.TopToBottomColumnsRightToLeft)]
        Kanji,

        [UnicodeEncodingDetail("Fully encoded.")]
        [WritingScriptDirections(WritingDirections.LeftToRight, WritingDirections.TopToBottomColumnsRightToLeft)]
        Hiragana,

        [UnicodeEncodingDetail("Fully encoded. Halfwidth katakana from older Japanese systems are kept as separate compatibility characters.")]
        [WritingScriptDirections(WritingDirections.LeftToRight, WritingDirections.TopToBottomColumnsRightToLeft)]
        Katakana,

        [UnicodeEncodingDetail("Fully encoded. All 11,172 modern syllables are precomposed characters, and medieval spellings can be built from individual jamo.")]
        [WritingScriptDirections(WritingDirections.LeftToRight, WritingDirections.TopToBottomColumnsRightToLeft)]
        Hangul,

        /// <summary>
        /// traditional mongolian script (mongol bichig), used in inner mongolia, being reintroduced in mongolia alongside cyrillic
        /// variants of it are also used for manchu, xibe and oirat (todo / clear script)
        /// </summary>
        [UnicodeEncodingDetail("Encoded, added in Unicode 3.0 (1999) with the Mongolian Supplement in Unicode 9.0 (2016), but problematic. Letter shapes depend on context and free variation selectors, fonts have long disagreed on how sequences should display, and vertical layout needs explicit software support.")]
        [WritingScriptDirection(WritingDirections.TopToBottomColumnsLeftToRight)]
        Mongolian,

        /// <summary>
        /// created by Sequoyah, 1821
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Added in Unicode 3.0 (1999), lowercase letters added in Unicode 8.0 (2015).")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        CherokeeSyllabary,

        /// <summary>
        /// berber script descended from ancient libyco-berber, traditionally used by the tuareg, who could write it in
        /// any direction. neo-tifinagh, standardized by morocco's IRCAM in 2003, is used to write
        /// <see cref="WorldLanguages.Tamazight"/> in morocco and is written left to right
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded. Added in Unicode 4.1 (2005), with later additions. Covers IRCAM Neo-Tifinagh and Tuareg letters, but support in common fonts is limited.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Tifinagh,

        /// <summary>
        /// created by mesrop mashtots around 405, used for <see cref="WorldLanguages.Armenian"/>, eastern and western armenian
        /// differ in orthography (western armenian keeps the classical spelling, soviet armenia reformed it in the 1920s and 1940s)
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded, in Unicode since 1.0 (1991). The dram currency sign was added in Unicode 6.1 (2012) and the eternity signs in Unicode 7.0 (2014). A few ligatures are kept only as compatibility characters.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Armenian,

        /// <summary>
        /// burmese script, used for <see cref="WorldLanguages.Burmese"/> and adapted for shan, mon, karen and other languages of burma
        /// </summary>
        [UnicodeEncodingDetail($"Fully encoded, added in Unicode 3.0 (1999), but for years most {nameof(WorldLanguages.Burmese)} text used the Zawgyi font, which put letters on Unicode code points in a non-standard way, so the same bytes display wrongly without the matching font. Burma officially switched to standard Unicode in 2019, and older text still needs converting.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Myanmar,

        [UnicodeEncodingDetail("Fully encoded, added in Unicode 3.0 (1999). Conjuncts and touching letters are formed when rendering, some of them requested with a zero-width joiner, so correct display depends on the font and shaping engine.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        Sinhala,

        /// <summary>
        /// created in laos in 1959 by shong lue yang for <see cref="WorldLanguages.Hmong"/>, a semi-syllabary that writes the rhyme before the onset,
        /// revised several times (the fourth stage is the one mostly used), used by a minority of hmong, mainly for religious and community purposes
        /// </summary>
        [UnicodeEncodingDetail("Fully encoded, added in Unicode 7.0 (2014). Font and keyboard support is limited.")]
        [WritingScriptDirection(WritingDirections.LeftToRight)]
        PahawhHmong,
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
}
