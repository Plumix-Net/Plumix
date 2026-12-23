using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/column_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ColumnUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Column with MainAxisAlignment.center")]
    public void ColumnWithMainAxisAlignmentCenter()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's top edges should be at 200, 300
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.Center,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(200.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.end")]
    public void ColumnWithMainAxisAlignmentEnd()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's top edges should be at 300, 400, 500.
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.End,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(400.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.spaceBetween")]
    public void ColumnWithMainAxisAlignmentSpaceBetween()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's top edges should be at 0, 250, 500
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(0.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(250.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.spaceAround")]
    public void ColumnWithMainAxisAlignmentSpaceAround()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        var child3Key = new ValueKey<string>("child3");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's top edges should be at 25, 175, 325, 475
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0),
                new SizedBox(key: child3Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(25.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(175.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(325.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child3Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(475.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.spaceEvenly")]
    public void ColumnWithMainAxisAlignmentSpaceEvenly()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x20 children's top edges should be at 135, 290, 445
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 20.0),
                new SizedBox(key: child1Key, width: 100.0, height: 20.0),
                new SizedBox(key: child2Key, width: 100.0, height: 20.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(20.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(135.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(20.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(290.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(20.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(445.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column MainAxisSize.min layout at zero size")]
    public void ColumnMainAxisSizeMinLayoutAtZeroSize()
    {
        using FrameworkDartTester tester = CreateTester();
        var childKey = new ValueKey<string>("childKey");

        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new Column(
            mainAxisSize: MainAxisSize.Min,
            children: [new SizedBox(key: childKey, width: 100.0, height: 100.0)]))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(0.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.center")]
    public void ColumnWithMainAxisAlignmentCenter2()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's bottom edges should be at 200, 300 from bottom
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.Center,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(200.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.end")]
    public void ColumnWithMainAxisAlignmentEnd2()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's bottom edges should be at 300, 400, 500 from bottom.
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.End,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(200.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(100.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(0.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.spaceBetween")]
    public void ColumnWithMainAxisAlignmentSpaceBetween2()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's bottom edges should be at 0, 250, 500 from bottom
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(250.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(0.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.spaceAround")]
    public void ColumnWithMainAxisAlignmentSpaceAround2()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        var child3Key = new ValueKey<string>("child3");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x100 children's bottom edges should be at 25, 175, 325, 475 from bottom
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0),
                new SizedBox(key: child3Key, width: 100.0, height: 100.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0 - 25.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0 - 175.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0 - 325.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child3Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0 - 475.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column with MainAxisAlignment.spaceEvenly")]
    public void ColumnWithMainAxisAlignmentSpaceEvenly2()
    {
        using FrameworkDartTester tester = CreateTester();
        var columnKey = new ValueKey<string>("column");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Column should be as high as the test: 600.
        // The 100x20 children's bottom edges should be at 135, 290, 445 from bottom
        tester.PumpWidget(new Center(child: new Column(
            key: columnKey,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            verticalDirection: VerticalDirection.Up,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 20.0),
                new SizedBox(key: child1Key, width: 100.0, height: 20.0),
                new SizedBox(key: child2Key, width: 100.0, height: 20.0),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(columnKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(20.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(600.0 - 135.0 - 20.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(20.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(600.0 - 290.0 - 20.0, boxParentData.offset.Dy);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(20.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(600.0 - 445.0 - 20.0, boxParentData.offset.Dy);
    }

    [Fact(DisplayName = "Column MainAxisSize.min layout at zero size")]
    public void ColumnMainAxisSizeMinLayoutAtZeroSize2()
    {
        using FrameworkDartTester tester = CreateTester();
        var childKey = new ValueKey<string>("childKey");

        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new Column(
            mainAxisSize: MainAxisSize.Min,
            verticalDirection: VerticalDirection.Up,
            children: [new SizedBox(key: childKey, width: 100.0, height: 100.0)]))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(0.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
    }

    [Fact(DisplayName = "Can update Column.spacing value")]
    public void CanUpdateColumnSpacingValue()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildColumn(double spacing)
        {
            return new Center(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Column(
                    spacing: spacing,
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new Container(height: 100.0, width: 100.0, color: new Color(0xFFFF0000)),
                        new Container(height: 100.0, width: 100.0, color: new Color(0xFF0000FF)),
                        new Container(height: 100.0, width: 100.0, color: new Color(0xff00FF00)),
                    ])));
        }

        tester.PumpWidget(BuildColumn(spacing: 8.0));

        Assert.Equal(8.0, tester.Widget<Column>(Find.ByType<Column>()).Spacing);
        Assert.Equal(100.0, tester.GetSize(Find.ByType<Column>()).Width);
        Assert.Equal(316.0, tester.GetSize(Find.ByType<Column>()).Height);

        tester.PumpWidget(BuildColumn(spacing: 18.0));

        Assert.Equal(18.0, tester.Widget<Column>(Find.ByType<Column>()).Spacing);
        Assert.Equal(100.0, tester.GetSize(Find.ByType<Column>()).Width);
        Assert.Equal(336.0, tester.GetSize(Find.ByType<Column>()).Height);
    }
}
