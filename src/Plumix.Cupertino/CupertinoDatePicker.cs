using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

// Dart parity source: cupertino_ui/lib/src/date_picker.dart

namespace Plumix.Cupertino;

/// <summary>The file-level constants and private functions of Dart's `date_picker.dart`.</summary>
internal static class DatePickerStatics
{
    // Values derived from https://developer.apple.com/design/resources/ and on iOS simulators with
    // the widget inspector.
    public const double KItemExtent = 32.0;
    public const double KPickerWidth = 320.0;
    public const double KPickerHeight = 216.0;
    public const bool KUseMagnifier = true;
    public const double KMagnification = 2.35 / 2.1;
    public const double KDatePickerPadSize = 12.0;

    // The density of a date picker is different from a generic picker. Eyeballed from iOS.
    public const double KSqueeze = 1.25;

    public static readonly TextStyle KDefaultPickerTextStyle = new(LetterSpacing: -0.83);

    // The item height is 32 and the magnifier height is 34, from iOS simulators with the widget
    // inspector. And the magnified fontSize by [KTimerPickerMagnification] conforms to the iOS 14
    // native style by eyeball test.
    public const double KTimerPickerMagnification = 34.0 / 32.0;

    // Minimum horizontal padding between [CupertinoTimerPicker]. It shouldn't actually be hard-coded
    // for direct use, and the perfect solution should be to calculate the values that match the
    // magnified values by offAxisFraction and squeeze. Such calculations are complex, so for now they
    // are hard-coded.
    public const double KTimerPickerMinHorizontalPadding = 30.0;

    // Half of the horizontal padding value between the timer picker's columns.
    public const double KTimerPickerHalfColumnPadding = 4.0;

    // The horizontal padding between the timer picker's number label and its corresponding unit label.
    public const double KTimerPickerLabelPadSize = 6.0;
    public const double KTimerPickerLabelFontSize = 17.0;

    // The width of each column of the countdown time picker.
    public const double KTimerPickerColumnIntrinsicWidth = 106.0;

    public static readonly Widget StartSelectionOverlay =
        new CupertinoPickerDefaultSelectionOverlay(capEndEdge: false);

    public static readonly Widget CenterSelectionOverlay =
        new CupertinoPickerDefaultSelectionOverlay(capStartEdge: false, capEndEdge: false);

    public static readonly Widget EndSelectionOverlay =
        new CupertinoPickerDefaultSelectionOverlay(capStartEdge: false);

    public static TextStyle ThemeTextStyle(BuildContext context, bool isValid = true)
    {
        TextStyle style = CupertinoTheme.Of(context).TextTheme.DateTimePickerTextStyle;
        return isValid
            ? style.CopyWith(color: CupertinoDynamicColor.MaybeResolve(style.Color, context))
            : style.CopyWith(color: CupertinoDynamicColor.Resolve(CupertinoColors.InactiveGray, context));
    }

    public static void AnimateColumnControllerToItem(FixedExtentScrollController controller, int targetItem)
    {
        _ = controller.AnimateToItem(
            targetItem,
            curve: Curves.EaseInOut,
            duration: TimeSpan.FromMilliseconds(200.0));
    }

    /// <summary>Dart's `DateTime(year, month, day, hour, minute)`: overflowing fields roll over into the
    /// next larger one.</summary>
    /// <remarks>.NET dates end with year 9999, so a result out of the supported range saturates.</remarks>
    public static DateTime Date(int year, int month = 1, int day = 1, int hour = 0, int minute = 0)
    {
        long months = (year * 12L) + (month - 1);
        long actualYear = Math.DivRem(months, 12L, out long monthIndex);
        if (months < 12L)
        {
            return DateTime.MinValue;
        }

        if (actualYear > DateTime.MaxValue.Year)
        {
            return DateTime.MaxValue;
        }

        long ticks = new DateTime((int)actualYear, (int)monthIndex + 1, 1).Ticks
                     + ((day - 1) * TimeSpan.TicksPerDay)
                     + (hour * TimeSpan.TicksPerHour)
                     + (minute * TimeSpan.TicksPerMinute);
        return new DateTime(Math.Clamp(ticks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks));
    }

    /// <summary>Dart's `%`: the result is never negative.</summary>
    public static int Modulo(int value, int divisor) => ((value % divisor) + divisor) % divisor;

    public static Widget[] Generate(int length, Func<int, Widget> generator)
    {
        var children = new Widget[length];
        for (int index = 0; index < length; index++)
        {
            children[index] = generator(index);
        }

        return children;
    }
}

/// <summary>Builds the selection overlay of one column of a <see cref="CupertinoDatePicker"/> or a
/// <see cref="CupertinoTimerPicker"/>; a null result removes the overlay.</summary>
public delegate Widget? SelectionOverlayBuilder(
    BuildContext context,
    int columnCount,
    int selectedIndex);

// Lays out the date picker based on how much space each single column needs.
//
// Each column is a child of this delegate, indexed from 0 to number of columns - 1. Each column will be
// padded horizontally by 12.0 both left and right.
//
// The picker will be placed in the center, and the leftmost and rightmost column will be extended
// equally to the remaining width.
internal sealed class DatePickerLayoutDelegate : MultiChildLayoutDelegate
{
    public DatePickerLayoutDelegate(
        IReadOnlyList<double> columnWidths,
        int textDirectionFactor,
        double maxWidth)
    {
        ColumnWidths = columnWidths;
        TextDirectionFactor = textDirectionFactor;
        MaxWidth = maxWidth;
    }

    // The list containing widths of all columns.
    public IReadOnlyList<double> ColumnWidths { get; }

    // textDirectionFactor is 1 if text is written left to right, and -1 if right to left.
    public int TextDirectionFactor { get; }

    // The max width the children should reach to avoid bending outwards.
    public double MaxWidth { get; }

    public override void PerformLayout(Size size)
    {
        double remainingWidth = MaxWidth < size.Width ? MaxWidth : size.Width;

        double currentHorizontalOffset = (size.Width - remainingWidth) / 2.0;

        for (int i = 0; i < ColumnWidths.Count; i++)
        {
            remainingWidth -= ColumnWidths[i] + (DatePickerStatics.KDatePickerPadSize * 2.0);
        }

        for (int i = 0; i < ColumnWidths.Count; i++)
        {
            int index = TextDirectionFactor == 1 ? i : ColumnWidths.Count - i - 1;

            double childWidth = ColumnWidths[index] + (DatePickerStatics.KDatePickerPadSize * 2.0);
            if (index == 0 || index == ColumnWidths.Count - 1)
            {
                childWidth += remainingWidth / 2.0;
            }

            // We can't actually assert here because it would break things badly for semantics, which will
            // expect that we laid things out here.
            if (Constants.KDebugMode && childWidth < 0.0)
            {
                FlutterError.ReportError(new FlutterErrorDetails(
                    exception: new FlutterError(
                        "Insufficient horizontal space to render the "
                        + "CupertinoDatePicker because the parent is too narrow at "
                        + $"{DebugDouble(size.Width)}px.\n"
                        + $"An additional {DebugDouble(-remainingWidth)}px is needed to avoid "
                        + "overlapping columns.")));
            }

            LayoutChild(index, BoxConstraints.Tight(new Size(Math.Max(0.0, childWidth), size.Height)));
            PositionChild(index, new Offset(currentHorizontalOffset, 0.0));

            currentHorizontalOffset += childWidth;
        }
    }

    public override bool ShouldRelayout(MultiChildLayoutDelegate oldDelegate)
    {
        var old = (DatePickerLayoutDelegate)oldDelegate;
        return !ReferenceEquals(ColumnWidths, old.ColumnWidths) || TextDirectionFactor != old.TextDirectionFactor;
    }

    private static string DebugDouble(double value) => BindingBase.DartDoubleToString(value);
}

/// <summary>Different display modes of <see cref="CupertinoDatePicker"/>.</summary>
public enum CupertinoDatePickerMode
{
    /// <summary>Mode that shows the date in hour, minute, and (optional) an AM/PM designation.</summary>
    Time,

    /// <summary>Mode that shows the date in month, day of month, and year.</summary>
    Date,

    /// <summary>Mode that shows the date as day of the week, month, day of month and the time in hour,
    /// minute, and (optional) an AM/PM designation.</summary>
    DateAndTime,

    /// <summary>Mode that shows the date in month and year.</summary>
    MonthYear,
}

// Different types of column in CupertinoDatePicker.
internal enum PickerColumnType
{
    // Day of month column in date mode.
    DayOfMonth,

    // Month column in date mode.
    Month,

    // Year column in date mode.
    Year,

    // Medium date column in dateAndTime mode.
    Date,

    // Hour column in time and dateAndTime mode.
    Hour,

    // Minute column in time and dateAndTime mode.
    Minute,

    // AM/PM column in time and dateAndTime mode.
    DayPeriod,

    // Time separator column in time and dateAndTime mode.
    TimeSeparator,
}

public sealed class CupertinoDatePicker : StatefulWidget
{
    public CupertinoDatePicker(
        Action<DateTime> onDateTimeChanged,
        CupertinoDatePickerMode mode = CupertinoDatePickerMode.DateAndTime,
        DateTime? initialDateTime = null,
        DateTime? minimumDate = null,
        DateTime? maximumDate = null,
        int minimumYear = 1,
        int? maximumYear = null,
        int minuteInterval = 1,
        bool use24hFormat = false,
        DatePickerDateOrder? dateOrder = null,
        Color? backgroundColor = null,
        bool showDayOfWeek = false,
        bool showTimeSeparator = false,
        double itemExtent = DatePickerStatics.KItemExtent,
        SelectionOverlayBuilder? selectionOverlayBuilder = null,
        SelectableDayPredicate? selectableDayPredicate = null,
        ChangeReportingBehavior changeReportingBehavior = ChangeReportingBehavior.OnScrollUpdate,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(onDateTimeChanged);
        DateTime effectiveInitialDateTime = initialDateTime ?? DateTime.Now;
        if (!(itemExtent > 0.0))
        {
            throw new ArgumentOutOfRangeException(nameof(itemExtent), "item extent should be greater than 0");
        }

        ValidateInterval(minuteInterval, nameof(minuteInterval));
        if (effectiveInitialDateTime.Minute % minuteInterval != 0)
        {
            throw new ArgumentException("initial minute is not divisible by minute interval", nameof(initialDateTime));
        }

        if (mode == CupertinoDatePickerMode.DateAndTime)
        {
            if (minimumDate is DateTime minimum && effectiveInitialDateTime < minimum)
            {
                throw new ArgumentException("initial date is before minimum date", nameof(initialDateTime));
            }

            if (maximumDate is DateTime maximum && effectiveInitialDateTime > maximum)
            {
                throw new ArgumentException("initial date is after maximum date", nameof(initialDateTime));
            }
        }

        if (mode is CupertinoDatePickerMode.Date or CupertinoDatePickerMode.MonthYear)
        {
            if (minimumYear < 1 || effectiveInitialDateTime.Year < minimumYear)
            {
                throw new ArgumentException(
                    "initial year is not greater than minimum year, or minimum year is not positive",
                    nameof(minimumYear));
            }

            if (maximumYear is int lastYear && effectiveInitialDateTime.Year > lastYear)
            {
                throw new ArgumentException("initial year is not smaller than maximum year", nameof(maximumYear));
            }

            if (minimumDate is DateTime minimum && minimum > effectiveInitialDateTime)
            {
                throw new ArgumentException(
                    $"initial date {effectiveInitialDateTime} is not greater than or equal to minimumDate {minimum}",
                    nameof(initialDateTime));
            }

            if (maximumDate is DateTime maximum && maximum < effectiveInitialDateTime)
            {
                throw new ArgumentException(
                    $"initial date {effectiveInitialDateTime} is not less than or equal to maximumDate {maximum}",
                    nameof(initialDateTime));
            }
        }

        if (showDayOfWeek && mode != CupertinoDatePickerMode.Date)
        {
            throw new ArgumentException("showDayOfWeek is only supported in date mode", nameof(showDayOfWeek));
        }

        if (showTimeSeparator && mode is not CupertinoDatePickerMode.Time and not CupertinoDatePickerMode.DateAndTime)
        {
            throw new ArgumentException(
                "showTimeSeparator is only supported in time or dateAndTime modes",
                nameof(showTimeSeparator));
        }

        if (selectableDayPredicate is not null
            && initialDateTime is DateTime explicitInitialDate
            && !selectableDayPredicate(explicitInitialDate))
        {
            throw new ArgumentException(
                $"{explicitInitialDate} must satisfy provided selectableDayPredicate.",
                nameof(initialDateTime));
        }

        Mode = mode;
        OnDateTimeChanged = onDateTimeChanged;
        InitialDateTime = effectiveInitialDateTime;
        MinimumDate = minimumDate;
        MaximumDate = maximumDate;
        MinimumYear = minimumYear;
        MaximumYear = maximumYear;
        MinuteInterval = minuteInterval;
        Use24hFormat = use24hFormat;
        DateOrder = dateOrder;
        BackgroundColor = backgroundColor;
        ShowDayOfWeek = showDayOfWeek;
        ShowTimeSeparator = showTimeSeparator;
        ItemExtent = itemExtent;
        SelectionOverlayBuilder = selectionOverlayBuilder;
        SelectableDayPredicate = selectableDayPredicate;
        ChangeReportingBehavior = changeReportingBehavior;
    }

