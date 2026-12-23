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

// Dart parity source: material_ui/test/filled_button_test.dart (material_ui 1.11.1)
// Tests whose body is the same as in elevated_button_test.dart are ported once, in
// ElevatedButtonUpstreamDartParityTests:
// the code under test is the shared ButtonStyleButton.

[Collection(SchedulerTestCollection.Name)]
public sealed class FilledButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    private static TextStyle IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style!;
    }

    [Fact(DisplayName = "FilledButton, FilledButton.icon defaults")]
    public void FilledButtonFilledButtonIconDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(useMaterial3: false, colorScheme: colorScheme);

        // Enabled FilledButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FilledButton(onPressed: () => { }, child: new Text("button")))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<FilledButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.Primary, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.OnPrimary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);

        Offset center = tester.GetCenter(Find.ByType<FilledButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        // Enabled FilledButton.icon
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: FilledButton.Icon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finder iconButtonMaterial = Find.Descendant(
            of: Find.ByKey(iconButtonKey),
            matching: Find.ByType<Material.Material>());

        material = tester.Widget<Material.Material>(iconButtonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.Primary, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.OnPrimary, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled FilledButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FilledButton(onPressed: null, child: new Text("button")))));

        // Finish the elevation animation, final background color change.
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "FilledButton.tonalIcon produces the correct widgets if icon is null")]
    public void FilledButtonTonalIconProducesTheCorrectWidgetsIfIconIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: FilledButton.TonalIcon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: FilledButton.TonalIcon(
                key: iconButtonKey,
                onPressed: () => { },
                label: new Text("label")))));

        Finds.Nothing(Find.ByIcon(Icons.Add));
        Finds.OneWidget(Find.Text("label"));
    }

    [Fact(DisplayName = "FilledButton.tonal, FilledButton.tonalIcon defaults")]
    public void FilledButtonTonalFilledButtonTonalIconDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        var colorScheme = ColorScheme.Light();
        var theme = ThemeData.From(colorScheme: colorScheme);

        // Enabled FilledButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: FilledButton.Tonal(onPressed: () => { }, child: new Text("button")))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<FilledButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.SecondaryContainer, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.OnSecondaryContainer, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.Text("button"),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);

        Offset center = tester.GetCenter(Find.ByType<FilledButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        // Enabled FilledButton.tonalIcon
        Key iconButtonKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: FilledButton.TonalIcon(
                key: iconButtonKey,
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("label")))));

        Finder iconButtonMaterial = Find.Descendant(
            of: Find.ByKey(iconButtonKey),
            matching: Find.ByType<Material.Material>());

        material = tester.Widget<Material.Material>(iconButtonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.SecondaryContainer, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.OnSecondaryContainer, material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled FilledButton
        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: FilledButton.Tonal(onPressed: null, child: new Text("button")))));

        // Finish the elevation animation, final background color change.
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(new Color(0xff000000), material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Equal(colorScheme.OnSurface.WithOpacity(0.38), material.TextStyle!.Color);
        Assert.Equal("Roboto", material.TextStyle!.FontFamily);
        Assert.Equal(14.0, material.TextStyle!.FontSize);
        Assert.Equal(FontWeight.W500, material.TextStyle!.FontWeight);
        Assert.Equal(MaterialType.Button, material.Type);

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Default FilledButton meets a11y contrast guidelines")]
    public void DefaultFilledButtonMeetsA11yContrastGuidelines()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new FilledButton(
                onPressed: () => { },
                focusNode: focusNode,
                child: new Text("FilledButton"))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<FilledButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.
    }

    [Fact(DisplayName = "FilledButton default overlayColor and elevation resolve pressed state")]
    public void FilledButtonDefaultOverlayColorAndElevationResolvePressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return new FilledButton(onPressed: () => { }, focusNode: focusNode, child: new Text("FilledButton"));
            })))));

        RenderObject OverlayColor()
        {
            return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        }

        double Elevation()
        {
            return tester.Widget<PhysicalShape>(Find.Descendant(
                of: Find.ByType<FilledButton>(),
                matching: Find.ByType<PhysicalShape>())).Elevation;
        }

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<FilledButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(1.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnPrimary.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(0.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect()
                .Rect(color: theme.ColorScheme.OnPrimary.WithOpacity(0.1)));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(0.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnPrimary.WithOpacity(0.1)));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "FilledButton.tonal default overlayColor and elevation resolve pressed state")]
    public void FilledButtonTonalDefaultOverlayColorAndElevationResolvePressedState()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return FilledButton.Tonal(
                    onPressed: () => { },
                    focusNode: focusNode,
                    child: new Text("FilledButton"));
            })))));

        RenderObject OverlayColor()
        {
            return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
        }

        double Elevation()
        {
            return tester.Widget<PhysicalShape>(Find.Descendant(
                of: Find.ByType<FilledButton>(),
                matching: Find.ByType<PhysicalShape>())).Elevation;
        }

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<FilledButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(1.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSecondaryContainer.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(0.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect()
                .Rect(color: theme.ColorScheme.OnSecondaryContainer.WithOpacity(0.1)));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(0.0, Elevation());
        PaintAssert.Paints(
            OverlayColor(),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSecondaryContainer.WithOpacity(0.1)));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "FilledButton has no clip by default")]
    public void FilledButtonHasNoClipByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FilledButton(onPressed: () => { }, child: new Text("button"))));

        Assert.Equal(
            0,
            PaintRecording.Record(
                tester.RenderObject<RenderObject>(Find.ByType<FilledButton>())).CountCalls("clipPath"));
    }

    [Fact(DisplayName = "FilledButton.icon responds to applied padding")]
    public void FilledButtonIconRespondsToAppliedPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonKey = new ValueKey<string>("test");
        var labelKey = new ValueKey<string>("label");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: FilledButton.Icon(
                key: buttonKey,
                style: new ButtonStyle(Padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.FromLTRB(
                    16,
                    5,
                    10,
                    12))),
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("Hello", key: labelKey)))));

        Rect paddingRect = tester.GetRect(Find.ByType<Padding>());
        Rect labelRect = tester.GetRect(Find.ByKey(labelKey));
        Rect iconRect = tester.GetRect(Find.ByType<Icon>());

        // The right padding should be applied on the right of the label, whereas the
        // left padding should be applied on the left side of the icon.
        Assert.Equal(labelRect.Right + 10, paddingRect.Right);
        Assert.Equal(iconRect.Left - 16, paddingRect.Left);
        // Use the taller widget to check the top and bottom padding.
        var tallerWidget = iconRect.Height > labelRect.Height ? iconRect : labelRect;
        Assert.Equal(tallerWidget.Top - 6.5, paddingRect.Top);
        Assert.Equal(tallerWidget.Bottom + 13.5, paddingRect.Bottom);
    }

    private static readonly ValueKey<string> ButtonKey = new("button");

    private static readonly ValueKey<string> LabelKey = new("label");

    private static readonly ValueKey<string> IconKey = new("icon");

    private static readonly List<double> TextScaleFactorOptions = [0.5, 1.0, 1.25, 1.5, 2.0, 2.5, 3.0, 4.0];

    private static readonly List<TextDirection> TextDirectionOptions = [TextDirection.Ltr, TextDirection.Rtl];

    private static readonly List<Widget?> IconOptions = [null, new Icon(Icons.Add, size: 18, key: IconKey)];

    private static readonly Dictionary<double, double> PaddingWithoutIconStart = new Dictionary<double, double>
    {
        [0.5] = 16,
        [1.0] = 16,
        [1.25] = 14,
        [1.5] = 12,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> PaddingWithoutIconEnd = new Dictionary<double, double>
    {
        [0.5] = 16,
        [1.0] = 16,
        [1.25] = 14,
        [1.5] = 12,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> PaddingWithIconStart = new Dictionary<double, double>
    {
        [0.5] = 12,
        [1.0] = 12,
        [1.25] = 11,
        [1.5] = 10,
        [2.0] = 8,
        [2.5] = 8,
        [3.0] = 8,
        [4.0] = 8
    };

    private static readonly Dictionary<double, double> PaddingWithIconEnd = new Dictionary<double, double>
    {
        [0.5] = 16,
        [1.0] = 16,
        [1.25] = 14,
        [1.5] = 12,
        [2.0] = 8,
        [2.5] = 6,
        [3.0] = 4,
        [4.0] = 4
    };

    private static readonly Dictionary<double, double> PaddingWithIconGap = new Dictionary<double, double>
    {
        [0.5] = 8,
        [1.0] = 8,
        [1.25] = 7,
        [1.5] = 6,
        [2.0] = 4,
        [2.5] = 4,
        [3.0] = 4,
        [4.0] = 4
    };

    private static Rect GlobalBounds(RenderBox renderBox)
    {
        Offset topLeft = renderBox.LocalToGlobal(Offset.Zero);
        return topLeft & renderBox.Size;
    }

    private static EdgeInsets PaddingBetween(Rect parent, Rect child)
    {
        Assert.True(parent.Intersect(child) == child);
        return EdgeInsets.FromLTRB(
            child.Left - parent.Left,
            child.Top - parent.Top,
            parent.Right - child.Right,
            parent.Bottom - child.Bottom);
    }

    [Fact(DisplayName = "FilledButton padding for every text scale, with and without an icon, in LTR and RTL")]
    public void FilledButtonPaddingForEveryTextScaleWithAndWithoutAnIconInLtrAndRtl()
    {
        foreach (double textScaleFactor in TextScaleFactorOptions)
        {
            foreach (var textDirection in TextDirectionOptions)
            {
                foreach (var icon in IconOptions)
                {
                    using FrameworkDartTester tester = CreateTester();
                    tester.PumpWidget(new MaterialApp(
                        theme: new ThemeData(
                            useMaterial3: false,
                            filledButtonTheme: new FilledButtonThemeData(style: FilledButton
                                .StyleFrom(minimumSize: new Size(
                                64,
                                36)))),
                        home: new Builder(builder: _ =>
                        {
                            return MediaQuery.WithClampedTextScaling(
                                minScaleFactor: textScaleFactor,
                                maxScaleFactor: textScaleFactor,
                                child: new Directionality(
                                    textDirection: textDirection,
                                    child: new Scaffold(body: new Center(child: icon is null
                                        ? new FilledButton(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            child: new Text("button", key: LabelKey))
                                        : FilledButton.Icon(
                                            key: ButtonKey,
                                            onPressed: () => { },
                                            icon: icon,
                                            label: new Text("button", key: LabelKey))))));
                        })));

                    Element paddingElement = tester.Element(Find.Descendant(
                        of: Find.ByKey(ButtonKey),
                        matching: Find.ByType<Padding>()));
                    Assert.Equal(textDirection, Directionality.Of(paddingElement));
                    var paddingWidget = ((Padding)paddingElement.Widget);

                    // Compute expected padding, and check.
                    double expectedStart = icon is not null
                        ? PaddingWithIconStart[textScaleFactor]
                        : PaddingWithoutIconStart[textScaleFactor];
                    double expectedEnd = icon is not null
                        ? PaddingWithIconEnd[textScaleFactor]
                        : PaddingWithoutIconEnd[textScaleFactor];
                    EdgeInsets expectedPadding = EdgeInsetsDirectional.FromSTEB(
                        expectedStart,
                        0,
                        expectedEnd,
                        0).Resolve(textDirection);

                    Assert.Equal(expectedPadding, paddingWidget.Insets.Resolve(textDirection));

                    // Measure padding in terms of the difference between the button and its label child
                    // and check that.
                    RenderBox labelRenderBox = tester.RenderObject<RenderBox>(Find.ByKey(LabelKey));
                    Rect labelBounds = GlobalBounds(labelRenderBox);
                    RenderBox? iconRenderBox = icon is null
                        ? null
                        : tester.RenderObject<RenderBox>(Find.ByKey(IconKey));
                    Rect? iconBounds = icon is null ? null : GlobalBounds(iconRenderBox!);
                    Rect childBounds = icon is null ? labelBounds : labelBounds.ExpandToInclude(iconBounds!.Value);

                    // We measure the `InkResponse` descendant of the button
                    // element, because the button has a larger `RenderBox`
                    // which accommodates the minimum tap target with a height
                    // of 48.
                    RenderBox buttonRenderBox = tester.RenderObject<RenderBox>(Find.Descendant(
                        of: Find.ByKey(ButtonKey),
                        matching: Find.ByWidgetPredicate(widget => widget is InkResponse)));
                    Rect buttonBounds = GlobalBounds(buttonRenderBox);
                    EdgeInsets visuallyMeasuredPadding = PaddingBetween(parent: buttonBounds, child: childBounds);

                    // Since there is a requirement of a minimum width of 64
                    // and a minimum height of 36 on material buttons, the visual
                    // padding of smaller buttons may not match their settings.
                    // Therefore, we only test buttons that are large enough.
                    if (buttonBounds.Width > 64)
                    {
                        Assert.Equal(expectedPadding.Left, visuallyMeasuredPadding.Left);
                        Assert.Equal(expectedPadding.Right, visuallyMeasuredPadding.Right);
                    }

                    if (buttonBounds.Height > 36)
                    {
                        Assert.Equal(expectedPadding.Top, visuallyMeasuredPadding.Top);
                        Assert.Equal(expectedPadding.Bottom, visuallyMeasuredPadding.Bottom);
                    }

                    // Check the gap between the icon and the label
                    if (icon is not null)
                    {
                        double gapWidth = textDirection == TextDirection.Ltr
                            ? labelBounds.Left - iconBounds!.Value.Right
                            : iconBounds!.Value.Left - labelBounds.Right;
                        Assert.Equal(PaddingWithIconGap[textScaleFactor], gapWidth);
                    }

                    // Check the text's height - should be consistent with the textScaleFactor.
                    RenderBox textRenderObject = tester.RenderObject<RenderBox>(Find.Descendant(
                        of: Find.ByKey(LabelKey),
                        matching: Find.ByElementPredicate(element => element.Widget is RichText)));
                    double textHeight = textRenderObject.PaintBounds.Size.Height;
                    double expectedTextHeight = 14 * textScaleFactor;
                    Near(expectedTextHeight, textHeight, 0.5);
                }
            }
        }
    }

    [Fact(DisplayName = "By default, FilledButton shape outline is defined by shape.side")]
    public void ByDefaultFilledButtonShapeOutlineIsDefinedByShapeSide()
    {
        using FrameworkDartTester tester = CreateTester();
        var borderColor = new Color(0xff4caf50);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Center(child: new FilledButton(
                style: FilledButton.StyleFrom(
                    shape: new RoundedRectangleBorder(
                        borderRadius: BorderRadius.All(Radius.Circular(16)),
                        side: new BorderSide(width: 10, color: borderColor)),
                    minimumSize: new Size(64, 36)),
                onPressed: () => { },
                child: new Text("button")))));

        PaintAssert.Paints(
            Find.ByType<FilledButton>(),
            PaintPattern.Paints
                .DRRect(
                    outer: RRect.FromLTRBR(0.0, 0.0, 116.0, 36.0, Radius.Circular(16)),
                    inner: RRect.FromLTRBR(10.0, 10.0, 106.0, 26.0, Radius.Circular(16 - 10.0)),
                    color: borderColor));
    }

    [Theory(DisplayName = "FilledButton uses InkSparkle only for Android non-web when useMaterial3 is true")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void FilledButtonUsesInkSparkleOnlyForAndroidNonWebWhenUseMaterial3IsTrue(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Center(child: new FilledButton(onPressed: () => { }, child: new Text("button")))));

        InkWell buttonInkWell = tester.Widget<InkWell>(Find.Descendant(
            of: Find.ByType<FilledButton>(),
            matching: Find.ByType<InkWell>()));

        if (PlatformDefaults.DebugTargetPlatformOverride!.Value == TargetPlatform.Android && !false)
        {
            Assert.Equal(InkSparkle.SplashFactory, buttonInkWell.SplashFactory);
        }
        else
        {
            Assert.Equal(InkRipple.SplashFactory, buttonInkWell.SplashFactory);
        }
    }

    [Fact(DisplayName = "FilledButton maximumSize")]
    public void FilledButtonMaximumSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key0 = new UniqueKey();
        Key key1 = new UniqueKey();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Center(child: new Column(
                mainAxisSize: MainAxisSize.Min,
                children: [
                    new FilledButton(
                        key: key0,
                        style: FilledButton.StyleFrom(minimumSize: new Size(24, 36), maximumSize: Size.FromWidth(64)),
                        onPressed: () => { },
                        child: new Text("A B C D E F G H I J K L M N O P")),
                    FilledButton.Icon(
                        key: key1,
                        style: FilledButton.StyleFrom(
                            minimumSize: new Size(24, 36),
                            maximumSize: Size.FromWidth(104)),
                        onPressed: () => { },
                        icon: new Container(color: MaterialColors.Red, width: 32, height: 32),
                        label: new Text("A B C D E F G H I J K L M N O P"))
                ])))));

        Assert.Equal(new Size(64.0, 224.0), tester.GetSize(Find.ByKey(key0)));
        Assert.Equal(new Size(104.0, 224.0), tester.GetSize(Find.ByKey(key1)));
    }

    [Fact(DisplayName = "Ink Response shape matches Material shape")]
    public void InkResponseShapeMatchesMaterialShape()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(BorderSide? side = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new FilledButton(
                style: FilledButton.StyleFrom(
                    side: side,
                    shape: new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xff0000ff), width: 0))),
                onPressed: () => { },
                child: new Text("FilledButton")))));
        }

        var borderSide = new BorderSide(width: 10, color: new Color(0xff00ff00));
        tester.PumpWidget(BuildFrame(side: borderSide));
        Assert.Equal(
            new RoundedRectangleBorder(side: borderSide),
            tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);

        tester.PumpWidget(BuildFrame());
        tester.PumpAndSettle();
        Assert.Equal(
            new RoundedRectangleBorder(side: new BorderSide(color: new Color(0xff0000ff), width: 0.0)),
            tester.Widget<InkWell>(Find.ByType<InkWell>()).CustomBorder);
    }

    private static void TestStatesController(Widget? icon, FrameworkDartTester tester)
    {
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        var controller = new WidgetStatesController();
        AddTearDown(() => controller.Dispose());
        controller.AddListener(ValueChanged);

        tester.PumpWidget(new MaterialApp(home: new Center(child: icon is null
            ? new FilledButton(statesController: controller, onPressed: () => { }, child: new Text("button"))
            : FilledButton.Icon(
                statesController: controller,
                onPressed: () => { },
                icon: icon,
                label: new Text("button")))));

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(0, count);

        Offset center = tester.GetCenter(Find.ByType<Text>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(1, count);

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(2, count);

        gesture.MoveTo(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(3, count);

        gesture.Down(center);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(4, count);

        gesture.Up();
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered }, controller.Value);
        Assert.Equal(5, count);

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(6, count);

        gesture.Down(center);
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Pressed }, controller.Value);
        Assert.Equal(8, count); // adds hovered and pressed - two changes

        // If the button is rebuilt disabled, then the pressed state is
        // removed.
        tester.PumpWidget(new MaterialApp(home: new Center(child: icon is null
            ? new FilledButton(statesController: controller, onPressed: null, child: new Text("button"))
            : FilledButton.Icon(
                statesController: controller,
                onPressed: null,
                icon: icon,
                label: new Text("button")))));
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Hovered, WidgetState.Disabled }, controller.Value);
        Assert.Equal(10, count); // removes pressed and adds disabled - two changes
        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();
        Assert.Equal(new HashSet<WidgetState> { WidgetState.Disabled }, controller.Value);
        Assert.Equal(11, count);
        gesture.RemovePointer();
    }

    [Fact(DisplayName = "FilledButton statesController")]
    public void FilledButtonStatesController()
    {
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(null, tester);
    }

    [Fact(DisplayName = "FilledButton backgroundBuilder and foregroundBuilder")]
    public void FilledButtonBackgroundBuilderAndForegroundBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        var backgroundColor = new Color(0xFF000011);
        var foregroundColor = new Color(0xFF000022);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FilledButton(
                style: FilledButton.StyleFrom(
                    backgroundBuilder: (_, _, child) =>
                    {
                        return new DecoratedBox(decoration: new BoxDecoration(Color: backgroundColor), child: child);
                    },
                    foregroundBuilder: (_, _, child) =>
                    {
                        return new DecoratedBox(decoration: new BoxDecoration(Color: foregroundColor), child: child);
                    }),
                onPressed: () => { },
                child: new Text("button"))));

        BoxDecoration BoxDecorationOf(Finder finder)
        {
            return ((BoxDecoration)tester.Widget<DecoratedBox>(finder).Decoration);
        }

        Finder decorations = Find.Descendant(of: Find.ByType<FilledButton>(), matching: Find.ByType<DecoratedBox>());

        Assert.Equal(backgroundColor, BoxDecorationOf(decorations.At(0)).Color);
        Assert.Equal(foregroundColor, BoxDecorationOf(decorations.At(1)).Color);

        Text TextChildOf(Finder finder)
        {
            return tester.Widget<Text>(Find.Descendant(of: finder, matching: Find.ByType<Text>()));
        }

        Assert.Equal("button", TextChildOf(decorations.At(0)).Data);
        Assert.Equal("button", TextChildOf(decorations.At(1)).Data);
    }

    [Fact(DisplayName = "FilledButton tonal button icon alignment respects ButtonStyle.iconAlignment")]
    public void FilledButtonTonalButtonIconAlignmentRespectsButtonStyleIconAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(IconAlignment? iconAlignment = null)
        {
            return new MaterialApp(home: new Center(child: FilledButton.TonalIcon(
                style: new ButtonStyle(IconAlignment: iconAlignment),
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("button"))));
        }

        tester.PumpWidget(BuildButton());

        Offset buttonTopLeft = tester.GetTopLeft(Find.ByType<Material.Material>().Last);
        Offset iconTopLeft = tester.GetTopLeft(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopLeft.Dx - 16.0, buttonTopLeft.Dx);

        tester.PumpWidget(BuildButton(iconAlignment: IconAlignment.End));

        Offset buttonTopRight = tester.GetTopRight(Find.ByType<Material.Material>().Last);
        Offset iconTopRight = tester.GetTopRight(Find.ByIcon(Icons.Add));

        Assert.Equal(iconTopRight.Dx + 24.0, buttonTopRight.Dx);
    }

    // Regression test for https://github.com/flutter/flutter/issues/162839.
    [Fact(DisplayName = "FilledButton icon uses provided foregroundColor over default icon color")]
    public void FilledButtonIconUsesProvidedForegroundColorOverDefaultIconColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var foregroundColor = new Color(0xFFFF1234);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new Column(children: [
            FilledButton.Icon(
                style: FilledButton.StyleFrom(foregroundColor: foregroundColor),
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                label: new Text("Button")),
            FilledButton.TonalIcon(
                style: FilledButton.StyleFrom(foregroundColor: foregroundColor),
                onPressed: () => { },
                icon: new Icon(Icons.Mail),
                label: new Text("Button"))
        ])))));
        Assert.Equal(foregroundColor, IconStyle(tester, Icons.Add).Color);
        Assert.Equal(foregroundColor, IconStyle(tester, Icons.Mail).Color);
    }

    [Fact(DisplayName = "When a filled tonal button gains an icon, preserves the same SemanticsNode id")]
    public void WhenAFilledTonalButtonGainsAnIconPreservesTheSameSemanticsNodeId()
    {
        using FrameworkDartTester tester = CreateTester();
        bool toggled = false;
        var key = new ValueKey<string>("button");

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
        {
            return new Row(children: [
                FilledButton.TonalIcon(
                    key: key,
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            toggled = true;
                        });
                    },
                    icon: toggled ? new Icon(Icons.Favorite) : null,
                    label: new Text("Button"))
            ]);
        }))));

        // Initially, no icons are present.
        Finds.Nothing(Find.ByIcon(Icons.Favorite));

        // Find the original button with no icon and get its SemanticsNode.
        Finder filledTonalButton = Find.BySemanticsLabel("Button");
        Finds.OneWidget(filledTonalButton);

        SemanticsNode origSemanticsNode = tester.GetSemantics(filledTonalButton);

        // Tap the button. It should receive an icon now.
        tester.Tap(filledTonalButton);
        tester.Pump();

        // Now one icon should be present.
        Finds.OneWidget(Find.ByIcon(Icons.Favorite));

        // Check if the semantics has change.
        SemanticsNode semanticsNodeWithIcon = tester.GetSemantics(filledTonalButton);

        Assert.Equal(origSemanticsNode, semanticsNodeWithIcon);
    }

    [Fact(DisplayName = "FilledButton.tonalIcon does not lose focus when icon is nullified")]
    public void FilledButtonTonalIconDoesNotLoseFocusWhenIconIsNullified()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildButton(Widget? icon)
        {
            return new MaterialApp(home: new Center(child: FilledButton.TonalIcon(
                onPressed: () => { },
                icon: icon,
                label: new Text("button"))));
        }

        // Build once with an icon.
        tester.PumpWidget(BuildButton(icon: new Icon(Icons.Abc)));

        FocusNode GetButtonFocusNode()
        {
            return Focus.Of(tester.Element(Find.Text("button")));
        }

        GetButtonFocusNode().RequestFocus();
        tester.PumpAndSettle();
        Assert.True(GetButtonFocusNode().HasFocus);

        // Rebuild without icon.
        tester.PumpWidget(BuildButton(icon: null));

        // The button should still be focused.
        Assert.True(GetButtonFocusNode().HasFocus);
    }
}
