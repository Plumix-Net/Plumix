using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/floating_action_button_test.dart (material_ui 1.14.0),
// the 'Material 3 Expressive' group.

[Collection(SchedulerTestCollection.Name)]
public sealed class FloatingActionButtonM3EUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly FloatingActionButtonThemeData M3EFabTheme =
        new(Variant: StyleVariant.Material3Expressive);

    private static readonly ThemeData M3ETheme = new(floatingActionButtonTheme: M3EFabTheme);

    private static readonly Color PressedColor = new(0xFFFF0000);
    private static readonly Color HoveredColor = new(0xFF00FF00);
    private static readonly Color DefaultColor = new(0xFF0000FF);

    private static readonly OutlinedBorder PressedShape =
        new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0)));

    private static readonly OutlinedBorder HoveredShape =
        new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(4.0)));

    private static readonly OutlinedBorder DefaultShape = new StadiumBorder();

    private static readonly WidgetStateColor StateColor = WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Pressed) ? PressedColor
        : states.Contains(WidgetState.Hovered) ? HoveredColor
        : DefaultColor);

    private static readonly WidgetStateOutlinedBorder StateShape = WidgetStateOutlinedBorder.ResolveWith(states =>
        states.Contains(WidgetState.Pressed) ? PressedShape
        : states.Contains(WidgetState.Hovered) ? HoveredShape
        : DefaultShape);

    [Fact(DisplayName = "Material 3 remains the default")]
    public void Material3RemainsTheDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(tester, new FloatingActionButton(onPressed: () => { }), theme: new ThemeData());
        Finds.OneWidget(Find.ByType<RawMaterialButton>());
    }

    [Fact(DisplayName = "The variant has no effect when useMaterial3 is false")]
    public void TheVariantHasNoEffectWhenUseMaterial3IsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(
            tester,
            new FloatingActionButton(onPressed: () => { }),
            theme: new ThemeData(useMaterial3: false, floatingActionButtonTheme: M3EFabTheme));
        Finds.OneWidget(Find.ByType<RawMaterialButton>());
    }

    [Fact(DisplayName = "A nested FloatingActionButtonTheme can opt a subtree back out")]
    public void ANestedFloatingActionButtonThemeCanOptASubtreeBackOut()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme,
            home: new Scaffold(
                body: new FloatingActionButtonTheme(
                    data: new FloatingActionButtonThemeData(Variant: StyleVariant.Material3),
                    child: new FloatingActionButton(onPressed: () => { }, heroTag: "m3")),
                floatingActionButton: new FloatingActionButton(onPressed: () => { }))));

        Finds.OneWidget(Find.ByType<RawMaterialButton>());
        Finds.OneWidget(Find.Descendant(
            of: Find.ByType<FloatingActionButtonTheme>(),
            matching: Find.ByType<RawMaterialButton>()));
    }

    [Fact(DisplayName = "Default values")]
    public void DefaultValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        PumpFab(
            tester,
            new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)),
            theme: new ThemeData(colorScheme: colorScheme, floatingActionButtonTheme: M3EFabTheme));

        Finds.Nothing(Find.ByType<RawMaterialButton>());
        MaterialWidget material = GetMaterial(tester);
        Assert.Equal(colorScheme.PrimaryContainer, material.Color);
        Assert.Equal(colorScheme.Shadow, material.ShadowColor);
        Assert.Equal(MaterialColors.Transparent, material.SurfaceTintColor);
        Assert.Equal(6.0, material.Elevation);
        Assert.Equal(new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))), material.Shape);
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(MaterialFinder()));
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.Add)));
        Assert.Equal(colorScheme.OnPrimaryContainer, GetIconColor(tester));

        AssertOverlay(
            tester,
            pressed: colorScheme.OnPrimaryContainer.WithValues(alpha: 0.1),
            hovered: colorScheme.OnPrimaryContainer.WithValues(alpha: 0.08),
            focused: colorScheme.OnPrimaryContainer.WithValues(alpha: 0.1));
        Assert.Null(GetInkWell(tester).OverlayColor!.Resolve(new HashSet<WidgetState>()));
    }

    [Fact(DisplayName = "Sizes, shapes, and icon sizes")]
    public void SizesShapesAndIconSizes()
    {
        using FrameworkDartTester tester = CreateTester();

        void ExpectFab(Widget fab, Size size, double radius, double iconSize)
        {
            PumpFab(tester, fab);
            Finds.Nothing(Find.ByType<RawMaterialButton>());
            Assert.Equal(size, tester.GetSize(MaterialFinder()));
            Assert.Equal(
                new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(radius))),
                GetMaterial(tester).Shape);
            Assert.Equal(new Size(iconSize, iconSize), tester.GetSize(Find.ByIcon(Icons.Add)));
        }

        ExpectFab(
            FloatingActionButton.Small(onPressed: () => { }, child: new Icon(Icons.Add)),
            size: new Size(40.0, 40.0),
            radius: 12.0,
            iconSize: 24.0);
        ExpectFab(
            new FloatingActionButton(mini: true, onPressed: () => { }, child: new Icon(Icons.Add)),
            size: new Size(40.0, 40.0),
            radius: 12.0,
            iconSize: 24.0);
        ExpectFab(
            new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)),
            size: new Size(56.0, 56.0),
            radius: 16.0,
            iconSize: 24.0);
        ExpectFab(
            FloatingActionButton.Large(onPressed: () => { }, child: new Icon(Icons.Add)),
            size: new Size(96.0, 96.0),
            radius: 28.0,
            iconSize: 36.0);
    }

    [Fact(DisplayName = "The small floating action button has a padded tap target")]
    public void TheSmallFloatingActionButtonHasAPaddedTapTarget()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        PumpFab(tester, FloatingActionButton.Small(key: key, onPressed: () => { }));
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(Find.ByKey(key)));
        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(MaterialFinder()));

        PumpFab(tester, FloatingActionButton.Small(
            key: key,
            onPressed: () => { },
            materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap));
        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByKey(key)));
        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(MaterialFinder()));
    }

    [Theory(DisplayName = "Extended floating action button defaults")]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void ExtendedFloatingActionButtonDefaults(TextDirection textDirection)
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme,
            home: new Directionality(
                textDirection: textDirection,
                child: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add, key: iconKey),
                    label: new Text("Extended", key: labelKey))))));

        Finds.Nothing(Find.ByType<RawMaterialButton>());
        ThemeData theme = Theme.Of(tester.Element(Find.ByType<FloatingActionButton>()));
        Rect materialRect = tester.GetRect(MaterialFinder());
        Assert.Equal(56.0, materialRect.Height);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            GetMaterial(tester).Shape);
        Assert.Equal(
            theme.TextTheme.TitleMedium!.CopyWith(color: theme.ColorScheme.OnPrimaryContainer),
            GetMaterial(tester).TextStyle);
        Rect iconRect = tester.GetRect(Find.ByKey(iconKey));
        Rect labelRect = tester.GetRect(Find.ByKey(labelKey));
        Assert.Equal(new Size(24.0, 24.0), iconRect.Size);
        if (textDirection == TextDirection.Ltr)
        {
            Near(16.0, iconRect.Left - materialRect.Left);
            Near(8.0, labelRect.Left - iconRect.Right);
            Near(16.0, materialRect.Right - labelRect.Right);
        }
        else
        {
            Near(16.0, materialRect.Right - iconRect.Right);
            Near(8.0, iconRect.Left - labelRect.Right);
            Near(16.0, labelRect.Left - materialRect.Left);
        }
    }

    [Fact(DisplayName =
        "Extended floating action button extendedIconLabelSpacing, extendedPadding, and extendedTextStyle take "
        + "priority over the theme")]
    public void ExtendedFloatingActionButtonPropertiesTakePriorityOverTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        const double iconLabelSpacing = 33.0;
        var textStyle = new TextStyle(LetterSpacing: 2.0);

        PumpFab(
            tester,
            FloatingActionButton.Extended(
                onPressed: () => { },
                icon: new Icon(Icons.Add, key: iconKey),
                label: new Text("Extended", key: labelKey),
                extendedIconLabelSpacing: iconLabelSpacing,
                extendedPadding: EdgeInsetsDirectional.Only(start: 5.0, end: 6.0),
                extendedTextStyle: textStyle),
            theme: WithFabTheme(M3EFabTheme.CopyWith(
                extendedIconLabelSpacing: 25.0,
                extendedPadding: EdgeInsetsDirectional.Only(start: 7.0, end: 8.0),
                extendedTextStyle: new TextStyle(LetterSpacing: 3.0))));

        Rect materialRect = tester.GetRect(MaterialFinder());
        Rect iconRect = tester.GetRect(Find.ByKey(iconKey));
        Rect labelRect = tester.GetRect(Find.ByKey(labelKey));
        Near(iconLabelSpacing, labelRect.Left - iconRect.Right);
        Near(5.0, iconRect.Left - materialRect.Left);
        Near(6.0, materialRect.Right - labelRect.Right);
        ThemeData theme = Theme.Of(tester.Element(Find.ByType<FloatingActionButton>()));
        Assert.Equal(
            textStyle.CopyWith(color: theme.ColorScheme.OnPrimaryContainer),
            GetMaterial(tester).TextStyle);
    }

    [Fact(DisplayName = "Extended floating action button does not overflow when narrower than its label")]
    public void ExtendedFloatingActionButtonDoesNotOverflowWhenNarrowerThanItsLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme,
            home: new Scaffold(floatingActionButton: new SizedBox(
                width: 60.0,
                child: FloatingActionButton.Extended(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add),
                    label: new Text("A label that is much wider than the button"))))));

        Assert.Null(tester.TakeException());
        Assert.Equal(60.0, tester.GetSize(MaterialFinder()).Width);
    }

    [Fact(DisplayName = "Extended floating action button does not crash at zero area")]
    public void ExtendedFloatingActionButtonDoesNotCrashAtZeroArea()
    {
        // Flutter's _RenderChildOverflowBox inherits a dry baseline that ignores its own alignment, so Dart reports the
        // same errors when debugCheckIntrinsicSizes is on. The upstream suite runs with it off.
        RenderingDebug.CheckIntrinsicSizes = false;
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme,
            home: new Scaffold(floatingActionButton: new Center(child: SizedBox.Shrink(
                child: FloatingActionButton.Extended(
                    onPressed: () => { },
                    icon: new Icon(Icons.Add),
                    label: new Text("Extended")))))));

        Assert.Null(tester.TakeException());
        Assert.Equal(new Size(0.0, 0.0), tester.GetSize(Find.ByType<FloatingActionButton>()));
    }

    [Fact(DisplayName = "Hero transition between extended floating action buttons of different widths")]
    public void HeroTransitionBetweenExtendedFloatingActionButtonsOfDifferentWidths()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: M3ETheme,
            home: new Builder(context => new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                onPressed: () => Navigator.Of(context).Push(new MaterialPageRoute<object?>(builder: _ =>
                    new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                        onPressed: () => { },
                        icon: new Icon(Icons.Add),
                        label: new Text("A much longer extended label"))))),
                label: new Text("Short"))))));

        tester.Tap(Find.Text("Short"));
        tester.Pump();
        for (int i = 0; i < 10; i++)
        {
            tester.Pump(Ms(30));
            Assert.Null(tester.TakeException());
        }

        tester.PumpAndSettle();
        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.Text("A much longer extended label"));
    }

    [Fact(DisplayName = "Extended floating action button without isExtended shows only the icon")]
    public void ExtendedFloatingActionButtonWithoutIsExtendedShowsOnlyTheIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(tester, FloatingActionButton.Extended(
            onPressed: () => { },
            isExtended: false,
            icon: new Icon(Icons.Add),
            label: new Text("Extended")));

        Finds.Nothing(Find.Text("Extended"));
        Finds.OneWidget(Find.ByIcon(Icons.Add));
        // The symmetric 16.0 padding around the 24.0 icon makes it a 56x56 square.
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(MaterialFinder()));
    }

    [Fact(DisplayName = "The state layer follows foregroundColor")]
    public void TheStateLayerFollowsForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFF00FF00);
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => { },
            foregroundColor: foregroundColor,
            child: new Icon(Icons.Add)));

        AssertOverlay(
            tester,
            pressed: foregroundColor.WithValues(alpha: 0.1),
            hovered: foregroundColor.WithValues(alpha: 0.08),
            focused: foregroundColor.WithValues(alpha: 0.1));
        Assert.Equal(foregroundColor, GetIconColor(tester));
    }

    [Fact(DisplayName = "Explicit state layer colors take priority over foregroundColor")]
    public void ExplicitStateLayerColorsTakePriorityOverForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var splashColor = new Color(0xFF000001);
        var hoverColor = new Color(0xFF000002);
        var focusColor = new Color(0xFF000003);
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => { },
            foregroundColor: new Color(0xFF00FF00),
            splashColor: splashColor,
            hoverColor: hoverColor,
            focusColor: focusColor,
            child: new Icon(Icons.Add)));

        AssertOverlay(tester, pressed: splashColor, hovered: hoverColor, focused: focusColor);
    }

    [Theory(DisplayName = "WidgetStateProperty foregroundColor and shape resolve per state")]
    [InlineData("From the widget")]
    [InlineData("From the theme")]
    [InlineData("In Material 3")]
    public void WidgetStatePropertyForegroundColorAndShapeResolvePerState(string source)
    {
        using FrameworkDartTester tester = CreateTester();
        bool fromTheme = source == "From the theme";
        PumpFab(
            tester,
            new FloatingActionButton(
                onPressed: () => { },
                foregroundColor: fromTheme ? null : StateColor,
                shape: fromTheme ? null : StateShape,
                child: new Icon(Icons.Add)),
            theme: source switch
            {
                "From the theme" => WithFabTheme(M3EFabTheme.CopyWith(
                    foregroundColor: StateColor,
                    shape: StateShape)),
                "In Material 3" => new ThemeData(),
                _ => M3ETheme,
            });

        Assert.Equal(DefaultColor, GetIconColor(tester));
        Assert.Equal(DefaultShape, GetMaterial(tester).Shape);

        TestGesture gesture = HoverFab(tester);
        Assert.Equal(HoveredColor, GetIconColor(tester));
        Assert.Equal(HoveredShape, GetMaterial(tester).Shape);

        gesture.Down(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.PumpAndSettle();
        Assert.Equal(PressedColor, GetIconColor(tester));
        Assert.Equal(PressedShape, GetMaterial(tester).Shape);
        gesture.Up();
    }

    [Fact(DisplayName = "The default state layer follows the foregroundColor of each state")]
    public void TheDefaultStateLayerFollowsTheForegroundColorOfEachState()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => { },
            foregroundColor: StateColor,
            child: new Icon(Icons.Add)));

        AssertOverlay(
            tester,
            pressed: PressedColor.WithValues(alpha: 0.1),
            hovered: HoveredColor.WithValues(alpha: 0.08),
            focused: DefaultColor.WithValues(alpha: 0.1));
    }

    [Fact(DisplayName = "Material 3 state layer does not follow foregroundColor")]
    public void Material3StateLayerDoesNotFollowForegroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        PumpFab(
            tester,
            new FloatingActionButton(
                onPressed: () => { },
                foregroundColor: new Color(0xFF00FF00),
                child: new Icon(Icons.Add)),
            theme: new ThemeData(colorScheme: colorScheme));

        Assert.Equal(
            colorScheme.OnPrimaryContainer.WithOpacity(0.1),
            tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>()).SplashColor);
    }

    [Theory(DisplayName = "Elevation for each state; widget elevations map to each state")]
    [InlineData(null, null, null, null, 6.0, 8.0, 6.0, 6.0)]
    [InlineData(1.0, 2.0, 3.0, 4.0, 1.0, 2.0, 3.0, 4.0)]
    public void ElevationForEachState(
        double? elevation,
        double? hoverElevation,
        double? highlightElevation,
        double? focusElevation,
        double expected,
        double expectedHovered,
        double expectedPressed,
        double expectedFocused)
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(focusNode.Dispose);
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => { },
            focusNode: focusNode,
            elevation: elevation,
            hoverElevation: hoverElevation,
            highlightElevation: highlightElevation,
            focusElevation: focusElevation,
            child: new Icon(Icons.Add)));
        Assert.Equal(expected, GetMaterial(tester).Elevation);

        TestGesture gesture = HoverFab(tester);
        Assert.Equal(expectedHovered, GetMaterial(tester).Elevation);

        gesture.Down(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.Pump();
        Assert.Equal(expectedPressed, GetMaterial(tester).Elevation);
        gesture.Up();
        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(expectedFocused, GetMaterial(tester).Elevation);
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.Automatic;
    }

    [Fact(DisplayName = "A disabled floating action button uses elevation when disabledElevation is null")]
    public void ADisabledFloatingActionButtonUsesElevationWhenDisabledElevationIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(tester, new FloatingActionButton(onPressed: null));
        Assert.Equal(6.0, GetMaterial(tester).Elevation);

        PumpFab(tester, new FloatingActionButton(onPressed: null, elevation: 3.0));
        Assert.Equal(3.0, GetMaterial(tester).Elevation);

        PumpFab(tester, new FloatingActionButton(onPressed: null, elevation: 3.0, disabledElevation: 1.0));
        Assert.Equal(1.0, GetMaterial(tester).Elevation);
    }

    [Fact(DisplayName = "A disabledElevation from the theme takes precedence over the widget elevation")]
    public void ADisabledElevationFromTheThemeTakesPrecedenceOverTheWidgetElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (ThemeData baseTheme in new[] { new ThemeData(), M3ETheme })
        {
            PumpFab(
                tester,
                new FloatingActionButton(onPressed: null, elevation: 3.0),
                theme: baseTheme with
                {
                    FloatingActionButtonTheme = baseTheme.FloatingActionButtonTheme.CopyWith(disabledElevation: 1.0),
                });
            Assert.Equal(1.0, GetMaterial(tester).Elevation);
        }
    }

    [Fact(DisplayName =
        "A disabled floating action button uses the theme elevation when no disabledElevation is set")]
    public void ADisabledFloatingActionButtonUsesTheThemeElevationWhenNoDisabledElevationIsSet()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(
            tester,
            new FloatingActionButton(onPressed: null),
            theme: WithFabTheme(M3EFabTheme.CopyWith(elevation: 4.0)));
        Assert.Equal(4.0, GetMaterial(tester).Elevation);
    }

    [DebugOnlyFact(DisplayName = "A shape that is not an OutlinedBorder asserts")]
    public void AShapeThatIsNotAnOutlinedBorderAsserts()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(tester, new FloatingActionButton(onPressed: () => { }, shape: Border.All()));
        Assert.IsType<AssertionError>(tester.TakeException());
    }

    [Fact(DisplayName = "Compact visual density does not change the size")]
    public void CompactVisualDensityDoesNotChangeTheSize()
    {
        using FrameworkDartTester tester = CreateTester();
        PumpFab(
            tester,
            new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.Add)),
            theme: M3ETheme with { VisualDensity = VisualDensity.Compact });
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(MaterialFinder()));
    }

    [Fact(DisplayName = "Tooltip, Hero, and semantics are kept")]
    public void TooltipHeroAndSemanticsAreKept()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => { },
            tooltip: "Add tooltip",
            heroTag: "fab",
            child: new Icon(Icons.Add, semanticLabel: "Add")));

        Finds.OneWidget(Find.ByType<Tooltip>());
        Assert.Equal("fab", tester.Widget<Hero>(Find.ByType<Hero>()).Tag);
        semantics.ExpectIncludesNodeWith(
            label: "Add",
            flags: SemanticsFlags.HasEnabledState
                   | SemanticsFlags.IsButton
                   | SemanticsFlags.IsEnabled
                   | SemanticsFlags.IsFocusable,
            actions: SemanticsActions.Tap | SemanticsActions.Focus);
        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "Widget properties are used")]
    public void WidgetPropertiesAreUsed()
    {
        using FrameworkDartTester tester = CreateTester();
        bool pressed = false;
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => pressed = true,
            backgroundColor: new Color(0xFF000001),
            shape: new StadiumBorder(),
            mouseCursor: SystemMouseCursors.Text,
            clipBehavior: Clip.AntiAlias,
            child: new Icon(Icons.Add)));

        Assert.Equal(new Color(0xFF000001), GetMaterial(tester).Color);
        Assert.Equal(new StadiumBorder(), GetMaterial(tester).Shape);
        Assert.Equal(Clip.AntiAlias, GetMaterial(tester).ClipBehavior);
        tester.Tap(Find.ByType<FloatingActionButton>());
        Assert.True(pressed);

        TestGesture gesture = HoverFab(tester);
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));
    }

    [DebugOnlyFact(DisplayName = "A WidgetStateMouseCursor resolves for each state")]
    public void AWidgetStateMouseCursorResolvesForEachState()
    {
        using FrameworkDartTester tester = CreateTester();
        WidgetStateMouseCursor mouseCursor = WidgetStateMouseCursor.ResolveWith(states =>
            states.Contains(WidgetState.Disabled) ? SystemMouseCursors.Forbidden : SystemMouseCursors.Text);
        PumpFab(tester, new FloatingActionButton(
            onPressed: () => { },
            mouseCursor: mouseCursor,
            child: new Icon(Icons.Add)));

        TestGesture gesture = HoverFab(tester);
        Assert.Equal(SystemMouseCursors.Text, ActiveCursor(gesture));

        PumpFab(tester, new FloatingActionButton(
            onPressed: null,
            mouseCursor: mouseCursor,
            child: new Icon(Icons.Add)));
        tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Forbidden, ActiveCursor(gesture));
    }

    private static ThemeData WithFabTheme(FloatingActionButtonThemeData fabTheme) =>
        M3ETheme with { FloatingActionButtonTheme = fabTheme };

    private static void PumpFab(FrameworkDartTester tester, Widget fab, ThemeData? theme = null)
    {
        tester.PumpWidget(new MaterialApp(
            theme: theme ?? M3ETheme,
            home: new Scaffold(floatingActionButton: fab)));
        // Let the button's implicit animations, such as the icon size, settle.
        tester.PumpAndSettle();
    }

    private static TestGesture HoverFab(FrameworkDartTester tester)
    {
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.PumpAndSettle();
        return gesture;
    }

    private static void AssertOverlay(FrameworkDartTester tester, Color pressed, Color hovered, Color focused)
    {
        IWidgetStateProperty<Color?> overlayColor = GetInkWell(tester).OverlayColor!;
        Assert.Equal(pressed, overlayColor.Resolve(new HashSet<WidgetState> { WidgetState.Pressed }));
        Assert.Equal(hovered, overlayColor.Resolve(new HashSet<WidgetState> { WidgetState.Hovered }));
        Assert.Equal(focused, overlayColor.Resolve(new HashSet<WidgetState> { WidgetState.Focused }));
    }

    private static Finder MaterialFinder() => Find.Descendant(
        of: Find.ByType<FloatingActionButton>(),
        matching: Find.ByType<MaterialWidget>());

    private static MaterialWidget GetMaterial(FrameworkDartTester tester) =>
        tester.Widget<MaterialWidget>(MaterialFinder());

    private static InkWell GetInkWell(FrameworkDartTester tester) => tester.Widget<InkWell>(Find.Descendant(
        of: Find.ByType<FloatingActionButton>(),
        matching: Find.ByType<InkWell>()));

    private static Color? GetIconColor(FrameworkDartTester tester) => tester
        .Widget<RichText>(Find.Descendant(of: Find.ByIcon(Icons.Add), matching: Find.ByType<RichText>()))
        .Text.Style!.Color;
}