    public CupertinoDatePickerMode Mode { get; }

    public Action<DateTime> OnDateTimeChanged { get; }

    public DateTime InitialDateTime { get; }

    public DateTime? MinimumDate { get; }

    public DateTime? MaximumDate { get; }

    public int MinimumYear { get; }

    public int? MaximumYear { get; }

    public int MinuteInterval { get; }

    public bool Use24hFormat { get; }

    public DatePickerDateOrder? DateOrder { get; }

    public Color? BackgroundColor { get; }

    public bool ShowDayOfWeek { get; }

    public bool ShowTimeSeparator { get; }

    public double ItemExtent { get; }

    public SelectionOverlayBuilder? SelectionOverlayBuilder { get; }

    public SelectableDayPredicate? SelectableDayPredicate { get; }

    public ChangeReportingBehavior ChangeReportingBehavior { get; }

    public override State CreateState()
    {
        // The `Time` mode and `DateAndTime` mode of the picker share the time columns, so they are placed
        // together to one state. The `Date` mode has different children and is implemented in a different
        // state.
        return Mode switch
        {
            CupertinoDatePickerMode.Date => new CupertinoDatePickerDateState(DateOrder),
            CupertinoDatePickerMode.MonthYear => new CupertinoDatePickerMonthYearState(DateOrder),
            _ => new CupertinoDatePickerDateTimeState(),
        };
    }

    // Estimate the minimum width that each column needs to layout its content.
    internal static double GetColumnWidth(
        PickerColumnType columnType,
        CupertinoLocalizations localizations,
        BuildContext context,
        bool showDayOfWeek,
        bool standaloneMonth = false)
    {
        var longTexts = new List<string>();

        switch (columnType)
        {
            case PickerColumnType.Date:
                // Measuring all possible date is impossible, so here just returns the longest text of all
                // the months.
                for (int i = 1; i <= 12; i++)
                {
                    // An arbitrary date.
                    longTexts.Add(localizations.DatePickerMediumDate(new DateTime(2018, i, 25)));
                }

                break;
            case PickerColumnType.Hour:
                for (int i = 0; i < 24; i++)
                {
                    longTexts.Add(localizations.DatePickerHour(i));
                }

                break;
            case PickerColumnType.Minute:
                for (int i = 0; i < 60; i++)
                {
                    longTexts.Add(localizations.DatePickerMinute(i));
                }

                break;
            case PickerColumnType.DayPeriod:
                longTexts.Add(localizations.AnteMeridiemAbbreviation);
                longTexts.Add(localizations.PostMeridiemAbbreviation);
                break;
            case PickerColumnType.DayOfMonth:
                int longestDayOfMonth = 1;
                for (int i = 1; i <= 31; i++)
                {
                    longTexts.Add(localizations.DatePickerDayOfMonth(i));
                    longestDayOfMonth = i;
                }

                if (showDayOfWeek)
                {
                    for (int weekDay = 1; weekDay < 7; weekDay++)
                    {
                        longTexts.Add(localizations.DatePickerDayOfMonth(longestDayOfMonth, weekDay));
                    }
                }

                break;
            case PickerColumnType.Month:
                for (int i = 1; i <= 12; i++)
                {
                    longTexts.Add(standaloneMonth
                        ? localizations.DatePickerStandaloneMonth(i)
                        : localizations.DatePickerMonth(i));
                }

                break;
            case PickerColumnType.Year:
                longTexts.Add(localizations.DatePickerYear(2018));
                break;
            case PickerColumnType.TimeSeparator:
                longTexts.Add(":");
                break;
        }

        DebugAssertions.Assert(
            longTexts.Count > 0 && longTexts.TrueForAll(static text => text.Length > 0),
            "column type is not appropriate");

        return GetColumnWidth(texts: longTexts, context: context);
    }

    /// <summary>Returns the width of the column: the widest max intrinsic width of
    /// <paramref name="texts"/>.</summary>
    public static double GetColumnWidth(
        IReadOnlyList<string> texts,
        BuildContext context,
        TextStyle? textStyle = null)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return texts.Max(text => TextPainter.ComputeMaxIntrinsicWidth(
            text: new TextSpan(style: textStyle ?? DatePickerStatics.ThemeTextStyle(context), text: text),
            textDirection: Directionality.Of(context)));
    }

    internal static void ValidateInterval(int interval, string parameterName)
    {
        if (interval <= 0 || 60 % interval != 0)
        {
            throw new ArgumentException("minute interval is not a positive integer factor of 60", parameterName);
        }
    }
}

internal delegate Widget DatePickerColumnBuilder(
    double offAxisFraction,
    TransitionBuilder itemPositioningBuilder,
    Widget? selectionOverlay);

internal sealed class CupertinoDatePickerDateTimeState : State<CupertinoDatePicker>
{
    // Fraction of the farthest column's vanishing point vs its width. Eyeballed vs iOS.
    private const double KMaximumOffAxisFraction = 0.45;

    private int _textDirectionFactor;
    private CupertinoLocalizations _localizations = null!;

    // Alignment based on text direction. The variable name is self descriptive, however, when text direction
    // is rtl, alignment is reversed.
    private Alignment _alignCenterLeft;
    private Alignment _alignCenterRight;

    // Read this out when the state is initially created. Changes in initialDateTime in the widget after first
    // build is ignored.
    private DateTime _initialDateTime;

    // The controller of the date column.
    private FixedExtentScrollController _dateController = null!;

    private FixedExtentScrollController _hourController = null!;

    // The controller of the minute column.
    private FixedExtentScrollController _minuteController = null!;

    // Whether the current meridiem selection is AM or PM.
    //
    // We can't use the selectedItem of meridiemController as the source of truth because the meridiem picker can
    // be scrolled **animatedly** by the hour picker (therefore selectedItem won't be updated immediately).
    private int _selectedAmPm;

    // The index of the 12-hour region the hour picker is currently in.
    //
    // Used to determine whether the meridiemController should start animating. Valid values are 0 and 1.
    //
    // The AM/PM correspondence of the two regions flips when the meridiem picker scrolls. This variable is to keep
    // track of the selected "physical" (meridiem picker invariant) region of the hour picker. The "physical" region
    // of an item of index `i` is `i / 12`.
    private int _meridiemRegion;

    // The current selection of the AM/PM picker.
    //
    // - 0 means AM
    // - 1 means PM
    private FixedExtentScrollController _meridiemController = null!;

    private bool _isDatePickerScrolling;
    private bool _isHourPickerScrolling;
    private bool _isMinutePickerScrolling;
    private bool _isMeridiemPickerScrolling;

    // The estimated width of columns.
    private readonly Dictionary<PickerColumnType, double> _estimatedColumnWidths = [];

    // The difference in days between the initial date and the currently selected date. 0 if the current mode does not
    // involve a date.
    private int SelectedDayFromInitial
    {
        get
        {
            switch (Widget.Mode)
            {
                case CupertinoDatePickerMode.DateAndTime:
                    return _dateController.HasClients ? _dateController.SelectedItem : 0;
                case CupertinoDatePickerMode.Time:
                    return 0;
                case CupertinoDatePickerMode.Date:
                case CupertinoDatePickerMode.MonthYear:
                    break;
            }

            DebugAssertions.Assert(false, $"{GetType().Name} is only meant for dateAndTime mode or time mode");
            return 0;
        }
    }

    // The current selection of the hour picker. Values range from 0 to 23.
    private int SelectedHour => GetSelectedHour(_selectedAmPm, SelectedHourIndex);

    private int SelectedHourIndex => _hourController.HasClients
        ? DatePickerStatics.Modulo(_hourController.SelectedItem, 24)
        : _initialDateTime.Hour;

    // The current selection of the minute picker. Values range from 0 to 59.
    private int SelectedMinute => _minuteController.HasClients
        ? DatePickerStatics.Modulo(_minuteController.SelectedItem * Widget.MinuteInterval, 60)
        : _initialDateTime.Minute;

    // Whether the physical-region-to-meridiem mapping is flipped.
    private bool IsHourRegionFlipped => GetIsHourRegionFlipped(_selectedAmPm);

    private bool IsScrolling =>
        _isDatePickerScrolling
        || _isHourPickerScrolling
        || _isMinutePickerScrolling
        || _isMeridiemPickerScrolling;

    // Gets the current date time of the picker.
    private DateTime SelectedDateTime => DatePickerStatics.Date(
        _initialDateTime.Year,
        _initialDateTime.Month,
        _initialDateTime.Day + SelectedDayFromInitial,
        SelectedHour,
        SelectedMinute);

    // Converts the hour picker's index to an hour in the 24 hour format.
    private int GetSelectedHour(int selectedAmPm, int selectedHour) =>
        GetIsHourRegionFlipped(selectedAmPm) ? (selectedHour + 12) % 24 : selectedHour;

    private bool GetIsHourRegionFlipped(int selectedAmPm) => selectedAmPm != _meridiemRegion;

    public override void InitState()
    {
        base.InitState();
        _initialDateTime = Widget.InitialDateTime;

        // Initially each of the "physical" regions is mapped to the meridiem region with the same number, e.g., the
        // first 12 items are mapped to the first 12 hours of a day. Such mapping is flipped when the meridiem picker is
        // scrolled by the user, the first 12 items are mapped to the last 12 hours of a day.
        _selectedAmPm = _initialDateTime.Hour / 12;
        _meridiemRegion = _selectedAmPm;

        _meridiemController = new FixedExtentScrollController(initialItem: _selectedAmPm);
        _hourController = new FixedExtentScrollController(initialItem: _initialDateTime.Hour);
        _minuteController = new FixedExtentScrollController(
            initialItem: _initialDateTime.Minute / Widget.MinuteInterval);
        _dateController = new FixedExtentScrollController();

        PaintingBinding.Instance.SystemFonts.AddListener(HandleSystemFontsChange);
    }

