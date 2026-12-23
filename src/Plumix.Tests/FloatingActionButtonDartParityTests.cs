using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/floating_action_button_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class FloatingActionButtonDartParityTests
{
    private static readonly TimeSpan OneSecond = TimeSpan.FromSeconds(1);

    private static Widget App(Widget button, bool useMaterial3 = true) => new MaterialApp(
        theme: new ThemeData(useMaterial3: useMaterial3),
        home: new Scaffold(floatingActionButton: button));

    private static double Elevation(FrameworkDartTester tester) =>
        tester.Widget<PhysicalShape>(Find.ByType<PhysicalShape>()).Elevation;

    private static Offset RightEdgeOfFab(FrameworkDartTester tester)
    {
        Rect rect = tester.GetRect(Find.ByType<FloatingActionButton>());
        return new Offset(rect.Right - 1.0, rect.Center.Dy);
    }

    [Fact]
    public void ControlTest()
    {
        using var tester = new FrameworkDartTester();
        bool pressed = false;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FloatingActionButton(
                onPressed: () => pressed = true,
                child: new Icon(Icons.Add)))));
        Assert.False(pressed);
        tester.Tap(Find.ByType<Icon>());
        Assert.True(pressed);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TooltipOnLongPressAtTheButtonEdge(bool withChild)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new FloatingActionButton(
            onPressed: () => { },
            tooltip: "Add",
            child: withChild ? new Icon(Icons.Add) : null)));
        Finds.OneWidget(Find.ByTooltip("Add"));
        Finds.Nothing(Find.Text("Add"));
        tester.LongPressAt(RightEdgeOfFab(tester));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Add"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TooltipWithoutChild(bool enabled)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new FloatingActionButton(
            onPressed: enabled ? () => { } : null,
            tooltip: "Add")));
        Finds.Nothing(Find.Text("Add"));

        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<FloatingActionButton>()));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Add"));

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Add"));

        tester.LongPress(Find.ByType<FloatingActionButton>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Add"));
        gesture.RemovePointer();
    }

    [Theory]
    [InlineData(true, 6.0)]
    [InlineData(false, 12.0)]
    public void ElevationWhenHighlighted(bool useMaterial3, double highlighted)
    {
        using var tester = new FrameworkDartTester();

        void Expect(double before, double after)
        {
            tester.Pump();
            Assert.Equal(before, Elevation(tester));
            tester.Pump(OneSecond);
            Assert.Equal(after, Elevation(tester));
        }

        tester.PumpWidget(App(new FloatingActionButton(onPressed: () => { }), useMaterial3));
        Assert.Equal(6.0, Elevation(tester));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<PhysicalShape>()),
            PointerDeviceKind.Touch);
        Expect(6.0, highlighted);
        tester.PumpWidget(App(
            new FloatingActionButton(onPressed: () => { }, highlightElevation: 20.0),
            useMaterial3));
        Expect(highlighted, 20.0);
        gesture.Up();
        Expect(20.0, 6.0);
    }

    [Theory]
    [InlineData(null, 6.0)]
    [InlineData(0.0, 0.0)]
    public void ElevationWhenDisabled(double? disabledElevation, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new FloatingActionButton(onPressed: null, disabledElevation: disabledElevation)));
        Assert.Equal(expected, Elevation(tester));
    }

    [Fact]
    public void ElevationWhenDisabledIsAnimated()
    {
        using var tester = new FrameworkDartTester();

        void Expect(FloatingActionButton button, double before, double after)
        {
            tester.PumpWidget(App(button));
            Assert.Equal(before, Elevation(tester));
            tester.Pump(OneSecond);
            Assert.Equal(after, Elevation(tester));
        }

        Expect(new FloatingActionButton(onPressed: null), 6.0, 6.0);
        Expect(new FloatingActionButton(onPressed: null, disabledElevation: 3.0), 6.0, 3.0);
        Expect(new FloatingActionButton(onPressed: () => { }, disabledElevation: 3.0), 3.0, 6.0);
    }

    [Theory]
    [InlineData(true, 6.0)]
    [InlineData(false, 12.0)]
    public void ElevationWhenDisabledWhileHighlighted(bool useMaterial3, double highlighted)
    {
        using var tester = new FrameworkDartTester();

        void Expect(double before, double after)
        {
            tester.Pump();
            Assert.Equal(before, Elevation(tester));
            tester.Pump(OneSecond);
            Assert.Equal(after, Elevation(tester));
        }

        tester.PumpWidget(App(new FloatingActionButton(onPressed: () => { }), useMaterial3));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<PhysicalShape>()),
            PointerDeviceKind.Touch);
        Expect(6.0, highlighted);
        tester.PumpWidget(App(new FloatingActionButton(onPressed: null), useMaterial3));
        Expect(highlighted, 6.0);
        tester.PumpWidget(App(new FloatingActionButton(onPressed: () => { }), useMaterial3));
        Expect(6.0, 6.0);
        gesture.Up();
    }

    [Theory]
    [InlineData(true, 6.0)]
    [InlineData(false, 12.0)]
    public void StatesElevation(bool useMaterial3, double pressed)
    {
        var focusNode = new FocusNode();
        using (var tester = new FrameworkDartTester())
        {
            tester.PumpWidget(new MaterialApp(
                theme: new ThemeData(useMaterial3: useMaterial3),
                home: new Scaffold(body: FloatingActionButton.Extended(
                    label: new Text("tooltip"),
                    onPressed: () => { },
                    focusNode: focusNode))));
            Assert.Equal(6.0, Elevation(tester));

            focusNode.RequestFocus();
            tester.PumpAndSettle();
            Assert.Equal(6.0, Elevation(tester));

            Offset center = tester.GetCenter(Find.ByType<PhysicalShape>());
            TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
            gesture.AddPointer();
            gesture.MoveTo(center);
            tester.PumpAndSettle();
            Assert.Equal(8.0, Elevation(tester));

            gesture.Down(center);
            tester.Pump();
            tester.Pump(TimeSpan.FromMilliseconds(800));
            Assert.Equal(pressed, Elevation(tester));
        }

        focusNode.Dispose();
    }

    [Theory]
    [InlineData(MaterialTapTargetSize.Padded, 48.0)]
    [InlineData(MaterialTapTargetSize.ShrinkWrap, 40.0)]
    public void MiniSizeFollowsTheTapTargetSize(MaterialTapTargetSize tapTargetSize, double expected)
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(materialTapTargetSize: tapTargetSize),
            child: new Scaffold(floatingActionButton: new FloatingActionButton(mini: true, onPressed: null)))));
        Assert.Equal(new Size(expected, expected), tester.GetSize(Find.ByType<FloatingActionButton>()));
    }

    [Fact]
    public void SmallAndLargeSizes()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(FloatingActionButton.Small(
            materialTapTargetSize: MaterialTapTargetSize.ShrinkWrap,
            onPressed: null)));
        Assert.Equal(new Size(40, 40), tester.GetSize(Find.ByType<FloatingActionButton>()));
        tester.PumpWidget(App(FloatingActionButton.Large(onPressed: null)));
        Assert.Equal(new Size(96, 96), tester.GetSize(Find.ByType<FloatingActionButton>()));
    }

    [Theory]
    [InlineData(true, true, TextDirection.Ltr)]
    [InlineData(true, false, TextDirection.Ltr)]
    [InlineData(false, true, TextDirection.Ltr)]
    [InlineData(false, false, TextDirection.Ltr)]
    [InlineData(true, true, TextDirection.Rtl)]
    public void IsExtended(bool useMaterial3, bool withIcon, TextDirection direction)
    {
        using var tester = new FrameworkDartTester();
        Finder fab = Find.ByType<FloatingActionButton>();

        ShapeBorder? Shape() => tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>()).Shape;

        tester.PumpWidget(App(new FloatingActionButton(onPressed: null), useMaterial3));
        Assert.False(tester.Widget<FloatingActionButton>(fab).IsExtended);
        Assert.Equal(
            useMaterial3
                ? new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(16.0))
                : (ShapeBorder)new CircleBorder(),
            Shape());

        tester.PumpWidget(App(
            new Directionality(textDirection: direction, child: FloatingActionButton.Extended(
                label: new SizedBox(width: 100.0, child: new Text("label")),
                icon: withIcon ? new Icon(Icons.Android) : null,
                onPressed: null)),
            useMaterial3));
        tester.PumpAndSettle();
        Assert.True(tester.Widget<FloatingActionButton>(fab).IsExtended);
        Assert.Equal(
            useMaterial3
                ? new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(16.0))
                : (ShapeBorder)new StadiumBorder(),
            Shape());
        Rect fabRect = tester.GetRect(fab);
        Assert.Equal(new Size(withIcon ? 168.0 : 140.0, useMaterial3 ? 56.0 : 48.0), fabRect.Size);

        bool ltr = direction == TextDirection.Ltr;
        Rect label = tester.GetRect(Find.Text("label"));
        Assert.Equal(100.0, label.Width);
        Assert.Equal(20.0, ltr ? fabRect.Right - label.Right : label.Left - fabRect.Left, 6);
        if (withIcon)
        {
            Rect icon = tester.GetRect(Find.ByType<Icon>());
            Assert.Equal(24.0, icon.Width);
            Assert.Equal(16.0, ltr ? icon.Left - fabRect.Left : fabRect.Right - icon.Right, 6);
            Assert.Equal(8.0, ltr ? label.Left - icon.Right : icon.Left - label.Right, 6);
        }
        else
        {
            Assert.Equal(20.0, label.Left - fabRect.Left, 6);
        }
    }

    [DebugOnlyTheory]
    [InlineData(false, null)]
    [InlineData(true, "FloatingActionButton")]
    [InlineData(true, "xyzzy")]
    public void HeroTag(bool duplicate, string? tag)
    {
        using var tester = new FrameworkDartTester();
        BuildContext? theContext = null;

        FloatingActionButton Fab(object uniqueTag) => tag switch
        {
            null => new FloatingActionButton(heroTag: uniqueTag, onPressed: null),
            "xyzzy" => new FloatingActionButton(heroTag: tag, onPressed: null),
            _ => new FloatingActionButton(onPressed: null),
        };

        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            body: new Builder(context =>
            {
                theContext = context;
                return Fab(1);
            }),
            floatingActionButton: Fab(2))));
        _ = Navigator.Push(theContext!, new PageRouteBuilder(
            pageBuilder: (_, _, _) => new Placeholder()));
        tester.Pump();
        object? exception = tester.TakeException();
        if (duplicate)
        {
            Assert.Contains(tag!, exception!.ToString());
        }
        else
        {
            Assert.Null(exception);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SemanticsOfTheButton(bool enabled)
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new FloatingActionButton(
                onPressed: enabled ? () => { } : null,
                child: new Icon(Icons.Add, semanticLabel: "Add")))));
        SemanticsFlags flags = SemanticsFlags.IsButton | SemanticsFlags.HasEnabledState;
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
            [
                new TestSemantics(
                    label: "Add",
                    flags: enabled ? flags | SemanticsFlags.IsEnabled | SemanticsFlags.IsFocusable : flags,
                    actions: enabled ? SemanticsActions.Tap | SemanticsActions.Focus : SemanticsActions.None),
            ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);
        semantics.Dispose();
    }

    [Fact]
    public void TooltipIsUsedAsSemanticsTooltip()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(App(new FloatingActionButton(
            onPressed: () => { },
            tooltip: "Add Photo",
            child: new Icon(Icons.AddAPhoto))));
        semantics.ExpectHasSemantics(
            TestSemantics.Root(
            [
                new TestSemantics(children:
                [
                    new TestSemantics(children:
                    [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children:
                            [
                                new TestSemantics(
                                    tooltip: "Add Photo",
                                    actions: SemanticsActions.Tap | SemanticsActions.Focus,
                                    flags: SemanticsFlags.HasEnabledState | SemanticsFlags.IsButton
                                           | SemanticsFlags.IsEnabled | SemanticsFlags.IsFocusable),
                            ]),
                    ]),
                ]),
            ]),
            ignoreTransform: true,
            ignoreId: true,
            ignoreRect: true);
        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/18782: _ChildOverflowBox keeps the flight between
    // buttons of different widths from reporting an overflow.
    [Fact]
    public void ExtendedHeroTransitionsSucceed()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            floatingActionButton: new Builder(context => FloatingActionButton.Extended(
                icon: new Icon(Icons.Add),
                label: new Text("A long FAB label"),
                onPressed: () => Navigator.Push(context, new MaterialPageRoute(builder: pageContext => new Scaffold(
                    floatingActionButton: FloatingActionButton.Extended(
                        icon: new Icon(Icons.Add),
                        label: new Text("X"),
                        onPressed: () => { }),
                    body: new Center(child: new ElevatedButton(
                        child: new Text("POP"),
                        onPressed: () => Navigator.Pop(pageContext)))))))),
            body: new Center(child: new Text("Hello World")))));

        void Expect(bool first)
        {
            Finds.NWidgets(Find.Text("A long FAB label"), first ? 1 : 0);
            Finds.NWidgets(Find.Text("Hello World"), first ? 1 : 0);
            Finds.NWidgets(Find.Text("X"), first ? 0 : 1);
        }

        Expect(first: true);
        tester.Tap(Find.Text("A long FAB label"));
        tester.PumpAndSettle();
        Expect(first: false);
        tester.Tap(Find.Text("POP"));
        tester.PumpAndSettle();
        Expect(first: true);
    }

    [DebugOnlyFact]
    public void ChangesMouseCursorWhenHovered()
    {
        using var tester = new FrameworkDartTester();
        TestGesture gesture = tester.CreateGesture(PointerDeviceKind.Mouse);
        bool added = false;

        void Expect(FloatingActionButton button, MouseCursor expected)
        {
            tester.PumpWidget(new MaterialApp(home: new Scaffold(
                body: new Align(alignment: Alignment.TopLeft, child: button))));
            Offset center = tester.GetCenter(Find.ByType<FloatingActionButton>());
            if (added)
            {
                gesture.MoveTo(center);
            }
            else
            {
                gesture.AddPointer(center);
                added = true;
            }

            tester.Pump();
            Assert.Equal(expected, RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
        }

        var icon = new Icon(Icons.Add);
        Expect(
            FloatingActionButton.Extended(
                onPressed: () => { },
                mouseCursor: SystemMouseCursors.Text,
                label: new Text("label"),
                icon: icon),
            SystemMouseCursors.Text);
        Expect(
            new FloatingActionButton(onPressed: () => { }, mouseCursor: SystemMouseCursors.Text, child: icon),
            SystemMouseCursors.Text);
        Expect(new FloatingActionButton(onPressed: () => { }, child: icon), SystemMouseCursors.Basic);
        Expect(new FloatingActionButton(onPressed: null, child: icon), SystemMouseCursors.Basic);
    }

    [Fact]
    public void HasNoClipByDefault()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new FloatingActionButton(onPressed: () => { })));
        Assert.DoesNotContain(
            tester.RecordPaint(Find.ByType<FloatingActionButton>()),
            call => call.Method.Contains("ClipPath", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ForegroundColorAppliesToTheIcon()
    {
        using var tester = new FrameworkDartTester();
        var color = new Color(0xcafefeed);
        tester.PumpWidget(new MaterialApp(home: new FloatingActionButton(
            onPressed: () => { },
            foregroundColor: color,
            child: new Icon(Icons.AccessAlarm))));
        Assert.Equal(color, AppBarTestHelpers.IconStyle(tester, Icons.AccessAlarm).Color);
    }

    [Fact]
    public void UsesCustomSplashColor()
    {
        using var tester = new FrameworkDartTester();
        var color = new Color(0xcafefeed);
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new FloatingActionButton(
                onPressed: () => { },
                splashColor: color,
                child: new Icon(Icons.AccessAlarm))));
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<FloatingActionButton>()),
            PointerDeviceKind.Touch);
        tester.PumpAndSettle();
        PaintAssert.Paints(Find.ByType<FloatingActionButton>(), PaintPattern.Paints.Circle(color: color));
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact]
    public void CollapsedExtendedButtonDoesNotShowTheLabel()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: FloatingActionButton.Extended(
                isExtended: false,
                label: new Text("label"),
                icon: new Icon(Icons.Add),
                onPressed: () => { })));
        Finds.OneWidget(Find.ByIcon(Icons.Add));
        Finds.Nothing(Find.Text("label"));
    }

    [Fact]
    public void ExtendedSpacingAndTextStyle()
    {
        using var tester = new FrameworkDartTester();
        var labelKey = new ValueKey<string>("label");
        var style = new TextStyle(LetterSpacing: 2.0);
        tester.PumpWidget(App(
            FloatingActionButton.Extended(
                label: new Text("", key: labelKey),
                icon: new Icon(Icons.Add),
                extendedIconLabelSpacing: 33.0,
                extendedPadding: EdgeInsetsGeometry.Directional(start: 5.0, end: 6.0),
                extendedTextStyle: style,
                onPressed: () => { }),
            useMaterial3: false));
        Rect fab = tester.GetRect(Find.ByType<FloatingActionButton>());
        Rect icon = tester.GetRect(Find.ByIcon(Icons.Add));
        Rect label = tester.GetRect(Find.ByKey(labelKey));
        Assert.Equal(33.0, label.Left - icon.Right, 6);
        Assert.Equal(5.0, icon.Left - fab.Left, 6);
        Assert.Equal(6.0, fab.Right - label.Right, 6);
        Assert.Equal(
            style.CopyWith(color: new Color(0xffffffff)),
            tester.Widget<RawMaterialButton>(Find.ByType<RawMaterialButton>()).TextStyle);
    }

    [Theory]
    [InlineData(null, null, 1)]
    [InlineData(true, null, 1)]
    [InlineData(false, null, 0)]
    [InlineData(null, false, 0)]
    [InlineData(true, false, 1)]
    public void Feedback(bool? enableFeedback, bool? themeEnableFeedback, int clicks)
    {
        using var feedback = new FeedbackTester();
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new MaterialApp(home: new Theme(
            data: new ThemeData(floatingActionButtonTheme: new FloatingActionButtonThemeData(
                EnableFeedback: themeEnableFeedback)),
            child: new FloatingActionButton(
                onPressed: () => { },
                enableFeedback: enableFeedback,
                child: new Icon(Icons.AccessAlarm)))));
        tester.Tap(Find.ByType<RawMaterialButton>());
        tester.Pump(OneSecond);
        Assert.Equal(clicks, feedback.ClickSoundCount);
        Assert.Equal(0, feedback.HapticCount);
    }

    [Fact]
    public void DoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(App(new Center(
            child: SizedBox.Shrink(child: new FloatingActionButton(onPressed: () => { })))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<FloatingActionButton>()));
    }

    [DebugOnlyFact]
    public void NegativeElevationsAssert()
    {
        Assert.Throws<AssertionError>(() => new FloatingActionButton(onPressed: null, elevation: -1.0));
        Assert.Throws<AssertionError>(() => FloatingActionButton.Small(onPressed: null, focusElevation: -1.0));
        Assert.Throws<AssertionError>(() => FloatingActionButton.Large(onPressed: null, hoverElevation: -1.0));
        Assert.Throws<AssertionError>(() => FloatingActionButton.Extended(
            label: new Text("label"),
            onPressed: null,
            highlightElevation: -1.0));
        Assert.Throws<AssertionError>(() => new FloatingActionButton(onPressed: null, disabledElevation: -1.0));
    }

    // C#-only: Flutter has no debugFillProperties test for this widget; the expected values follow the Dart source.
    [DebugOnlyFact]
    public void DebugFillProperties()
    {
        var builder = new DiagnosticPropertiesBuilder();
        new FloatingActionButton(onPressed: null, tooltip: "Add", isExtended: true, elevation: 2.0)
            .DebugFillProperties(builder);
        Assert.Equal(
            ["disabled", "tooltip: \"Add\"", "hero", "elevation: 2.0", "extended"],
            builder.Properties
                .Where(property => !property.IsFiltered(DiagnosticLevel.Info))
                .Select(property => property.ToString()));
    }
}
