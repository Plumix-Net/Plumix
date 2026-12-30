using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/data_table.dart

public delegate void DataColumnSortCallback(int columnIndex, bool ascending);

public sealed record DataColumn
{
    public DataColumn(
        Widget label,
        TableColumnWidth? columnWidth = null,
        string? tooltip = null,
        bool numeric = false,
        DataColumnSortCallback? onSort = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null,
        MainAxisAlignment? headingRowAlignment = null)
    {
        Label = label ?? throw new ArgumentNullException(nameof(label));
        ColumnWidth = columnWidth;
        Tooltip = tooltip;
        Numeric = numeric;
        OnSort = onSort;
        MouseCursor = mouseCursor;
        HeadingRowAlignment = headingRowAlignment;
    }

    public Widget Label { get; }
    public TableColumnWidth? ColumnWidth { get; }
    public string? Tooltip { get; }
    public bool Numeric { get; }
    public DataColumnSortCallback? OnSort { get; }
    public IWidgetStateProperty<MouseCursor?>? MouseCursor { get; }
    public MainAxisAlignment? HeadingRowAlignment { get; }
}

public sealed record DataRow
{
    public DataRow(
        IReadOnlyList<DataCell> cells,
        LocalKey? key = null,
        bool selected = false,
        Action<bool?>? onSelectChanged = null,
        Action? onLongPress = null,
        Action<bool>? onHover = null,
        IWidgetStateProperty<Color?>? color = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null)
    {
        Cells = cells ?? throw new ArgumentNullException(nameof(cells));
        Key = key;
        Selected = selected;
        OnSelectChanged = onSelectChanged;
        OnLongPress = onLongPress;
        OnHover = onHover;
        Color = color;
        MouseCursor = mouseCursor;
    }

    public static DataRow ByIndex(
        IReadOnlyList<DataCell> cells,
        int? index = null,
        bool selected = false,
        Action<bool?>? onSelectChanged = null,
        Action? onLongPress = null,
        Action<bool>? onHover = null,
        IWidgetStateProperty<Color?>? color = null,
        IWidgetStateProperty<MouseCursor?>? mouseCursor = null) => new(
            cells,
            key: new ValueKey<int?>(index),
            selected: selected,
            onSelectChanged: onSelectChanged,
            onLongPress: onLongPress,
            onHover: onHover,
            color: color,
            mouseCursor: mouseCursor);

    public LocalKey? Key { get; }
    public bool Selected { get; }
    public Action<bool?>? OnSelectChanged { get; }
    public Action? OnLongPress { get; }
    public Action<bool>? OnHover { get; }
    public IReadOnlyList<DataCell> Cells { get; }
    public IWidgetStateProperty<Color?>? Color { get; }
    public IWidgetStateProperty<MouseCursor?>? MouseCursor { get; }
}

public sealed record DataCell
{
    public DataCell(
        Widget child,
        bool placeholder = false,
        bool showEditIcon = false,
        Action? onTap = null,
        Action? onLongPress = null,
        Action<TapDownDetails>? onTapDown = null,
        Action? onDoubleTap = null,
        Action? onTapCancel = null)
    {
        Child = child ?? throw new ArgumentNullException(nameof(child));
        Placeholder = placeholder;
        ShowEditIcon = showEditIcon;
        OnTap = onTap;
        OnLongPress = onLongPress;
        OnTapDown = onTapDown;
        OnDoubleTap = onDoubleTap;
        OnTapCancel = onTapCancel;
    }

    public static DataCell Empty { get; } = new(new SizedBox());
    public Widget Child { get; }
    public bool Placeholder { get; }
    public bool ShowEditIcon { get; }
    public Action? OnTap { get; }
    public Action? OnDoubleTap { get; }
    public Action? OnLongPress { get; }
    public Action<TapDownDetails>? OnTapDown { get; }
    public Action? OnTapCancel { get; }
    internal bool IsInteractive => OnTap is not null || OnDoubleTap is not null || OnLongPress is not null || OnTapDown is not null || OnTapCancel is not null;
}

