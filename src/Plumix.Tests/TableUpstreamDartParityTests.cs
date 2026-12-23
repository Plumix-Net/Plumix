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

// Dart parity source: flutter/packages/flutter/test/widgets/table_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TableUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color DebugRowDecorationColor = new Color(0xFF00FF00);

    [Fact(DisplayName = "Table widget calculate depth")]
    public void TableWidgetCalculateDepth()
    {
        using FrameworkDartTester tester = CreateTester();
        var outerTable = new UniqueKey();
        var innerTable = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                key: outerTable,
                children:
                [
                    new TableRow(
                        children:
                        [
                            new Table(
                                key: innerTable,
                                children: [new TableRow(children: [new Text("AAAAAA"), new Text("B"), new Text("C")])]),
                        ]),
                ])));
        RenderObject outerTableRenderObject = tester.RenderObject<RenderObject>(Find.ByKey(outerTable));
        RenderObject innerTableRenderObject = tester.RenderObject<RenderObject>(Find.ByKey(innerTable));
        RenderObject textRenderObject = tester.RenderObject<RenderObject>(Find.Text("AAAAAA"));
        Assert.Equal(innerTableRenderObject.Depth, outerTableRenderObject.Depth + 1);
        Assert.Equal(textRenderObject.Depth, innerTableRenderObject.Depth + 1);
    }

    [Fact(DisplayName = "Table widget can be detached and re-attached")]
    public void TableWidgetCanBeDetachedAndReAttached()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget table = new Table(
            key: new LabeledGlobalKey<State>(null),
            children:
            [
                new TableRow(
                    decoration: new BoxDecoration(Color: DebugRowDecorationColor),
                    children: [new Placeholder()]),
            ]);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new Center(child: table)));
        // Move table to a different location to simulate detaching and re-attaching effect.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Center(child: table))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Table widget - column offset (LTR)")]
    public void TableWidgetColumnOffsetLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Table(
                columnWidths: new Dictionary<int, TableColumnWidth>
                {
                    [0] = new FixedColumnWidth(100.0),
                    [1] = new FixedColumnWidth(110.0),
                    [2] = new FixedColumnWidth(125.0),
                },
                defaultColumnWidth: new FixedColumnWidth(333.0),
                children:
                [
                    new TableRow(children: [new Text("A1"), new Text("B1"), new Text("C1")]),
                    new TableRow(children: [new Text("A2"), new Text("B2"), new Text("C2")]),
                    new TableRow(children: [new Text("A3"), new Text("B3"), new Text("C3")]),
                ]))));

        Rect table = tester.GetRect(Find.ByType<Table>());
        Rect a1 = tester.GetRect(Find.Text("A1"));
        Rect a2 = tester.GetRect(Find.Text("A2"));
        Rect a3 = tester.GetRect(Find.Text("A3"));
        Rect b1 = tester.GetRect(Find.Text("B1"));
        Rect b2 = tester.GetRect(Find.Text("B2"));
        Rect b3 = tester.GetRect(Find.Text("B3"));
        Rect c1 = tester.GetRect(Find.Text("C1"));
        Rect c2 = tester.GetRect(Find.Text("C2"));
        Rect c3 = tester.GetRect(Find.Text("C3"));

        Assert.Equal(100.0, a1.Width);
        Assert.Equal(100.0, a2.Width);
        Assert.Equal(100.0, a3.Width);
        Assert.Equal(110.0, b1.Width);
        Assert.Equal(110.0, b2.Width);
        Assert.Equal(110.0, b3.Width);
        Assert.Equal(125.0, c1.Width);
        Assert.Equal(125.0, c2.Width);
        Assert.Equal(125.0, c3.Width);

        Assert.Equal(335.0, table.Width);

        Assert.Equal(table.Left, a1.Left);
        Assert.Equal(a1.Left, a2.Left);
        Assert.Equal(a1.Left, a3.Left);

        Assert.Equal(table.Left + a1.Width, b1.Left);
        Assert.Equal(b1.Left, b2.Left);
        Assert.Equal(b1.Left, b3.Left);

        Assert.Equal(table.Left + a1.Width + b1.Width, c1.Left);
        Assert.Equal(c1.Left, c2.Left);
        Assert.Equal(c1.Left, c3.Left);
    }

    [Fact(DisplayName = "Table widget - column offset (RTL)")]
    public void TableWidgetColumnOffsetRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Center(child: new Table(
                columnWidths: new Dictionary<int, TableColumnWidth>
                {
                    [0] = new FixedColumnWidth(100.0),
                    [1] = new FixedColumnWidth(110.0),
                    [2] = new FixedColumnWidth(125.0),
                },
                defaultColumnWidth: new FixedColumnWidth(333.0),
                children:
                [
                    new TableRow(children: [new Text("A1"), new Text("B1"), new Text("C1")]),
                    new TableRow(children: [new Text("A2"), new Text("B2"), new Text("C2")]),
                    new TableRow(children: [new Text("A3"), new Text("B3"), new Text("C3")]),
                ]))));

        Rect table = tester.GetRect(Find.ByType<Table>());
        Rect a1 = tester.GetRect(Find.Text("A1"));
        Rect a2 = tester.GetRect(Find.Text("A2"));
        Rect a3 = tester.GetRect(Find.Text("A3"));
        Rect b1 = tester.GetRect(Find.Text("B1"));
        Rect b2 = tester.GetRect(Find.Text("B2"));
        Rect b3 = tester.GetRect(Find.Text("B3"));
        Rect c1 = tester.GetRect(Find.Text("C1"));
        Rect c2 = tester.GetRect(Find.Text("C2"));
        Rect c3 = tester.GetRect(Find.Text("C3"));

        Assert.Equal(100.0, a1.Width);
        Assert.Equal(100.0, a2.Width);
        Assert.Equal(100.0, a3.Width);
        Assert.Equal(110.0, b1.Width);
        Assert.Equal(110.0, b2.Width);
        Assert.Equal(110.0, b3.Width);
        Assert.Equal(125.0, c1.Width);
        Assert.Equal(125.0, c2.Width);
        Assert.Equal(125.0, c3.Width);

        Assert.Equal(335.0, table.Width);

        Assert.Equal(table.Right, a1.Right);
        Assert.Equal(a1.Right, a2.Right);
        Assert.Equal(a1.Right, a3.Right);

        Assert.Equal(table.Right - a1.Width, b1.Right);
        Assert.Equal(b1.Right, b2.Right);
        Assert.Equal(b1.Right, b3.Right);

        Assert.Equal(table.Right - a1.Width - b1.Width, c1.Right);
        Assert.Equal(c1.Right, c2.Right);
        Assert.Equal(c1.Right, c3.Right);
    }

    [Fact(DisplayName = "Table widget - changing table dimensions")]
    public void TableWidgetChangingTableDimensions()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                children:
                [
                    new TableRow(children: [new Text("A"), new Text("B"), new Text("C")]),
                    new TableRow(children: [new Text("D"), new Text("E"), new Text("F")]),
                    new TableRow(children: [new Text("G"), new Text("H"), new Text("I")]),
                ])));
        RenderBox boxA1 = tester.RenderObject<RenderBox>(Find.Text("A"));
        RenderBox boxG1 = tester.RenderObject<RenderBox>(Find.Text("G"));
        Assert.NotNull(boxA1);
        Assert.NotNull(boxG1);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                children:
                [
                    new TableRow(children: [new Text("a"), new Text("b"), new Text("c"), new Text("d")]),
                    new TableRow(children: [new Text("e"), new Text("f"), new Text("g"), new Text("h")]),
                ])));
        RenderBox boxA2 = tester.RenderObject<RenderBox>(Find.Text("a"));
        RenderBox boxG2 = tester.RenderObject<RenderBox>(Find.Text("g"));
        Assert.NotNull(boxA2);
        Assert.NotNull(boxG2);
        Assert.Equal(boxA2, boxA1);
        Assert.NotEqual(boxG2, boxG1);
    }

    [Fact(DisplayName = "Really small deficit double precision error")]
    public void ReallySmallDeficitDoublePrecisionError()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/27083
        var cell = new SizedBox(width: 16.0, height: 16.0);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                children:
                [
                    new TableRow(children: [cell, cell, cell, cell, cell, cell]),
                    new TableRow(children: [cell, cell, cell, cell, cell, cell]),
                ])));
    }

    [Fact(DisplayName = "Calculating flex columns with small width deficit")]
    public void CalculatingFlexColumnsWithSmallWidthDeficit()
    {
        using FrameworkDartTester tester = CreateTester();
        var cell = new SizedBox(width: 1.0, height: 1.0);
        // If the error is present, pumpWidget() will fail due to an unsatisfied
        // assertion during the layout phase.
        tester.PumpWidget(new ConstrainedBox(
            constraints: BoxConstraints.Tight(new Size(600.0, 800.0)),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Table(
                    columnWidths: new Dictionary<int, TableColumnWidth>
                    {
                        [0] = new FlexColumnWidth(),
                        [1] = new FlexColumnWidth(0.123),
                        [2] = new FlexColumnWidth(0.123),
                        [3] = new FlexColumnWidth(0.123),
                        [4] = new FlexColumnWidth(0.123),
                        [5] = new FlexColumnWidth(0.123),
                        [6] = new FlexColumnWidth(0.123),
                    },
                    children:
                    [
                        new TableRow(children: Enumerable.Repeat(cell, 7).ToList()),
                        new TableRow(children: Enumerable.Repeat(cell, 7).ToList()),
                    ]))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Table widget - intrinsic sizing test")]
    public void TableWidgetIntrinsicSizingTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                defaultColumnWidth: new IntrinsicColumnWidth(),
                children:
                [
                    new TableRow(children: [new Text("AAA"), new Text("B"), new Text("C")]),
                    new TableRow(children: [new Text("D"), new Text("E"), new Text("FFFFFF")]),
                    new TableRow(children: [new Text("G"), new Text("H"), new Text("III")]),
                ])));
        RenderBox boxA = tester.RenderObject<RenderBox>(Find.Text("AAA"));
        RenderBox boxD = tester.RenderObject<RenderBox>(Find.Text("D"));
        RenderBox boxG = tester.RenderObject<RenderBox>(Find.Text("G"));
        RenderBox boxB = tester.RenderObject<RenderBox>(Find.Text("B"));
        Assert.Equal(boxD.Size, boxA.Size);
        Assert.Equal(boxG.Size, boxA.Size);
        Assert.True(boxA.Size.Width > boxB.Size.Width);
        Assert.Equal(boxB.Size.Height, boxA.Size.Height);
    }

    [Fact(DisplayName = "Table widget - intrinsic sizing test, resizing")]
    public void TableWidgetIntrinsicSizingTestResizing()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                defaultColumnWidth: new IntrinsicColumnWidth(),
                children:
                [
                    new TableRow(children: [new Text("AAAAAA"), new Text("B"), new Text("C")]),
                    new TableRow(children: [new Text("D"), new Text("EEE"), new Text("F")]),
                    new TableRow(children: [new Text("G"), new Text("H"), new Text("III")]),
                ])));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                defaultColumnWidth: new IntrinsicColumnWidth(),
                children:
                [
                    new TableRow(children: [new Text("A"), new Text("B"), new Text("C")]),
                    new TableRow(children: [new Text("D"), new Text("EEE"), new Text("F")]),
                    new TableRow(children: [new Text("G"), new Text("H"), new Text("III")]),
                ])));
        RenderBox boxA = tester.RenderObject<RenderBox>(Find.Text("A"));
        RenderBox boxD = tester.RenderObject<RenderBox>(Find.Text("D"));
        RenderBox boxG = tester.RenderObject<RenderBox>(Find.Text("G"));
        RenderBox boxB = tester.RenderObject<RenderBox>(Find.Text("B"));
        Assert.Equal(boxD.Size, boxA.Size);
        Assert.Equal(boxG.Size, boxA.Size);
        Assert.True(boxA.Size.Width < boxB.Size.Width);
        Assert.Equal(boxB.Size.Height, boxA.Size.Height);
    }

    [Fact(DisplayName = "Table widget - intrinsic sizing test, changing column widths")]
    public void TableWidgetIntrinsicSizingTestChangingColumnWidths()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                children:
                [
                    new TableRow(children: [new Text("AAA"), new Text("B"), new Text("C")]),
                    new TableRow(children: [new Text("D"), new Text("E"), new Text("FFFFFF")]),
                    new TableRow(children: [new Text("G"), new Text("H"), new Text("III")]),
                ])));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                defaultColumnWidth: new IntrinsicColumnWidth(),
                children:
                [
                    new TableRow(children: [new Text("AAA"), new Text("B"), new Text("C")]),
                    new TableRow(children: [new Text("D"), new Text("E"), new Text("FFFFFF")]),
                    new TableRow(children: [new Text("G"), new Text("H"), new Text("III")]),
                ])));
        RenderBox boxA = tester.RenderObject<RenderBox>(Find.Text("AAA"));
        RenderBox boxD = tester.RenderObject<RenderBox>(Find.Text("D"));
        RenderBox boxG = tester.RenderObject<RenderBox>(Find.Text("G"));
        RenderBox boxB = tester.RenderObject<RenderBox>(Find.Text("B"));
        Assert.Equal(boxD.Size, boxA.Size);
        Assert.Equal(boxG.Size, boxA.Size);
        Assert.True(boxA.Size.Width > boxB.Size.Width);
        Assert.Equal(boxB.Size.Height, boxA.Size.Height);
    }

    [Fact(DisplayName = "Table widget - keyed rows")]
    public void TableWidgetKeyedRows()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                children:
                [
                    new TableRow(
                        key: new ValueKey<int>(1),
                        children:
                        [
                            new TestStatefulWidget(key: new ValueKey<int>(11)),
                            new TestStatefulWidget(key: new ValueKey<int>(12)),
                        ]),
                    new TableRow(
                        key: new ValueKey<int>(2),
                        children:
                        [
                            new TestStatefulWidget(key: new ValueKey<int>(21)),
                            new TestStatefulWidget(key: new ValueKey<int>(22)),
                        ]),
                ])));

        TestStatefulWidgetState state11 = tester.State<TestStatefulWidgetState>(Find.ByKey(new ValueKey<int>(11)));
        TestStatefulWidgetState state12 = tester.State<TestStatefulWidgetState>(Find.ByKey(new ValueKey<int>(12)));
        TestStatefulWidgetState state21 = tester.State<TestStatefulWidgetState>(Find.ByKey(new ValueKey<int>(21)));
        TestStatefulWidgetState state22 = tester.State<TestStatefulWidgetState>(Find.ByKey(new ValueKey<int>(22)));

        Assert.True(state11.Mounted);
        Assert.True(state12.Mounted);
        Assert.True(state21.Mounted);
        Assert.True(state22.Mounted);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                children:
                [
                    new TableRow(
                        key: new ValueKey<int>(2),
                        children:
                        [
                            new TestStatefulWidget(key: new ValueKey<int>(21)),
                            new TestStatefulWidget(key: new ValueKey<int>(22)),
                        ]),
                ])));

        Assert.False(state11.Mounted);
        Assert.False(state12.Mounted);
        Assert.True(state21.Mounted);
        Assert.True(state22.Mounted);
    }

    [Fact(DisplayName = "Table widget - global key reparenting")]
    public void TableWidgetGlobalKeyReparenting()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        Key tableKey = new UniqueKey();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Expanded(
                        key: tableKey,
                        child: new Table(
                            children:
                            [
                                new TableRow(
                                    children:
                                    [
                                        new Container(key: new ValueKey<int>(1)),
                                        new TestStatefulWidget(key: key),
                                        new Container(key: new ValueKey<int>(2)),
                                    ]),
                            ])),
                ])));

        RenderTable table = tester.RenderObject<RenderTable>(Find.ByType<Table>());
        Assert.Equal(3, table.Row(0).Count());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Expanded(child: new TestStatefulWidget(key: key)),
                    new Expanded(
                        key: tableKey,
                        child: new Table(
                            children:
                            [
                                new TableRow(
                                    children:
                                    [
                                        new Container(key: new ValueKey<int>(1)),
                                        new Container(key: new ValueKey<int>(2)),
                                    ]),
                            ])),
                ])));

        Assert.Equal(table, tester.RenderObject<RenderObject>(Find.ByType<Table>()));
        Assert.Equal(2, table.Row(0).Count());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Expanded(
                        key: tableKey,
                        child: new Table(
                            children:
                            [
                                new TableRow(
                                    children:
                                    [
                                        new Container(key: new ValueKey<int>(1)),
                                        new TestStatefulWidget(key: key),
                                        new Container(key: new ValueKey<int>(2)),
                                    ]),
                            ])),
                ])));

        Assert.Equal(table, tester.RenderObject<RenderObject>(Find.ByType<Table>()));
        Assert.Equal(3, table.Row(0).Count());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Expanded(
                        key: tableKey,
                        child: new Table(
                            children:
                            [
                                new TableRow(
                                    children:
                                    [
                                        new Container(key: new ValueKey<int>(1)),
                                        new Container(key: new ValueKey<int>(2)),
                                    ]),
                            ])),
                    new Expanded(child: new TestStatefulWidget(key: key)),
                ])));

        Assert.Equal(table, tester.RenderObject<RenderObject>(Find.ByType<Table>()));
        Assert.Equal(2, table.Row(0).Count());
    }

    [Fact(DisplayName =
        "Does not crash if a child RenderObject is replaced by another RenderObject of a different type")]
    public void DoesNotCrashIfAChildRenderObjectIsReplacedByAnotherRenderObjectOfADifferentType()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(children: [new TableRow(children: [new TestChildWidget()])])));
        Finds.Nothing(Find.Text("CRASHHH"));

        TestChildState state = tester.State<TestChildState>(Find.ByType<TestChildWidget>());
        state.ToggleMe();

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(children: [new TableRow(children: [new TestChildWidget()])])));

        // Should not crash.
        Finds.OneWidget(Find.Text("CRASHHH"));
    }

    [DebugOnlyFact(DisplayName = "Table widget - Default textBaseline is null")]
    public void TableWidgetDefaultTextBaselineIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.ThrowsAny<AssertionError>(() => new Table(
            defaultVerticalAlignment: TableCellVerticalAlignment.Baseline));
    }

    [DebugOnlyFact(DisplayName = "Table widget requires all TableRows to have same number of children")]
    public void TableWidgetRequiresAllTableRowsToHaveSameNumberOfChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        FlutterError? error = null;
        try
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Table(children: [new TableRow(children: [new Text("Some Text")]), new TableRow()])));
        }
        catch (FlutterError e)
        {
            error = e;
        }
        finally
        {
            Assert.NotNull(error);
            Assert.Contains("Table contains irregular row lengths.", error!.ToStringDeep());
        }
    }

    [Fact(DisplayName = "Do not crash if a child that has not been laid out in a previous build is removed")]
    public void DoNotCrashIfAChildThatHasNotBeenLaidOutInAPreviousBuildIsRemoved()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/60488.
        Widget BuildTable(Key key)
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Table(
                    children: [new TableRow(children: [new KeyedSubtree(key: key, child: new Text("Hello"))])]));
        }

        tester.PumpWidget(BuildTable(new ValueKey<int>(1)), phase: EnginePhase.Build);

        tester.PumpWidget(BuildTable(new ValueKey<int>(2)));

        Assert.Null(tester.TakeException());
        Finds.OneWidget(Find.Text("Hello"));
    }

    [DebugOnlyFact(DisplayName = "TableRow with no children throws an error message")]
    public void TableRowWithNoChildrenThrowsAnErrorMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/119541.
        string result = "no exception";

        // Test TableRow with children.
        try
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Table(children: [new TableRow(children: [new Text("A")])])));
        }
        catch (FlutterError e)
        {
            result = e.ToString();
        }

        Assert.Equal("no exception", result);

        // Test TableRow with no children.
        try
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Table(children: [new TableRow()])));
        }
        catch (FlutterError e)
        {
            result = e.ToString();
        }

        Assert.Equal(
            "One or more TableRow have no children.\n"
                + "Every TableRow in a Table must have at least one child, so there is no empty row.",
            result);
    }

    [Fact(DisplayName = "Set defaultVerticalAlignment to intrinsic height and check their heights")]
    public void SetDefaultVerticalAlignmentToIntrinsicHeightAndCheckTheirHeights()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget table = new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Table(
                defaultVerticalAlignment: TableCellVerticalAlignment.IntrinsicHeight,
                children:
                [
                    new TableRow(
                        children:
                        [
                            new SizedBox(height: 100.0, child: new Text("A")),
                            new SizedBox(height: 200.0, child: new Text("B")),
                        ]),
                    new TableRow(
                        children:
                        [
                            new SizedBox(height: 200.0, child: new Text("C")),
                            new SizedBox(height: 300.0, child: new Text("D")),
                        ]),
                ]));

        // load and check if render object was created.
        tester.PumpWidget(table);
        Finds.OneWidget(Find.ByWidget(table));

        RenderBox boxA = tester.RenderObject<RenderBox>(Find.Text("A"));
        RenderBox boxB = tester.RenderObject<RenderBox>(Find.Text("B"));

        // boxA and boxB must be the same height, even though boxB is higher than boxA initially.
        Assert.Equal(boxB.Size.Height, boxA.Size.Height);

        RenderBox boxC = tester.RenderObject<RenderBox>(Find.Text("C"));
        RenderBox boxD = tester.RenderObject<RenderBox>(Find.Text("D"));

        // boxC and boxD must be the same height, even though boxD is higher than boxC initially.
        Assert.Equal(boxD.Size.Height, boxC.Size.Height);

        // boxD (300.0h) should be higher than boxA (200.0h) which has the same height of boxB.
        Assert.True(boxD.Size.Height > boxA.Size.Height);
    }

    [Fact(DisplayName = "Single-row Table does not crash when a cell child paints below the row bottom")]
    public void SingleRowTableDoesNotCrashWhenACellChildPaintsBelowTheRowBottom()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/177038.
        var semantics = new SemanticsTester(tester);

        // OverflowBox lets its child exceed the cell's vertical bounds, so the
        // child's semantic rect extends below the table.
        tester.PumpWidget(new TestWidgetsApp(home: new Table(
            children:
            [
                new TableRow(
                    children:
                    [
                        new SizedBox(
                            height: 20.0,
                            child: new OverflowBox(
                                maxHeight: double.PositiveInfinity,
                                alignment: Alignment.TopLeft,
                                child: new Column(
                                    mainAxisSize: MainAxisSize.Min,
                                    children:
                                    [
                                        new SizedBox(height: 10.0, child: new Text("A")),
                                        new SizedBox(height: 10.0, child: new Text("B")),
                                        new SizedBox(height: 10.0, child: new Text("C")),
                                    ]))),
                    ]),
            ])));

        Assert.Null(tester.TakeException());
        semantics.Dispose();
    }

    [Fact(DisplayName = "Table reuse the semantics nodes for cell wrappers")]
    public void TableReuseTheSemanticsNodesForCellWrappers()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode();
        tester.PumpWidget(new TestWidgetsApp(home: new Table(
            children: [new TableRow(children: [new TestTextField(focusNode: focusNode)])])));

        SemanticsNode textFieldSemanticsNode = Find.Semantics.ByFlag(SemanticsFlags.IsTextField).Evaluate().First();
        int? cellWrapperId = textFieldSemanticsNode.Parent?.Id;

        focusNode.RequestFocus();
        tester.PumpAndSettle();

        SemanticsNode textFieldSemanticsNodeNew = Find.Semantics.ByFlag(SemanticsFlags.IsTextField).Evaluate().First();

        int? cellWrapperIdAfterUIchanges = textFieldSemanticsNodeNew.Parent?.Id;
        Assert.Equal(cellWrapperId, cellWrapperIdAfterUIchanges);
    }

    private sealed class TestStatefulWidget : StatefulWidget
    {
        public TestStatefulWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestStatefulWidgetState();
    }

    private sealed class TestStatefulWidgetState : State<TestStatefulWidget>
    {
        public override Widget Build(BuildContext context) => new Container();
    }

    private sealed class TestChildWidget : StatefulWidget
    {
        public TestChildWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestChildState();
    }

    private sealed class TestChildState : State<TestChildWidget>
    {
        public bool Toggle { get; set; } = true;

        public void ToggleMe()
        {
            SetState(() => Toggle = !Toggle);
        }

        public override Widget Build(BuildContext context) => Toggle ? new SizedBox() : new Text("CRASHHH");
    }
}
