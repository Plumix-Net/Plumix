using System.Text.RegularExpressions;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class ThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly TextTheme DefaultGeometryTheme = Typography.EnglishLike2014;

    private static readonly TextTheme DefaultGeometryThemeM3 = Typography.EnglishLike2021;

    [Fact(DisplayName = "ThemeDataTween control test")]
    public void ThemeDataTweenControlTest()
    {
        var light = new ThemeData();
        var dark = ThemeData.Dark;
        var tween = new ThemeDataTween(begin: light, end: dark);
        Assert.Equal(ThemeData.Lerp(light, dark, 0.25), tween.Lerp(0.25));
    }

    [Fact(DisplayName = "PopupMenu inherits app theme")]
    public void PopupMenuInheritsAppTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Key popupMenuButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Dark),
            home: new Scaffold(appBar: new AppBar(actions: [
                new PopupMenuButton<string>(
                    key: popupMenuButtonKey,
                    itemBuilder: _ =>
                    {
                        return [new PopupMenuItem<string>(child: new Text("menuItem"))];
                    })
            ]))));

        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(Brightness.Dark, Theme.Of(tester.Element(Find.Text("menuItem"))).Brightness);
    }

    [Fact(DisplayName = "return correct brightness when just media query is given")]
    public void ReturnCorrectBrightnessWhenJustMediaQueryIsGiven()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new SizedBox()));

        Assert.Equal(Brightness.Dark, Theme.BrightnessOf(tester.Element(Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "return correct brightness with overriding theme brightness over media query")]
    public void ReturnCorrectBrightnessWithOverridingThemeBrightnessOverMediaQuery()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new Theme(data: new ThemeData(brightness: Brightness.Light), child: new SizedBox())));

        Assert.Equal(Brightness.Light, Theme.BrightnessOf(tester.Element(Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "returns Brightness.light when no theme or media query is present")]
    public void ReturnsBrightnessLightWhenNoThemeOrMediaQueryIsPresent()
    {
        using FrameworkDartTester tester = CreateTester();
        // Prevent the implicitly added View from adding a MediaQuery
        tester.PumpWidget(
            new RawView(view: new FlutterView(new Size(2400, 1800), 3.0, 77), child: new SizedBox()),
            wrapWithView: false);

        Assert.Equal(Brightness.Light, Theme.BrightnessOf(tester.Element(Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "return correct brightness when just media query is given")]
    public void ReturnCorrectBrightnessWhenJustMediaQueryIsGiven2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new SizedBox()));

        Assert.Equal(Brightness.Dark, Theme.MaybeBrightnessOf(tester.Element(Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "return correct brightness with overriding theme brightness over media query")]
    public void ReturnCorrectBrightnessWithOverridingThemeBrightnessOverMediaQuery2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(PlatformBrightness: Brightness.Dark),
            child: new Theme(data: new ThemeData(brightness: Brightness.Light), child: new SizedBox())));

        Assert.Equal(Brightness.Light, Theme.MaybeBrightnessOf(tester.Element(Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "returns null when no theme or media query is present")]
    public void ReturnsNullWhenNoThemeOrMediaQueryIsPresent()
    {
        using FrameworkDartTester tester = CreateTester();
        // Prevent the implicitly added View from adding a MediaQuery
        tester.PumpWidget(
            new RawView(view: new FlutterView(new Size(2400, 1800), 3.0, 77), child: new SizedBox()),
            wrapWithView: false);

        Assert.Null(Theme.MaybeBrightnessOf(tester.Element(Find.ByType<SizedBox>())));
    }

    [Fact(DisplayName = "Theme overrides selection style")]
    public void ThemeOverridesSelectionStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        var defaultSelectionColor = new Color(0x11111111);
        var defaultCursorColor = new Color(0x22222222);
        var themeSelectionColor = new Color(0x33333333);
        var themeCursorColor = new Color(0x44444444);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Dark),
            home: new Scaffold(body: new DefaultSelectionStyle(
                selectionColor: defaultSelectionColor,
                cursorColor: defaultCursorColor,
                child: new Theme(
                    data: new ThemeData(textSelectionTheme: new TextSelectionThemeData(
                        SelectionColor: themeSelectionColor,
                        CursorColor: themeCursorColor)),
                    child: new TextField(key: key))))));
        // Finds RenderEditable.
        RenderObject root = tester.RenderObject<RenderObject>(Find.ByType<EditableText>());
        RenderEditable renderEditable = null!;
        void RecursiveFinder(RenderObject child)
        {
            if (child is RenderEditable)
            {
                renderEditable = (RenderEditable)child;
                return;
            }
            child.VisitChildren(RecursiveFinder);
        }

        root.VisitChildren(RecursiveFinder);

        // Focus text field so it has a selection color. The selection color is null
        // on an unfocused text field.
        tester.Tap(Find.ByKey(key));
        tester.Pump();

        Assert.Equal(themeSelectionColor, renderEditable.SelectionColor);
        Assert.Equal(themeCursorColor, tester.Widget<EditableText>(Find.ByType<EditableText>()).CursorColor);
    }

    [Fact(DisplayName = "Material2 - Fallback theme")]
    public void Material2FallbackTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Builder(builder: context =>
            {
                capturedContext = context;
                return new Container();
            })));

        Assert.Equal(
            ThemeData.Localize(new ThemeData(useMaterial3: false), DefaultGeometryTheme),
            Theme.Of(capturedContext));
    }

    [Fact(DisplayName = "Material3 - Fallback theme")]
    public void Material3FallbackTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContextM3 = null!;
        tester.PumpWidget(new Theme(
            data: new ThemeData(),
            child: new Builder(builder: context =>
            {
                capturedContextM3 = context;
                return new Container();
            })));

        Assert.Equal(ThemeData.Localize(ThemeData.Fallback, DefaultGeometryThemeM3), Theme.Of(capturedContextM3));
    }

    [Theory(DisplayName = "Fallback theme updates platform when defaultTargetPlatform changes")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void FallbackThemeUpdatesPlatformWhenDefaultTargetPlatformChanges(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new Builder(builder: context =>
        {
            capturedContext = context;
            return new Container();
        }));

        Assert.Equal(PlatformDefaults.TargetPlatform, Theme.Of(capturedContext).Platform);
    }

    [Fact(DisplayName = "ThemeData.localize memoizes the result")]
    public void ThemeDataLocalizeMemoizesTheResult()
    {
        using FrameworkDartTester tester = CreateTester();
        var light = new ThemeData();
        var dark = ThemeData.Dark;

        // Same input, same output.
        Assert.Same(ThemeData.Localize(light, DefaultGeometryTheme), ThemeData.Localize(light, DefaultGeometryTheme));

        // Different text geometry, different output.
        Assert.NotSame(
            ThemeData.Localize(light, Typography.Tall2014),
            ThemeData.Localize(light, DefaultGeometryTheme));

        // Different base theme, different output.
        Assert.NotSame(
            ThemeData.Localize(dark, DefaultGeometryTheme),
            ThemeData.Localize(light, DefaultGeometryTheme));
    }

    [Fact(DisplayName = "Material2 - ThemeData with null typography uses proper defaults")]
    public void Material2ThemeDataWithNullTypographyUsesProperDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var m2Theme = new ThemeData(useMaterial3: false);
        Assert.Equal(Typography.Material2014(), m2Theme.Typography);
    }

    [Fact(DisplayName = "Material3 - ThemeData with null typography uses proper defaults")]
    public void Material3ThemeDataWithNullTypographyUsesProperDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var m3Theme = new ThemeData();
        Assert.Equal(Typography.Material2021(colorScheme: m3Theme.ColorScheme), m3Theme.Typography);
    }

    [Fact(DisplayName = "PopupMenu inherits shadowed app theme")]
    public void PopupMenuInheritsShadowedAppTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/5572
        Key popupMenuButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Dark),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Light),
                child: new Scaffold(appBar: new AppBar(actions: [
                    new PopupMenuButton<string>(
                        key: popupMenuButtonKey,
                        itemBuilder: _ =>
                        {
                            return [new PopupMenuItem<string>(child: new Text("menuItem"))];
                        })
                ])))));

        tester.Tap(Find.ByKey(popupMenuButtonKey));
        tester.Pump(TimeSpan.FromSeconds(1));

        Assert.Equal(Brightness.Light, Theme.Of(tester.Element(Find.Text("menuItem"))).Brightness);
    }

    [Fact(DisplayName = "DropdownMenu inherits shadowed app theme")]
    public void DropdownMenuInheritsShadowedAppTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Key dropdownMenuButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Dark),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Light),
                child: new Scaffold(appBar: new AppBar(actions: [
                    new DropdownButton<string>(
                        key: dropdownMenuButtonKey,
                        onChanged: _ => { },
                        value: "menuItem",
                        items: [new DropdownMenuItem<string>(value: "menuItem", child: new Text("menuItem"))])
                ])))));

        tester.Tap(Find.ByKey(dropdownMenuButtonKey));
        tester.Pump(TimeSpan.FromSeconds(1));

        foreach (Element item in tester.ElementList(Find.Text("menuItem")))
        {
            Assert.Equal(Brightness.Light, Theme.Of(item).Brightness);
        }
    }

    [Fact(DisplayName = "ModalBottomSheet inherits shadowed app theme")]
    public void ModalBottomSheetInheritsShadowedAppTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Dark),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Light),
                child: new Scaffold(body: new Center(child: new Builder(builder: context =>
                {
                    return new ElevatedButton(
                        onPressed: () =>
                        {
                            MaterialBottomSheets.ShowModalBottomSheet<object?>(
                                context: context,
                                builder: _ => new Text("bottomSheet"));
                        },
                        child: new Text("SHOW"));
                }))))));

        tester.Tap(Find.Text("SHOW"));
        tester.Pump(); // start animation
        tester.Pump(TimeSpan.FromSeconds(1)); // end animation
        Assert.Equal(Brightness.Light, Theme.Of(tester.Element(Find.Text("bottomSheet"))).Brightness);
    }

    [Fact(DisplayName = "Dialog inherits shadowed app theme")]
    public void DialogInheritsShadowedAppTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var scaffoldKey = new LabeledGlobalKey<ScaffoldState>(null);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(brightness: Brightness.Dark),
            home: new Theme(
                data: new ThemeData(brightness: Brightness.Light),
                child: new Scaffold(
                    key: scaffoldKey,
                    body: new Center(child: new Builder(builder: context =>
                    {
                        return new ElevatedButton(
                            onPressed: () =>
                            {
                                MaterialDialogs.ShowDialog<object?>(
                                    context: context,
                                    builder: _ => new Text("dialog"));
                            },
                            child: new Text("SHOW"));
                    }))))));

        tester.Tap(Find.Text("SHOW"));
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(Brightness.Light, Theme.Of(tester.Element(Find.Text("dialog"))).Brightness);
    }

    [Fact(DisplayName = "Scaffold inherits theme's scaffoldBackgroundColor")]
    public void ScaffoldInheritsThemeSScaffoldBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var green = new Color(0xFF00FF00);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(scaffoldBackgroundColor: green),
            home: new Scaffold(body: new Center(child: new Builder(builder: context =>
            {
                return new GestureDetector(
                    onTap: () =>
                    {
                        MaterialDialogs.ShowDialog<object?>(
                            context: context,
                            builder: _ =>
                            {
                                return new Scaffold(body: new SizedBox(width: 200.0, height: 200.0));
                            });
                    },
                    child: new Text("SHOW"));
            })))));

        tester.Tap(Find.Text("SHOW"));
        tester.Pump(TimeSpan.FromSeconds(1));

        List<Material.Material> materials = tester.WidgetList<Material.Material>(
            Find.ByType<Material.Material>()).ToList();
        Assert.Equal(2, materials.Count);
        Assert.Equal(green, materials[0].Color); // app scaffold
        Assert.Equal(green, materials[1].Color); // dialog scaffold
    }

    [Fact(DisplayName = "IconThemes are applied")]
    public void IconThemesAreApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(iconTheme: new IconThemeData(Color: MaterialColors.Green, Size: 10.0)),
            home: new Icon(Icons.Computer)));

        RenderParagraph glyphText = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());

        Assert.Equal(MaterialColors.Green, glyphText.Text.Style!.Color);
        Assert.Equal(10.0, glyphText.Text.Style!.FontSize);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(iconTheme: new IconThemeData(Color: MaterialColors.Orange, Size: 20.0)),
            home: new Icon(Icons.Computer)));
        tester.Pump(Ms(100)); // Halfway through the theme transition

        glyphText = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());

        Assert.Equal(Color.Lerp(MaterialColors.Green, MaterialColors.Orange, 0.5), glyphText.Text.Style!.Color);
        Assert.Equal(15.0, glyphText.Text.Style!.FontSize);

        tester.Pump(Ms(100)); // Finish the transition
        glyphText = tester.RenderObject<RenderParagraph>(Find.ByType<RichText>());

        Assert.Equal(MaterialColors.Orange, glyphText.Text.Style!.Color);
        Assert.Equal(20.0, glyphText.Text.Style!.FontSize);
    }

    [Fact(DisplayName = "Same ThemeData reapplied does not trigger descendants rebuilds")]
    public void SameThemeDataReappliedDoesNotTriggerDescendantsRebuilds()
    {
        using FrameworkDartTester tester = CreateTester();
        TestBuildCalled = 0;
        var themeData = new ThemeData(primaryColor: new Color(0xFF000000));

        var test = new Test();
        Widget BuildTheme()
        {
            return new Theme(data: themeData, child: test);
        }

        tester.PumpWidget(BuildTheme());
        Assert.Equal(1, TestBuildCalled);

        // Pump the same widgets again.
        tester.PumpWidget(BuildTheme());
        // No repeated build calls to the child since it's the same theme data.
        Assert.Equal(1, TestBuildCalled);

        // New instance of theme data but still the same content.
        themeData = new ThemeData(primaryColor: new Color(0xFF000000));
        tester.PumpWidget(BuildTheme());
        // Still no repeated calls.
        Assert.Equal(1, TestBuildCalled);

        // Different now.
        themeData = new ThemeData(primaryColor: new Color(0xFF222222));
        tester.PumpWidget(BuildTheme());
        // Should call build again.
        Assert.Equal(2, TestBuildCalled);
    }

    [Fact(DisplayName = "Text geometry set in Theme has higher precedence than that of Localizations")]
    public void TextGeometrySetInThemeHasHigherPrecedenceThanThatOfLocalizations()
    {
        using FrameworkDartTester tester = CreateTester();
        double kMagicFontSize = 4321.0;
        var fallback = ThemeData.Fallback;
        ThemeData customTheme = (fallback with
        {
            PrimaryTextTheme = fallback.PrimaryTextTheme.CopyWith(
                bodyMedium: fallback.PrimaryTextTheme.BodyMedium!.CopyWith(fontSize: kMagicFontSize))
        });
        Assert.Equal(kMagicFontSize, customTheme.PrimaryTextTheme.BodyMedium!.FontSize);

        double actualFontSize = default;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: customTheme,
                child: new Builder(builder: context =>
                {
                    ThemeData theme = Theme.Of(context);
                    actualFontSize = theme.PrimaryTextTheme.BodyMedium!.FontSize!.Value;
                    return new Text("A", style: theme.PrimaryTextTheme.BodyMedium);
                }))));

        Assert.Equal(kMagicFontSize, actualFontSize);
    }

    [DebugOnlyFact(DisplayName = "Material2 - Default Theme provides all basic TextStyle properties")]
    public void Material2DefaultThemeProvidesAllBasicTextStyleProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        ThemeData theme = null!;
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Builder(builder: context =>
                {
                    theme = Theme.Of(context);
                    return new Text("A");
                }))));

        List<TextStyle> ExtractStyles(TextTheme textTheme)
        {
            return [
                textTheme.DisplayLarge!,
                textTheme.DisplayMedium!,
                textTheme.DisplaySmall!,
                textTheme.HeadlineLarge!,
                textTheme.HeadlineMedium!,
                textTheme.HeadlineSmall!,
                textTheme.TitleLarge!,
                textTheme.TitleMedium!,
                textTheme.BodyLarge!,
                textTheme.BodyMedium!,
                textTheme.BodySmall!,
                textTheme.LabelLarge!,
                textTheme.LabelMedium!
            ];
        }

        foreach (var textTheme in ((TextTheme[])[theme.TextTheme, theme.PrimaryTextTheme]))
        {
            foreach (TextStyle style in ExtractStyles(textTheme))
            {
                Assert.False(style.Inherit);
                Assert.NotNull(style.Color);
                Assert.NotNull(style.FontFamily);
                Assert.NotNull(style.FontSize);
                Assert.NotNull(style.FontWeight);
                Assert.Null(style.FontStyle);
                Assert.Null(style.LetterSpacing);
                Assert.Null(style.WordSpacing);
                Assert.NotNull(style.TextBaseline);
                Assert.Null(style.Height);
                Assert.Equal(TextDecoration.None, style.Decoration);
                Assert.Null(style.DecorationColor);
                Assert.Null(style.DecorationStyle);
                Assert.NotNull(style.DebugLabel);
                Assert.Null(style.Locale);
                Assert.Null(style.Background);
            }
        }

        Assert.Equal(
            "(englishLike displayLarge 2014).merge(blackMountainView displayLarge)",
            theme.TextTheme.DisplayLarge!.DebugLabel);
    }

    [DebugOnlyFact(DisplayName = "Material3 - Default Theme provides all basic TextStyle properties")]
    public void Material3DefaultThemeProvidesAllBasicTextStyleProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        ThemeData theme = null!;
        tester.PumpWidget(new Theme(
            data: new ThemeData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Builder(builder: context =>
                {
                    theme = Theme.Of(context);
                    return new Text("A");
                }))));

        List<TextStyle> ExtractStyles(TextTheme textTheme)
        {
            return [
                textTheme.DisplayLarge!,
                textTheme.DisplayMedium!,
                textTheme.DisplaySmall!,
                textTheme.HeadlineLarge!,
                textTheme.HeadlineMedium!,
                textTheme.HeadlineSmall!,
                textTheme.TitleLarge!,
                textTheme.TitleMedium!,
                textTheme.BodyLarge!,
                textTheme.BodyMedium!,
                textTheme.BodySmall!,
                textTheme.LabelLarge!,
                textTheme.LabelMedium!
            ];
        }

        foreach (var textTheme in ((TextTheme[])[theme.TextTheme, theme.PrimaryTextTheme]))
        {
            foreach (TextStyle style in ExtractStyles(textTheme))
            {
                Assert.False(style.Inherit);
                Assert.NotNull(style.Color);
                Assert.NotNull(style.FontFamily);
                Assert.NotNull(style.FontSize);
                Assert.NotNull(style.FontWeight);
                Assert.Null(style.FontStyle);
                Assert.NotNull(style.LetterSpacing);
                Assert.Null(style.WordSpacing);
                Assert.NotNull(style.TextBaseline);
                Assert.NotNull(style.Height);
                Assert.Equal(TextDecoration.None, style.Decoration);
                Assert.NotNull(style.DecorationColor);
                Assert.Null(style.DecorationStyle);
                Assert.NotNull(style.DebugLabel);
                Assert.Null(style.Locale);
                Assert.Null(style.Background);
            }
        }

        Assert.Equal(
            "(englishLike displayLarge 2021).merge((blackMountainView displayLarge).apply)",
            theme.TextTheme.DisplayLarge!.DebugLabel);
    }

    private int _buildCount;

    private CupertinoThemeData? _actualTheme;

    private IconThemeData? _actualIconTheme;

    private BuildContext? _context;

    private readonly Widget _singletonThemeSubtree;

    public ThemeUpstreamDartParityTests()
    {
        _singletonThemeSubtree = new Builder(builder: localContext =>
        {
            _buildCount++;
            _actualTheme = CupertinoTheme.Of(localContext);
            _actualIconTheme = IconTheme.Of(localContext);
            _context = localContext;
            return new Placeholder();
        });
    }

    private CupertinoThemeData TestTheme(FrameworkDartTester tester, ThemeData theme)
    {
        tester.PumpWidget(new Theme(data: theme, child: _singletonThemeSubtree));
        return _actualTheme!;
    }

    private void SetUp1()
    {
        _buildCount = 0;
        _actualTheme = null;
        _actualIconTheme = null;
        _context = null;
    }

    [Fact(DisplayName = "Material2 - Dark theme has defaults")]
    public void Material2DarkThemeHasDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM2 = TestTheme(tester, new ThemeData(brightness: Brightness.Dark, useMaterial3: false));

        Assert.Equal(Brightness.Dark, themeM2.Brightness);
        Assert.Equal(MaterialColors.Blue, themeM2.PrimaryColor);
        Assert.Equal(MaterialColors.White, themeM2.PrimaryContrastingColor);
        Assert.Equal(MaterialColors.Grey[850], themeM2.ScaffoldBackgroundColor);
        Assert.Equal("CupertinoSystemText", themeM2.TextTheme.TextStyle.FontFamily);
        Assert.Equal(17.0, themeM2.TextTheme.TextStyle.FontSize);
    }

    [Fact(DisplayName = "Cupertino widgets correctly get the right text theme in dark mode")]
    public void CupertinoWidgetsCorrectlyGetTheRightTextThemeInDarkMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var textFieldKey = new LabeledGlobalKey<State<StatefulWidget>>(null);
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.Dark,
            home: new Scaffold(body: new CupertinoTextField(key: textFieldKey))));
        tester.PumpAndSettle();

        EditableText.EditableTextState state = tester.State<EditableText.EditableTextState>(
            Find.ByType<EditableText>());

        // Default CupertinoTextStyle color is a CupertinoDynamicColor.
        CupertinoThemeData cupertinoThemeData = CupertinoTheme.Of(textFieldKey.CurrentContext!);
        Assert.IsAssignableFrom<CupertinoDynamicColor>(cupertinoThemeData.TextTheme.TextStyle.Color);
        var themeTextStyleColor = ((CupertinoDynamicColor)cupertinoThemeData.TextTheme.TextStyle.Color!);

        // The value of the textfield's color should resolve to the theme's dark color.
        Assert.Equal(themeTextStyleColor.DarkColor.Value, state.Widget.Style.Color?.Value);
    }

    [Fact(DisplayName = "Material2 - Can override material theme")]
    public void Material2CanOverrideMaterialTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM2 = TestTheme(
            tester,
            new ThemeData(
                cupertinoOverrideTheme: new CupertinoThemeData(
                    scaffoldBackgroundColor: CupertinoColors.LightBackgroundGray),
                useMaterial3: false));

        Assert.Equal(Brightness.Light, themeM2.Brightness);
        // We took the scaffold background override but the rest are still cascaded
        // to the material themeM2.
        Assert.Equal(MaterialColors.Blue, themeM2.PrimaryColor);
        Assert.Equal(MaterialColors.White, themeM2.PrimaryContrastingColor);
        Assert.Equal(CupertinoColors.LightBackgroundGray, themeM2.ScaffoldBackgroundColor);
        Assert.Equal("CupertinoSystemText", themeM2.TextTheme.TextStyle.FontFamily);
        Assert.Equal(17.0, themeM2.TextTheme.TextStyle.FontSize);
    }

    [Fact(DisplayName = "Material3 - Can override material theme")]
    public void Material3CanOverrideMaterialTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM3 = TestTheme(
            tester,
            new ThemeData(
                cupertinoOverrideTheme: new CupertinoThemeData(
                    scaffoldBackgroundColor: CupertinoColors.LightBackgroundGray)));

        Assert.Equal(Brightness.Light, themeM3.Brightness);
        // We took the scaffold background override but the rest are still cascaded
        // to the material themeM3.
        Assert.Equal(new Color(0xff6750a4), themeM3.PrimaryColor);
        Assert.Equal(MaterialColors.White, themeM3.PrimaryContrastingColor);
        Assert.Equal(CupertinoColors.LightBackgroundGray, themeM3.ScaffoldBackgroundColor);
        Assert.Equal("CupertinoSystemText", themeM3.TextTheme.TextStyle.FontFamily);
        Assert.Equal(17.0, themeM3.TextTheme.TextStyle.FontSize);
    }

    [Fact(DisplayName = "Material2 - Can override properties that are independent of material")]
    public void Material2CanOverridePropertiesThatAreIndependentOfMaterial()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM2 = TestTheme(
            tester,
            new ThemeData(
                cupertinoOverrideTheme: new CupertinoThemeData(barBackgroundColor: CupertinoColors.Black),
                useMaterial3: false));

        Assert.Equal(MaterialColors.Blue, themeM2.PrimaryColor);
        // MaterialBasedCupertinoThemeData should also function like a normal CupertinoThemeData.
        Assert.Equal(CupertinoColors.Black, themeM2.BarBackgroundColor);
    }

    [Fact(DisplayName = "Material3 - Can override properties that are independent of material")]
    public void Material3CanOverridePropertiesThatAreIndependentOfMaterial()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM3 = TestTheme(
            tester,
            new ThemeData(cupertinoOverrideTheme: new CupertinoThemeData(barBackgroundColor: CupertinoColors.Black)));

        Assert.Equal(new Color(0xff6750a4), themeM3.PrimaryColor);
        // MaterialBasedCupertinoThemeData should also function like a normal CupertinoThemeData.
        Assert.Equal(CupertinoColors.Black, themeM3.BarBackgroundColor);
    }

    [Fact(DisplayName = "Material2 - Changing material theme triggers rebuilds")]
    public void Material2ChangingMaterialThemeTriggersRebuilds()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM2 = TestTheme(
            tester,
            new ThemeData(useMaterial3: false, primarySwatch: MaterialColors.Red));

        Assert.Equal(1, _buildCount);
        Assert.Equal(MaterialColors.Red, themeM2.PrimaryColor);

        themeM2 = TestTheme(tester, new ThemeData(useMaterial3: false, primarySwatch: MaterialColors.Orange));

        Assert.Equal(2, _buildCount);
        Assert.Equal(MaterialColors.Orange, themeM2.PrimaryColor);
    }

    [Fact(DisplayName = "Material3 - Changing material theme triggers rebuilds")]
    public void Material3ChangingMaterialThemeTriggersRebuilds()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData themeM3 = TestTheme(
            tester,
            new ThemeData(colorScheme: ColorScheme.Light(primary: MaterialColors.Red)));

        Assert.Equal(1, _buildCount);
        Assert.Equal(MaterialColors.Red, themeM3.PrimaryColor);

        themeM3 = TestTheme(tester, new ThemeData(colorScheme: ColorScheme.Light(primary: MaterialColors.Orange)));

        Assert.Equal(2, _buildCount);
        Assert.Equal(MaterialColors.Orange, themeM3.PrimaryColor);
    }

    [Fact(DisplayName = "CupertinoThemeData does not override material theme's icon theme")]
    public void CupertinoThemeDataDoesNotOverrideMaterialThemeSIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Color materialIconColor = MaterialColors.Blue;
        Color cupertinoIconColor = MaterialColors.Black;

        TestTheme(
            tester,
            new ThemeData(
                iconTheme: new IconThemeData(Color: materialIconColor),
                cupertinoOverrideTheme: new CupertinoThemeData(primaryColor: cupertinoIconColor)));

        Assert.Equal(1, _buildCount);
        Assert.Equal(materialIconColor, _actualIconTheme!.Color);
    }

    [Fact(DisplayName =
        "Material2 - Cupertino overrides do not block derivatives triggering rebuilds when derivatives are not "
        + "overridden")]
    public void Material2CupertinoOverridesDoNotBlockDerivativesTriggeringRebuildsWhenDerivativesAreNotOve()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData theme = TestTheme(
            tester,
            new ThemeData(
                useMaterial3: false,
                primarySwatch: MaterialColors.Purple,
                cupertinoOverrideTheme: new CupertinoThemeData(
                    primaryContrastingColor: CupertinoColors.DestructiveRed)));

        Assert.Equal(1, _buildCount);
        Assert.Equal(MaterialColors.Purple, theme.TextTheme.ActionTextStyle.Color);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.PrimaryContrastingColor);

        theme = TestTheme(
            tester,
            new ThemeData(
                useMaterial3: false,
                primarySwatch: MaterialColors.Green,
                cupertinoOverrideTheme: new CupertinoThemeData(
                    primaryContrastingColor: CupertinoColors.DestructiveRed)));

        Assert.Equal(2, _buildCount);
        Assert.Equal(MaterialColors.Green, theme.TextTheme.ActionTextStyle.Color);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.PrimaryContrastingColor);
    }

    [Fact(DisplayName =
        "Material3 - Cupertino overrides do not block derivatives triggering rebuilds when derivatives are not "
        + "overridden")]
    public void Material3CupertinoOverridesDoNotBlockDerivativesTriggeringRebuildsWhenDerivativesAreNotOve()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData theme = TestTheme(
            tester,
            new ThemeData(
                colorScheme: ColorScheme.Light(primary: MaterialColors.Purple),
                cupertinoOverrideTheme: new CupertinoThemeData(
                    primaryContrastingColor: CupertinoColors.DestructiveRed)));

        Assert.Equal(1, _buildCount);
        Assert.Equal(MaterialColors.Purple, theme.TextTheme.ActionTextStyle.Color);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.PrimaryContrastingColor);

        theme = TestTheme(
            tester,
            new ThemeData(
                colorScheme: ColorScheme.Light(primary: MaterialColors.Green),
                cupertinoOverrideTheme: new CupertinoThemeData(
                    primaryContrastingColor: CupertinoColors.DestructiveRed)));

        Assert.Equal(2, _buildCount);
        Assert.Equal(MaterialColors.Green, theme.TextTheme.ActionTextStyle.Color);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.PrimaryContrastingColor);
    }

    [Fact(DisplayName = "Material2 - copyWith only copies the overrides, not the material or cupertino derivatives")]
    public void Material2CopyWithOnlyCopiesTheOverridesNotTheMaterialOrCupertinoDerivatives()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData originalTheme = TestTheme(
            tester,
            new ThemeData(
                useMaterial3: false,
                primarySwatch: MaterialColors.Purple,
                cupertinoOverrideTheme: new CupertinoThemeData(primaryContrastingColor: CupertinoColors.ActiveOrange)));

        CupertinoThemeData copiedTheme = originalTheme.CopyWith(barBackgroundColor: CupertinoColors.DestructiveRed);

        CupertinoThemeData theme = TestTheme(
            tester,
            new ThemeData(
                useMaterial3: false,
                primarySwatch: MaterialColors.Blue,
                cupertinoOverrideTheme: copiedTheme));

        Assert.Equal(MaterialColors.Blue, theme.PrimaryColor);
        Assert.Equal(CupertinoColors.ActiveOrange, theme.PrimaryContrastingColor);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.BarBackgroundColor);
    }

    [Fact(DisplayName = "Material3 - copyWith only copies the overrides, not the material or cupertino derivatives")]
    public void Material3CopyWithOnlyCopiesTheOverridesNotTheMaterialOrCupertinoDerivatives()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData originalTheme = TestTheme(
            tester,
            new ThemeData(
                colorScheme: ColorScheme.Light(primary: MaterialColors.Purple),
                cupertinoOverrideTheme: new CupertinoThemeData(primaryContrastingColor: CupertinoColors.ActiveOrange)));

        CupertinoThemeData copiedTheme = originalTheme.CopyWith(barBackgroundColor: CupertinoColors.DestructiveRed);

        CupertinoThemeData theme = TestTheme(
            tester,
            new ThemeData(
                colorScheme: ColorScheme.Light(primary: MaterialColors.Blue),
                cupertinoOverrideTheme: copiedTheme));

        Assert.Equal(MaterialColors.Blue, theme.PrimaryColor);
        Assert.Equal(CupertinoColors.ActiveOrange, theme.PrimaryContrastingColor);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.BarBackgroundColor);
    }

    [Fact(DisplayName = "Material2 - Material themes with no cupertino overrides can also be copyWith'ed")]
    public void Material2MaterialThemesWithNoCupertinoOverridesCanAlsoBeCopyWithEd()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData originalTheme = TestTheme(
            tester,
            new ThemeData(useMaterial3: false, primarySwatch: MaterialColors.Purple));

        CupertinoThemeData copiedTheme = originalTheme.CopyWith(
            primaryContrastingColor: CupertinoColors.DestructiveRed);

        CupertinoThemeData theme = TestTheme(
            tester,
            new ThemeData(
                useMaterial3: false,
                primarySwatch: MaterialColors.Blue,
                cupertinoOverrideTheme: copiedTheme));

        Assert.Equal(MaterialColors.Blue, theme.PrimaryColor);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.PrimaryContrastingColor);
    }

    [Fact(DisplayName = "Material3 - Material themes with no cupertino overrides can also be copyWith'ed")]
    public void Material3MaterialThemesWithNoCupertinoOverridesCanAlsoBeCopyWithEd()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        CupertinoThemeData originalTheme = TestTheme(
            tester,
            new ThemeData(colorScheme: ColorScheme.Light(primary: MaterialColors.Purple)));

        CupertinoThemeData copiedTheme = originalTheme.CopyWith(
            primaryContrastingColor: CupertinoColors.DestructiveRed);

        CupertinoThemeData theme = TestTheme(
            tester,
            new ThemeData(
                colorScheme: ColorScheme.Light(primary: MaterialColors.Blue),
                cupertinoOverrideTheme: copiedTheme));

        Assert.Equal(MaterialColors.Blue, theme.PrimaryColor);
        Assert.Equal(CupertinoColors.DestructiveRed, theme.PrimaryContrastingColor);
    }

    private static int TestBuildCalled = 0;

    private sealed class Test : StatelessWidget
    {
        public Test(Key? key = null) : base(key: key)
        {
        }

        public override Widget Build(BuildContext context)
        {
            TestBuildCalled += 1;
            return new Container(decoration: new BoxDecoration(Color: Theme.Of(context).PrimaryColor));
        }
    }
}
