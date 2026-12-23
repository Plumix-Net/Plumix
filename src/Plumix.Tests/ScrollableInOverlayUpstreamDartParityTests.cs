using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/scrollable_in_overlay_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ScrollableInOverlayUpstreamDartParityTests
{
    [Fact(DisplayName = "Can dispose ScrollPosition when hasPixels is false")]
    public void CanDisposeScrollPositionWhenHasPixelsIsFalse()
    {
        ScrollPosition position = new ScrollPositionWithSingleContext(
            initialPixels: null,
            keepScrollOffset: false,
            physics: new AlwaysScrollableScrollPhysics(),
            context: new ScrollableState());

        Assert.False(position.HasPixels);
        position.Dispose();
    }

    [Fact(DisplayName = "scrollable in hidden overlay does not crash when unhidden")]
    public void ScrollableInHiddenOverlayDoesNotCrashWhenUnhidden()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/44269.
        var entry1 = new OverlayEntry(
            maintainState: true,
            opaque: true,
            builder: context => new SingleChildScrollView(
                scrollDirection: Axis.Horizontal,
                child: new Row(children: [new Text("Main")])));
        tester.AddTearDown(() =>
        {
            entry1.Remove();
            entry1.Dispose();
        });

        var entry2 = new OverlayEntry(maintainState: true, opaque: true, builder: context => new Text("number2"));
        tester.AddTearDown(() => entry2.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(initialEntries: [entry1, entry2])));

        entry2.Remove();
        tester.Pump();
        Assert.Null(tester.TakeException());
    }
}
