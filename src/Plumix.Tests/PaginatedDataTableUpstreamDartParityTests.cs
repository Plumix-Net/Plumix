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

// Dart parity source: material_ui/test/paginated_data_table_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class PaginatedDataTableUpstreamDartParityTests : UpstreamDartTestBase
{
    private TestDataSource _source = null!;

    private void SetUp1() => _source = new TestDataSource();

    private void TearDown2() => _source.Dispose();

    [Fact(DisplayName = "PaginatedDataTable paging")]
    public void PaginatedDataTablePaging()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];

        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            showFirstLastButtons: true,
            availableRowsPerPage: [2, 4, 8, 16],
            onRowsPerPageChanged: rowsPerPage =>
            {
                log.Add($"rows-per-page-changed: {rowsPerPage}");
            },
            onPageChanged: rowIndex =>
            {
                log.Add($"page-changed: {rowIndex}");
            },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ])));

        tester.Tap(Find.ByTooltip("Next page"));

        Assert.Equal(new List<string> { "page-changed: 2" }, log);
        log.Clear();

        tester.Pump();

        Finds.Nothing(Find.Text("Frozen yogurt (0)"));
        Finds.OneWidget(Find.Text("Eclair (0)"));
        Finds.Nothing(Find.Text("Gingerbread (0)"));

        tester.Tap(Find.ByIcon(Icons.ChevronLeft));

        Assert.Equal(new List<string> { "page-changed: 0" }, log);
        log.Clear();

        tester.Pump();

        Finds.OneWidget(Find.Text("Frozen yogurt (0)"));
        Finds.Nothing(Find.Text("Eclair (0)"));
        Finds.Nothing(Find.Text("Gingerbread (0)"));

        Finder lastPageButton = Find.Ancestor(
            of: Find.ByTooltip("Last page"),
            matching: Find.ByWidgetPredicate(widget => widget is IconButton));

        Assert.NotNull(tester.Widget<IconButton>(lastPageButton).OnPressed);

        tester.Tap(lastPageButton);

        Assert.Equal(new List<string> { "page-changed: 498" }, log);
        log.Clear();

        tester.Pump();

        Assert.Null(tester.Widget<IconButton>(lastPageButton).OnPressed);

        Finds.Nothing(Find.Text("Frozen yogurt (0)"));
        Finds.OneWidget(Find.Text("Donut (49)"));
        Finds.OneWidget(Find.Text("KitKat (49)"));

        Finder firstPageButton = Find.Ancestor(
            of: Find.ByTooltip("First page"),
            matching: Find.ByWidgetPredicate(widget => widget is IconButton));

        Assert.NotNull(tester.Widget<IconButton>(firstPageButton).OnPressed);

        tester.Tap(firstPageButton);

        Assert.Equal(new List<string> { "page-changed: 0" }, log);
        log.Clear();

        tester.Pump();

        Assert.Null(tester.Widget<IconButton>(firstPageButton).OnPressed);

        Finds.OneWidget(Find.Text("Frozen yogurt (0)"));
        Finds.Nothing(Find.Text("Eclair (0)"));
        Finds.Nothing(Find.Text("Gingerbread (0)"));

        tester.Tap(Find.ByIcon(Icons.ChevronLeft));

        Assert.Empty(log);

        tester.Tap(Find.Text("2"));
        tester.PumpAndSettle(Ms(200));

        tester.Tap(Find.Text("8").Last);
        tester.PumpAndSettle(Ms(200));

        Assert.Equal(new List<string> { "rows-per-page-changed: 8" }, log);
        log.Clear();
    }

    [Fact(DisplayName = "PaginatedDataTable footer page number")]
    public void PaginatedDataTableFooterPageNumber()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        int rowsPerPage = 2;

        Widget BuildTable(TestDataSource source, int rowsPerPage)
        {
            return new PaginatedDataTable(
                header: new Text("Test table"),
                source: source,
                rowsPerPage: rowsPerPage,
                showFirstLastButtons: true,
                availableRowsPerPage: [2, 3, 4, 5, 7, 8],
                onRowsPerPageChanged: _ => { },
                onPageChanged: _ => { },
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ]);
        }

        tester.PumpWidget(new MaterialApp(home: BuildTable(_source, rowsPerPage)));

        Finds.OneWidget(Find.Text("1–2 of 500"));

        tester.Tap(Find.ByTooltip("Next page"));
        tester.Pump();

        Finds.OneWidget(Find.Text("3–4 of 500"));

        Finder lastPageButton = Find.Ancestor(
            of: Find.ByTooltip("Last page"),
            matching: Find.ByWidgetPredicate(widget => widget is IconButton));

        Assert.NotNull(tester.Widget<IconButton>(lastPageButton).OnPressed);

        tester.Tap(lastPageButton);
        tester.Pump();

        Finds.OneWidget(Find.Text("499–500 of 500"));

        PaginatedDataTableState state = tester.State<PaginatedDataTableState>(Find.ByType<PaginatedDataTable>());

        state.PageTo(1);
        rowsPerPage = 3;

        tester.PumpWidget(new MaterialApp(home: BuildTable(_source, rowsPerPage)));

        Finds.OneWidget(Find.TextContaining("1–3 of 500"));

        tester.Tap(Find.ByTooltip("Next page"));
        tester.Pump();

        Finds.OneWidget(Find.Text("4–6 of 500"));
        Assert.NotNull(tester.Widget<IconButton>(lastPageButton).OnPressed);

        tester.Tap(lastPageButton);
        tester.Pump();

        Finds.OneWidget(Find.Text("499–500 of 500"));

        state.PageTo(1);
        rowsPerPage = 4;

        tester.PumpWidget(new MaterialApp(home: BuildTable(_source, rowsPerPage)));

        Finds.OneWidget(Find.TextContaining("1–4 of 500"));

        tester.Tap(Find.ByTooltip("Next page"));
        tester.Pump();

        Finds.OneWidget(Find.Text("5–8 of 500"));
        Assert.NotNull(tester.Widget<IconButton>(lastPageButton).OnPressed);

        tester.Tap(lastPageButton);
        tester.Pump();

        Finds.OneWidget(Find.Text("497–500 of 500"));

        state.PageTo(1);
        rowsPerPage = 5;

        tester.PumpWidget(new MaterialApp(home: BuildTable(_source, rowsPerPage)));

        Finds.OneWidget(Find.TextContaining("1–5 of 500"));

        tester.Tap(Find.ByTooltip("Next page"));
        tester.Pump();

        Finds.OneWidget(Find.Text("6–10 of 500"));
        Assert.NotNull(tester.Widget<IconButton>(lastPageButton).OnPressed);

        tester.Tap(lastPageButton);
        tester.Pump();

        Finds.OneWidget(Find.Text("496–500 of 500"));

        state.PageTo(1);
        rowsPerPage = 8;

        tester.PumpWidget(new MaterialApp(home: BuildTable(_source, rowsPerPage)));

        Finds.OneWidget(Find.TextContaining("1–8 of 500"));

        tester.Tap(Find.ByTooltip("Next page"));
        tester.Pump();

        Finds.OneWidget(Find.Text("9–16 of 500"));
        Assert.NotNull(tester.Widget<IconButton>(lastPageButton).OnPressed);

        tester.Tap(lastPageButton);
        tester.Pump();

        Finds.OneWidget(Find.Text("497–500 of 500"));
    }

    [Fact(DisplayName = "PaginatedDataTable Last Page Empty Space")]
    public void PaginatedDataTableLastPageEmptySpace()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        var source = new TestDataSource();
        int rowsPerPage = 3;
        int rowCount = source.RowCount;
        AddTearDown(source.Dispose);

        Widget BuildTable(TestDataSource source, int rowsPerPage)
        {
            return new PaginatedDataTable(
                header: new Text("Test table"),
                source: source,
                rowsPerPage: rowsPerPage,
                showFirstLastButtons: true,
                dataRowHeight: 46,
                availableRowsPerPage: [3, 6, 7, 8, 9],
                onRowsPerPageChanged: _ => { },
                onPageChanged: _ => { },
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ],
                showEmptyRows: false);
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: BuildTable(
            source,
            rowsPerPage)))));

        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box && box.Height == 0));
        tester.Tap(Find.ByIcon(Icons.SkipNext));
        tester.Pump();
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box
            && box.Height == (rowsPerPage - (rowCount % rowsPerPage)) * 46.0));

        rowsPerPage = 6;
        tester.PumpWidget(new MaterialApp(home: BuildTable(source, rowsPerPage)));

        tester.Tap(Find.ByIcon(Icons.SkipPrevious));
        tester.Pump();
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box && box.Height == 0));
        tester.Tap(Find.ByIcon(Icons.SkipNext));
        tester.Pump();
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box
            && box.Height == (rowsPerPage - (rowCount % rowsPerPage)) * 46.0));

        rowsPerPage = 7;

        tester.PumpWidget(new MaterialApp(home: BuildTable(source, rowsPerPage)));
        tester.Tap(Find.ByIcon(Icons.SkipPrevious));
        tester.Pump();

        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box && box.Height == 0));
        tester.Tap(Find.ByIcon(Icons.SkipNext));
        tester.Pump();
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box
            && box.Height == (rowsPerPage - (rowCount % rowsPerPage)) * 46.0));

        rowsPerPage = 8;

        tester.PumpWidget(new MaterialApp(home: BuildTable(source, rowsPerPage)));
        tester.Tap(Find.ByIcon(Icons.SkipPrevious));
        tester.Pump();

        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box && box.Height == 0));
        tester.Tap(Find.ByIcon(Icons.SkipNext));
        tester.Pump();
        Finds.OneWidget(Find.ByWidgetPredicate(widget => widget is SizedBox box
            && box.Height == (rowsPerPage - (rowCount % rowsPerPage)) * 46.0));
    }

    [DebugOnlyFact(DisplayName = "PaginatedDataTable control test")]
    public void PaginatedDataTableControlTest()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        var source = new TestDataSource();
        source.Generation = 42;
        AddTearDown(source.Dispose);

        List<string> log = [];

        Widget BuildTable(TestDataSource source)
        {
            return new PaginatedDataTable(
                header: new Text("Test table"),
                source: source,
                onPageChanged: rowIndex =>
                {
                    log.Add($"page-changed: {rowIndex}");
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
                        }),
                    new DataColumn(label: new Text("Generation"), tooltip: "Generation")
                ],
                actions: [
                    new IconButton(
                        icon: new Icon(Icons.Adjust),
                        onPressed: () =>
                        {
                            log.Add("action: adjust");
                        })
                ]);
        }

        tester.PumpWidget(new MaterialApp(home: BuildTable(source)));

        // the column overflows because we're forcing it to 600 pixels high
        var exception = Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Equal(DiagnosticLevel.Summary, exception.Diagnostics[0].Level);
        Assert.StartsWith("A RenderFlex overflowed by ", exception.Diagnostics[0].ToString());

        Finds.OneWidget(Find.Text("Gingerbread (0)"));
        Finds.Nothing(Find.Text("Gingerbread (1)"));
        Finds.NWidgets(Find.Text("42"), 10);

        source.Generation = 43;
        tester.Pump();

        Finds.Nothing(Find.Text("42"));
        Finds.NWidgets(Find.Text("43"), 10);

        source = With(new TestDataSource(), it =>
        {
            it.Generation = 15;
        });
        AddTearDown(source.Dispose);

        tester.PumpWidget(new MaterialApp(home: BuildTable(source)));

        Finds.Nothing(Find.Text("42"));
        Finds.Nothing(Find.Text("43"));
        Finds.NWidgets(Find.Text("15"), 10);

        PaginatedDataTableState state = tester.State<PaginatedDataTableState>(Find.ByType<PaginatedDataTable>());

        Assert.Empty(log);
        state.PageTo(23);
        Assert.Equal(new List<string> { "page-changed: 20" }, log);
        log.Clear();

        tester.Pump();

        Finds.Nothing(Find.Text("Gingerbread (0)"));
        Finds.Nothing(Find.Text("Gingerbread (1)"));
        Finds.OneWidget(Find.Text("Gingerbread (2)"));

        tester.Tap(Find.ByIcon(Icons.Adjust));
        Assert.Equal(new List<string> { "action: adjust" }, log);
        log.Clear();
    }

    [Fact(DisplayName = "PaginatedDataTable text alignment")]
    public void PaginatedDataTableTextAlignment()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            header: new Text("HEADER"),
            source: _source,
            rowsPerPage: 8,
            availableRowsPerPage: [8, 9],
            onRowsPerPageChanged: _ => { },
            columns: [
                new DataColumn(label: new Text("COL1")),
                new DataColumn(label: new Text("COL2")),
                new DataColumn(label: new Text("COL3"))
            ])));
        Finds.OneWidget(Find.Text("Rows per page:"));
        Finds.OneWidget(Find.Text("8"));
        Assert.Equal(
            tester.GetTopRight(Find.Text("Rows per page:")).Dx + 40.0,
            tester.GetTopRight(Find.Text("8")).Dx); // per spec
    }

    [DebugOnlyFact(DisplayName = "PaginatedDataTable with and without header and actions")]
    public void PaginatedDataTableWithAndWithoutHeaderAndActions()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.SetSurfaceSize(new Size(800, 800));
        string headerText = "HEADER";
        List<Widget> actions = [new IconButton(onPressed: () => { }, icon: new Icon(Icons.Add))];
        var source = new TestDataSource(allowSelection: true);
        AddTearDown(source.Dispose);

        Widget BuildTable(string? header = null, List<Widget>? actions = null) =>
            new MaterialApp(home: new PaginatedDataTable(
                header: header is not null ? new Text(header) : null,
                actions: actions,
                source: source,
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ]));

        tester.PumpWidget(BuildTable(header: headerText));
        Finds.OneWidget(Find.Text(headerText));
        Finds.Nothing(Find.ByIcon(Icons.Add));

        tester.PumpWidget(BuildTable(header: headerText, actions: actions));
        Finds.OneWidget(Find.Text(headerText));
        Finds.OneWidget(Find.ByIcon(Icons.Add));

        tester.PumpWidget(BuildTable());
        Finds.Nothing(Find.Text(headerText));
        Finds.Nothing(Find.ByIcon(Icons.Add));

        Assert.Throws<AssertionError>(() => BuildTable(actions: actions));

    }

    [DebugOnlyFact(DisplayName = "PaginatedDataTable with large text")]
    public void PaginatedDataTableWithLargeText()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: MediaQuery.WithClampedTextScaling(
            minScaleFactor: 20.0,
            maxScaleFactor: 20.0,
            child: new PaginatedDataTable(
                header: new Text("HEADER"),
                source: _source,
                rowsPerPage: 501,
                availableRowsPerPage: [501],
                onRowsPerPageChanged: _ => { },
                columns: [
                    new DataColumn(label: new Text("COL1")),
                    new DataColumn(label: new Text("COL2")),
                    new DataColumn(label: new Text("COL3"))
                ]))));
        // the column overflows because we're forcing it to 600 pixels high
        var exception = Assert.IsType<FlutterError>(tester.TakeException());
        Assert.Equal(DiagnosticLevel.Summary, exception.Diagnostics[0].Level);
        Assert.Contains("A RenderFlex overflowed by", exception.Diagnostics[0].ToString());

        Finds.OneWidget(Find.Text("Rows per page:"));
        // Test that we will show some options in the drop down even if the lowest option is bigger than
        // the source:
        Assert.True(501 > _source.RowCount);
        Finds.OneWidget(Find.Text("501"));
        // Test that it fits:
        Assert.True(tester.GetTopRight(Find.Text("501")).Dx >= tester.GetTopRight(Find.Text("Rows per page:")).Dx
            + 40.0);
    }

    [Fact(DisplayName = "PaginatedDataTable footer scrolls")]
    public void PaginatedDataTableFooterScrolls()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new SizedBox(
                width: 100.0,
                child: new PaginatedDataTable(
                    header: new Text("HEADER"),
                    source: _source,
                    rowsPerPage: 5,
                    dragStartBehavior: DragStartBehavior.Down,
                    availableRowsPerPage: [5],
                    onRowsPerPageChanged: _ => { },
                    columns: [
                        new DataColumn(label: new Text("COL1")),
                        new DataColumn(label: new Text("COL2")),
                        new DataColumn(label: new Text("COL3"))
                    ])))));
        Finds.OneWidget(Find.Text("Rows per page:"));
        Assert.True(tester.GetTopLeft(Find.Text("Rows per page:")).Dx < 0.0); // off screen
        tester.DragFrom(new Offset(50.0, tester.GetTopLeft(Find.Text("Rows per page:")).Dy), new Offset(1000.0, 0.0));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Rows per page:"));
        Assert.Equal(
            18.0,
            tester.GetTopLeft(Find.Text("Rows per page:")).Dx); // 14 padding in the footer row, 4 padding from the card
    }

    [Fact(DisplayName = "PaginatedDataTable custom row height")]
    public void PaginatedDataTableCustomRowHeight()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        Widget BuildCustomHeightPaginatedTable(
            double? dataRowHeight = null,
            double? dataRowMinHeight = null,
            double? dataRowMaxHeight = null,
            double headingRowHeight = 56.0)
        {
            return new PaginatedDataTable(
                header: new Text("Test table"),
                source: _source,
                rowsPerPage: 2,
                availableRowsPerPage: [2, 4, 8, 16],
                onRowsPerPageChanged: _ => { },
                onPageChanged: _ => { },
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ],
                dataRowHeight: dataRowHeight,
                dataRowMinHeight: dataRowMinHeight,
                dataRowMaxHeight: dataRowMaxHeight,
                headingRowHeight: headingRowHeight);
        }

        // DEFAULT VALUES
        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            availableRowsPerPage: [2, 4, 8, 16],
            onRowsPerPageChanged: _ => { },
            onPageChanged: _ => { },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ])));
        Assert.Equal(
            56.0,
            // This is the header row height
            tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Name").First).Size.Height);
        Assert.Equal(
            48.0,
            // This is the data row height
            tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Frozen yogurt (0)").First).Size.Height);

        // CUSTOM VALUES
        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(child: BuildCustomHeightPaginatedTable(headingRowHeight: 48.0))));
        Assert.Equal(48.0, tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Name").First).Size.Height);

        tester.PumpWidget(
            new MaterialApp(
                home: new Material.Material(child: BuildCustomHeightPaginatedTable(headingRowHeight: 64.0))));
        Assert.Equal(64.0, tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Name").First).Size.Height);

        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: BuildCustomHeightPaginatedTable(dataRowHeight: 30.0))));
        Assert.Equal(
            30.0,
            tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Frozen yogurt (0)").First).Size.Height);

        tester.PumpWidget(
            new MaterialApp(home: new Material.Material(child: BuildCustomHeightPaginatedTable(dataRowHeight: 56.0))));
        Assert.Equal(
            56.0,
            tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Frozen yogurt (0)").First).Size.Height);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: BuildCustomHeightPaginatedTable(
            dataRowMinHeight: 51.0,
            dataRowMaxHeight: 51.0))));
        Assert.Equal(
            51.0,
            tester.RenderObject<RenderBox>(Find.WidgetWithText<Container>("Frozen yogurt (0)").First).Size.Height);
    }

    [Fact(DisplayName = "PaginatedDataTable custom horizontal padding - checkbox")]
    public void PaginatedDataTableCustomHorizontalPaddingCheckbox()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        double defaultHorizontalMargin = 24.0;
        double defaultColumnSpacing = 56.0;
        double customHorizontalMargin = 10.0;
        double customColumnSpacing = 15.0;

        double width = 400;
        double height = 400;

        // Ensure the containing Card is small enough that we don't expand too
        // much, resulting in our custom margin being ignored.
        tester.SetSurfaceSize(new Size(width, height));

        var source = new TestDataSource(allowSelection: true);
        AddTearDown(source.Dispose);
        Finder cellContent = null!;
        Finder checkbox = null!;
        Finder padding = null!;

        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            header: new Text("Test table"),
            source: source,
            rowsPerPage: 2,
            availableRowsPerPage: [2, 4],
            onRowsPerPageChanged: _ => { },
            onPageChanged: _ => { },
            onSelectAll: _ => { },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ])));

        // default checkbox padding
        checkbox = Find.ByType<Checkbox>().First;
        padding = Find.Ancestor(of: checkbox, matching: Find.ByType<Padding>()).First;
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(checkbox).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultHorizontalMargin / 2, tester.GetRect(padding).Right - tester.GetRect(checkbox).Right);

        // default first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt (0)").First;
        // DataTable wraps its DataCells in an Align widget
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt (0)");
        Assert.Equal(defaultHorizontalMargin / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default middle column padding
        padding = Find.WidgetWithText<Padding>("159").First;
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default last column padding
        padding = Find.WidgetWithText<Padding>("0").First;
        cellContent = Find.WidgetWithText<Align>("0").First;
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // CUSTOM VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new PaginatedDataTable(
            header: new Text("Test table"),
            source: source,
            rowsPerPage: 2,
            availableRowsPerPage: [2, 4],
            onRowsPerPageChanged: _ => { },
            onPageChanged: _ => { },
            onSelectAll: _ => { },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ],
            horizontalMargin: customHorizontalMargin,
            columnSpacing: customColumnSpacing))));

        // custom checkbox padding
        checkbox = Find.ByType<Checkbox>().First;
        padding = Find.Ancestor(of: checkbox, matching: Find.ByType<Padding>()).First;
        Assert.Equal(customHorizontalMargin, tester.GetRect(checkbox).Left - tester.GetRect(padding).Left);
        Assert.Equal(customHorizontalMargin / 2, tester.GetRect(padding).Right - tester.GetRect(checkbox).Right);

        // custom first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt (0)").First;
        // DataTable wraps its DataCells in an Align widget
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt (0)");
        Assert.Equal(customHorizontalMargin / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom middle column padding
        padding = Find.WidgetWithText<Padding>("159").First;
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom last column padding
        padding = Find.WidgetWithText<Padding>("0").First;
        cellContent = Find.WidgetWithText<Align>("0").First;
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // Reset the surface size.
    }

    [Fact(DisplayName = "PaginatedDataTable custom horizontal padding - no checkbox")]
    public void PaginatedDataTableCustomHorizontalPaddingNoCheckbox()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        double defaultHorizontalMargin = 24.0;
        double defaultColumnSpacing = 56.0;
        double customHorizontalMargin = 10.0;
        double customColumnSpacing = 15.0;
        Finder cellContent = null!;
        Finder padding = null!;

        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            availableRowsPerPage: [2, 4, 8, 16],
            onRowsPerPageChanged: _ => { },
            onPageChanged: _ => { },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ])));

        // default first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt (0)").First;
        // DataTable wraps its DataCells in an Align widget
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt (0)");
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default middle column padding
        padding = Find.WidgetWithText<Padding>("159").First;
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // default last column padding
        padding = Find.WidgetWithText<Padding>("0").First;
        cellContent = Find.WidgetWithText<Align>("0").First;
        Assert.Equal(defaultColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(defaultHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // CUSTOM VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new PaginatedDataTable(
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            availableRowsPerPage: [2, 4, 8, 16],
            onRowsPerPageChanged: _ => { },
            onPageChanged: _ => { },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ],
            horizontalMargin: customHorizontalMargin,
            columnSpacing: customColumnSpacing))));

        // custom first column padding
        padding = Find.WidgetWithText<Padding>("Frozen yogurt (0)").First;
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt (0)");
        Assert.Equal(customHorizontalMargin, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom middle column padding
        padding = Find.WidgetWithText<Padding>("159").First;
        cellContent = Find.WidgetWithText<Align>("159");
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);

        // custom last column padding
        padding = Find.WidgetWithText<Padding>("0").First;
        cellContent = Find.WidgetWithText<Align>("0").First;
        Assert.Equal(customColumnSpacing / 2, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);
        Assert.Equal(customHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(cellContent).Right);
    }

    [Fact(DisplayName = "PaginatedDataTable table fills Card width")]
    public void PaginatedDataTableTableFillsCardWidth()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        // 800 is wide enough to ensure that all of the columns fit in the
        // Card. The test makes sure that the DataTable is exactly as wide
        // as the Card, minus the Card's margin.
        double originalWidth = 800;
        double expandedWidth = 1600;
        double height = 400;

        // By default, the margin of a Card is 4 in all directions, so
        // the size of the DataTable (inside the Card) is horizontally
        // reduced by 4 * 2; the left and right margins.
        double cardMargin = 8;

        Widget BuildWidget() =>
            new MaterialApp(home: new PaginatedDataTable(
                header: new Text("Test table"),
                source: _source,
                rowsPerPage: 2,
                availableRowsPerPage: [2, 4, 8, 16],
                onRowsPerPageChanged: _ => { },
                onPageChanged: _ => { },
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ]));

        tester.SetSurfaceSize(new Size(originalWidth, height));
        tester.PumpWidget(BuildWidget());

        double cardWidth = tester.RenderObject<RenderBox>(Find.ByType<Card>().First).Size.Width;

        // Widths should be equal before we resize...
        Near(cardWidth - cardMargin, tester.RenderObject<RenderBox>(Find.ByType<DataTable>().First).Size.Width);

        tester.SetSurfaceSize(new Size(expandedWidth, height));
        tester.PumpWidget(BuildWidget());

        cardWidth = tester.RenderObject<RenderBox>(Find.ByType<Card>().First).Size.Width;

        // ... and should still be equal after the resize.
        Near(cardWidth - cardMargin, tester.RenderObject<RenderBox>(Find.ByType<DataTable>().First).Size.Width);

        // Double check to ensure we actually resized the surface properly.
        Near(expandedWidth, cardWidth);

        // Reset the surface size.
    }

    [Fact(DisplayName = "PaginatedDataTable with optional column checkbox")]
    public void PaginatedDataTableWithOptionalColumnCheckbox()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.SetSurfaceSize(new Size(800, 800));
        var source = new TestDataSource(allowSelection: true);
        AddTearDown(source.Dispose);

        Widget BuildTable(bool checkbox) =>
            new MaterialApp(home: new PaginatedDataTable(
                header: new Text("Test table"),
                source: source,
                showCheckboxColumn: checkbox,
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ]));

        tester.PumpWidget(BuildTable(true));
        Finds.NWidgets(Find.ByType<Checkbox>(), 11);

        tester.PumpWidget(BuildTable(false));
        Finds.Nothing(Find.ByType<Checkbox>());
    }

    [Fact(DisplayName = "Table should not use decoration from DataTableTheme")]
    public void TableShouldNotUseDecorationFromDataTableTheme()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.SetSurfaceSize(new Size(800, 800));

        Widget BuildTable()
        {
            var source = new TestDataSource(allowSelection: true);
            AddTearDown(source.Dispose);

            return new MaterialApp(
                theme: new ThemeData(
                    dataTableTheme: new DataTableThemeData(decoration: new BoxDecoration(Color: MaterialColors.White))),
                home: new PaginatedDataTable(
                    header: new Text("Test table"),
                    source: source,
                    columns: [
                        new DataColumn(label: new Text("Name")),
                        new DataColumn(label: new Text("Calories"), numeric: true),
                        new DataColumn(label: new Text("Generation"))
                    ]));
        }

        tester.PumpWidget(BuildTable());
        Finder tableContainerFinder = Find.Ancestor(
            of: Find.ByType<Table>(),
            matching: Find.ByType<Container>()).First;
        Assert.Equal(new BoxDecoration(), tester.Widget<Container>(tableContainerFinder).Decoration);

        // Reset the surface size.
    }

    [Fact(DisplayName = "dataRowMinHeight & dataRowMaxHeight if not set will use DataTableTheme")]
    public void DataRowMinHeightDataRowMaxHeightIfNotSetWillUseDataTableTheme()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.SetSurfaceSize(new Size(800, 800));

        double minMaxDataRowHeight = 30.0;

        var source = new TestDataSource(allowSelection: true);
        AddTearDown(source.Dispose);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(
                dataRowMinHeight: minMaxDataRowHeight,
                dataRowMaxHeight: minMaxDataRowHeight)),
            home: new PaginatedDataTable(
                header: new Text("Test table"),
                source: source,
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ])));

        Container rowContainer = tester.Widget<Container>(Find.Descendant(
            of: Find.ByType<Table>(),
            matching: Find.ByType<Container>()).Last);
        Assert.Equal(minMaxDataRowHeight, rowContainer.Constraints?.MinHeight);
        Assert.Equal(minMaxDataRowHeight, rowContainer.Constraints?.MaxHeight);
    }

    [Fact(DisplayName = "PaginatedDataTable custom checkboxHorizontalMargin properly applied")]
    public void PaginatedDataTableCustomCheckboxHorizontalMarginProperlyApplied()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        double customCheckboxHorizontalMargin = 15.0;
        double customHorizontalMargin = 10.0;

        double width = 400;
        double height = 400;

        // Ensure the containing Card is small enough that we don't expand too
        // much, resulting in our custom margin being ignored.
        tester.SetSurfaceSize(new Size(width, height));

        var source = new TestDataSource(allowSelection: true);
        AddTearDown(source.Dispose);

        Finder cellContent = null!;
        Finder checkbox = null!;
        Finder padding = null!;

        // CUSTOM VALUES
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new PaginatedDataTable(
            header: new Text("Test table"),
            source: source,
            rowsPerPage: 2,
            availableRowsPerPage: [2, 4],
            onRowsPerPageChanged: _ => { },
            onPageChanged: _ => { },
            onSelectAll: _ => { },
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ],
            horizontalMargin: customHorizontalMargin,
            checkboxHorizontalMargin: customCheckboxHorizontalMargin))));

        // Custom checkbox padding.
        checkbox = Find.ByType<Checkbox>().First;
        padding = Find.Ancestor(of: checkbox, matching: Find.ByType<Padding>()).First;
        Assert.Equal(customCheckboxHorizontalMargin, tester.GetRect(checkbox).Left - tester.GetRect(padding).Left);
        Assert.Equal(customCheckboxHorizontalMargin, tester.GetRect(padding).Right - tester.GetRect(checkbox).Right);

        // Custom first column padding.
        padding = Find.WidgetWithText<Padding>("Frozen yogurt (0)").First;
        // DataTable wraps its DataCells in an Align widget.
        cellContent = Find.WidgetWithText<Align>("Frozen yogurt (0)");
        Assert.Equal(customHorizontalMargin, tester.GetRect(cellContent).Left - tester.GetRect(padding).Left);

        // Reset the surface size.
    }

    [Fact(DisplayName = "Items selected text uses secondary color")]
    public void ItemsSelectedTextUsesSecondaryColor()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        var selectedTextColor = new Color(0xff00ddff);
        ColorScheme colors = ColorScheme.Light().CopyWith(secondary: selectedTextColor);
        var theme = ThemeData.From(colorScheme: colors);

        var source = new TestDataSource(allowSelection: true);
        AddTearDown(source.Dispose);

        Widget BuildTable()
        {
            return new MaterialApp(
                theme: theme,
                home: new PaginatedDataTable(
                    header: new Text("Test table"),
                    source: source,
                    columns: [
                        new DataColumn(label: new Text("Name")),
                        new DataColumn(label: new Text("Calories"), numeric: true),
                        new DataColumn(label: new Text("Generation"))
                    ]));
        }

        tester.SetSurfaceSize(new Size(800, 800));
        tester.PumpWidget(BuildTable());
        Finds.OneWidget(Find.Text("Test table"));

        // Select a row with yogurt
        tester.Tap(Find.Text("Frozen yogurt (0)"));
        tester.PumpAndSettle();

        // The header should be replace with a selected text item
        Finds.Nothing(Find.Text("Test table"));
        Finds.OneWidget(Find.Text("1 item selected"));

        // The color of the selected text item should be the colorScheme.secondary
        TextStyle selectedTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("1 item selected")).Text.Style!;
        Assert.Equal(selectedTextColor, selectedTextStyle.Color);

    }

    [Fact(DisplayName = "PaginatedDataTable arrowHeadColor set properly")]
    public void PaginatedDataTableArrowHeadColorSetProperly()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.SetSurfaceSize(new Size(800, 800));
        var arrowHeadColor = new Color(0xFFE53935);

        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            arrowHeadColor: arrowHeadColor,
            showFirstLastButtons: true,
            header: new Text("Test table"),
            source: _source,
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ])));

        IEnumerable<IconButton> icons = tester.WidgetList<IconButton>(Find.ByType<IconButton>());

        Assert.Equal(arrowHeadColor, icons.ElementAt(0).Color);
        Assert.Equal(arrowHeadColor, icons.ElementAt(1).Color);
        Assert.Equal(arrowHeadColor, icons.ElementAt(2).Color);
        Assert.Equal(arrowHeadColor, icons.ElementAt(3).Color);
    }

    [Fact(DisplayName = "OverflowBar header left alignment")]
    public void OverflowBarHeaderLeftAlignment()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        // Test an old special case that tried to align the first child of a ButtonBar
        // and the left edge of a Text header widget. Still possible with OverflowBar
        // albeit without any special case in the implementation's build method.
        Widget BuildFrame(Widget header)
        {
            return new MaterialApp(home: new PaginatedDataTable(
                header: header,
                rowsPerPage: 2,
                source: _source,
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ]));
        }

        tester.PumpWidget(BuildFrame(new Text("HEADER")));
        double headerX = tester.GetTopLeft(Find.Text("HEADER")).Dx;
        Widget overflowBar = new OverflowBar(children: [
            new ElevatedButton(onPressed: () => { }, child: new Text("BUTTON"))
        ]);
        tester.PumpWidget(BuildFrame(overflowBar));
        Assert.Equal(tester.GetTopLeft(Find.ByType<ElevatedButton>()).Dx, headerX);
    }

    [Fact(DisplayName = "PaginatedDataTable can be scrolled using ScrollController")]
    public void PaginatedDataTableCanBeScrolledUsingScrollController()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        var scrollController = new ScrollController();
        AddTearDown(scrollController.Dispose);

        Widget BuildTable(TestDataSource source)
        {
            return new Align(
                alignment: Alignment.TopLeft,
                child: new SizedBox(
                    width: 100,
                    child: new PaginatedDataTable(
                        controller: scrollController,
                        header: new Text("Test table"),
                        source: source,
                        rowsPerPage: 2,
                        columns: [
                            new DataColumn(label: new Text("Name"), tooltip: "Name"),
                            new DataColumn(label: new Text("Calories"), tooltip: "Calories", numeric: true),
                            new DataColumn(label: new Text("Generation"), tooltip: "Generation")
                        ])));
        }

        tester.PumpWidget(new MaterialApp(home: BuildTable(_source)));

        // DataTable uses provided ScrollController
        Scrollable bodyScrollView = tester.Widget<Scrollable>(Find.ByType<Scrollable>().First);
        Assert.Equal(scrollController, bodyScrollView.Controller);

        Assert.Equal(0.0, scrollController.Offset);
        scrollController.JumpTo(50.0);
        tester.PumpAndSettle();

        Assert.Equal(50.0, scrollController.Offset);
    }

    [Fact(DisplayName = "PaginatedDataTable uses PrimaryScrollController when primary ")]
    public void PaginatedDataTableUsesPrimaryScrollControllerWhenPrimary()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        var primaryScrollController = new ScrollController();
        AddTearDown(primaryScrollController.Dispose);

        tester.PumpWidget(new MaterialApp(home: new PrimaryScrollController(
            controller: primaryScrollController,
            child: new PaginatedDataTable(
                primary: true,
                header: new Text("Test table"),
                source: _source,
                rowsPerPage: 2,
                columns: [
                    new DataColumn(label: new Text("Name")),
                    new DataColumn(label: new Text("Calories"), numeric: true),
                    new DataColumn(label: new Text("Generation"))
                ]))));

        // DataTable uses primaryScrollController
        Scrollable bodyScrollView = tester.Widget<Scrollable>(Find.ByType<Scrollable>().First);
        Assert.Equal(primaryScrollController, bodyScrollView.Controller);

        // Footer does not use primaryScrollController
        Scrollable footerScrollView = tester.Widget<Scrollable>(Find.ByType<Scrollable>().Last);
        Assert.Null(footerScrollView.Controller);
    }

    [Fact(DisplayName = "PaginatedDataTable custom heading row color")]
    public void PaginatedDataTableCustomHeadingRowColor()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        WidgetStateProperty<Color> headingRowColor = new WidgetStatePropertyAll<Color>(new Color(0xffFF0000));

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new PaginatedDataTable(
            primary: true,
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            headingRowColor: headingRowColor,
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ]))));

        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableRow tableRow = table.Children[0];
        var tableRowBoxDecoration = ((BoxDecoration)tableRow.Decoration!);
        Assert.Equal(headingRowColor.Resolve(new HashSet<WidgetState>()), tableRowBoxDecoration.Color);
    }

    [Fact(DisplayName = "PaginatedDataTable respects custom dividerThickness")]
    public void PaginatedDataTableRespectsCustomDividerThickness()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        double dividerThickness = 2.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new PaginatedDataTable(
            primary: true,
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            dividerThickness: dividerThickness,
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ]))));

        Finds.OneWidget(Find.ByType<Table>());
        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableRow tableRow = table.Children[0];
        BoxDecoration? tableRowBoxDecoration = ((BoxDecoration?)tableRow.Decoration);
        Assert.NotNull(tableRowBoxDecoration);
        Assert.IsAssignableFrom<Border>(tableRowBoxDecoration?.Border);

        Border? border = ((Border?)tableRowBoxDecoration?.Border);
        Assert.Equal(dividerThickness, border?.Bottom.Width);
    }

    [Fact(DisplayName = "PaginatedDataTable respects default dividerThickness")]
    public void PaginatedDataTableRespectsDefaultDividerThickness()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        double defaultDividerThickness = 1.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new PaginatedDataTable(
            primary: true,
            header: new Text("Test table"),
            source: _source,
            rowsPerPage: 2,
            columns: [
                new DataColumn(label: new Text("Name")),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ]))));

        Finds.OneWidget(Find.ByType<Table>());
        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableRow tableRow = table.Children[0];
        BoxDecoration? tableRowBoxDecoration = ((BoxDecoration?)tableRow.Decoration);
        Assert.NotNull(tableRowBoxDecoration);
        Assert.IsAssignableFrom<Border>(tableRowBoxDecoration?.Border);

        Border? border = ((Border?)tableRowBoxDecoration?.Border);
        Assert.Equal(defaultDividerThickness, border?.Bottom.Width);
    }

    [Fact(DisplayName = "PaginatedDataTable does not crash at zero area")]
    public void PaginatedDataTableDoesNotCrashAtZeroArea()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Center(child: SizedBox.Shrink(child: new PaginatedDataTable(
            columns: [
                new DataColumn(label: new Text("X")),
                new DataColumn(label: new Text("Y")),
                new DataColumn(label: new Text("Z"))
            ],
            source: _source)))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<PaginatedDataTable>()));
    }

    [Fact(DisplayName = "PaginatedDataTable custom sortIconBuilder test")]
    public void PaginatedDataTableCustomSortIconBuilderTest()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new PaginatedDataTable(
            sortColumnIndex: 0,
            sortIconBuilder: (_, visible, ascending) =>
            {
                return new Text(visible ? (ascending ? "PAGINATED_ASC" : "PAGINATED_DESC") : "PAGINATED_INACTIVE");
            },
            header: new Text("Test Table"),
            rowsPerPage: 2,
            columns: [
                new DataColumn(label: new Text("Name"), onSort: (_, _) => { }),
                new DataColumn(label: new Text("Calories"), numeric: true),
                new DataColumn(label: new Text("Generation"))
            ],
            source: _source)));

        Finds.OneWidget(Find.Text("PAGINATED_ASC"));
    }

    private sealed class TestDataSource : DataTableSource
    {
        public TestDataSource(bool allowSelection = false)
        {
            AllowSelection = allowSelection;
        }

        public bool AllowSelection { get; }

        public int Generation
        {
            get => _generation;
            set
            {
                if (_generation == value)
                {
                    return;
                }

                _generation = value;
                NotifyListeners();
            }
        }

        private int _generation;

        private readonly HashSet<int> _selectedRows = new HashSet<int>();

        private void HandleSelected(int index, bool? selected)
        {
            if (selected ?? false)
            {
                _selectedRows.Add(index);
            }
            else
            {
                _selectedRows.Remove(index);
            }
            NotifyListeners();
        }

        public override DataRow GetRow(int index)
        {
            Dessert dessert = DataTableTestUtils.Desserts[index % DataTableTestUtils.Desserts.Count];
            int page = (int)(index / DataTableTestUtils.Desserts.Count);
            return DataRow.ByIndex(
                index: index,
                selected: _selectedRows.Contains(index),
                cells: [
                    new DataCell(new Text($"{dessert.Name} ({page})")),
                    new DataCell(new Text($"{dessert.Calories}")),
                    new DataCell(new Text($"{Generation}"))
                ],
                onSelectChanged: AllowSelection ? selected => HandleSelected(index, selected) : null);
        }

        public override int RowCount => 50 * DataTableTestUtils.Desserts.Count;

        public override bool IsRowCountApproximate => false;

        public override int SelectedRowCount => _selectedRows.Count;
    }
}