public class DataTable : StatelessWidget
{
    private static readonly LocalKey HeadingRowKey = new UniqueKey();

    public DataTable(
        IReadOnlyList<DataColumn> columns,
        IReadOnlyList<DataRow> rows,
        int? sortColumnIndex = null,
        bool sortAscending = true,
        Action<bool?>? onSelectAll = null,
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
        bool showCheckboxColumn = true,
        bool showBottomBorder = false,
        double? dividerThickness = null,
        double? checkboxHorizontalMargin = null,
        TableBorder? border = null,
        Clip clipBehavior = Clip.None,
        DataTableSortIconBuilder? sortIconBuilder = null,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        DebugAssertions.Assert(columns.Count > 0);
        DebugAssertions.Assert(sortColumnIndex is null || (sortColumnIndex >= 0 && sortColumnIndex < columns.Count));
        DebugAssertions.Assert(
            rows.All(row => row.Cells.Count == columns.Count),
            $"All rows must have the same number of cells as there are header cells ({columns.Count})");
        DebugAssertions.Assert(dividerThickness is null || dividerThickness >= 0);
        DebugAssertions.Assert(
            dataRowMinHeight is null || dataRowMaxHeight is null || dataRowMaxHeight >= dataRowMinHeight);
        DebugAssertions.Assert(
            dataRowHeight is null || (dataRowMinHeight is null && dataRowMaxHeight is null),
            $"dataRowHeight ({dataRowHeight}) must not be set if dataRowMinHeight ({dataRowMinHeight}) "
            + $"or dataRowMaxHeight ({dataRowMaxHeight}) are set.");
        dataRowMinHeight = dataRowHeight ?? dataRowMinHeight;
        dataRowMaxHeight = dataRowHeight ?? dataRowMaxHeight;

        Columns = columns;
        Rows = rows;
        SortColumnIndex = sortColumnIndex;
        SortAscending = sortAscending;
        OnSelectAll = onSelectAll;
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
        ShowCheckboxColumn = showCheckboxColumn;
        ShowBottomBorder = showBottomBorder;
        DividerThickness = dividerThickness;
        CheckboxHorizontalMargin = checkboxHorizontalMargin;
        Border = border;
        ClipBehavior = clipBehavior;
        SortIconBuilder = sortIconBuilder;
    }

    public IReadOnlyList<DataColumn> Columns { get; }
    public IReadOnlyList<DataRow> Rows { get; }
    public int? SortColumnIndex { get; }
    public bool SortAscending { get; }
    public Action<bool?>? OnSelectAll { get; }
    public Decoration? Decoration { get; }
    public IWidgetStateProperty<Color?>? DataRowColor { get; }
    public double? DataRowMinHeight { get; }
    public double? DataRowMaxHeight { get; }
    public double? DataRowHeight => DataRowMinHeight == DataRowMaxHeight ? DataRowMinHeight : null;
    public TextStyle? DataTextStyle { get; }
    public IWidgetStateProperty<Color?>? HeadingRowColor { get; }
    public double? HeadingRowHeight { get; }
    public TextStyle? HeadingTextStyle { get; }
    public double? HorizontalMargin { get; }
    public double? ColumnSpacing { get; }
    public bool ShowCheckboxColumn { get; }
    public bool ShowBottomBorder { get; }
    public double? DividerThickness { get; }
    public double? CheckboxHorizontalMargin { get; }
    public TableBorder? Border { get; }
    public Clip ClipBehavior { get; }

