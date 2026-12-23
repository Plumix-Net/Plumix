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

// Dart parity source: material_ui/test/icon_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class IconButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    private MockOnPressedFunction _mockOnPressedFunction = null!;

    private static readonly ColorScheme ColorScheme = ColorScheme.Light();

    private static readonly ThemeData Theme = ThemeData.From(colorScheme: ColorScheme);

    private void SetUp1()
    {
        _mockOnPressedFunction = new MockOnPressedFunction();
    }

    private static RenderObject GetOverlayColor(FrameworkDartTester tester)
    {
        return tester.AllRenderObjects.First(@object => @object is RenderInkFeatures);
    }

    private static Finder FindTooltipContainer(string tooltipText)
    {
        return Find.Ancestor(of: Find.Text(tooltipText), matching: Find.ByType<Container>());
    }

    [Fact(DisplayName = "test icon is findable by key")]
    public void TestIconIsFindableByKey()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("icon-button");
        tester.PumpWidget(Wrap(
            useMaterial3: true,
            child: new IconButton(key: key, onPressed: () => { }, icon: new Icon(Icons.Link))));

        Finds.OneWidget(Find.ByKey(key));
    }

    [Fact(DisplayName = "test default icon buttons are sized up to 48")]
    public void TestDefaultIconButtonsAreSizedUpTo48()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.Link))));

        RenderBox iconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(48.0, 48.0), iconButton.Size);

        tester.Tap(Find.ByType<IconButton>());
        Assert.Equal(1, _mockOnPressedFunction.Called);
    }

    [Fact(DisplayName = "test small icons are sized up to 48dp")]
    public void TestSmallIconsAreSizedUpTo48dp()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconButton(
                iconSize: 10.0,
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.Link))));

        RenderBox iconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(48.0, 48.0), iconButton.Size);
    }

    [Fact(DisplayName = "test icons can be small when total size is >48dp")]
    public void TestIconsCanBeSmallWhenTotalSizeIs48dp()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconButton(
                iconSize: 10.0,
                padding: EdgeInsets.All(30.0),
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.Link))));

        RenderBox iconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(70.0, 70.0), iconButton.Size);
    }

    [Fact(DisplayName = "when both iconSize and IconTheme.of(context).size are null, size falls back to 24.0")]
    public void WhenBothIconSizeAndIconThemeOfContextSizeAreNullSizeFallsBackTo240()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        var focusNode = new FocusNode(debugLabel: "Ink Focus");
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconTheme(
                data: new IconThemeData(),
                child: new IconButton(
                    focusNode: focusNode,
                    onPressed: _mockOnPressedFunction.Handler,
                    icon: new Icon(Icons.Link)))));

        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(new Size(24.0, 24.0), icon.Size);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "when null, iconSize is overridden by closest IconTheme")]
    public void WhenNullIconSizeIsOverriddenByClosestIconTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        RenderBox icon = null!;
        bool material3 = Theme.UseMaterial3;

        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconTheme(
                data: new IconThemeData(Size: 10),
                child: new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.Link)))));

        icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(new Size(10.0, 10.0), icon.Size);

        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new Theme(
                data: new ThemeData(useMaterial3: material3, iconTheme: new IconThemeData(Size: 10)),
                child: new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.Link)))));

        icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(new Size(10.0, 10.0), icon.Size);

        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new Theme(
                data: new ThemeData(useMaterial3: material3, iconTheme: new IconThemeData(Size: 20)),
                child: new IconTheme(
                    data: new IconThemeData(Size: 10),
                    child: new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.Link))))));

        icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(new Size(10.0, 10.0), icon.Size);

        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconTheme(
                data: new IconThemeData(Size: 20),
                child: new Theme(
                    data: new ThemeData(useMaterial3: material3, iconTheme: new IconThemeData(Size: 10)),
                    child: new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.Link))))));

        icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(new Size(10.0, 10.0), icon.Size);
    }

    [Fact(DisplayName = "when non-null, iconSize precedes IconTheme.of(context).size")]
    public void WhenNonNullIconSizePrecedesIconThemeOfContextSize()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconTheme(
                data: new IconThemeData(Size: 30.0),
                child: new IconButton(
                    iconSize: 10.0,
                    onPressed: _mockOnPressedFunction.Handler,
                    icon: new Icon(Icons.Link)))));

        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());
        Assert.Equal(new Size(10.0, 10.0), icon.Size);
    }

    [Fact(DisplayName = "Small icons with non-null constraints can be <48dp for M2, but =48dp for M3")]
    public void SmallIconsWithNonNullConstraintsCanBe48dpForM2But48dpForM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconButton(
                iconSize: 10.0,
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.Link),
                constraints: BoxConstraints.Unbounded)));

        RenderBox iconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());

        // By default IconButton has a padding of 8.0 on all sides, so both
        // width and height are 10.0 + 2 * 8.0 = 26.0
        // M3 IconButton is a subclass of ButtonStyleButton which has a minimum
        // Size(48.0, 48.0).
        Assert.Equal(material3 ? new Size(48.0, 48.0) : new Size(26.0, 26.0), iconButton.Size);
        Assert.Equal(new Size(10.0, 10.0), icon.Size);
    }

    [Fact(DisplayName = "Small icons with non-null constraints and custom padding can be <48dp")]
    public void SmallIconsWithNonNullConstraintsAndCustomPaddingCanBe48dp()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new IconButton(
                iconSize: 10.0,
                padding: EdgeInsets.All(3.0),
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.Link),
                constraints: BoxConstraints.Unbounded)));

        RenderBox iconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByType<Icon>());

        // This IconButton has a padding of 3.0 on all sides, so both
        // width and height are 10.0 + 2 * 3.0 = 16.0
        // M3 IconButton is a subclass of ButtonStyleButton which has a minimum
        // Size(48.0, 48.0).
        Assert.Equal(material3 ? new Size(48.0, 48.0) : new Size(16.0, 16.0), iconButton.Size);
        Assert.Equal(new Size(10.0, 10.0), icon.Size);
    }

    [Fact(DisplayName = "Small icons comply with VisualDensity requirements")]
    public void SmallIconsComplyWithVisualDensityRequirements()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        var themeDataM2 = new ThemeData(
            useMaterial3: material3,
            visualDensity: new VisualDensity(horizontal: 1, vertical: -1.0));
        var themeDataM3 = new ThemeData(
            useMaterial3: material3,
            iconButtonTheme: new IconButtonThemeData(style: IconButton.StyleFrom(visualDensity: new VisualDensity(
                horizontal: 1,
                vertical: -1.0))));
        tester.PumpWidget(Wrap(
            useMaterial3: material3,
            child: new Theme(
                data: material3 ? themeDataM3 : themeDataM2,
                child: new IconButton(
                    iconSize: 10.0,
                    onPressed: _mockOnPressedFunction.Handler,
                    icon: new Icon(Icons.Link),
                    constraints: new BoxConstraints(MinWidth: 32.0, MinHeight: 32.0)))));

        RenderBox iconButton = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());

        // VisualDensity(horizontal: 1, vertical: -1) increases the icon's
        // width by 4 pixels and decreases its height by 4 pixels, giving
        // final width 32.0 + 4.0 = 36.0 and
        // final height 32.0 - 4.0 = 28.0
        Assert.Equal(material3 ? new Size(52.0, 44.0) : new Size(36.0, 28.0), iconButton.Size);
    }

    [Fact(DisplayName = "test default icon buttons are constrained")]
    public void TestDefaultIconButtonsAreConstrained()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new IconButton(
                padding: EdgeInsets.Zero,
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.AcUnit),
                iconSize: 80.0)));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(80.0, 80.0), box.Size);
    }

    [Fact(DisplayName = "test default icon buttons can be stretched if specified")]
    public void TestDefaultIconButtonsCanBeStretchedIfSpecified()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new Row(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children: [
                    new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.AcUnit))
                ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(48.0, 600.0), box.Size);

        // Test for Material 3
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme),
            home: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Row(
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    children: [
                        new IconButton(onPressed: _mockOnPressedFunction.Handler, icon: new Icon(Icons.AcUnit))
                    ]))));

        RenderBox boxM3 = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(48.0, 600.0), boxM3.Size);
    }

    [Fact(DisplayName = "test default padding")]
    public void TestDefaultPadding()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new IconButton(
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.AcUnit),
                iconSize: 80.0)));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(new Size(96.0, 96.0), box.Size);
    }

    [Fact(DisplayName = "test default alignment")]
    public void TestDefaultAlignment()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new IconButton(
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.AcUnit),
                iconSize: 80.0)));

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
    }

    [Fact(DisplayName = "test tooltip")]
    public void TestTooltip()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string tooltipText = "Test tooltip";
        Widget BuildIconButton(string? tooltip = null)
        {
            return new MaterialApp(
                theme: Theme,
                home: new Material.Material(child: new Center(child: new IconButton(
                    onPressed: _mockOnPressedFunction.Handler,
                    icon: new Icon(Icons.AcUnit),
                    tooltip: tooltip))));
        }

        tester.PumpWidget(BuildIconButton());

        Finds.Nothing(Find.ByType<Tooltip>());

        // Clear the widget tree.
        tester.PumpWidget(new Container(key: new UniqueKey()));

        tester.PumpWidget(BuildIconButton(tooltip: tooltipText));

        Finds.OneWidget(Find.ByType<Tooltip>());
        Finds.OneWidget(Find.ByTooltip(tooltipText));

        tester.Tap(Find.ByTooltip(tooltipText));
        Assert.Equal(1, _mockOnPressedFunction.Called);

        // Hovering over the button should show the tooltip.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<IconButton>()));
        tester.Pump();

        Finds.OneWidget(FindTooltipContainer(tooltipText));
    }

    [Fact(DisplayName = "IconButton AppBar size")]
    public void IconButtonAppBarSize()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool material3 = Theme.UseMaterial3;
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Scaffold(appBar: new AppBar(actions: [
                new IconButton(
                    padding: EdgeInsets.Zero,
                    onPressed: _mockOnPressedFunction.Handler,
                    icon: new Icon(Icons.AcUnit))
            ]))));

        RenderBox barBox = tester.RenderObject<RenderBox>(Find.ByType<AppBar>());
        RenderBox iconBox = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        Assert.Equal(material3 ? 48 : barBox.Size.Height, iconBox.Size.Height);
        Assert.Equal(28.0, tester.GetCenter(Find.ByType<IconButton>()).Dy);
    }

    // This test is very similar to the '...explicit splashColor and highlightColor' test
    // in buttons_test.dart. If you change this one, you may want to also change that one.
    [Fact(DisplayName = "IconButton with explicit splashColor and highlightColor - M2")]
    public void IconButtonWithExplicitSplashColorAndHighlightColorM2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var directSplashColor = new Color(0xFF00000F);
        var directHighlightColor = new Color(0xFF0000F0);

        Widget buttonWidget = Wrap(
            useMaterial3: false,
            child: new IconButton(
                icon: new Icon(Icons.Android),
                splashColor: directSplashColor,
                highlightColor: directHighlightColor,
                onPressed: () => { }));

        tester.PumpWidget(new Theme(data: new ThemeData(useMaterial3: false), child: buttonWidget));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start gesture
        tester.Pump(Ms(200)); // wait for splash to be well under way

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<IconButton>())),
            PaintPattern.Paints
                .Circle(color: directSplashColor)
                .Circle(color: directHighlightColor));

        var themeSplashColor1 = new Color(0xFF000F00);
        var themeHighlightColor1 = new Color(0xFF00FF00);

        buttonWidget = Wrap(
            useMaterial3: false,
            child: new IconButton(icon: new Icon(Icons.Android), onPressed: () => { }));

        tester.PumpWidget(new Theme(
            data: new ThemeData(
                highlightColor: themeHighlightColor1,
                splashColor: themeSplashColor1,
                useMaterial3: false),
            child: buttonWidget));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<IconButton>())),
            PaintPattern.Paints
                .Circle(color: themeSplashColor1)
                .Circle(color: themeHighlightColor1));

        var themeSplashColor2 = new Color(0xFF002200);
        var themeHighlightColor2 = new Color(0xFF001100);

        tester.PumpWidget(new Theme(
            data: new ThemeData(
                highlightColor: themeHighlightColor2,
                splashColor: themeSplashColor2,
                useMaterial3: false),
            child: buttonWidget));

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<IconButton>())),
            PaintPattern.Paints
                .Circle(color: themeSplashColor2)
                .Circle(color: themeHighlightColor2));

        gesture.Up();
    }

    [Fact(DisplayName = "IconButton with explicit splash radius - M2")]
    public void IconButtonWithExplicitSplashRadiusM2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        double splashRadius = 30.0;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: new Center(child: new IconButton(
                icon: new Icon(Icons.Android),
                splashRadius: splashRadius,
                onPressed: () => { })))));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // Start gesture.
        tester.Pump(Ms(1000)); // Wait for splash to be well under way.

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<IconButton>())),
            PaintPattern.Paints
                .Circle(radius: splashRadius));

        gesture.Up();
    }

    [Fact(DisplayName = "IconButton Semantics (enabled) - M2")]
    public void IconButtonSemanticsEnabledM2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(Wrap(
            useMaterial3: false,
            child: new IconButton(
                onPressed: _mockOnPressedFunction.Handler,
                icon: new Icon(Icons.Link, semanticLabel: "link"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    rect: Rect.FromLTRB(0.0, 0.0, 48.0, 48.0),
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    flags: SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable,
                    label: "link")
            ]),
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "IconButton Semantics (disabled) - M2")]
    public void IconButtonSemanticsDisabledM2()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(Wrap(
            useMaterial3: false,
            child: new IconButton(onPressed: null, icon: new Icon(Icons.Link, semanticLabel: "link"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    rect: Rect.FromLTRB(0.0, 0.0, 48.0, 48.0),
                    flags: SemanticsFlags.HasEnabledState | SemanticsFlags.IsButton,
                    label: "link")
            ]),
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "IconButton Semantics (selected) - M3")]
    public void IconButtonSemanticsSelectedM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(Wrap(
            useMaterial3: true,
            child: new IconButton(
                onPressed: _mockOnPressedFunction.Handler,
                isSelected: true,
                icon: new Icon(Icons.Link, semanticLabel: "link"))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                new TestSemantics(
                    textDirection: TextDirection.Ltr,
                    children: [
                        new TestSemantics(children: [
                            new TestSemantics(
                                flags: SemanticsFlags.ScopesRoute,
                                children: [
                                    new TestSemantics(
                                        actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                        flags: SemanticsFlags.HasEnabledState
                                        | SemanticsFlags.IsButton
                                        | SemanticsFlags.IsEnabled
                                        | SemanticsFlags.IsFocusable
                                        | SemanticsFlags.HasSelectedState
                                        | SemanticsFlags.IsSelected,
                                        label: "link")
                                ])
                        ])
                    ])
            ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "IconButton loses focus when disabled.")]
    public void IconButtonLosesFocusWhenDisabled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "IconButton");
        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new IconButton(
                focusNode: focusNode,
                autofocus: true,
                onPressed: () => { },
                icon: new Icon(Icons.Link))));

        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new IconButton(
                focusNode: focusNode,
                autofocus: true,
                onPressed: null,
                icon: new Icon(Icons.Link))));
        tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "IconButton keeps focus when disabled in directional navigation mode.")]
    public void IconButtonKeepsFocusWhenDisabledInDirectionalNavigationMode()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "IconButton");
        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new MediaQuery(
                data: new MediaQueryData(NavigationMode: NavigationMode.Directional),
                child: new IconButton(
                    focusNode: focusNode,
                    autofocus: true,
                    onPressed: () => { },
                    icon: new Icon(Icons.Link)))));

        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new MediaQuery(
                data: new MediaQueryData(NavigationMode: NavigationMode.Directional),
                child: new IconButton(
                    focusNode: focusNode,
                    autofocus: true,
                    onPressed: null,
                    icon: new Icon(Icons.Link)))));
        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Disabled IconButton can't be traversed to when disabled.")]
    public void DisabledIconButtonCanTBeTraversedToWhenDisabled()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode1 = new FocusNode(debugLabel: "IconButton 1");
        var focusNode2 = new FocusNode(debugLabel: "IconButton 2");
        AddTearDown(() =>
        {
            focusNode1.Dispose();
            focusNode2.Dispose();
        });

        tester.PumpWidget(Wrap(
            useMaterial3: Theme.UseMaterial3,
            child: new Column(children: [
                new IconButton(
                    focusNode: focusNode1,
                    autofocus: true,
                    onPressed: () => { },
                    icon: new Icon(Icons.Link)),
                new IconButton(focusNode: focusNode2, onPressed: null, icon: new Icon(Icons.Link))
            ])));
        tester.Pump();

        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        Assert.False(focusNode1.NextFocus());
        tester.Pump();

        Assert.Equal(!false, focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);
    }

    private FeedbackTester _feedback = null!;

    private void SetUp2()
    {
        _feedback = new FeedbackTester();
    }

    private void TearDown3()
    {
        _feedback.Dispose();
    }

    [Fact(DisplayName = "IconButton with disabled feedback")]
    public void IconButtonWithDisabledFeedback()
    {
        SetUp1();
        SetUp2();
        AddTearDown(TearDown3);
        using FrameworkDartTester tester = CreateTester();
        Widget button = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconButton(
                onPressed: () => { },
                enableFeedback: false,
                icon: new Icon(Icons.Link))));

        tester.PumpWidget(Theme.UseMaterial3
            ? new MaterialApp(theme: Theme, home: button)
            : new Material.Material(child: button));
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "IconButton with enabled feedback")]
    public void IconButtonWithEnabledFeedback()
    {
        SetUp1();
        SetUp2();
        AddTearDown(TearDown3);
        using FrameworkDartTester tester = CreateTester();
        Widget button = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Link))));

        tester.PumpWidget(Theme.UseMaterial3
            ? new MaterialApp(theme: Theme, home: button)
            : new Material.Material(child: button));
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "IconButton with enabled feedback by default")]
    public void IconButtonWithEnabledFeedbackByDefault()
    {
        SetUp1();
        SetUp2();
        AddTearDown(TearDown3);
        using FrameworkDartTester tester = CreateTester();
        Widget button = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Link))));

        tester.PumpWidget(Theme.UseMaterial3
            ? new MaterialApp(theme: Theme, home: button)
            : new Material.Material(child: button));
        tester.Tap(Find.ByType<IconButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "IconButton responds to density changes.")]
    public void IconButtonRespondsToDensityChanges()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        bool material3 = Theme.UseMaterial3;
        void BuildTest(VisualDensity visualDensity)
        {
            tester.PumpWidget(new MaterialApp(
                theme: Theme,
                home: new Material.Material(child: new Center(child: new IconButton(
                    visualDensity: visualDensity,
                    key: key,
                    onPressed: () => { },
                    icon: new Icon(Icons.PlayArrow))))));
        }

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        Assert.Equal(material3 ? new Size(64, 64) : new Size(60, 60), box.Size);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        // IconButton is a subclass of ButtonStyleButton in Material 3, so the negative
        // visualDensity cannot be applied to horizontal padding.
        // The size of the Button with padding is (24 + 8 + 8, 24) -> (40, 24)
        // minSize of M3 IconButton is (48 - 12, 48 - 12) -> (36, 36)
        // So, the button size in Material 3 is (40, 36)
        Assert.Equal(material3 ? new Size(40, 36) : new Size(40, 40), box.Size);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: -3.0));
        tester.PumpAndSettle();
        Assert.Equal(material3 ? new Size(64, 36) : new Size(60, 40), box.Size);
    }

    [DebugOnlyFact(DisplayName = "IconButton.mouseCursor changes cursor on hover")]
    public void IconButtonMouseCursorChangesCursorOnHover()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Test argument works
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconButton(
                    onPressed: () => { },
                    mouseCursor: SystemMouseCursors.Forbidden,
                    icon: new Icon(Icons.PlayArrow)))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<IconButton>()));

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Forbidden,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default is click on web, basic on non-web
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.PlayArrow)))))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "disabled IconButton has basic mouse cursor")]
    public void DisabledIconButtonHasBasicMouseCursor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconButton(onPressed: null, icon: new Icon(Icons.PlayArrow)))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<IconButton>()));

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [DebugOnlyFact(DisplayName = "IconButton.mouseCursor overrides implicit setting of mouse cursor")]
    public void IconButtonMouseCursorOverridesImplicitSettingOfMouseCursor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconButton(
                    onPressed: null,
                    mouseCursor: SystemMouseCursors.None,
                    icon: new Icon(Icons.PlayArrow)))))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<IconButton>()));

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.None,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        tester.PumpWidget(new MaterialApp(
            theme: Theme,
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new IconButton(
                    onPressed: () => { },
                    mouseCursor: SystemMouseCursors.None,
                    icon: new Icon(Icons.PlayArrow)))))));

        Assert.Equal(
            SystemMouseCursors.None,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "IconTheme opacity test")]
    public void IconThemeOpacityTest()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var theme = ThemeData.From(colorScheme: ColorScheme, useMaterial3: false);

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new IconButton(
                icon: new Icon(Icons.Add),
                color: MaterialColors.Purple,
                onPressed: () => { })))));

        Color? IconColor() => IconStyle(tester, Icons.Add)?.Color;
        Assert.Equal(MaterialColors.Purple, IconColor());

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: IconTheme.Merge(
                data: new IconThemeData(Opacity: 0.5),
                child: new IconButton(
                    icon: new Icon(Icons.Add),
                    color: MaterialColors.Purple,
                    onPressed: () => { }))))));

        Color? IconColorWithOpacity() => IconStyle(tester, Icons.Add)?.Color;
        Assert.Equal(MaterialColors.Purple.WithOpacity(0.5), IconColorWithOpacity());
    }

    [Fact(DisplayName = "IconButton defaults - M3")]
    public void IconButtonDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: new IconButton(onPressed: () => { }, icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: new IconButton(onPressed: null, icon: new Icon(Icons.AcUnit)))));

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
    }

    [Fact(DisplayName = "IconButton default overlayColor resolves pressed state")]
    public void IconButtonDefaultOverlayColorResolvesPressedState()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return new IconButton(onPressed: () => { }, focusNode: focusNode, icon: new Icon(Icons.Add));
            })))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSurfaceVariant.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect()
                .Rect(color: theme.ColorScheme.OnSurfaceVariant.WithOpacity(0.1)));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSurfaceVariant.WithOpacity(0.1)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "IconButton.fill defaults - M3")]
    public void IconButtonFillDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Filled(onPressed: () => { }, icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Assert.Equal(ColorScheme.OnPrimary, IconColor());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.Primary, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.Primary, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Filled(onPressed: null, icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.38), IconColor());
    }

    [Fact(DisplayName = "IconButton.fill default overlayColor resolves pressed state")]
    public void IconButtonFillDefaultOverlayColorResolvesPressedState()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return IconButton.Filled(onPressed: () => { }, focusNode: focusNode, icon: new Icon(Icons.Add));
            })))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnPrimary.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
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
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnPrimary.WithOpacity(0.1)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Toggleable IconButton.fill defaults - M3")]
    public void ToggleableIconButtonFillDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled selected IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Filled(
                isSelected: true,
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Assert.Equal(ColorScheme.OnPrimary, IconColor());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.Primary, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.Primary, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Enabled unselected IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Filled(
                isSelected: false,
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.SurfaceVariant, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.Primary, IconColor());

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Filled(
                isSelected: true,
                onPressed: null,
                icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.38), IconColor());
    }

    [Fact(DisplayName = "IconButton.filledTonal defaults - M3")]
    public void IconButtonFilledTonalDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled IconButton.tonal
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.FilledTonal(onPressed: () => { }, icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Assert.Equal(ColorScheme.OnSecondaryContainer, IconColor());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.SecondaryContainer, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.SecondaryContainer, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.FilledTonal(onPressed: null, icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.38), IconColor());
    }

    [Fact(DisplayName = "IconButton.filledTonal default overlayColor resolves pressed state")]
    public void IconButtonFilledTonalDefaultOverlayColorResolvesPressedState()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return IconButton.FilledTonal(onPressed: () => { }, focusNode: focusNode, icon: new Icon(Icons.Add));
            })))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSecondaryContainer.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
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
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSecondaryContainer.WithOpacity(0.1)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Toggleable IconButton.filledTonal defaults - M3")]
    public void ToggleableIconButtonFilledTonalDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled selected IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.FilledTonal(
                isSelected: true,
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Assert.Equal(ColorScheme.OnSecondaryContainer, IconColor());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.SecondaryContainer, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.SecondaryContainer, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Enabled unselected IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.FilledTonal(
                isSelected: false,
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit)))));

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.SurfaceVariant, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurfaceVariant, IconColor());

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.FilledTonal(
                isSelected: true,
                onPressed: null,
                icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.38), IconColor());
    }

    [Fact(DisplayName = "IconButton.outlined defaults - M3")]
    public void IconButtonOutlinedDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled IconButton.tonal
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Outlined(onPressed: () => { }, icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Assert.Equal(ColorScheme.OnSurfaceVariant, IconColor());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(side: new BorderSide(color: ColorScheme.Outline)), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(side: new BorderSide(color: ColorScheme.Outline)), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Outlined(onPressed: null, icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(
            new StadiumBorder(side: new BorderSide(color: ColorScheme.OnSurface.WithOpacity(0.12))),
            material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.38), IconColor());
    }

    [Fact(DisplayName = "IconButton.outlined default overlayColor resolves pressed state")]
    public void IconButtonOutlinedDefaultOverlayColorResolvesPressedState()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        var theme = new ThemeData();

        tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new Scaffold(body: new Center(child: new Builder(builder: _ =>
            {
                return IconButton.Outlined(onPressed: () => { }, focusNode: focusNode, icon: new Icon(Icons.Add));
            })))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSurfaceVariant.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect()
                .Rect(color: theme.ColorScheme.OnSurface.WithOpacity(0.1)));
        // Remove pressed and hovered states
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: theme.ColorScheme.OnSurfaceVariant.WithOpacity(0.08)));

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Toggleable IconButton.outlined defaults - M3")]
    public void ToggleableIconButtonOutlinedDefaultsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var themeM3 = ThemeData.From(colorScheme: ColorScheme);

        // Enabled selected IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Outlined(
                isSelected: true,
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit)))));

        Finder buttonMaterial = Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Material.Material>());
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;
        Assert.Equal(ColorScheme.OnInverseSurface, IconColor());

        Material.Material material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.InverseSurface, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        Align align = tester.FirstWidget<Align>(Find.Ancestor(
            of: Find.ByIcon(Icons.AcUnit),
            matching: Find.ByType<Align>()));
        Assert.Equal(Alignment.Center, align.Alignment);
        Assert.Equal(new Size(24.0, 24.0), tester.GetSize(Find.ByIcon(Icons.AcUnit)));

        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start the splash animation
        tester.Pump(Ms(100)); // splash is underway

        gesture.Up();
        tester.PumpAndSettle();
        material = tester.Widget<Material.Material>(buttonMaterial);
        // No change vs enabled and not pressed.
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.InverseSurface, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);

        // Enabled unselected IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Outlined(
                isSelected: false,
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(MaterialColors.Transparent, material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(side: new BorderSide(color: ColorScheme.Outline)), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurfaceVariant, IconColor());

        // Disabled IconButton
        tester.PumpWidget(new MaterialApp(
            theme: themeM3,
            home: new Center(child: IconButton.Outlined(
                isSelected: true,
                onPressed: null,
                icon: new Icon(Icons.AcUnit)))));
        tester.PumpAndSettle();

        material = tester.Widget<Material.Material>(buttonMaterial);
        Assert.Equal(Ms(200), material.AnimationDuration);
        Assert.False(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.12), material.Color);
        Assert.Equal(0.0, material.Elevation);
        Assert.Equal(MaterialColors.Transparent, material.ShadowColor);
        Assert.Equal(new StadiumBorder(), material.Shape);
        Assert.Null(material.TextStyle);
        Assert.Equal(MaterialType.Button, material.Type);
        Assert.Equal(ColorScheme.OnSurface.WithOpacity(0.38), IconColor());
    }

    [Fact(DisplayName = "Default IconButton meets a11y contrast guidelines - M3")]
    public void DefaultIconButtonMeetsA11yContrastGuidelinesM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new IconButton(
                onPressed: () => { },
                focusNode: focusNode,
                icon: new Icon(Icons.AcUnit))))));

        // Default, not disabled.
        // textContrastGuideline: needs rasterized text, not checked here.

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        // textContrastGuideline: needs rasterized text, not checked here.

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        // textContrastGuideline: needs rasterized text, not checked here.

        gesture.RemovePointer();

        focusNode.Dispose();
    }

    [Fact(DisplayName = "IconButton uses stateful color for icon color in different states - M3")]
    public void IconButtonUsesStatefulColorForIconColorInDifferentStatesM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        var focusNode = new FocusNode();

        var pressedColor = new Color(0x00000001);
        var hoverColor = new Color(0x00000002);
        var focusedColor = new Color(0x00000003);
        var defaultColor = new Color(0x00000004);
        var selectedColor = new Color(0x00000005);

        Color GetIconColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Pressed))
            {
                return pressedColor;
            }
            if (states.Contains(WidgetState.Hovered))
            {
                return hoverColor;
            }
            if (states.Contains(WidgetState.Focused))
            {
                return focusedColor;
            }
            if (states.Contains(WidgetState.Selected))
            {
                return selectedColor;
            }
            return defaultColor;
        }

        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new Scaffold(body: new Center(child: new IconButton(
                    style: new ButtonStyle(ForegroundColor: WidgetStateProperty<Color?>.ResolveWith(GetIconColor)),
                    isSelected: isSelected,
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            isSelected = !isSelected;
                        });
                    },
                    focusNode: focusNode,
                    icon: new Icon(Icons.AcUnit))));
            })));

        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;

        // Default, not disabled.
        Assert.Equal(defaultColor, IconColor());

        // Selected
        Finder button = Find.ByType<IconButton>();
        tester.Tap(button);
        tester.PumpAndSettle();
        Assert.Equal(selectedColor, IconColor());

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(focusedColor, IconColor());

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(hoverColor, IconColor());

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        Assert.Equal(pressedColor, IconColor());

        focusNode.Dispose();
    }

    [Fact(DisplayName = "Does IconButton contribute semantics - M3")]
    public void DoesIconButtonContributeSemanticsM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Theme(
                data: new ThemeData(),
                child: new IconButton(
                    style: new ButtonStyle(MinimumSize: new WidgetStatePropertyAll<Size?>(new Size(88, 36))),
                    onPressed: () => { },
                    icon: new Icon(Icons.AcUnit))))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                    rect: Rect.FromLTRB(0.0, 0.0, 88.0, 48.0),
                    transform: Matrix4.TranslationValues(356.0, 276.0, 0.0),
                    flags: SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable)
            ]),
            ignoreId: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "IconButton size is configurable by ThemeData.materialTapTargetSize - M3")]
    public void IconButtonSizeIsConfigurableByThemeDataMaterialTapTargetSizeM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(MaterialTapTargetSize tapTargetSize)
        {
            return new Theme(
                data: new ThemeData(materialTapTargetSize: tapTargetSize),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new IconButton(
                        style: IconButton.StyleFrom(minimumSize: new Size(40, 40)),
                        icon: new Icon(Icons.AcUnit),
                        onPressed: () => { }))));
        }

        tester.PumpWidget(BuildFrame(MaterialTapTargetSize.Padded));
        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(Find.ByType<IconButton>()));

        tester.PumpWidget(BuildFrame(MaterialTapTargetSize.ShrinkWrap));
        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByType<IconButton>()));
    }

    [Fact(DisplayName = "Override IconButton default padding - M3")]
    public void OverrideIconButtonDefaultPaddingM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Use [IconButton]'s padding property to override default value.
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new IconButton(
                padding: EdgeInsets.All(20),
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit))))));

        Padding paddingWidget1 = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.All(20), paddingWidget1.Insets);

        // Use [IconButton.style]'s padding property to override default value.
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new IconButton(
                style: IconButton.StyleFrom(padding: EdgeInsets.All(20)),
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit))))));

        Padding paddingWidget2 = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.All(20), paddingWidget2.Insets);

        // [IconButton.style]'s padding will override [IconButton]'s padding if both
        // values are not null.
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new Scaffold(body: new Center(child: new IconButton(
                padding: EdgeInsets.All(15),
                style: IconButton.StyleFrom(padding: EdgeInsets.All(22)),
                onPressed: () => { },
                icon: new Icon(Icons.AcUnit))))));

        Padding paddingWidget3 = tester.Widget<Padding>(Find.Descendant(
            of: Find.ByType<IconButton>(),
            matching: Find.ByType<Padding>()));
        Assert.Equal(EdgeInsets.All(22), paddingWidget3.Insets);
    }

    [Fact(DisplayName = "Default IconButton is not selectable - M3")]
    public void DefaultIconButtonIsNotSelectableM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new IconButton(icon: new Icon(Icons.AcUnit), onPressed: () => { })));

        Finder button = Find.ByType<IconButton>();
        IconButton ButtonWidget() => tester.Widget<IconButton>(button);

        Material.Material ButtonMaterial()
        {
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<IconButton>(),
                matching: Find.ByType<Material.Material>()));
        }

        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;

        Assert.Null(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().OnSurfaceVariant, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);

        // The non-toggle IconButton should not change appearance after clicking
        tester.Tap(button);
        tester.PumpAndSettle();

        Assert.Null(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().OnSurfaceVariant, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);
    }

    [Fact(DisplayName = "Icon button is selectable when isSelected is not null - M3")]
    public void IconButtonIsSelectableWhenIsSelectedIsNotNullM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new IconButton(
                    isSelected: isSelected,
                    icon: new Icon(Icons.AcUnit),
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            isSelected = !isSelected;
                        });
                    });
            })));

        Finder button = Find.ByType<IconButton>();
        IconButton ButtonWidget() => tester.Widget<IconButton>(button);
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;

        Material.Material ButtonMaterial()
        {
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<IconButton>(),
                matching: Find.ByType<Material.Material>()));
        }

        Assert.False(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().OnSurfaceVariant, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);

        // The toggle IconButton should change appearance after clicking
        tester.Tap(button);
        tester.PumpAndSettle();

        Assert.True(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().Primary, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);

        // The IconButton should be unselected if it's clicked again
        tester.Tap(button);
        tester.PumpAndSettle();

        Assert.False(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().OnSurfaceVariant, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);
    }

    [Fact(DisplayName = "The IconButton is in selected status if isSelected is true by default - M3")]
    public void TheIconButtonIsInSelectedStatusIfIsSelectedIsTrueByDefaultM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = true;
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new IconButton(
                    isSelected: isSelected,
                    icon: new Icon(Icons.AcUnit),
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            isSelected = !isSelected;
                        });
                    });
            })));

        Finder button = Find.ByType<IconButton>();
        IconButton ButtonWidget() => tester.Widget<IconButton>(button);
        Color? IconColor() => IconStyle(tester, Icons.AcUnit)?.Color;

        Material.Material ButtonMaterial()
        {
            return tester.Widget<Material.Material>(Find.Descendant(
                of: Find.ByType<IconButton>(),
                matching: Find.ByType<Material.Material>()));
        }

        Assert.True(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().Primary, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);

        tester.Tap(button); // The IconButton becomes unselected if it's clicked
        tester.PumpAndSettle();

        Assert.False(ButtonWidget().IsSelected);
        Assert.Equal(ColorScheme.Light().OnSurfaceVariant, IconColor());
        Assert.Equal(MaterialColors.Transparent, ButtonMaterial().Color);
    }

    [Fact(DisplayName = "The selectedIcon is used if it's not null and the button is clicked")]
    public void TheSelectedIconIsUsedIfItSNotNullAndTheButtonIsClicked()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new IconButton(
                    isSelected: isSelected,
                    selectedIcon: new Icon(Icons.AccountBox),
                    icon: new Icon(Icons.AccountBoxOutlined),
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            isSelected = !isSelected;
                        });
                    });
            })));

        Finder button = Find.ByType<IconButton>();

        Finds.OneWidget(Find.ByIcon(Icons.AccountBoxOutlined));
        Finds.Nothing(Find.ByIcon(Icons.AccountBox));

        tester.Tap(button); // The icon becomes to selectedIcon
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByIcon(Icons.AccountBox));
        Finds.Nothing(Find.ByIcon(Icons.AccountBoxOutlined));

        // The icon becomes the original icon when it's clicked again
        tester.Tap(button);
        tester.PumpAndSettle();

        Finds.OneWidget(Find.ByIcon(Icons.AccountBoxOutlined));
        Finds.Nothing(Find.ByIcon(Icons.AccountBox));
    }

    [Fact(DisplayName = "The original icon is used for selected and unselected status when selectedIcon is null")]
    public void TheOriginalIconIsUsedForSelectedAndUnselectedStatusWhenSelectedIconIsNull()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool isSelected = false;
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new StatefulBuilder(builder: (_, setState) =>
            {
                return new IconButton(
                    isSelected: isSelected,
                    icon: new Icon(Icons.AccountBox),
                    onPressed: () =>
                    {
                        setState(() =>
                        {
                            isSelected = !isSelected;
                        });
                    });
            })));

        Finder button = Find.ByType<IconButton>();
        IconButton ButtonWidget() => tester.Widget<IconButton>(button);

        Assert.False(ButtonWidget().IsSelected);
        Assert.Null(ButtonWidget().SelectedIcon);
        Finds.OneWidget(Find.ByIcon(Icons.AccountBox));

        // The icon becomes the original icon when it's clicked again
        tester.Tap(button);
        tester.PumpAndSettle();

        Assert.True(ButtonWidget().IsSelected);
        Assert.Null(ButtonWidget().SelectedIcon);
        Finds.OneWidget(Find.ByIcon(Icons.AccountBox));
    }

    [Fact(DisplayName = "The selectedIcon is used for disabled button if isSelected is true - M3")]
    public void TheSelectedIconIsUsedForDisabledButtonIfIsSelectedIsTrueM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: new IconButton(
                isSelected: true,
                icon: new Icon(Icons.AccountBox),
                selectedIcon: new Icon(Icons.AcUnit),
                onPressed: null)));

        Finder button = Find.ByType<IconButton>();
        IconButton ButtonWidget() => tester.Widget<IconButton>(button);

        Assert.True(ButtonWidget().IsSelected);
        Finds.Nothing(Find.ByIcon(Icons.AccountBox));
        Finds.OneWidget(Find.ByIcon(Icons.AcUnit));
    }

    [Fact(DisplayName =
        "The visualDensity of M3 IconButton can be configured by IconButtonTheme, but cannot be configured by "
        + "ThemeData - M3")]
    public void TheVisualDensityOfM3IconButtonCanBeConfiguredByIconButtonThemeButCannotBeConfiguredByTheme()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        void BuildTest(VisualDensity? iconButtonThemeVisualDensity = null, VisualDensity? themeVisualDensity = null)
        {
            tester.PumpWidget(new MaterialApp(
                theme: (ThemeData.From(colorScheme: ColorScheme) with
                {
                    IconButtonTheme = new IconButtonThemeData(
                        style: IconButton.StyleFrom(visualDensity: iconButtonThemeVisualDensity)),
                    VisualDensity = themeVisualDensity ?? new VisualDensity()
                }),
                home: new Material.Material(child: new Center(child: new IconButton(
                    onPressed: () => { },
                    icon: new Icon(Icons.PlayArrow))))));
        }

        BuildTest(iconButtonThemeVisualDensity: VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<IconButton>());
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(iconButtonThemeVisualDensity: VisualDensity.Compact);
        tester.PumpAndSettle();
        Assert.Equal(new Size(40, 40), box.Size);

        BuildTest(iconButtonThemeVisualDensity: new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(64, 64), box.Size);

        // ThemeData.visualDensity will be ignored because useMaterial3 is true
        BuildTest(themeVisualDensity: VisualDensity.Standard);
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(themeVisualDensity: VisualDensity.Compact);
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);

        BuildTest(themeVisualDensity: new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        Assert.Equal(new Size(48, 48), box.Size);
    }

    [Fact(DisplayName = "IconButton.styleFrom overlayColor overrides default overlay color")]
    public void IconButtonStyleFromOverlayColorOverridesDefaultOverlayColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var overlayColor = new Color(0xffff0000);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new IconButton(
            style: IconButton.StyleFrom(overlayColor: overlayColor),
            onPressed: () => { },
            icon: new Icon(Icons.Add))))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.08)));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor.WithOpacity(0.08))
                .Rect(color: overlayColor.WithOpacity(0.1)));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor.WithOpacity(0.1)));
    }

    [Fact(DisplayName = "IconButton.styleFrom highlight, hover, focus colors overrides overlayColor")]
    public void IconButtonStyleFromHighlightHoverFocusColorsOverridesOverlayColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var hoverColor = new Color(0xff0000f2);
        var highlightColor = new Color(0xff0000f1);
        var focusColor = new Color(0xff0000f3);
        var overlayColor = new Color(0xffff0000);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new IconButton(
            style: IconButton.StyleFrom(
                hoverColor: hoverColor,
                highlightColor: highlightColor,
                focusColor: focusColor,
                overlayColor: overlayColor),
            onPressed: () => { },
            icon: new Icon(Icons.Add))))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: hoverColor));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: hoverColor)
                .Rect(color: highlightColor));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: focusColor));
    }

    [Fact(DisplayName = "IconButton.styleFrom with transparent overlayColor")]
    public void IconButtonStyleFromWithTransparentOverlayColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        Color overlayColor = MaterialColors.Transparent;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new IconButton(
            style: IconButton.StyleFrom(overlayColor: overlayColor),
            onPressed: () => { },
            icon: new Icon(Icons.Add))))));

        // Hovered.
        Offset center = tester.GetCenter(Find.ByType<IconButton>());
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor));

        // Highlighted (pressed).
        gesture.Down(center);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: overlayColor)
                .Rect(color: overlayColor));
        // Remove pressed and hovered states,
        gesture.Up();
        tester.PumpAndSettle();
        gesture.MoveTo(new Offset(0, 50));
        tester.PumpAndSettle();

        // Focused.
        tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        tester.PumpAndSettle();
        PaintAssert.Paints(GetOverlayColor(tester), PaintPattern.Paints.Rect(color: overlayColor));
    }

    // Regression test for https://github.com/flutter/flutter/issues/174511.
    [Fact(DisplayName = "IconButton.color takes precedence over ambient IconButtonThemeData.iconColor")]
    public void IconButtonColorTakesPrecedenceOverAmbientIconButtonThemeDataIconColor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var iconButtonColor = new Color(0xFFFF1234);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(iconButtonTheme: new IconButtonThemeData(style: new ButtonStyle(
                IconColor: WidgetStateColor.FromMap(
            [
                new(WidgetStatesConstraint.Any, MaterialColors.Purple),
            ])))),
            home: new Material.Material(child: new Center(child: new IconButton(
                onPressed: () => { },
                icon: new Icon(Icons.Add, size: 64),
                color: iconButtonColor)))));
        Assert.Equal(iconButtonColor, IconStyle(tester, Icons.Add)?.Color);
    }

    [Fact(DisplayName = "IconTheme overrides default values in M3")]
    public void IconThemeOverridesDefaultValuesInM3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Theme's IconTheme
        tester.PumpWidget(new MaterialApp(
            theme: (ThemeData.From(colorScheme: ColorScheme.Light()) with
            {
                IconTheme = new IconThemeData(Color: MaterialColors.Red, Size: 37)
            }),
            home: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })));

        Color? IconColor0() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(MaterialColors.Red, IconColor0());
        Assert.Equal(new Size(37, 37), tester.GetSize(Find.ByIcon(Icons.AccountBox)));

        // custom IconTheme outside of IconButton
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: IconTheme.Merge(
                data: new IconThemeData(Color: MaterialColors.Pink, Size: 35),
                child: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { }))));

        Color? IconColor1() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(MaterialColors.Pink, IconColor1());
        Assert.Equal(new Size(35, 35), tester.GetSize(Find.ByIcon(Icons.AccountBox)));
    }

    [Fact(DisplayName = "Theme IconButtonTheme overrides IconTheme in Material3")]
    public void ThemeIconButtonThemeOverridesIconThemeInMaterial3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // When IconButtonTheme and IconTheme both exist in ThemeData, the IconButtonTheme can override
        // IconTheme.
        tester.PumpWidget(new MaterialApp(
            theme: (ThemeData.From(colorScheme: ColorScheme.Light()) with
            {
                IconTheme = new IconThemeData(Color: MaterialColors.Red, Size: 25),
                IconButtonTheme = new IconButtonThemeData(style: IconButton.StyleFrom(
                    foregroundColor: MaterialColors.Green,
                    iconSize: 27))
            }),
            home: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })));

        Color? IconColor() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(MaterialColors.Green, IconColor());
        Assert.Equal(new Size(27, 27), tester.GetSize(Find.ByIcon(Icons.AccountBox)));
    }

    [Fact(DisplayName = "Button IconButtonTheme always overrides IconTheme in Material3")]
    public void ButtonIconButtonThemeAlwaysOverridesIconThemeInMaterial3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // When IconButtonTheme is closer to IconButton, IconButtonTheme overrides IconTheme
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: IconTheme.Merge(
                data: new IconThemeData(Color: MaterialColors.Orange, Size: 36),
                child: new IconButtonTheme(
                    data: new IconButtonThemeData(style: IconButton.StyleFrom(
                        foregroundColor: MaterialColors.Blue,
                        iconSize: 35)),
                    child: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })))));

        Color? IconColor0() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(MaterialColors.Blue, IconColor0());
        Assert.Equal(new Size(35, 35), tester.GetSize(Find.ByIcon(Icons.AccountBox)));

        // When IconTheme is closer to IconButton, IconButtonTheme still overrides IconTheme
        tester.PumpWidget(new MaterialApp(
            theme: ThemeData.From(colorScheme: ColorScheme.Light()),
            home: IconTheme.Merge(
                data: new IconThemeData(Color: MaterialColors.Blue, Size: 35),
                child: new IconButtonTheme(
                    data: new IconButtonThemeData(style: IconButton.StyleFrom(
                        foregroundColor: MaterialColors.Orange,
                        iconSize: 36)),
                    child: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })))));
        tester.PumpAndSettle();

        Color? IconColor1() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(MaterialColors.Orange, IconColor1());
        Assert.Equal(new Size(36, 36), tester.GetSize(Find.ByIcon(Icons.AccountBox)));
    }

    [Fact(DisplayName = "White icon color defined by users shows correctly in Material3")]
    public void WhiteIconColorDefinedByUsersShowsCorrectlyInMaterial3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: (ThemeData.From(colorScheme: ColorScheme.Dark()) with
            {
                IconTheme = new IconThemeData(Color: MaterialColors.White)
            }),
            home: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })));

        Color? IconColor1() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(MaterialColors.White, IconColor1());
    }

    [Fact(DisplayName =
        "In light mode, icon color is M3 default color instead of IconTheme.of(context).color, if only setting "
        + "color in IconTheme")]
    public void InLightModeIconColorIsM3DefaultColorInsteadOfIconThemeOfContextColorIfOnlySettingColorInIc()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ColorScheme darkScheme = ColorScheme.Dark().CopyWith(onSurfaceVariant: new Color(0xffe91e60));
        // Brightness.dark
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(colorScheme: darkScheme),
            home: new Scaffold(body: IconTheme.Merge(
                data: new IconThemeData(Size: 26),
                child: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })))));

        Color? IconColor0() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(darkScheme.OnSurfaceVariant, IconColor0()); // onSurfaceVariant
    }

    [Fact(DisplayName =
        "In dark mode, icon color is M3 default color instead of IconTheme.of(context).color, if only setting "
        + "color in IconTheme")]
    public void InDarkModeIconColorIsM3DefaultColorInsteadOfIconThemeOfContextColorIfOnlySettingColorInIco()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        ColorScheme lightScheme = ColorScheme.Light().CopyWith(onSurfaceVariant: new Color(0xffe91e60));
        // Brightness.dark
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(colorScheme: lightScheme),
            home: new Scaffold(body: IconTheme.Merge(
                data: new IconThemeData(Size: 26),
                child: new IconButton(icon: new Icon(Icons.AccountBox), onPressed: () => { })))));

        Color? IconColor0() => IconStyle(tester, Icons.AccountBox)?.Color;
        Assert.Equal(lightScheme.OnSurfaceVariant, IconColor0()); // onSurfaceVariant
    }

    [Fact(DisplayName = "black87 icon color defined by users shows correctly in Material3")]
    public void Black87IconColorDefinedByUsersShowsCorrectlyInMaterial3()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
    }

    [Fact(DisplayName = "IconButton.styleFrom doesn't throw exception on passing only one cursor")]
    public void IconButtonStyleFromDoesnTThrowExceptionOnPassingOnlyOneCursor()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/118071.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new IconButton(
                style: OutlinedButton.StyleFrom(enabledMouseCursor: SystemMouseCursors.Text),
                onPressed: () => { },
                icon: new Icon(Icons.Add)))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Material3 - IconButton memory leak")]
    public void Material3IconButtonMemoryLeak()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // This is a regression test for https://github.com/flutter/flutter/issues/130708.
        Widget BuildWidget(bool showIconButton)
        {
            return showIconButton
                ? new MaterialApp(home: new IconButton(onPressed: () => { }, icon: new Icon(Icons.Search)))
                : new SizedBox();
        }

        tester.PumpWidget(BuildWidget(true));
        tester.PumpWidget(BuildWidget(false));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153544.
    [Fact(DisplayName = "Tooltip is drawn when hovering within IconButton area but outside the Icon itself")]
    public void TooltipIsDrawnWhenHoveringWithinIconButtonAreaButOutsideTheIconItself()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        string tooltipText = "Test tooltip";
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new IconButton(
            onPressed: () => { },
            icon: new Icon(Icons.Favorite),
            tooltip: tooltipText)))));

        // Verify that the tooltip is not shown initially.
        Finds.Nothing(FindTooltipContainer(tooltipText));

        // Start hovering within IconButton area to show the tooltip.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        Offset topLeft = tester.GetTopLeft(Find.ByType<Icon>());
        // Move the cursor just outside the Icon.
        gesture.MoveTo(new Offset(topLeft.Dx - 1, topLeft.Dy - 1));
        tester.Pump();

        // Verify that the tooltip is shown.
        Finds.OneWidget(FindTooltipContainer(tooltipText));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/153544.
    [Fact(DisplayName = "Trigger Ink splash when hovering within layout bounds with tooltip")]
    public void TriggerInkSplashWhenHoveringWithinLayoutBoundsWithTooltip()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new ColoredBox(
            color: new Color(0xFFFF0000),
            child: new IconButton(
                onPressed: () => { },
                icon: new Icon(Icons.Favorite),
                tooltip: "Test tooltip",
                style: new ButtonStyle(
                    OverlayColor: new WidgetStatePropertyAll<Color?>(new Color(0xFF00FF00)),
                    Padding: new WidgetStatePropertyAll<EdgeInsetsGeometry?>(EdgeInsets.All(20)))))))));

        Offset topLeft = tester.GetTopLeft(Find.Descendant(
            of: Find.ByType<Center>(),
            matching: Find.ByType<ColoredBox>()));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(topLeft);
        gesture.Down(topLeft);
        tester.PumpAndSettle();
        PaintAssert.Paints(
            GetOverlayColor(tester),
            PaintPattern.Paints
                .Rect(color: new Color(0xFFFF0000))
                .Rect(color: new Color(0xFF00FF00)));
    }

    [Fact(DisplayName = "Material3 - IconButton variants hovered & onLongPressed")]
    public void Material3IconButtonVariantsHoveredOnLongPressed()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool onHovered = default;
        bool onLongPressed = false;

        void OnLongPress()
        {
            onLongPressed = true;
        }

        void OnHover(bool hover)
        {
            onHovered = hover;
        }

        // IconButton
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover));

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.Favorite);
        Offset iconButtonOffset = tester.GetCenter(iconButton);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        gesture.MoveTo(iconButtonOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(enabled: false, onLongPress: OnLongPress, onHover: OnHover));
        gesture.MoveTo(iconButtonOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonOffset);
        tester.Pump();
        Assert.False(onLongPressed);

        gesture.RemovePointer();

        // IconButton.filled
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover));

        Finder iconButtonFilled = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Offset iconButtonFilledOffset = tester.GetCenter(iconButtonFilled);

        gesture.MoveTo(iconButtonFilledOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonFilledOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(enabled: false, onLongPress: OnLongPress, onHover: OnHover));
        gesture.MoveTo(iconButtonFilledOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonFilledOffset);
        tester.Pump();
        Assert.False(onLongPressed);

        gesture.RemovePointer();

        // IconButton.filledTonal
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover));

        Finder iconButtonFilledTonal = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Offset iconButtonFilledTonalOffset = tester.GetCenter(iconButtonFilledTonal);

        gesture.MoveTo(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(enabled: false, onLongPress: OnLongPress, onHover: OnHover));
        gesture.MoveTo(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.False(onLongPressed);

        gesture.RemovePointer();

        // IconButton.outlined
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover));

        Finder iconButtonOutlined = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Offset iconButtonOutlinedOffset = tester.GetCenter(iconButtonOutlined);

        gesture.MoveTo(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(enabled: false, onLongPress: OnLongPress, onHover: OnHover));
        gesture.MoveTo(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.False(onLongPressed);
    }

    [Fact(DisplayName = "Material2 - IconButton variants hovered & onLongPressed")]
    public void Material2IconButtonVariantsHoveredOnLongPressed()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        bool onHovered = default;
        bool onLongPressed = false;

        void OnLongPress()
        {
            onLongPressed = true;
        }

        void OnHover(bool hover)
        {
            onHovered = hover;
        }

        // IconButton
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover, useMaterial3: false));

        Finder iconButton = Find.WidgetWithIcon<IconButton>(Icons.Favorite);
        Offset iconButtonOffset = tester.GetCenter(iconButton);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        gesture.MoveTo(iconButtonOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(
            enabled: false,
            onLongPress: OnLongPress,
            onHover: OnHover,
            useMaterial3: false));
        gesture.MoveTo(iconButtonOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonOffset);
        tester.Pump();
        Assert.False(onLongPressed);

        gesture.RemovePointer();

        // IconButton.filled
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover, useMaterial3: false));

        Finder iconButtonFilled = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Offset iconButtonFilledOffset = tester.GetCenter(iconButtonFilled);

        gesture.MoveTo(iconButtonFilledOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonFilledOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(
            enabled: false,
            onLongPress: OnLongPress,
            onHover: OnHover,
            useMaterial3: false));
        gesture.MoveTo(iconButtonFilledOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonFilledOffset);
        tester.Pump();
        Assert.False(onLongPressed);

        gesture.RemovePointer();

        // IconButton.filledTonal
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover, useMaterial3: false));

        Finder iconButtonFilledTonal = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Offset iconButtonFilledTonalOffset = tester.GetCenter(iconButtonFilledTonal);

        gesture.MoveTo(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(
            enabled: false,
            onLongPress: OnLongPress,
            onHover: OnHover,
            useMaterial3: false));
        gesture.MoveTo(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonFilledTonalOffset);
        tester.Pump();
        Assert.False(onLongPressed);

        gesture.RemovePointer();

        // IconButton.outlined
        tester.PumpWidget(BuildAllVariants(onLongPress: OnLongPress, onHover: OnHover, useMaterial3: false));

        Finder iconButtonOutlined = Find.WidgetWithIcon<IconButton>(Icons.Add);
        Offset iconButtonOutlinedOffset = tester.GetCenter(iconButtonOutlined);

        gesture.MoveTo(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.True(onHovered);

        tester.LongPressAt(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.True(onLongPressed);

        onHovered = false;
        onLongPressed = false;

        tester.PumpWidget(BuildAllVariants(
            enabled: false,
            onLongPress: OnLongPress,
            onHover: OnHover,
            useMaterial3: false));
        gesture.MoveTo(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.False(onHovered);

        tester.LongPressAt(iconButtonOutlinedOffset);
        tester.Pump();
        Assert.False(onLongPressed);
    }

    [Fact(DisplayName = "IconButton's outline should be behind its child")]
    public void IconButtonSOutlineShouldBeBehindItsChild()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/167431
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new RepaintBoundary(
            child: IconButton.Outlined(
            iconSize: 40,
            isSelected: false,
            onPressed: () => { },
            icon: new Badge(
                label: new Text("Ad", style: new TextStyle(FontSize: 18)),
                child: new Icon(Icons.LightbulbRounded))))))));

        // golden: matchesGoldenFile('icon_button.badge.outline.png')
    }

    private static void TestStatesController(FrameworkDartTester tester, IconButton iconButton)
    {
        int count = 0;
        void ValueChanged()
        {
            count += 1;
        }

        WidgetStatesController controller = iconButton.StatesController!;
        AddTearDown(() => controller.Dispose());
        controller.AddListener(ValueChanged);

        tester.PumpWidget(new MaterialApp(home: new Center(child: iconButton)));

        Assert.Equal(new HashSet<WidgetState>(), controller.Value);
        Assert.Equal(0, count);

        Offset center = tester.GetCenter(Find.ByType<Icon>());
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
    }

    [Fact(DisplayName = "IconButton.filled statesController")]
    public void IconButtonFilledStatesController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(
            tester,
            IconButton.Filled(
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                statesController: new WidgetStatesController()));
    }

    [Fact(DisplayName = "IconButton.filledTonal statesController")]
    public void IconButtonFilledTonalStatesController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(
            tester,
            IconButton.FilledTonal(
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                statesController: new WidgetStatesController()));
    }

    [Fact(DisplayName = "IconButton.outlined statesController")]
    public void IconButtonOutlinedStatesController()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        TestStatesController(
            tester,
            IconButton.Outlined(
                onPressed: () => { },
                icon: new Icon(Icons.Add),
                statesController: new WidgetStatesController()));
    }

    [Fact(DisplayName = "IconButton does not crash at zero area")]
    public void IconButtonDoesNotCrashAtZeroArea()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new IconButton(
            onPressed: () => { },
            icon: new Icon(Icons.Add))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<IconButton>()));
    }

    private static Widget BuildM3EApp(Widget child, ThemeData? theme = null)
    {
        return new MaterialApp(
            theme: theme
                ?? new ThemeData(iconButtonTheme: new IconButtonThemeData(variant: StyleVariant.Material3Expressive)),
            home: new Scaffold(body: new Center(child: child)));
    }

    private static Finder M3eIconButtonMaterialFinder()
    {
        return Find.Descendant(of: Find.ByType<IconButton>(), matching: Find.ByType<Material.Material>());
    }

    private static Size M3eIconButtonMaterialSize(FrameworkDartTester tester)
    {
        return tester.GetSize(M3eIconButtonMaterialFinder());
    }

    [Fact(DisplayName = "equality")]
    public void Equality()
    {
        SetUp1();
        var a = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Standard,
            ShapeVariant: ButtonShapeVariant.Round));
        var b = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Standard,
            ShapeVariant: ButtonShapeVariant.Round));
        var c = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Large,
            IconButtonWidth: IconButtonWidthVariant.Wide,
            ShapeVariant: ButtonShapeVariant.Square));

        Assert.Equal(b, a);
        Assert.NotEqual(c, a);
    }

    [Fact(DisplayName = "hashCode")]
    public void HashCode()
    {
        SetUp1();
        var a = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Narrow,
            ShapeVariant: ButtonShapeVariant.Round));
        var b = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Narrow,
            ShapeVariant: ButtonShapeVariant.Round));

        Assert.Equal(b.GetHashCode(), a.GetHashCode());
    }

    [Fact(DisplayName = "lerp")]
    public void Lerp()
    {
        SetUp1();
        var a = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Small,
            IconButtonWidth: IconButtonWidthVariant.Narrow,
            ShapeVariant: ButtonShapeVariant.Round));
        var b = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Large,
            IconButtonWidth: IconButtonWidthVariant.Wide,
            ShapeVariant: ButtonShapeVariant.Square));

        Assert.Equal(ButtonSizeVariant.Small, IconButtonThemeData.Lerp(a, b, 0.0)?.Style?.SizeVariant);
        Assert.Equal(ButtonSizeVariant.Small, IconButtonThemeData.Lerp(a, b, 0.4)?.Style?.SizeVariant);
        Assert.Equal(ButtonSizeVariant.Large, IconButtonThemeData.Lerp(a, b, 0.5)?.Style?.SizeVariant);
        Assert.Equal(ButtonSizeVariant.Large, IconButtonThemeData.Lerp(a, b, 1.0)?.Style?.SizeVariant);
        Assert.Equal(IconButtonWidthVariant.Narrow, IconButtonThemeData.Lerp(a, b, 0.4)?.Style?.IconButtonWidth);
        Assert.Equal(IconButtonWidthVariant.Wide, IconButtonThemeData.Lerp(a, b, 0.5)?.Style?.IconButtonWidth);
        Assert.Equal(ButtonShapeVariant.Round, IconButtonThemeData.Lerp(a, b, 0.4)?.Style?.ShapeVariant);
        Assert.Equal(ButtonShapeVariant.Square, IconButtonThemeData.Lerp(a, b, 0.5)?.Style?.ShapeVariant);
    }

    [Fact(DisplayName = "IconButtonThemeData variant enables M3E defaults")]
    public void IconButtonThemeDataVariantEnablesM3EDefaults()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildM3EApp(child: new IconButton(
            onPressed: () => { },
            icon: new Icon(Icons.Add),
            style: new ButtonStyle(SizeVariant: ButtonSizeVariant.Medium))));

        Assert.Equal(new Size(56.0, 56.0), M3eIconButtonMaterialSize(tester));
        Assert.Equal(new Size(56.0, 56.0), tester.GetSize(Find.ByType<IconButton>()));
    }

    private sealed class MockOnPressedFunction
    {
        public int Called { get; set; } = 0;

        public void Handler()
        {
            Called++;
        }
    }

    private static Widget BuildAllVariants(
        bool enabled = true,
        bool useMaterial3 = true,
        Action<bool>? onHover = null,
        Action? onLongPress = null)
    {
        return new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            home: new Material.Material(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(children: [
                    new IconButton(
                        icon: new Icon(Icons.Favorite),
                        onPressed: enabled ? () => { } : null,
                        onHover: onHover,
                        onLongPress: onLongPress),
                    IconButton.Filled(
                        icon: new Icon(Icons.Add),
                        onPressed: enabled ? () => { } : null,
                        onHover: onHover,
                        onLongPress: onLongPress),
                    IconButton.FilledTonal(
                        icon: new Icon(Icons.Settings),
                        onPressed: enabled ? () => { } : null,
                        onHover: onHover,
                        onLongPress: onLongPress),
                    IconButton.Outlined(
                        icon: new Icon(Icons.Home),
                        onPressed: enabled ? () => { } : null,
                        onHover: onHover,
                        onLongPress: onLongPress)
                ]))));
    }

    private static Widget Wrap(Widget child, bool useMaterial3)
    {
        return useMaterial3
            ? new MaterialApp(
                theme: ThemeData.From(colorScheme: ColorScheme.Light()),
                home: new FocusTraversalGroup(
                    policy: new ReadingOrderTraversalPolicy(),
                    child: new Directionality(textDirection: TextDirection.Ltr, child: new Center(child: child))))
            : new FocusTraversalGroup(
                policy: new ReadingOrderTraversalPolicy(),
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Material.Material(child: new Center(child: child))));
    }

    private static TextStyle? IconStyle(FrameworkDartTester tester, IconData icon)
    {
        RichText iconRichText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByIcon(icon),
            matching: Find.ByType<RichText>()));
        return iconRichText.Text.Style;
    }

    [DebugOnlyFact(DisplayName = "debugFillProperties includes size variant, width, and shape variant")]
    public void DebugFillPropertiesIncludesSizeVariantWidthAndShapeVariant()
    {
        var data = new IconButtonThemeData(style: new ButtonStyle(
            SizeVariant: ButtonSizeVariant.Medium,
            IconButtonWidth: IconButtonWidthVariant.Wide,
            ShapeVariant: ButtonShapeVariant.Square));
        var builder = new DiagnosticPropertiesBuilder();
        data.DebugFillProperties(builder);

        List<string> descriptions = DescriptionOf(builder);

        Assert.Contains(descriptions, line => line.Contains("sizeVariant: medium"));
        Assert.Contains(descriptions, line => line.Contains("iconButtonWidth: wide"));
        Assert.Contains(descriptions, line => line.Contains("shapeVariant: square"));
    }
}
