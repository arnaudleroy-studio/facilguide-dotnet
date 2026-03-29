# FacilGuide .NET Utilities

Official .NET library for [Facil.guide](https://facil.guide) -- a multilingual tech guide platform for seniors, supporting 5 languages: English, Spanish, French, Portuguese, and Italian.

## Installation

```bash
dotnet add package FacilGuide
```

Or via the NuGet Package Manager:

```
Install-Package FacilGuide
```

## Quick Start

```csharp
using FacilGuide;

// Platform info
Console.WriteLine($"Platform: {Info.Organization}");
Console.WriteLine($"Languages: {Languages.Supported.Length}");

// Detect language from a URL
var lang = Languages.DetectFromUrl("/es/guides/wifi");
Console.WriteLine($"Detected: {lang}"); // "es"
```

## Features

### Language Detection

Detect language from URL paths based on the Facil.guide prefix convention:

```csharp
using FacilGuide;

// Automatic detection from URL prefix
Languages.DetectFromUrl("/es/guides/wifi");    // "es"
Languages.DetectFromUrl("/fr/guides/email");   // "fr"
Languages.DetectFromUrl("/guides/passwords");  // "en" (default)
Languages.DetectFromUrl("/pt/");               // "pt"

// Get full language info
var info = Languages.GetLanguage("it");
Console.WriteLine($"{info?.NativeName}");     // "Italiano"
Console.WriteLine($"Prefix: {info?.UrlPrefix}"); // "/it"
```

### Translation Store

Simple key-value translation management with automatic fallback:

```csharp
using FacilGuide;

var store = new TranslationStore();

// Add translations
store.Add("nav.home", "en", "Home");
store.Add("nav.home", "es", "Inicio");
store.Add("nav.home", "fr", "Accueil");
store.Add("nav.home", "pt", "Inicio");
store.Add("nav.home", "it", "Home");

// Look up translations
store.Get("nav.home", "es");       // "Inicio"
store.Get("nav.home", "fr");       // "Accueil"
store.Get("nav.home", "de");       // "Home" (falls back to English)
store.Get("missing.key", "en");    // "missing.key" (returns key itself)

// Check availability
store.HasTranslation("nav.home", "it");      // true
store.AvailableLanguages("nav.home").ToList(); // ["en", "es", "fr", "pt", "it"]
```

### Hreflang Tag Generator

Generate correct hreflang link tags for multilingual SEO:

```csharp
using FacilGuide;

var tags = HreflangGenerator.Generate("/guides/wifi");
foreach (var tag in tags)
    Console.WriteLine(tag);

// Output:
// <link rel="alternate" hreflang="en" href="https://facil.guide/guides/wifi" />
// <link rel="alternate" hreflang="es" href="https://facil.guide/es/guides/wifi" />
// <link rel="alternate" hreflang="fr" href="https://facil.guide/fr/guides/wifi" />
// <link rel="alternate" hreflang="pt" href="https://facil.guide/pt/guides/wifi" />
// <link rel="alternate" hreflang="it" href="https://facil.guide/it/guides/wifi" />
// <link rel="alternate" hreflang="x-default" href="https://facil.guide/guides/wifi" />
```

### Accessibility Scorer

Evaluate content readability for senior audiences. Scores sentence length and vocabulary complexity:

```csharp
using FacilGuide;

var text = "Connect to WiFi in three steps. Open settings. Tap the WiFi icon. Choose your network.";

var result = AccessibilityScorer.Score(text);
Console.WriteLine(result);
// "Accessibility: 100/100 (Sentences: 100, Vocabulary: 100)"

Console.WriteLine($"Words: {result.WordCount}");
Console.WriteLine($"Avg sentence length: {result.AvgSentenceLength:F1}");
Console.WriteLine($"Long word ratio: {result.LongWordRatio:P1}");

// Compare with complex text
var complex = "The telecommunications infrastructure necessitates comprehensive authentication " +
              "mechanisms for establishing cryptographically secured connections.";
var complexResult = AccessibilityScorer.Score(complex);
Console.WriteLine(complexResult);
// Lower score due to long sentences and complex vocabulary
```

## Supported Languages

| Code | Language | Native Name | URL Prefix |
|------|----------|-------------|------------|
| en | English | English | (none) |
| es | Spanish | Espanol | /es |
| fr | French | Francais | /fr |
| pt | Portuguese | Portugues | /pt |
| it | Italian | Italiano | /it |

## Use Cases

- **Multilingual apps** -- Route handling and language detection for multi-language .NET web apps.
- **Content management** -- Translation storage and lookup with automatic English fallback.
- **SEO optimization** -- Generate correct hreflang tags for international pages.
- **Senior accessibility** -- Score content readability before publishing to ensure it meets senior-friendly guidelines.

## Links

- [Facil.guide Homepage](https://facil.guide)
- [Source Code](https://github.com/arnaudleroy-studio/facilguide-dotnet)
- [Report Issues](https://github.com/arnaudleroy-studio/facilguide-dotnet/issues)

## License

MIT License. See [LICENSE](LICENSE) for details.