    /// <summary>
    /// A builder function that returns a widget to use as the sorting indicator icon for the table's
    /// header cells.
    /// </summary>
    /// <remarks>
    /// When providing a custom sort icon via this builder, the default sort arrow's automatic rotation and
    /// opacity transitions are omitted. To achieve animated transitions for custom icons, wrap the
    /// returned widget in explicit transition widgets such as <see cref="AnimatedRotation"/> or
    /// <see cref="AnimatedOpacity"/>.
    /// <para>
    /// Custom icons should target a size of approximately 18.0 logical pixels or be wrapped in a
    /// fixed-size container to maintain visually balanced header labels. For columns whose heading is
    /// centered, <see cref="DataTable"/> adds a leading spacer to mirror the space occupied by the sort
    /// icon and its padding, ensuring centered column labels remain properly aligned.
    /// </para>
    /// <para>
    /// If null, <see cref="DataTableThemeData.SortIconBuilder"/> is used. If that is also null, the
    /// default Material design sort arrow animation is used.
    /// </para>
    /// </remarks>
    public DataTableSortIconBuilder? SortIconBuilder { get; }

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context);
        DataTableThemeData dataTableTheme = DataTableTheme.Of(context);
        DataTableThemeData globalDataTableTheme = theme.DataTableTheme;
        TextDirection textDirection = Directionality.Of(context);
        double horizontalMargin = HorizontalMargin
                                  ?? dataTableTheme.HorizontalMargin
                                  ?? globalDataTableTheme.HorizontalMargin
                                  ?? 24.0;
        double columnSpacing = ColumnSpacing
                               ?? dataTableTheme.ColumnSpacing
                               ?? globalDataTableTheme.ColumnSpacing
                               ?? 56.0;
        double checkboxMarginStart = CheckboxHorizontalMargin
                                     ?? dataTableTheme.CheckboxHorizontalMargin
                                     ?? globalDataTableTheme.CheckboxHorizontalMargin
                                     ?? horizontalMargin;
        double checkboxMarginEnd = CheckboxHorizontalMargin
                                   ?? dataTableTheme.CheckboxHorizontalMargin
                                   ?? globalDataTableTheme.CheckboxHorizontalMargin
                                   ?? horizontalMargin / 2.0;
        double headingHeight = HeadingRowHeight
                               ?? dataTableTheme.HeadingRowHeight
                               ?? globalDataTableTheme.HeadingRowHeight
                               ?? 56.0;
        double dataMinHeight = DataRowMinHeight
                               ?? dataTableTheme.DataRowMinHeight
                               ?? globalDataTableTheme.DataRowMinHeight
                               ?? 48.0;
        double dataMaxHeight = DataRowMaxHeight
                               ?? dataTableTheme.DataRowMaxHeight
                               ?? globalDataTableTheme.DataRowMaxHeight
                               ?? 48.0;
        TextStyle headingStyle = HeadingTextStyle
                                 ?? dataTableTheme.HeadingTextStyle
                                 ?? globalDataTableTheme.HeadingTextStyle
                                 ?? theme.TextTheme.TitleSmall!;
        TextStyle dataStyle = DataTextStyle
                              ?? dataTableTheme.DataTextStyle
                              ?? globalDataTableTheme.DataTextStyle
                              ?? theme.TextTheme.BodyMedium!;
        IWidgetStateProperty<Color?>? effectiveDataRowColor = DataRowColor
                                                                ?? dataTableTheme.DataRowColor
                                                                ?? globalDataTableTheme.DataRowColor;
        IWidgetStateProperty<Color?>? effectiveHeadingRowColor = HeadingRowColor
                                                                   ?? dataTableTheme.HeadingRowColor
                                                                   ?? globalDataTableTheme.HeadingRowColor;
        bool anySelectable = Rows.Any(row => row.OnSelectChanged is not null);
        bool displayCheckbox = ShowCheckboxColumn && anySelectable;
        var selectableRows = Rows.Where(row => row.OnSelectChanged is not null).ToArray();
        int selectedRows = selectableRows.Count(row => row.Selected);
        bool allChecked = displayCheckbox && selectedRows == selectableRows.Length;
        bool someChecked = displayCheckbox && selectedRows > 0 && !allChecked;
        var textColumns = Columns
            .Select((column, index) => (column, index))
            .Where(pair => !pair.column.Numeric)
            .ToArray();
        int? onlyTextColumn = textColumns.Length == 1 ? textColumns[0].index : (int?)null;
        var tableRows = new List<TableRow>();
        double dividerThickness = DividerThickness
                                  ?? dataTableTheme.DividerThickness
                                  ?? globalDataTableTheme.DividerThickness
                                  ?? 1.0;
        BorderSide divider = Divider.CreateBorderSide(context, width: dividerThickness);

        var headingChildren = new List<Widget>();
        if (displayCheckbox)
        {
            headingChildren.Add(BuildCheckbox(
                context: context,
                value: someChecked ? null : allChecked,
                tristate: true,
                onRowTap: null,
                onChanged: value => HandleSelectAll(value, someChecked)));
        }
        for (int columnIndex = 0; columnIndex < Columns.Count; columnIndex++)
        {
            EdgeInsetsGeometry padding = ResolveCellPadding(
                columnIndex,
                displayCheckbox,
                horizontalMargin,
                columnSpacing);
            headingChildren.Add(BuildHeadingCell(
                context,
                Columns[columnIndex],
                columnIndex,
                padding,
                headingHeight,
                headingStyle,
                dataTableTheme,
                effectiveHeadingRowColor,
                textDirection));
        }
        Color? headingColor = effectiveHeadingRowColor?.Resolve(new HashSet<WidgetState>());
        var headingBorder = ShowBottomBorder
            ? new Plumix.Rendering.Border(bottom: divider)
            : null;
        tableRows.Add(new TableRow(
            headingChildren,
            key: HeadingRowKey,
            decoration: new BoxDecoration(Color: headingColor, Border: headingBorder)));

        foreach (var row in Rows)
        {
            var children = new List<Widget>();
            var colorStates = new HashSet<WidgetState>();
            if (row.Selected)
            {
                colorStates.Add(WidgetState.Selected);
            }

            if (anySelectable && row.OnSelectChanged is null)
            {
                colorStates.Add(WidgetState.Disabled);
            }

            IReadOnlySet<WidgetState> cursorStates = row.Selected
                ? new HashSet<WidgetState> { WidgetState.Selected }
                : new HashSet<WidgetState>();
            if (displayCheckbox)
            {
                children.Add(BuildCheckbox(
                    context: context,
                    value: row.Selected,
                    tristate: false,
                    onRowTap: row.OnSelectChanged is null
                        ? null
                        : () => row.OnSelectChanged(!row.Selected),
                    onChanged: row.OnSelectChanged,
                    overlayColor: row.Color ?? effectiveDataRowColor,
                    mouseCursor: row.MouseCursor?.Resolve(cursorStates)
                                 ?? dataTableTheme.DataRowCursor?.Resolve(cursorStates)));
            }
            for (int columnIndex = 0; columnIndex < Columns.Count; columnIndex++)
            {
                children.Add(BuildDataCell(
                    context,
                    Columns[columnIndex],
                    row,
                    row.Cells[columnIndex],
                    ResolveCellPadding(columnIndex, displayCheckbox, horizontalMargin, columnSpacing),
                    dataMinHeight,
                    dataMaxHeight,
                    dataStyle,
                    row.Color ?? effectiveDataRowColor,
                    row.MouseCursor?.Resolve(cursorStates)
                    ?? dataTableTheme.DataRowCursor?.Resolve(cursorStates),
                    textDirection));
            }
            Color? rowColor = (row.Color ?? effectiveDataRowColor)?.Resolve(colorStates)
                              ?? (row.Selected ? WithOpacity(theme.ColorScheme.Primary, 0.08) : null);
            var rowBorder = ShowBottomBorder
                ? new Plumix.Rendering.Border(bottom: divider)
                : new Plumix.Rendering.Border(top: divider);
            tableRows.Add(new TableRow(
                children,
                row.Key,
                new BoxDecoration(Color: rowColor, Border: rowBorder)));
        }

        var widths = new Dictionary<int, TableColumnWidth>();
        int displayIndex = 0;
        if (displayCheckbox)
        {
            widths[displayIndex++] = new FixedColumnWidth(
                checkboxMarginStart + Checkbox.Width + checkboxMarginEnd);
        }
        for (int columnIndex = 0; columnIndex < Columns.Count; columnIndex++)
        {
            widths[displayIndex++] = Columns[columnIndex].ColumnWidth
                                     ?? (columnIndex == onlyTextColumn
                                         ? new IntrinsicColumnWidth(1.0)
                                         : new IntrinsicColumnWidth());
        }

        Widget table = new Table(
            children: tableRows,
            columnWidths: widths,
            border: Border,
            defaultVerticalAlignment: TableCellVerticalAlignment.Middle);
        Widget material = new Material(
            type: MaterialType.Transparency,
            borderRadius: Border?.BorderRadius,
            clipBehavior: ClipBehavior,
            child: table);
        Decoration? decoration = Decoration
                                 ?? dataTableTheme.Decoration
                                 ?? globalDataTableTheme.Decoration;
        return new Container(decoration: decoration, child: material);
    }

    private Widget BuildHeadingCell(
        BuildContext context,
        DataColumn column,
        int columnIndex,
        EdgeInsetsGeometry padding,
        double height,
        TextStyle style,
        DataTableThemeData tableTheme,
        IWidgetStateProperty<Color?>? overlayColor,
        TextDirection textDirection)
    {
        bool sorted = SortColumnIndex == columnIndex;
        MainAxisAlignment alignment = column.HeadingRowAlignment
                                      ?? tableTheme.HeadingRowAlignment
                                      ?? MainAxisAlignment.Start;
        var content = new List<Widget>();
        if (alignment == MainAxisAlignment.Center && column.OnSort is not null)
        {
            content.Add(new SizedBox(width: 18.0));
        }
        content.Add(column.Label);
        if (column.OnSort is not null)
        {
            DataTableSortIconBuilder? effectiveSortIconBuilder = SortIconBuilder ?? tableTheme.SortIconBuilder;
            content.Add(effectiveSortIconBuilder != null
                ? effectiveSortIconBuilder(context, sorted, SortAscending)
                : new SortArrow(
                    visible: sorted,
                    up: sorted ? SortAscending : null,
                    duration: TimeSpan.FromMilliseconds(150)));
            content.Add(new SizedBox(width: 2.0));
        }
        Widget label = new Semantics(
            role: SemanticsRole.ColumnHeader,
            child: new Row(
                mainAxisAlignment: alignment,
                textDirection: column.Numeric ? TextDirection.Rtl : null,
                children: content));
        TextStyle effectiveStyle = DefaultTextStyle.Of(context).Style.Merge(style);
        Alignment cellAlignment = column.Numeric
            ? Alignment.CenterRight
            : textDirection == TextDirection.Rtl
                ? Alignment.CenterRight
                : Alignment.CenterLeft;
        label = new Container(
            height: height,
            padding: padding,
            alignment: cellAlignment,
            child: new AnimatedDefaultTextStyle(
                child: label,
                style: effectiveStyle,
                softWrap: false,
                duration: TimeSpan.FromMilliseconds(150)));
        if (column.Tooltip is not null)
        {
            label = new Tooltip(column.Tooltip, child: label);
        }
        IReadOnlySet<WidgetState> states = column.OnSort is null
            ? new HashSet<WidgetState> { WidgetState.Disabled }
            : new HashSet<WidgetState>();
        Widget inkWell = new InkWell(
            onTap: column.OnSort is null
                ? null
                : () => column.OnSort(columnIndex, SortColumnIndex != columnIndex || !SortAscending),
            overlayColor: overlayColor,
            mouseCursor: column.MouseCursor?.Resolve(states) ?? tableTheme.HeadingCellCursor?.Resolve(states),
            child: label);
        return inkWell;
    }

    private static Widget BuildDataCell(
        BuildContext context,
        DataColumn column,
        DataRow row,
        DataCell cell,
        EdgeInsetsGeometry padding,
        double minHeight,
        double maxHeight,
        TextStyle style,
        IWidgetStateProperty<Color?>? overlayColor,
        MouseCursor? cursor,
        TextDirection textDirection)
    {
        Widget label = cell.Child;
        if (cell.ShowEditIcon)
        {
            label = new Row(
                textDirection: column.Numeric ? TextDirection.Rtl : null,
                children: [new Expanded(label), new Icon(Icons.Edit, size: 18.0)]);
        }
        TextStyle effectiveStyle = DefaultTextStyle.Of(context).Style.Merge(style);
        if (cell.Placeholder && style.Color != null)
        {
            effectiveStyle = effectiveStyle.CopyWith(color: WithOpacity(style.Color!, 0.60));
        }
        Alignment cellAlignment = column.Numeric
            ? Alignment.CenterRight
            : textDirection == TextDirection.Rtl
                ? Alignment.CenterRight
                : Alignment.CenterLeft;
        label = new Container(
            constraints: new BoxConstraints(MinHeight: minHeight, MaxHeight: maxHeight),
            padding: padding,
            alignment: cellAlignment,
            child: new DefaultTextStyle(effectiveStyle, new DropdownButtonHideUnderline(label)));

        if (cell.IsInteractive)
        {
            label = new InkWell(
                onTap: cell.OnTap,
                onDoubleTap: cell.OnDoubleTap,
                onTapDown: cell.OnTapDown,
                onTapCancel: cell.OnTapCancel,
                onLongPress: cell.OnLongPress,
                overlayColor: overlayColor,
                child: label);
        }
        else if (row.OnSelectChanged is not null
                 || row.OnLongPress is not null
                 || row.OnHover is not null)
        {
            label = new TableRowInkWell(
                onTap: row.OnSelectChanged is null ? null : () => row.OnSelectChanged(!row.Selected),
                onLongPress: row.OnLongPress,
                onHover: row.OnHover,
                overlayColor: overlayColor,
                mouseCursor: cursor,
                hoverDuration: RowHighlightDuration,
                child: label);
        }

        return new TableCell(label);
    }

    // The duration of the hover and focus highlight animations of a data row.
    //
    // Every cell of a row has its own TableRowInkWell, and each of them highlights the entire row. Animating those
    // highlights would cross-fade two overlapping highlights whenever the pointer or the focus moves between cells of
    // the same row, which momentarily dims the row and makes it flicker.
    private static readonly TimeSpan RowHighlightDuration = TimeSpan.Zero;

    private TableCell BuildCheckbox(
        BuildContext context,
        bool? value,
        bool tristate,
        Action? onRowTap,
        Action<bool?>? onChanged,
        IWidgetStateProperty<Color?>? overlayColor = null,
        MouseCursor? mouseCursor = null)
    {
        ThemeData theme = Theme.Of(context);
        double horizontalMargin = HorizontalMargin
                                  ?? theme.DataTableTheme.HorizontalMargin
                                  ?? 24.0;
        double horizontalStart = CheckboxHorizontalMargin
                                 ?? theme.DataTableTheme.CheckboxHorizontalMargin
                                 ?? horizontalMargin;
        double horizontalEnd = CheckboxHorizontalMargin
                               ?? theme.DataTableTheme.CheckboxHorizontalMargin
                               ?? horizontalMargin / 2.0;
        Widget contents = new Semantics(
            container: true,
            child: new Padding(
                EdgeInsetsGeometry.Directional(start: horizontalStart, end: horizontalEnd),
                new Center(child: new Checkbox(value, onChanged, tristate: tristate))));
        if (onRowTap is not null)
        {
            contents = new TableRowInkWell(
                onTap: onRowTap,
                overlayColor: overlayColor,
                mouseCursor: mouseCursor,
                hoverDuration: RowHighlightDuration,
                child: contents);
        }

        return new TableCell(contents, TableCellVerticalAlignment.Fill);
    }

    private void HandleSelectAll(bool? value, bool someChecked)
    {
        bool effective = someChecked || (value ?? false);
        if (OnSelectAll is not null)
        {
            OnSelectAll(effective);
            return;
        }
        foreach (var row in Rows)
        {
            if (row.OnSelectChanged is not null && row.Selected != effective) row.OnSelectChanged(effective);
        }
    }

    private EdgeInsetsGeometry ResolveCellPadding(
        int index,
        bool hasCheckbox,
        double horizontalMargin,
        double columnSpacing)
    {
        double start = index switch
        {
            0 when hasCheckbox && CheckboxHorizontalMargin is null => horizontalMargin / 2,
            0 => horizontalMargin,
            _ => columnSpacing / 2,
        };
        double end = index == Columns.Count - 1 ? horizontalMargin : columnSpacing / 2;
        return EdgeInsetsGeometry.Directional(start: start, end: end);
    }

    private static Color WithOpacity(Color color, double opacity) => color.WithOpacity(opacity);

    private sealed class SortArrow : StatefulWidget
    {
        public SortArrow(bool visible, bool? up, TimeSpan duration)
        {
            Visible = visible;
            Up = up;
            Duration = duration;
        }

        public bool Visible { get; }

        public bool? Up { get; }

        public TimeSpan Duration { get; }

        public override State CreateState() => new SortArrowState();

        private sealed class SortArrowState : State<SortArrow>
        {
            private AnimationController? _opacityController;
            private AnimationController? _orientationController;
            private double _orientationOffset;
            private bool? _up;

            private SortArrow CurrentWidget => (SortArrow)StateWidget;

            public override void InitState()
            {
                _up = CurrentWidget.Up;
                _opacityController = new AnimationController(duration: CurrentWidget.Duration, vsync: this);
                _opacityController.SetValue(CurrentWidget.Visible ? 1.0 : 0.0);
                _opacityController.Changed += HandleChanged;
                _orientationController = new AnimationController(duration: CurrentWidget.Duration, vsync: this);
                _orientationController.Changed += HandleChanged;
                _orientationController.Completed += HandleOrientationCompleted;
                if (CurrentWidget.Visible)
                {
                    _orientationOffset = CurrentWidget.Up == true ? 0.0 : Math.PI;
                }
            }

            public override void DidUpdateWidget(SortArrow oldWidget)
            {
                var oldArrow = (SortArrow)oldWidget;
                _opacityController!.Duration = CurrentWidget.Duration;
                _orientationController!.Duration = CurrentWidget.Duration;
                bool skipArrow = false;
                bool? newUp = CurrentWidget.Up ?? _up;
                if (oldArrow.Visible != CurrentWidget.Visible)
                {
                    if (CurrentWidget.Visible
                        && _opacityController.Status == AnimationStatus.Dismissed)
                    {
                        _orientationController.Stop();
                        _orientationController.SetValue(0.0);
                        _orientationOffset = newUp == true ? 0.0 : Math.PI;
                        skipArrow = true;
                    }

                    if (CurrentWidget.Visible)
                    {
                        _opacityController.Forward();
                    }
                    else
                    {
                        _opacityController.Reverse();
                    }
                }

                if (_up != newUp && !skipArrow)
                {
                    if (_orientationController.Status == AnimationStatus.Dismissed)
                    {
                        _orientationController.Forward();
                    }
                    else
                    {
                        _orientationController.Reverse();
                    }
                }
                _up = newUp;
            }

            public override Widget Build(BuildContext context)
            {
                double opacity = Curves.FastOutSlowIn.Transform(_opacityController!.Value);
                double angle = _orientationOffset
                               + (Math.PI * Curves.EaseIn.Transform(_orientationController!.Value));
                double cosine = Math.Cos(angle);
                double sine = Math.Sin(angle);
                var transform = new Matrix4(
                    cosine, sine, 0.0, 0.0,
                    -sine, cosine, 0.0, 0.0,
                    0.0, 0.0, 1.0, 0.0,
                    0.0, -1.5, 0.0, 1.0);
                return new Opacity(
                    opacity,
                    new Plumix.Widgets.Transform(
                        transform,
                        alignment: Alignment.Center,
                        child: new Icon(Icons.ArrowUpward, size: 16.0)));
            }

            public override void Dispose()
            {
                _opacityController!.Changed -= HandleChanged;
                _orientationController!.Changed -= HandleChanged;
                _orientationController.Completed -= HandleOrientationCompleted;
                _opacityController.Dispose();
                _orientationController.Dispose();
                _opacityController = null;
                _orientationController = null;

                base.Dispose();
            }

            private void HandleChanged() => SetState(() => { });

            private void HandleOrientationCompleted()
            {
                _orientationOffset += Math.PI;
                _orientationController!.SetValue(0.0);
            }
        }
    }
}

