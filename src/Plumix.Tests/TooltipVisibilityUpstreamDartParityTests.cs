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

// Dart parity source: material_ui/test/tooltip_visibility_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TooltipVisibilityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName =
        "Tooltip does not build MouseRegion when mouse is detected and in TooltipVisibility with visibility = false")]
    public void TooltipDoesNotBuildMouseRegionWhenMouseIsDetectedAndInTooltipVisibilityWithVisibilityFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new TooltipVisibility(
            visible: false,
            child: new Tooltip(message: TooltipText, child: new SizedBox(width: 100.0, height: 100.0)))));

        Finds.Nothing(Find.Descendant(of: Find.ByType<RawTooltip>(), matching: Find.ByType<MouseRegion>()));
    }

    [Fact(DisplayName = "Tooltip does not show when hovered when in TooltipVisibility with visible = false")]
    public void TooltipDoesNotShowWhenHoveredWhenInTooltipVisibilityWithVisibleFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        TimeSpan waitDuration = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new TooltipVisibility(
            visible: false,
            child: new Tooltip(
                message: TooltipText,
                waitDuration: waitDuration,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(waitDuration);
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip shows when hovered when in TooltipVisibility with visible = true")]
    public void TooltipShowsWhenHoveredWhenInTooltipVisibilityWithVisibleTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        TimeSpan waitDuration = TimeSpan.Zero;
        TestGesture? gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        AddTearDown(() =>
        {
            if (gesture is not null)
            {
                gesture.RemovePointer();
            }
        });
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new MaterialApp(home: new Center(child: new TooltipVisibility(
            visible: true,
            child: new Tooltip(
                message: TooltipText,
                waitDuration: waitDuration,
                child: new SizedBox(width: 100.0, height: 100.0))))));

        Finder tooltip = Find.ByType<Tooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(waitDuration);
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait for it to disappear.
        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();
        gesture.RemovePointer();
        gesture = null;
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip does not build GestureDetector when in TooltipVisibility with visibility = false")]
    public void TooltipDoesNotBuildGestureDetectorWhenInTooltipVisibilityWithVisibilityFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap, false);

        Finds.Nothing(Find.ByType<GestureDetector>());
    }

    [Fact(DisplayName =
        "Tooltip triggers on tap when trigger mode is tap and in TooltipVisibility with visible = true")]
    public void TooltipTriggersOnTapWhenTriggerModeIsTapAndInTooltipVisibilityWithVisibleTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap, true);

        Finder tooltip = Find.ByType<Tooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finds.OneWidget(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip does not trigger manually when in TooltipVisibility with visible = false")]
    public void TooltipDoesNotTriggerManuallyWhenInTooltipVisibilityWithVisibleFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        tester.PumpWidget(new MaterialApp(home: new TooltipVisibility(
            visible: false,
            child: new Tooltip(
                key: tooltipKey,
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0)))));

        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip triggers manually when in TooltipVisibility with visible = true")]
    public void TooltipTriggersManuallyWhenInTooltipVisibilityWithVisibleTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var tooltipKey = new LabeledGlobalKey<TooltipState>(null);
        tester.PumpWidget(new MaterialApp(home: new TooltipVisibility(
            visible: true,
            child: new Tooltip(
                key: tooltipKey,
                message: TooltipText,
                child: new SizedBox(width: 100.0, height: 100.0)))));

        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));
    }

    private static readonly string TooltipText = "TIP";

    private static void SetWidgetForTooltipMode(
        FrameworkDartTester tester,
        TooltipTriggerMode triggerMode,
        bool visibility)
    {
        tester.PumpWidget(new MaterialApp(home: new TooltipVisibility(
            visible: visibility,
            child: new Tooltip(
                message: TooltipText,
                triggerMode: triggerMode,
                child: new SizedBox(width: 100.0, height: 100.0)))));
    }

    private static void TestGestureTap(FrameworkDartTester tester, Finder tooltip)
    {
        tester.Tap(tooltip);
        tester.Pump(Ms(10));
    }
}
