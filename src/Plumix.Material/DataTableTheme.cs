using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.Widgets;
using Plumix.UI;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/data_table_theme.dart

/// <summary>
/// Signature for a builder function that returns a widget to use as a sorting indicator icon in a
/// <see cref="DataTable"/> header cell.
/// </summary>
/// <param name="context">The context of the table that builds the header cell.</param>
/// <param name="visible">
/// Whether the sort icon should be visible (i.e. whether the column is the active sort column).
/// </param>
/// <param name="ascending">Whether the sort order is ascending.</param>
public delegate Widget DataTableSortIconBuilder(BuildContext context, bool visible, bool ascending);

public sealed partial record DataTableThemeData : IDiagnosticable
{
    public DataTableThemeData(
        Decoration? decoration = null,
        IWidgetStateProperty<Color?>? dataRowColor = null,
        double? dataRowHeight = null,
        double? dataRowMinHeight = null,
        double? dataRowMaxHeight = null,
        TextStyle? dataTextStyle = null,
        IWidgetStateProperty<Color?>? headingRowColor = null,
        double? headingRowHeight = null,
        TextStyle? headingTextStyle = null,
        double? horizontalMargin = null,
        double? columnSpacing = null,
        double? dividerThickness = null,
        double? checkboxHorizontalMargin = null,
        IWidgetStateProperty<MouseCursor?>? headingCellCursor = null,
        IWidgetStateProperty<MouseCursor?>? dataRowCursor = null,
        MainAxisAlignment? headingRowAlignment = null,
        DataTableSortIconBuilder? sortIconBuilder = null)
    {
        DebugAssertions.Assert(
            dataRowMinHeight is null || dataRowMaxHeight is null || dataRowMaxHeight >= dataRowMinHeight);
        DebugAssertions.Assert(
            dataRowHeight is null || (dataRowMinHeight is null && dataRowMaxHeight is null),
            $"dataRowHeight ({dataRowHeight}) must not be set if dataRowMinHeight ({dataRowMinHeight}) "
            + $"or dataRowMaxHeight ({dataRowMaxHeight}) are set.");
        dataRowMinHeight = dataRowHeight ?? dataRowMinHeight;
        dataRowMaxHeight = dataRowHeight ?? dataRowMaxHeight;

        Decoration = decoration;
        DataRowColor = dataRowColor;
        DataRowMinHeight = dataRowMinHeight;
        DataRowMaxHeight = dataRowMaxHeight;
        DataTextStyle = dataTextStyle;
        HeadingRowColor = headingRowColor;
        HeadingRowHeight = headingRowHeight;
        HeadingTextStyle = headingTextStyle;
        HorizontalMargin = horizontalMargin;
        ColumnSpacing = columnSpacing;
        DividerThickness = dividerThickness;
        CheckboxHorizontalMargin = checkboxHorizontalMargin;
        HeadingCellCursor = headingCellCursor;
        DataRowCursor = dataRowCursor;
        HeadingRowAlignment = headingRowAlignment;
        SortIconBuilder = sortIconBuilder;
    }

    public Decoration? Decoration { get; init; }
    public IWidgetStateProperty<Color?>? DataRowColor { get; init; }
    public double? DataRowMinHeight { get; init; }
    public double? DataRowMaxHeight { get; init; }
    public double? DataRowHeight => DataRowMinHeight == DataRowMaxHeight ? DataRowMinHeight : null;
    public TextStyle? DataTextStyle { get; init; }
    public IWidgetStateProperty<Color?>? HeadingRowColor { get; init; }
    public double? HeadingRowHeight { get; init; }
    public TextStyle? HeadingTextStyle { get; init; }
    public double? HorizontalMargin { get; init; }
    public double? ColumnSpacing { get; init; }
    public double? DividerThickness { get; init; }
    public double? CheckboxHorizontalMargin { get; init; }
    public IWidgetStateProperty<MouseCursor?>? HeadingCellCursor { get; init; }
    public IWidgetStateProperty<MouseCursor?>? DataRowCursor { get; init; }
    public MainAxisAlignment? HeadingRowAlignment { get; init; }

