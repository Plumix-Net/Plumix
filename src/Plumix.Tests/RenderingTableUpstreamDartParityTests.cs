using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/rendering/table_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RenderingTableUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Table control test: constrained flex columns")]
    public void TableControlTestConstrainedFlexColumns()
    {
        var table = new RenderTable(textDirection: TextDirection.Ltr);
        var children = Enumerable.Range(0, 6).Select<int, RenderBox>(_ => new RenderPositionedBox()).ToList();

        table.SetFlatChildren(6, children);
        Layout(table, constraints: BoxConstraints.TightFor(width: 100.0));

        const double expectedWidth = 100.0 / 6.0;
        foreach (var child in children)
        {
            Assert.Equal(expectedWidth, child.Size.Width, 1e-10);
        }
    }

    [DebugOnlyFact(DisplayName = "Table test: combinations")]
    public void TableTestCombinations()
    {
        RenderTable table = null!;
        Layout(new RenderPositionedBox(child: table = new RenderTable(
            columns: 5,
            rows: 5,
            defaultColumnWidth: new IntrinsicColumnWidth(),
            textDirection: TextDirection.Ltr,
            defaultVerticalAlignment: TableCellVerticalAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic)));

        Assert.Equal(Size.Zero, table.Size);

        table.SetChild(2, 4, SizedBox(100.0, 200.0));

        PumpFrame();

        Assert.Equal(new Size(100.0, 200.0), table.Size);

        table.SetChild(0, 0, SizedBox(10.0, 30.0));
        table.SetChild(1, 0, SizedBox(20.0, 20.0));
        table.SetChild(2, 0, SizedBox(30.0, 10.0));

        PumpFrame();

        Assert.Equal(new Size(130.0, 230.0), table.Size);
        Assert.Equal(
            "RenderTable#00000 relayoutBoundary=up1 NEEDS-PAINT NEEDS-COMPOSITING-BITS-UPDATE\n"
                + " │ parentData: offset=Offset(335.0, 185.0) (can use size)\n"
                + " │ constraints: BoxConstraints(0.0<=w<=800.0, 0.0<=h<=600.0)\n"
                + " │ semantic boundary\n"
                + " │ size: Size(130.0, 230.0)\n"
                + " │ default column width: IntrinsicColumnWidth(flex: null)\n"
                + " │ table size: 5×5\n"
                + " │ column offsets: 0.0, 10.0, 30.0, 130.0, 130.0\n"
                + " │ row offsets: 0.0, 30.0, 30.0, 30.0, 30.0, 230.0\n"
                + " │\n"
                + " ├─child (0, 0): RenderConstrainedBox#00000 relayoutBoundary=up2 NEEDS-PAINT\n"
                + " │   parentData: offset=Offset(0.0, 0.0); default vertical alignment\n"
                + " │     (can use size)\n"
                + " │   constraints: BoxConstraints(w=10.0, 0.0<=h<=Infinity)\n"
                + " │   size: Size(10.0, 30.0)\n"
                + " │   additionalConstraints: BoxConstraints(w=10.0, h=30.0)\n"
                + " │\n"
                + " ├─child (1, 0): RenderConstrainedBox#00000 relayoutBoundary=up2 NEEDS-PAINT\n"
                + " │   parentData: offset=Offset(10.0, 0.0); default vertical alignment\n"
                + " │     (can use size)\n"
                + " │   constraints: BoxConstraints(w=20.0, 0.0<=h<=Infinity)\n"
                + " │   size: Size(20.0, 20.0)\n"
                + " │   additionalConstraints: BoxConstraints(w=20.0, h=20.0)\n"
                + " │\n"
                + " ├─child (2, 0): RenderConstrainedBox#00000 relayoutBoundary=up2 NEEDS-PAINT\n"
                + " │   parentData: offset=Offset(30.0, 0.0); default vertical alignment\n"
                + " │     (can use size)\n"
                + " │   constraints: BoxConstraints(w=100.0, 0.0<=h<=Infinity)\n"
                + " │   size: Size(100.0, 10.0)\n"
                + " │   additionalConstraints: BoxConstraints(w=30.0, h=10.0)\n"
                + " │\n"
                + " ├─child (3, 0) is null\n"
                + " ├─child (4, 0) is null\n"
                + " ├─child (0, 1) is null\n"
                + " ├─child (1, 1) is null\n"
                + " ├─child (2, 1) is null\n"
                + " ├─child (3, 1) is null\n"
                + " ├─child (4, 1) is null\n"
                + " ├─child (0, 2) is null\n"
                + " ├─child (1, 2) is null\n"
                + " ├─child (2, 2) is null\n"
                + " ├─child (3, 2) is null\n"
                + " ├─child (4, 2) is null\n"
                + " ├─child (0, 3) is null\n"
                + " ├─child (1, 3) is null\n"
                + " ├─child (2, 3) is null\n"
                + " ├─child (3, 3) is null\n"
                + " ├─child (4, 3) is null\n"
                + " ├─child (0, 4) is null\n"
                + " ├─child (1, 4) is null\n"
                + " ├─child (2, 4): RenderConstrainedBox#00000 relayoutBoundary=up2 NEEDS-PAINT\n"
                + " │   parentData: offset=Offset(30.0, 30.0); default vertical alignment\n"
                + " │     (can use size)\n"
                + " │   constraints: BoxConstraints(w=100.0, 0.0<=h<=Infinity)\n"
                + " │   size: Size(100.0, 200.0)\n"
                + " │   additionalConstraints: BoxConstraints(w=100.0, h=200.0)\n"
                + " │\n"
                + " ├─child (3, 4) is null\n"
                + " └─child (4, 4) is null\n",
            FrameworkDartTester.IgnoringHashCodes(table.ToStringDeep(minLevel: DiagnosticLevel.Info)));
    }

    [Fact(DisplayName = "Table flex sizing")]
    public void TableFlexSizing()
    {
        var cellConstraints = BoxConstraints.TightFor(width: 100.0, height: 100.0);
        var table = new RenderTable(
            textDirection: TextDirection.Rtl,
            children:
            [
                Enumerable.Range(0, 7).Select<int, RenderBox>(_ => new RenderConstrainedBox(
                    additionalConstraints: cellConstraints)).ToList(),
            ],
            columnWidths: new Dictionary<int, TableColumnWidth>
            {
                [0] = new FlexColumnWidth(),
                [1] = new FlexColumnWidth(0.123),
                [2] = new FlexColumnWidth(0.123),
                [3] = new FlexColumnWidth(0.123),
                [4] = new FlexColumnWidth(0.123),
                [5] = new FlexColumnWidth(0.123),
                [6] = new FlexColumnWidth(0.123),
            });

        Layout(table, constraints: BoxConstraints.Tight(new Size(800.0, 600.0)));
        Assert.True(table.HasSize);
    }

    [Fact(DisplayName = "Table paints a borderRadius")]
    public void TablePaintsABorderRadius()
    {
        var table = new RenderTable(
            textDirection: TextDirection.Ltr,
            border: TableBorder.All(borderRadius: BorderRadius.All(Radius.Circular(8.0))));
        Layout(table);
        table.SetFlatChildren(
            2,
            [
                new RenderPositionedBox(),
                new RenderPositionedBox(),
                new RenderPositionedBox(),
                new RenderPositionedBox(),
            ]);
        PumpFrame();
        PaintAssert.Paints(
            table,
            PaintPattern.Paints
                .Path()
                .Path()
                .DRRect(
                    outer: RRect.FromLTRBR(0.0, 0.0, 800.0, 0.0, Radius.Circular(8.0)),
                    inner: RRect.FromLTRBR(1.0, 1.0, 799.0, -1.0, Radius.Circular(7.0))));
    }

    [Fact(DisplayName = "MaxColumnWidth.flex returns the correct result")]
    public void MaxColumnWidthFlexReturnsTheCorrectResult()
    {
        var columnWidth = new MaxColumnWidth(new FixedColumnWidth(100.0), new FlexColumnWidth());
        double? flexValue = columnWidth.Flex([]);
        Assert.Equal(1.0, flexValue);

        // Swap a and b, check for same result.
        columnWidth = new MaxColumnWidth(new FlexColumnWidth(), new FixedColumnWidth(100.0));
        // Same result.
        Assert.Equal(flexValue, columnWidth.Flex([]));
    }

    [Fact(DisplayName = "MinColumnWidth.flex returns the correct result")]
    public void MinColumnWidthFlexReturnsTheCorrectResult()
    {
        var columnWidth = new MinColumnWidth(new FixedColumnWidth(100.0), new FlexColumnWidth());
        double? flexValue = columnWidth.Flex([]);
        Assert.Equal(1.0, flexValue);

        // Swap a and b, check for same result.
        columnWidth = new MinColumnWidth(new FlexColumnWidth(), new FixedColumnWidth(100.0));
        // Same result.
        Assert.Equal(flexValue, columnWidth.Flex([]));
    }

    [Fact(DisplayName = "TableRows with different constraints, but vertically with intrinsicHeight")]
    public void TableRowsWithDifferentConstraintsButVerticallyWithIntrinsicHeight()
    {
        var firstConstraints = BoxConstraints.TightFor(width: 100.0, height: 100.0);
        var secondConstraints = BoxConstraints.TightFor(width: 200.0, height: 200.0);

        var table = new RenderTable(
            textDirection: TextDirection.Rtl,
            defaultVerticalAlignment: TableCellVerticalAlignment.IntrinsicHeight,
            children:
            [
                [
                    new RenderConstrainedBox(additionalConstraints: firstConstraints),
                    new RenderConstrainedBox(additionalConstraints: secondConstraints),
                ],
            ],
            columnWidths: new Dictionary<int, TableColumnWidth>
            {
                [0] = new FlexColumnWidth(),
                [1] = new FlexColumnWidth(),
            });

        var size = new Size(300.0, 300.0);

        // Layout the table with a fixed size.
        Layout(table, constraints: BoxConstraints.Tight(size));

        // Make sure the table has a size and that the children are filled vertically to the highest cell.
        Assert.Equal(size, table.Size);
        Assert.Equal(TableCellVerticalAlignment.IntrinsicHeight, table.DefaultVerticalAlignment);
    }

    [Fact(DisplayName = "Empty table intrinsic dimensions should not crash")]
    public void EmptyTableIntrinsicDimensionsShouldNotCrash()
    {
        // Test that empty tables (0 rows x 0 columns) don't cause division by zero
        // when intrinsic size methods are called with non-zero constraints.
        var table = new RenderTable(textDirection: TextDirection.Ltr);

        // Verify table is empty
        Assert.Equal(0, table.Rows);
        Assert.Equal(0, table.Columns);

        // These should all return 0.0 without crashing (previously caused division by zero)
        Assert.Equal(0.0, table.GetMinIntrinsicWidth(100.0));
        Assert.Equal(0.0, table.GetMaxIntrinsicWidth(100.0));
        Assert.Equal(0.0, table.GetMinIntrinsicHeight(100.0));
        Assert.Equal(0.0, table.GetMaxIntrinsicHeight(100.0));

        // Also test with infinite constraints
        Assert.Equal(0.0, table.GetMinIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(0.0, table.GetMaxIntrinsicWidth(double.PositiveInfinity));
        Assert.Equal(0.0, table.GetMinIntrinsicHeight(double.PositiveInfinity));
        Assert.Equal(0.0, table.GetMaxIntrinsicHeight(double.PositiveInfinity));
    }

    private static RenderBox SizedBox(double width, double height)
    {
        return new RenderConstrainedBox(additionalConstraints: BoxConstraints.Tight(new Size(width, height)));
    }
}