    private void HandleSystemFontsChange()
    {
        // System fonts change might cause the text layout width to change. Clears cached width to ensure that they get
        // recalculated with the new system fonts.
        SetState(() => _estimatedColumnWidths.Clear());
    }

    public override void Dispose()
    {
        _dateController.Dispose();
        _hourController.Dispose();
        _minuteController.Dispose();
        _meridiemController.Dispose();

        PaintingBinding.Instance.SystemFonts.RemoveListener(HandleSystemFontsChange);
        base.Dispose();
    }

    public override void DidUpdateWidget(CupertinoDatePicker oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        DebugAssertions.Assert(
            oldWidget.Mode == Widget.Mode,
            $"The {GetType().Name}'s mode cannot change once it's built.");

        if (!Widget.Use24hFormat && oldWidget.Use24hFormat)
        {
            // Thanks to the physical and meridiem region mapping, the only thing we need to update is the meridiem
            // controller, if it's not previously attached.
            _meridiemController.Dispose();
            _meridiemController = new FixedExtentScrollController(initialItem: _selectedAmPm);
        }
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();

        _textDirectionFactor = Directionality.Of(Context) == TextDirection.Ltr ? 1 : -1;
        _localizations = CupertinoLocalizations.Of(Context);

        _alignCenterLeft = _textDirectionFactor == 1 ? Alignment.CenterLeft : Alignment.CenterRight;
        _alignCenterRight = _textDirectionFactor == 1 ? Alignment.CenterRight : Alignment.CenterLeft;

        _estimatedColumnWidths.Clear();
    }

    // Lazily calculate the column width of the column being displayed only.
    private double GetEstimatedColumnWidth(PickerColumnType columnType)
    {
        if (!_estimatedColumnWidths.TryGetValue(columnType, out double width))
        {
            width = CupertinoDatePicker.GetColumnWidth(
                columnType,
                _localizations,
                Context,
                Widget.ShowDayOfWeek);
            _estimatedColumnWidths[columnType] = width;
        }

        return width;
    }

    // Only reports datetime change when the date time is valid.
    private void OnSelectedItemChange(int index)
    {
        DateTime selected = SelectedDateTime;
        bool isDateInvalid = Widget.MinimumDate > selected || Widget.MaximumDate < selected;

        if (isDateInvalid || !IsSelectableDate(selected))
        {
            return;
        }

        Widget.OnDateTimeChanged(selected);
    }

    private bool IsSelectableDate(DateTime date) => Widget.SelectableDayPredicate?.Invoke(date) ?? true;

    // Builds the date column. The date is displayed in medium date format (e.g. Fri Aug 31).
    private Widget BuildMediumDatePicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isDatePickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isDatePickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: CupertinoPicker.Builder(
                scrollController: _dateController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: OnSelectedItemChange,
                selectionOverlay: selectionOverlay,
                itemBuilder: (context, index) =>
                {
                    DateTime rangeStart = DatePickerStatics.Date(
                        _initialDateTime.Year,
                        _initialDateTime.Month,
                        _initialDateTime.Day + index);

                    // Exclusive.
                    DateTime rangeEnd = DatePickerStatics.Date(
                        _initialDateTime.Year,
                        _initialDateTime.Month,
                        _initialDateTime.Day + index + 1);

                    DateTime now = DateTime.Now;

                    if (Widget.MinimumDate >= rangeEnd || Widget.MaximumDate <= rangeStart)
                    {
                        return null;
                    }

                    string dateText = rangeStart == now.Date
                        ? _localizations.TodayLabel
                        : _localizations.DatePickerMediumDate(rangeStart);

                    bool isDisabled = !IsSelectableDate(rangeStart);
                    Widget child = itemPositioningBuilder(
                        context,
                        new Text(dateText, style: DatePickerStatics.ThemeTextStyle(context, isValid: !isDisabled)));
                    return isDisabled ? new ExcludeSemantics(child: child) : child;
                }));
    }

    // With the meridiem picker set to `meridiemIndex`, and the hour picker set to `hourIndex`, is it possible to change
    // the value of the minute picker, so that the resulting date stays in the valid range.
    private bool IsValidHour(int meridiemIndex, int hourIndex)
    {
        DateTime rangeStart = DatePickerStatics.Date(
            _initialDateTime.Year,
            _initialDateTime.Month,
            _initialDateTime.Day + SelectedDayFromInitial,
            GetSelectedHour(meridiemIndex, hourIndex));

        // The end value of the range is exclusive, i.e. [rangeStart, rangeEnd).
        DateTime rangeEnd = DatePickerStatics.Date(
            rangeStart.Year,
            rangeStart.Month,
            rangeStart.Day,
            rangeStart.Hour + 1);

        return !(Widget.MinimumDate >= rangeEnd) && !(Widget.MaximumDate < rangeStart);
    }

    private Widget BuildHourPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isHourPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isHourPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: new CupertinoPicker(
                scrollController: _hourController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: HandleHourChanged,
                looping: true,
                selectionOverlay: selectionOverlay,
                children: DatePickerStatics.Generate(24, index =>
                {
                    int hour = IsHourRegionFlipped ? (index + 12) % 24 : index;
                    int displayHour = Widget.Use24hFormat ? hour : ((hour + 11) % 12) + 1;
                    bool isDisabled = !IsValidHour(_selectedAmPm, index);

                    Widget child = itemPositioningBuilder(
                        Context,
                        new Text(
                            _localizations.DatePickerHour(displayHour),
                            semanticsLabel: _localizations.DatePickerHourSemanticsLabel(displayHour),
                            style: DatePickerStatics.ThemeTextStyle(Context, isValid: !isDisabled)));
                    return isDisabled ? new ExcludeSemantics(child: child) : child;
                })));
    }

    private void HandleHourChanged(int index)
    {
        bool regionChanged = _meridiemRegion != index / 12;
        bool debugIsFlipped = IsHourRegionFlipped;

        if (regionChanged)
        {
            _meridiemRegion = index / 12;
            _selectedAmPm = 1 - _selectedAmPm;
        }

        if (!Widget.Use24hFormat && regionChanged)
        {
            // Scroll the meridiem column to adjust AM/PM.
            //
            // OnSelectedItemChanged will be called when the animation finishes.
            //
            // Animation values obtained by comparing with iOS version.
            _ = _meridiemController.AnimateToItem(
                _selectedAmPm,
                duration: TimeSpan.FromMilliseconds(300.0),
                curve: Curves.EaseOut);
        }
        else
        {
            OnSelectedItemChange(index);
        }

        DebugAssertions.Assert(debugIsFlipped == IsHourRegionFlipped);
    }

    private Widget BuildMinutePicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isMinutePickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isMinutePickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: new CupertinoPicker(
                scrollController: _minuteController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: OnSelectedItemChange,
                looping: true,
                selectionOverlay: selectionOverlay,
                children: DatePickerStatics.Generate(60 / Widget.MinuteInterval, index =>
                {
                    int minute = index * Widget.MinuteInterval;

                    DateTime date = DatePickerStatics.Date(
                        _initialDateTime.Year,
                        _initialDateTime.Month,
                        _initialDateTime.Day + SelectedDayFromInitial,
                        SelectedHour,
                        minute);

                    bool isInvalidMinute = Widget.MinimumDate > date || Widget.MaximumDate < date;

                    Widget child = itemPositioningBuilder(
                        Context,
                        new Text(
                            _localizations.DatePickerMinute(minute),
                            semanticsLabel: _localizations.DatePickerMinuteSemanticsLabel(minute),
                            style: DatePickerStatics.ThemeTextStyle(Context, isValid: !isInvalidMinute)));
                    return isInvalidMinute ? new ExcludeSemantics(child: child) : child;
                })));
    }

    private Widget BuildAmPmPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isMeridiemPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isMeridiemPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: new CupertinoPicker(
                scrollController: _meridiemController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: index =>
                {
                    _selectedAmPm = index;
                    DebugAssertions.Assert(_selectedAmPm is 0 or 1);
                    OnSelectedItemChange(index);
                },
                selectionOverlay: selectionOverlay,
                children: DatePickerStatics.Generate(2, index =>
                {
                    bool isDisabled = !IsValidHour(index, SelectedHourIndex);
                    Widget child = itemPositioningBuilder(
                        Context,
                        new Text(
                            index == 0
                                ? _localizations.AnteMeridiemAbbreviation
                                : _localizations.PostMeridiemAbbreviation,
                            style: DatePickerStatics.ThemeTextStyle(Context, isValid: !isDisabled)));
                    return isDisabled ? new ExcludeSemantics(child: child) : child;
                })));
    }

    private Widget BuildTimeSeparatorWidget(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new ExcludeSemantics(
            child: new CupertinoPicker(
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                onSelectedItemChanged: static _ => { },
                selectionOverlay: selectionOverlay,
                children:
                [
                    itemPositioningBuilder(
                        Context,
                        new Text(":", style: DatePickerStatics.ThemeTextStyle(Context))),
                ]));
    }

    private void ScrollToFirstSelectableDate()
    {
        DateTime selected = SelectedDateTime;
        if (IsSelectableDate(selected))
        {
            return;
        }

        const int daysThreshold = 1;
        DateTime targetDate = DatePickerStatics.Date(
            selected.Year,
            selected.Month,
            selected.Day + daysThreshold,
            selected.Hour,
            selected.Minute);

        ScrollToDate(targetDate, selected, false, focusedIndex: _dateController.SelectedItem + daysThreshold);
    }

    // One or more pickers have just stopped scrolling.
    private void PickerDidStopScrolling()
    {
        // Call SetState to update the greyed out date/hour/minute/meridiem.
        SetState(static () => { });

        if (IsScrolling)
        {
            return;
        }

        // Whenever scrolling lands on an invalid entry, the picker automatically scrolls to a valid one.
        DateTime selectedDate = SelectedDateTime;

        bool minCheck = Widget.MinimumDate > selectedDate;
        bool maxCheck = Widget.MaximumDate < selectedDate;

        ScrollToFirstSelectableDate();
        if (minCheck || maxCheck)
        {
            // We have minCheck == !maxCheck.
            DateTime targetDate = minCheck ? Widget.MinimumDate!.Value : Widget.MaximumDate!.Value;
            ScrollToDate(targetDate, selectedDate, minCheck);
        }
    }

    private void ScrollToDate(DateTime newDate, DateTime fromDate, bool minCheck, int? focusedIndex = null)
    {
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                if (fromDate.Year != newDate.Year || fromDate.Month != newDate.Month || fromDate.Day != newDate.Day)
                {
                    DatePickerStatics.AnimateColumnControllerToItem(
                        _dateController,
                        focusedIndex ?? SelectedDayFromInitial);
                }

                if (fromDate.Hour != newDate.Hour)
                {
                    bool needsMeridiemChange = !Widget.Use24hFormat && fromDate.Hour / 12 != newDate.Hour / 12;
                    // In AM/PM mode, the pickers should not scroll all the way to the other hour region.
                    if (needsMeridiemChange)
                    {
                        DatePickerStatics.AnimateColumnControllerToItem(
                            _meridiemController,
                            1 - _meridiemController.SelectedItem);

                        // Keep the target item index in the current 12-h region.
                        int selectedItem = _hourController.SelectedItem;
                        int newItem = (selectedItem / 12 * 12)
                                      + DatePickerStatics.Modulo(selectedItem + newDate.Hour - fromDate.Hour, 12);
                        DatePickerStatics.AnimateColumnControllerToItem(_hourController, newItem);
                    }
                    else
                    {
                        DatePickerStatics.AnimateColumnControllerToItem(
                            _hourController,
                            _hourController.SelectedItem + newDate.Hour - fromDate.Hour);
                    }
                }

                if (fromDate.Minute != newDate.Minute)
                {
                    double positionDouble = newDate.Minute / (double)Widget.MinuteInterval;
                    int position = (int)(minCheck ? Math.Ceiling(positionDouble) : Math.Floor(positionDouble));
                    DatePickerStatics.AnimateColumnControllerToItem(_minuteController, position);
                }
            },
            debugLabel: "DatePicker.scrollToDate");
    }

    public override Widget Build(BuildContext context)
    {
        // Widths of the columns in this picker, ordered from left to right.
        var columnWidths = new List<double>
        {
            GetEstimatedColumnWidth(PickerColumnType.Hour),
            GetEstimatedColumnWidth(PickerColumnType.Minute),
        };

        // Swap the hours and minutes if RTL to ensure they are in the correct position.
        List<DatePickerColumnBuilder> pickerBuilders = Directionality.Of(context) == TextDirection.Rtl
            ? [BuildMinutePicker, BuildHourPicker]
            : [BuildHourPicker, BuildMinutePicker];

        // Adds the time separator column if the picker is showing it.
        if (Widget.ShowTimeSeparator)
        {
            columnWidths.Insert(1, GetEstimatedColumnWidth(PickerColumnType.TimeSeparator));
            pickerBuilders.Insert(1, BuildTimeSeparatorWidget);
        }

        // Adds am/pm column if the picker is not using 24h format.
        if (!Widget.Use24hFormat)
        {
            switch (_localizations.DatePickerDateTimeOrder)
            {
                case DatePickerDateTimeOrder.DateTimeDayPeriod:
                case DatePickerDateTimeOrder.TimeDayPeriodDate:
                    pickerBuilders.Add(BuildAmPmPicker);
                    columnWidths.Add(GetEstimatedColumnWidth(PickerColumnType.DayPeriod));
                    break;
                case DatePickerDateTimeOrder.DateDayPeriodTime:
                case DatePickerDateTimeOrder.DayPeriodTimeDate:
                    pickerBuilders.Insert(0, BuildAmPmPicker);
                    columnWidths.Insert(0, GetEstimatedColumnWidth(PickerColumnType.DayPeriod));
                    break;
            }
        }

        // Adds medium date column if the picker's mode is date and time.
        if (Widget.Mode == CupertinoDatePickerMode.DateAndTime)
        {
            switch (_localizations.DatePickerDateTimeOrder)
            {
                case DatePickerDateTimeOrder.TimeDayPeriodDate:
                case DatePickerDateTimeOrder.DayPeriodTimeDate:
                    pickerBuilders.Add(BuildMediumDatePicker);
                    columnWidths.Add(GetEstimatedColumnWidth(PickerColumnType.Date));
                    break;
                case DatePickerDateTimeOrder.DateTimeDayPeriod:
                case DatePickerDateTimeOrder.DateDayPeriodTime:
                    pickerBuilders.Insert(0, BuildMediumDatePicker);
                    columnWidths.Insert(0, GetEstimatedColumnWidth(PickerColumnType.Date));
                    break;
            }
        }

        var pickers = new List<Widget>();
        double totalColumnWidths = 4.0 * DatePickerStatics.KDatePickerPadSize;

        for (int i = 0; i < columnWidths.Count; i++)
        {
            double width = columnWidths[i];
            bool firstColumn = i == 0;
            bool lastColumn = i == columnWidths.Count - 1;
            double offAxisFraction = 0.0;
            Widget? selectionOverlay = DatePickerStatics.CenterSelectionOverlay;

            if (Widget.SelectionOverlayBuilder is not null)
            {
                selectionOverlay = Widget.SelectionOverlayBuilder(
                    context,
                    selectedIndex: i,
                    columnCount: columnWidths.Count);
            }
            else if (firstColumn)
            {
                selectionOverlay = DatePickerStatics.StartSelectionOverlay;
            }
            else if (lastColumn)
            {
                selectionOverlay = DatePickerStatics.EndSelectionOverlay;
            }

            if (firstColumn)
            {
                offAxisFraction = -KMaximumOffAxisFraction * _textDirectionFactor;
            }
            else if (i >= 2 || columnWidths.Count == 2)
            {
                offAxisFraction = KMaximumOffAxisFraction * _textDirectionFactor;
            }

            EdgeInsets padding = EdgeInsets.Only(right: DatePickerStatics.KDatePickerPadSize);
            if (lastColumn)
            {
                padding = padding.Flipped;
            }

            if (_textDirectionFactor == -1)
            {
                padding = padding.Flipped;
            }

            totalColumnWidths += width + (2.0 * DatePickerStatics.KDatePickerPadSize);

            pickers.Add(new LayoutId(
                id: i,
                child: pickerBuilders[i](
                    offAxisFraction,
                    (_, child) => new Padding(
                        padding,
                        new Align(
                            alignment: lastColumn ? _alignCenterLeft : _alignCenterRight,
                            child: firstColumn || lastColumn
                                ? new ConstrainedBox(
                                    constraints: new BoxConstraints(
                                        MaxWidth: width + DatePickerStatics.KDatePickerPadSize),
                                    child: child)
                                : child)),
                    selectionOverlay)));
        }

        double maxPickerWidth = totalColumnWidths > DatePickerStatics.KPickerWidth
            ? totalColumnWidths
            : DatePickerStatics.KPickerWidth;

        return MediaQuery.WithNoTextScaling(
            context,
            child: DefaultTextStyle.Merge(
                style: DatePickerStatics.KDefaultPickerTextStyle,
                child: new CustomMultiChildLayout(
                    new DatePickerLayoutDelegate(
                        columnWidths: columnWidths,
                        textDirectionFactor: _textDirectionFactor,
                        maxWidth: maxPickerWidth),
                    pickers)));
    }
}

