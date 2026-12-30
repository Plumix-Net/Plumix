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

// Dart parity source: material_ui/test/floating_action_button_test.dart (material_ui 1.14.0).
// The 'Material 3 Expressive' group is in FloatingActionButtonM3EUpstreamDartParityTests.cs.

[Collection(SchedulerTestCollection.Name)]
public sealed class FloatingActionButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly ThemeData Material3Theme = new();

    private static readonly ThemeData Material2Theme = new(useMaterial3: false);

    [Fact(DisplayName = "Floating Action Button control test")]
    public void FloatingActionButtonControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FloatingActionButton(
                onPressed: () =>
                {
                    didPressButton = true;
                },
                child: new Icon(Icons.Add)))));

        Assert.False(didPressButton);
        tester.Tap(Find.ByType<Icon>());
        Assert.True(didPressButton);
    }

    [Fact(DisplayName = "Floating Action Button tooltip")]
    public void FloatingActionButtonTooltip()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: () => { },
            tooltip: "Add",
            child: new Icon(Icons.Add)))));

        tester.Tap(Find.ByType<Icon>());
        Finds.OneWidget(Find.ByTooltip("Add"));
    }

    [Fact(DisplayName = "Floating Action Button tooltip (no child)")]
    public void FloatingActionButtonTooltipNoChild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: () => { },
            tooltip: "Add"))));

        Finds.Nothing(Find.Text("Add"));

        // Test hover for tooltip.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Add"));

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Add"));

        // Test long press for tooltip.
        tester.LongPress(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Add"));
    }

    [Fact(DisplayName = "Floating Action Button tooltip reacts when disabled")]
    public void FloatingActionButtonTooltipReactsWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: null,
            tooltip: "Add"))));

        Finds.Nothing(Find.Text("Add"));

        // Test hover for tooltip.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        tester.PumpAndSettle();
        gesture.MoveTo(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Add"));

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Add"));

        // Test long press for tooltip.
        tester.LongPress(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();

        Finds.OneWidget(Find.Text("Add"));
    }

    [Fact(DisplayName = "Floating Action Button elevation when highlighted - effect")]
    public void FloatingActionButtonElevationWhenHighlightedEffect()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Material3Theme,
            home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: () => { }))));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<PhysicalShape>()),
            PointerDeviceKind.Touch);
        tester.Pump();
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: () => { },
            highlightElevation: 20.0))));
        tester.Pump();
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(20.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        gesture.Up();
        tester.Pump();
        Assert.Equal(20.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
    }

    [Fact(DisplayName = "Floating Action Button elevation when disabled - defaults")]
    public void FloatingActionButtonElevationWhenDisabledDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: null))));

        // Disabled elevation defaults to regular default elevation.
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
    }

    [Fact(DisplayName = "Floating Action Button elevation when disabled - override")]
    public void FloatingActionButtonElevationWhenDisabledOverride()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: null,
            disabledElevation: 0))));

        Assert.Equal(0.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
    }

    [Fact(DisplayName = "Floating Action Button elevation when disabled - effect")]
    public void FloatingActionButtonElevationWhenDisabledEffect()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: null))));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: null,
            disabledElevation: 3.0))));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(3.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: new FloatingActionButton(
            onPressed: () => { },
            disabledElevation: 3.0))));
        Assert.Equal(3.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
    }

    [Fact(DisplayName = "Floating Action Button states elevation")]
    public void FloatingActionButtonStatesElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(
            theme: Material3Theme,
            home: new Scaffold(body: FloatingActionButton.Extended(
                label: new Text("tooltip"),
                onPressed: () => { },
                focusNode: focusNode))));

        Finder fabFinder = Find.ByType<PhysicalShape>();
        PhysicalShape GetFABWidget(Finder finder) => tester.Widget<PhysicalShape>(finder);

        // Default, not disabled.
        Assert.Equal(6.0, GetFABWidget(fabFinder).Elevation);

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(6.0, GetFABWidget(fabFinder).Elevation);

        // Hovered.
        Offset center = tester.GetCenter(fabFinder);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(8.0, GetFABWidget(fabFinder).Elevation);

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        Assert.Equal(6.0, GetFABWidget(fabFinder).Elevation);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "FlatActionButton mini size is configurable by ThemeData.materialTapTargetSize")]
    public void FlatActionButtonMiniSizeIsConfigurableByThemeDataMaterialTapTargetSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key1 = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.Padded),
            child: new Scaffold(floatingActionButton: new FloatingActionButton(
                key: key1,
                mini: true,
                onPressed: null)))));

        Assert.Equal(new Size(48.0, 48.0), tester.GetSize(Find.ByKey(key1)));

        Key key2 = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap),
            child: new Scaffold(floatingActionButton: new FloatingActionButton(
                key: key2,
                mini: true,
                onPressed: null)))));

        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByKey(key2)));
    }

    [Fact(DisplayName = "FloatingActionButton.isExtended")]
    public void FloatingActionButtonIsExtended()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Material3Theme,
            home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: null))));

        Finder fabFinder = Find.ByType<FloatingActionButton>();

        FloatingActionButton GetFabWidget()
        {
            return tester.Widget<FloatingActionButton>(fabFinder);
        }

        Finder materialButtonFinder = Find.ByType<RawMaterialButton>();

        RawMaterialButton GetRawMaterialButtonWidget()
        {
            return tester.Widget<RawMaterialButton>(materialButtonFinder);
        }

        Assert.False(GetFabWidget().IsExtended);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            GetRawMaterialButtonWidget().Shape);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
            label: new SizedBox(width: 100.0, child: new Text("label")),
            icon: new Icon(Icons.Android),
            onPressed: null))));

        Assert.True(GetFabWidget().IsExtended);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            GetRawMaterialButtonWidget().Shape);
        Finds.OneWidget(Find.Text("label"));
        Finds.OneWidget(Find.ByType<Icon>());

        // Verify that the widget's height is 56 and that its internal
        /// horizontal layout is: 16 icon 8 label 20
        Assert.Equal(56.0, tester.GetSize(fabFinder).Height);

        double fabLeft = tester.GetTopLeft(fabFinder).Dx;
        double fabRight = tester.GetTopRight(fabFinder).Dx;
        double iconLeft = tester.GetTopLeft(Find.ByType<Icon>()).Dx;
        double iconRight = tester.GetTopRight(Find.ByType<Icon>()).Dx;
        double labelLeft = tester.GetTopLeft(Find.Text("label")).Dx;
        double labelRight = tester.GetTopRight(Find.Text("label")).Dx;
        Assert.Equal(16.0, iconLeft - fabLeft);
        Assert.Equal(8.0, labelLeft - iconRight);
        Assert.Equal(20.0, fabRight - labelRight);

        // The overall width of the button is:
        // 168 = 16 + 24(icon) + 8 + 100(label) + 20
        Assert.Equal(24.0, tester.GetSize(Find.ByType<Icon>()).Width);
        Assert.Equal(100.0, tester.GetSize(Find.Text("label")).Width);
        Assert.Equal(168.0, tester.GetSize(fabFinder).Width);
    }

    [Fact(DisplayName = "FloatingActionButton.isExtended (without icon)")]
    public void FloatingActionButtonIsExtendedWithoutIcon()
    {
        using FrameworkDartTester tester = CreateTester();
        Finder fabFinder = Find.ByType<FloatingActionButton>();

        FloatingActionButton GetFabWidget()
        {
            return tester.Widget<FloatingActionButton>(fabFinder);
        }

        Finder materialButtonFinder = Find.ByType<RawMaterialButton>();

        RawMaterialButton GetRawMaterialButtonWidget()
        {
            return tester.Widget<RawMaterialButton>(materialButtonFinder);
        }

        tester.PumpWidget(new MaterialApp(
            theme: Material3Theme,
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                label: new SizedBox(width: 100.0, child: new Text("label")),
                onPressed: null))));

        Assert.True(GetFabWidget().IsExtended);
        Assert.Equal(
            new RoundedRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(16.0))),
            GetRawMaterialButtonWidget().Shape);
        Finds.OneWidget(Find.Text("label"));
        Finds.Nothing(Find.ByType<Icon>());

        // Verify that the widget's height is 56 and that its internal
        /// horizontal layout is: 20 label 20
        Assert.Equal(56.0, tester.GetSize(fabFinder).Height);

        double fabLeft = tester.GetTopLeft(fabFinder).Dx;
        double fabRight = tester.GetTopRight(fabFinder).Dx;
        double labelLeft = tester.GetTopLeft(Find.Text("label")).Dx;
        double labelRight = tester.GetTopRight(Find.Text("label")).Dx;
        Assert.Equal(20.0, labelLeft - fabLeft);
        Assert.Equal(20.0, fabRight - labelRight);

        // The overall width of the button is:
        // 140 = 20 + 100(label) + 20
        Assert.Equal(100.0, tester.GetSize(Find.Text("label")).Width);
        Assert.Equal(140.0, tester.GetSize(fabFinder).Width);
    }

    [Fact(DisplayName = "Floating Action Button heroTag")]
    public void FloatingActionButtonHeroTag()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext theContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Builder(builder: context =>
            {
                theContext = context;
                return new FloatingActionButton(heroTag: 1, onPressed: null);
            }),
            floatingActionButton: new FloatingActionButton(heroTag: 2, onPressed: null))));
        Navigator.Push(
            theContext,
            new PageRouteBuilder(pageBuilder: (_, _, _) =>
            {
                return new Placeholder();
            }));
        // this would fail if heroTag was the same on both FloatingActionButtons (see below).
        tester.Pump();
    }

    [DebugOnlyFact(DisplayName = "Floating Action Button heroTag - with duplicate")]
    public void FloatingActionButtonHeroTagWithDuplicate()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext theContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Builder(builder: context =>
            {
                theContext = context;
                return new FloatingActionButton(onPressed: null);
            }),
            floatingActionButton: new FloatingActionButton(onPressed: null))));
        Navigator.Push(
            theContext,
            new PageRouteBuilder(pageBuilder: (_, _, _) =>
            {
                return new Placeholder();
            }));
        tester.Pump();
        Assert.Contains("FloatingActionButton", tester.TakeException()!.ToString());
    }

    [DebugOnlyFact(DisplayName = "Floating Action Button heroTag - with duplicate")]
    public void FloatingActionButtonHeroTagWithDuplicate2()
    {
        using FrameworkDartTester tester = CreateTester();
        BuildContext theContext = null!;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Builder(builder: context =>
            {
                theContext = context;
                return new FloatingActionButton(heroTag: "xyzzy", onPressed: null);
            }),
            floatingActionButton: new FloatingActionButton(heroTag: "xyzzy", onPressed: null))));
        Navigator.Push(
            theContext,
            new PageRouteBuilder(pageBuilder: (_, _, _) =>
            {
                return new Placeholder();
            }));
        tester.Pump();
        Assert.Contains("xyzzy", tester.TakeException()!.ToString());
    }

    [Fact(DisplayName = "Floating Action Button semantics (enabled)")]
    public void FloatingActionButtonSemanticsEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FloatingActionButton(
                onPressed: () => { },
                child: new Icon(Icons.Add, semanticLabel: "Add")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(
                    label: "Add",
                    flags: SemanticsFlags.HasEnabledState
                    | SemanticsFlags.IsButton
                    | SemanticsFlags.IsEnabled
                    | SemanticsFlags.IsFocusable,
                    actions: SemanticsActions.Tap | SemanticsActions.Focus)
            ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Floating Action Button semantics (disabled)")]
    public void FloatingActionButtonSemanticsDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FloatingActionButton(
                onPressed: null,
                child: new Icon(Icons.Add, semanticLabel: "Add")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(label: "Add", flags: SemanticsFlags.IsButton | SemanticsFlags.HasEnabledState)
            ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Can find FloatingActionButton semantics")]
    public void CanFindFloatingActionButtonSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new FloatingActionButton(onPressed: () => { })));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<FloatingActionButton>()),
            MatchesSemantics(
                hasTapAction: true,
                hasFocusAction: true,
                hasEnabledState: true,
                isButton: true,
                isEnabled: true,
                isFocusable: true));
    }

    [Fact(DisplayName = "extended FAB does not show label when isExtended is false")]
    public void ExtendedFABDoesNotShowLabelWhenIsExtendedIsFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: FloatingActionButton.Extended(
                isExtended: false,
                label: new Text("", key: labelKey),
                icon: new Icon(Icons.Add, key: iconKey),
                onPressed: () => { })));

        // Verify that Icon is present and label is not.
        Finds.OneWidget(Find.ByKey(iconKey));
        Finds.Nothing(Find.ByKey(labelKey));
    }

    [Fact(DisplayName = "FloatingActionButton.small configures correct size")]
    public void FloatingActionButtonSmallConfiguresCorrectSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: FloatingActionButton.Small(
            key: key,
            materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            onPressed: null))));

        Assert.Equal(new Size(40.0, 40.0), tester.GetSize(Find.ByKey(key)));
    }

    [Fact(DisplayName = "FloatingActionButton.large configures correct size")]
    public void FloatingActionButtonLargeConfiguresCorrectSize()
    {
        using FrameworkDartTester tester = CreateTester();
        Key key = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: FloatingActionButton.Large(
            key: key,
            onPressed: null))));

        Assert.Equal(new Size(96.0, 96.0), tester.GetSize(Find.ByKey(key)));
    }

    [Fact(DisplayName = "FloatingActionButton.extended can customize spacing")]
    public void FloatingActionButtonExtendedCanCustomizeSpacing()
    {
        using FrameworkDartTester tester = CreateTester();
        var iconKey = new ValueKey<string>("icon");
        var labelKey = new ValueKey<string>("label");
        double spacing = 33.0;
        var padding = EdgeInsetsDirectional.Only(start: 5.0, end: 6.0);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
            label: new Text("", key: labelKey),
            icon: new Icon(Icons.Add, key: iconKey),
            extendedIconLabelSpacing: spacing,
            extendedPadding: padding,
            onPressed: () => { }))));

        Assert.Equal(
            spacing,
            tester.GetTopLeft(Find.ByKey(labelKey)).Dx - tester.GetTopRight(Find.ByKey(iconKey)).Dx);
        Assert.Equal(
            padding.Start,
            tester.GetTopLeft(Find.ByKey(iconKey)).Dx - tester.GetTopLeft(Find.ByType<FloatingActionButton>()).Dx);
        Assert.Equal(
            padding.End,
            tester.GetTopRight(Find.ByType<FloatingActionButton>()).Dx - tester.GetTopRight(Find.ByKey(labelKey)).Dx);
    }

    [Fact(DisplayName = "FloatingActionButton.extended can customize text style")]
    public void FloatingActionButtonExtendedCanCustomizeTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        var labelKey = new ValueKey<string>("label");
        var style = new TextStyle(LetterSpacing: 2.0);

        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                label: new Text("", key: labelKey),
                icon: new Icon(Icons.Add),
                extendedTextStyle: style,
                onPressed: () => { }))));

        RawMaterialButton rawMaterialButton = tester.Widget<RawMaterialButton>(Find.Descendant(
            of: Find.ByType<FloatingActionButton>(),
            matching: Find.ByType<RawMaterialButton>()));
        // The color comes from the default color scheme's onSecondary value.
        Assert.Equal(style.CopyWith(color: new Color(0xffffffff)), rawMaterialButton.TextStyle);
    }

    // These tests are only relevant for Material 2. Once Material 2
    // support is deprecated and the APIs are removed, these tests
    // can be deleted.
    [Fact(DisplayName = "Floating Action Button elevation when highlighted - effect")]
    public void FloatingActionButtonElevationWhenHighlightedEffect2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: () => { }))));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<PhysicalShape>()),
            PointerDeviceKind.Touch);
        tester.Pump();
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(12.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(floatingActionButton: new FloatingActionButton(
                onPressed: () => { },
                highlightElevation: 20.0))));
        tester.Pump();
        Assert.Equal(12.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(20.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        gesture.Up();
        tester.Pump();
        Assert.Equal(20.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(6.0, tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation);
    }

    [Fact(DisplayName = "Floating Action Button states elevation")]
    public void FloatingActionButtonStatesElevation2()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();

        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(body: FloatingActionButton.Extended(
                label: new Text("tooltip"),
                onPressed: () => { },
                focusNode: focusNode))));

        Finder fabFinder = Find.ByType<PhysicalShape>();
        PhysicalShape GetFABWidget(Finder finder) => tester.Widget<PhysicalShape>(finder);

        // Default, not disabled.
        Assert.Equal(6.0, GetFABWidget(fabFinder).Elevation);

        // Focused.
        focusNode.RequestFocus();
        tester.PumpAndSettle();
        Assert.Equal(6.0, GetFABWidget(fabFinder).Elevation);

        // Hovered.
        Offset center = tester.GetCenter(fabFinder);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(center);
        tester.PumpAndSettle();
        Assert.Equal(8.0, GetFABWidget(fabFinder).Elevation);

        // Highlighted (pressed).
        gesture.Down(center);
        tester.Pump(); // Start the splash and highlight animations.
        tester.Pump(Ms(800)); // Wait for splash and highlight to be well under way.
        Assert.Equal(12.0, GetFABWidget(fabFinder).Elevation);

        focusNode.Dispose();
    }

    [Fact(DisplayName = "FloatingActionButton.isExtended")]
    public void FloatingActionButtonIsExtended2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(floatingActionButton: new FloatingActionButton(onPressed: null))));

        Finder fabFinder = Find.ByType<FloatingActionButton>();

        FloatingActionButton GetFabWidget()
        {
            return tester.Widget<FloatingActionButton>(fabFinder);
        }

        Finder materialButtonFinder = Find.ByType<RawMaterialButton>();

        RawMaterialButton GetRawMaterialButtonWidget()
        {
            return tester.Widget<RawMaterialButton>(materialButtonFinder);
        }

        Assert.False(GetFabWidget().IsExtended);
        Assert.Equal(new CircleBorder(), GetRawMaterialButtonWidget().Shape);

        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                label: new SizedBox(width: 100.0, child: new Text("label")),
                icon: new Icon(Icons.Android),
                onPressed: null))));

        Assert.True(GetFabWidget().IsExtended);
        Assert.Equal(new StadiumBorder(), GetRawMaterialButtonWidget().Shape);
        Finds.OneWidget(Find.Text("label"));
        Finds.OneWidget(Find.ByType<Icon>());

        // Verify that the widget's height is 48 and that its internal
        /// horizontal layout is: 16 icon 8 label 20
        Assert.Equal(48.0, tester.GetSize(fabFinder).Height);

        double fabLeft = tester.GetTopLeft(fabFinder).Dx;
        double fabRight = tester.GetTopRight(fabFinder).Dx;
        double iconLeft = tester.GetTopLeft(Find.ByType<Icon>()).Dx;
        double iconRight = tester.GetTopRight(Find.ByType<Icon>()).Dx;
        double labelLeft = tester.GetTopLeft(Find.Text("label")).Dx;
        double labelRight = tester.GetTopRight(Find.Text("label")).Dx;
        Assert.Equal(16.0, iconLeft - fabLeft);
        Assert.Equal(8.0, labelLeft - iconRight);
        Assert.Equal(20.0, fabRight - labelRight);

        // The overall width of the button is:
        // 168 = 16 + 24(icon) + 8 + 100(label) + 20
        Assert.Equal(24.0, tester.GetSize(Find.ByType<Icon>()).Width);
        Assert.Equal(100.0, tester.GetSize(Find.Text("label")).Width);
        Assert.Equal(168.0, tester.GetSize(fabFinder).Width);
    }

    [Fact(DisplayName = "FloatingActionButton.isExtended (without icon)")]
    public void FloatingActionButtonIsExtendedWithoutIcon2()
    {
        using FrameworkDartTester tester = CreateTester();
        Finder fabFinder = Find.ByType<FloatingActionButton>();

        FloatingActionButton GetFabWidget()
        {
            return tester.Widget<FloatingActionButton>(fabFinder);
        }

        Finder materialButtonFinder = Find.ByType<RawMaterialButton>();

        RawMaterialButton GetRawMaterialButtonWidget()
        {
            return tester.Widget<RawMaterialButton>(materialButtonFinder);
        }

        tester.PumpWidget(new MaterialApp(
            theme: Material2Theme,
            home: new Scaffold(floatingActionButton: FloatingActionButton.Extended(
                label: new SizedBox(width: 100.0, child: new Text("label")),
                onPressed: null))));

        Assert.True(GetFabWidget().IsExtended);
        Assert.Equal(new StadiumBorder(), GetRawMaterialButtonWidget().Shape);
        Finds.OneWidget(Find.Text("label"));
        Finds.Nothing(Find.ByType<Icon>());

        // Verify that the widget's height is 48 and that its internal
        /// horizontal layout is: 20 label 20
        Assert.Equal(48.0, tester.GetSize(fabFinder).Height);

        double fabLeft = tester.GetTopLeft(fabFinder).Dx;
        double fabRight = tester.GetTopRight(fabFinder).Dx;
        double labelLeft = tester.GetTopLeft(Find.Text("label")).Dx;
        double labelRight = tester.GetTopRight(Find.Text("label")).Dx;
        Assert.Equal(20.0, labelLeft - fabLeft);
        Assert.Equal(20.0, fabRight - labelRight);

        // The overall width of the button is:
        // 140 = 20 + 100(label) + 20
        Assert.Equal(100.0, tester.GetSize(Find.Text("label")).Width);
        Assert.Equal(140.0, tester.GetSize(fabFinder).Width);
    }

    private FeedbackTester _feedback = new();

    private void SetUp1()
    {
        _feedback = new FeedbackTester();
    }

    private void TearDown2()
    {
        _feedback.Dispose();
    }

    [Fact(DisplayName = "FloatingActionButton with enabled feedback")]
    public void FloatingActionButtonWithEnabledFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedback = true;

        tester.PumpWidget(new MaterialApp(home: new FloatingActionButton(
            onPressed: () => { },
            enableFeedback: enableFeedback,
            child: new Icon(Icons.AccessAlarm))));

        tester.Tap(Find.ByType<RawMaterialButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "FloatingActionButton with disabled feedback")]
    public void FloatingActionButtonWithDisabledFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedback = false;

        tester.PumpWidget(new MaterialApp(home: new FloatingActionButton(
            onPressed: () => { },
            enableFeedback: enableFeedback,
            child: new Icon(Icons.AccessAlarm))));

        tester.Tap(Find.ByType<RawMaterialButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "FloatingActionButton with enabled feedback by default")]
    public void FloatingActionButtonWithEnabledFeedbackByDefault()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new FloatingActionButton(
            onPressed: () => { },
            child: new Icon(Icons.AccessAlarm))));

        tester.Tap(Find.ByType<RawMaterialButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "FloatingActionButton with disabled feedback using FloatingActionButtonTheme")]
    public void FloatingActionButtonWithDisabledFeedbackUsingFloatingActionButtonTheme()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedbackTheme = false;
        var theme = new ThemeData(
            floatingActionButtonTheme: new FloatingActionButtonThemeData(EnableFeedback: enableFeedbackTheme));

        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: theme,
            child: new FloatingActionButton(onPressed: () => { }, child: new Icon(Icons.AccessAlarm)))));

        tester.Tap(Find.ByType<RawMaterialButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName =
        "FloatingActionButton.enableFeedback is overridden by FloatingActionButtonThemeData.enableFeedback")]
    public void FloatingActionButtonEnableFeedbackIsOverriddenByFloatingActionButtonThemeDataEnableFeedbac()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedbackTheme = false;
        bool enableFeedback = true;
        var theme = new ThemeData(
            floatingActionButtonTheme: new FloatingActionButtonThemeData(EnableFeedback: enableFeedbackTheme));

        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: theme,
            child: new FloatingActionButton(
                enableFeedback: enableFeedback,
                onPressed: () => { },
                child: new Icon(Icons.AccessAlarm)))));

        tester.Tap(Find.ByType<RawMaterialButton>());
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }
}
