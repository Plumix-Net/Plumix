using IDictionary = System.Collections.IDictionary;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/raw_tooltip_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RawTooltipDartParityTests
{
    private const string TooltipText = "TIP";

    [Fact(DisplayName = "Does tooltip end up in the right place - center")]
    public void DoesTooltipEndUpInTheRightPlaceCenter()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 300.0,
                                top: 0.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new Text(
                                        TooltipText)),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        /********************* 800x600 screen
        *      o            * y=0
        *   +----+          * \- (5.0 padding in height)
        *   |    |          * |- 20 height
        *   +----+          * /- (5.0 padding in height)
        *                   *
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Offset tipInGlobal = tip.LocalToGlobal(tip.Size.TopCenter(Offset.Zero));
        // The exact position of the left side depends on the font the test framework
        // happens to pick, so we don't test that.
        Assert.Equal(300.0, tipInGlobal.Dx);
        Assert.Equal(0.0, tipInGlobal.Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - top left")]
    public void DoesTooltipEndUpInTheRightPlaceTopLeft()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 0.0,
                                top: 0.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new Padding(
                                        insets: EdgeInsets.Symmetric(vertical: 5.0),
                                        child: new SizedBox(height: 20.0, child: new Text(TooltipText)))),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        /********************* 800x600 screen
        *o                  * y=0
        *+----+             * \- (5.0 padding in height)
        *|    |             * |- 20 height
        *+----+             * /- (5.0 padding in height)
        *                   *
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(30.0, tip.Size.Height);
        // 20.0 height + 5.0 padding * 2 (top, bottom)
        Assert.Equal(new Offset(10.0, 0.0), tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)));
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center prefer above fits")]
    public void DoesTooltipEndUpInTheRightPlaceCenterPreferAboveFits()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 400.0,
                                top: 300.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new SizedBox(
                                        height: 100.0,
                                        child: new Text(TooltipText))),
                                    positionDelegate: context => PaintingGeometry.PositionDependentBox(
                                        size: context.OverlaySize,
                                        childSize: context.TooltipSize,
                                        target: context.Target,
                                        preferBelow: false),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        /********************* 800x600 screen
        *        ___        * }- 10.0 margin
        *       |___|       * }-100.0 height
        *         o         * y=300.0
        *                   *
        *                   *
        *                   *
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(100.0, tip.Size.Height);
        Assert.Equal(200.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(300.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center prefer above does not fit")]
    public void DoesTooltipEndUpInTheRightPlaceCenterPreferAboveDoesNotFit()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 400.0,
                                top: 299.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new SizedBox(
                                        height: 190.0,
                                        child: new Text(TooltipText))),
                                    positionDelegate: context => PaintingGeometry.PositionDependentBox(
                                        size: context.OverlaySize,
                                        childSize: context.TooltipSize,
                                        target: context.Target,
                                        preferBelow: false),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        // we try to put it here but it doesn't fit:
        /********************* 800x600 screen
        *        ___        * }- 10.0 margin
        *       |___|       * }-190.0 height (starts at y=9.0)
        *         o         * y=299.0
        *                   *
        *                   *
        *                   *
        *********************/
        // so we put it here:
        /********************* 800x600 screen
        *                   *
        *                   *
        *         o         * y=299.0
        *       |___|       * }-190.0 height
        *                   * }- 10.0 margin
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(109.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(299.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - center prefer below fits")]
    public void DoesTooltipEndUpInTheRightPlaceCenterPreferBelowFits()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 400.0,
                                top: 300.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new SizedBox(
                                        height: 190.0,
                                        child: new Text(TooltipText))),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        /********************* 800x600 screen
        *                   *
        *                   *
        *         o         * y=300.0
        *       |___|       * }-190.0 height
        *                   * }- 10.0 margin
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(190.0, tip.Size.Height);
        Assert.Equal(300.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(490.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - way off to the right")]
    public void DoesTooltipEndUpInTheRightPlaceWayOffToTheRight()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 1600.0,
                                top: 300.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new Padding(
                                        insets: EdgeInsets.Only(bottom: 10.0),
                                        child: new SizedBox(height: 10.0, child: new Text(TooltipText)))),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        /********************* 800x600 screen
        *                   *
        *                   *
        *                   * y=300.0;   target -->   o
        *             |___| * }-10.0 height
        *                   *
        *                   * }-10.0 margin
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(20.0, tip.Size.Height);
        Assert.Equal(300.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(790.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dx);
        Assert.Equal(320.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Does tooltip end up in the right place - near the edge")]
    public void DoesTooltipEndUpInTheRightPlaceNearTheEdge()
    {
        using var tester = new FrameworkDartTester();
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 780.0,
                                top: 300.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new Placeholder(child: new Padding(
                                        insets: EdgeInsets.Only(bottom: 10.0),
                                        child: new SizedBox(height: 10.0, child: new Text(TooltipText)))),
                                    child: SizedBox.Shrink())),
                        ])),
                ])));
        tooltipKey.CurrentState?.EnsureTooltipVisible();
        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        /********************* 800x600 screen
        *                   *
        *                   *
        *                o  * y=300.0
        *             |___| * }-10.0 height
        *                   *
        *                   * }-10.0 margin
        *********************/
        RenderBox tip = tester.RenderObject<RenderBox>(FindTooltipContainer(TooltipText));
        Assert.Equal(20.0, tip.Size.Height);
        Assert.Equal(300.0, tip.LocalToGlobal(tip.Size.TopLeft(Offset.Zero)).Dy);
        Assert.Equal(790.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dx);
        Assert.Equal(320.0, tip.LocalToGlobal(tip.Size.BottomRight(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "RawTooltip overlay respects ambient Directionality")]
    public void RawTooltipOverlayRespectsAmbientDirectionality()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/40702.
        Widget BuildApp(string text, TextDirection textDirection)
        {
            return new WidgetsApp(
                color: new Color(0x00000000),
                pageRouteBuilder: (settings, builder) =>
                    new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                    context)),
                home: new Directionality(
                    textDirection: textDirection,
                    child: new Center(child: new RawTooltip(
                        semanticsTooltip: text,
                        tooltipBuilder: (context, animation) => new Text(TooltipText),
                        child: new Container(width: 100.0, height: 100.0, color: new Color(0xff00ff00))))));
        }

        tester.PumpWidget(BuildApp(TooltipText, TextDirection.Rtl));
        tester.LongPress(Find.ByType<RawTooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        RenderParagraph tooltipRenderParagraph = tester.RenderObject<RenderParagraph>(Find.Text(TooltipText));
        Assert.Equal(TextDirection.Rtl, tooltipRenderParagraph.TextDirection);

        tester.Pump(TimeSpan.FromSeconds(10));
        tester.PumpAndSettle();
        tester.Pump();

        tester.PumpWidget(BuildApp(TooltipText, TextDirection.Ltr));
        tester.LongPress(Find.ByType<RawTooltip>());
        Finds.OneWidget(Find.Text(TooltipText));
        tooltipRenderParagraph = tester.RenderObject<RenderParagraph>(Find.Text(TooltipText));
        Assert.Equal(TextDirection.Ltr, tooltipRenderParagraph.TextDirection);
    }

    [Fact(DisplayName = "RawTooltip stays after long press")]
    public void RawTooltipStaysAfterLongPress()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                positionDelegate: context => PaintingGeometry.PositionDependentBox(
                    size: context.OverlaySize,
                    childSize: context.TooltipSize,
                    target: context.Target,
                    preferBelow: context.PreferBelow,
                    verticalOffset: 24.0),
                child: new SizedBox(height: 100.0, width: 100.0)))));

        Finder tooltip = Find.ByType<RawTooltip>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(tooltip), kind: PointerDeviceKind.Touch);

        // long press reveals tooltip
        tester.Pump(GestureConstants.LongPressTimeout);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text(TooltipText));
        gesture.Up();

        // tap (down, up) gesture hides tooltip, since its not
        // a long press
        tester.Tap(tooltip);
        tester.Pump();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));

        // long press once more
        gesture = tester.StartGesture(tester.GetCenter(tooltip), kind: PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(300));
        Finds.Nothing(Find.Text(TooltipText));

        tester.Pump(GestureConstants.LongPressTimeout);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text(TooltipText));

        // keep holding the long press, should still show tooltip
        tester.Pump(GestureConstants.LongPressTimeout);
        Finds.OneWidget(Find.Text(TooltipText));
        gesture.Up();
    }

    [Fact(DisplayName = "RawTooltip dismiss countdown begins on long press release")]
    public void RawTooltipDismissCountdownBeginsOnLongPressRelease()
    {
        using var tester = new FrameworkDartTester();
        // Specs: https://github.com/flutter/flutter/issues/4182
        var touchDelay = TimeSpan.FromSeconds(1);
        var eternity = TimeSpan.FromDays(9999);
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.LongPress, touchDelay: touchDelay);

        Finder tooltip = Find.ByType<RawTooltip>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(tooltip), kind: PointerDeviceKind.Touch);

        tester.Pump(GestureConstants.LongPressTimeout);
        Finds.OneWidget(Find.Text(TooltipText));
        // Keep holding to prevent the tooltip from dismissing.
        tester.Pump(eternity);
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.Up();
        tester.Pump();
        Finds.OneWidget(Find.Text(TooltipText));

        tester.Pump(touchDelay);
        tester.Pump(TimeSpan.FromMilliseconds(500));
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "RawTooltip is dismissed after a long press and touchDelay expired")]
    public void RawTooltipIsDismissedAfterALongPressAndTouchDelayExpired()
    {
        using var tester = new FrameworkDartTester();
        var touchDelay = TimeSpan.FromSeconds(3);
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.LongPress, touchDelay: touchDelay);

        Finder tooltip = Find.ByType<RawTooltip>();
        TestGesture gesture = tester.StartGesture(tester.GetCenter(tooltip), kind: PointerDeviceKind.Touch);

        // Long press reveals tooltip
        tester.Pump(GestureConstants.LongPressTimeout);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text(TooltipText));
        gesture.Up();

        // Tooltip is dismissed after touchDelay expired
        tester.Pump(touchDelay);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "RawTooltip is dismissed after a tap and touchDelay expired")]
    public void RawTooltipIsDismissedAfterATapAndTouchDelayExpired()
    {
        using var tester = new FrameworkDartTester();
        var touchDelay = TimeSpan.FromSeconds(3);
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap, touchDelay: touchDelay);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finds.OneWidget(Find.Text(TooltipText));

        // Tooltip is dismissed after touchDelay expired
        tester.Pump(touchDelay);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "RawTooltip is dismissed after tap to dismiss immediately")]
    public void RawTooltipIsDismissedAfterTapToDismissImmediately()
    {
        using var tester = new FrameworkDartTester();
        // This test relies on not ignoring pointer events.
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap, ignorePointer: false);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        // Tap to trigger the tooltip.
        TestGestureTap(tester, tooltip);
        Finds.OneWidget(Find.Text(TooltipText));

        // Tap to dismiss the tooltip. Tooltip is dismissed immediately.
        TestGestureTap(tester, Find.Text(TooltipText));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip is not dismissed after tap if enableTapToDismiss is false")]
    public void TooltipIsNotDismissedAfterTapIfEnableTapToDismissIsFalse()
    {
        using var tester = new FrameworkDartTester();
        // This test relies on not ignoring pointer events.
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap, enableTapToDismiss: false, ignorePointer: false);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        // Tap to trigger the tooltip.
        TestGestureTap(tester, tooltip);
        Finds.OneWidget(Find.Text(TooltipText));

        // Tap the tooltip. The tooltip is not dismissed.
        TestGestureTap(tester, Find.Text(TooltipText));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.OneWidget(Find.Text(TooltipText));
    }

    [Fact(DisplayName =
        "Tooltip is dismissed after a tap and touchDelay expired when competing with a GestureDetector")]
    public void TooltipIsDismissedAfterATapAndTouchDelayExpiredWhenCompetingWithAGestureDetector()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/98854
        var touchDelay = TimeSpan.FromSeconds(3);
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new GestureDetector(
                onVerticalDragStart: _ => { },
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    triggerMode: TooltipTriggerMode.Tap,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    touchDelay: touchDelay,
                    child: new SizedBox(width: 100.0, height: 100.0)))));
        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        tester.Tap(tooltip);
        // Wait for GestureArena disambiguation, delay is kPressTimeout to disambiguate
        // between onTap and onVerticalDragStart
        tester.Pump(GestureConstants.PressTimeout);
        Finds.OneWidget(Find.Text(TooltipText));

        // Tooltip is dismissed after touchDelay expired
        tester.Pump(touchDelay);
        tester.Pump(TimeSpan.FromMilliseconds(10));
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Dispatch the mouse events before tip overlay detached")]
    public void DispatchTheMouseEventsBeforeTipOverlayDetached()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/96890
        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        // Trigger the tip overlay.
        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);

        // Remove the `Tooltip` widget.
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Center(child: SizedBox.Shrink())));

        // The tooltip should be removed, including the overlay child.
        Finds.Nothing(Find.Text(TooltipText));
        Finds.Nothing(Find.ByTooltip(TooltipText));
    }

    [Fact(DisplayName = "Calling ensureTooltipVisible on an unmounted RawTooltipState returns false")]
    public void CallingEnsureTooltipVisibleOnAnUnmountedRawTooltipStateReturnsFalse()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/95851
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        RawTooltipState tooltipState = tester.State<RawTooltipState>(Find.ByType<RawTooltip>());
        Assert.True(tooltipState.EnsureTooltipVisible());

        // Remove the tooltip.
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            builder: (context, navigator) => new Center(child: SizedBox.Shrink())));

        Assert.False(tooltipState.EnsureTooltipVisible());
    }

    [Fact(DisplayName = "Tooltip shows/hides when hovered")]
    public void TooltipShowsHidesWhenHovered()
    {
        using var tester = new FrameworkDartTester();
        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait a looong time to make sure that it doesn't go away if the mouse is
        // still over the widget.
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        tester.Pump();

        // Wait for it to disappear.
        tester.PumpAndSettle();
        gesture.RemovePointer();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip shows without delay when the mouse moves from another tooltip")]
    public void TooltipShowsWithoutDelayWhenTheMouseMovesFromAnotherTooltip()
    {
        using var tester = new FrameworkDartTester();
        var hoverDelay = TimeSpan.FromMilliseconds(700);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Column(
                children:
                [
                    new RawTooltip(
                        semanticsTooltip: "first tooltip",
                        tooltipBuilder: (context, animation) => new Text("first tooltip"),
                        hoverDelay: hoverDelay,
                        child: new SizedBox(width: 100.0, height: 100.0)),
                    new RawTooltip(
                        semanticsTooltip: "last tooltip",
                        tooltipBuilder: (context, animation) => new Text("last tooltip"),
                        hoverDelay: hoverDelay,
                        child: new SizedBox(width: 100.0, height: 100.0)),
                ])));

        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(Find.ByType<RawTooltip>().First));
        tester.Pump();
        // Wait for the first tooltip to appear.
        tester.Pump(hoverDelay);
        Finds.OneWidget(Find.Text("first tooltip"));
        Finds.Nothing(Find.Text("last tooltip"));

        // Move to the second tooltip and expect it to show up immediately.
        gesture.MoveTo(tester.GetCenter(Find.ByType<RawTooltip>().Last));
        tester.Pump();
        Finds.Nothing(Find.Text("first tooltip"));
        Finds.OneWidget(Find.Text("last tooltip"));
    }

    [Fact(DisplayName = "Tooltip shows/hides when the mouse hovers, and then exits and re-enters in quick succession")]
    public void TooltipShowsHidesWhenTheMouseHoversAndThenExitsAndReEntersInQuickSuccession()
    {
        using var tester = new FrameworkDartTester();
        var hoverDelay = TimeSpan.FromMilliseconds(700);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                hoverDelay: hoverDelay,
                dismissDelay: hoverDelay,
                child: new SizedBox(width: 100.0, height: 100.0)))));

        void MouseEnterAndWaitUntilVisible()
        {
            gesture.MoveTo(tester.GetCenter(Find.ByType<RawTooltip>()));
            tester.Pump();
            tester.Pump(hoverDelay);
            tester.PumpAndSettle();
            Finds.OneWidget(Find.Text(TooltipText));
        }

        void MouseExit()
        {
            gesture.MoveTo(Offset.Zero);
            tester.Pump();
        }

        void PerformSequence(IEnumerable<Action> actions)
        {
            foreach (var action in actions)
            {
                action();
            }
        }

        PerformSequence([MouseEnterAndWaitUntilVisible]);
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait for reset.
        MouseExit();
        tester.Pump(TimeSpan.FromHours(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));

        PerformSequence([MouseEnterAndWaitUntilVisible, MouseExit, MouseEnterAndWaitUntilVisible]);
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait for reset.
        MouseExit();
        tester.Pump(TimeSpan.FromHours(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));

        PerformSequence(
            [
                MouseEnterAndWaitUntilVisible,
                MouseExit,
                MouseEnterAndWaitUntilVisible,
                MouseExit,
                MouseEnterAndWaitUntilVisible,
            ]);
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait for reset.
        MouseExit();
        tester.Pump(TimeSpan.FromHours(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip text is also hoverable")]
    public void TooltipTextIsAlsoHoverable()
    {
        using var tester = new FrameworkDartTester();
        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                semanticsTooltip: TooltipText,
                child: new Text("I am tool tip")))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);
        Finds.OneWidget(Find.Text(TooltipText));

        // Wait a looong time to make sure that it doesn't go away if the mouse is
        // still over the widget.
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        // Hover to the tooltip text and verify the tooltip doesn't go away.
        gesture.MoveTo(tester.GetTopLeft(Find.Text(TooltipText)));
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        tester.Pump();

        // Wait for it to disappear.
        tester.PumpAndSettle();
        gesture.RemovePointer();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip should not show more than one tooltip when hovered")]
    public void TooltipShouldNotShowMoreThanOneTooltipWhenHovered()
    {
        using var tester = new FrameworkDartTester();
        var hoverDelay = TimeSpan.FromMilliseconds(500);
        var innerKey = new UniqueKey();
        var outerKey = new UniqueKey();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: "Outer",
                tooltipBuilder: (context, animation) => new Text("Outer"),
                child: new Container(
                    key: outerKey,
                    width: 100.0,
                    height: 100.0,
                    alignment: Alignment.CenterRight,
                    child: new RawTooltip(
                        semanticsTooltip: "Inner",
                        tooltipBuilder: (context, animation) => new Text("Inner"),
                        child: new SizedBox(key: innerKey, width: 25.0, height: 100.0)))))));

        TestGesture? gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture?.RemovePointer());

        // Both the inner and outer containers have tooltips associated with them, but only
        // the currently hovered one should appear, even though the pointer is inside both.
        Finder outer = Find.ByKey(outerKey);
        Finder inner = Find.ByKey(innerKey);
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(outer));
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(inner));
        tester.Pump();

        // Wait for it to appear.
        tester.Pump(hoverDelay);

        Finds.Nothing(Find.Text("Outer"));
        Finds.OneWidget(Find.Text("Inner"));
        gesture.MoveTo(tester.GetCenter(outer));
        tester.Pump();
        // Wait for it to switch.
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Outer"));
        Finds.Nothing(Find.Text("Inner"));

        gesture.MoveTo(Offset.Zero);

        // Wait for all tooltips to disappear.
        tester.PumpAndSettle();
        gesture.RemovePointer();
        gesture = null;
        Finds.Nothing(Find.Text("Outer"));
        Finds.Nothing(Find.Text("Inner"));
    }

    [Fact(DisplayName = "Tooltip can be dismissed by escape key")]
    public void TooltipCanBeDismissedByEscapeKey()
    {
        using var tester = new FrameworkDartTester();
        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture? gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() =>
        {
            if (gesture != null)
            {
                gesture.RemovePointer();
                return;
            }
        });
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new ColoredBox(color: new Color(0xff0000ff)),
                child: new Text("I am tool tip")))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);
        Finds.OneWidget(Find.ByType<ColoredBox>());

        // Try to dismiss the tooltip with the shortcut key.
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.ByType<ColoredBox>());

        gesture.MoveTo(Offset.Zero);
        tester.PumpAndSettle();
        gesture.RemovePointer();
        gesture = null;
    }

    [Fact(DisplayName = "Multiple Tooltips are dismissed by escape key")]
    public void MultipleTooltipsAreDismissedByEscapeKey()
    {
        using var tester = new FrameworkDartTester();
        TimeSpan hoverDelay = TimeSpan.Zero;
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new Column(
                children:
                [
                    new RawTooltip(
                        semanticsTooltip: "tooltip1",
                        touchDelay: TimeSpan.FromDays(1),
                        tooltipBuilder: (context, animation) => new Text("message1"),
                        child: new Text("tooltip1")),
                    new Spacer(flex: 2),
                    new RawTooltip(
                        semanticsTooltip: "tooltip2",
                        touchDelay: TimeSpan.FromDays(1),
                        tooltipBuilder: (context, animation) => new Text("message2"),
                        child: new Text("tooltip2")),
                ]))));

        tester.State<RawTooltipState>(Find.ByTooltip("tooltip1")).EnsureTooltipVisible();
        tester.State<RawTooltipState>(Find.ByTooltip("tooltip2")).EnsureTooltipVisible();
        tester.Pump();
        tester.Pump(hoverDelay);
        // Make sure both messages are on the screen.
        Finds.OneWidget(Find.Text("message1"));
        Finds.OneWidget(Find.Text("message2"));

        // Try to dismiss the tooltip with the shortcut key
        tester.SendKeyEvent(LogicalKeyboardKey.Escape);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("message1"));
        Finds.Nothing(Find.Text("message2"));
    }

    [Fact(DisplayName = "Tooltip does not attempt to show after unmount")]
    public void TooltipDoesNotAttemptToShowAfterUnmount()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/54096.
        var hoverDelay = TimeSpan.FromSeconds(1);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.AddPointer();
        gesture.MoveTo(new Offset(1.0, 1.0));
        tester.Pump();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                hoverDelay: hoverDelay,
                child: new SizedBox(width: 100.0, height: 100.0)))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();

        // Pump another random widget to unmount the Tooltip widget.
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new SizedBox())));

        // If the issue regresses, an exception will be thrown while we are waiting.
        tester.Pump(hoverDelay);
    }

    [Fact(DisplayName = "Does tooltip contribute semantics")]
    public void DoesTooltipContributeSemantics()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new Stack(
                        children:
                        [
                            new Positioned(
                                left: 780.0,
                                top: 300.0,
                                child: new RawTooltip(
                                    key: tooltipKey,
                                    semanticsTooltip: TooltipText,
                                    tooltipBuilder: (context, animation) => new FadeTransition(
                                        opacity: animation,
                                        child: new Text(TooltipText)),
                                    child: new SizedBox(width: 10.0, height: 10.0))),
                        ])),
                ])));

        var expected = TestSemantics.Root(
            children: [TestSemantics.RootChild(id: 1, tooltip: "TIP", textDirection: TextDirection.Ltr)]);

        semantics.ExpectHasSemantics(expected, ignoreTransform: true, ignoreRect: true);

        // This triggers a rebuild of the semantics because the tree changes.
        tooltipKey.CurrentState?.EnsureTooltipVisible();

        tester.Pump(TimeSpan.FromSeconds(2));
        // faded in, show timer started (and at 0.0)
        var expected1 = TestSemantics.Root(
            children:
            [
                TestSemantics.RootChild(
                    id: 1,
                    tooltip: "TIP",
                    textDirection: TextDirection.Ltr,
                    children: [new TestSemantics(id: 2)]),
            ]);
        semantics.ExpectHasSemantics(expected1, ignoreTransform: true, ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Tooltip semantics does not merge into child")]
    public void TooltipSemanticsDoesNotMergeIntoChild()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);
        var tooltipKey = new LabeledGlobalKey<RawTooltipState>(null);
        OverlayEntry entry = null!;
        tester.AddTearDown(() => DartMatchers.Also(
            entry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Overlay(
                initialEntries:
                [
                    entry = new OverlayEntry(builder: context => new ListView(
                        children:
                        [
                            new Text("before"),
                            new RawTooltip(
                                key: tooltipKey,
                                tooltipBuilder: (context, animation) => new FadeTransition(
                                    opacity: animation,
                                    child: new Text("B")),
                                touchDelay: TimeSpan.FromSeconds(50),
                                semanticsTooltip: "B",
                                child: new Text("child")),
                            new Text("after"),
                        ])),
                ])));

        tooltipKey.CurrentState?.EnsureTooltipVisible();

        // Starts the animation.
        tester.Pump();
        // Make sure the fade in animation has started and the tooltip isn't transparent.
        tester.Pump(TimeSpan.FromSeconds(2));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    new TestSemantics(
                        id: 1,
                        children:
                        [
                            new TestSemantics(
                                id: 5,
                                flags: SemanticsFlags.HasImplicitScrolling,
                                children:
                                [
                                    new TestSemantics(id: 2, label: "before"),
                                    new TestSemantics(
                                        id: 3,
                                        label: "child",
                                        tooltip: "B",
                                        children:
                                        [
                                            new TestSemantics(id: 6, children: [new TestSemantics(id: 7, label: "B")]),
                                        ]),
                                    new TestSemantics(id: 4, label: "after"),
                                ]),
                        ]),
                ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Haptic feedback")]
    public void HapticFeedback()
    {
        using var tester = new FrameworkDartTester();
        var feedback = new FeedbackTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: "Foo",
                tooltipBuilder: (context, animation) => new Text("Foo"),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        tester.LongPress(Find.ByType<RawTooltip>());
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
        Assert.Equal(1, feedback.HapticCount);

        feedback.Dispose();
    }

    [Fact(DisplayName = "Semantics included")]
    public void SemanticsIncluded()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: "Foo",
                tooltipBuilder: (context, animation) => new Text("Foo"),
                child: new Text("Bar")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        id: 0,
                        children:
                        [
                            new TestSemantics(
                                id: 1,
                                children:
                                [
                                    new TestSemantics(
                                        id: 2,
                                        tooltip: "Foo",
                                        label: "Bar",
                                        textDirection: TextDirection.Ltr),
                                ]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantics excluded")]
    public void SemanticsExcluded()
    {
        using var tester = new FrameworkDartTester();
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: null,
                tooltipBuilder: (context, animation) => new Text("Foo"),
                child: new Text("Bar")))));

        semantics.ExpectHasSemantics(
            TestSemantics.Root(
                children:
                [
                    TestSemantics.RootChild(
                        children:
                        [
                            new TestSemantics(
                                children: [new TestSemantics(label: "Bar", textDirection: TextDirection.Ltr)]),
                        ]),
                ]),
            ignoreRect: true,
            ignoreId: true,
            ignoreTransform: true);

        semantics.Dispose();
    }

    [DebugOnlyFact(DisplayName = "has semantic events")]
    public void HasSemanticEvents()
    {
        using var tester = new FrameworkDartTester();
        List<object> semanticEvents = [];
        tester.Binding.SetMockMessageHandler(
            SystemChannels.Accessibility.Name,
            message =>
            {
                semanticEvents.Add(SystemChannels.Accessibility.Codec.DecodeMessage(message)!);
                return Task.FromResult<ByteData?>(null);
            });
        var semantics = new SemanticsTester(tester);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: "Foo",
                tooltipBuilder: (context, animation) => new Text("Foo"),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        tester.LongPress(Find.ByType<RawTooltip>());
        RenderObject @object = tester.FirstRenderObject<RenderObject>(Find.ByType<RawTooltip>());

        Assert.Equal(2, semanticEvents.Count);
        Dictionary<string, IDictionary> events = semanticEvents.Cast<IDictionary>().ToDictionary(
            entry => (string)entry["type"]!);
        Assert.Equal(FindDebugSemantics(@object).Id, Convert.ToInt32(events["longPress"]["nodeId"]));
        Assert.Empty((IDictionary)events["longPress"]["data"]!);
        Assert.Equal("Foo", ((IDictionary)events["tooltip"]["data"]!)["message"]);
        semantics.Dispose();
        tester.Binding.SetMockMessageHandler(SystemChannels.Accessibility.Name, null);
    }

    [DebugOnlyFact(DisplayName = "default RawTooltip debugFillProperties")]
    public void DefaultRawTooltipDebugFillProperties()
    {
        using var tester = new FrameworkDartTester();
        var builder = new DiagnosticPropertiesBuilder();

        new RawTooltip(
            semanticsTooltip: "message",
            tooltipBuilder: (context, animation) => new Text("message"),
            child: SizedBox.Shrink()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal(
            (string[])
            [
                "\"message\"",
                "hover delay: 0:00:00.000000",
                "touch delay: 0:00:01.500000",
                "dismiss delay: 0:00:00.100000",
                "triggerMode: TooltipTriggerMode.longPress",
                "enableFeedback: true",
            ],
            description);
    }

    [DebugOnlyFact(DisplayName = "RawTooltip implements debugFillProperties")]
    public void RawTooltipImplementsDebugFillProperties()
    {
        using var tester = new FrameworkDartTester();
        var builder = new DiagnosticPropertiesBuilder();

        // Not checking controller, inputFormatters, focusNode
        new RawTooltip(
            key: new ValueKey<string>("foo"),
            tooltipBuilder: (context, animation) => new Text("message"),
            semanticsTooltip: "message",
            hoverDelay: TimeSpan.FromSeconds(1),
            touchDelay: TimeSpan.FromSeconds(2),
            triggerMode: TooltipTriggerMode.Manual,
            child: SizedBox.Shrink()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(node => !node.IsFiltered(DiagnosticLevel.Info)).Select(
            node => node.ToString()).ToList();

        Assert.Equal(
            (string[])
            [
                "\"message\"",
                "hover delay: 0:00:01.000000",
                "touch delay: 0:00:02.000000",
                "dismiss delay: 0:00:00.100000",
                "triggerMode: TooltipTriggerMode.manual",
                "enableFeedback: true",
            ],
            description);
    }

    [Fact(DisplayName = "Tooltip triggers on tap when trigger mode is tap")]
    public void TooltipTriggersOnTapWhenTriggerModeIsTap()
    {
        using var tester = new FrameworkDartTester();
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finds.OneWidget(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip triggers on long press when mode is long press")]
    public void TooltipTriggersOnLongPressWhenModeIsLongPress()
    {
        using var tester = new FrameworkDartTester();
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.LongPress);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureLongPress(tester, tooltip);
        Finds.OneWidget(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip does not trigger on tap when trigger mode is longPress")]
    public void TooltipDoesNotTriggerOnTapWhenTriggerModeIsLongPress()
    {
        using var tester = new FrameworkDartTester();
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.LongPress);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip does not trigger when trigger mode is manual")]
    public void TooltipDoesNotTriggerWhenTriggerModeIsManual()
    {
        using var tester = new FrameworkDartTester();
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Manual);

        Finder tooltip = Find.ByType<RawTooltip>();
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureTap(tester, tooltip);
        Finds.Nothing(Find.Text(TooltipText));

        TestGestureLongPress(tester, tooltip);
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip onTriggered is called when Tooltip triggers")]
    public void TooltipOnTriggeredIsCalledWhenTooltipTriggers()
    {
        using var tester = new FrameworkDartTester();
        bool onTriggeredCalled = false;
        void OnTriggered() => onTriggeredCalled = true;

        SetWidgetForTooltipMode(tester, TooltipTriggerMode.LongPress, onTriggered: OnTriggered);
        Finder tooltip = Find.ByType<RawTooltip>();
        TestGestureLongPress(tester, tooltip);
        Assert.True(onTriggeredCalled);

        onTriggeredCalled = false;
        SetWidgetForTooltipMode(tester, TooltipTriggerMode.Tap, onTriggered: OnTriggered);
        tooltip = Find.ByType<RawTooltip>();
        TestGestureTap(tester, tooltip);
        Assert.True(onTriggeredCalled);
    }

    [Fact(DisplayName = "Tooltip onTriggered is not called when Tooltip is hovered")]
    public void TooltipOnTriggeredIsNotCalledWhenTooltipIsHovered()
    {
        using var tester = new FrameworkDartTester();
        bool onTriggeredCalled = false;
        void OnTriggered() => onTriggeredCalled = true;

        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                onTriggered: OnTriggered,
                child: new SizedBox(width: 100.0, height: 100.0)))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);
        Assert.False(onTriggeredCalled);
    }

    [Fact(DisplayName = "dismissAllToolTips dismisses hovered tooltips")]
    public void DismissAllToolTipsDismissesHoveredTooltips()
    {
        using var tester = new FrameworkDartTester();
        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                positionDelegate: context => PaintingGeometry.PositionDependentBox(
                    size: context.OverlaySize,
                    childSize: context.TooltipSize,
                    target: context.Target,
                    preferBelow: context.PreferBelow,
                    verticalOffset: 24.0),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        Assert.True(RawTooltip.DismissAllToolTips());
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Hovered tooltips do not dismiss after touchDelay")]
    public void HoveredTooltipsDoNotDismissAfterTouchDelay()
    {
        using var tester = new FrameworkDartTester();
        TimeSpan hoverDelay = TimeSpan.Zero;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(Offset.Zero);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: new SizedBox(width: 100.0, height: 100.0)))));

        Finder tooltip = Find.ByType<RawTooltip>();
        gesture.MoveTo(tester.GetCenter(tooltip));
        tester.Pump();
        // Wait for it to appear.
        tester.Pump(hoverDelay);
        Finds.OneWidget(Find.Text(TooltipText));
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        tester.LongPressAt(tester.GetCenter(tooltip));
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        // Still visible.
        Finds.OneWidget(Find.Text(TooltipText));

        // Still visible.
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();

        // The tooltip is no longer hovered and becomes invisible.
        gesture.MoveTo(Offset.Zero);
        tester.Pump(TimeSpan.FromDays(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Hovered tooltips with touchDelay set do dismiss when hovering elsewhere")]
    public void HoveredTooltipsWithTouchDelaySetDoDismissWhenHoveringElsewhere()
    {
        using var tester = new FrameworkDartTester();
        var touchDelay = TimeSpan.FromSeconds(1);

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                touchDelay: touchDelay,
                child: new SizedBox(width: 100.0, height: 100.0)))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.MoveTo(tester.GetCenter(Find.ByTooltip(TooltipText)));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        // Set a duration equal to the default exit
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Hovered tooltips hide after stopping the hover")]
    public void HoveredTooltipsHideAfterStoppingTheHover()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    child: SizedBox.Expand())))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.MoveTo(tester.GetCenter(Find.ByTooltip(TooltipText)));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Hovered tooltips hide after stopping the hover and dismissDelay expires")]
    public void HoveredTooltipsHideAfterStoppingTheHoverAndDismissDelayExpires()
    {
        using var tester = new FrameworkDartTester();
        var dismissDelay = TimeSpan.FromSeconds(1);
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    dismissDelay: dismissDelay,
                    child: SizedBox.Expand())))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => gesture.RemovePointer());
        gesture.MoveTo(tester.GetCenter(Find.ByTooltip(TooltipText)));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text(TooltipText));

        gesture.MoveTo(Offset.Zero);
        tester.Pump(TimeSpan.FromMilliseconds(100));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        tester.Pump(TimeSpan.FromSeconds(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip should not be shown with empty message (with child)")]
    public void TooltipShouldNotBeShownWithEmptyMessageWithChild()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: new Text(TooltipText))));
        Finds.OneWidget(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip should not be shown with empty message (without child)")]
    public void TooltipShouldNotBeShownWithEmptyMessageWithoutChild()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: SizedBox.Shrink())));
        Finds.Nothing(Find.Text(TooltipText));
        if (TooltipText.Length == 0)
        {
            Finds.OneWidget(Find.ByType<SizedBox>());
        }
    }

    [Fact(DisplayName = "Tooltip trigger mode ignores mouse events")]
    public void TooltipTriggerModeIgnoresMouseEvents()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: SizedBox.Expand())));

        TestGesture mouseGesture = tester.StartGesture(
            tester.GetCenter(Find.ByTooltip(TooltipText)),
            kind: PointerDeviceKind.Mouse);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        mouseGesture.Up();

        tester.Pump();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));

        TestGesture touchGesture = tester.StartGesture(
            tester.GetCenter(Find.ByTooltip(TooltipText)),
            kind: PointerDeviceKind.Touch);
        tester.Pump(GestureConstants.LongPressTimeout + GestureConstants.PressTimeout);
        touchGesture.Up();

        tester.Pump();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip does not block other mouse regions")]
    public void TooltipDoesNotBlockOtherMouseRegions()
    {
        using var tester = new FrameworkDartTester();
        bool entered = false;

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new MouseRegion(
                onEnter: @event => entered = true,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    child: SizedBox.Expand()))));

        Assert.False(entered);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(tester.GetCenter(Find.ByType<RawTooltip>()));
        gesture.RemovePointer();

        Assert.True(entered);
    }

    [Fact(DisplayName = "Does not rebuild on mouse connect/disconnect")]
    public void DoesNotRebuildOnMouseConnectDisconnect()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/117627
        int buildCount = 0;
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                child: new Builder(builder: context =>
                {
                    buildCount += 1;
                    return SizedBox.Expand();
                }))));
        Assert.Equal(1, buildCount);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        tester.Pump();
        gesture.RemovePointer();
        tester.Pump();

        Assert.Equal(1, buildCount);
    }

    [Fact(DisplayName = "Hold mouse button down and hover over the Tooltip widget")]
    public void HoldMouseButtonDownAndHoverOverTheTooltipWidget()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    hoverDelay: TimeSpan.FromSeconds(1),
                    child: SizedBox.Expand())))));

        TestGesture mouseGesture = tester.StartGesture(Offset.Zero, kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => mouseGesture.RemovePointer());
        mouseGesture.MoveTo(tester.GetCenter(Find.ByTooltip(TooltipText)));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text(TooltipText));

        mouseGesture.Up();
        tester.Pump(TimeSpan.FromDays(10));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text(TooltipText));

        mouseGesture.MoveTo(Offset.Zero);
        tester.Pump(TimeSpan.FromSeconds(1));
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Hovered text should dismiss when clicked outside")]
    public void HoveredTextShouldDismissWhenClickedOutside()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    hoverDelay: TimeSpan.FromSeconds(1),
                    positionDelegate: context => PaintingGeometry.PositionDependentBox(
                        size: context.OverlaySize,
                        childSize: context.TooltipSize,
                        target: context.Target,
                        preferBelow: context.PreferBelow,
                        verticalOffset: 24.0),
                    child: SizedBox.Expand())))));

        // Avoid using startGesture here to avoid the PointDown event from also being
        // interpreted as a PointHover event by the Tooltip.
        TestGesture mouseGesture1 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => mouseGesture1.RemovePointer());
        mouseGesture1.MoveTo(tester.GetCenter(Find.ByTooltip(TooltipText)));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text(TooltipText));

        // Tapping on the Tooltip widget should dismiss the tooltip, since the
        // trigger mode is longPress.
        tester.Tap(Find.ByTooltip(TooltipText));
        tester.Pump();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
        mouseGesture1.RemovePointer();

        TestGesture mouseGesture2 = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => mouseGesture2.RemovePointer());
        mouseGesture2.MoveTo(tester.GetCenter(Find.ByTooltip(TooltipText)));
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.OneWidget(Find.Text(TooltipText));

        tester.TapAt(Offset.Zero);
        tester.Pump();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Mouse tap and hover over the Tooltip widget")]
    public void MouseTapAndHoverOverTheTooltipWidget()
    {
        using var tester = new FrameworkDartTester();
        // Regression test for https://github.com/flutter/flutter/issues/127575 .
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    hoverDelay: TimeSpan.FromSeconds(1),
                    child: SizedBox.Expand())))));

        // The PointDown event is also interpreted as a PointHover event by the
        // Tooltip. This should be pretty rare but since it's more of a tap event
        // than a hover event, the tooltip shouldn't show unless the triggerMode
        // is set to tap.
        TestGesture mouseGesture1 = tester.StartGesture(
            tester.GetCenter(Find.ByTooltip(TooltipText)),
            kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => mouseGesture1.RemovePointer());
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text(TooltipText));
        mouseGesture1.Up();
        mouseGesture1.RemovePointer();
        tester.Pump(TimeSpan.FromDays(10));
        tester.PumpAndSettle();

        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new Text(TooltipText),
                    hoverDelay: TimeSpan.FromSeconds(1),
                    triggerMode: TooltipTriggerMode.Tap,
                    child: SizedBox.Expand())))));

        TestGesture mouseGesture2 = tester.StartGesture(
            tester.GetCenter(Find.ByTooltip(TooltipText)),
            kind: PointerDeviceKind.Mouse);
        tester.AddTearDown(() => mouseGesture2.RemovePointer());
        // The tap should be ignored, since Tooltip does not track "trigger gestures"
        // for mouse devices.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        mouseGesture2.Up();
        tester.Pump(TimeSpan.FromSeconds(1));
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "Tooltip does not rebuild for show/hide animation")]
    public void TooltipDoesNotRebuildForShowHideAnimation()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: SizedBox.Square(
                dimension: 10.0,
                child: new RawTooltip(
                    semanticsTooltip: TooltipText,
                    tooltipBuilder: (context, animation) => new FadeTransition(
                        opacity: animation,
                        child: new Text(TooltipText)),
                    hoverDelay: TimeSpan.FromSeconds(1),
                    child: SizedBox.Expand())))));
        RawTooltipState tooltipState = tester.State<RawTooltipState>(Find.ByType<RawTooltip>());
        var element = (Element)tooltipState.Context;
        // The Tooltip widget itself is almost stateless thus doesn't need
        // rebuilding.
        Assert.False(element.Dirty);

        Assert.True(tooltipState.EnsureTooltipVisible());
        Assert.False(element.Dirty);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(element.Dirty);

        Assert.True(RawTooltip.DismissAllToolTips());
        Assert.False(element.Dirty);
        tester.Pump(TimeSpan.FromSeconds(1));
        Assert.False(element.Dirty);
    }

    [Fact(DisplayName = "Tooltip does not initialize animation controller in dispose process")]
    public void TooltipDoesNotInitializeAnimationControllerInDisposeProcess()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                hoverDelay: TimeSpan.FromSeconds(1),
                child: SizedBox.Square(dimension: 50.0)))));

        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<RawTooltip>()),
            kind: PointerDeviceKind.Touch);
        tester.PumpWidget(new SizedBox());
        Assert.Null(tester.TakeException());

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName =
        "Tooltip does not crash when showing the tooltip but the OverlayPortal is unmounted, during dispose")]
    public void TooltipDoesNotCrashWhenShowingTheTooltipButTheOverlayPortalIsUnmountedDuringDisp()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                hoverDelay: TimeSpan.FromSeconds(1),
                child: SizedBox.Square(dimension: 50.0)))));

        RawTooltipState tooltipState = tester.State<RawTooltipState>(Find.ByType<RawTooltip>());
        TestGesture gesture = tester.StartGesture(
            tester.GetCenter(Find.ByType<RawTooltip>()),
            kind: PointerDeviceKind.Touch);
        tooltipState.EnsureTooltipVisible();
        tester.PumpWidget(new SizedBox());
        Assert.Null(tester.TakeException());

        // Finish gesture to release resources.
        gesture.Up();
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Custom tooltip positioning - positionDelegate parameter")]
    public void CustomTooltipPositioningPositionDelegateParameter()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                semanticsTooltip: TooltipText,
                tooltipBuilder: (context, animation) => new Placeholder(child: new Text(TooltipText)),
                positionDelegate: context =>
                {
                    // Align on top right of box with bottom left of tooltip.
                    return new Offset(
                        context.Target.Dx + (context.TargetSize.Width / 2.0),
                        context.Target.Dy - (context.TargetSize.Height / 2.0) - context.TooltipSize.Height);
                },
                child: new SizedBox(width: 50.0, height: 50.0)))));

        tester.LongPress(Find.ByType<RawTooltip>());
        tester.Pump(TimeSpan.FromSeconds(1));

        Finds.OneWidget(Find.Text(TooltipText));

        Offset targetCenter = tester.GetCenter(Find.ByType<RawTooltip>());
        Offset tooltipPosition = tester.GetTopLeft(FindTooltipContainer(TooltipText));

        // The tooltip should be positioned at target + (25, -25-14).
        Assert.Equal(targetCenter.Dx + 25.0, tooltipPosition.Dx, 5.0);
        Assert.Equal(targetCenter.Dy - 25.0 - 14.0, tooltipPosition.Dy, 5.0);
    }

    [Fact(DisplayName = "RawTooltip ignores pointer events when ignorePointer is true")]
    public void RawTooltipIgnoresPointerEventsWhenIgnorePointerIsTrue()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawTooltip(
            semanticsTooltip: TooltipText,
            tooltipBuilder: (context, animation) => new Placeholder(child: new Text(TooltipText)),
            ignorePointer: true,
            child: new Text("Hover me")))));

        // Hover over the target widget.
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.AddTearDown(() => gesture.RemovePointer());

        Finder targetFinder = Find.Text("Hover me");
        gesture.MoveTo(tester.GetCenter(targetFinder));
        tester.Pump();

        // Wait for the tooltip to actually appear.
        tester.Pump(TimeSpan.FromMilliseconds(100));
        Finds.OneWidget(Find.Text(TooltipText));

        // Move the mouse to the tooltip overlay.
        Finder tooltipOverlayFinder = Find.Text(TooltipText);
        gesture.MoveTo(tester.GetCenter(tooltipOverlayFinder));
        tester.PumpAndSettle();

        // Verify the tooltip overlay is no longer displayed.
        Finds.Nothing(Find.Text(TooltipText));
    }

    [Fact(DisplayName = "RawTooltip does not crash at zero area")]
    public void RawTooltipDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.AddTearDown(tester.View.Reset);
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new RawTooltip(
            semanticsTooltip: TooltipText,
            tooltipBuilder: (_, _) => new Text("Y"),
            child: new Text("X")))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<RawTooltip>()));
    }

    private static Finder FindTooltipContainer(string tooltipText)
    {
        return Find.Ancestor(of: Find.Text(tooltipText), matching: Find.ByType<Placeholder>());
    }

    private static void SetWidgetForTooltipMode(
        FrameworkDartTester tester,
        TooltipTriggerMode triggerMode,
        TimeSpan? touchDelay = null,
        bool? enableTapToDismiss = null,
        TooltipTriggeredCallback? onTriggered = null,
        bool? ignorePointer = null)
    {
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0x00000000),
            pageRouteBuilder: (settings, builder) =>
                new PageRouteBuilder(pageBuilder: (context, animation, secondaryAnimation) => builder(
                context)),
            home: new Center(child: new RawTooltip(
                tooltipBuilder: (context, animation) => new Text(TooltipText),
                semanticsTooltip: TooltipText,
                triggerMode: triggerMode,
                onTriggered: onTriggered,
                touchDelay: touchDelay ?? TimeSpan.FromMilliseconds(1500),
                enableTapToDismiss: enableTapToDismiss ?? true,
                positionDelegate: context => PaintingGeometry.PositionDependentBox(
                    size: context.OverlaySize,
                    childSize: context.TooltipSize,
                    target: context.Target,
                    preferBelow: context.PreferBelow,
                    verticalOffset: 24.0),
                child: new SizedBox(width: 100.0, height: 100.0)))));
    }

    private static void TestGestureLongPress(FrameworkDartTester tester, Finder tooltip)
    {
        TestGesture gestureLongPress = tester.StartGesture(tester.GetCenter(tooltip), kind: PointerDeviceKind.Touch);
        tester.Pump();
        tester.Pump(GestureConstants.LongPressTimeout);
        gestureLongPress.Up();
        tester.Pump();
    }

    private static void TestGestureTap(FrameworkDartTester tester, Finder tooltip)
    {
        tester.Tap(tooltip);
        tester.Pump(TimeSpan.FromMilliseconds(10));
    }

    private static SemanticsNode FindDebugSemantics(RenderObject @object)
    {
        return @object.DebugSemantics ?? FindDebugSemantics(@object.Parent!);
    }
}