internal sealed class CupertinoDatePickerDateState : State<CupertinoDatePicker>
{
    private readonly DatePickerDateOrder? _dateOrder;

    private int _textDirectionFactor;
    private CupertinoLocalizations _localizations = null!;

    // Alignment based on text direction. The variable name is self descriptive, however, when text direction is rtl,
    // alignment is reversed.
    private Alignment _alignCenterLeft;
    private Alignment _alignCenterRight;

    // The currently selected values of the picker.
    private int _selectedDay;
    private int _selectedMonth;
    private int _selectedYear;

    // The controllers of the columns. They scroll the picker back to a valid date, e.g.
    // when the selected day does not exist in the selected month.
    private FixedExtentScrollController _dayController = null!;
    private FixedExtentScrollController _monthController = null!;
    private FixedExtentScrollController _yearController = null!;

    private bool _isDayPickerScrolling;
    private bool _isMonthPickerScrolling;
    private bool _isYearPickerScrolling;

    // Estimated width of columns.
    private readonly Dictionary<PickerColumnType, double> _estimatedColumnWidths = [];

    public CupertinoDatePickerDateState(DatePickerDateOrder? dateOrder)
    {
        _dateOrder = dateOrder;
    }

    private bool IsScrolling => _isDayPickerScrolling || _isMonthPickerScrolling || _isYearPickerScrolling;

    public override void InitState()
    {
        base.InitState();
        _selectedDay = Widget.InitialDateTime.Day;
        _selectedMonth = Widget.InitialDateTime.Month;
        _selectedYear = Widget.InitialDateTime.Year;

        _dayController = new FixedExtentScrollController(initialItem: _selectedDay - 1);
        _monthController = new FixedExtentScrollController(initialItem: _selectedMonth - 1);
        _yearController = new FixedExtentScrollController(initialItem: _selectedYear);

        PaintingBinding.Instance.SystemFonts.AddListener(HandleSystemFontsChange);
    }

    // System fonts change might cause the text layout width to change.
    private void HandleSystemFontsChange() => SetState(RefreshEstimatedColumnWidths);

    public override void Dispose()
    {
        _dayController.Dispose();
        _monthController.Dispose();
        _yearController.Dispose();

        PaintingBinding.Instance.SystemFonts.RemoveListener(HandleSystemFontsChange);
        base.Dispose();
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();

        _textDirectionFactor = Directionality.Of(Context) == TextDirection.Ltr ? 1 : -1;
        _localizations = CupertinoLocalizations.Of(Context);

        _alignCenterLeft = _textDirectionFactor == 1 ? Alignment.CenterLeft : Alignment.CenterRight;
        _alignCenterRight = _textDirectionFactor == 1 ? Alignment.CenterRight : Alignment.CenterLeft;

        RefreshEstimatedColumnWidths();
    }

    private void RefreshEstimatedColumnWidths()
    {
        _estimatedColumnWidths[PickerColumnType.DayOfMonth] = CupertinoDatePicker.GetColumnWidth(
            PickerColumnType.DayOfMonth,
            _localizations,
            Context,
            Widget.ShowDayOfWeek);
        _estimatedColumnWidths[PickerColumnType.Month] = CupertinoDatePicker.GetColumnWidth(
            PickerColumnType.Month,
            _localizations,
            Context,
            Widget.ShowDayOfWeek);
        _estimatedColumnWidths[PickerColumnType.Year] = CupertinoDatePicker.GetColumnWidth(
            PickerColumnType.Year,
            _localizations,
            Context,
            Widget.ShowDayOfWeek);
    }

    // The DateTime of the last day of a given month in a given year. Let `Date` handle the year/month overflow.
    private static DateTime LastDayInMonth(int year, int month) => DatePickerStatics.Date(year, month + 1, 0);

