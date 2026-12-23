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

// Dart parity source: material_ui/test/data_table_theme_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DataTableThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "DataTableThemeData copyWith dataRowHeight")]
    public void DataTableThemeDataCopyWithDataRowHeight()
    {
        var themeData = new DataTableThemeData(dataRowMinHeight: 10, dataRowMaxHeight: 10);
        Assert.Equal(themeData.CopyWith(), themeData);
        Assert.Equal(
            themeData.CopyWith(dataRowHeight: 20),
            themeData.CopyWith(dataRowMinHeight: 20, dataRowMaxHeight: 20));
    }

    [Fact(DisplayName = "DataTableThemeData lerp special cases")]
    public void DataTableThemeDataLerpSpecialCases()
    {
        var data = new DataTableThemeData();
        Assert.True(ReferenceEquals(DataTableThemeData.Lerp(data, data, 0.5), data));
    }

    [DebugOnlyFact(DisplayName = "Default DataTableThemeData debugFillProperties")]
    public void DefaultDataTableThemeDataDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DataTableThemeData().DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();

        Assert.Equal(new List<string>(), description);
    }

    [DebugOnlyFact(DisplayName = "DataTableThemeData implements debugFillProperties")]
    public void DataTableThemeDataImplementsDebugFillProperties()
    {
        using FrameworkDartTester tester = CreateTester();
        var builder = new DiagnosticPropertiesBuilder();
        new DataTableThemeData(
            decoration: new BoxDecoration(Color: new Color(0xfffffff0)),
            dataRowColor: WidgetStateProperty<Color?>.ResolveWith(_ => new Color(0xfffffff1)),
            dataRowMinHeight: 41.0,
            dataRowMaxHeight: 42.0,
            dataTextStyle: new TextStyle(FontSize: 12.0),
            headingRowColor: WidgetStateProperty<Color?>.ResolveWith(_ => new Color(0xfffffff2)),
            headingRowHeight: 52.0,
            headingTextStyle: new TextStyle(FontSize: 14.0),
            horizontalMargin: 3.0,
            columnSpacing: 4.0,
            dividerThickness: 5.0,
            checkboxHorizontalMargin: 6.0,
            headingCellCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.Grab),
            dataRowCursor: new WidgetStatePropertyAll<MouseCursor?>(SystemMouseCursors.Forbidden),
            headingRowAlignment: MainAxisAlignment.Center,
            sortIconBuilder: (_, _, _) => new SizedBox()).DebugFillProperties(builder);

        List<string> description = builder.Properties.Where(
            node => !node.IsFiltered(DiagnosticLevel.Info)).Select<DiagnosticsNode, string>(
                node => node.ToString()).ToList();
        string resolver = Diagnostics.DescribeValue(WidgetStateProperty<Color?>.ResolveWith(_ => null));

        Assert.Equal($"decoration: BoxDecoration(color: {new Color(0xfffffff0)})", description[0]);
        Assert.Equal($"dataRowColor: {resolver}", description[1]);
        Assert.Equal("dataRowMinHeight: 41.0", description[2]);
        Assert.Equal("dataRowMaxHeight: 42.0", description[3]);
        Assert.Equal("dataTextStyle: TextStyle(inherit: true, size: 12.0)", description[4]);
        Assert.Equal($"headingRowColor: {resolver}", description[5]);
        Assert.Equal("headingRowHeight: 52.0", description[6]);
        Assert.Equal("headingTextStyle: TextStyle(inherit: true, size: 14.0)", description[7]);
        Assert.Equal("horizontalMargin: 3.0", description[8]);
        Assert.Equal("columnSpacing: 4.0", description[9]);
        Assert.Equal("dividerThickness: 5.0", description[10]);
        Assert.Equal("checkboxHorizontalMargin: 6.0", description[11]);
        Assert.Equal("headingCellCursor: WidgetStatePropertyAll(SystemMouseCursor(grab))", description[12]);
        Assert.Equal("dataRowCursor: WidgetStatePropertyAll(SystemMouseCursor(forbidden))", description[13]);
        Assert.Equal("headingRowAlignment: center", description[14]);
        Assert.Equal("has sortIconBuilder", description[15]);
    }

    [DebugOnlyFact(DisplayName = "DataTable is themeable")]
    public void DataTableIsThemeable()
    {
        using FrameworkDartTester tester = CreateTester();
        var decoration = new BoxDecoration(Color: new Color(0xfffffff0));
        WidgetStateProperty<Color> dataRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff1));
        double minMaxDataRowHeight = 41.0;
        var dataTextStyle = new TextStyle(FontSize: 12.5);
        WidgetStateProperty<Color> headingRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff2));
        double headingRowHeight = 52.0;
        var headingTextStyle = new TextStyle(FontSize: 14.5);
        double horizontalMargin = 3.0;
        double columnSpacing = 4.0;
        double dividerThickness = 5.0;
        WidgetStateProperty<MouseCursor> headingCellCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Grab);
        WidgetStateProperty<MouseCursor> dataRowCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Forbidden);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(
                decoration: decoration,
                dataRowColor: dataRowColor,
                dataRowMinHeight: minMaxDataRowHeight,
                dataRowMaxHeight: minMaxDataRowHeight,
                dataTextStyle: dataTextStyle,
                headingRowColor: headingRowColor,
                headingRowHeight: headingRowHeight,
                headingTextStyle: headingTextStyle,
                horizontalMargin: horizontalMargin,
                columnSpacing: columnSpacing,
                dividerThickness: dividerThickness,
                headingCellCursor: headingCellCursor,
                dataRowCursor: dataRowCursor)),
            home: new Scaffold(body: new DataTable(
                sortColumnIndex: 0,
                showCheckboxColumn: false,
                columns: [
                    new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                    new DataColumn(label: new Text("B"))
                ],
                rows: [
                    new DataRow(
                        cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))],
                        onSelectChanged: _ => { })
                ]))));

        Finder tableContainerFinder = Find.Ancestor(of: Find.ByType<Table>(), matching: Find.ByType<Container>());
        Assert.Equal(decoration, tester.WidgetList<Container>(tableContainerFinder).First().Decoration);

        TextStyle dataRowTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("Data")).Text.Style!;
        Assert.Equal(dataTextStyle.FontSize, dataRowTextStyle.FontSize);
        Assert.Equal(
            dataRowColor.Resolve(new HashSet<WidgetState>()),
            TableRowBoxDecoration(tester: tester, index: 1).Color);
        Assert.Equal(dividerThickness, TableRowBoxDecoration(tester: tester, index: 1).Border!.Top.Width);
        Assert.Equal(minMaxDataRowHeight, tester.GetSize(FindFirstContainerFor("Data")).Height);

        TextStyle headingRowTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("A")).Text.Style!;
        Assert.Equal(headingTextStyle.FontSize, headingRowTextStyle.FontSize);
        Assert.Equal(
            headingRowColor.Resolve(new HashSet<WidgetState>()),
            TableRowBoxDecoration(tester: tester, index: 0).Color);

        Assert.Equal(headingRowHeight, tester.GetSize(FindFirstContainerFor("A")).Height);
        Assert.Equal(horizontalMargin, tester.GetTopLeft(Find.Text("A")).Dx);
        Assert.Equal(
            columnSpacing,
            tester.GetTopLeft(Find.Text("Data 2")).Dx - tester.GetTopRight(Find.Text("Data")).Dx);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("A")));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Grab,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(tester.GetCenter(Find.Text("Data")));
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Forbidden,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName = "DataTable is themeable - separate test for deprecated dataRowHeight")]
    public void DataTableIsThemeableSeparateTestForDeprecatedDataRowHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double dataRowHeight = 51.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(dataRowHeight: dataRowHeight)),
            home: new Scaffold(body: new DataTable(
                sortColumnIndex: 0,
                columns: [
                    new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                    new DataColumn(label: new Text("B"))
                ],
                rows: [new DataRow(cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))])]))));

        Assert.Equal(dataRowHeight, tester.GetSize(FindFirstContainerFor("Data")).Height);
    }

    [DebugOnlyFact(DisplayName = "DataTable properties are taken over the theme values")]
    public void DataTablePropertiesAreTakenOverTheThemeValues()
    {
        using FrameworkDartTester tester = CreateTester();
        var themeDecoration = new BoxDecoration(Color: new Color(0xfffffff1));
        WidgetStateProperty<Color> themeDataRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff0));
        double minMaxThemeDataRowHeight = 50.0;
        var themeDataTextStyle = new TextStyle(FontSize: 11.5);
        WidgetStateProperty<Color> themeHeadingRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff1));
        double themeHeadingRowHeight = 51.0;
        var themeHeadingTextStyle = new TextStyle(FontSize: 13.5);
        double themeHorizontalMargin = 2.0;
        double themeColumnSpacing = 3.0;
        double themeDividerThickness = 4.0;
        WidgetStateProperty<MouseCursor> themeHeadingCellCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Copy);
        WidgetStateProperty<MouseCursor> themeDataRowCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Copy);

        var decoration = new BoxDecoration(Color: new Color(0xfffffff0));
        WidgetStateProperty<Color> dataRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff1));
        double minMaxDataRowHeight = 51.0;
        var dataTextStyle = new TextStyle(FontSize: 12.5);
        WidgetStateProperty<Color> headingRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff2));
        double headingRowHeight = 52.0;
        var headingTextStyle = new TextStyle(FontSize: 14.5);
        double horizontalMargin = 3.0;
        double columnSpacing = 4.0;
        double dividerThickness = 5.0;
        WidgetStateProperty<MouseCursor> headingCellCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Forbidden);
        WidgetStateProperty<MouseCursor> dataRowCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Forbidden);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(
                decoration: themeDecoration,
                dataRowColor: themeDataRowColor,
                dataRowMinHeight: minMaxThemeDataRowHeight,
                dataRowMaxHeight: minMaxThemeDataRowHeight,
                dataTextStyle: themeDataTextStyle,
                headingRowColor: themeHeadingRowColor,
                headingRowHeight: themeHeadingRowHeight,
                headingTextStyle: themeHeadingTextStyle,
                horizontalMargin: themeHorizontalMargin,
                columnSpacing: themeColumnSpacing,
                dividerThickness: themeDividerThickness,
                headingCellCursor: themeHeadingCellCursor,
                dataRowCursor: themeDataRowCursor)),
            home: new Scaffold(body: new DataTable(
                showCheckboxColumn: false,
                decoration: decoration,
                dataRowColor: dataRowColor,
                dataRowMinHeight: minMaxDataRowHeight,
                dataRowMaxHeight: minMaxDataRowHeight,
                dataTextStyle: dataTextStyle,
                headingRowColor: headingRowColor,
                headingRowHeight: headingRowHeight,
                headingTextStyle: headingTextStyle,
                horizontalMargin: horizontalMargin,
                columnSpacing: columnSpacing,
                dividerThickness: dividerThickness,
                sortColumnIndex: 0,
                columns: [
                    new DataColumn(label: new Text("A"), mouseCursor: headingCellCursor, onSort: (_, _) => { }),
                    new DataColumn(label: new Text("B"))
                ],
                rows: [
                    new DataRow(
                        mouseCursor: dataRowCursor,
                        onSelectChanged: _ => { },
                        cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))])
                ]))));

        Finder tableContainerFinder = Find.Ancestor(of: Find.ByType<Table>(), matching: Find.ByType<Container>());
        Assert.Equal(decoration, tester.Widget<Container>(tableContainerFinder).Decoration);

        TextStyle dataRowTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("Data")).Text.Style!;
        Assert.Equal(dataTextStyle.FontSize, dataRowTextStyle.FontSize);
        Assert.Equal(
            dataRowColor.Resolve(new HashSet<WidgetState>()),
            TableRowBoxDecoration(tester: tester, index: 1).Color);
        Assert.Equal(dividerThickness, TableRowBoxDecoration(tester: tester, index: 1).Border!.Top.Width);
        Assert.Equal(minMaxDataRowHeight, tester.GetSize(FindFirstContainerFor("Data")).Height);

        TextStyle headingRowTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("A")).Text.Style!;
        Assert.Equal(headingTextStyle.FontSize, headingRowTextStyle.FontSize);
        Assert.Equal(
            headingRowColor.Resolve(new HashSet<WidgetState>()),
            TableRowBoxDecoration(tester: tester, index: 0).Color);

        Assert.Equal(headingRowHeight, tester.GetSize(FindFirstContainerFor("A")).Height);
        Assert.Equal(horizontalMargin, tester.GetTopLeft(Find.Text("A")).Dx);
        Assert.Equal(
            columnSpacing,
            tester.GetTopLeft(Find.Text("Data 2")).Dx - tester.GetTopRight(Find.Text("Data")).Dx);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("A")));
        tester.Pump();

        Assert.Equal(
            headingCellCursor.Resolve(new HashSet<WidgetState>()),
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(tester.GetCenter(Find.Text("Data")));
        tester.Pump();

        Assert.Equal(
            dataRowCursor.Resolve(new HashSet<WidgetState>()),
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName =
        "DataTable properties are taken over the theme values - separate test for deprecated dataRowHeight")]
    public void DataTablePropertiesAreTakenOverTheThemeValuesSeparateTestForDeprecatedDataRowHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double themeDataRowHeight = 50.0;
        double dataRowHeight = 51.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(dataRowHeight: themeDataRowHeight)),
            home: new Scaffold(body: new DataTable(
                dataRowHeight: dataRowHeight,
                sortColumnIndex: 0,
                columns: [
                    new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                    new DataColumn(label: new Text("B"))
                ],
                rows: [new DataRow(cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))])]))));

        Assert.Equal(dataRowHeight, tester.GetSize(FindFirstContainerFor("Data")).Height);
    }

    [DebugOnlyFact(DisplayName = "Local DataTableTheme can override global DataTableTheme")]
    public void LocalDataTableThemeCanOverrideGlobalDataTableTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        var globalThemeDecoration = new BoxDecoration(Color: new Color(0xfffffff1));
        WidgetStateProperty<Color> globalThemeDataRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff0));
        double minMaxGlobalThemeDataRowHeight = 50.0;
        var globalThemeDataTextStyle = new TextStyle(FontSize: 11.5);
        WidgetStateProperty<Color> globalThemeHeadingRowColor = new WidgetStatePropertyAll<Color>(
            new Color(0xfffffff1));
        double globalThemeHeadingRowHeight = 51.0;
        var globalThemeHeadingTextStyle = new TextStyle(FontSize: 13.5);
        double globalThemeHorizontalMargin = 2.0;
        double globalThemeColumnSpacing = 3.0;
        double globalThemeDividerThickness = 4.0;
        WidgetStateProperty<MouseCursor> globalHeadingCellCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.AllScroll);
        WidgetStateProperty<MouseCursor> globalDataRowCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.AllScroll);

        var localThemeDecoration = new BoxDecoration(Color: new Color(0xfffffff0));
        WidgetStateProperty<Color> localThemeDataRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff1));
        double minMaxLocalThemeDataRowHeight = 51.0;
        var localThemeDataTextStyle = new TextStyle(FontSize: 12.5);
        WidgetStateProperty<Color> localThemeHeadingRowColor = new WidgetStatePropertyAll<Color>(new Color(0xfffffff2));
        double localThemeHeadingRowHeight = 52.0;
        var localThemeHeadingTextStyle = new TextStyle(FontSize: 14.5);
        double localThemeHorizontalMargin = 3.0;
        double localThemeColumnSpacing = 4.0;
        double localThemeDividerThickness = 5.0;
        WidgetStateProperty<MouseCursor> localHeadingCellCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Move);
        WidgetStateProperty<MouseCursor> localDataRowCursor = new WidgetStatePropertyAll<MouseCursor>(
            SystemMouseCursors.Move);

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(
                decoration: globalThemeDecoration,
                dataRowColor: globalThemeDataRowColor,
                dataRowMinHeight: minMaxGlobalThemeDataRowHeight,
                dataRowMaxHeight: minMaxGlobalThemeDataRowHeight,
                dataTextStyle: globalThemeDataTextStyle,
                headingRowColor: globalThemeHeadingRowColor,
                headingRowHeight: globalThemeHeadingRowHeight,
                headingTextStyle: globalThemeHeadingTextStyle,
                horizontalMargin: globalThemeHorizontalMargin,
                columnSpacing: globalThemeColumnSpacing,
                dividerThickness: globalThemeDividerThickness,
                headingCellCursor: globalHeadingCellCursor,
                dataRowCursor: globalDataRowCursor)),
            home: new Scaffold(body: new DataTableTheme(
                data: new DataTableThemeData(
                    decoration: localThemeDecoration,
                    dataRowColor: localThemeDataRowColor,
                    dataRowMinHeight: minMaxLocalThemeDataRowHeight,
                    dataRowMaxHeight: minMaxLocalThemeDataRowHeight,
                    dataTextStyle: localThemeDataTextStyle,
                    headingRowColor: localThemeHeadingRowColor,
                    headingRowHeight: localThemeHeadingRowHeight,
                    headingTextStyle: localThemeHeadingTextStyle,
                    horizontalMargin: localThemeHorizontalMargin,
                    columnSpacing: localThemeColumnSpacing,
                    dividerThickness: localThemeDividerThickness,
                    headingCellCursor: localHeadingCellCursor,
                    dataRowCursor: localDataRowCursor),
                child: new DataTable(
                    showCheckboxColumn: false,
                    sortColumnIndex: 0,
                    columns: [
                        new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                        new DataColumn(label: new Text("B"))
                    ],
                    rows: [
                        new DataRow(
                            onSelectChanged: _ => { },
                            cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))])
                    ])))));

        Finder tableContainerFinder = Find.Ancestor(of: Find.ByType<Table>(), matching: Find.ByType<Container>());
        Assert.Equal(localThemeDecoration, tester.WidgetList<Container>(tableContainerFinder).First().Decoration);

        TextStyle dataRowTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("Data")).Text.Style!;
        Assert.Equal(localThemeDataTextStyle.FontSize, dataRowTextStyle.FontSize);
        Assert.Equal(
            localThemeDataRowColor.Resolve(new HashSet<WidgetState>()),
            TableRowBoxDecoration(tester: tester, index: 1).Color);
        Assert.Equal(localThemeDividerThickness, TableRowBoxDecoration(tester: tester, index: 1).Border!.Top.Width);
        Assert.Equal(minMaxLocalThemeDataRowHeight, tester.GetSize(FindFirstContainerFor("Data")).Height);

        TextStyle headingRowTextStyle = tester.RenderObject<RenderParagraph>(Find.Text("A")).Text.Style!;
        Assert.Equal(localThemeHeadingTextStyle.FontSize, headingRowTextStyle.FontSize);
        Assert.Equal(
            localThemeHeadingRowColor.Resolve(new HashSet<WidgetState>()),
            TableRowBoxDecoration(tester: tester, index: 0).Color);

        Assert.Equal(localThemeHeadingRowHeight, tester.GetSize(FindFirstContainerFor("A")).Height);
        Assert.Equal(localThemeHorizontalMargin, tester.GetTopLeft(Find.Text("A")).Dx);
        Assert.Equal(
            localThemeColumnSpacing,
            tester.GetTopLeft(Find.Text("Data 2")).Dx - tester.GetTopRight(Find.Text("Data")).Dx);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.Text("A")));
        tester.Pump();

        Assert.Equal(
            localHeadingCellCursor.Resolve(new HashSet<WidgetState>()),
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));

        gesture.MoveTo(tester.GetCenter(Find.Text("Data")));
        tester.Pump();

        Assert.Equal(
            localDataRowCursor.Resolve(new HashSet<WidgetState>()),
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer));
    }

    [Fact(DisplayName =
        "Local DataTableTheme can override global DataTableTheme - separate test for deprecated dataRowHeight")]
    public void LocalDataTableThemeCanOverrideGlobalDataTableThemeSeparateTestForDeprecatedDataRowHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        double globalThemeDataRowHeight = 50.0;
        double localThemeDataRowHeight = 51.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(dataTableTheme: new DataTableThemeData(dataRowHeight: globalThemeDataRowHeight)),
            home: new Scaffold(body: new DataTableTheme(
                data: new DataTableThemeData(dataRowHeight: localThemeDataRowHeight),
                child: new DataTable(
                    sortColumnIndex: 0,
                    columns: [
                        new DataColumn(label: new Text("A"), onSort: (_, _) => { }),
                        new DataColumn(label: new Text("B"))
                    ],
                    rows: [
                        new DataRow(cells: [new DataCell(new Text("Data")), new DataCell(new Text("Data 2"))])
                    ])))));

        Assert.Equal(localThemeDataRowHeight, tester.GetSize(FindFirstContainerFor("Data")).Height);
    }

    // This is a regression test for https://github.com/flutter/flutter/issues/143340.
    [Fact(DisplayName = "DataColumn label can be centered with DataTableTheme.headingRowAlignment")]
    public void DataColumnLabelCanBeCenteredWithDataTableThemeHeadingRowAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        double horizontalMargin = 24.0;

        Widget BuildTable(MainAxisAlignment? headingRowAlignment = null, bool sortEnabled = false)
        {
            return new MaterialApp(
                theme: new ThemeData(dataTableTheme: new DataTableThemeData(headingRowAlignment: headingRowAlignment)),
                home: new Material.Material(child: new DataTable(
                    columns: [new DataColumn(onSort: sortEnabled ? (_, _) => { } : null, label: new Text("Header"))],
                    rows: [new DataRow(cells: [new DataCell(new Text("Data"))])])));
        }

        // Test mainAxisAlignment without sort arrow.
        tester.PumpWidget(BuildTable());

        Offset headerTopLeft = tester.GetTopLeft(Find.Text("Header"));
        Assert.Equal(horizontalMargin, headerTopLeft.Dx);

        // Test mainAxisAlignment.center without sort arrow.
        tester.PumpWidget(BuildTable(headingRowAlignment: MainAxisAlignment.Center));
        tester.PumpAndSettle();

        Offset headerCenter = tester.GetCenter(Find.Text("Header"));
        Assert.Equal(400.0, headerCenter.Dx);

        // Test mainAxisAlignment with sort arrow.
        tester.PumpWidget(BuildTable(sortEnabled: true));
        tester.PumpAndSettle();

        headerTopLeft = tester.GetTopLeft(Find.Text("Header"));
        Assert.Equal(horizontalMargin, headerTopLeft.Dx);

        // Test mainAxisAlignment.center with sort arrow.
        tester.PumpWidget(BuildTable(headingRowAlignment: MainAxisAlignment.Center, sortEnabled: true));
        tester.PumpAndSettle();

        headerCenter = tester.GetCenter(Find.Text("Header"));
        Assert.Equal(400.0, headerCenter.Dx);
    }

    private static BoxDecoration TableRowBoxDecoration(FrameworkDartTester tester, int index)
    {
        Table table = tester.Widget<Table>(Find.ByType<Table>());
        TableRow tableRow = table.Children[index];
        return ((BoxDecoration)tableRow.Decoration!);
    }

    private static Finder FindFirstContainerFor(string text) => Find.WidgetWithText<Container>(text).First;

    [Fact(DisplayName = "DataTableThemeData copyWith, ==, hashCode basics")]
    public void DataTableThemeDataCopyWithHashCodeBasics()
    {
        Assert.Equal(new DataTableThemeData().CopyWith(), new DataTableThemeData());
        Assert.Equal(new DataTableThemeData().CopyWith().GetHashCode(), new DataTableThemeData().GetHashCode());
    }
}
