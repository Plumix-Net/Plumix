using System.Globalization;
using Plumix.Widgets;
using Xunit;

// C#-only tests: Locale.FromCultureInfo has no Dart counterpart; it maps a .NET culture to dart:ui's Locale.

namespace Plumix.Tests;

public sealed class LocaleFromCultureInfoTests
{
    [Theory]
    [InlineData("de-DE", "de", "DE", null)]
    [InlineData("ru-RU", "ru", "RU", null)]
    [InlineData("en-US", "en", "US", null)]
    [InlineData("zh-Hant-TW", "zh", "TW", "Hant")]
    [InlineData("sr-Latn-RS", "sr", "RS", "Latn")]
    [InlineData("es-419", "es", "419", null)]
    [InlineData("de", "de", null, null)]
    [InlineData("ca-ES-valencia", "ca", "ES", null)]
    public void FromCultureInfo_SplitsLanguageScriptAndRegion(
        string name, string language, string? country, string? script)
    {
        Locale locale = Locale.FromCultureInfo(CultureInfo.GetCultureInfo(name));

        Assert.Equal(language, locale.LanguageCode);
        Assert.Equal(country, locale.CountryCode);
        Assert.Equal(script, locale.ScriptCode);
    }

    [Fact]
    public void FromCultureInfo_OfTheInvariantCultureIsEnglish()
    {
        Assert.Equal(new Locale("en"), Locale.FromCultureInfo(CultureInfo.InvariantCulture));
    }
}