    private Widget BuildDayPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        int daysInCurrentMonth = LastDayInMonth(_selectedYear, _selectedMonth).Day;
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isDayPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isDayPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: new CupertinoPicker(
                scrollController: _dayController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: index =>
                {
                    _selectedDay = index + 1;
                    if (IsCurrentDateValid)
                    {
                        Widget.OnDateTimeChanged(
                            DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay));
                    }
                },
                looping: true,
                selectionOverlay: selectionOverlay,
                children: DatePickerStatics.Generate(31, index =>
                {
                    int day = index + 1;
                    int? dayOfWeek = Widget.ShowDayOfWeek
                        ? Weekday(DatePickerStatics.Date(_selectedYear, _selectedMonth, day))
                        : null;
                    bool isInvalidDay =
                        day > daysInCurrentMonth
                        || (Widget.MinimumDate?.Year == _selectedYear
                            && Widget.MinimumDate?.Month == _selectedMonth
                            && Widget.MinimumDate?.Day > day)
                        || (Widget.MaximumDate?.Year == _selectedYear
                            && Widget.MaximumDate?.Month == _selectedMonth
                            && Widget.MaximumDate?.Day < day);
                    Widget child = itemPositioningBuilder(
                        Context,
                        new Text(
                            _localizations.DatePickerDayOfMonth(day, dayOfWeek),
                            style: DatePickerStatics.ThemeTextStyle(Context, isValid: !isInvalidDay)));
                    return isInvalidDay ? new ExcludeSemantics(child: child) : child;
                })));
    }

    // Dart's `DateTime.weekday`: Monday is 1 and Sunday is 7.
    private static int Weekday(DateTime date) => date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;

    private Widget BuildMonthPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isMonthPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isMonthPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: new CupertinoPicker(
                scrollController: _monthController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: index =>
                {
                    _selectedMonth = index + 1;
                    if (IsCurrentDateValid)
                    {
                        Widget.OnDateTimeChanged(
                            DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay));
                    }
                },
                looping: true,
                selectionOverlay: selectionOverlay,
                children: DatePickerStatics.Generate(12, index =>
                {
                    int month = index + 1;
                    bool isInvalidMonth =
                        (Widget.MinimumDate?.Year == _selectedYear && Widget.MinimumDate?.Month > month)
                        || (Widget.MaximumDate?.Year == _selectedYear && Widget.MaximumDate?.Month < month);
                    string monthName = Widget.Mode == CupertinoDatePickerMode.MonthYear
                        ? _localizations.DatePickerStandaloneMonth(month)
                        : _localizations.DatePickerMonth(month);

                    Widget child = itemPositioningBuilder(
                        Context,
                        new Text(
                            monthName,
                            style: DatePickerStatics.ThemeTextStyle(Context, isValid: !isInvalidMonth)));
                    return isInvalidMonth ? new ExcludeSemantics(child: child) : child;
                })));
    }

    private Widget BuildYearPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isYearPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isYearPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: CupertinoPicker.Builder(
                scrollController: _yearController,
                offAxisFraction: offAxisFraction,
                itemExtent: Widget.ItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: index =>
                {
                    _selectedYear = index;
                    if (IsCurrentDateValid)
                    {
                        Widget.OnDateTimeChanged(
                            DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay));
                    }
                },
                selectionOverlay: selectionOverlay,
                itemBuilder: (context, year) =>
                {
                    // .NET dates end with year 9999; Dart's do not.
                    if (year < Widget.MinimumYear || year > DateTime.MaxValue.Year)
                    {
                        return null;
                    }

                    if (year > Widget.MaximumYear)
                    {
                        return null;
                    }

                    bool isValidYear =
                        !(Widget.MinimumDate?.Year > year) && !(Widget.MaximumDate?.Year < year);

                    Widget child = itemPositioningBuilder(
                        context,
                        new Text(
                            _localizations.DatePickerYear(year),
                            style: DatePickerStatics.ThemeTextStyle(context, isValid: isValidYear)));
                    return isValidYear ? child : new ExcludeSemantics(child: child);
                }));
    }

    private bool IsCurrentDateValid
    {
        get
        {
            // The current date selection represents a range [minSelectedData, maxSelectDate].
            DateTime minSelectedDate = DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay);
            DateTime maxSelectedDate = DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay + 1);

            bool minCheck = !(Widget.MinimumDate >= maxSelectedDate);
            bool maxCheck = Widget.MaximumDate < minSelectedDate;

            return minCheck && !maxCheck && minSelectedDate.Day == _selectedDay;
        }
    }

    // One or more pickers have just stopped scrolling.
    private void PickerDidStopScrolling()
    {
        // Call SetState to update the greyed out days/months/years, as the currently selected year/month may have
        // changed.
        SetState(static () => { });

        if (IsScrolling)
        {
            return;
        }

        // Whenever scrolling lands on an invalid entry, the picker automatically scrolls to a valid one.
        DateTime minSelectDate = DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay);
        DateTime maxSelectDate = DatePickerStatics.Date(_selectedYear, _selectedMonth, _selectedDay + 1);

        bool minCheck = !(Widget.MinimumDate >= maxSelectDate);
        bool maxCheck = Widget.MaximumDate < minSelectDate;

        if (!minCheck || maxCheck)
        {
            // We have minCheck == !maxCheck.
            DateTime targetDate = minCheck ? Widget.MaximumDate!.Value : Widget.MinimumDate!.Value;
            ScrollToDate(targetDate);
            return;
        }

        // Some months have less days (e.g. February). Go to the last day of that month if the selectedDay exceeds the
        // maximum.
        if (minSelectDate.Day != _selectedDay)
        {
            ScrollToDate(LastDayInMonth(_selectedYear, _selectedMonth));
        }
    }

    private void ScrollToDate(DateTime newDate)
    {
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                if (_selectedYear != newDate.Year)
                {
                    DatePickerStatics.AnimateColumnControllerToItem(_yearController, newDate.Year);
                }

                if (_selectedMonth != newDate.Month)
                {
                    DatePickerStatics.AnimateColumnControllerToItem(_monthController, newDate.Month - 1);
                }

                if (_selectedDay != newDate.Day)
                {
                    DatePickerStatics.AnimateColumnControllerToItem(_dayController, newDate.Day - 1);
                }
            },
            debugLabel: "DatePicker.scrollToDate");
    }

    public override Widget Build(BuildContext context)
    {
        List<DatePickerColumnBuilder> pickerBuilders = [];
        List<double> columnWidths = [];

        DatePickerDateOrder datePickerDateOrder = _dateOrder ?? _localizations.DatePickerDateOrder;

        switch (datePickerDateOrder)
        {
            case DatePickerDateOrder.Mdy:
                pickerBuilders = [BuildMonthPicker, BuildDayPicker, BuildYearPicker];
                columnWidths =
                [
                    _estimatedColumnWidths[PickerColumnType.Month],
                    _estimatedColumnWidths[PickerColumnType.DayOfMonth],
                    _estimatedColumnWidths[PickerColumnType.Year],
                ];
                break;
            case DatePickerDateOrder.Dmy:
                pickerBuilders = [BuildDayPicker, BuildMonthPicker, BuildYearPicker];
                columnWidths =
                [
                    _estimatedColumnWidths[PickerColumnType.DayOfMonth],
                    _estimatedColumnWidths[PickerColumnType.Month],
                    _estimatedColumnWidths[PickerColumnType.Year],
                ];
                break;
            case DatePickerDateOrder.Ymd:
                pickerBuilders = [BuildYearPicker, BuildMonthPicker, BuildDayPicker];
                columnWidths =
                [
                    _estimatedColumnWidths[PickerColumnType.Year],
                    _estimatedColumnWidths[PickerColumnType.Month],
                    _estimatedColumnWidths[PickerColumnType.DayOfMonth],
                ];
                break;
            case DatePickerDateOrder.Ydm:
                pickerBuilders = [BuildYearPicker, BuildDayPicker, BuildMonthPicker];
                columnWidths =
                [
                    _estimatedColumnWidths[PickerColumnType.Year],
                    _estimatedColumnWidths[PickerColumnType.DayOfMonth],
                    _estimatedColumnWidths[PickerColumnType.Month],
                ];
                break;
        }

        var pickers = new List<Widget>();
        double totalColumnWidths = 4.0 * DatePickerStatics.KDatePickerPadSize;

        for (int i = 0; i < columnWidths.Count; i++)
        {
            double width = columnWidths[i];
            bool firstColumn = i == 0;
            bool lastColumn = i == columnWidths.Count - 1;
            double offAxisFraction = (i - 1) * 0.3 * _textDirectionFactor;

            EdgeInsets padding = EdgeInsets.Only(right: DatePickerStatics.KDatePickerPadSize);
            if (_textDirectionFactor == -1)
            {
                padding = EdgeInsets.Only(left: DatePickerStatics.KDatePickerPadSize);
            }

            Widget? selectionOverlay = DatePickerStatics.CenterSelectionOverlay;

            if (Widget.SelectionOverlayBuilder is not null)
            {
                selectionOverlay = Widget.SelectionOverlayBuilder(
                    context,
                    selectedIndex: i,
                    columnCount: columnWidths.Count);
            }
            else if (firstColumn)
            {
                selectionOverlay = DatePickerStatics.StartSelectionOverlay;
            }
            else if (lastColumn)
            {
                selectionOverlay = DatePickerStatics.EndSelectionOverlay;
            }

            totalColumnWidths += width + (2.0 * DatePickerStatics.KDatePickerPadSize);

            pickers.Add(new LayoutId(
                id: i,
                child: pickerBuilders[i](
                    offAxisFraction,
                    (_, child) => new Padding(
                        firstColumn ? EdgeInsets.Zero : padding,
                        new Align(
                            alignment: lastColumn ? _alignCenterLeft : _alignCenterRight,
                            child: new SizedBox(
                                width: width + DatePickerStatics.KDatePickerPadSize,
                                child: new Align(
                                    alignment: firstColumn ? _alignCenterLeft : _alignCenterRight,
                                    child: child)))),
                    selectionOverlay)));
        }

        double maxPickerWidth = totalColumnWidths > DatePickerStatics.KPickerWidth
            ? totalColumnWidths
            : DatePickerStatics.KPickerWidth;

        return MediaQuery.WithNoTextScaling(
            context,
            child: DefaultTextStyle.Merge(
                style: DatePickerStatics.KDefaultPickerTextStyle,
                child: new CustomMultiChildLayout(
                    new DatePickerLayoutDelegate(
                        columnWidths: columnWidths,
                        textDirectionFactor: _textDirectionFactor,
                        maxWidth: maxPickerWidth),
                    pickers)));
    }
}

internal sealed class CupertinoDatePickerMonthYearState : State<CupertinoDatePicker>
{
    private readonly DatePickerDateOrder? _dateOrder;

    private int _textDirectionFactor;
    private CupertinoLocalizations _localizations = null!;

    // Alignment based on text direction. The variable name is self descriptive, however, when text direction is rtl,
    // alignment is reversed.
    private Alignment _alignCenterLeft;
    private Alignment _alignCenterRight;

    // The currently selected values of the picker.
    private int _selectedMonth;
    private int _selectedYear;

    // The controllers of the columns. They scroll the picker back to a valid date.
    private FixedExtentScrollController _monthController = null!;
    private FixedExtentScrollController _yearController = null!;

    private bool _isMonthPickerScrolling;
    private bool _isYearPickerScrolling;

    // Estimated width of columns.
    private readonly Dictionary<PickerColumnType, double> _estimatedColumnWidths = [];

    public CupertinoDatePickerMonthYearState(DatePickerDateOrder? dateOrder)
    {
        _dateOrder = dateOrder;
    }

    private bool IsScrolling => _isMonthPickerScrolling || _isYearPickerScrolling;

    public override void InitState()
    {
        base.InitState();
        _selectedMonth = Widget.InitialDateTime.Month;
        _selectedYear = Widget.InitialDateTime.Year;

        _monthController = new FixedExtentScrollController(initialItem: _selectedMonth - 1);
        _yearController = new FixedExtentScrollController(initialItem: _selectedYear);

        PaintingBinding.Instance.SystemFonts.AddListener(HandleSystemFontsChange);
    }

    // System fonts change might cause the text layout width to change.
    private void HandleSystemFontsChange() => SetState(RefreshEstimatedColumnWidths);

    public override void Dispose()
    {
        _monthController.Dispose();
        _yearController.Dispose();

        PaintingBinding.Instance.SystemFonts.RemoveListener(HandleSystemFontsChange);
        base.Dispose();
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();

        _textDirectionFactor = Directionality.Of(Context) == TextDirection.Ltr ? 1 : -1;
        _localizations = CupertinoLocalizations.Of(Context);

        _alignCenterLeft = _textDirectionFactor == 1 ? Alignment.CenterLeft : Alignment.CenterRight;
        _alignCenterRight = _textDirectionFactor == 1 ? Alignment.CenterRight : Alignment.CenterLeft;

        RefreshEstimatedColumnWidths();
    }

    private void RefreshEstimatedColumnWidths()
    {
        _estimatedColumnWidths[PickerColumnType.Month] = CupertinoDatePicker.GetColumnWidth(
            PickerColumnType.Month,
            _localizations,
            Context,
            false,
            standaloneMonth: Widget.Mode == CupertinoDatePickerMode.MonthYear);
        _estimatedColumnWidths[PickerColumnType.Year] = CupertinoDatePicker.GetColumnWidth(
            PickerColumnType.Year,
            _localizations,
            Context,
            false);
    }

