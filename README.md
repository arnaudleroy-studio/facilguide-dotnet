# FacilGuide .NET

Multilingual URL routing, hreflang generation, and reading level analysis for building accessible, multi-language websites. Designed for the [Facil.guide](https://facil.guide) platform, which publishes senior-friendly tech guides in five languages: English, Spanish, French, Portuguese, and Italian.

## Installation

```bash
dotnet add package FacilGuide
```

## Quick Start

Localize a URL path, generate hreflang tags, and check if content is senior-friendly:

```csharp
using FacilGuide;

// Localize paths for different audiences
var spanishPath = PathLocalizer.Localize("/guides/wifi-setup", Locale.Es);
Console.WriteLine(spanishPath);
// => /es/guides/wifi-setup

// Detect locale from an incoming request path
var detected = PathLocalizer.DetectLocale("/fr/guides/email");
Console.WriteLine(detected);
// => Fr
```

## Hreflang Tags

Generate complete hreflang link sets for multi-language SEO. Each call produces links for all five locales plus an `x-default` entry:

```csharp
var html = HreflangBuilder.ToHtml("/guides/wifi-setup");
Console.WriteLine(html);
// <link rel="alternate" hreflang="en" href="https://facil.guide/guides/wifi-setup" />
// <link rel="alternate" hreflang="es" href="https://facil.guide/es/guides/wifi-setup" />
// <link rel="alternate" hreflang="fr" href="https://facil.guide/fr/guides/wifi-setup" />
// <link rel="alternate" hreflang="pt" href="https://facil.guide/pt/guides/wifi-setup" />
// <link rel="alternate" hreflang="it" href="https://facil.guide/it/guides/wifi-setup" />
// <link rel="alternate" hreflang="x-default" href="https://facil.guide/guides/wifi-setup" />
```

Or work with structured data instead of raw HTML:

```csharp
var links = HreflangBuilder.Build("/guides/wifi-setup");
foreach (var link in links)
    Console.WriteLine($"{link.Locale} => {link.Href}");
```

## Reading Level Assessment

Check whether content meets senior-friendly readability standards. The assessor uses the Flesch Reading Ease formula and flags content scoring 70+ as accessible:

```csharp
var result = ReadingLevel.Assess("Turn on your phone. Tap the Settings icon. Select Wi-Fi.");
Console.WriteLine($"Score: {result.FleschScore} ({result.Level})");
Console.WriteLine($"Senior-friendly: {result.SeniorFriendly}");
Console.WriteLine(result.Recommendation);
// Score: 92.3 (Easy)
// Senior-friendly: True
// Excellent for senior readers.
```

## Locale Management

All five locales are available as a strongly-typed enum with metadata accessors:

```csharp
foreach (var locale in Enum.GetValues<Locale>())
    Console.WriteLine($"{LocaleInfo.Code(locale)}: {LocaleInfo.NativeName(locale)}");
// en: English
// es: Espanol
// fr: Francais
// pt: Portugues
// it: Italiano
```

## API Surface

| Type | Description |
|------|-------------|
| `Locale` | Enum of 5 supported languages |
| `LocaleInfo` | ISO codes, names, and native names for each locale |
| `PathLocalizer` | Locale-prefixed URL routing and detection |
| `HreflangBuilder` | Complete hreflang tag generation for SEO |
| `ReadingLevel` | Flesch-based readability with senior-friendly scoring |

## Links

- [Facil.guide](https://facil.guide)
- [Source Code](https://github.com/arnaudleroy-studio/facilguide-dotnet)
- [NuGet Package](https://www.nuget.org/packages/FacilGuide)

## License

MIT License. See [LICENSE](LICENSE) for details.
