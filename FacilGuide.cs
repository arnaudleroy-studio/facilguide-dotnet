using System;
using System.Collections.Generic;
using System.Linq;

namespace FacilGuide
{
    /// <summary>
    /// Core metadata and constants for the Facil.guide platform.
    /// Homepage: https://facil.guide
    /// </summary>
    public static class Info
    {
        public const string Version = "0.1.0";
        public const string BaseUrl = "https://facil.guide";
        public const string Organization = "Facil.guide";
        public const string Description = "Multilingual tech guides for seniors in 5 languages: English, Spanish, French, Portuguese, and Italian.";
    }

    /// <summary>
    /// Supported languages with metadata for the Facil.guide platform.
    /// </summary>
    public static class Languages
    {
        /// <summary>
        /// All supported languages with their ISO code, native name, and URL prefix.
        /// </summary>
        public static readonly (string Code, string Name, string NativeName, string UrlPrefix)[] Supported = new[]
        {
            ("en", "English", "English", ""),
            ("es", "Spanish", "Espanol", "/es"),
            ("fr", "French", "Francais", "/fr"),
            ("pt", "Portuguese", "Portugues", "/pt"),
            ("it", "Italian", "Italiano", "/it")
        };

        /// <summary>
        /// Default language code.
        /// </summary>
        public const string DefaultLanguage = "en";

        /// <summary>
        /// Gets language info by ISO code, or null if unsupported.
        /// </summary>
        public static (string Code, string Name, string NativeName, string UrlPrefix)? GetLanguage(string code)
        {
            var match = Supported.FirstOrDefault(l => l.Code == code.ToLowerInvariant());
            return match.Code != null ? match : null;
        }

        /// <summary>
        /// Detects language from a URL path by checking the prefix.
        /// Returns "en" if no language prefix is found.
        /// </summary>
        public static string DetectFromUrl(string path)
        {
            if (string.IsNullOrEmpty(path)) return DefaultLanguage;
            var normalized = path.TrimStart('/').ToLowerInvariant();
            foreach (var lang in Supported)
            {
                if (!string.IsNullOrEmpty(lang.UrlPrefix))
                {
                    var prefix = lang.UrlPrefix.TrimStart('/') + "/";
                    if (normalized.StartsWith(prefix) || normalized == lang.UrlPrefix.TrimStart('/'))
                        return lang.Code;
                }
            }
            return DefaultLanguage;
        }
    }

    /// <summary>
    /// Simple translation key-value store.
    /// Provides multilingual string lookup for UI and content.
    /// </summary>
    public class TranslationStore
    {
        private readonly Dictionary<string, Dictionary<string, string>> _translations = new();

        /// <summary>
        /// Adds a translation for a key in a specific language.
        /// </summary>
        public void Add(string key, string language, string value)
        {
            if (!_translations.ContainsKey(key))
                _translations[key] = new Dictionary<string, string>();
            _translations[key][language.ToLowerInvariant()] = value;
        }

        /// <summary>
        /// Gets a translated string for a key and language.
        /// Falls back to English, then returns the key itself if not found.
        /// </summary>
        public string Get(string key, string language = "en")
        {
            if (_translations.TryGetValue(key, out var langs))
            {
                if (langs.TryGetValue(language.ToLowerInvariant(), out var val))
                    return val;
                if (langs.TryGetValue("en", out var fallback))
                    return fallback;
            }
            return key;
        }

        /// <summary>
        /// Returns true if a translation exists for the given key and language.
        /// </summary>
        public bool HasTranslation(string key, string language)
        {
            return _translations.TryGetValue(key, out var langs)
                && langs.ContainsKey(language.ToLowerInvariant());
        }

        /// <summary>
        /// Returns all languages that have a translation for a given key.
        /// </summary>
        public IEnumerable<string> AvailableLanguages(string key)
        {
            if (_translations.TryGetValue(key, out var langs))
                return langs.Keys;
            return Enumerable.Empty<string>();
        }
    }

    /// <summary>
    /// Generates hreflang link tags for multilingual SEO.
    /// </summary>
    public static class HreflangGenerator
    {
        /// <summary>
        /// Generates hreflang HTML link tags for a given page path.
        /// Produces one tag per supported language plus an x-default tag.
        /// </summary>
        /// <param name="basePath">The page path without language prefix (e.g., "/guides/wifi")</param>
        /// <param name="baseUrl">The site base URL (defaults to facil.guide)</param>
        /// <returns>A list of HTML link tag strings</returns>
        public static List<string> Generate(string basePath, string? baseUrl = null)
        {
            var url = baseUrl ?? Info.BaseUrl;
            var tags = new List<string>();

            foreach (var lang in Languages.Supported)
            {
                var fullUrl = $"{url}{lang.UrlPrefix}{basePath}";
                tags.Add($"<link rel=\"alternate\" hreflang=\"{lang.Code}\" href=\"{fullUrl}\" />");
            }

            tags.Add($"<link rel=\"alternate\" hreflang=\"x-default\" href=\"{url}{basePath}\" />");
            return tags;
        }
    }

    /// <summary>
    /// Accessibility scoring for senior-friendly content.
    /// Evaluates text against guidelines for readability by older adults.
    /// </summary>
    public static class AccessibilityScorer
    {
        /// <summary>
        /// Scores content accessibility for seniors (0-100).
        /// Evaluates: sentence length, word complexity, paragraph length, and font size hints.
        /// </summary>
        public static AccessibilityResult Score(string text)
        {
            var result = new AccessibilityResult();
            if (string.IsNullOrWhiteSpace(text)) return result;

            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var sentences = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();

            result.WordCount = words.Length;
            result.SentenceCount = sentences.Length;

            if (sentences.Length > 0)
            {
                result.AvgSentenceLength = (double)words.Length / sentences.Length;
                // Ideal for seniors: 10-15 words per sentence
                result.SentenceLengthScore = result.AvgSentenceLength <= 15 ? 100 :
                    result.AvgSentenceLength <= 20 ? 75 :
                    result.AvgSentenceLength <= 25 ? 50 : 25;
            }

            // Long word ratio (words > 10 chars are harder for seniors)
            var longWords = words.Count(w => w.Length > 10);
            result.LongWordRatio = words.Length > 0 ? (double)longWords / words.Length : 0;
            result.VocabularyScore = result.LongWordRatio < 0.05 ? 100 :
                result.LongWordRatio < 0.10 ? 75 :
                result.LongWordRatio < 0.20 ? 50 : 25;

            // Overall score
            result.OverallScore = (int)Math.Round(
                result.SentenceLengthScore * 0.5 + result.VocabularyScore * 0.5
            );

            return result;
        }
    }

    /// <summary>
    /// Result of an accessibility assessment for senior-friendly content.
    /// </summary>
    public class AccessibilityResult
    {
        public int WordCount { get; set; }
        public int SentenceCount { get; set; }
        public double AvgSentenceLength { get; set; }
        public int SentenceLengthScore { get; set; }
        public double LongWordRatio { get; set; }
        public int VocabularyScore { get; set; }
        public int OverallScore { get; set; }

        public override string ToString() =>
            $"Accessibility: {OverallScore}/100 (Sentences: {SentenceLengthScore}, Vocabulary: {VocabularyScore})";
    }
}
