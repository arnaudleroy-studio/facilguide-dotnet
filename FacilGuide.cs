using System.Text;
using System.Text.RegularExpressions;

namespace FacilGuide;

// -- Locale ------------------------------------------------------------------

/// <summary>
/// Supported languages for Facil.guide content.
/// Each locale maps to an ISO 639-1 code used in URL prefixes and hreflang tags.
/// </summary>
public enum Locale
{
    /// <summary>English (default, no URL prefix).</summary>
    En,
    /// <summary>Spanish (/es/ prefix).</summary>
    Es,
    /// <summary>French (/fr/ prefix).</summary>
    Fr,
    /// <summary>Portuguese (/pt/ prefix).</summary>
    Pt,
    /// <summary>Italian (/it/ prefix).</summary>
    It
}

/// <summary>
/// Metadata and helpers for each supported locale.
/// </summary>
public static class LocaleInfo
{
    private sealed record LocaleData(string Code, string Name, string NativeName, string Direction);

    private static readonly Dictionary<Locale, LocaleData> Data = new()
    {
        [Locale.En] = new("en", "English",    "English",    "ltr"),
        [Locale.Es] = new("es", "Spanish",    "Espanol",    "ltr"),
        [Locale.Fr] = new("fr", "French",     "Francais",   "ltr"),
        [Locale.Pt] = new("pt", "Portuguese", "Portugues",  "ltr"),
        [Locale.It] = new("it", "Italian",    "Italiano",   "ltr"),
    };

    /// <summary>Returns the ISO 639-1 code for a locale (e.g., "es").</summary>
    public static string Code(Locale locale) => Data[locale].Code;

    /// <summary>Returns the English name of the locale.</summary>
    public static string Name(Locale locale) => Data[locale].Name;

    /// <summary>Returns the native name of the locale.</summary>
    public static string NativeName(Locale locale) => Data[locale].NativeName;

    /// <summary>Parses a locale code string to a Locale enum. Returns null if unrecognized.</summary>
    public static Locale? Parse(string code) =>
        Data.FirstOrDefault(kv => kv.Value.Code == code.ToLowerInvariant()).Value is not null
            ? Data.First(kv => kv.Value.Code == code.ToLowerInvariant()).Key
            : null;

    /// <summary>Returns all supported locale codes.</summary>
    public static IReadOnlyList<string> AllCodes() =>
        Data.Values.Select(d => d.Code).ToList().AsReadOnly();
}

// -- Path Localizer ----------------------------------------------------------

/// <summary>
/// Builds locale-prefixed URL paths. English paths have no prefix; all other
/// locales get a /{code}/ prefix.
/// </summary>
public static class PathLocalizer
{
    private const string BaseDomain = "https://facil.guide";

    /// <summary>
    /// Localizes a path for the given locale.
    /// English paths are returned as-is; others get a locale prefix.
    /// </summary>
    /// <example>
    /// PathLocalizer.Localize("/guides/wifi", Locale.Es)  // "/es/guides/wifi"
    /// PathLocalizer.Localize("/guides/wifi", Locale.En)  // "/guides/wifi"
    /// </example>
    public static string Localize(string path, Locale locale)
    {
        var clean = path.StartsWith('/') ? path : "/" + path;
        return locale == Locale.En
            ? clean
            : $"/{LocaleInfo.Code(locale)}{clean}";
    }

    /// <summary>
    /// Returns the full absolute URL for a localized path.
    /// </summary>
    public static string AbsoluteUrl(string path, Locale locale) =>
        BaseDomain + Localize(path, locale);

    /// <summary>
    /// Detects the locale from a URL path by inspecting the first segment.
    /// Returns <see cref="Locale.En"/> if no recognized prefix is found.
    /// </summary>
    public static Locale DetectLocale(string path)
    {
        var segments = path.Trim('/').Split('/');
        if (segments.Length == 0) return Locale.En;

        var parsed = LocaleInfo.Parse(segments[0]);
        return parsed ?? Locale.En;
    }

    /// <summary>
    /// Strips the locale prefix from a path, returning the language-neutral path.
    /// </summary>
    public static string StripLocale(string path)
    {
        var segments = path.Trim('/').Split('/');
        if (segments.Length == 0) return "/";

        var parsed = LocaleInfo.Parse(segments[0]);
        if (parsed is null) return path.StartsWith('/') ? path : "/" + path;

        var rest = string.Join('/', segments.Skip(1));
        return "/" + rest;
    }
}