/// <summary>
/// A rectangular area of a <see cref="Material"/> that responds to touch but clips its ink splashes to
/// the current table row of the nearest table.
/// </summary>
/// <remarks>
/// Like other ink responses, it paints its highlights and splashes on the nearest ancestor <see cref="Material"/>,
/// which is painted beneath the <see cref="Table"/>. An opaque color in a table row's decoration, in a widget between
/// the material and the table, or inside the cells covers the ink effects, including those resolved from the overlay
/// color. To keep them visible, use a translucent row color, give the background color to the ancestor material, or
/// use <see cref="Ink"/> instead of an opaque container. Wrapping the ink well in its own material is not recommended:
/// the ink would then be clipped to that cell instead of covering the whole row.
/// <para>
/// <see cref="DataTable"/> uses it with a hover duration of <see cref="TimeSpan.Zero"/>, so that moving the hover or
/// the focus between cells of the same row does not flicker.
/// </para>
/// </remarks>
public class TableRowInkWell : InkResponse
{
    /// <summary>Creates an ink well for a table row.</summary>
    public TableRowInkWell(
        Widget? child = null,
        Action? onTap = null,
        Action? onDoubleTap = null,
        Action? onLongPress = null,
        Action<bool>? onHighlightChanged = null,
        Action<bool>? onHover = null,
        Action? onSecondaryTap = null,
        Action<TapDownDetails>? onSecondaryTapDown = null,
        IWidgetStateProperty<Color?>? overlayColor = null,
        MouseCursor? mouseCursor = null,
        Key? key = null,
        TimeSpan? hoverDuration = null)
        : base(
            child: child,
            onTap: onTap,
            onDoubleTap: onDoubleTap,
            onLongPress: onLongPress,
            onHighlightChanged: onHighlightChanged,
            onHover: onHover,
            onSecondaryTap: onSecondaryTap,
            onSecondaryTapDown: onSecondaryTapDown,
            overlayColor: overlayColor,
            mouseCursor: mouseCursor,
            hoverDuration: hoverDuration,
            containedInkWell: true,
            highlightShape: BoxShape.Rectangle,
            key: key)
    {
    }

    public override RectCallback GetRectCallback(RenderBox referenceBox)
    {
        return () =>
        {
            RenderObject cell = referenceBox;
            RenderObject? table = cell.Parent;
            var transform = Matrix4.Identity();
            while (table is not null && table is not RenderTable)
            {
                table.ApplyPaintTransform(cell, transform);
                DebugAssertions.Assert(ReferenceEquals(table, cell.Parent));
                cell = table;
                table = table.Parent;
            }

            if (table is RenderTable renderTable)
            {
                var cellParentData = (TableCellParentData)cell.parentData!;
                DebugAssertions.Assert(cellParentData.Y is not null);
                Rect rect = renderTable.GetRowBox(cellParentData.Y!.Value);
                // The rect is in the table's coordinate space. We need to change it to the
                // TableRowInkWell's coordinate space.
                renderTable.ApplyPaintTransform(cell, transform);
                Offset? offset = MatrixUtils.GetAsTranslation(transform);
                if (offset is not null)
                {
                    return rect.Shift(new Offset(-offset.Value.Dx, -offset.Value.Dy));
                }
            }

            return default;
        };
    }

    public override bool DebugCheckContext(BuildContext context)
    {
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasTable(context));
        return base.DebugCheckContext(context);
    }
}
