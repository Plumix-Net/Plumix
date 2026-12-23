using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/picker_test.dart (cupertino_ui 1.1.7): layout, scrolling, feedback and paint;
// construction, semantics and tapping are in CupertinoPickerTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoPickerDartParityTests : CupertinoDartTestBase
{
    private readonly List<int> _selectedItems = [];

    private static string Label(int index) => index.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private void PumpScrollPicker(
        FixedExtentScrollController? controller = null,
        ChangeReportingBehavior behavior = ChangeReportingBehavior.OnScrollUpdate) =>
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new CupertinoPicker(
            scrollController: controller,
            itemExtent: 100,
            changeReportingBehavior: behavior,
            onSelectedItemChanged: _selectedItems.Add,
            children: Enumerable.Range(0, 100)
                .Select(index => (Widget)new Center(
                    child: new SizedBox(width: 400, height: 100, child: new Text(Label(index)))))
                .ToList())));

    private Offset ItemTopLeft(int index) =>
        Tester.GetTopLeft(Tester.ElementList(Find.WidgetWithText<SizedBox>(Label(index))).First());

    private FixedExtentScrollController NewController(int initialItem) =>
        Track(new FixedExtentScrollController(initialItem: initialItem), value => value.Dispose());

    private static void ExpectFeedback(MethodCall haptic, MethodCall sound)
    {
        Assert.Equal("HapticFeedback.vibrate", haptic.Method);
        Assert.Equal("HapticFeedbackType.selectionClick", haptic.Arguments);
        Assert.Equal("SystemSound.play", sound.Method);
        Assert.Equal("SystemSoundType.tick", sound.Arguments);
    }

    [Fact(DisplayName = "selected item is in the middle")]
    public void SelectedItemIsInTheMiddle()
    {
        FixedExtentScrollController controller = NewController(1);
        Tester.PumpWidget(new Directionality(TextDirection.Ltr, new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(dimension: 300, child: new CupertinoPicker(
                scrollController: controller,
                itemExtent: 50,
                onSelectedItemChanged: _ => { },
                children: Enumerable.Range(0, 3)
                    .Select(index => (Widget)new SizedBox(height: 50, width: 300, child: new Text(Label(index))))
                    .ToList())))));
        Assert.Equal(new Offset(0, 125), ItemTopLeft(1));

        controller.JumpToItem(0);
        Tester.Pump();
        Close(new Offset(0, 170), ItemTopLeft(1), 0.5);
        Assert.Equal(new Offset(0, 125), ItemTopLeft(0));
    }

    [Theory(DisplayName = "picker dark mode")]
    [InlineData(Brightness.Light, 30, 0xFF123456)]
    [InlineData(Brightness.Dark, 61, 0xFF654321)]
    public void DarkMode(Brightness brightness, int overlayAlpha, uint background)
    {
        Tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: brightness),
            home: new Align(alignment: Alignment.TopLeft, child: SizedBox.Square(
                dimension: 300,
                child: new CupertinoPicker(
                    backgroundColor: CupertinoDynamicColor.WithBrightness(
                        color: new Color(0xFF123456),
                        darkColor: new Color(0xFF654321)),
                    itemExtent: 15,
                    children: [new Text("1"), new Text("1")],
                    onSelectedItemChanged: _ => { })))));
        IReadOnlyList<CanvasCall> calls = Tester.RecordPaint(Find.ByType<CupertinoPicker>());
        ColorMatchers.AssertSameColorAs(
            Color.FromARGB(overlayAlpha, 118, 118, 128),
            calls.First(call => call.Method == "drawRSuperellipse").Color!);
        PaintAssert.Paints(calls, PaintPattern.Paints.Rect(color: new Color(background)));
    }

    [Fact(DisplayName = "scrolling calls onSelectedItemChanged and triggers haptic feedback when scroll passes middle "
        + "of item")]
    public void ScrollingReportsAndVibrates()
    {
        SetPlatform(TargetPlatform.IOS);
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        PumpScrollPicker();

        // Drag to almost the middle of the next item.
        Tester.Drag(Find.Text("0"), new Offset(0, -90));
        // Expect that the item changed, but haptics were not triggered yet, since we are not in the middle.
        Assert.Equal([1], _selectedItems);
        Assert.Empty(platform.Log);

        // Let the scroll settle and end up in the middle of the item.
        Tester.PumpAndSettle();
        Assert.Equal(2, platform.Log.Count);
        ExpectFeedback(platform.Log[0], platform.Log[1]);

        // Overscroll a little to pass the middle of the item.
        Tester.Drag(Find.Text("0"), new Offset(0, 110));
        Assert.Equal([1, 0], _selectedItems);
        Assert.Equal(4, platform.Log.Count);
        ExpectFeedback(platform.Log[2], platform.Log[3]);
        Tester.PumpAndSettle();
    }

    [Fact(DisplayName = "scrolling with new behavior calls onSelectedItemChanged only when scroll ends")]
    public void ReportsOnlyWhenScrollEnds()
    {
        PumpScrollPicker(behavior: ChangeReportingBehavior.OnScrollEnd);
        Offset initialOffset = Tester.GetTopLeft(Find.Text("0"));
        TestGesture gesture = StartGesture(initialOffset);
        // Item 0 is still closest to the center. No updates.
        gesture.MoveBy(new Offset(0, -49));
        Assert.Empty(_selectedItems);
        // Now the first item is closest to the center.
        gesture.MoveBy(new Offset(0, -1));
        Assert.Empty(_selectedItems);
        // Now the first item is still closest to the center.
        gesture.MoveBy(new Offset(0, -99));
        Assert.Empty(_selectedItems);
        // Now the second item is closest to the center.
        gesture.MoveBy(new Offset(0, -1));
        gesture.Up();
        Tester.PumpAndSettle();
        Assert.Equal([2], _selectedItems);

        gesture.Down(initialOffset);
        gesture.MoveBy(new Offset(0, 100));
        Assert.Equal([2], _selectedItems);
        gesture.Up();
        Assert.Equal([2, 1], _selectedItems);
    }

    [Fact(DisplayName = "does not trigger haptics or sounds when scrolling by tapping on the item")]
    public void TappingDoesNotVibrate()
    {
        SetPlatform(TargetPlatform.IOS);
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        PumpScrollPicker();
        Tester.Tap(Find.Text("2"));
        Tester.PumpAndSettle(Ms(10));
        // The first item is also reported because the scroll passes through it.
        Assert.Equal([1, 2], _selectedItems);
        Assert.Empty(platform.Log);

        // Drag a little bit, without passing the middle of the next item.
        Tester.Drag(Find.Text("2"), new Offset(0, -30));
        Tester.PumpAndSettle(Ms(10));
        Assert.Equal([1, 2], _selectedItems);
        Assert.Empty(platform.Log);
    }

    [Theory(DisplayName = "do not trigger haptic or sounds on non-iOS devices")]
    [MemberData(nameof(AllPlatforms))]
    public void NoFeedbackOffIOS(TargetPlatform targetPlatform)
    {
        if (targetPlatform == TargetPlatform.IOS)
        {
            return;
        }

        SetPlatform(targetPlatform);
        using var platform = new MockMethodCallHandler(SystemChannels.Platform);
        PumpScrollPicker();
        Tester.Drag(Find.Text("0"), new Offset(0, -100));
        Tester.PumpAndSettle();
        Assert.Equal([1], _selectedItems);
        Assert.Empty(platform.Log);
    }

    [Theory(DisplayName = "a drag in between items settles back")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void DragSettlesBack(TargetPlatform platform)
    {
        SetPlatform(platform);
        PumpScrollPicker(NewController(10));
        // Drag it by a bit but not enough to move to the next item.
        Tester.Drag(Find.Text("10"), new Offset(0, 30), touchSlopY: 0);
        // The item that was in the center now moved a bit.
        Assert.Equal(new Offset(200, 250), ItemTopLeft(10));
        Tester.PumpAndSettle();
        Close(250, ItemTopLeft(10).Dy, 0.5);
        Assert.Empty(_selectedItems);

        // Drag it by enough to move to the next item.
        Tester.Drag(Find.Text("10"), new Offset(0, 70), touchSlopY: 0);
        Tester.PumpAndSettle();
        // It's down by 100.0 now.
        Close(340, ItemTopLeft(10).Dy, 0.5);
        Assert.Equal([9], _selectedItems);
    }

    [Theory(DisplayName = "a big fling that overscrolls springs back")]
    [InlineData(TargetPlatform.IOS)]
    [InlineData(TargetPlatform.MacOS)]
    public void BigFlingSpringsBack(TargetPlatform platform)
    {
        SetPlatform(platform);
        PumpScrollPicker(NewController(10));
        // A wild throw appears.
        Tester.Fling(Find.Text("10"), new Offset(0, 10000), 1000);
        if (platform == TargetPlatform.IOS)
        {
            // Should have been flung far enough that even the first item goes off screen and gets removed.
            Finds.Nothing(Find.WidgetWithText<SizedBox>("0"));
        }

        // This specific throw was fast enough that each scroll update landed on every second item.
        Assert.Equal([8, 6, 4, 2, 0], _selectedItems);

        // Let it spring back.
        Tester.PumpAndSettle();
        // Should have sprung back to the middle now.
        Close(250, ItemTopLeft(0).Dy);
        // Falling back to 0 shouldn't produce more callbacks.
        Assert.Equal([8, 6, 4, 2, 0], _selectedItems);
    }

    [Fact(DisplayName = "Registers taps and does not crash with certain diameterRatio")]
    public void RegistersTapsWithDiameterRatio()
    {
        // Regression test for https://github.com/flutter/flutter/issues/126491
        List<int> paintedChildren = [];
        HashSet<int> tappedChildren = [];
        Tester.PumpWidget(new CupertinoApp(home: new Align(alignment: Alignment.TopLeft, child: new Center(
            child: new SizedBox(height: 120, child: new CupertinoPicker(
                itemExtent: 55,
                diameterRatio: 0.9,
                onSelectedItemChanged: _ => { },
                children: Enumerable.Range(0, 100).Select(index => (Widget)new GestureDetector(
                    key: new ValueKey<int>(index),
                    onTap: () => tappedChildren.Add(index),
                    child: SizedBox.Square(dimension: 55, child: new CustomPaint(
                        painter: new CallbackPainter(() => paintedChildren.Add(index)))))).ToList()))))));

        // Children are painted two times for whatever reason
        Assert.Equal([0, 1, 0, 1], paintedChildren);

        // Expect hitting 0 and 1, which are painted
        Tester.Tap(Find.ByKey(new ValueKey<int>(0)));
        Assert.Equal([0], tappedChildren);
        Tester.Tap(Find.ByKey(new ValueKey<int>(1)));
        Assert.Equal([0, 1], tappedChildren);
        // Expect hitting 2, which is not painted
        Tester.Tap(Find.ByKey(new ValueKey<int>(2)));
        Assert.Equal([0, 1], tappedChildren);
        Tester.PumpAndSettle();
    }

    [Fact(DisplayName = "Tapping on child in a CupertinoPicker selects that child")]
    public void TappingSelects()
    {
        int selectedItem = 0;
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPicker(
            itemExtent: 10,
            onSelectedItemChanged: index => selectedItem = index,
            children: [new Text("0"), new Text("1"), new Text("2"), new Text("3")])));
        foreach (int item in (int[])[1, 3, 0, 2])
        {
            Tester.Tap(Find.Text(Label(item)));
            Tester.Pump();
            Tester.Pump(Ms(300) + TimeSpan.FromMicroseconds(1));
            Assert.Equal(item, selectedItem);
        }
    }

    // picker_test.dart's `TestCallbackPainter`.
    private sealed class CallbackPainter(Action onPaint) : CustomPainter
    {
        public override void Paint(Canvas canvas, Size size) => onPaint();

        public override bool ShouldRepaint(CustomPainter oldDelegate) => true;
    }
}
