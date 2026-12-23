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

// Dart parity source: cupertino_ui/test/picker_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoPickerUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Picker respects theme styling")]
    public void PickerRespectsThemeStyling()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 300.0,
                child: new CupertinoPicker(
                    itemExtent: 50.0,
                    onSelectedItemChanged: _ => { },
                    children: Enumerable.Range(0, 3)
                        .Select<int, Widget>(index =>
                        {
                            return new SizedBox(height: 50.0, width: 300.0, child: new Text(index.ToString()));
                        })
                        .ToList())))));

        RenderParagraph paragraph = tester.RenderObject<RenderParagraph>(Find.Text("1"));

        AssertSameColor(CupertinoColors.Black, paragraph.Text.Style!.Color);
        Assert.Equal(
            new TextStyle(
                Inherit: false,
                FontFamily: "CupertinoSystemDisplay",
                FontSize: 21.0,
                FontWeight: FontWeight.W400,
                LetterSpacing: -0.6,
                Color: CupertinoColors.Black),
            paragraph.Text.Style!.CopyWith(color: CupertinoColors.Black));
    }

    [Fact(DisplayName = "Picker semantics excludes current item with empty label")]
    public void PickerSemanticsExcludesCurrentItemWithEmptyLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        // When the current item has an empty label (e.g., wrapped with ExcludeSemantics),
        // the picker should not set any value, increasedValue, decreasedValue, or actions.
        SemanticsHandle handle = tester.EnsureSemantics();
        var controller = new FixedExtentScrollController(initialItem: 1);
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new CupertinoApp(home: SizedBox.Square(
            dimension: 300.0,
            child: new CupertinoPicker(
                scrollController: controller,
                itemExtent: 50.0,
                onSelectedItemChanged: _ => { },
                children: [new Text("0"), new ExcludeSemantics(child: new Text("1")), new Text("2")]))));

        // When the current item (index 1) has an empty label due to ExcludeSemantics,
        // the picker should not have any value or actions set.
        ExpectSemantics(
            tester.GetSemantics(Find.ByWidgetPredicate(widget => widget is CupertinoPickerSemantics)),
            ContainsSemantics(value: "", hasIncreaseAction: false, hasDecreaseAction: false));

        // Scroll to item 0 which has a valid label.
        controller.JumpToItem(0);
        tester.PumpAndSettle();

        // Now the picker should have value '0' but no increase action
        // because the next item (1) has an empty label.
        ExpectSemantics(
            tester.GetSemantics(Find.ByWidgetPredicate(widget => widget is CupertinoPickerSemantics)),
            ContainsSemantics(value: "0", hasIncreaseAction: false, hasDecreaseAction: false));

        // Scroll to item 2 which has a valid label.
        controller.JumpToItem(2);
        tester.PumpAndSettle();

        // Now the picker should have value '2' but no decrease action
        // because the previous item (1) has an empty label.
        ExpectSemantics(
            tester.GetSemantics(Find.ByWidgetPredicate(widget => widget is CupertinoPickerSemantics)),
            ContainsSemantics(value: "2", hasDecreaseAction: false, hasIncreaseAction: false));
        handle.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/22999
    [Fact(DisplayName = "CupertinoPicker.builder test")]
    public void CupertinoPickerBuilderTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(int childCount)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: CupertinoPicker.Builder(
                    itemExtent: 50.0,
                    onSelectedItemChanged: _ => { },
                    itemBuilder: (_, index) =>
                    {
                        return new Text($"{index}");
                    },
                    childCount: childCount));
        }

        tester.PumpWidget(BuildFrame(1));
        Assert.True(tester.RenderObject<RenderObject>(Find.Text("0")).Attached);

        tester.PumpWidget(BuildFrame(2));
        Assert.True(tester.RenderObject<RenderObject>(Find.Text("0")).Attached);
        Assert.True(tester.RenderObject<RenderObject>(Find.Text("1")).Attached);
    }

    [Fact(DisplayName = "picker selectionOverlay")]
    public void PickerSelectionOverlay()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new Align(
                alignment: Alignment.TopLeft,
                child: SizedBox.Square(
                    dimension: 300.0,
                    child: new CupertinoPicker(
                        itemExtent: 15.0,
                        onSelectedItemChanged: _ => { },
                        selectionOverlay: new CupertinoPickerDefaultSelectionOverlay(background: new Color(0x12345678)),
                        children: [new Text("1"), new Text("1")])))));

        PaintAssert.Paints(
            Find.ByType<CupertinoPicker>(),
            PaintPattern.Paints
                .RSuperellipse(color: new Color(0x12345678)));
    }

    [Fact(DisplayName = "CupertinoPicker.selectionOverlay is nullable")]
    public void CupertinoPickerSelectionOverlayIsNullable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new Align(
                alignment: Alignment.TopLeft,
                child: SizedBox.Square(
                    dimension: 300.0,
                    child: new CupertinoPicker(
                        itemExtent: 15.0,
                        onSelectedItemChanged: _ => { },
                        selectionOverlay: null,
                        children: [new Text("1"), new Text("1")])))));

        PaintAssert.DoesNotPaint(Find.ByType<CupertinoPicker>(), PaintPattern.Paints.RSuperellipse());
    }

    [Fact(DisplayName = "should be using directional decoration")]
    public void ShouldBeUsingDirectionalDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(brightness: Brightness.Light),
            home: new CupertinoPicker(
                itemExtent: 15.0,
                onSelectedItemChanged: _ => { },
                selectionOverlay: new CupertinoPickerDefaultSelectionOverlay(background: new Color(0x12345678)),
                children: [new Text("1"), new Text("1")])));

        Finder selectionContainer = Find.ByType<Container>();
        Container container = tester.FirstWidget<Container>(selectionContainer);
        EdgeInsetsGeometry? margin = container.Margin;
        BorderRadiusGeometry? borderRadius = (
            ((RoundedSuperellipseBorder?)(((ShapeDecoration?)container.Decoration))?.Shape))?.BorderRadius;

        Assert.Equal(EdgeInsetsDirectional.Only(start: 9.0, end: 9.0), margin);
        Assert.Equal(
            BorderRadiusDirectional.Horizontal(start: Radius.Circular(8), end: Radius.Circular(8)),
            borderRadius);
    }

    [Fact(DisplayName = "Scroll controller is detached upon dispose")]
    public void ScrollControllerIsDetachedUponDispose()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new SpyFixedExtentScrollController();
        AddTearDown(() => controller.Dispose());
        Assert.False(controller.HasListeners);
        Assert.Equal(0, controller.Positions.Count());

        tester.PumpWidget(new CupertinoApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Center(child: new CupertinoPicker(
                scrollController: controller,
                itemExtent: 50.0,
                onSelectedItemChanged: _ => { },
                children: Enumerable.Range(0, 3)
                    .Select<int, Widget>(index =>
                    {
                        return new SizedBox(width: 300.0, child: new Text(index.ToString()));
                    })
                    .ToList())))));
        Assert.True(controller.HasListeners);
        Assert.Equal(1, controller.Positions.Count());

        tester.PumpWidget(SizedBox.Expand());
        Assert.False(controller.HasListeners);
        Assert.Equal(0, controller.Positions.Count());
    }

    [Fact(DisplayName = "CupertinoPickerDefaultSelectionOverlay does not crash at zero area")]
    public void CupertinoPickerDefaultSelectionOverlayDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoPickerDefaultSelectionOverlay())));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoPickerDefaultSelectionOverlay>()));
    }

    [Fact(DisplayName = "CupertinoPicker does not crash at zero area")]
    public void CupertinoPickerDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Shrink(child: new CupertinoPicker(
            itemExtent: 2.0,
            onSelectedItemChanged: _ => { },
            children: [new Text("X"), new Text("Y")])))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoPicker>()));
    }

    private sealed class SpyFixedExtentScrollController : FixedExtentScrollController
    {
        public new bool HasListeners => base.HasListeners;
    }
}
