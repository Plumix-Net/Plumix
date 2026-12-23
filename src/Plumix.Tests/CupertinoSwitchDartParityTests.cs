using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/switch_test.dart (cupertino_ui 1.1.7): gestures, haptics, paint and semantic
// events; construction, theme colors and composition are in CupertinoSwitchTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSwitchDartParityTests : CupertinoDartTestBase
{
    private bool _value;

    private static Finder Switch => Find.ByType<CupertinoSwitch>();

    private Animation<double> Position =>
        Tester.State<ToggleableState>(Switch).Position;

    private static Widget Wrap(Widget child, TextDirection textDirection = TextDirection.Ltr) =>
        new Directionality(textDirection, new Center(child: child));

    private Widget StatefulSwitch(
        TextDirection textDirection = TextDirection.Ltr,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        Func<bool, bool>? accept = null) =>
        new Directionality(textDirection, new StatefulBuilder((_, setState) => new Center(
            child: new CupertinoSwitch(
                value: _value,
                dragStartBehavior: dragStartBehavior,
                onChanged: newValue => setState(() => _value = accept?.Invoke(newValue) ?? newValue)))));

    private void ExpectPaints(PaintPattern pattern) => PaintAssert.Paints(Switch, pattern);

    [Fact(DisplayName = "CupertinoSwitch can be toggled by keyboard shortcuts")]
    public void KeyboardShortcuts()
    {
        bool value = true;
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(
            child: new StatefulBuilder((_, setState) => new CupertinoSwitch(
                value: value,
                onChanged: newValue => setState(() => value = newValue)))))));
        Tester.PumpAndSettle();
        Assert.True(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Tab);
        Tester.PumpAndSettle();
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.PumpAndSettle();
        Assert.False(value);
        Tester.SendKeyEvent(LogicalKeyboardKey.Space);
        Tester.PumpAndSettle();
        Assert.True(value);
    }

    [Fact(DisplayName = "Using other widgets that rebuild the switch will not cause vibrations")]
    public void RebuildsDoNotVibrate()
    {
        SetPlatform(TargetPlatform.IOS);
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        bool value2 = false;
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new StatefulBuilder((_, setState) => new Center(
            child: new Column(children:
            [
                new CupertinoSwitch(
                    key: key1, value: _value, onChanged: newValue => setState(() => _value = newValue)),
                new CupertinoSwitch(
                    key: key2, value: value2, onChanged: newValue => setState(() => value2 = newValue)),
            ])))));

        Key[] taps = [key1, key2, key1, key2];
        for (int i = 0; i < taps.Length; i++)
        {
            Tester.Tap(Find.ByKey(taps[i]));
            Tester.Pump();
            Assert.Equal(i + 1, platform.Log.Count);
            Assert.Equal("HapticFeedback.vibrate", platform.Log[i].Method);
            Assert.Equal("HapticFeedbackType.lightImpact", platform.Log[i].Arguments);
        }
    }

    [Fact(DisplayName = "Haptic vibration triggers on drag")]
    public void VibratesOnDrag()
    {
        SetPlatform(TargetPlatform.IOS);
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        Tester.PumpWidget(StatefulSwitch(dragStartBehavior: DragStartBehavior.Down));
        Tester.Drag(Switch, new Offset(56, 0));
        Assert.True(_value);
        Tester.Pump();
        MethodCall call = Assert.Single(platform.Log);
        Assert.Equal("HapticFeedback.vibrate", call.Method);
        Assert.Equal("HapticFeedbackType.lightImpact", call.Arguments);
    }

    [Fact(DisplayName = "No haptic vibration triggers from a programmatic value change")]
    public void ProgrammaticChangeDoesNotVibrate()
    {
        SetPlatform(TargetPlatform.IOS);
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new StatefulBuilder((_, setState) => new Center(
            child: new Column(children:
            [
                new CupertinoButton(child: new Text("Button"), onPressed: () => setState(() => _value = !_value)),
                new CupertinoSwitch(value: _value, onChanged: newValue => setState(() => _value = newValue)),
            ])))));
        Assert.False(_value);
        Tester.Tap(Find.ByType<CupertinoButton>());
        Assert.True(_value);
        Tester.Pump();
        Assert.Empty(platform.Log);
    }

    [Theory(DisplayName = "Switch can drag (LTR) / (RTL) / with dragStartBehavior")]
    [InlineData(TextDirection.Ltr, DragStartBehavior.Start)]
    [InlineData(TextDirection.Ltr, DragStartBehavior.Down)]
    [InlineData(TextDirection.Rtl, DragStartBehavior.Down)]
    public void CanDrag(TextDirection textDirection, DragStartBehavior dragStartBehavior)
    {
        Tester.PumpWidget(StatefulSwitch(textDirection, dragStartBehavior));
        Assert.False(_value);
        double forward = textDirection == TextDirection.Ltr ? 56 : -56;

        Tester.Drag(Switch, new Offset(-forward, 0));
        Assert.False(_value);
        Tester.Drag(Switch, new Offset(forward, 0));
        Assert.True(_value);
        Tester.Pump();
        Tester.Drag(Switch, new Offset(forward, 0));
        Assert.True(_value);
        Tester.Pump();
        Tester.Drag(Switch, new Offset(-forward, 0));
        Assert.False(_value);
    }

    [Fact(DisplayName = "Switch can drag with dragStartBehavior: the value changes when the pointer is lifted")]
    public void ValueChangesOnPointerUp()
    {
        Tester.PumpWidget(StatefulSwitch());
        Tester.PumpAndSettle();
        Offset center = Tester.GetCenter(Switch);
        (double Direction, bool Before, bool After)[] drags = [(1, false, true), (1, true, true), (-1, true, false)];
        foreach ((double direction, bool before, bool after) in drags)
        {
            Assert.Equal(before, _value);
            TestGesture gesture = StartGesture(center);
            // We have to execute the drag in two frames because the first update will
            // just set the start position.
            gesture.MoveBy(new Offset(20 * direction, 0));
            gesture.MoveBy(new Offset(36 * direction, 0));
            Assert.Equal(before, _value);
            gesture.Up();
            Assert.Equal(after, _value);
            Tester.Pump();
        }
    }

    [Fact(DisplayName = "can veto switch dragging result")]
    public void CanVetoDraggingResult()
    {
        Tester.PumpWidget(StatefulSwitch(
            dragStartBehavior: DragStartBehavior.Down,
            accept: newValue => _value || newValue));

        void DragAndExpect(double dx, bool value, double before, double after)
        {
            TestGesture gesture = StartGesture(Tester.GetCenter(Switch));
            gesture.MoveBy(new Offset(dx, 0));
            Tester.Pump();
            gesture.Up();
            Tester.Pump();
            Assert.Equal(value, _value);
            Assert.Equal(before, Position.Value);
            Tester.PumpAndSettle();
            Assert.Equal(value, _value);
            Assert.Equal(after, Position.Value);
        }

        // Move a little to the right, not past the middle.
        DragAndExpect(21, value: false, before: 0, after: 0);
        // Move past the middle.
        DragAndExpect(36, value: true, before: 0, after: 1);
        // Now move back to the left, the revert animation should play.
        DragAndExpect(-36, value: true, before: 1, after: 1);
    }

    [Fact(DisplayName = "Switch thumb snaps to the side on drag")]
    public void ThumbSnapsToTheSide()
    {
        Tester.PumpWidget(StatefulSwitch(dragStartBehavior: DragStartBehavior.Down));
        Offset center = Tester.GetCenter(Switch);

        void DragAndExpect(double dx, bool before, double settled, bool after)
        {
            TestGesture gesture = StartGesture(center);
            double dragActivationDistance = GestureConstants.TouchSlop + 0.1;
            gesture.MoveBy(new Offset(dragActivationDistance, 0));
            gesture.MoveBy(new Offset(-dragActivationDistance, 0));
            gesture.MoveBy(new Offset(dx, 0));
            Assert.Equal(before ? 1 : 0, Position.Value);
            Assert.Equal(before, _value);
            Tester.PumpAndSettle();
            Assert.Equal(settled, Position.Value);
            Assert.Equal(before, _value);
            gesture.Up();
            Tester.PumpAndSettle();
            Assert.Equal(settled, Position.Value);
            Assert.Equal(after, _value);
        }

        DragAndExpect(35, before: false, settled: 0, after: false);
        DragAndExpect(36, before: false, settled: 1, after: true);
        DragAndExpect(-35, before: true, settled: 1, after: true);
        DragAndExpect(-36, before: true, settled: 0, after: false);
    }

    [Fact(DisplayName = "Switch is translucent when disabled and turns opaque after becoming enabled")]
    public void OpacityFollowsEnabled()
    {
        foreach (bool enabled in new[] { false, true, false })
        {
            Tester.PumpWidget(Wrap(new CupertinoSwitch(value: false, onChanged: enabled ? _ => { } : null)));
            Assert.Equal(enabled ? 1.0 : 0.5, Tester.Widget<Opacity>(Find.ByType<Opacity>()).Value);
        }
    }

    [Theory(DisplayName = "Switch is using default thumb color / thumb color when set")]
    [InlineData(null)]
    [InlineData(0xFF000000)]
    public void ThumbColor(uint? color)
    {
        Color? thumbColor = color is { } value ? new Color(value) : null;
        Tester.PumpWidget(Wrap(new CupertinoSwitch(value: false, thumbColor: thumbColor, onChanged: null)));
        ExpectPaints(PaintPattern.Paints
            .RRect()
            .RRect()
            .RRect()
            .RRect()
            .RRect(color: thumbColor ?? CupertinoColors.White));
    }

    [Fact(DisplayName = "Switch can set active/inactive thumb colors")]
    public void ActiveAndInactiveThumbColors()
    {
        var activeThumbColor = new Color(0xFF00000A);
        var inactiveThumbColor = new Color(0xFF00000B);
        Tester.PumpWidget(new CupertinoApp(home: new Directionality(
            TextDirection.Rtl,
            new StatefulBuilder((_, setState) => new CupertinoPageScaffold(child: new Center(
                child: new CupertinoSwitch(
                    dragStartBehavior: DragStartBehavior.Down,
                    value: _value,
                    onChanged: newValue => setState(() => _value = newValue),
                    thumbColor: activeThumbColor,
                    inactiveThumbColor: inactiveThumbColor)))))));
        ExpectPaints(PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect(color: inactiveThumbColor));
        Tester.Drag(Switch, new Offset(-56, 0));
        Tester.Pump();
        ExpectPaints(PaintPattern.Paints.RRect().RRect().RRect().RRect().RRect(color: activeThumbColor));
    }

    [Theory(DisplayName = "Switch renders switch labels correctly before, during, and after being tapped")]
    [InlineData(false, TextDirection.Ltr)]
    [InlineData(true, TextDirection.Ltr)]
    [InlineData(false, TextDirection.Rtl)]
    public void SwitchLabels(bool highContrast, TextDirection textDirection)
    {
        bool isRtl = textDirection == TextDirection.Rtl;
        Tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(OnOffSwitchLabels: true, HighContrast: highContrast),
            child: StatefulSwitch(textDirection, DragStartBehavior.Down)));

        void ExpectLabels(int onAlpha, int offAlpha)
        {
            ExpectPaints(PaintPattern.Paints.Rect(
                Rect.FromLTWH(isRtl ? 43.5 : 14.5, 14.5, 1, 10),
                new Color(0xFFFFFFFF).WithAlpha(onAlpha),
                PaintingStyle.Fill));
            ExpectPaints(PaintPattern.Paints.Circle(
                x: isRtl ? 16 : 43,
                y: 19.5,
                radius: 5,
                color: new Color(highContrast ? 0xFFFFFFFF : 0xFFB3B3B3).WithAlpha(offAlpha),
                strokeWidth: 1,
                style: PaintingStyle.Stroke));
        }

        ExpectLabels(onAlpha: 0, offAlpha: 255);
        Tester.Tap(Switch);
        Assert.True(_value);
        // Kick off animation, then advance to intermediate frame.
        Tester.Pump();
        Tester.Pump(Ms(60));
        ExpectLabels(onAlpha: 131, offAlpha: 124);
        Tester.PumpAndSettle();
        ExpectLabels(onAlpha: 255, offAlpha: 0);
    }

    [DebugOnlyFact(DisplayName = "Hovering over switch updates cursor to clickable on Web / "
        + "Switch configures mouse cursor")]
    public void HoverCursor()
    {
        Tester.PumpWidget(Wrap(new CupertinoSwitch(value: false, onChanged: null)));
        Offset center = Tester.GetCenter(Switch);
        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(center);
        Tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Tester.PumpWidget(Wrap(new CupertinoSwitch(value: false, onChanged: _ => { })));
        gesture.MoveTo(new Offset(10, 10));
        Tester.PumpAndSettle();
        gesture.MoveTo(center);
        Tester.PumpAndSettle();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));

        Tester.PumpWidget(Wrap(new CupertinoSwitch(
            value: false,
            mouseCursor: new WidgetStatePropertyAll<MouseCursor>(SystemMouseCursors.Forbidden),
            onChanged: _ => { })));
        gesture.MoveTo(center + new Offset(51, 31));
        Tester.Pump();
        Assert.Equal(SystemMouseCursors.Basic, ActiveCursor(gesture));
        gesture.MoveTo(center);
        Tester.Pump();
        Assert.Equal(SystemMouseCursors.Forbidden, ActiveCursor(gesture));
    }

    [Fact(DisplayName = "CupertinoSwitch is focusable and has correct focus color")]
    public void FocusColor()
    {
        FocusNode focusNode = NewFocusNode();
        AlwaysShowFocusHighlights();
        var focusColor = new Color(0xFFFF0000);

        void PumpAndExpect(bool value, bool enabled, uint trackColor)
        {
            Tester.PumpWidget(Wrap(new CupertinoSwitch(
                value: value,
                onChanged: enabled ? _ => { } : null,
                focusColor: focusColor,
                focusNode: focusNode,
                autofocus: true)));
            Tester.PumpAndSettle();
            Assert.Equal(enabled, focusNode.HasPrimaryFocus);
            PaintPattern pattern = PaintPattern.Paints.RRect(color: new Color(trackColor));
            if (enabled)
            {
                pattern = pattern.RRect(color: focusColor);
            }

            ExpectPaints(pattern
                .ClipRRect()
                .RRect(color: new Color(0x26000000))
                .RRect(color: new Color(0x0F000000))
                .RRect(color: new Color(0x0A000000))
                .RRect(color: new Color(0xFFFFFFFF)));
        }

        PumpAndExpect(value: true, enabled: true, trackColor: 0xFF34C759);
        // Check the false value.
        PumpAndExpect(value: false, enabled: true, trackColor: 0x28787880);
        // Check what happens when disabled.
        PumpAndExpect(value: false, enabled: false, trackColor: 0x28787880);
    }

    [Fact(DisplayName = "CupertinoSwitch.onFocusChange callback")]
    public void OnFocusChange()
    {
        FocusNode focusNode = NewFocusNode();
        bool focused = false;
        Tester.PumpWidget(Wrap(new CupertinoSwitch(
            value: true,
            focusNode: focusNode,
            onFocusChange: value => focused = value,
            onChanged: _ => { })));
        focusNode.RequestFocus();
        Tester.Pump();
        Assert.True(focused);
        Assert.True(focusNode.HasFocus);
        focusNode.Unfocus();
        Tester.Pump();
        Assert.False(focused);
        Assert.False(focusNode.HasFocus);
    }

    [Theory(DisplayName = "Switch has semantic events / sends semantic events from parent if fully merged")]
    [InlineData(false)]
    [InlineData(true)]
    public void SemanticEvents(bool merged)
    {
        List<SemanticsEvent> events = [];
        Action<SemanticsEvent> listener = events.Add;
        SemanticsService.SemanticsEventRequested += listener;
        AddTearDown(() => SemanticsService.SemanticsEventRequested -= listener);
        Tester.PumpWidget(new CupertinoApp(home: new StatefulBuilder((_, setState) =>
        {
            void OnChanged(bool newValue) => setState(() => _value = newValue);
            Widget cupertinoSwitch = new CupertinoSwitch(value: _value, onChanged: OnChanged);
            return merged
                ? new MergeSemantics(child: new GestureDetector(
                    onTap: () => OnChanged(!_value),
                    behavior: HitTestBehavior.Opaque,
                    child: new Container(
                        constraints: new BoxConstraints(MinHeight: 56),
                        padding: EdgeInsets.Symmetric(horizontal: 16, vertical: 4),
                        child: cupertinoSwitch)))
                : new Center(child: cupertinoSwitch);
        })));

        Finder target = merged ? Find.ByType<MergeSemantics>() : Switch;
        Tester.Tap(target);
        Assert.True(_value);
        TapSemanticEvent tapEvent = Assert.IsType<TapSemanticEvent>(Assert.Single(events));
        SemanticsNode node = Tester.GetSemantics(target);
        Assert.Equal(node.Id, tapEvent.NodeId);
        Assert.True(node.GetSemanticsData().HasAction(SemanticsActions.Tap));
    }

    [Fact(DisplayName = "Track outline color and width resolve in active/enabled states")]
    public void TrackOutlineActiveEnabled()
    {
        static int Index(IReadOnlySet<WidgetState> states) =>
            (states.Contains(WidgetState.Disabled) ? 2 : 0) + (states.Contains(WidgetState.Selected) ? 1 : 0);

        Color[] colors = [new(0xFF000001), new(0xFF000002), new(0xFF000003), new(0xFF000004)];
        foreach ((bool enabled, bool active) in new[] { (false, false), (false, true), (true, false), (true, true) })
        {
            Tester.PumpWidget(Wrap(new CupertinoSwitch(
                trackOutlineColor: WidgetStateColor.ResolveWith(states => colors[Index(states)]),
                trackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states => Index(states) + 1.0),
                value: active,
                onChanged: enabled ? _ => { } : null), TextDirection.Rtl));
            Tester.PumpAndSettle();
            int index = (enabled ? 0 : 2) + (active ? 1 : 0);
            ExpectPaints(PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill)
                .RRect(color: colors[index], strokeWidth: index + 1.0, style: PaintingStyle.Stroke));
        }
    }

    [Fact(DisplayName = "Switch track outline color and width resolve in hovered/focused states")]
    public void TrackOutlineHoveredFocused()
    {
        FocusNode focusNode = NewFocusNode();
        AlwaysShowFocusHighlights();
        var hoveredColor = new Color(0xFF000001);
        var focusedColor = new Color(0xFF000002);
        Tester.PumpWidget(Wrap(new CupertinoSwitch(
            focusNode: focusNode,
            autofocus: true,
            value: true,
            trackOutlineColor: WidgetStateColor.ResolveWith(states =>
                states.Contains(WidgetState.Hovered) ? hoveredColor
                : states.Contains(WidgetState.Focused) ? focusedColor
                : new Color(0x00000000)),
            trackOutlineWidth: WidgetStateProperty<double?>.ResolveWith(states =>
                states.Contains(WidgetState.Hovered) ? 4.0 : states.Contains(WidgetState.Focused) ? 6.0 : 8.0),
            onChanged: _ => { })));
        Tester.PumpAndSettle();
        Assert.True(focusNode.HasPrimaryFocus);
        ExpectPaints(PaintPattern.Paints
            .RRect(style: PaintingStyle.Fill)
            .RRect(color: focusedColor, strokeWidth: 6, style: PaintingStyle.Stroke)
            .RRect(strokeWidth: 3.5, style: PaintingStyle.Stroke));

        TestGesture gesture = Tester.CreateGesture(PointerDeviceKind.Mouse);
        gesture.AddPointer(Offset.Zero);
        gesture.MoveTo(Tester.GetCenter(Switch));
        Tester.PumpAndSettle();
        ExpectPaints(PaintPattern.Paints
            .RRect(style: PaintingStyle.Fill)
            .RRect(color: hoveredColor, strokeWidth: 4, style: PaintingStyle.Stroke));
    }

    [Fact(DisplayName = "Switch can set icon")]
    public void ThumbIcon()
    {
        void PumpSwitch(bool active, Icon? activeIcon = null, Icon? inactiveIcon = null)
        {
            Tester.PumpWidget(new Directionality(TextDirection.Ltr, new CupertinoPageScaffold(child: new Center(
                child: new CupertinoSwitch(
                    thumbIcon: WidgetStateProperty<Icon?>.ResolveWith(states =>
                        states.Contains(WidgetState.Selected) ? activeIcon : inactiveIcon),
                    value: active,
                    onChanged: _ => { })))));
            Tester.PumpAndSettle();
        }

        // active icon shows when switch is on.
        PumpSwitch(active: true, activeIcon: new Icon(CupertinoIcons.Clear));
        ExpectPaints(PaintPattern.Paints.RRect().RRect().Paragraph(new Offset(31.5, 11.5)));

        // inactive icon shows when switch is off.
        PumpSwitch(active: false, inactiveIcon: new Icon(CupertinoIcons.Clear));
        ExpectPaints(PaintPattern.Paints.RRect().RRect().RRect().Paragraph(new Offset(11.5, 11.5)));

        // active icon doesn't show when switch is off, inactive icon doesn't show when switch is on.
        PumpSwitch(active: false, activeIcon: new Icon(CupertinoIcons.CheckMark));
        Assert.DoesNotContain(Tester.RecordPaint(Switch), call => call.Method == "drawParagraph");
        PumpSwitch(active: true, inactiveIcon: new Icon(CupertinoIcons.CheckMark));
        Assert.DoesNotContain(Tester.RecordPaint(Switch), call => call.Method == "drawParagraph");
        // without icon
        PumpSwitch(active: false);
        Assert.DoesNotContain(Tester.RecordPaint(Switch), call => call.Method == "drawParagraph");
    }

    [Fact(DisplayName = "Thumb images show up when set")]
    public void ThumbImagesShowUp()
    {
        ImageCache.Shared.Clear();
        ImageCache.Shared.ClearLiveImages();
        var provider1 = new PendingImageProvider();
        var provider2 = new PendingImageProvider();
        bool value = true;
        Tester.PumpWidget(new CupertinoApp(home: new StatefulBuilder((_, setState) => new CupertinoPageScaffold(
            child: new CupertinoSwitch(
                activeThumbImage: provider1,
                inactiveThumbImage: provider2,
                value: value,
                onChanged: newValue => setState(() => value = newValue))))));
        Assert.Equal(1, provider1.LoadCallCount);
        Assert.Equal(0, provider2.LoadCallCount);
        Assert.Equal(1, ImageCache.Shared.LiveImageCount);

        Tester.Tap(Switch);
        Tester.PumpAndSettle();
        Assert.Equal(1, provider1.LoadCallCount);
        Assert.Equal(1, provider2.LoadCallCount);
        Assert.Equal(2, ImageCache.Shared.LiveImageCount);
    }

    [Fact(DisplayName = "Does not crash when (previous) imageProvider completes after switch is disposed")]
    public void ImageCompletesAfterDispose()
    {
        PendingImageProvider[] providers = [new(), new()];
        foreach (PendingImageProvider provider in providers)
        {
            Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new Center(
                child: new CupertinoSwitch(value: true, onChanged: null, inactiveThumbImage: provider)))));
            Finds.OneWidget(Switch);
        }

        Tester.PumpWidget(new Container());
        Finds.Nothing(Switch);
        foreach (PendingImageProvider provider in providers)
        {
            provider.Complete();
            Tester.Pump();
            Assert.Null(Tester.TakeException());
        }
    }

    [Theory(DisplayName = "Switch uses inactive/active track color when set")]
    [InlineData(false)]
    [InlineData(true)]
    public void TrackColors(bool value)
    {
        var trackColor = new Color(0xFF00FF00);
        Tester.PumpWidget(Wrap(new CupertinoSwitch(
            value: value,
            activeTrackColor: value ? trackColor : null,
            inactiveTrackColor: value ? null : trackColor,
            onChanged: null)));
        ExpectPaints(PaintPattern.Paints.RRect(color: trackColor));
    }

    // switch_test.dart's `_TestImageProvider` / `DelayedImageProvider`.
    private sealed class PendingImageProvider : ImageProvider<PendingImageProvider>
    {
        private readonly TaskCompletionSource<ImageInfo> _completer = new();

        public int LoadCallCount { get; private set; }

        public override ValueTask<PendingImageProvider> ObtainKey(ImageConfiguration configuration) =>
            ValueTask.FromResult(this);

        protected override ImageStreamCompleter LoadImage(PendingImageProvider key, ImageDecoderCallback decode)
        {
            LoadCallCount += 1;
            return new OneFrameImageStreamCompleter(_completer.Task);
        }

        public void Complete() => _completer.SetResult(new ImageInfo(AvaloniaImages.Wrap(new TestImage())));
    }

    // test_api's `createTestImage(width: 100, height: 100)`.
    private sealed class TestImage : global::Avalonia.Media.IImage
    {
        public global::Avalonia.Size Size { get; } = new(100, 100);

        public void Draw(
            global::Avalonia.Media.DrawingContext context,
            global::Avalonia.Rect sourceRect,
            global::Avalonia.Rect destRect)
        {
        }
    }
}