    private Widget BuildMonthPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isMonthPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isMonthPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: new CupertinoPicker(
                scrollController: _monthController,
                offAxisFraction: offAxisFraction,
                itemExtent: DatePickerStatics.KItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                squeeze: DatePickerStatics.KSqueeze,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: index =>
                {
                    _selectedMonth = index + 1;
                    if (IsCurrentDateValid)
                    {
                        Widget.OnDateTimeChanged(
                            DatePickerStatics.Date(_selectedYear, _selectedMonth));
                    }
                },
                looping: true,
                selectionOverlay: selectionOverlay,
                children: DatePickerStatics.Generate(12, index =>
                {
                    int month = index + 1;
                    bool isInvalidMonth =
                        (Widget.MinimumDate?.Year == _selectedYear && Widget.MinimumDate?.Month > month)
                        || (Widget.MaximumDate?.Year == _selectedYear && Widget.MaximumDate?.Month < month);
                    string monthName = Widget.Mode == CupertinoDatePickerMode.MonthYear
                        ? _localizations.DatePickerStandaloneMonth(month)
                        : _localizations.DatePickerMonth(month);

                    Widget child = itemPositioningBuilder(
                        Context,
                        new Text(
                            monthName,
                            style: DatePickerStatics.ThemeTextStyle(Context, isValid: !isInvalidMonth)));
                    return isInvalidMonth ? new ExcludeSemantics(child: child) : child;
                })));
    }

    private Widget BuildYearPicker(
        double offAxisFraction,
        TransitionBuilder itemPositioningBuilder,
        Widget? selectionOverlay)
    {
        return new NotificationListener<ScrollNotification>(
            onNotification: notification =>
            {
                if (notification is ScrollStartNotification)
                {
                    _isYearPickerScrolling = true;
                }
                else if (notification is ScrollEndNotification)
                {
                    _isYearPickerScrolling = false;
                    PickerDidStopScrolling();
                }

                return false;
            },
            child: CupertinoPicker.Builder(
                scrollController: _yearController,
                offAxisFraction: offAxisFraction,
                itemExtent: DatePickerStatics.KItemExtent,
                useMagnifier: DatePickerStatics.KUseMagnifier,
                magnification: DatePickerStatics.KMagnification,
                backgroundColor: Widget.BackgroundColor,
                changeReportingBehavior: Widget.ChangeReportingBehavior,
                onSelectedItemChanged: index =>
                {
                    _selectedYear = index;
                    if (IsCurrentDateValid)
                    {
                        Widget.OnDateTimeChanged(
                            DatePickerStatics.Date(_selectedYear, _selectedMonth));
                    }
                },
                selectionOverlay: selectionOverlay,
                itemBuilder: (context, year) =>
                {
                    // .NET dates end with year 9999; Dart's do not.
                    if (year < Widget.MinimumYear || year > DateTime.MaxValue.Year)
                    {
                        return null;
                    }

                    if (year > Widget.MaximumYear)
                    {
                        return null;
                    }

                    bool isValidYear =
                        !(Widget.MinimumDate?.Year > year) && !(Widget.MaximumDate?.Year < year);

                    Widget child = itemPositioningBuilder(
                        context,
                        new Text(
                            _localizations.DatePickerYear(year),
                            style: DatePickerStatics.ThemeTextStyle(context, isValid: isValidYear)));
                    return isValidYear ? child : new ExcludeSemantics(child: child);
                }));
    }

    private bool IsCurrentDateValid
    {
        get
        {
            // The current date selection represents a range [minSelectedData, maxSelectDate].
            DateTime minSelectedDate = DatePickerStatics.Date(_selectedYear, _selectedMonth);
            DateTime maxSelectedDate = DatePickerStatics.Date(
                _selectedYear,
                _selectedMonth,
                Widget.InitialDateTime.Day + 1);

            bool minCheck = !(Widget.MinimumDate >= maxSelectedDate);
            bool maxCheck = Widget.MaximumDate < minSelectedDate;

            return minCheck && !maxCheck;
        }
    }

    // One or more pickers have just stopped scrolling.
    private void PickerDidStopScrolling()
    {
        // Call SetState to update the greyed out days/months/years, as the currently selected year/month may have
        // changed.
        SetState(static () => { });

        if (IsScrolling)
        {
            return;
        }

        // Whenever scrolling lands on an invalid entry, the picker automatically scrolls to a valid one.
        DateTime minSelectDate = DatePickerStatics.Date(_selectedYear, _selectedMonth);
        DateTime maxSelectDate = DatePickerStatics.Date(
            _selectedYear,
            _selectedMonth,
            Widget.InitialDateTime.Day + 1);

        bool minCheck = !(Widget.MinimumDate >= maxSelectDate);
        bool maxCheck = Widget.MaximumDate < minSelectDate;

        if (!minCheck || maxCheck)
        {
            // We have minCheck == !maxCheck.
            DateTime targetDate = minCheck ? Widget.MaximumDate!.Value : Widget.MinimumDate!.Value;
            ScrollToDate(targetDate);
        }
    }

    private void ScrollToDate(DateTime newDate)
    {
        SchedulerBinding.Instance.AddPostFrameCallback(
            _ =>
            {
                if (_selectedYear != newDate.Year)
                {
                    DatePickerStatics.AnimateColumnControllerToItem(_yearController, newDate.Year);
                }

                if (_selectedMonth != newDate.Month)
                {
                    DatePickerStatics.AnimateColumnControllerToItem(_monthController, newDate.Month - 1);
                }
            },
            debugLabel: "DatePicker.scrollToDate");
    }

    public override Widget Build(BuildContext context)
    {
        List<DatePickerColumnBuilder> pickerBuilders = [];
        List<double> columnWidths = [];

        DatePickerDateOrder datePickerDateOrder = _dateOrder ?? _localizations.DatePickerDateOrder;

        switch (datePickerDateOrder)
        {
            case DatePickerDateOrder.Mdy:
            case DatePickerDateOrder.Dmy:
                pickerBuilders = [BuildMonthPicker, BuildYearPicker];
                columnWidths =
                [
                    _estimatedColumnWidths[PickerColumnType.Month],
                    _estimatedColumnWidths[PickerColumnType.Year],
                ];
                break;
            case DatePickerDateOrder.Ymd:
            case DatePickerDateOrder.Ydm:
                pickerBuilders = [BuildYearPicker, BuildMonthPicker];
                columnWidths =
                [
                    _estimatedColumnWidths[PickerColumnType.Year],
                    _estimatedColumnWidths[PickerColumnType.Month],
                ];
                break;
        }

        var pickers = new List<Widget>();
        double totalColumnWidths = 3.0 * DatePickerStatics.KDatePickerPadSize;

        for (int i = 0; i < columnWidths.Count; i++)
        {
            double width = columnWidths[i];
            bool firstColumn = i == 0;
            bool lastColumn = i == columnWidths.Count - 1;
            double offAxisFraction = _textDirectionFactor * (firstColumn ? -0.3 : 0.5);

            totalColumnWidths += width + (2.0 * DatePickerStatics.KDatePickerPadSize);

            Widget? selectionOverlay = DatePickerStatics.CenterSelectionOverlay;

            if (Widget.SelectionOverlayBuilder is not null)
            {
                selectionOverlay = Widget.SelectionOverlayBuilder(
                    context,
                    selectedIndex: i,
                    columnCount: columnWidths.Count);
            }
            else if (firstColumn)
            {
                selectionOverlay = DatePickerStatics.StartSelectionOverlay;
            }
            else if (lastColumn)
            {
                selectionOverlay = DatePickerStatics.EndSelectionOverlay;
            }

            pickers.Add(new LayoutId(
                id: i,
                child: pickerBuilders[i](
                    offAxisFraction,
                    (_, child) =>
                    {
                        Widget contents = new Align(
                            alignment: lastColumn ? _alignCenterLeft : _alignCenterRight,
                            child: new SizedBox(
                                width: width + DatePickerStatics.KDatePickerPadSize,
                                child: new Align(
                                    alignment: firstColumn ? _alignCenterLeft : _alignCenterRight,
                                    child: child)));
                        if (firstColumn)
                        {
                            return contents;
                        }

                        EdgeInsets padding = EdgeInsets.Only(right: DatePickerStatics.KDatePickerPadSize);
                        return new Padding(_textDirectionFactor == -1 ? padding.Flipped : padding, contents);
                    },
                    selectionOverlay)));
        }

        double maxPickerWidth = totalColumnWidths > DatePickerStatics.KPickerWidth
            ? totalColumnWidths
            : DatePickerStatics.KPickerWidth;

        return MediaQuery.WithNoTextScaling(
            context,
            child: DefaultTextStyle.Merge(
                style: DatePickerStatics.KDefaultPickerTextStyle,
                child: new CustomMultiChildLayout(
                    new DatePickerLayoutDelegate(
                        columnWidths: columnWidths,
                        textDirectionFactor: _textDirectionFactor,
                        maxWidth: maxPickerWidth),
                    pickers)));
    }
}

public enum CupertinoTimerPickerMode
{
    Hm,
    Ms,
    Hms,
}

public sealed class CupertinoTimerPicker : StatefulWidget
{
    public CupertinoTimerPicker(
        Action<TimeSpan> onTimerDurationChanged,
        CupertinoTimerPickerMode mode = CupertinoTimerPickerMode.Hms,
        TimeSpan? initialTimerDuration = null,
        int minuteInterval = 1,
        int secondInterval = 1,
        AlignmentGeometry alignment = default,
        Color? backgroundColor = null,
        double itemExtent = DatePickerStatics.KItemExtent,
        ChangeReportingBehavior changeReportingBehavior = ChangeReportingBehavior.OnScrollUpdate,
        SelectionOverlayBuilder? selectionOverlayBuilder = null,
        Key? key = null) : base(key)
    {
        ArgumentNullException.ThrowIfNull(onTimerDurationChanged);
        TimeSpan effectiveDuration = initialTimerDuration ?? TimeSpan.Zero;
        if (effectiveDuration < TimeSpan.Zero || effectiveDuration >= TimeSpan.FromDays(1.0))
        {
            throw new ArgumentOutOfRangeException(nameof(initialTimerDuration));
        }

        CupertinoDatePicker.ValidateInterval(minuteInterval, nameof(minuteInterval));
        if (secondInterval <= 0 || 60 % secondInterval != 0)
        {
            throw new ArgumentException(
                "second interval is not a positive integer factor of 60",
                nameof(secondInterval));
        }

        if ((int)effectiveDuration.TotalMinutes % minuteInterval != 0)
        {
            throw new ArgumentException(nameof(initialTimerDuration));
        }

        if ((int)effectiveDuration.TotalSeconds % secondInterval != 0)
        {
            throw new ArgumentException(nameof(initialTimerDuration));
        }

        if (!(itemExtent > 0.0))
        {
            throw new ArgumentOutOfRangeException(nameof(itemExtent), "item extent should be greater than 0");
        }

        Mode = mode;
        InitialTimerDuration = effectiveDuration;
        MinuteInterval = minuteInterval;
        SecondInterval = secondInterval;
        Alignment = alignment == default ? Plumix.Rendering.Alignment.Center : alignment;
        BackgroundColor = backgroundColor;
        ItemExtent = itemExtent;
        OnTimerDurationChanged = onTimerDurationChanged;
        ChangeReportingBehavior = changeReportingBehavior;
        SelectionOverlayBuilder = selectionOverlayBuilder;
    }

    public CupertinoTimerPickerMode Mode { get; }

    public TimeSpan InitialTimerDuration { get; }

    public int MinuteInterval { get; }

    public int SecondInterval { get; }

