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

// Dart parity source: material_ui/test/raw_material_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class RawMaterialButtonUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "RawMaterialButton responds when tapped")]
    public void RawMaterialButtonRespondsWhenTapped()
    {
        using FrameworkDartTester tester = CreateTester();
        bool pressed = false;
        var splashColor = new Color(0xff00ff00);
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new RawMaterialButton(
                    splashColor: splashColor,
                    onPressed: () =>
                    {
                        pressed = true;
                    },
                    child: new Text("BUTTON"))))));

        tester.Tap(Find.Text("BUTTON"));
        tester.Pump(Ms(10));

        var splash = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        PaintAssert.Paints(splash, PaintPattern.Paints.Circle(color: splashColor));

        tester.PumpAndSettle();

        Assert.True(pressed);
    }

    [Fact(DisplayName = "RawMaterialButton responds to shortcut when activated")]
    public void RawMaterialButtonRespondsToShortcutWhenActivated()
    {
        using FrameworkDartTester tester = CreateTester();
        bool pressed = false;
        var focusNode = new FocusNode(debugLabel: "Test Button");
        var splashColor = new Color(0xff00ff00);
        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Shortcuts(
                shortcuts: new Dictionary<ShortcutActivator, Intent>
                {
                    [new SingleActivator(LogicalKeyboardKey.Enter)] = new ActivateIntent(),
                    [new SingleActivator(LogicalKeyboardKey.Space)] = new ActivateIntent()
                },
                child: new Directionality(
                    textDirection: TextDirection.Ltr,
                    child: new Center(child: new RawMaterialButton(
                        splashColor: splashColor,
                        focusNode: focusNode,
                        onPressed: () =>
                        {
                            pressed = true;
                        },
                        child: new Text("BUTTON")))))));

        focusNode.RequestFocus();
        tester.Pump();

        // Web doesn't react to enter, just space.
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump(Ms(10));

        var splash = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        PaintAssert.Paints(splash, PaintPattern.Paints.Circle(color: splashColor));

        tester.PumpAndSettle();

        Assert.True(pressed);

        pressed = false;
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();

        Assert.True(pressed);

        pressed = false;
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.Pump(Ms(10));

        splash = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        PaintAssert.Paints(splash, PaintPattern.Paints.Circle(color: splashColor));

        tester.PumpAndSettle();

        Assert.True(pressed);

        pressed = false;
        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.PumpAndSettle();

        Assert.True(pressed);
        focusNode.Dispose();
    }

    [Fact(DisplayName = "materialTapTargetSize.padded expands hit test area")]
    public void MaterialTapTargetSizePaddedExpandsHitTestArea()
    {
        using FrameworkDartTester tester = CreateTester();
        int pressed = 0;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RawMaterialButton(
                onPressed: () =>
                {
                    pressed++;
                },
                constraints: BoxConstraints.Tight(new Size(10.0, 10.0)),
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                child: new Text("+"))));

        tester.TapAt(new Offset(40.0, 400.0));

        Assert.Equal(1, pressed);
    }

    [Fact(DisplayName = "materialTapTargetSize.padded expands semantics area")]
    public void MaterialTapTargetSizePaddedExpandsSemanticsArea()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new RawMaterialButton(
                onPressed: () => { },
                constraints: BoxConstraints.Tight(new Size(10.0, 10.0)),
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                child: new Text("+")))));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<RawMaterialButton>()),
            MatchesSemantics(
                hasEnabledState: true,
                isButton: true,
                isEnabled: true,
                isFocusable: true,
                hasTapAction: true,
                hasFocusAction: true,
                label: "+",
                textDirection: TextDirection.Ltr,
                size: new Size(48.0, 48.0)));

        handle.Dispose();
    }

    [Fact(DisplayName = "Ink splash from center tap originates in correct location")]
    public void InkSplashFromCenterTapOriginatesInCorrectLocation()
    {
        using FrameworkDartTester tester = CreateTester();
        var highlightColor = new Color(0xAAFF0000);
        var splashColor = new Color(0xAA0000FF);
        var fillColor = new Color(0xFFEF5350);

        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new RawMaterialButton(
                    materialTapTargetSize: MaterialTapTargetSize.Padded,
                    onPressed: () => { },
                    fillColor: fillColor,
                    highlightColor: highlightColor,
                    splashColor: splashColor,
                    child: new SizedBox())))));

        Offset center = tester.GetCenter(Find.ByType<InkWell>());
        TestGesture gesture = tester.StartGesture(center, PointerDeviceKind.Touch);
        tester.Pump(); // start gesture
        tester.Pump(Ms(200)); // wait for splash to be well under way

        var box = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        // centered in material button.
        PaintAssert.Paints(box, PaintPattern.Paints.Circle(x: 44.0, y: 18.0, color: splashColor));
        gesture.Up();
    }

    [Fact(DisplayName = "Ink splash from tap above material originates in correct location")]
    public void InkSplashFromTapAboveMaterialOriginatesInCorrectLocation()
    {
        using FrameworkDartTester tester = CreateTester();
        var highlightColor = new Color(0xAAFF0000);
        var splashColor = new Color(0xAA0000FF);
        var fillColor = new Color(0xFFEF5350);

        tester.PumpWidget(new Theme(
            data: new ThemeData(useMaterial3: false),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new RawMaterialButton(
                    materialTapTargetSize: MaterialTapTargetSize.Padded,
                    onPressed: () => { },
                    fillColor: fillColor,
                    highlightColor: highlightColor,
                    splashColor: splashColor,
                    child: new SizedBox())))));

        Offset top = tester.GetRect(Find.ByType<InkWell>()).TopCenter;
        TestGesture gesture = tester.StartGesture(top, PointerDeviceKind.Touch);
        tester.Pump(); // start gesture
        tester.Pump(Ms(200)); // wait for splash to be well under way
        var box = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        // paints above material
        PaintAssert.Paints(box, PaintPattern.Paints.Circle(x: 44.0, y: 0.0, color: splashColor));
        gesture.Up();
    }

    [Fact(DisplayName = "off-center child is hit testable")]
    public void OffCenterChildIsHitTestable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Column(children: [
            new RawMaterialButton(
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                onPressed: () => { },
                child: SizedBox.Square(
                    dimension: 400.0,
                    child: new Column(
                        mainAxisAlignment: MainAxisAlignment.End,
                        children: [new SizedBox(height: 50.0, width: 400.0, child: new Text("Material"))])))
        ])));
        Finds.OneWidget(Find.Text("Material").HitTestable());
    }

    [Fact(DisplayName = "smaller child is hit testable")]
    public void SmallerChildIsHitTestable()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        tester.PumpWidget(new MaterialApp(home: new Column(children: [
            new RawMaterialButton(
                materialTapTargetSize: MaterialTapTargetSize.Padded,
                onPressed: () => { },
                child: new SizedBox(
                    key: key,
                    width: 8.0,
                    height: 8.0,
                    child: new Container(color: new Color(0xFFAABBCC))))
        ])));
        Finds.OneWidget(Find.ByKey(key).HitTestable());
    }

    [Fact(DisplayName = "RawMaterialButton can be expanded by parent constraints")]
    public void RawMaterialButtonCanBeExpandedByParentConstraints()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        tester.PumpWidget(new MaterialApp(home: new Column(
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            children: [new RawMaterialButton(key: key, onPressed: () => { }, child: new SizedBox())])));

        Assert.Equal(new Size(800.0, 48.0), tester.GetSize(Find.ByKey(key)));
    }

    [Fact(DisplayName = "RawMaterialButton handles focus")]
    public void RawMaterialButtonHandlesFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "Button Focus");
        var key = new ValueKey<string>("test");
        var focusColor = new Color(0xff00ff00);

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        tester.PumpWidget(new MaterialApp(home: new Center(child: new RawMaterialButton(
            key: key,
            focusNode: focusNode,
            focusColor: focusColor,
            onPressed: () => { },
            child: new Container(width: 100, height: 100, color: new Color(0xffff0000))))));
        var box = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        PaintAssert.DoesNotPaint(box, PaintPattern.Paints.Rect(color: focusColor));

        focusNode.RequestFocus();
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        PaintAssert.Paints(box, PaintPattern.Paints.Rect(color: focusColor));
        focusNode.Dispose();
    }

    [Fact(DisplayName = "RawMaterialButton loses focus when disabled.")]
    public void RawMaterialButtonLosesFocusWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "RawMaterialButton");
        tester.PumpWidget(new MaterialApp(home: new Center(child: new RawMaterialButton(
            autofocus: true,
            focusNode: focusNode,
            onPressed: () => { },
            child: new Container(width: 100, height: 100, color: new Color(0xffff0000))))));

        tester.Pump();
        Assert.True(focusNode.HasPrimaryFocus);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new RawMaterialButton(
            focusNode: focusNode,
            onPressed: null,
            child: new Container(width: 100, height: 100, color: new Color(0xffff0000))))));

        tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);
        focusNode.Dispose();
    }

    [Fact(DisplayName = "Disabled RawMaterialButton can't be traversed to.")]
    public void DisabledRawMaterialButtonCanTBeTraversedTo()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode1 = new FocusNode(debugLabel: $"{typeof(RawMaterialButton)} 1");
        var focusNode2 = new FocusNode(debugLabel: $"{typeof(RawMaterialButton)} 2");

        tester.PumpWidget(new MaterialApp(home: new FocusScope(child: new Center(child: new Column(children: [
            new RawMaterialButton(
                autofocus: true,
                focusNode: focusNode1,
                onPressed: () => { },
                child: new Container(width: 100, height: 100, color: new Color(0xffff0000))),
            new RawMaterialButton(
                autofocus: true,
                focusNode: focusNode2,
                onPressed: null,
                child: new Container(width: 100, height: 100, color: new Color(0xffff0000)))
        ])))));
        tester.Pump();

        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        Assert.False(focusNode1.NextFocus());
        tester.Pump();

        Assert.True(focusNode1.HasPrimaryFocus);
        Assert.False(focusNode2.HasPrimaryFocus);

        focusNode1.Dispose();
        focusNode2.Dispose();
    }

    [Fact(DisplayName = "RawMaterialButton handles hover")]
    public void RawMaterialButtonHandlesHover()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        var hoverColor = new Color(0xff00ff00);

        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        tester.PumpWidget(new MaterialApp(home: new Center(child: new RawMaterialButton(
            key: key,
            hoverColor: hoverColor,
            hoverElevation: 10.5,
            onPressed: () => { },
            child: new Container(width: 100, height: 100, color: new Color(0xffff0000))))));
        var box = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        PaintAssert.DoesNotPaint(box, PaintPattern.Paints.Rect(color: hoverColor));

        gesture.MoveTo(tester.GetCenter(Find.ByType<RawMaterialButton>()));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));

        PaintAssert.Paints(box, PaintPattern.Paints.Rect(color: hoverColor));
    }

    [Fact(DisplayName = "RawMaterialButton onPressed and onLongPress callbacks are correctly called when non-null")]
    public void RawMaterialButtonOnPressedAndOnLongPressCallbacksAreCorrectlyCalledWhenNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        bool wasPressed = default;
        Finder rawMaterialButton = null!;

        Widget BuildFrame(Action? onPressed = null, Action? onLongPress = null)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new RawMaterialButton(
                    onPressed: onPressed,
                    onLongPress: onLongPress,
                    child: new Text("button")));
        }

        // onPressed not null, onLongPress null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onPressed: () =>
        {
            wasPressed = true;
        }));
        rawMaterialButton = Find.ByType<RawMaterialButton>();
        Assert.True(tester.Widget<RawMaterialButton>(rawMaterialButton).Enabled);
        tester.Tap(rawMaterialButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress not null.
        wasPressed = false;
        tester.PumpWidget(BuildFrame(onLongPress: () =>
        {
            wasPressed = true;
        }));
        rawMaterialButton = Find.ByType<RawMaterialButton>();
        Assert.True(tester.Widget<RawMaterialButton>(rawMaterialButton).Enabled);
        tester.LongPress(rawMaterialButton);
        Assert.True(wasPressed);

        // onPressed null, onLongPress null.
        tester.PumpWidget(BuildFrame());
        rawMaterialButton = Find.ByType<RawMaterialButton>();
        Assert.False(tester.Widget<RawMaterialButton>(rawMaterialButton).Enabled);
    }

    [Fact(DisplayName = "RawMaterialButton onPressed and onLongPress callbacks are distinctly recognized")]
    public void RawMaterialButtonOnPressedAndOnLongPressCallbacksAreDistinctlyRecognized()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didPressButton = false;
        bool didLongPressButton = false;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RawMaterialButton(
                onPressed: () =>
                {
                    didPressButton = true;
                },
                onLongPress: () =>
                {
                    didLongPressButton = true;
                },
                child: new Text("button"))));

        Finder rawMaterialButton = Find.ByType<RawMaterialButton>();
        Assert.True(tester.Widget<RawMaterialButton>(rawMaterialButton).Enabled);

        Assert.False(didPressButton);
        tester.Tap(rawMaterialButton);
        Assert.True(didPressButton);

        Assert.False(didLongPressButton);
        tester.LongPress(rawMaterialButton);
        Assert.True(didLongPressButton);
    }

    [Fact(DisplayName = "RawMaterialButton responds to density changes.")]
    public void RawMaterialButtonRespondsToDensityChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("test");
        var childKey = new ValueKey<string>("test child");

        void BuildTest(VisualDensity visualDensity, bool useText = false)
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: false),
                home: new Directionality(
                    textDirection: TextDirection.Rtl,
                    child: new Center(child: new RawMaterialButton(
                        visualDensity: visualDensity,
                        key: key,
                        onPressed: () => { },
                        child: useText
                            ? new Text("Text", key: childKey)
                            : new Container(
                                key: childKey,
                                width: 100,
                                height: 100,
                                color: new Color(0xffff0000)))))));
        }

        BuildTest(VisualDensity.Standard);
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(key));
        Rect childRect = tester.GetRect(Find.ByKey(childKey));
        tester.PumpAndSettle();
        Assert.Equal(new Size(100, 100), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0));
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(124, 124), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0));
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(100, 100), box.Size);
        Assert.Equal(Rect.FromLTRB(350, 250, 450, 350), childRect);

        BuildTest(VisualDensity.Standard, useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(88, 48), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);

        BuildTest(new VisualDensity(horizontal: 3.0, vertical: 3.0), useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(100, 60), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);

        BuildTest(new VisualDensity(horizontal: -3.0, vertical: -3.0), useText: true);
        tester.PumpAndSettle();
        childRect = tester.GetRect(Find.ByKey(childKey));
        Assert.Equal(new Size(76, 36), box.Size);
        Assert.Equal(Rect.FromLTRB(372.0, 293.0, 428.0, 307.0), childRect);
    }

    [DebugOnlyFact(DisplayName = "RawMaterialButton changes mouse cursor as expected when hovered")]
    public void RawMaterialButtonChangesMouseCursorAsExpectedWhenHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new RawMaterialButton(onPressed: () => { }, mouseCursor: SystemMouseCursors.Text))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Text,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new RawMaterialButton(onPressed: () => { }))));

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        // Test default cursor when disabled
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MouseRegion(
                cursor: SystemMouseCursors.Forbidden,
                child: new RawMaterialButton(onPressed: null))));

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "RawMaterialButton does not crash at zero area")]
    public void RawMaterialButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Center(child: SizedBox.Shrink(child: new RawMaterialButton(onPressed: () => { })))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RawMaterialButton>()));
    }
}