    /// <summary>
    /// A builder function that returns a widget to use as the sorting indicator icon for the table's
    /// header cells; see <see cref="DataTable.SortIconBuilder"/>.
    /// </summary>
    public DataTableSortIconBuilder? SortIconBuilder { get; init; }

    public DataTableThemeData CopyWith(
        Decoration? decoration = null,
        IWidgetStateProperty<Color?>? dataRowColor = null,
        double? dataRowHeight = null,
        double? dataRowMinHeight = null,
        double? dataRowMaxHeight = null,
        TextStyle? dataTextStyle = null,
        IWidgetStateProperty<Color?>? headingRowColor = null,
        double? headingRowHeight = null,
        TextStyle? headingTextStyle = null,
        double? horizontalMargin = null,
        double? columnSpacing = null,
        double? dividerThickness = null,
        double? checkboxHorizontalMargin = null,
        IWidgetStateProperty<MouseCursor?>? headingCellCursor = null,
        IWidgetStateProperty<MouseCursor?>? dataRowCursor = null,
        MainAxisAlignment? headingRowAlignment = null,
        DataTableSortIconBuilder? sortIconBuilder = null)
    {
        DebugAssertions.Assert(
            dataRowHeight is null || (dataRowMinHeight is null && dataRowMaxHeight is null),
            $"dataRowHeight ({dataRowHeight}) must not be set if dataRowMinHeight ({dataRowMinHeight}) "
            + $"or dataRowMaxHeight ({dataRowMaxHeight}) are set.");
        dataRowMinHeight = dataRowHeight ?? dataRowMinHeight;
        dataRowMaxHeight = dataRowHeight ?? dataRowMaxHeight;
        return new DataTableThemeData(
            decoration: decoration ?? Decoration,
            dataRowColor: dataRowColor ?? DataRowColor,
            dataRowMinHeight: dataRowMinHeight ?? DataRowMinHeight,
            dataRowMaxHeight: dataRowMaxHeight ?? DataRowMaxHeight,
            dataTextStyle: dataTextStyle ?? DataTextStyle,
            headingRowColor: headingRowColor ?? HeadingRowColor,
            headingRowHeight: headingRowHeight ?? HeadingRowHeight,
            headingTextStyle: headingTextStyle ?? HeadingTextStyle,
            horizontalMargin: horizontalMargin ?? HorizontalMargin,
            columnSpacing: columnSpacing ?? ColumnSpacing,
            dividerThickness: dividerThickness ?? DividerThickness,
            checkboxHorizontalMargin: checkboxHorizontalMargin ?? CheckboxHorizontalMargin,
            headingCellCursor: headingCellCursor ?? HeadingCellCursor,
            dataRowCursor: dataRowCursor ?? DataRowCursor,
            headingRowAlignment: headingRowAlignment ?? HeadingRowAlignment,
            sortIconBuilder: sortIconBuilder ?? SortIconBuilder);
    }

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new DiagnosticsProperty<Decoration?>(
            "decoration", Decoration, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "dataRowColor", DataRowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "dataRowMinHeight", DataRowMinHeight, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "dataRowMaxHeight", DataRowMaxHeight, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "dataTextStyle", DataTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "headingRowColor", HeadingRowColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "headingRowHeight", HeadingRowHeight, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "headingTextStyle", HeadingTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "horizontalMargin", HorizontalMargin, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "columnSpacing", ColumnSpacing, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "dividerThickness", DividerThickness, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty(
            "checkboxHorizontalMargin", CheckboxHorizontalMargin, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<MouseCursor?>?>(
            "headingCellCursor", HeadingCellCursor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<MouseCursor?>?>(
            "dataRowCursor", DataRowCursor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new EnumProperty<MainAxisAlignment>(
            "headingRowAlignment", HeadingRowAlignment, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(ObjectFlagProperty<DataTableSortIconBuilder>.Has("sortIconBuilder", SortIconBuilder));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class DataTableTheme : InheritedWidget
{
    public DataTableTheme(DataTableThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public DataTableThemeData Data { get; }
    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(((DataTableTheme)oldWidget).Data, Data);

    public static DataTableThemeData Of(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<DataTableTheme>()?.Data ?? Theme.Of(context).DataTableTheme;
}
