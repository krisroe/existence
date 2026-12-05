using System;

namespace Existence.Earth.Languages
{
    /// <summary>
    /// writing systems that can be used to write a <see cref="WorldLanguages"/> value
    /// </summary>
    public enum WritingScripts
    {
        Latin,
        Cyrillic,
        Greek,

        /// <summary>
        /// including its adaptations, Perso-Arabic (Persian, Urdu Nastaliq), Shahmukhi (Punjabi), Jawi (Malay)
        /// </summary>
        Arabic,

        Hebrew,

        /// <summary>
        /// ethiopic, used for Amharic and Tigrinya
        /// </summary>
        Geez,

        Devanagari,

        /// <summary>
        /// also used for Assamese
        /// </summary>
        Bengali,

        /// <summary>
        /// punjabi in india
        /// </summary>
        Gurmukhi,

        Gujarati,
        Tamil,
        Telugu,
        Thai,

        /// <summary>
        /// aksara jawa / hanacaraka
        /// </summary>
        Javanese,

        /// <summary>
        /// mainland china, singapore
        /// </summary>
        HanSimplified,

        /// <summary>
        /// taiwan, hong kong, macau
        /// </summary>
        HanTraditional,

        /// <summary>
        /// japanese form of han characters
        /// </summary>
        Kanji,

        Hiragana,
        Katakana,
        Hangul,

        /// <summary>
        /// created by Sequoyah, 1821
        /// </summary>
        CherokeeSyllabary,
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