    public AlignmentGeometry Alignment { get; }

    public Color? BackgroundColor { get; }

    public double ItemExtent { get; }

    public Action<TimeSpan> OnTimerDurationChanged { get; }

    public ChangeReportingBehavior ChangeReportingBehavior { get; }

    public SelectionOverlayBuilder? SelectionOverlayBuilder { get; }

    public override State CreateState() => new CupertinoTimerPickerState();
}

internal sealed class CupertinoTimerPickerState : State<CupertinoTimerPicker>
{
    private TextDirection _textDirection;
    private CupertinoLocalizations _localizations = null!;

    // The currently selected values of the picker.
    private int? _selectedHour;
    private int _selectedMinute;
    private int? _selectedSecond;

    // On iOS the selected values won't be reported until the scrolling fully stops. The values below are the latest
    // selected values when the picker comes to a full stop.
    private int? _lastSelectedHour;
    private int? _lastSelectedMinute;
    private int? _lastSelectedSecond;

    private readonly TextPainter _textPainter = new();
    private readonly string[] _numbers = ["9", "8", "7", "6", "5", "4", "3", "2", "1", "0"];
    private double _numberLabelWidth;
    private double _numberLabelHeight;
    private double _numberLabelBaseline;

    private double _hourLabelWidth;
    private double _minuteLabelWidth;
    private double _secondLabelWidth;

    private double _totalWidth;
    private double _pickerColumnWidth;

    private FixedExtentScrollController? _hourScrollController;
    private FixedExtentScrollController? _minuteScrollController;
    private FixedExtentScrollController? _secondScrollController;

    private int TextDirectionFactor => _textDirection == TextDirection.Ltr ? 1 : -1;

    public override void InitState()
    {
        base.InitState();

        _selectedMinute = Widget.InitialTimerDuration.Minutes;

        if (Widget.Mode != CupertinoTimerPickerMode.Ms)
        {
            _selectedHour = (int)Widget.InitialTimerDuration.TotalHours;
        }

        if (Widget.Mode != CupertinoTimerPickerMode.Hm)
        {
            _selectedSecond = Widget.InitialTimerDuration.Seconds;
        }

        PaintingBinding.Instance.SystemFonts.AddListener(HandleSystemFontsChange);
    }

    private void HandleSystemFontsChange()
    {
        SetState(() =>
        {
            // System fonts change might cause the text layout width to change.
            _textPainter.MarkNeedsLayout();
            MeasureLabelMetrics();
        });
    }

    public override void Dispose()
    {
        PaintingBinding.Instance.SystemFonts.RemoveListener(HandleSystemFontsChange);
        _textPainter.Dispose();

        _hourScrollController?.Dispose();
        _minuteScrollController?.Dispose();
        _secondScrollController?.Dispose();
        base.Dispose();
    }

    public override void DidUpdateWidget(CupertinoTimerPicker oldWidget)
    {
        base.DidUpdateWidget(oldWidget);

        DebugAssertions.Assert(
            oldWidget.Mode == Widget.Mode,
            "The CupertinoTimerPicker's mode cannot change once it's built");
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();

        _textDirection = Directionality.Of(Context);
        _localizations = CupertinoLocalizations.Of(Context);

        MeasureLabelMetrics();
    }

    private void MeasureLabelMetrics()
    {
        _textPainter.TextDirection = _textDirection;
        TextStyle textStyle = TextStyleFrom(Context, DatePickerStatics.KTimerPickerMagnification);

        double maxWidth = double.NegativeInfinity;
        string? widestNumber = null;

        // Assumes that:
        // - 2-digit numbers are always wider than 1-digit numbers.
        // - There's at least one number in 1-9 that's wider than or equal to 0.
        // - The widest 2-digit number is composed of 2 same 1-digit numbers that has the biggest width.
        // - If two different 1-digit numbers are of the same width, their corresponding 2 digit numbers are of the same
        //   width.
        foreach (string input in _numbers)
        {
            _textPainter.Text = new TextSpan(text: input, style: textStyle);
            _textPainter.Layout();

            if (_textPainter.MaxIntrinsicWidth > maxWidth)
            {
                maxWidth = _textPainter.MaxIntrinsicWidth;
                widestNumber = input;
            }
        }

        _textPainter.Text = new TextSpan(text: $"{widestNumber}{widestNumber}", style: textStyle);

        _textPainter.Layout();
        _numberLabelWidth = _textPainter.MaxIntrinsicWidth;
        _numberLabelHeight = _textPainter.Height;
        _numberLabelBaseline = _textPainter.ComputeDistanceToActualBaseline(TextBaseline.Alphabetic);

        _minuteLabelWidth = MeasureLabelsMaxWidth(_localizations.TimerPickerMinuteLabels, textStyle);

        if (Widget.Mode != CupertinoTimerPickerMode.Ms)
        {
            _hourLabelWidth = MeasureLabelsMaxWidth(_localizations.TimerPickerHourLabels, textStyle);
        }

        if (Widget.Mode != CupertinoTimerPickerMode.Hm)
        {
            _secondLabelWidth = MeasureLabelsMaxWidth(_localizations.TimerPickerSecondLabels, textStyle);
        }
    }

    // Measures all possible time text labels and return maximum width.
    private double MeasureLabelsMaxWidth(IReadOnlyList<string?> labels, TextStyle style)
    {
        double maxWidth = double.NegativeInfinity;
        foreach (string? label in labels)
        {
            if (label is null)
            {
                continue;
            }

            _textPainter.Text = new TextSpan(text: label, style: style);
            _textPainter.Layout();
            if (_textPainter.MaxIntrinsicWidth > maxWidth)
            {
                maxWidth = _textPainter.MaxIntrinsicWidth;
            }
        }

        return maxWidth;
    }

    // Builds a text label with scale factor 1.0 and font weight semi-bold. `pickerPadding` is the additional padding
    // the corresponding picker has to apply around the `Text`, in order to extend its separators towards the
    // closest horizontal edge of the encompassing widget.
    private Widget BuildLabel(string text, EdgeInsetsDirectional pickerPadding)
    {
        EdgeInsetsDirectional padding = EdgeInsetsDirectional.Only(
            start: _numberLabelWidth + DatePickerStatics.KTimerPickerLabelPadSize + pickerPadding.Start);

        return new IgnorePointer(
            child: new Padding(
                padding.Resolve(_textDirection),
                new Align(
                    alignment: AlignmentDirectional.CenterStart.Resolve(_textDirection),
                    child: new SizedBox(
                        height: _numberLabelHeight,
                        child: new Baseline(
                            baseline: _numberLabelBaseline,
                            baselineType: TextBaseline.Alphabetic,
                            child: new Text(
                                text,
                                style: new TextStyle(
                                    FontSize: DatePickerStatics.KTimerPickerLabelFontSize,
                                    FontWeight: FontWeight.W600),
                                maxLines: 1,
                                softWrap: false))))));
    }

    // The picker has to be wider than its content, since the separators are part of the picker.
    private Widget BuildPickerNumberLabel(string text, EdgeInsetsDirectional padding)
    {
        return new SizedBox(
            width: DatePickerStatics.KTimerPickerColumnIntrinsicWidth + padding.Start + padding.End,
            child: new Padding(
                padding.Resolve(_textDirection),
                new Align(
                    alignment: AlignmentDirectional.CenterStart.Resolve(_textDirection),
                    child: new SizedBox(
                        width: _numberLabelWidth,
                        child: new Align(
                            alignment: AlignmentDirectional.CenterEnd.Resolve(_textDirection),
                            child: new Text(
                                text,
                                softWrap: false,
                                maxLines: 1,
                                overflow: TextOverflow.Visible))))));
    }

    private Widget BuildHourPicker(EdgeInsetsDirectional additionalPadding, Widget? selectionOverlay)
    {
        _hourScrollController ??= new FixedExtentScrollController(initialItem: _selectedHour!.Value);
        return new CupertinoPicker(
            scrollController: _hourScrollController,
            magnification: DatePickerStatics.KMagnification,
            offAxisFraction: CalculateOffAxisFraction(additionalPadding.Start, 0),
            itemExtent: Widget.ItemExtent,
            backgroundColor: Widget.BackgroundColor,
            squeeze: DatePickerStatics.KSqueeze,
            changeReportingBehavior: Widget.ChangeReportingBehavior,
            onSelectedItemChanged: index => SetState(() =>
            {
                _selectedHour = index;
                ReportDuration();
            }),
            selectionOverlay: selectionOverlay,
            children: DatePickerStatics.Generate(24, index =>
            {
                int hour = index;
                string label = _localizations.TimerPickerHourLabel(hour) ?? string.Empty;
                string semanticsLabel = TextDirectionFactor == 1
                    ? _localizations.TimerPickerHour(hour) + label
                    : label + _localizations.TimerPickerHour(hour);

                return new Semantics(
                    label: semanticsLabel,
                    excludeSemantics: true,
                    child: BuildPickerNumberLabel(_localizations.TimerPickerHour(hour), additionalPadding));
            }));
    }

    private Widget BuildHourColumn(EdgeInsetsDirectional additionalPadding, Widget? selectionOverlay)
    {
        additionalPadding = EdgeInsetsDirectional.Only(
            start: Math.Max(additionalPadding.Start, 0.0),
            end: Math.Max(additionalPadding.End, 0.0));

        return new Stack(
            children:
            [
                new NotificationListener<ScrollEndNotification>(
                    onNotification: _ =>
                    {
                        SetState(() => _lastSelectedHour = _selectedHour);
                        return false;
                    },
                    child: BuildHourPicker(additionalPadding, selectionOverlay)),
                BuildLabel(
                    _localizations.TimerPickerHourLabel(_lastSelectedHour ?? _selectedHour!.Value)
                    ?? string.Empty,
                    additionalPadding),
            ]);
    }

    private Widget BuildMinutePicker(EdgeInsetsDirectional additionalPadding, Widget? selectionOverlay)
    {
        _minuteScrollController ??= new FixedExtentScrollController(
            initialItem: _selectedMinute / Widget.MinuteInterval);
        return new CupertinoPicker(
            scrollController: _minuteScrollController,
            magnification: DatePickerStatics.KMagnification,
            offAxisFraction: CalculateOffAxisFraction(
                additionalPadding.Start,
                Widget.Mode == CupertinoTimerPickerMode.Ms ? 0 : 1),
            itemExtent: Widget.ItemExtent,
            backgroundColor: Widget.BackgroundColor,
            squeeze: DatePickerStatics.KSqueeze,
            looping: true,
            changeReportingBehavior: Widget.ChangeReportingBehavior,
            onSelectedItemChanged: index => SetState(() =>
            {
                _selectedMinute = index * Widget.MinuteInterval;
                ReportDuration();
            }),
            selectionOverlay: selectionOverlay,
            children: DatePickerStatics.Generate(60 / Widget.MinuteInterval, index =>
            {
                int minute = index * Widget.MinuteInterval;
                string label = _localizations.TimerPickerMinuteLabel(minute) ?? string.Empty;
                string semanticsLabel = TextDirectionFactor == 1
                    ? _localizations.TimerPickerMinute(minute) + label
                    : label + _localizations.TimerPickerMinute(minute);

                return new Semantics(
                    label: semanticsLabel,
                    excludeSemantics: true,
                    child: BuildPickerNumberLabel(_localizations.TimerPickerMinute(minute), additionalPadding));
            }));
    }

