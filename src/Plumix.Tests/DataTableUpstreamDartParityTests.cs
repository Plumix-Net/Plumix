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

// Dart parity source: material_ui/test/data_table_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DataTableUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DataTable control test")]
    public void DataTableControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        Widget BuildTable(int? sortColumnIndex = null, bool sortAscending = true)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                onSelectAll: value =>
                {
                    log.Add($"select-all: {value}");
                },
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (columnIndex, ascending) =>
                        {
                            log.Add($"column-sort: {columnIndex} {ascending}");
                        })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ =>
                        {
                            log.Add($"row-selected: {dessert.Name}");
                        },
                        onLongPress: () =>
                        {
                            log.Add($"onLongPress: {dessert.Name}");
                        },
                        onHover: hovering =>
                        {
                            if (hovering)
                            {
                                log.Add($"onHover: {dessert.Name}");
                            }
                        },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(
                                new Text($"{dessert.Calories}"),
                                showEditIcon: true,
                                onTap: () =>
                                {
                                    log.Add($"cell-tap: {dessert.Calories}");
                                },
                                onDoubleTap: () =>
                                {
                                    log.Add($"cell-doubleTap: {dessert.Calories}");
                                },
                                onLongPress: () =>
                                {
                                    log.Add($"cell-longPress: {dessert.Calories}");
                                },
                                onTapCancel: () =>
                                {
                                    log.Add($"cell-tapCancel: {dessert.Calories}");
                                },
                                onTapDown: _ =>
                                {
                                    log.Add($"cell-tapDown: {dessert.Calories}");
                                })
                        ]);
                }).ToList());
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));

        tester.Tap(Find.ByType<Checkbox>().First);

        Assert.Equal(new List<string> { "select-all: True" }, log);
        log.Clear();

        tester.Tap(Find.Text("Cupcake"));

        Assert.Equal(new List<string> { "row-selected: Cupcake" }, log);
        log.Clear();

        tester.LongPress(Find.Text("Cupcake"));

        Assert.Equal(new List<string> { "onLongPress: Cupcake" }, log);
        log.Clear();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();
        gesture.MoveTo(tester.GetCenter(Find.Text("Cupcake")));

        Assert.Equal(new List<string> { "onHover: Cupcake" }, log);
        log.Clear();

        tester.Tap(Find.Text("Calories"));

        Assert.Equal(new List<string> { "column-sort: 1 True" }, log);
        log.Clear();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(sortColumnIndex: 1))));
        tester.PumpAndSettle(Ms(200));
        tester.Tap(Find.Text("Calories"));

        Assert.Equal(new List<string> { "column-sort: 1 False" }, log);
        log.Clear();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(
            sortColumnIndex: 1,
            sortAscending: false))));
        tester.PumpAndSettle(Ms(200));

        tester.Tap(Find.Text("375"));
        tester.Pump(Ms(100));
        tester.Tap(Find.Text("375"));

        Assert.Equal(new List<string> { "cell-doubleTap: 375" }, log);
        log.Clear();

        tester.LongPress(Find.Text("375"));
        // The tap down is triggered on gesture down.
        // Then, the cancel is triggered when the gesture arena
        // recognizes that the long press overrides the tap event
        // so it triggers a tap cancel, followed by the long press.
        Assert.Equal(new List<string> { "cell-tapDown: 375", "cell-tapCancel: 375", "cell-longPress: 375" }, log);
        log.Clear();

        gesture = tester.StartGesture(tester.GetRect(Find.Text("375")).Center, PointerDeviceKind.Touch);
        tester.Pump(Ms(100));
        // onTapDown callback is registered.
        Assert.Equal(new List<string> { "cell-tapDown: 375" }, log);
        gesture.Up();

        tester.Pump(TimeSpan.FromSeconds(1));
        // onTap callback is registered after the gesture is removed.
        Assert.Equal(new List<string> { "cell-tapDown: 375", "cell-tap: 375" }, log);
        log.Clear();

        // dragging off the bounds of the cell calls the cancel callback
        gesture = tester.StartGesture(tester.GetRect(Find.Text("375")).Center, PointerDeviceKind.Touch);
        tester.Pump(Ms(100));
        gesture.MoveBy(new Offset(0.0, 200.0));
        gesture.Cancel();
        Assert.Equal(new List<string> { "cell-tapDown: 375", "cell-tapCancel: 375" }, log);

        log.Clear();

        tester.Tap(Find.ByType<Checkbox>().Last);

        Assert.Equal(new List<string> { "row-selected: KitKat" }, log);
        log.Clear();
    }

    [Fact(DisplayName = "DataTable control test - tristate")]
    public void DataTableControlTestTristate()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        int numItems = 3;
        Widget BuildTable(List<bool> selected, int? disabledIndex = null)
        {
            return new DataTable(
                onSelectAll: value =>
                {
                    log.Add($"select-all: {value}");
                },
                columns: [new DataColumn(label: new Text("Name"), tooltip: "Name")],
                rows: Enumerable.Range(0, numItems)
                    .Select<int, DataRow>(index => new DataRow(
                        cells: [new DataCell(new Text($"Row {index}"))],
                        selected: selected[index],
                        onSelectChanged: index == disabledIndex
                            ? null
                            : _ =>
                            {
                                log.Add($"row-selected: {index}");
                            }))
                    .ToList());
        }

        // Tapping the parent checkbox when no rows are selected, selects all.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable([false, false, false]))));
        tester.Tap(Find.ByType<Checkbox>().First);

        Assert.Equal(new List<string> { "select-all: True" }, log);
        log.Clear();

        // Tapping the parent checkbox when some rows are selected, selects all.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable([true, false, true]))));
        tester.Tap(Find.ByType<Checkbox>().First);

        Assert.Equal(new List<string> { "select-all: True" }, log);
        log.Clear();

        // Tapping the parent checkbox when all rows are selected, deselects all.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable([true, true, true]))));
        tester.Tap(Find.ByType<Checkbox>().First);

        Assert.Equal(new List<string> { "select-all: False" }, log);
        log.Clear();

        // Tapping the parent checkbox when all rows are selected and one is
        // disabled, deselects all.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(
            [true, true, false],
            disabledIndex: 2))));
        tester.Tap(Find.ByType<Checkbox>().First);

        Assert.Equal(new List<string> { "select-all: False" }, log);
        log.Clear();
    }

    [Fact(DisplayName = "DataTable control test - no checkboxes")]
    public void DataTableControlTestNoCheckboxes()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        Widget BuildTable(bool checkboxes = false)
        {
            return new DataTable(
                showCheckboxColumn: checkboxes,
                onSelectAll: value =>
                {
                    log.Add($"select-all: {value}");
                },
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(label: new Text("Calories"), tooltip: "Calories", numeric: true)
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ =>
                        {
                            log.Add($"row-selected: {dessert.Name}");
                        },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(
                                new Text($"{dessert.Calories}"),
                                showEditIcon: true,
                                onTap: () =>
                                {
                                    log.Add($"cell-tap: {dessert.Calories}");
                                })
                        ]);
                }).ToList());
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));

        Finds.Nothing(Find.ByType<Checkbox>());
        tester.Tap(Find.Text("Cupcake"));

        Assert.Equal(new List<string> { "row-selected: Cupcake" }, log);
        log.Clear();

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(checkboxes: true))));

        tester.PumpAndSettle(Ms(200));
        Finder checkboxes = Find.ByType<Checkbox>();
        Finds.NWidgets(checkboxes, 11);
        tester.Tap(checkboxes.First);

        Assert.Equal(new List<string> { "select-all: True" }, log);
        log.Clear();
    }

    [Fact(DisplayName = "DataTable overflow test - header")]
    public void DataTableOverflowTestHeader()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            headingTextStyle: new TextStyle(FontSize: 14.0, LetterSpacing: 0.0),
            columns: [new DataColumn(label: new Text(string.Concat(Enumerable.Repeat("X", 2000))))],
            rows: [new DataRow(cells: [new DataCell(new Text("X"))])]))));

        Assert.True(tester.RenderObject<RenderBox>(Find.ByType<Text>().First).Size.Width > 800.0);
        Assert.True(tester.RenderObject<RenderBox>(Find.ByType<Row>().First).Size.Width > 800.0);
        Assert.Null(tester.TakeException()); // column overflows table, but text doesn't overflow cell
    }

    [Fact(DisplayName = "DataTable overflow test")]
    public void DataTableOverflowTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: [new DataColumn(label: new Text("X"))],
            rows: [new DataRow(cells: [new DataCell(new Text(string.Concat(Enumerable.Repeat("X", 2000))))])]))));
        Assert.True(tester.RenderObject<RenderBox>(Find.ByType<Text>().First).Size.Width < 800.0);
        Assert.True(tester.RenderObject<RenderBox>(Find.ByType<Row>().First).Size.Width > 800.0);
        Assert.Null(tester.TakeException()); // cell overflows table, but text doesn't overflow cell
    }

    [Fact(DisplayName = "DataTable overflow test")]
    public void DataTableOverflowTest2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: [new DataColumn(label: new Text("X"))],
            rows: [new DataRow(cells: [new DataCell(new Text(string.Concat(Enumerable.Repeat("X ", 2000))))])]))));
        Assert.True(tester.RenderObject<RenderBox>(Find.ByType<Text>().First).Size.Width < 800.0);
        Assert.True(tester.RenderObject<RenderBox>(Find.ByType<Row>().First).Size.Width < 800.0);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "DataTable column onSort test")]
    public void DataTableColumnOnSortTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: [new DataColumn(label: new Text("Dessert"))],
            rows: [new DataRow(cells: [new DataCell(new Text("Lollipop"))])]))));
        tester.Tap(Find.Text("Dessert"));
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "DataTable sort indicator orientation")]
    public void DataTableSortIndicatorOrientation()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildTable(bool sortAscending = true)
        {
            return new DataTable(
                sortColumnIndex: 0,
                sortAscending: sortAscending,
                columns: [new DataColumn(label: new Text("Name"), tooltip: "Name", onSort: (_, _) => { })],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(cells: [new DataCell(new Text(dessert.Name))]);
                }).ToList());
        }

        // Check for ascending list
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));
        Finder iconFinder = Find.Descendant(
            of: Find.ByType<DataTable>(),
            matching: Find.WidgetWithIcon<Transform>(Icons.ArrowUpward));
        // The `tester.widget` ensures that there is exactly one upward arrow.
        Transform transformOfArrow = tester.Widget<Transform>(iconFinder);
        Assert.Equal(Rotation(Matrix4.Identity()), Rotation(transformOfArrow.Matrix));

        // Check for descending list.
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(sortAscending: false))));
        tester.PumpAndSettle();
        // The `tester.widget` ensures that there is exactly one upward arrow.
        transformOfArrow = tester.Widget<Transform>(iconFinder);
        Assert.Equal(Rotation(Matrix4.RotationZ(Math.PI)), Rotation(transformOfArrow.Matrix));
    }

    [Fact(DisplayName = "DataTable sort indicator orientation does not change on state update")]
    public void DataTableSortIndicatorOrientationDoesNotChangeOnStateUpdate()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/43724
        Widget BuildTable(string title = "Name1")
        {
            return new DataTable(
                sortColumnIndex: 0,
                columns: [new DataColumn(label: new Text(title), tooltip: "Name", onSort: (_, _) => { })],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(cells: [new DataCell(new Text(dessert.Name))]);
                }).ToList());
        }

        // Check for ascending list
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));
        Finder iconFinder = Find.Descendant(
            of: Find.ByType<DataTable>(),
            matching: Find.WidgetWithIcon<Transform>(Icons.ArrowUpward));
        // The `tester.widget` ensures that there is exactly one upward arrow.
        Transform transformOfArrow = tester.Widget<Transform>(iconFinder);
        Assert.Equal(Rotation(Matrix4.Identity()), Rotation(transformOfArrow.Matrix));

        // Cause a rebuild by updating the widget
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(title: "Name2"))));
        tester.PumpAndSettle();
        // The `tester.widget` ensures that there is exactly one upward arrow.
        transformOfArrow = tester.Widget<Transform>(iconFinder);
        Assert.Equal(Rotation(Matrix4.Identity()), Rotation(transformOfArrow.Matrix));
    }

    [Fact(DisplayName = "DataTable sort indicator orientation does not change on state update - reverse")]
    public void DataTableSortIndicatorOrientationDoesNotChangeOnStateUpdateReverse()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/43724
        Widget BuildTable(string title = "Name1")
        {
            return new DataTable(
                sortColumnIndex: 0,
                sortAscending: false,
                columns: [new DataColumn(label: new Text(title), tooltip: "Name", onSort: (_, _) => { })],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(cells: [new DataCell(new Text(dessert.Name))]);
                }).ToList());
        }

        // Check for ascending list
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));
        Finder iconFinder = Find.Descendant(
            of: Find.ByType<DataTable>(),
            matching: Find.WidgetWithIcon<Transform>(Icons.ArrowUpward));
        // The `tester.widget` ensures that there is exactly one upward arrow.
        Transform transformOfArrow = tester.Widget<Transform>(iconFinder);
        Assert.Equal(Rotation(Matrix4.RotationZ(Math.PI)), Rotation(transformOfArrow.Matrix));

        // Cause a rebuild by updating the widget
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(title: "Name2"))));
        tester.PumpAndSettle();
        // The `tester.widget` ensures that there is exactly one upward arrow.
        transformOfArrow = tester.Widget<Transform>(iconFinder);
        Assert.Equal(Rotation(Matrix4.RotationZ(Math.PI)), Rotation(transformOfArrow.Matrix));
    }

    [Fact(DisplayName = "DataTable row onSelectChanged test")]
    public void DataTableRowOnSelectChangedTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: [new DataColumn(label: new Text("Dessert"))],
            rows: [new DataRow(cells: [new DataCell(new Text("Lollipop"))])]))));
        tester.Tap(Find.Text("Lollipop"));
        tester.Pump();
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "DataTable custom row height")]
    public void DataTableCustomRowHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildCustomTable(
            int? sortColumnIndex = null,
            bool sortAscending = true,
            double? dataRowMinHeight = null,
            double? dataRowMaxHeight = null,
            double headingRowHeight = 56.0)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                onSelectAll: _ => { },
                dataRowMinHeight: dataRowMinHeight,
                dataRowMaxHeight: dataRowMaxHeight,
                headingRowHeight: headingRowHeight,
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ => { },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        // DEFAULT VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            onSelectAll: _ => { },
            columns: [
                new DataColumn(label: new Text("Name"), tooltip: "Name"),
                new DataColumn(label: new Text("Calories"), tooltip: "Calories", numeric: true, onSort: (_, _) => { })
            ],
            rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
            {
                return new DataRow(
                    key: new ValueKey<string>(dessert.Name),
                    onSelectChanged: _ => { },
                    cells: [
                        new DataCell(new Text(dessert.Name)),
                        new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { })
                    ]);
            }).ToList()))));

        // The finder matches with the Container of the cell content, as well as the
        // Container wrapping the whole table. The first one is used to test row
        // heights.
        Finder FindFirstContainerFor(string text) => Find.WidgetWithText<Container>(text).First;

        Assert.Equal(56.0, tester.GetSize(FindFirstContainerFor("Name")).Height);
        Assert.Equal(
            WidgetConstants.MinInteractiveDimension,
            tester.GetSize(FindFirstContainerFor("Frozen yogurt")).Height);

        // CUSTOM VALUES
        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: BuildCustomTable(headingRowHeight: 48.0))));
        Assert.Equal(48.0, tester.GetSize(FindFirstContainerFor("Name")).Height);

        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: BuildCustomTable(headingRowHeight: 64.0))));
        Assert.Equal(64.0, tester.GetSize(FindFirstContainerFor("Name")).Height);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(
            dataRowMinHeight: 30.0,
            dataRowMaxHeight: 30.0))));
        Assert.Equal(30.0, tester.GetSize(FindFirstContainerFor("Frozen yogurt")).Height);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(
            dataRowMinHeight: 0.0,
            dataRowMaxHeight: double.PositiveInfinity))));
        Assert.True(tester.GetSize(FindFirstContainerFor("Frozen yogurt")).Height > 0.0);
    }

    [Fact(DisplayName = "DataTable custom row height one row taller than others")]
    public void DataTableCustomRowHeightOneRowTallerThanOthers()
    {
        using FrameworkDartTester tester = CreateTester();
        string multilineText = "Line one.\nLine two.\nLine three.\nLine four.";

        Widget BuildCustomTable(double? dataRowMinHeight = null, double? dataRowMaxHeight = null)
        {
            return new DataTable(
                dataRowMinHeight: dataRowMinHeight,
                dataRowMaxHeight: dataRowMaxHeight,
                columns: [
                    new DataColumn(label: new Text("SingleRowColumn")),
                    new DataColumn(label: new Text("MultiRowColumn"))
                ],
                rows: [
                    new DataRow(cells: [
                        new DataCell(new Text("Data")),
                        new DataCell(new Column(children: [new Text(multilineText)]))
                    ])
                ]);
        }

        Finder FindFirstContainerFor(string text) => Find.WidgetWithText<Container>(text).First;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(
            dataRowMinHeight: 0.0,
            dataRowMaxHeight: double.PositiveInfinity))));

        double singleLineRowHeight = tester.GetSize(FindFirstContainerFor("Data")).Height;
        double multilineRowHeight = tester.GetSize(FindFirstContainerFor(multilineText)).Height;

        Assert.True(multilineRowHeight > singleLineRowHeight);
    }

    [Fact(DisplayName = "DataTable custom row height - separate test for deprecated dataRowHeight")]
    public void DataTableCustomRowHeightSeparateTestForDeprecatedDataRowHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildCustomTable(double dataRowHeight = 48.0)
        {
            return new DataTable(
                onSelectAll: _ => { },
                dataRowHeight: dataRowHeight,
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ => { },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        // The finder matches with the Container of the cell content, as well as the
        // Container wrapping the whole table. The first one is used to test row
        // heights.
        Finder FindFirstContainerFor(string text) => Find.WidgetWithText<Container>(text).First;

        // CUSTOM VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(dataRowHeight: 30.0))));
        Assert.Equal(30.0, tester.GetSize(FindFirstContainerFor("Frozen yogurt")).Height);
    }

    [Fact(DisplayName = "DataTable custom horizontal padding - checkbox")]
    public void DataTableCustomHorizontalPaddingCheckbox()
    {
        using FrameworkDartTester tester = CreateTester();
        double defaultHorizontalMargin = 24.0;
        double defaultColumnSpacing = 56.0;
        double customHorizontalMargin = 10.0;
        double customColumnSpacing = 15.0;
        Finder cellContent = null!;
        Finder checkbox = null!;
        Finder padding = null!;

        Widget BuildDefaultTable(int? sortColumnIndex = null, bool sortAscending = true)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                onSelectAll: _ => { },
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { }),
                    new DataColumn(label: new Text("Fat"), tooltip: "Fat", numeric: true, onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ => { },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { }),
                            new DataCell(new Text($"{dessert.Fat}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        // DEFAULT VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildDefaultTable())));

        // default checkbox padding
        checkbox = Find.ByType<Checkbox>().First;
        padding = Find.Ancestor(of: checkbox, matching: Find.ByType<Padding>());
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(checkbox).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultHorizontalMargin / 2, tester.GetRect(padding).Right - tester.GetRect(checkbox).Right);

        // default first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt");
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt"); // DataTable wraps its DataCells in an Align widget
        Assert.Equal(defaultHorizontalMargin / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default middle column padding
        padding = Find.WidgetWithText<Padding>("159");
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default last column padding
        padding = Find.WidgetWithText<Padding>($"{6.0}");
        cellContent = Find.WidgetWithText<Align>($"{6.0}");
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        Widget BuildCustomTable(
            int? sortColumnIndex = null,
            bool sortAscending = true,
            double? horizontalMargin = null,
            double? columnSpacing = null)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                onSelectAll: _ => { },
                horizontalMargin: horizontalMargin,
                columnSpacing: columnSpacing,
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { }),
                    new DataColumn(label: new Text("Fat"), tooltip: "Fat", numeric: true, onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ => { },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { }),
                            new DataCell(new Text($"{dessert.Fat}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        // CUSTOM VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(
            horizontalMargin: customHorizontalMargin,
            columnSpacing: customColumnSpacing))));

        // custom checkbox padding
        checkbox = Find.ByType<Checkbox>().First;
        padding = Find.Ancestor(of: checkbox, matching: Find.ByType<Padding>());
        Assert.Equal(customHorizontalMargin, tester.GetRect(checkbox).Left - tester.GetRect(padding).Left);
        Assert.Equal(customHorizontalMargin / 2, tester.GetRect(padding).Right - tester.GetRect(checkbox).Right);

        // custom first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt").First;
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt"); // DataTable wraps its DataCells in an Align widget
        Assert.Equal(customHorizontalMargin / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom middle column padding
        padding = Find.WidgetWithText<Padding>("159");
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom last column padding
        padding = Find.WidgetWithText<Padding>($"{6.0}");
        cellContent = Find.WidgetWithText<Align>($"{6.0}");
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);
    }

    [Fact(DisplayName = "DataTable custom horizontal padding - no checkbox")]
    public void DataTableCustomHorizontalPaddingNoCheckbox()
    {
        using FrameworkDartTester tester = CreateTester();
        double defaultHorizontalMargin = 24.0;
        double defaultColumnSpacing = 56.0;
        double customHorizontalMargin = 10.0;
        double customColumnSpacing = 15.0;
        Finder cellContent = null!;
        Finder padding = null!;

        Widget BuildDefaultTable(int? sortColumnIndex = null, bool sortAscending = true)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { }),
                    new DataColumn(label: new Text("Fat"), tooltip: "Fat", numeric: true, onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { }),
                            new DataCell(new Text($"{dessert.Fat}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        // DEFAULT VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildDefaultTable())));

        // default first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt");
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt"); // DataTable wraps its DataCells in an Align widget
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default middle column padding
        padding = Find.WidgetWithText<Padding>("159");
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default last column padding
        padding = Find.WidgetWithText<Padding>($"{6.0}");
        cellContent = Find.WidgetWithText<Align>($"{6.0}");
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        Widget BuildCustomTable(
            int? sortColumnIndex = null,
            bool sortAscending = true,
            double? horizontalMargin = null,
            double? columnSpacing = null)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                horizontalMargin: horizontalMargin,
                columnSpacing: columnSpacing,
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { }),
                    new DataColumn(label: new Text("Fat"), tooltip: "Fat", numeric: true, onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { }),
                            new DataCell(new Text($"{dessert.Fat}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        // CUSTOM VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(
            horizontalMargin: customHorizontalMargin,
            columnSpacing: customColumnSpacing))));

        // custom first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt");
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt"); // DataTable wraps its DataCells in an Align widget
        Assert.Equal(customHorizontalMargin, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom middle column padding
        padding = Find.WidgetWithText<Padding>("159");
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom last column padding
        padding = Find.WidgetWithText<Padding>($"{6.0}");
        cellContent = Find.WidgetWithText<Align>($"{6.0}");
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);
    }

    [Fact(DisplayName = "DataTable set border width test")]
    public void DataTableSetBorderWidthTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DataColumn> columns = [
            new DataColumn(label: new Text("column1")),
            new DataColumn(label: new Text("column2"))
        ];

        List<DataCell> cells = [new DataCell(new Text("cell1")), new DataCell(new Text("cell2"))];

        List<DataRow> rows = [new DataRow(cells: cells), new DataRow(cells: cells)];

        // no thickness provided - border should be default: i.e "1.0" as it
        // set in DataTable constructor
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: columns,
            rows: rows))));

        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableRow tableRow = table.Children.Last();
        var boxDecoration = ((BoxDecoration)tableRow.Decoration!);
        Assert.Equal(1.0, boxDecoration.Border!.Top.Width);

        double thickness = 4.2;
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            dividerThickness: thickness,
            columns: columns,
            rows: rows))));
        table = tester.Widget<Table>(Find.ByType<Table>());
        tableRow = table.Children.Last();
        boxDecoration = ((BoxDecoration)tableRow.Decoration!);
        Assert.Equal(thickness, boxDecoration.Border!.Top.Width);
    }

    [Fact(DisplayName = "DataTable set show bottom border")]
    public void DataTableSetShowBottomBorder()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DataColumn> columns = [
            new DataColumn(label: new Text("column1")),
            new DataColumn(label: new Text("column2"))
        ];

        List<DataCell> cells = [new DataCell(new Text("cell1")), new DataCell(new Text("cell2"))];

        List<DataRow> rows = [new DataRow(cells: cells), new DataRow(cells: cells)];

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            showBottomBorder: true,
            columns: columns,
            rows: rows))));

        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableRow tableRow = table.Children.Last();
        var boxDecoration = ((BoxDecoration)tableRow.Decoration!);
        Assert.Equal(1.0, boxDecoration.Border!.Bottom.Width);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: columns,
            rows: rows))));
        table = tester.Widget<Table>(Find.ByType<Table>());
        tableRow = table.Children.Last();
        boxDecoration = ((BoxDecoration)tableRow.Decoration!);
        Assert.Equal(0.0, boxDecoration.Border!.Bottom.Width);
    }

    [Fact(DisplayName = "DataTable column heading cell - with and without sorting")]
    public void DataTableColumnHeadingCellWithAndWithoutSorting()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildTable(int? sortColumnIndex = null, bool sortEnabled = true)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                columns: [
                    new DataColumn(
                        label: new Expanded(child: new Center(child: new Text("Name"))),
                        tooltip: "Name",
                        onSort: sortEnabled ? (_, _) => { } : null)
                ],
                rows: [new DataRow(cells: [new DataCell(new Text("A long desert name"))])]);
        }

        // Start with without sorting
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(sortEnabled: false))));

        {
            Finder nameText = Find.Text("Name");
            Finds.OneWidget(nameText);
            Finder nameCell = Find.Ancestor(of: Find.Text("Name"), matching: Find.ByType<Container>()).First;
            Assert.Equal(tester.GetCenter(nameCell), tester.GetCenter(nameText));
            Finds.Nothing(Find.Descendant(of: nameCell, matching: Find.ByType<Icon>()));
        }

        // Turn on sorting
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));

        {
            Finder nameText = Find.Text("Name");
            Finds.OneWidget(nameText);
            Finder nameCell = Find.Ancestor(of: Find.Text("Name"), matching: Find.ByType<Container>()).First;
            Finds.OneWidget(Find.Descendant(of: nameCell, matching: Find.ByType<Icon>()));
        }

        // Turn off sorting again
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable(sortEnabled: false))));

        {
            Finder nameText = Find.Text("Name");
            Finds.OneWidget(nameText);
            Finder nameCell = Find.Ancestor(of: Find.Text("Name"), matching: Find.ByType<Container>()).First;
            Assert.Equal(tester.GetCenter(nameCell), tester.GetCenter(nameText));
            Finds.Nothing(Find.Descendant(of: nameCell, matching: Find.ByType<Icon>()));
        }
    }

    [Fact(DisplayName = "DataTable correctly renders with a mouse")]
    public void DataTableCorrectlyRendersWithAMouse()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for a bug described in
        // https://github.com/flutter/flutter/pull/43735#issuecomment-589459947
        // Filed at https://github.com/flutter/flutter/issues/51152
        Widget BuildTable(int? sortColumnIndex = null)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                columns: [
                    new DataColumn(
                        label: new Expanded(child: new Center(child: new Text("column1"))),
                        tooltip: "Column1"),
                    new DataColumn(
                        label: new Expanded(child: new Center(child: new Text("column2"))),
                        tooltip: "Column2",
                        onSort: (_, _) => { })
                ],
                rows: [new DataRow(cells: [new DataCell(new Text("Content1")), new DataCell(new Text("Content2"))])]);
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildTable())));

        Assert.True(tester.RenderObject<RenderObject>(Find.Text("column1")).Attached);
        Assert.True(tester.RenderObject<RenderObject>(Find.Text("column2")).Attached);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);

        tester.PumpAndSettle();
        Assert.True(tester.RenderObject<RenderObject>(Find.Text("column1")).Attached);
        Assert.True(tester.RenderObject<RenderObject>(Find.Text("column2")).Attached);

        // Wait for the tooltip timer to expire to prevent it scheduling a new frame
        // after the view is destroyed, which causes exceptions.
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
    }

    [Fact(DisplayName = "DataRow renders default selected row colors")]
    public void DataRowRendersDefaultSelectedRowColors()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeData = new ThemeData();
        Widget BuildTable(bool selected = false)
        {
            return new MaterialApp(
                theme: themeData,
                home: new Material.Material(child: new DataTable(
                    columns: [new DataColumn(label: new Text("Column1"))],
                    rows: [
                        new DataRow(
                            onSelectChanged: _ => { },
                            selected: selected,
                            cells: [new DataCell(new Text("Content1"))])
                    ])));
        }

        BoxDecoration LastTableRowBoxDecoration()
        {
            Table table = tester.Widget<Table>(Find.ByType<Table>());
            TableRow tableRow = table.Children.Last();
            return ((BoxDecoration)tableRow.Decoration!);
        }

        tester.PumpWidget(BuildTable());
        Assert.Null(LastTableRowBoxDecoration().Color);

        tester.PumpWidget(BuildTable(selected: true));
        Assert.Equal(themeData.ColorScheme.Primary.WithOpacity(0.08), LastTableRowBoxDecoration().Color);
    }

    [Fact(DisplayName = "DataRow renders checkbox with colors from CheckboxTheme")]
    public void DataRowRendersCheckboxWithColorsFromCheckboxTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var fillColor = new Color(0xFF00FF00);
        var checkColor = new Color(0xFF0000FF);

        var themeData = new ThemeData(checkboxTheme: new CheckboxThemeData(
            FillColor: new WidgetStatePropertyAll<Color?>(fillColor),
            CheckColor: new WidgetStatePropertyAll<Color?>(checkColor)));
        Widget BuildTable()
        {
            return new MaterialApp(
                theme: themeData,
                home: new Material.Material(child: new DataTable(
                    columns: [new DataColumn(label: new Text("Column1"))],
                    rows: [
                        new DataRow(
                            selected: true,
                            onSelectChanged: _ => { },
                            cells: [new DataCell(new Text("Content1"))])
                    ])));
        }

        tester.PumpWidget(BuildTable());

        PaintAssert.Paints(
            (RenderObject)Material.Material.Of(tester.Element(Find.ByType<Checkbox>().Last)),
            PaintPattern.Paints
                .RRect(color: fillColor)
                .Path(color: checkColor));
    }

    [Fact(DisplayName = "DataRow renders custom colors when selected")]
    public void DataRowRendersCustomColorsWhenSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        Color selectedColor = MaterialColors.Green;
        Color defaultColor = MaterialColors.Red;

        Widget BuildTable(bool selected = false)
        {
            return new Material.Material(child: new DataTable(
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [
                    new DataRow(
                        selected: selected,
                        color: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Selected))
                            {
                                return selectedColor;
                            }
                            return defaultColor;
                        }),
                        cells: [new DataCell(new Text("Content1"))])
                ]));
        }

        BoxDecoration LastTableRowBoxDecoration()
        {
            Table table = tester.Widget<Table>(Find.ByType<Table>());
            TableRow tableRow = table.Children.Last();
            return ((BoxDecoration)tableRow.Decoration!);
        }

        tester.PumpWidget(new MaterialApp(home: BuildTable()));
        Assert.Equal(defaultColor, LastTableRowBoxDecoration().Color);

        tester.PumpWidget(new MaterialApp(home: BuildTable(selected: true)));
        Assert.Equal(selectedColor, LastTableRowBoxDecoration().Color);
    }

    [Fact(DisplayName = "DataRow renders custom colors when disabled")]
    public void DataRowRendersCustomColorsWhenDisabled()
    {
        using FrameworkDartTester tester = CreateTester();
        Color disabledColor = MaterialColors.Grey;
        Color defaultColor = MaterialColors.Red;

        Widget BuildTable(bool disabled = false)
        {
            return new Material.Material(child: new DataTable(
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [
                    new DataRow(cells: [new DataCell(new Text("Content1"))], onSelectChanged: _ => { }),
                    new DataRow(
                        color: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Disabled))
                            {
                                return disabledColor;
                            }
                            return defaultColor;
                        }),
                        cells: [new DataCell(new Text("Content2"))],
                        onSelectChanged: disabled ? null : _ => { })
                ]));
        }

        BoxDecoration LastTableRowBoxDecoration()
        {
            Table table = tester.Widget<Table>(Find.ByType<Table>());
            TableRow tableRow = table.Children.Last();
            return ((BoxDecoration)tableRow.Decoration!);
        }

        tester.PumpWidget(new MaterialApp(home: BuildTable()));
        Assert.Equal(defaultColor, LastTableRowBoxDecoration().Color);

        tester.PumpWidget(new MaterialApp(home: BuildTable(disabled: true)));
        Assert.Equal(disabledColor, LastTableRowBoxDecoration().Color);
    }

    [Fact(DisplayName = "Material2 - DataRow renders custom colors when pressed")]
    public void Material2DataRowRendersCustomColorsWhenPressed()
    {
        using FrameworkDartTester tester = CreateTester();
        var pressedColor = new Color(0xff4caf50);
        Widget BuildTable()
        {
            return new DataTable(
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [
                    new DataRow(
                        color: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Pressed))
                            {
                                return pressedColor;
                            }
                            return MaterialColors.Transparent;
                        }),
                        onSelectChanged: _ => { },
                        cells: [new DataCell(new Text("Content1"))])
                ]);
        }

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: BuildTable())));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("Content1")), PointerDeviceKind.Touch);
        tester.Pump(Ms(200)); // splash is well underway
        var box = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        PaintAssert.Paints(box, PaintPattern.Paints.Circle(x: 68.0, y: 24.0, color: pressedColor));
        gesture.Up();
    }

    // skip: kIsWeb
    [Fact(DisplayName = "Material3 - DataRow renders custom colors when pressed")]
    public void Material3DataRowRendersCustomColorsWhenPressed()
    {
        using FrameworkDartTester tester = CreateTester();
        var pressedColor = new Color(0xff4caf50);
        Widget BuildTable()
        {
            return new DataTable(
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [
                    new DataRow(
                        color: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Pressed))
                            {
                                return pressedColor;
                            }
                            return MaterialColors.Transparent;
                        }),
                        onSelectChanged: _ => { },
                        cells: [new DataCell(new Text("Content1"))])
                ]);
        }

        tester.PumpWidget(new MaterialApp(theme: new ThemeData(), home: new Material.Material(child: BuildTable())));

        TestGesture gesture = tester.StartGesture(tester.GetCenter(Find.Text("Content1")), PointerDeviceKind.Touch);
        tester.Pump(Ms(200)); // splash is well underway
        var box = (RenderBox)Material.Material.Of(tester.Element(Find.ByType<InkWell>()));
        // Material 3 uses the InkSparkle which uses a shader, so we can't capture
        // the effect with paint methods.
        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .Rect()
                .Rect(rect: Rect.FromLTRB(0.0, 56.0, 800.0, 104.0), color: pressedColor.WithOpacity(0.0)));
        gesture.Up();
    }

    [Fact(DisplayName = "DataTable can render inside an AlertDialog")]
    public void DataTableCanRenderInsideAnAlertDialog()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new AlertDialog(
            content: new DataTable(
                columns: [new DataColumn(label: new Text("Col1"))],
                rows: [new DataRow(cells: [new DataCell(new Text("1"))])]),
            scrollable: true))));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "DataTable renders with border and background decoration")]
    public void DataTableRendersWithBorderAndBackgroundDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        double width = 800;
        double height = 600;
        double borderHorizontal = 5.0;
        double borderVertical = 10.0;
        var borderColor = new Color(0xff2196f3);
        var backgroundColor = new Color(0xfff5f5f5);

        tester.PumpWidget(new MaterialApp(home: new DataTable(
            decoration: new BoxDecoration(
                Color: backgroundColor,
                Border: Border.Symmetric(
                    vertical: new BorderSide(width: borderVertical, color: borderColor),
                    horizontal: new BorderSide(width: borderHorizontal, color: borderColor))),
            columns: [new DataColumn(label: new Text("Col1"))],
            rows: [new DataRow(cells: [new DataCell(new Text("1"))])])));

        PaintAssert.Paints(
            Find.Ancestor(of: Find.ByType<Table>(), matching: Find.ByType<Container>()),
            PaintPattern.Paints
                .Rect(
                    rect: Rect.FromLTRB(
                        borderVertical / 2,
                        borderHorizontal / 2,
                        width - borderVertical / 2,
                        height - borderHorizontal / 2),
                    color: backgroundColor));
        PaintAssert.Paints(
            Find.Ancestor(of: Find.ByType<Table>(), matching: Find.ByType<Container>()),
            PaintPattern.Paints
                .Path(color: borderColor));
        Assert.Equal(new Offset(borderVertical, borderHorizontal), tester.GetTopLeft(Find.ByType<Table>()));
        Assert.Equal(
            new Offset(width - borderVertical, height - borderHorizontal),
            tester.GetBottomRight(Find.ByType<Table>()));
    }

    [Fact(DisplayName = "checkboxHorizontalMargin properly applied")]
    public void CheckboxHorizontalMarginProperlyApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        double customCheckboxHorizontalMargin = 15.0;
        double customHorizontalMargin = 10.0;
        Finder cellContent = null!;
        Finder checkbox = null!;
        Finder padding = null!;

        Widget BuildCustomTable(
            int? sortColumnIndex = null,
            bool sortAscending = true,
            double? horizontalMargin = null,
            double? checkboxHorizontalMargin = null)
        {
            return new DataTable(
                sortColumnIndex: sortColumnIndex,
                sortAscending: sortAscending,
                onSelectAll: _ => { },
                horizontalMargin: horizontalMargin,
                checkboxHorizontalMargin: checkboxHorizontalMargin,
                columns: [
                    new DataColumn(label: new Text("Name"), tooltip: "Name"),
                    new DataColumn(
                        label: new Text("Calories"),
                        tooltip: "Calories",
                        numeric: true,
                        onSort: (_, _) => { }),
                    new DataColumn(label: new Text("Fat"), tooltip: "Fat", numeric: true, onSort: (_, _) => { })
                ],
                rows: DataTableTestUtils.Desserts.Select<Dessert, DataRow>(dessert =>
                {
                    return new DataRow(
                        key: new ValueKey<string>(dessert.Name),
                        onSelectChanged: _ => { },
                        cells: [
                            new DataCell(new Text(dessert.Name)),
                            new DataCell(new Text($"{dessert.Calories}"), showEditIcon: true, onTap: () => { }),
                            new DataCell(new Text($"{dessert.Fat}"), showEditIcon: true, onTap: () => { })
                        ]);
                }).ToList());
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomTable(
            checkboxHorizontalMargin: customCheckboxHorizontalMargin,
            horizontalMargin: customHorizontalMargin))));

        // Custom checkbox padding.
        checkbox = Find.ByType<Checkbox>().First;
        padding = Find.Ancestor(of: checkbox, matching: Find.ByType<Padding>());
        Assert.Equal(customCheckboxHorizontalMargin, tester.GetRect(checkbox).Left - tester.GetRect(padding).Left);
        Assert.Equal(customCheckboxHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(checkbox).Right);

        // First column padding.
        padding = Find.WidgetWithText<Padding>("Frozen yogurt").First;
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt"); // DataTable wraps its DataCells in an Align widget.
        Assert.Equal(customHorizontalMargin, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
    }

    [Fact(DisplayName = "DataRow is disabled when onSelectChanged is not set")]
    public void DataRowIsDisabledWhenOnSelectChangedIsNotSet()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: [new DataColumn(label: new Text("Col1")), new DataColumn(label: new Text("Col2"))],
            rows: [
                new DataRow(
                    cells: [new DataCell(new Text("Hello")), new DataCell(new Text("world"))],
                    onSelectChanged: _ => { }),
                new DataRow(cells: [new DataCell(new Text("Bug")), new DataCell(new Text("report"))]),
                new DataRow(cells: [new DataCell(new Text("GitHub")), new DataCell(new Text("issue"))])
            ]))));

        Finds.OneWidget(Find.WidgetWithText<TableRowInkWell>("Hello"));
        Finds.Nothing(Find.WidgetWithText<TableRowInkWell>("Bug"));
        Finds.Nothing(Find.WidgetWithText<TableRowInkWell>("GitHub"));
    }

    [Fact(DisplayName = "DataTable set interior border test")]
    public void DataTableSetInteriorBorderTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DataColumn> columns = [
            new DataColumn(label: new Text("column1")),
            new DataColumn(label: new Text("column2"))
        ];

        List<DataCell> cells = [new DataCell(new Text("cell1")), new DataCell(new Text("cell2"))];

        List<DataRow> rows = [new DataRow(cells: cells), new DataRow(cells: cells)];

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            border: TableBorder.All(width: 2, color: MaterialColors.Red),
            columns: columns,
            rows: rows))));

        Finder finder = Find.ByType<DataTable>();
        Assert.Equal(new Size(800, 600), tester.GetSize(finder));

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            border: TableBorder.All(color: MaterialColors.Red),
            columns: columns,
            rows: rows))));

        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableBorder? tableBorder = table.Border;
        Assert.Equal(MaterialColors.Red, tableBorder!.Top.Color);
        Assert.Equal(1.0, tableBorder.Bottom.Width);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DataTable(
            columns: columns,
            rows: rows))));

        table = tester.Widget<Table>(Find.ByType<Table>());
        tableBorder = table.Border;
        Assert.Null(tableBorder?.Bottom.Width);
        Assert.Null(tableBorder?.Top.Color);
    }

    // Regression test for https://github.com/flutter/flutter/issues/100952
    [Fact(DisplayName = "Do not crashes when paint borders in a narrow space")]
    public void DoNotCrashesWhenPaintBordersInANarrowSpace()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DataColumn> columns = [
            new DataColumn(label: new Text("column1")),
            new DataColumn(label: new Text("column2"))
        ];

        List<DataCell> cells = [new DataCell(new Text("cell1")), new DataCell(new Text("cell2"))];

        List<DataRow> rows = [new DataRow(cells: cells), new DataRow(cells: cells)];

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(child: new SizedBox(
            width: 117.0,
            child: new DataTable(
                border: TableBorder.All(width: 2, color: MaterialColors.Red),
                columns: columns,
                rows: rows))))));
    }

    [Fact(DisplayName = "DataTable clip behavior")]
    public void DataTableClipBehavior()
    {
        using FrameworkDartTester tester = CreateTester();
        Color selectedColor = MaterialColors.Green;
        Color defaultColor = MaterialColors.Red;
        var borderRadius = BorderRadius.All(Radius.Circular(30));

        Widget BuildTable(Clip clipBehavior, bool selected = false)
        {
            return new Material.Material(child: new DataTable(
                clipBehavior: clipBehavior,
                border: TableBorder.All(borderRadius: borderRadius),
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [
                    new DataRow(
                        selected: selected,
                        color: WidgetStateProperty<Color?>.ResolveWith(states =>
                        {
                            if (states.Contains(WidgetState.Selected))
                            {
                                return selectedColor;
                            }
                            return defaultColor;
                        }),
                        cells: [new DataCell(new Text("Content1"))])
                ]));
        }

        // Test default clip behavior.
        tester.PumpWidget(new MaterialApp(home: BuildTable(clipBehavior: Clip.None)));

        Material.Material material = tester.Widget<Material.Material>(Find.ByType<Material.Material>().Last);
        Assert.Equal(Clip.None, material.ClipBehavior);
        Assert.Equal(borderRadius, material.BorderRadius);

        tester.PumpWidget(new MaterialApp(home: BuildTable(clipBehavior: Clip.HardEdge)));

        material = tester.Widget<Material.Material>(Find.ByType<Material.Material>().Last);
        Assert.Equal(Clip.HardEdge, material.ClipBehavior);
        Assert.Equal(borderRadius, material.BorderRadius);
    }

    [DebugOnlyFact(DisplayName = "DataTable dataRowMinHeight smaller or equal dataRowMaxHeight validation")]
    public void DataTableDataRowMinHeightSmallerOrEqualDataRowMaxHeightValidation()
    {
        using FrameworkDartTester tester = CreateTester();
        DataTable CreateDataTable() =>
            new DataTable(
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [],
                dataRowMinHeight: 2.0,
                dataRowMaxHeight: 1.0);

        Assert.ThrowsAny<AssertionError>(() => CreateDataTable());
    }

    [DebugOnlyFact(DisplayName =
        "DataTable dataRowHeight is not used together with dataRowMinHeight or dataRowMaxHeight")]
    public void DataTableDataRowHeightIsNotUsedTogetherWithDataRowMinHeightOrDataRowMaxHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        DataTable CreateDataTable(
            double? dataRowHeight = null,
            double? dataRowMinHeight = null,
            double? dataRowMaxHeight = null) =>
            new DataTable(
                columns: [new DataColumn(label: new Text("Column1"))],
                rows: [],
                dataRowHeight: dataRowHeight,
                dataRowMinHeight: dataRowMinHeight,
                dataRowMaxHeight: dataRowMaxHeight);

        Assert.ThrowsAny<AssertionError>(() => CreateDataTable(
            dataRowHeight: 1.0,
            dataRowMinHeight: 2.0,
            dataRowMaxHeight: 2.0));

        Assert.ThrowsAny<AssertionError>(() => CreateDataTable(
            dataRowHeight: 1.0,
            dataRowMaxHeight: 2.0));

        Assert.ThrowsAny<AssertionError>(() => CreateDataTable(
            dataRowHeight: 1.0,
            dataRowMinHeight: 2.0));
    }

    [Fact(DisplayName = "can handle secondary taps")]
    public void CanHandleSecondaryTaps()
    {
        using FrameworkDartTester tester = CreateTester();
        bool secondaryTapped = false;
        bool secondaryTappedDown = false;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Table(children: [
            new TableRow(children: [
                new TableRowInkWell(
                    onSecondaryTap: () =>
                    {
                        secondaryTapped = true;
                    },
                    onSecondaryTapDown: _ =>
                    {
                        secondaryTappedDown = true;
                    },
                    child: new SizedBox(width: 100.0, height: 100.0))
            ])
        ]))));

        Assert.False(secondaryTapped);
        Assert.False(secondaryTappedDown);

        Finds.OneWidget(Find.ByType<TableRowInkWell>());
        tester.Tap(Find.ByType<TableRowInkWell>(), buttons: PointerButtons.Secondary);
        tester.PumpAndSettle();

        Assert.True(secondaryTapped);
        Assert.True(secondaryTappedDown);
    }

    [Fact(DisplayName = "TableRowInkWell renders at zero area")]
    public void TableRowInkWellRendersAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: SizedBox
            .Shrink(child: new Table(children: [
            new TableRow(children: [new TableRowInkWell(child: new Text("X"))])
        ])))));
    }

    [DebugOnlyFact(DisplayName = "Heading cell cursor resolves WidgetStateMouseCursor correctly")]
    public void HeadingCellCursorResolvesWidgetStateMouseCursorCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DataTable(
            sortColumnIndex: 0,
            columns: [
                new DataColumn(
                    mouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Disabled))
                        {
                            return SystemMouseCursors.Forbidden;
                        }
                        return SystemMouseCursors.Copy;
                    }),
                    onSort: (_, _) => { },
                    label: new Text("A")),
                new DataColumn(
                    mouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Disabled))
                        {
                            return SystemMouseCursors.Forbidden;
                        }
                        return SystemMouseCursors.Copy;
                    }),
                    label: new Text("B"))
            ],
            rows: [
                new DataRow(cells: [new DataCell(new Text("Data 1")), new DataCell(new Text("Data 2"))]),
                new DataRow(cells: [new DataCell(new Text("Data 3")), new DataCell(new Text("Data 4"))])
            ]))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("A")));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Copy,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(tester.GetCenter(Find.Text("B")));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Forbidden,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [DebugOnlyFact(DisplayName = "DataRow cursor resolves WidgetStateMouseCursor correctly")]
    public void DataRowCursorResolvesWidgetStateMouseCursorCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DataTable(
            sortColumnIndex: 0,
            columns: [
                new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                new DataColumn(label: new Text("B"))
            ],
            rows: [
                new DataRow(
                    mouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return SystemMouseCursors.Copy;
                        }
                        return SystemMouseCursors.Forbidden;
                    }),
                    onSelectChanged: _ => { },
                    cells: [new DataCell(new Text("Data 1")), new DataCell(new Text("Data 2"))]),
                new DataRow(
                    selected: true,
                    onSelectChanged: _ => { },
                    mouseCursor: WidgetStateProperty<MouseCursor?>.ResolveWith(states =>
                    {
                        if (states.Contains(WidgetState.Selected))
                        {
                            return SystemMouseCursors.Copy;
                        }
                        return SystemMouseCursors.Forbidden;
                    }),
                    cells: [new DataCell(new Text("Data 3")), new DataCell(new Text("Data 4"))])
            ]))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("Data 1")));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Forbidden,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(tester.GetCenter(Find.Text("Data 3")));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Copy,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [DebugOnlyFact(DisplayName = "DataRow cursor doesn't update checkbox cursor")]
    public void DataRowCursorDoesnTUpdateCheckboxCursor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DataTable(
            sortColumnIndex: 0,
            columns: [
                new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                new DataColumn(label: new Text("B"))
            ],
            rows: [
                new DataRow(
                    onSelectChanged: _ => { },
                    mouseCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.Copy),
                    cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))])
            ]))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<Checkbox>().Last));
        tester.Pump();

        // Test that the checkbox cursor is not changed.
        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(tester.GetCenter(Find.Text("Data")));
        tester.Pump();

        // Test that cursor is updated for the row.
        Assert.Equal(
            SystemMouseCursors.Copy,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/114470.
    [Fact(DisplayName = "DataTable text styles are merged with default text style")]
    public void DataTableTextStylesAreMergedWithDefaultTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        DefaultTextStyle defaultTextStyle = null!;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context =>
        {
            defaultTextStyle = DefaultTextStyle.Of(context);
            return new DataTable(
                headingTextStyle: new TextStyle(),
                dataTextStyle: new TextStyle(),
                columns: [new DataColumn(label: new Text("Header 1")), new DataColumn(label: new Text("Header 2"))],
                rows: [new DataRow(cells: [new DataCell(new Text("Data 1")), new DataCell(new Text("Data 2"))])]);
        }))));

        TextStyle? headingTextStyle = GetTextRenderObject(tester, "Header 1").Text.Style;
        Assert.Equal(defaultTextStyle.Style, headingTextStyle);

        TextStyle? dataTextStyle = GetTextRenderObject(tester, "Data 1").Text.Style;
        Assert.Equal(defaultTextStyle.Style, dataTextStyle);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/143340.
    [Fact(DisplayName = "DataColumn label can be centered")]
    public void DataColumnLabelCanBeCentered()
    {
        using FrameworkDartTester tester = CreateTester();
        double horizontalMargin = 24.0;

        Widget BuildTable(MainAxisAlignment? headingRowAlignment = null, bool sortEnabled = false)
        {
            return new MaterialApp(home: new Material.Material(child: new DataTable(
                columns: [
                    new DataColumn(
                        headingRowAlignment: headingRowAlignment,
                        onSort: sortEnabled ? (_, _) => { } : null,
                        label: new Text("Header"))
                ],
                rows: [new DataRow(cells: [new DataCell(new Text("Data"))])])));
        }

        // Test mainAxisAlignment without sort arrow.
        tester.PumpWidget(BuildTable());

        Offset headerTopLeft = tester.GetTopLeft(Find.Text("Header"));
        Assert.Equal(horizontalMargin, headerTopLeft.Dx);

        // Test mainAxisAlignment.center without sort arrow.
        tester.PumpWidget(BuildTable(headingRowAlignment: MainAxisAlignment.Center));

        Offset headerCenter = tester.GetCenter(Find.Text("Header"));
        Assert.Equal(400.0, headerCenter.Dx);

        // Test mainAxisAlignment with sort arrow.
        tester.PumpWidget(BuildTable(sortEnabled: true));

        headerTopLeft = tester.GetTopLeft(Find.Text("Header"));
        Assert.Equal(horizontalMargin, headerTopLeft.Dx);

        // Test mainAxisAlignment.center with sort arrow.
        tester.PumpWidget(BuildTable(headingRowAlignment: MainAxisAlignment.Center, sortEnabled: true));

        headerCenter = tester.GetCenter(Find.Text("Header"));
        Assert.Equal(400.0, headerCenter.Dx);
    }

    [Fact(DisplayName = "DataTable with custom column widths - checkbox")]
    public void DataTableWithCustomColumnWidthsCheckbox()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SizedBox(
            width: 500,
            child: new DataTable(
                columns: [
                    new DataColumn(
                        label: new Text("Flex Numeric"),
                        columnWidth: new FlexColumnWidth(),
                        numeric: true),
                    new DataColumn(label: new Text("Numeric"), numeric: true),
                    new DataColumn(label: new Text("Text"))
                ],
                rows: [
                    new DataRow(
                        onSelectChanged: _ => { },
                        cells: [
                            new DataCell(new Text("1")),
                            new DataCell(new Text("1")),
                            new DataCell(new Text("D"))
                        ])
                ])))));

        Table table = tester.Widget<Table>(Find.ByType<Table>());
        Assert.IsAssignableFrom<FixedColumnWidth>(table.ColumnWidths![0]); // Checkbox column
        Assert.Equal(new FlexColumnWidth(), table.ColumnWidths![1]);
        Assert.Equal(new IntrinsicColumnWidth(), table.ColumnWidths![2]);
        Assert.Equal(new IntrinsicColumnWidth(flex: 1), table.ColumnWidths![3]);
    }

    [Fact(DisplayName = "DataTable with custom column widths - no checkbox")]
    public void DataTableWithCustomColumnWidthsNoCheckbox()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new SizedBox(
            width: 500,
            child: new DataTable(
                columns: [
                    new DataColumn(
                        label: new Text("Flex Numeric"),
                        columnWidth: new FlexColumnWidth(),
                        numeric: true),
                    new DataColumn(label: new Text("Numeric"), numeric: true),
                    new DataColumn(label: new Text("Text"))
                ],
                rows: [
                    new DataRow(cells: [
                        new DataCell(new Text("1")),
                        new DataCell(new Text("1")),
                        new DataCell(new Text("D"))
                    ])
                ])))));

        Table table = tester.Widget<Table>(Find.ByType<Table>());
        Assert.Equal(new FlexColumnWidth(), table.ColumnWidths![0]);
        Assert.Equal(new IntrinsicColumnWidth(), table.ColumnWidths![1]);
        Assert.Equal(new IntrinsicColumnWidth(flex: 1), table.ColumnWidths![2]);
    }

    [Fact(DisplayName = "DataTable has correct roles in semantics")]
    public void DataTableHasCorrectRolesInSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DataTable(
            columns: [new DataColumn(label: new Text("Column 1")), new DataColumn(label: new Text("Column 2"))],
            rows: [
                new DataRow(cells: [new DataCell(new Text("Data Cell 1")), new DataCell(new Text("Data Cell 2"))])
            ]))));

        var expectedSemantics = TestSemantics.Root(children: [
            new TestSemantics(
                textDirection: TextDirection.Ltr,
                children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            flags: SemanticsFlags.ScopesRoute,
                            children: [
                                new TestSemantics(
                                    role: SemanticsRole.Table,
                                    children: [
                                        new TestSemantics(
                                            role: SemanticsRole.Row,
                                            children: [
                                                new TestSemantics(
                                                    label: "Column 1",
                                                    textDirection: TextDirection.Ltr,
                                                    role: SemanticsRole.ColumnHeader),
                                                new TestSemantics(
                                                    label: "Column 2",
                                                    textDirection: TextDirection.Ltr,
                                                    role: SemanticsRole.ColumnHeader)
                                            ]),
                                        new TestSemantics(
                                            role: SemanticsRole.Row,
                                            children: [
                                                new TestSemantics(
                                                    label: "Data Cell 1",
                                                    textDirection: TextDirection.Ltr,
                                                    role: SemanticsRole.Cell),
                                                new TestSemantics(
                                                    label: "Data Cell 2",
                                                    textDirection: TextDirection.Ltr,
                                                    role: SemanticsRole.Cell)
                                            ])
                                    ])
                            ])
                    ])
                ])
        ]);

        semantics.ExpectHasSemantics(expectedSemantics, ignoreTransform: true, ignoreId: true, ignoreRect: true);

        semantics.Dispose();
    }

    [Fact(DisplayName = "Semantic nodes do not throw an error after clearSemantics")]
    public void SemanticNodesDoNotThrowAnErrorAfterClearSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DataTable(
            columns: [new DataColumn(label: new Text("Column 1")), new DataColumn(label: new Text("Column 2"))],
            rows: [
                new DataRow(cells: [new DataCell(new Text("Data Cell 1")), new DataCell(new Text("Data Cell 2"))])
            ]))));

        // Dispose the semantics to trigger clearSemantics.
        semantics.Dispose();
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());

        // Initialize the semantics again.
        semantics = new SemanticsTester(tester);
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());

        semantics.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/171264
    [Fact(DisplayName = "DataTable cell has correct semantics rect ")]
    public void DataTableCellHasCorrectSemanticsRect()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DataTable(
            dataRowMaxHeight: double.PositiveInfinity,
            dataRowMinHeight: 70,
            columns: [
                new DataColumn(label: new SizedBox(width: 250, child: new Text("Column 1"))),
                new DataColumn(label: new SizedBox(width: 250, child: new Text("Column 2")))
            ],
            rows: [
                new DataRow(cells: [new DataCell(new Text("Data Cell 1")), new DataCell(new Text("Data Cell 2"))])
            ]))));

        SemanticsNode cell1Node = Assert.Single(semantics.NodesWith(label: "Data Cell 1"));

        // The semantics node of cell 1 should not have a transform
        Assert.Null(cell1Node.Transform);
        Assert.Equal(Rect.FromLTRB(0.0, 0.0, 302.0, 70.0), cell1Node.Rect);

        semantics.Dispose();
    }

    [Fact(DisplayName = "DataTable, DataColumn, DataRow, and DataCell render at zero area")]
    public void DataTableDataColumnDataRowAndDataCellRenderAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: SizedBox.Shrink(child: new DataTable(
            columns: [new DataColumn(label: new Text("X"))],
            rows: [new DataRow(cells: [new DataCell(new Text("X"))])]))));
    }

    private static readonly Color RowHighlightColor = new(0xE6FF0000);

    private static Widget BuildSelectableTable(ThemeData theme) => new MaterialApp(
        theme: theme,
        home: new Material.Material(child: new DataTable(
            columns: [new DataColumn(label: new Text("Name")), new DataColumn(label: new Text("Role"))],
            rows: [
                new DataRow(
                    onSelectChanged: _ => { },
                    cells: [new DataCell(new Text("Sarah")), new DataCell(new Text("Student"))])
            ])));

    private static RenderObject InkFeaturesOf(FrameworkDartTester tester, Finder finder) =>
        (RenderObject)Material.Material.Of(tester.Element(finder));

    /// <summary>One highlight over the whole row, at full strength.</summary>
    private static void ExpectSingleRowHighlightAtFullStrength(FrameworkDartTester tester)
    {
        // The first TableRowInkWell is the one of the row's checkbox cell.
        Finder checkboxCell = Find.ByType<TableRowInkWell>().First;
        var rowRect = Rect.FromLTRB(
            0.0,
            tester.GetTopLeft(checkboxCell).Dy,
            tester.GetSize(Find.ByType<DataTable>()).Width,
            tester.GetBottomLeft(checkboxCell).Dy);
        RenderObject inkFeatures = InkFeaturesOf(tester, Find.Text("Sarah"));
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(rect: rowRect, color: RowHighlightColor));
        Assert.Equal(1, PaintRecording.Record(inkFeatures).CountCalls("drawRect"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/166135.
    [Fact(DisplayName = "TableRowInkWell does not flicker when hovering between cells of the same row")]
    public void TableRowInkWellDoesNotFlickerWhenHoveringBetweenCellsOfTheSameRow()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildSelectableTable(new ThemeData(hoverColor: RowHighlightColor)));

        Finder checkboxCell = Find.ByType<TableRowInkWell>().First;
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();

        // Hover the padding of the checkbox cell, away from the checkbox itself.
        gesture.MoveTo(
            tester.GetTopLeft(checkboxCell) + new Offset(4.0, tester.GetSize(checkboxCell).Height / 2));
        tester.PumpAndSettle();
        ExpectSingleRowHighlightAtFullStrength(tester);

        // Moving to other cells of the same row must keep a single hover highlight at full
        // strength on every frame, instead of cross-fading two overlapping highlights.
        foreach (string cellText in new[] { "Sarah", "Student" })
        {
            gesture.MoveTo(tester.GetCenter(Find.Text(cellText)));
            tester.Pump();
            ExpectSingleRowHighlightAtFullStrength(tester);

            tester.Pump(Ms(25));
            ExpectSingleRowHighlightAtFullStrength(tester);
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/166135.
    [Fact(DisplayName = "TableRowInkWell does not flicker when moving focus between cells of the same row")]
    public void TableRowInkWellDoesNotFlickerWhenMovingFocusBetweenCellsOfTheSameRow()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        tester.PumpWidget(BuildSelectableTable(new ThemeData(focusColor: RowHighlightColor)));

        // Focus the first cell's TableRowInkWell.
        Finder checkboxCell = Find.ByType<TableRowInkWell>().First;
        Focus.Of(tester.Element(Find.Descendant(of: checkboxCell, matching: Find.ByType<Padding>()).First))
            .RequestFocus();
        tester.PumpAndSettle();
        ExpectSingleRowHighlightAtFullStrength(tester);

        // Moving focus to the remaining cells of the same row must keep a single focus
        // highlight at full strength on every frame.
        foreach (string cellText in new[] { "Sarah", "Student" })
        {
            Focus.Of(tester.Element(Find.Text(cellText))).RequestFocus();
            tester.Pump();
            ExpectSingleRowHighlightAtFullStrength(tester);

            tester.Pump(Ms(25));
            ExpectSingleRowHighlightAtFullStrength(tester);
        }
    }

    private static Widget BuildInkWellTable(TimeSpan? hoverDuration = null) => new MaterialApp(
        theme: new ThemeData(hoverColor: RowHighlightColor),
        home: new Material.Material(child: new Table(children: [
            new TableRow(children: [
                new TableRowInkWell(
                    onTap: () => { },
                    hoverDuration: hoverDuration,
                    child: new SizedBox(width: 100.0, height: 100.0))
            ])
        ])));

    [Fact(DisplayName = "TableRowInkWell animates the hover highlight by default")]
    public void TableRowInkWellAnimatesTheHoverHighlightByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInkWellTable());

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();

        gesture.MoveTo(tester.GetCenter(Find.ByType<TableRowInkWell>()));
        tester.Pump();
        tester.Pump(Ms(25));
        RenderObject inkFeatures = InkFeaturesOf(tester, Find.ByType<SizedBox>());
        Assert.Equal(1, PaintRecording.Record(inkFeatures).CountCalls("drawRect"));
        PaintAssert.DoesNotPaint(inkFeatures, PaintPattern.Paints.Rect(color: RowHighlightColor));

        tester.PumpAndSettle();
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: RowHighlightColor));
    }

    [Fact(DisplayName = "TableRowInkWell respects hoverDuration")]
    public void TableRowInkWellRespectsHoverDuration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildInkWellTable(TimeSpan.Zero));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: Offset.Zero);
        tester.Pump();

        gesture.MoveTo(tester.GetCenter(Find.ByType<TableRowInkWell>()));
        tester.Pump();
        RenderObject inkFeatures = InkFeaturesOf(tester, Find.ByType<SizedBox>());
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: RowHighlightColor));

        // Reset hover and verify a custom duration longer than the 50ms default.
        gesture.MoveTo(new Offset(0.0, 200.0));
        tester.PumpAndSettle();
        tester.PumpWidget(BuildInkWellTable(Ms(200)));

        gesture.MoveTo(tester.GetCenter(Find.ByType<TableRowInkWell>()));
        tester.Pump();
        tester.Pump(Ms(100));
        Assert.Equal(1, PaintRecording.Record(inkFeatures).CountCalls("drawRect"));
        PaintAssert.DoesNotPaint(inkFeatures, PaintPattern.Paints.Rect(color: RowHighlightColor));

        tester.Pump(Ms(100));
        PaintAssert.Paints(inkFeatures, PaintPattern.Paints.Rect(color: RowHighlightColor));
    }

    // Dart's `Matrix4.getRotation()`.
    private static double[] Rotation(Matrix4 matrix) =>
    [
        ..from row in Enumerable.Range(0, 3) from column in Enumerable.Range(0, 3) select matrix.Entry(row, column),
    ];

    private static RenderParagraph GetTextRenderObject(FrameworkDartTester tester, string text)
    {
        return tester.RenderObject<RenderParagraph>(Find.Text(text));
    }
}
