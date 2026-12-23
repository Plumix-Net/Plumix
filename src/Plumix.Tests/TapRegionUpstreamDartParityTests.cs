using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/tap_region_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TapRegionUpstreamDartParityTests
{
    [Fact(DisplayName = "TapRegionSurface detects outside tap down events")]
    public void TapRegionSurfaceDetectsOutsideTapDownEvents()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new Text("Outside"),
                            new TapRegion(
                                onTapOutside: @event => tappedOutside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            // We intentionally don't call up() here because we're testing the down event.
            gesture.Cancel();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedOutside);
    }

    [Fact(DisplayName = "TapRegionSurface detects outside tap up events")]
    public void TapRegionSurfaceDetectsOutsideTapUpEvents()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TapRegionSurface(child: new Row(
                children:
                [
                    new Text("Outside"),
                    new TapRegion(onTapUpOutside: @event => tappedOutside.Add("No Group"), child: new Text("No Group")),
                    new TapRegion(
                        groupId: 1,
                        onTapUpOutside: @event => tappedOutside.Add("Group 1 A"),
                        child: new Text("Group 1 A")),
                    new TapRegion(
                        groupId: 1,
                        onTapUpOutside: @event => tappedOutside.Add("Group 1 B"),
                        child: new Text("Group 1 B")),
                ]))));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            Assert.Empty(tappedOutside);
            // No callbacks should been called before up event.
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();
    }

    [Fact(DisplayName = "TapRegionSurface consumes outside taps when asked")]
    public void TapRegionSurfaceConsumesOutsideTapsWhenAsked()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        int propagatedTaps = 0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new GestureDetector(onTap: () => propagatedTaps += 1, child: new Text("Outside")),
                            new TapRegion(
                                consumeOutsideTaps: true,
                                onTapOutside: @event => tappedOutside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                consumeOutsideTaps: true,
                                onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);
        Assert.Equal(0, propagatedTaps);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedOutside);
    }

    [Fact(DisplayName = "TapRegionSurface detects inside tap down events")]
    public void TapRegionSurfaceDetectsInsideTapDownEvents()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedInside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new Text("Outside"),
                            new TapRegion(
                                onTapInside: @event => tappedInside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapInside: @event => tappedInside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                onTapInside: @event => tappedInside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            // We intentionally don't call up() here because we're testing the down event.
            gesture.Cancel();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedInside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["No Group"], tappedInside, strict: true);
        tappedInside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside"));
        Assert.Empty(tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedInside);
    }

    [Fact(DisplayName = "TapRegionSurface detects inside tap up events")]
    public void TapRegionSurfaceDetectsInsideTapUpEvents()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedInside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TapRegionSurface(child: new Row(
                children:
                [
                    new Text("Outside"),
                    new TapRegion(onTapUpInside: @event => tappedInside.Add("No Group"), child: new Text("No Group")),
                    new TapRegion(
                        groupId: 1,
                        onTapUpInside: @event => tappedInside.Add("Group 1 A"),
                        child: new Text("Group 1 A")),
                    new TapRegion(
                        groupId: 1,
                        onTapUpInside: @event => tappedInside.Add("Group 1 B"),
                        child: new Text("Group 1 B")),
                ]))));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            Assert.Empty(tappedInside);
            // No callbacks should been called before up event.
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedInside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["No Group"], tappedInside, strict: true);
        tappedInside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside"));
        Assert.Empty(tappedInside);
        tappedInside.Clear();
    }

    [Fact(DisplayName = "TapRegionSurface detects inside taps correctly with behavior")]
    public void TapRegionSurfaceDetectsInsideTapsCorrectlyWithBehavior()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedInside = [];
        var noGroupKey = new ValueKey<string>("No Group");
        var group1AKey = new ValueKey<string>("Group 1 A");
        var group1BKey = new ValueKey<string>("Group 1 B");
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new ConstrainedBox(
                                constraints: BoxConstraints.TightFor(width: 100.0, height: 100.0),
                                child: new TapRegion(
                                    onTapInside: @event => tappedInside.Add(noGroupKey.Value),
                                    child: new Stack(key: noGroupKey))),
                            new ConstrainedBox(
                                constraints: BoxConstraints.TightFor(width: 100.0, height: 100.0),
                                child: new TapRegion(
                                    groupId: 1,
                                    behavior: HitTestBehavior.Opaque,
                                    onTapInside: @event => tappedInside.Add(group1AKey.Value),
                                    child: new Stack(key: group1AKey))),
                            new ConstrainedBox(
                                constraints: BoxConstraints.TightFor(width: 100.0, height: 100.0),
                                child: new TapRegion(
                                    groupId: 1,
                                    behavior: HitTestBehavior.Translucent,
                                    onTapInside: @event => tappedInside.Add(group1BKey.Value),
                                    child: new Stack(key: group1BKey))),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedInside);

        Click(Find.ByKey(noGroupKey));
        Assert.Empty(tappedInside);
        // No hittable children, so no hit.
        Click(Find.ByKey(group1AKey));
        // No hittable children, but set to opaque, so it hits, triggering the
        // group.
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.ByKey(group1BKey));
        Assert.Empty(tappedInside);
        // No hittable children while translucent, so no hit.
        tappedInside.Clear();
    }

    [Fact(DisplayName = "Setting the group updates the registration")]
    public void SettingTheGroupUpdatesTheRegistration()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TapRegionSurface(child: new Row(
                children:
                [
                    new Text("Outside"),
                    new TapRegion(
                        groupId: 1,
                        onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                        child: new Text("Group 1 A")),
                    new TapRegion(
                        groupId: 1,
                        onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                        child: new Text("Group 1 B")),
                ]))));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(tester.GetCenter(finder), kind: PointerDeviceKind.Mouse);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);

        Click(Find.Text("Group 1 A"));
        Assert.Empty(tappedOutside);
        Click(Find.Text("Group 1 B"));
        Assert.Empty(tappedOutside);
        Click(Find.Text("Outside"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedOutside);
        tappedOutside.Clear();

        // Now change out the groups.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TapRegionSurface(child: new Row(
                children:
                [
                    new Text("Outside"),
                    new TapRegion(
                        groupId: 1,
                        onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                        child: new Text("Group 1 A")),
                    new TapRegion(
                        groupId: 2,
                        onTapOutside: @event => tappedOutside.Add("Group 2 A"),
                        child: new Text("Group 2 A")),
                ]))));

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["Group 2 A"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Group 2 A"));
        Assert.Equal((string[])["Group 1 A"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equal((string[])["Group 1 A", "Group 2 A"], tappedOutside);
        tappedOutside.Clear();
    }

    [Fact(DisplayName = "TapRegionSurface detects outside right click")]
    public void TapRegionSurfaceDetectsOutsideRightClick()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new Text("Outside"),
                            new TapRegion(
                                onTapOutside: @event => tappedOutside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(
                tester.GetCenter(finder),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Secondary);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedOutside);
    }

    [Fact(DisplayName = "TapRegionSurface detects outside middle click")]
    public void TapRegionSurfaceDetectsOutsideMiddleClick()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new Text("Outside"),
                            new TapRegion(
                                onTapOutside: @event => tappedOutside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(
                tester.GetCenter(finder),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Tertiary);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        tappedOutside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedOutside);
    }

    [Fact(DisplayName = "TapRegionSurface consumes outside right click when asked")]
    public void TapRegionSurfaceConsumesOutsideRightClickWhenAsked()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        int propagatedTaps = 0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new GestureDetector(onTap: () => propagatedTaps += 1, child: new Text("Outside")),
                            new TapRegion(
                                consumeOutsideTaps: true,
                                onTapOutside: @event => tappedOutside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                consumeOutsideTaps: true,
                                onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(
                tester.GetCenter(finder),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Secondary);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);
        Assert.Equal(0, propagatedTaps);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedOutside);
    }

    [Fact(DisplayName = "TapRegionSurface consumes outside middle click when asked")]
    public void TapRegionSurfaceConsumesOutsideMiddleClickWhenAsked()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedOutside = [];
        int propagatedTaps = 0;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new GestureDetector(onTap: () => propagatedTaps += 1, child: new Text("Outside")),
                            new TapRegion(
                                consumeOutsideTaps: true,
                                onTapOutside: @event => tappedOutside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapOutside: @event => tappedOutside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                consumeOutsideTaps: true,
                                onTapOutside: @event => tappedOutside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(
                tester.GetCenter(finder),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Tertiary);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedOutside);
        Assert.Equal(0, propagatedTaps);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["No Group"], tappedOutside);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Outside"));
        Assert.Equivalent((string[])["No Group", "Group 1 A", "Group 1 B"], tappedOutside, strict: true);
        Assert.Equal(0, propagatedTaps);
        tappedOutside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedOutside);
    }

    [Fact(DisplayName = "TapRegionSurface detects inside right click")]
    public void TapRegionSurfaceDetectsInsideRightClick()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedInside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new Text("Outside"),
                            new TapRegion(
                                onTapInside: @event => tappedInside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapInside: @event => tappedInside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                onTapInside: @event => tappedInside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(
                tester.GetCenter(finder),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Secondary);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedInside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["No Group"], tappedInside, strict: true);
        tappedInside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside"));
        Assert.Empty(tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedInside);
    }

    [Fact(DisplayName = "TapRegionSurface detects inside middle click")]
    public void TapRegionSurfaceDetectsInsideMiddleClick()
    {
        using var tester = new FrameworkDartTester();
        HashSet<string> tappedInside = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("Outside Surface"),
                    new TapRegionSurface(child: new Row(
                        children:
                        [
                            new Text("Outside"),
                            new TapRegion(
                                onTapInside: @event => tappedInside.Add("No Group"),
                                child: new Text("No Group")),
                            new TapRegion(
                                groupId: 1,
                                onTapInside: @event => tappedInside.Add("Group 1 A"),
                                child: new Text("Group 1 A")),
                            new TapRegion(
                                groupId: 1,
                                onTapInside: @event => tappedInside.Add("Group 1 B"),
                                child: new Text("Group 1 B")),
                        ])),
                ])));

        tester.Pump();

        void Click(Finder finder)
        {
            TestGesture gesture = tester.StartGesture(
                tester.GetCenter(finder),
                kind: PointerDeviceKind.Mouse,
                buttons: PointerButtons.Tertiary);
            gesture.Up();
            gesture.RemovePointer();
        }

        Assert.Empty(tappedInside);

        Click(Find.Text("No Group"));
        Assert.Equivalent((string[])["No Group"], tappedInside, strict: true);
        tappedInside.Clear();

        Click(Find.Text("Group 1 A"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Group 1 B"));
        Assert.Equal((string[])["Group 1 A", "Group 1 B"], tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside"));
        Assert.Empty(tappedInside);
        tappedInside.Clear();

        Click(Find.Text("Outside Surface"));
        Assert.Empty(tappedInside);
    }

    [Fact(DisplayName = "TapRegion onTapOutside should only trigger on the current route during navigation")]
    public void TapRegionOnTapOutsideShouldOnlyTriggerOnTheCurrentRouteDuringNavigation()
    {
        using var tester = new FrameworkDartTester();
        var tapRegion1Key = new ValueKey<string>("TapRegion");
        var tapRegion2Key = new ValueKey<string>("TapRegion2");

        int count1 = 0;
        int count2 = 0;

        var tapRegion1 = new TapRegion(
            key: tapRegion1Key,
            onTapOutside: @event => count1 += 1,
            behavior: HitTestBehavior.Opaque,
            child: SizedBox.Square(dimension: 100.0));

        var tapRegion2 = new TapRegion(
            key: tapRegion2Key,
            onTapOutside: @event => count2 += 1,
            behavior: HitTestBehavior.Opaque,
            child: SizedBox.Square(dimension: 100.0));

        void TapOutside(FrameworkDartTester tester)
        {
            tester.TapAt(new Offset(200.0, 200.0));
            tester.Pump();
        }

        var fabKey = new ValueKey<string>("Fab");

        tester.PumpWidget(new TestWidgetsApp(home: new Stack(
            children:
            [
                new Center(child: tapRegion1),
                new Positioned(
                    right: 16.0,
                    bottom: 16.0,
                    child: new GestureDetector(
                        key: fabKey,
                        behavior: HitTestBehavior.Opaque,
                        onTap: () =>
                            Navigator.Of(tester.Element(Find.ByKey(fabKey))).Push(new TestPage(child: new Center(
                            child: tapRegion2)).CreateRoute(tester.Element(Find.ByKey(fabKey)))),
                        child: new SizedBox(width: 56.0, height: 56.0))),
            ])));

        tester.PumpAndSettle();

        // Tap outside the first TapRegion to trigger onTapOutside.
        TapOutside(tester);
        Assert.Equal(1, count1);
        Assert.Equal(0, count2);

        tester.Tap(Find.ByKey(fabKey));
        tester.PumpAndSettle();

        // Tap outside the second TapRegion to trigger onTapOutside
        TapOutside(tester);
        Assert.Equal(2, count1);
        // When the Fab is pressed, the first TapRegion is still active.
        Assert.Equal(1, count2);

        // Back to the first page.
        Navigator.Of(tester.Element(Find.ByKey(tapRegion2Key))).Pop();
        tester.PumpAndSettle();

        // Tap outside the first TapRegion to trigger onTapOutside
        TapOutside(tester);
        Assert.Equal(3, count1);
        Assert.Equal(1, count2);
    }

    [Fact(DisplayName = "TapRegion on non-current routes should not respond to onTapOutside events")]
    public void TapRegionOnNonCurrentRoutesShouldNotRespondToOnTapOutsideEvents()
    {
        using var tester = new FrameworkDartTester();
        var tapRegion1Key = new ValueKey<string>("TapRegion1");
        var tapRegion2Key = new ValueKey<string>("TapRegion2");

        int count1 = 0;
        int count2 = 0;

        var tapRegion1 = new TapRegion(
            key: tapRegion1Key,
            onTapOutside: @event => count1 += 1,
            behavior: HitTestBehavior.Opaque,
            child: SizedBox.Square(dimension: 100.0));

        var tapRegion2 = new TapRegion(
            key: tapRegion2Key,
            onTapOutside: @event => count2 += 1,
            behavior: HitTestBehavior.Opaque,
            child: SizedBox.Square(dimension: 100.0));

        void TapOutside(FrameworkDartTester tester)
        {
            tester.TapAt(new Offset(200.0, 200.0));
            tester.Pump();
        }

        tester.PumpWidget(new TestWidgetsApp(routes: new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new Center(child: tapRegion1),
            ["/second"] = (BuildContext context) => new Center(child: tapRegion2),
        }));

        tester.PumpAndSettle();
        // Push the second page so tapRegion2 is on top of tapRegion1.
        Navigator.Of(tester.Element(Find.ByKey(tapRegion1Key))).PushNamed("/second");
        tester.PumpAndSettle();

        // At this point, tapRegion2 is on top of tapRegion1.
        // Tap outside tapRegion2.
        TapOutside(tester);
        Assert.Equal(0, count1);
        // tapRegion1 should not respond.
        Assert.Equal(1, count2);
        // tapRegion2 should respond.
        // Now pop the top route to reveal tapRegion1.
        Navigator.Of(tester.Element(Find.ByKey(tapRegion2Key))).Pop();
        tester.PumpAndSettle();

        // Tap outside tapRegion1.
        TapOutside(tester);
        Assert.Equal(1, count1);
        // tapRegion1 should respond.
        Assert.Equal(1, count2);
    }

    [Fact(DisplayName = "TapRegion with consumeOutsideTaps should not consume taps after navigation")]
    public void TapRegionWithConsumeOutsideTapsShouldNotConsumeTapsAfterNavigation()
    {
        using var tester = new FrameworkDartTester();
        var tapRegionKey = new ValueKey<string>("TapRegion");
        var buttonKey = new ValueKey<string>("Button");

        bool buttonTapped = false;

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new TapRegion(
            key: tapRegionKey,
            consumeOutsideTaps: true,
            onTapOutside: @event => { },
            behavior: HitTestBehavior.Opaque,
            child: new GestureDetector(
                behavior: HitTestBehavior.Opaque,
                onTap: () =>
                {
                    BuildContext context = tester.Element(Find.ByType<GestureDetector>());
                    Navigator.Of(context).Push(new TestPage(child: new Center(child: new GestureDetector(
                        key: buttonKey,
                        behavior: HitTestBehavior.Opaque,
                        onTap: () => buttonTapped = true,
                        child: new SizedBox(
                            width: 120.0,
                            height: 48.0,
                            child: new Center(child: new Text("Test Button")))))).CreateRoute(context));
                },
                child: new SizedBox(width: 250.0, height: 250.0))))));

        tester.PumpAndSettle();

        // Navigate to the second page
        tester.Tap(Find.ByKey(tapRegionKey));
        tester.PumpAndSettle();

        // Verify that the button on the second page can be tapped
        // If consumeOutsideTaps is still active from the first page's TapRegion,
        // this tap would be consumed and buttonTapped would remain false
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();

        Assert.True(buttonTapped, "Button tap was not consumed by a TapRegion on a non-current route");
    }

    [Fact(DisplayName = "TapRegionSurface calls onTapOutside for semantics tap outside region")]
    public void TapRegionSurfaceCallsOnTapOutsideForSemanticsTapOutsideRegion()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        List<string> outsideCalls = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TapRegionSurface(child: new Row(
                children:
                [
                    new SizedBox(width: 100.0, height: 50.0, child: new Text("Outside Button")),
                    new TapRegion(
                        onTapOutside: _ => outsideCalls.Add("region"),
                        child: new SizedBox(width: 100.0, height: 50.0, child: new Text("Inside"))),
                ]))));

        tester.Pump();

        // Find the semantics node for the button outside the TapRegion and
        // simulate a SemanticsAction.tap arriving via the semantics channel.
        SemanticsNode outsideNode = tester.Semantics.Find(Find.BySemanticsLabel("Outside Button"));

        Assert.Empty(outsideCalls);

        // Deliver the tap via the platform dispatcher, which goes through
        // SemanticsBinding._handleSemanticsActionEvent and notifies all
        // addSemanticsActionListener listeners (including TapRegionSurface).
        PlatformDispatcher.Instance.OnSemanticsActionEvent!(new SemanticsActionEvent(
            Type: SemanticsActions.Tap,
            NodeId: outsideNode.Id,
            ViewId: tester.View.ViewId));
        tester.Pump();

        Assert.Equal((string[])["region"], outsideCalls);
        handle.Dispose();
    }

    [Fact(DisplayName = "TapRegionSurface calls onTapOutside for semantics longPress outside region")]
    public void TapRegionSurfaceCallsOnTapOutsideForSemanticsLongPressOutsideRegion()
    {
        using var tester = new FrameworkDartTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        List<string> outsideCalls = [];

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TapRegionSurface(child: new Row(
                children:
                [
                    new SizedBox(width: 100.0, height: 50.0, child: new Text("Outside LongPress")),
                    new TapRegion(
                        onTapOutside: _ => outsideCalls.Add("region"),
                        child: new SizedBox(width: 100.0, height: 50.0, child: new Text("Inside"))),
                ]))));

        tester.Pump();

        SemanticsNode outsideNode = tester.Semantics.Find(Find.BySemanticsLabel("Outside LongPress"));

        Assert.Empty(outsideCalls);

        PlatformDispatcher.Instance.OnSemanticsActionEvent!(new SemanticsActionEvent(
            Type: SemanticsActions.LongPress,
            NodeId: outsideNode.Id,
            ViewId: tester.View.ViewId));
        tester.Pump();

        Assert.Equal((string[])["region"], outsideCalls);
        handle.Dispose();
    }
}
