using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/floating_action_button_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FloatingActionButtonThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "FloatingActionButtonThemeData copyWith, ==, hashCode basics")]
    public void FloatingActionButtonThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new FloatingActionButtonThemeData().CopyWith(), new FloatingActionButtonThemeData());
        Assert.Equal(
            new FloatingActionButtonThemeData().CopyWith().GetHashCode(),
            new FloatingActionButtonThemeData().GetHashCode());
    }

    [Fact(DisplayName = "FloatingActionButtonThemeData lerp special cases")]
    public void FloatingActionButtonThemeDataLerpSpecialCases()
    {
        Assert.Null(FloatingActionButtonThemeData.Lerp(null, null, 0));
        var data = new FloatingActionButtonThemeData();
        Assert.True(ReferenceEquals(FloatingActionButtonThemeData.Lerp(data, data, 0.5), data));
    }

    [Fact(DisplayName =
        "Material3: Default values are used when no FloatingActionButton or FloatingActionButtonThemeData "
        + "properties are specified")]
    public void Material3DefaultValuesAreUsedWhenNoFloatingActionButtonOrFloatingActionButtonThemeDataProp()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: colorScheme),
            home: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                child: new Icon(Icons.Add)))));

        Assert.Equal(colorScheme.PrimaryContainer, GetRawMaterialButton(tester).FillColor);
        Assert.Equal(colorScheme.OnPrimaryContainer, GetRichText(tester).Text.Style!.Color);

        // These defaults come directly from the [FloatingActionButton].
        Assert.Equal(6.0, GetRawMaterialButton(tester).Elevation);
        Assert.Equal(6.0, GetRawMaterialButton(tester).HighlightElevation);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            GetRawMaterialButton(tester).Shape);
        Assert.Equal(colorScheme.OnPrimaryContainer.WithOpacity(0.1), GetRawMaterialButton(tester).SplashColor);
        Assert.Equal(BoxConstraints.TightFor(width: 56.0, height: 56.0), GetRawMaterialButton(tester).Constraints);
        Assert.Equal(24.0, GetIconSize(tester).Width);
        Assert.Equal(24.0, GetIconSize(tester).Height);
    }

    [Fact(DisplayName =
        "Material2: Default values are used when no FloatingActionButton or FloatingActionButtonThemeData "
        + "properties are specified")]
    public void Material2DefaultValuesAreUsedWhenNoFloatingActionButtonOrFloatingActionButtonThemeDataProp()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(useMaterial3: false, colorScheme: colorScheme),
            home: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                child: new Icon(Icons.Add)))));

        Assert.Equal(colorScheme.Secondary, GetRawMaterialButton(tester).FillColor);
        Assert.Equal(colorScheme.OnSecondary, GetRichText(tester).Text.Style!.Color);

        // These defaults come directly from the [FloatingActionButton].
        Assert.Equal(6.0, GetRawMaterialButton(tester).Elevation);
        Assert.Equal(12.0, GetRawMaterialButton(tester).HighlightElevation);
        Assert.Equal(new CircleBorder(), GetRawMaterialButton(tester).Shape);
        Assert.Equal(new ThemeData().SplashColor, GetRawMaterialButton(tester).SplashColor);
        Assert.Equal(BoxConstraints.TightFor(width: 56.0, height: 56.0), GetRawMaterialButton(tester).Constraints);
        Assert.Equal(24.0, GetIconSize(tester).Width);
        Assert.Equal(24.0, GetIconSize(tester).Height);
    }

    [Fact(DisplayName =
        "FloatingActionButtonThemeData values are used when no FloatingActionButton properties are specified")]
    public void FloatingActionButtonThemeDataValuesAreUsedWhenNoFloatingActionButtonPropertiesAreSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xBEEFBEEF);
        var foregroundColor = new Color(0xFACEFACE);
        var splashColor = new Color(0xCAFEFEED);
        double elevation = 7;
        double disabledElevation = 1;
        double highlightElevation = 13;
        ShapeBorder shape = new StadiumBorder();
        var constraints = BoxConstraints.TightFor(width: 100.0, height: 100.0);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(floatingActionButtonTheme: new FloatingActionButtonThemeData(
                BackgroundColor: backgroundColor,
                ForegroundColor: foregroundColor,
                SplashColor: splashColor,
                Elevation: elevation,
                DisabledElevation: disabledElevation,
                HighlightElevation: highlightElevation,
                Shape: shape,
                SizeConstraints: constraints)),
            home: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                child: new Icon(Icons.Add)))));

        Assert.Equal(backgroundColor, GetRawMaterialButton(tester).FillColor);
        Assert.Equal(foregroundColor, GetRichText(tester).Text.Style!.Color);
        Assert.Equal(elevation, GetRawMaterialButton(tester).Elevation);
        Assert.Equal(disabledElevation, GetRawMaterialButton(tester).DisabledElevation);
        Assert.Equal(highlightElevation, GetRawMaterialButton(tester).HighlightElevation);
        Assert.Equal(shape, GetRawMaterialButton(tester).Shape);
        Assert.Equal(splashColor, GetRawMaterialButton(tester).SplashColor);
        Assert.Equal(constraints, GetRawMaterialButton(tester).Constraints);
    }

    [Fact(DisplayName =
        "FloatingActionButton values take priority over FloatingActionButtonThemeData values when both "
        + "properties are specified")]
    public void FloatingActionButtonValuesTakePriorityOverFloatingActionButtonThemeDataValuesWhenBothPrope()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        var foregroundColor = new Color(0x00000002);
        var splashColor = new Color(0x00000003);
        double elevation = 7;
        double disabledElevation = 1;
        double highlightElevation = 13;
        ShapeBorder shape = new StadiumBorder();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(floatingActionButtonTheme: new FloatingActionButtonThemeData(
                BackgroundColor: new Color(0x00000004),
                ForegroundColor: new Color(0x00000005),
                SplashColor: new Color(0x00000006),
                Elevation: 23,
                DisabledElevation: 11,
                HighlightElevation: 43,
                Shape: new BeveledRectangleBorder())),
            home: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                backgroundColor: backgroundColor,
                foregroundColor: foregroundColor,
                splashColor: splashColor,
                elevation: elevation,
                disabledElevation: disabledElevation,
                highlightElevation: highlightElevation,
                shape: shape,
                child: new Icon(Icons.Add)))));

        Assert.Equal(backgroundColor, GetRawMaterialButton(tester).FillColor);
        Assert.Equal(foregroundColor, GetRichText(tester).Text.Style!.Color);
        Assert.Equal(elevation, GetRawMaterialButton(tester).Elevation);
        Assert.Equal(disabledElevation, GetRawMaterialButton(tester).DisabledElevation);
        Assert.Equal(highlightElevation, GetRawMaterialButton(tester).HighlightElevation);
        Assert.Equal(shape, GetRawMaterialButton(tester).Shape);
        Assert.Equal(splashColor, GetRawMaterialButton(tester).SplashColor);
    }

    [Fact(DisplayName = "Local FloatingActionButtonTheme properties are used")]
    public void LocalFloatingActionButtonThemePropertiesAreUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        var foregroundColor = new Color(0x00000002);
        var splashColor = new Color(0x00000003);
        double elevation = 7;
        double disabledElevation = 1;
        double highlightElevation = 13;
        ShapeBorder shape = new StadiumBorder();

        tester.PumpWidget(new MaterialApp(home: new FloatingActionButtonTheme(
            data: new FloatingActionButtonThemeData(
                BackgroundColor: backgroundColor,
                ForegroundColor: foregroundColor,
                SplashColor: splashColor,
                Elevation: elevation,
                DisabledElevation: disabledElevation,
                HighlightElevation: highlightElevation,
                Shape: shape),
            child: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                child: new Icon(Icons.Add))))));

        Assert.Equal(backgroundColor, GetRawMaterialButton(tester).FillColor);
        Assert.Equal(foregroundColor, GetRichText(tester).Text.Style!.Color);
        Assert.Equal(elevation, GetRawMaterialButton(tester).Elevation);
        Assert.Equal(disabledElevation, GetRawMaterialButton(tester).DisabledElevation);
        Assert.Equal(highlightElevation, GetRawMaterialButton(tester).HighlightElevation);
        Assert.Equal(shape, GetRawMaterialButton(tester).Shape);
        Assert.Equal(splashColor, GetRawMaterialButton(tester).SplashColor);
    }

    [Fact(DisplayName = "Local FloatingActionButtonTheme takes priority over ThemeData.floatingActionButtonTheme")]
    public void LocalFloatingActionButtonThemeTakesPriorityOverThemeDataFloatingActionButtonTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0x00000001);
        var foregroundColor = new Color(0x00000002);
        var splashColor = new Color(0x00000003);
        double elevation = 7;
        double disabledElevation = 1;
        double highlightElevation = 13;
        ShapeBorder shape = new StadiumBorder();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(floatingActionButtonTheme: new FloatingActionButtonThemeData(
                BackgroundColor: new Color(0x00000004),
                ForegroundColor: new Color(0x00000005),
                SplashColor: new Color(0x00000006),
                Elevation: 23,
                DisabledElevation: 11,
                HighlightElevation: 43,
                Shape: new BeveledRectangleBorder())),
            home: new FloatingActionButtonTheme(
                data: new FloatingActionButtonThemeData(
                    BackgroundColor: backgroundColor,
                    ForegroundColor: foregroundColor,
                    SplashColor: splashColor,
                    Elevation: elevation,
                    DisabledElevation: disabledElevation,
                    HighlightElevation: highlightElevation,
                    Shape: shape),
                child: new Scaffold(floatingActionButton: new FloatingActionButton(
                    onPressed: () => { },
                    child: new Icon(Icons.Add))))));

        Assert.Equal(backgroundColor, GetRawMaterialButton(tester).FillColor);
        Assert.Equal(foregroundColor, GetRichText(tester).Text.Style!.Color);
        Assert.Equal(elevation, GetRawMaterialButton(tester).Elevation);
        Assert.Equal(disabledElevation, GetRawMaterialButton(tester).DisabledElevation);
        Assert.Equal(highlightElevation, GetRawMaterialButton(tester).HighlightElevation);
        Assert.Equal(shape, GetRawMaterialButton(tester).Shape);
        Assert.Equal(splashColor, GetRawMaterialButton(tester).SplashColor);
    }

    [Fact(DisplayName = "FloatingActionButton uses a custom shape when specified in the theme")]
    public void FloatingActionButtonUsesACustomShapeWhenSpecifiedInTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        ShapeBorder customShape = new BeveledRectangleBorder();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: () => { },
            shape: customShape))));

        Assert.Equal(customShape, GetRawMaterialButton(tester).Shape);
    }

    [Fact(DisplayName = "FloatingActionButton.small uses custom constraints when specified in the theme")]
    public void FloatingActionButtonSmallUsesCustomConstraintsWhenSpecifiedInTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var constraints = BoxConstraints.TightFor(width: 100.0, height: 100.0);
        double iconSize = 24.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                floatingActionButtonTheme: new FloatingActionButtonThemeData(SmallSizeConstraints: constraints)),
            home: new Scaffold(floatingActionButton: FloatingActionButton.Small(
                onPressed: () => { },
                child: new Icon(Icons.Add)))));

        Assert.Equal(constraints, GetRawMaterialButton(tester).Constraints);
        Assert.Equal(iconSize, GetIconSize(tester).Width);
        Assert.Equal(iconSize, GetIconSize(tester).Height);
    }

    [Fact(DisplayName = "FloatingActionButton.large uses custom constraints when specified in the theme")]
    public void FloatingActionButtonLargeUsesCustomConstraintsWhenSpecifiedInTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var constraints = BoxConstraints.TightFor(width: 100.0, height: 100.0);
        double iconSize = 36.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                floatingActionButtonTheme: new FloatingActionButtonThemeData(LargeSizeConstraints: constraints)),
            home: new Scaffold(floatingActionButton: FloatingActionButton.Large(
                onPressed: () => { },
                child: new Icon(Icons.Add)))));

        Assert.Equal(constraints, GetRawMaterialButton(tester).Constraints);
        Assert.Equal(iconSize, GetIconSize(tester).Width);
        Assert.Equal(iconSize, GetIconSize(tester).Height);
    }

    [Fact(DisplayName = "Material3: FloatingActionButton.extended uses custom properties when specified in the theme")]
    public void Material3FloatingActionButtonExtendedUsesCustomPropertiesWhenSpecifiedInTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        var constraints = BoxConstraints.TightFor(height: 100.0);
        double iconLabelSpacing = 33.0;
        var padding = EdgeInsetsDirectional.Only(start: 5.0, end: 6.0);
        var textStyle = new TextStyle(LetterSpacing: 2.0);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: colorScheme,
                floatingActionButtonTheme: new FloatingActionButtonThemeData(
                    ExtendedSizeConstraints: constraints,
                    ExtendedIconLabelSpacing: iconLabelSpacing,
                    ExtendedPadding: padding,
                    ExtendedTextStyle: textStyle)),
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                onPressed: () => { },
                label: new Text("Extended", key: labelKey),
                icon: new Icon(Icons.Add, key: iconKey)))));

        Assert.Equal(constraints, GetRawMaterialButton(tester).Constraints);
        Assert.Equal(
            iconLabelSpacing,
            tester.GetTopLeft(Find.ByKey(labelKey)).Dx - tester.GetTopRight(Find.ByKey(iconKey)).Dx);
        Assert.Equal(
            padding.Start,
            tester.GetTopLeft(Find.ByKey(iconKey)).Dx - tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);
        Assert.Equal(
            padding.End,
            tester.GetTopRight(Find.ByType<FloatingActionButton>()).Dx - tester.GetTopRight(Find.ByKey(labelKey)).Dx);
        Assert.Equal(
            textStyle.CopyWith(color: colorScheme.OnPrimaryContainer),
            GetRawMaterialButton(tester).TextStyle);
    }

    [Fact(DisplayName = "Material2: FloatingActionButton.extended uses custom properties when specified in the theme")]
    public void Material2FloatingActionButtonExtendedUsesCustomPropertiesWhenSpecifiedInTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        var constraints = BoxConstraints.TightFor(height: 100.0);
        double iconLabelSpacing = 33.0;
        var padding = EdgeInsetsDirectional.Only(start: 5.0, end: 6.0);
        var textStyle = new TextStyle(LetterSpacing: 2.0);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                floatingActionButtonTheme: new FloatingActionButtonThemeData(
                    ExtendedSizeConstraints: constraints,
                    ExtendedIconLabelSpacing: iconLabelSpacing,
                    ExtendedPadding: padding,
                    ExtendedTextStyle: textStyle)),
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                onPressed: () => { },
                label: new Text("Extended", key: labelKey),
                icon: new Icon(Icons.Add, key: iconKey)))));

        Assert.Equal(constraints, GetRawMaterialButton(tester).Constraints);
        Assert.Equal(
            iconLabelSpacing,
            tester.GetTopLeft(Find.ByKey(labelKey)).Dx - tester.GetTopRight(Find.ByKey(iconKey)).Dx);
        Assert.Equal(
            padding.Start,
            tester.GetTopLeft(Find.ByKey(iconKey)).Dx - tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);
        Assert.Equal(
            padding.End,
            tester.GetTopRight(Find.ByType<FloatingActionButton>()).Dx - tester.GetTopRight(Find.ByKey(labelKey)).Dx);
        // The color comes from the default color scheme's onSecondary value.
        Assert.Equal(textStyle.CopyWith(color: new Color(0xffffffff)), GetRawMaterialButton(tester).TextStyle);
    }

    [Fact(DisplayName =
        "Material3: FloatingActionButton.extended custom properties takes priority over "
        + "FloatingActionButtonThemeData spacing")]
    public void Material3FloatingActionButtonExtendedCustomPropertiesTakesPriorityOverFloatingActionButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        double iconLabelSpacing = 33.0;
        var padding = EdgeInsetsDirectional.Only(start: 5.0, end: 6.0);
        var textStyle = new TextStyle(LetterSpacing: 2.0);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                colorScheme: colorScheme,
                floatingActionButtonTheme: new FloatingActionButtonThemeData(
                    ExtendedIconLabelSpacing: 25.0,
                    ExtendedPadding: EdgeInsetsDirectional.Only(start: 7.0, end: 8.0),
                    ExtendedTextStyle: new TextStyle(LetterSpacing: 3.0))),
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                onPressed: () => { },
                label: new Text("Extended", key: labelKey),
                icon: new Icon(Icons.Add, key: iconKey),
                extendedIconLabelSpacing: iconLabelSpacing,
                extendedPadding: padding,
                extendedTextStyle: textStyle))));

        Assert.Equal(
            iconLabelSpacing,
            tester.GetTopLeft(Find.ByKey(labelKey)).Dx - tester.GetTopRight(Find.ByKey(iconKey)).Dx);
        Assert.Equal(
            padding.Start,
            tester.GetTopLeft(Find.ByKey(iconKey)).Dx - tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);
        Assert.Equal(
            padding.End,
            tester.GetTopRight(Find.ByType<FloatingActionButton>()).Dx - tester.GetTopRight(Find.ByKey(labelKey)).Dx);
        Assert.Equal(
            textStyle.CopyWith(color: colorScheme.OnPrimaryContainer),
            GetRawMaterialButton(tester).TextStyle);
    }

    [Fact(DisplayName =
        "Material2: FloatingActionButton.extended custom properties takes priority over "
        + "FloatingActionButtonThemeData spacing")]
    public void Material2FloatingActionButtonExtendedCustomPropertiesTakesPriorityOverFloatingActionButton()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        double iconLabelSpacing = 33.0;
        var padding = EdgeInsetsDirectional.Only(start: 5.0, end: 6.0);
        var textStyle = new TextStyle(LetterSpacing: 2.0);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                useMaterial3: false,
                floatingActionButtonTheme: new FloatingActionButtonThemeData(
                    ExtendedIconLabelSpacing: 25.0,
                    ExtendedPadding: EdgeInsetsDirectional.Only(start: 7.0, end: 8.0),
                    ExtendedTextStyle: new TextStyle(LetterSpacing: 3.0))),
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                onPressed: () => { },
                label: new Text("Extended", key: labelKey),
                icon: new Icon(Icons.Add, key: iconKey),
                extendedIconLabelSpacing: iconLabelSpacing,
                extendedPadding: padding,
                extendedTextStyle: textStyle))));

        Assert.Equal(
            iconLabelSpacing,
            tester.GetTopLeft(Find.ByKey(labelKey)).Dx - tester.GetTopRight(Find.ByKey(iconKey)).Dx);
        Assert.Equal(
            padding.Start,
            tester.GetTopLeft(Find.ByKey(iconKey)).Dx - tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);
        Assert.Equal(
            padding.End,
            tester.GetTopRight(Find.ByType<FloatingActionButton>()).Dx - tester.GetTopRight(Find.ByKey(labelKey)).Dx);
        // The color comes from the default color scheme's onSecondary value.
        Assert.Equal(textStyle.CopyWith(color: new Color(0xffffffff)), GetRawMaterialButton(tester).TextStyle);
    }

    [DebugOnlyFact(DisplayName = "default FloatingActionButton debugFillProperties")]
    public void DefaultFloatingActionButtonDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new FloatingActionButtonThemeData().DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "Material implements debugFillProperties")]
    public void MaterialImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new FloatingActionButtonThemeData(
            ForegroundColor: new Color(0xFEEDFEED),
            BackgroundColor: new Color(0xCAFECAFE),
            FocusColor: new Color(0xFEEDFEE1),
            HoverColor: new Color(0xFEEDFEE2),
            SplashColor: new Color(0xFEEDFEE3),
            Elevation: 23,
            FocusElevation: 9,
            HoverElevation: 10,
            DisabledElevation: 11,
            HighlightElevation: 43,
            Shape: new BeveledRectangleBorder(),
            EnableFeedback: true,
            IconSize: 42,
            SizeConstraints: BoxConstraints.TightFor(width: 100.0, height: 100.0),
            SmallSizeConstraints: BoxConstraints.TightFor(width: 101.0, height: 101.0),
            LargeSizeConstraints: BoxConstraints.TightFor(width: 102.0, height: 102.0),
            ExtendedSizeConstraints: new BoxConstraints(MinHeight: 103.0, MaxHeight: 103.0),
            ExtendedIconLabelSpacing: 12,
            ExtendedPadding: EdgeInsetsDirectional.Only(start: 7.0, end: 8.0),
            ExtendedTextStyle: new TextStyle(LetterSpacing: 2.0),
            MouseCursor: WidgetStateMouseCursor.Clickable).DebugFillProperties(builder);

        List<string> description = DescriptionOf(builder);

        Assert.Equal(
            new List<string> {
                $"foregroundColor: {new Color(0xfeedfeed)}",
                $"backgroundColor: {new Color(0xcafecafe)}",
                $"focusColor: {new Color(0xfeedfee1)}",
                $"hoverColor: {new Color(0xfeedfee2)}",
                $"splashColor: {new Color(0xfeedfee3)}",
                "elevation: 23.0",
                "focusElevation: 9.0",
                "hoverElevation: 10.0",
                "disabledElevation: 11.0",
                "highlightElevation: 43.0",
                "shape: BeveledRectangleBorder(BorderSide(width: 0.0, style: none), BorderRadius.zero)",
                "enableFeedback: true",
                "iconSize: 42.0",
                "sizeConstraints: BoxConstraints(w=100.0, h=100.0)",
                "smallSizeConstraints: BoxConstraints(w=101.0, h=101.0)",
                "largeSizeConstraints: BoxConstraints(w=102.0, h=102.0)",
                "extendedSizeConstraints: BoxConstraints(0.0<=w<=Infinity, h=103.0)",
                "extendedIconLabelSpacing: 12.0",
                "extendedPadding: EdgeInsetsDirectional(7.0, 0.0, 8.0, 0.0)",
                "extendedTextStyle: TextStyle(inherit: true, letterSpacing: 2.0)",
                "mouseCursor: WidgetStateMouseCursor(clickable)"
             },
            description);
    }

    [DebugOnlyFact(DisplayName =
        "FloatingActionButton.mouseCursor uses FloatingActionButtonThemeData.mouseCursor when specified.")]
    public void FloatingActionButtonMouseCursorUsesFloatingActionButtonThemeDataMouseCursorWhenSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(
                floatingActionButtonTheme: new FloatingActionButtonThemeData(
                    MouseCursor: WidgetStateProperty<MouseCursor?>.All(SystemMouseCursors.Text))),
            home: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                child: new Icon(Icons.Add)))));

        tester.PumpAndSettle();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
    }

    private static RawMaterialButton GetRawMaterialButton(FrameworkDartTester tester)
    {
        return tester.Widget<RawMaterialButton>(Find.Descendant(
            of: Find.ByType<FloatingActionButton>(),
            matching: Find.ByType<RawMaterialButton>()));
    }

    private static RichText GetRichText(FrameworkDartTester tester)
    {
        return tester.Widget<RichText>(Find.Descendant(
            of: Find.ByType<FloatingActionButton>(),
            matching: Find.ByType<RichText>()));
    }

    private static SizedBox GetIconSize(FrameworkDartTester tester)
    {
        return tester.Widget<SizedBox>(Find.Descendant(
            of: Find.Descendant(of: Find.ByType<FloatingActionButton>(), matching: Find.ByType<Icon>()),
            matching: Find.ByType<SizedBox>()));
    }
}