    private Widget BuildMinuteColumn(EdgeInsetsDirectional additionalPadding, Widget? selectionOverlay)
    {
        additionalPadding = EdgeInsetsDirectional.Only(
            start: Math.Max(additionalPadding.Start, 0.0),
            end: Math.Max(additionalPadding.End, 0.0));

        return new Stack(
            children:
            [
                new NotificationListener<ScrollEndNotification>(
                    onNotification: _ =>
                    {
                        SetState(() => _lastSelectedMinute = _selectedMinute);
                        return false;
                    },
                    child: BuildMinutePicker(additionalPadding, selectionOverlay)),
                BuildLabel(
                    _localizations.TimerPickerMinuteLabel(_lastSelectedMinute ?? _selectedMinute) ?? string.Empty,
                    additionalPadding),
            ]);
    }

    private Widget BuildSecondPicker(EdgeInsetsDirectional additionalPadding, Widget? selectionOverlay)
    {
        _secondScrollController ??= new FixedExtentScrollController(
            initialItem: _selectedSecond!.Value / Widget.SecondInterval);
        return new CupertinoPicker(
            scrollController: _secondScrollController,
            magnification: DatePickerStatics.KMagnification,
            offAxisFraction: CalculateOffAxisFraction(
                additionalPadding.Start,
                Widget.Mode == CupertinoTimerPickerMode.Ms ? 1 : 2),
            itemExtent: Widget.ItemExtent,
            backgroundColor: Widget.BackgroundColor,
            squeeze: DatePickerStatics.KSqueeze,
            looping: true,
            changeReportingBehavior: Widget.ChangeReportingBehavior,
            onSelectedItemChanged: index => SetState(() =>
            {
                _selectedSecond = index * Widget.SecondInterval;
                ReportDuration();
            }),
            selectionOverlay: selectionOverlay,
            children: DatePickerStatics.Generate(60 / Widget.SecondInterval, index =>
            {
                int second = index * Widget.SecondInterval;
                string label = _localizations.TimerPickerSecondLabel(second) ?? string.Empty;
                string semanticsLabel = TextDirectionFactor == 1
                    ? _localizations.TimerPickerSecond(second) + label
                    : label + _localizations.TimerPickerSecond(second);

                return new Semantics(
                    label: semanticsLabel,
                    excludeSemantics: true,
                    child: BuildPickerNumberLabel(_localizations.TimerPickerSecond(second), additionalPadding));
            }));
    }

    private Widget BuildSecondColumn(EdgeInsetsDirectional additionalPadding, Widget? selectionOverlay)
    {
        additionalPadding = EdgeInsetsDirectional.Only(
            start: Math.Max(additionalPadding.Start, 0.0),
            end: Math.Max(additionalPadding.End, 0.0));

        return new Stack(
            children:
            [
                new NotificationListener<ScrollEndNotification>(
                    onNotification: _ =>
                    {
                        SetState(() => _lastSelectedSecond = _selectedSecond);
                        return false;
                    },
                    child: BuildSecondPicker(additionalPadding, selectionOverlay)),
                BuildLabel(
                    _localizations.TimerPickerSecondLabel(_lastSelectedSecond ?? _selectedSecond!.Value)
                    ?? string.Empty,
                    additionalPadding),
            ]);
    }

    private void ReportDuration() => Widget.OnTimerDurationChanged(
        new TimeSpan(_selectedHour ?? 0, _selectedMinute, _selectedSecond ?? 0));

    // Returns the [CupertinoTextThemeData.PickerTextStyle] and magnifies the fontSize by [magnification].
    private static TextStyle TextStyleFrom(BuildContext context, double magnification = 1.0)
    {
        TextStyle textStyle = CupertinoTheme.Of(context).TextTheme.PickerTextStyle;
        return textStyle.CopyWith(
            color: CupertinoDynamicColor.MaybeResolve(textStyle.Color, context),
            fontSize: textStyle.FontSize!.Value * magnification);
    }

    // Calculate the number label center point by padding start and position to get a reasonable offAxisFraction.
    private double CalculateOffAxisFraction(double paddingStart, int position)
    {
        double centerPoint = paddingStart + (_numberLabelWidth / 2.0);

        // Compute the offAxisFraction needed to be straight within the pickerColumn.
        double pickerColumnOffAxisFraction = 0.5 - (centerPoint / _pickerColumnWidth);
        // Position is to calculate the reasonable offAxisFraction in the picker.
        double timerPickerOffAxisFraction =
            0.5 - ((centerPoint + (_pickerColumnWidth * position)) / _totalWidth);
        return (pickerColumnOffAxisFraction - timerPickerOffAxisFraction) * TextDirectionFactor;
    }

    public override Widget Build(BuildContext context)
    {
        return new LayoutBuilder((layoutContext, constraints) =>
        {
            // The timer picker can be divided into columns corresponding to hour, minute, and second. Each column
            // consists of a scrollable and a fixed label on top of it.
            Widget[] columns;

            if (Widget.Mode == CupertinoTimerPickerMode.Hms)
            {
                // Pad the widget to make it as wide as `KPickerWidth`.
                _pickerColumnWidth = DatePickerStatics.KTimerPickerColumnIntrinsicWidth
                                     + (DatePickerStatics.KTimerPickerHalfColumnPadding * 2.0);
                _totalWidth = _pickerColumnWidth * 3.0;
            }
            else
            {
                // The default totalWidth for 2-column modes.
                _totalWidth = DatePickerStatics.KPickerWidth;
                _pickerColumnWidth = _totalWidth / 2.0;
            }

            if (constraints.MaxWidth < _totalWidth)
            {
                _totalWidth = constraints.MaxWidth;
                _pickerColumnWidth = _totalWidth / (Widget.Mode == CupertinoTimerPickerMode.Hms ? 3.0 : 2.0);
            }

            double baseLabelContentWidth = _numberLabelWidth + DatePickerStatics.KTimerPickerLabelPadSize;
            double minuteLabelContentWidth = baseLabelContentWidth + _minuteLabelWidth;

            switch (Widget.Mode)
            {
                case CupertinoTimerPickerMode.Hm:
                {
                    // Pad the widget to make it as wide as `KPickerWidth`.
                    double hourLabelContentWidth = baseLabelContentWidth + _hourLabelWidth;
                    double hourColumnStartPadding = AtLeastMinPadding(
                        _pickerColumnWidth
                        - hourLabelContentWidth
                        - DatePickerStatics.KTimerPickerHalfColumnPadding);
                    double minuteColumnEndPadding = AtLeastMinPadding(
                        _pickerColumnWidth
                        - minuteLabelContentWidth
                        - DatePickerStatics.KTimerPickerHalfColumnPadding);

                    columns =
                    [
                        BuildHourColumn(
                            EdgeInsetsDirectional.Only(
                                start: hourColumnStartPadding,
                                end: _pickerColumnWidth - hourColumnStartPadding - hourLabelContentWidth),
                            SelectionOverlay(layoutContext, 0, 2, DatePickerStatics.StartSelectionOverlay)),
                        BuildMinuteColumn(
                            EdgeInsetsDirectional.Only(
                                start: _pickerColumnWidth - minuteColumnEndPadding - minuteLabelContentWidth,
                                end: minuteColumnEndPadding),
                            SelectionOverlay(layoutContext, 1, 2, DatePickerStatics.EndSelectionOverlay)),
                    ];
                    break;
                }

                case CupertinoTimerPickerMode.Ms:
                {
                    double secondLabelContentWidth = baseLabelContentWidth + _secondLabelWidth;
                    double secondColumnEndPadding = AtLeastMinPadding(
                        _pickerColumnWidth
                        - secondLabelContentWidth
                        - DatePickerStatics.KTimerPickerHalfColumnPadding);
                    double minuteColumnStartPadding = AtLeastMinPadding(
                        _pickerColumnWidth
                        - minuteLabelContentWidth
                        - DatePickerStatics.KTimerPickerHalfColumnPadding);

                    columns =
                    [
                        BuildMinuteColumn(
                            EdgeInsetsDirectional.Only(
                                start: minuteColumnStartPadding,
                                end: _pickerColumnWidth - minuteColumnStartPadding - minuteLabelContentWidth),
                            SelectionOverlay(layoutContext, 0, 2, DatePickerStatics.StartSelectionOverlay)),
                        BuildSecondColumn(
                            EdgeInsetsDirectional.Only(
                                start: _pickerColumnWidth - secondColumnEndPadding - minuteLabelContentWidth,
                                end: secondColumnEndPadding),
                            SelectionOverlay(layoutContext, 1, 2, DatePickerStatics.EndSelectionOverlay)),
                    ];
                    break;
                }

                default:
                {
                    double hourColumnEndPadding =
                        _pickerColumnWidth
                        - baseLabelContentWidth
                        - _hourLabelWidth
                        - DatePickerStatics.KTimerPickerMinHorizontalPadding;
                    double minuteColumnPadding = (_pickerColumnWidth - minuteLabelContentWidth) / 2.0;
                    double secondColumnStartPadding =
                        _pickerColumnWidth
                        - baseLabelContentWidth
                        - _secondLabelWidth
                        - DatePickerStatics.KTimerPickerMinHorizontalPadding;

                    columns =
                    [
                        BuildHourColumn(
                            EdgeInsetsDirectional.Only(
                                start: DatePickerStatics.KTimerPickerMinHorizontalPadding,
                                end: Math.Max(hourColumnEndPadding, 0.0)),
                            SelectionOverlay(layoutContext, 0, 3, DatePickerStatics.StartSelectionOverlay)),
                        BuildMinuteColumn(
                            EdgeInsetsDirectional.Only(start: minuteColumnPadding, end: minuteColumnPadding),
                            SelectionOverlay(layoutContext, 1, 3, DatePickerStatics.CenterSelectionOverlay)),
                        BuildSecondColumn(
                            EdgeInsetsDirectional.Only(
                                start: Math.Max(secondColumnStartPadding, 0.0),
                                end: DatePickerStatics.KTimerPickerMinHorizontalPadding),
                            SelectionOverlay(layoutContext, 2, 3, DatePickerStatics.EndSelectionOverlay)),
                    ];
                    break;
                }
            }

            Widget contents = new SizedBox(
                width: _totalWidth,
                height: DatePickerStatics.KPickerHeight,
                child: new DefaultTextStyle(
                    style: TextStyleFrom(layoutContext),
                    child: new Row(children: Array.ConvertAll<Widget, Widget>(columns, child => new Expanded(child)))));
            Color? color = CupertinoDynamicColor.MaybeResolve(Widget.BackgroundColor, layoutContext);
            if (color is not null)
            {
                contents = new ColoredBox(color, child: contents);
            }

            CupertinoThemeData themeData = CupertinoTheme.Of(layoutContext);

            // The native iOS picker's text scaling is fixed, so we will also fix it as well in our picker.
            return MediaQuery.WithNoTextScaling(
                layoutContext,
                child: new CupertinoTheme(
                    data: themeData.CopyWith(
                        textTheme: themeData.TextTheme.CopyWith(
                            pickerTextStyle: TextStyleFrom(
                                layoutContext,
                                DatePickerStatics.KTimerPickerMagnification))),
                    child: new Align(alignment: Widget.Alignment, child: contents)));
        });
    }

    private static double AtLeastMinPadding(double padding) =>
        padding < DatePickerStatics.KTimerPickerMinHorizontalPadding
            ? DatePickerStatics.KTimerPickerMinHorizontalPadding
            : padding;

    private Widget? SelectionOverlay(
        BuildContext context,
        int selectedIndex,
        int columnCount,
        Widget defaultOverlay)
    {
        return Widget.SelectionOverlayBuilder is null
            ? defaultOverlay
            : Widget.SelectionOverlayBuilder(context, selectedIndex: selectedIndex, columnCount: columnCount);
    }
}
