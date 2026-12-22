using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/data_table.dart, data_table_theme.dart, paginated_data_table.dart
// Mirrors material-ui-src/test/data_table_test.dart, data_table_theme_test.dart, paginated_data_table_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class DataTableSortIconDartParityTests : IDisposable
{
    public DataTableSortIconDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    private static Widget BuildTable(
        DataTableSortIconBuilder? sortIconBuilder = null,
        DataTableThemeData? themeData = null,
        int? sortColumnIndex = 0,
        bool sortAscending = true)
    {
        Widget table = new DataTable(
            sortColumnIndex: sortColumnIndex,
            sortAscending: sortAscending,
            sortIconBuilder: sortIconBuilder,
            columns:
            [
                new DataColumn(new Text("Name"), onSort: (_, _) => { }),
                new DataColumn(new Text("Calories"), onSort: (_, _) => { }),
            ],
            rows:
            [
                new DataRow([new DataCell(new Text("Frozen yogurt")), new DataCell(new Text("159"))]),
                new DataRow([new DataCell(new Text("Eclair")), new DataCell(new Text("262"))]),
            ]);

        return new MaterialApp(
            home: new MaterialWidget(
                child: themeData is not null ? new DataTableTheme(data: themeData, child: table) : table));
    }

    // Flutter: 'DataTable custom sortIconBuilder test'
    [Fact]
    public void DataTableCustomSortIconBuilder()
    {
        using FrameworkDartTester tester = CreateTester();

        // Default (null sortIconBuilder): uses standard Icon(Icons.ArrowUpward).
        tester.PumpWidget(BuildTable());
        Finds.NWidgets(
            Find.Descendant(of: Find.ByType<DataTable>(), matching: Find.ByIcon(Icons.ArrowUpward)),
            2);

        DataTableSortIconBuilder direction =
            (_, visible, ascending) => new Text(visible ? ascending ? "ASC" : "DESC" : "INACTIVE");

        // Custom sortIconBuilder on DataTable.
        tester.PumpWidget(BuildTable(sortIconBuilder: direction));
        Finds.OneWidget(Find.Text("ASC"));
        Finds.OneWidget(Find.Text("INACTIVE"));

        // Verify sortAscending = false passes ascending = false.
        tester.PumpWidget(BuildTable(sortAscending: false, sortIconBuilder: direction));
        Finds.OneWidget(Find.Text("DESC"));
        Finds.OneWidget(Find.Text("INACTIVE"));

        // Verify sorted column index change passes updated visible flags.
        tester.PumpWidget(BuildTable(
            sortColumnIndex: 1,
            sortIconBuilder: (_, visible, _) => new Text(visible ? "SORTED_COL1" : "UNSORTED_COL0")));
        Finds.OneWidget(Find.Text("SORTED_COL1"));
        Finds.OneWidget(Find.Text("UNSORTED_COL0"));

        // Verify DataTableThemeData.SortIconBuilder theme resolution.
        var theme = new DataTableThemeData(sortIconBuilder: (_, _, _) => new Text("THEME_BUILDER"));
        tester.PumpWidget(BuildTable(themeData: theme));
        Finds.NWidgets(Find.Text("THEME_BUILDER"), 2);

        // Verify DataTable.SortIconBuilder overrides DataTableThemeData.SortIconBuilder.
        tester.PumpWidget(BuildTable(
            sortIconBuilder: (_, _, _) => new Text("WIDGET_BUILDER"),
            themeData: theme));
        Finds.NWidgets(Find.Text("WIDGET_BUILDER"), 2);
        Finds.Nothing(Find.Text("THEME_BUILDER"));
    }

    // Flutter: 'PaginatedDataTable custom sortIconBuilder test'
    [Fact]
    public void PaginatedDataTableCustomSortIconBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new PaginatedDataTable(
                sortColumnIndex: 0,
                sortIconBuilder: (_, visible, ascending) => new Text(
                    visible ? ascending ? "PAGINATED_ASC" : "PAGINATED_DESC" : "PAGINATED_INACTIVE"),
                header: new Text("Test Table"),
                rowsPerPage: 2,
                columns:
                [
                    new DataColumn(new Text("Name"), onSort: (_, _) => { }),
                    new DataColumn(new Text("Calories"), numeric: true),
                    new DataColumn(new Text("Generation")),
                ],
                availableRowsPerPage: [2, 4],
                source: new TestDataSource())));

        Finds.OneWidget(Find.Text("PAGINATED_ASC"));
    }

    // Flutter: 'DataTableThemeData copyWith, ==, hashCode basics' / 'DataTableThemeData defaults' and
    // `DataTableThemeData.lerp`'s discrete switch, for `sortIconBuilder`.
    [Fact]
    public void DataTableThemeDataCarriesSortIconBuilder()
    {
        Assert.Null(new DataTableThemeData().SortIconBuilder);
        DataTableSortIconBuilder first = (_, _, _) => new SizedBox();
        DataTableSortIconBuilder second = (_, _, _) => new SizedBox(width: 1.0);
        var a = new DataTableThemeData(sortIconBuilder: first);
        var b = new DataTableThemeData(sortIconBuilder: second);
        Assert.Equal(a, new DataTableThemeData().CopyWith(sortIconBuilder: first));
        Assert.NotEqual(a, b);
        Assert.Same(first, a.CopyWith(dataRowMinHeight: 10.0).SortIconBuilder);
        Assert.Same(first, DataTableThemeData.Lerp(a, b, 0.25).SortIconBuilder);
        Assert.Same(second, DataTableThemeData.Lerp(a, b, 0.75).SortIconBuilder);
    }

    private sealed class TestDataSource : DataTableSource
    {
        public override int RowCount => 4;

        public override bool IsRowCountApproximate => false;

        public override int SelectedRowCount => 0;

        public override DataRow GetRow(int index) => new(
        [
            new DataCell(new Text($"name {index}")),
            new DataCell(new Text($"{index}")),
            new DataCell(new Text("generation")),
        ]);
    }
}