// -- Hreflang Builder --------------------------------------------------------

/// <summary>
/// Represents a single hreflang link element.
/// </summary>
public sealed record HreflangLink(string Locale, string Href);

/// <summary>
/// Generates hreflang link tags for multi-language SEO.
/// Produces one link per supported locale plus an x-default pointing to English.
/// </summary>
public static class HreflangBuilder
{
    /// <summary>
    /// Builds a complete set of hreflang links for a given path.
    /// Includes all five locales plus x-default (English).
    /// </summary>
    public static IReadOnlyList<HreflangLink> Build(string path)
    {
        var links = new List<HreflangLink>();

        foreach (var locale in Enum.GetValues<Locale>())
        {
            links.Add(new HreflangLink(
                LocaleInfo.Code(locale),
                PathLocalizer.AbsoluteUrl(path, locale)));
        }

        // x-default points to the English version
        links.Add(new HreflangLink("x-default", PathLocalizer.AbsoluteUrl(path, Locale.En)));

        return links.AsReadOnly();
    }

    /// <summary>
    /// Renders hreflang links as HTML link elements for inclusion in the document head.
    /// </summary>
    public static string ToHtml(string path)
    {
        var sb = new StringBuilder();
        foreach (var link in Build(path))
        {
            sb.AppendLine($"<link rel=\"alternate\" hreflang=\"{link.Locale}\" href=\"{link.Href}\" />");
        }
        return sb.ToString().TrimEnd();
    }
}

// -- Reading Level -----------------------------------------------------------

/// <summary>
/// Result of a reading level assessment, tuned for senior-friendly content guidelines.
/// </summary>
public sealed record ReadingLevelResult(
    double FleschScore,
    string Level,
    bool SeniorFriendly,
    string Recommendation);

/// <summary>
/// Assesses reading level with a focus on senior accessibility.
/// Content targeting seniors should aim for a Flesch score of 70+ (Fairly Easy or above).
/// </summary>
public static class ReadingLevel
{
    private static readonly Regex Words     = new(@"\b[a-zA-Z]+\b", RegexOptions.Compiled);
    private static readonly Regex Sentences = new(@"[.!?]+",        RegexOptions.Compiled);

    /// <summary>
    /// Analyzes text and returns a reading level assessment.
    /// The <see cref="ReadingLevelResult.SeniorFriendly"/> flag is true when the
    /// Flesch score is 70 or above.
    /// </summary>
    public static ReadingLevelResult Assess(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new ReadingLevelResult(0, "N/A", false, "No content to analyze.");

        var words = Words.Matches(text);
        int wordCount = words.Count;
        int sentenceCount = Math.Max(1, Sentences.Matches(text).Count);

        if (wordCount == 0)
            return new ReadingLevelResult(0, "N/A", false, "No words detected.");

        int syllables = words.Sum(w => CountSyllables(w.Value));

        double fre = 206.835
            - 1.015 * ((double)wordCount / sentenceCount)
            - 84.6 * ((double)syllables / wordCount);
        fre = Math.Clamp(Math.Round(fre, 1), 0, 100);

        var (level, friendly, rec) = fre switch
        {
            >= 80 => ("Easy",              true,  "Excellent for senior readers."),
            >= 70 => ("Fairly Easy",       true,  "Good for senior readers."),
            >= 60 => ("Standard",          false, "Consider simplifying sentences for better accessibility."),
            >= 50 => ("Fairly Difficult",  false, "Shorten sentences and use simpler vocabulary."),
            _     => ("Difficult",         false, "Rewrite with shorter sentences and common words."),
        };

        return new ReadingLevelResult(fre, level, friendly, rec);
    }

    private static int CountSyllables(string word)
    {
        word = word.ToLowerInvariant();
        if (word.Length <= 2) return 1;

        int count = 0;
        bool prev = false;
        foreach (var c in word)
        {
            bool vowel = "aeiouy".Contains(c);
            if (vowel && !prev) count++;
            prev = vowel;
        }

        if (word.EndsWith('e') && count > 1) count--;
        return Math.Max(1, count);
    }
}

/// <summary>
/// Package metadata and version information.
/// </summary>
public static class Info
{
    public const string Version = "0.1.0";
    public const string BaseUrl = "https://facil.guide";
}
