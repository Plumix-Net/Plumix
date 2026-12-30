using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Fonts;

// C#-only infrastructure: the web engine's default font. A page sees no system fonts, so the engine loads Roboto
// for every app and puts it after the style's own families
// (engine/src/flutter/lib/web_ui/lib/src/engine/canvaskit/fonts.dart: `loadAssetFonts`; font_fallbacks.dart:
// `globalFontFallbacks`). Without it Avalonia falls back to the only font inside SkiaSharp's WebAssembly build,
// Noto Mono.
internal static class BrowserFonts
{
    private const string CollectionKey = "fonts:Roboto";

    /// <summary>Makes the bundled Roboto the font of every family the app has not loaded itself.</summary>
    public static AppBuilder WithRobotoFont(this AppBuilder builder) => builder
        .With(new FontManagerOptions { DefaultFamilyName = $"{CollectionKey}#Roboto" })
        .ConfigureFonts(static fontManager => fontManager.AddFontCollection(new EmbeddedFontCollection(
            new Uri(CollectionKey),
            new Uri("avares://Plumix.Browser/Assets/Fonts"))));
}
