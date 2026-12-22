using System.Globalization;
using Plumix.Gestures;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/time_picker.dart

public enum TimePickerEntryMode
{
    Dial,
    Input,
    DialOnly,
    InputOnly,
}

public delegate void EntryModeChangeCallback(TimePickerEntryMode mode);

public delegate Widget TimePickerTransitionBuilder(BuildContext context, Widget child);

internal enum HourMinuteMode
{
    Hour,
    Minute,
}

internal enum HourDialType
{
    TwentyFourHour,
    TwentyFourHourDoubleRing,
    TwelveHour,
}

internal enum TimePickerAspect
{
    Use24HourFormat,
    UseMaterial3,
    EntryMode,
    HourMinuteMode,
    OnHourMinuteModeChanged,
    OnHourDoubleTapped,
    OnMinuteDoubleTapped,
    HourDialType,
    SelectedTime,
    OnSelectedTimeChanged,
    Orientation,
    Theme,
    DefaultTheme,
}

internal static class TimePickerConstants
{
    internal static readonly TimeSpan DialogSizeAnimationDuration = TimeSpan.FromMilliseconds(200);
    internal static readonly TimeSpan DialAnimateDuration = TimeSpan.FromMilliseconds(200);
    internal static readonly TimeSpan VibrateCommitDelay = TimeSpan.FromMilliseconds(100);
    internal const double TwoPi = 2 * Math.PI;
    internal const double HeaderLandscapeWidth = 216;
    internal const double InnerDialOffset = 28;
    internal const double DialMinRadius = 50;
    internal const double DialPadding = 28;
}

internal sealed class TimePickerModel : InheritedModel<TimePickerAspect>
{
    public TimePickerModel(
        TimePickerEntryMode entryMode,
        HourMinuteMode hourMinuteMode,
        Action<HourMinuteMode> onHourMinuteModeChanged,
        Action onHourDoubleTapped,
        Action onMinuteDoubleTapped,
        TimeOfDay selectedTime,
        Action<TimeOfDay> onSelectedTimeChanged,
        bool use24HourFormat,
        bool useMaterial3,
        HourDialType hourDialType,
        Orientation orientation,
        TimePickerThemeData theme,
        TimePickerDefaults defaultTheme,
        Widget child,
        Key? key = null) : base(child, key)
    {
        EntryMode = entryMode;
        HourMinuteMode = hourMinuteMode;
        OnHourMinuteModeChanged = onHourMinuteModeChanged;
        OnHourDoubleTapped = onHourDoubleTapped;
        OnMinuteDoubleTapped = onMinuteDoubleTapped;
        SelectedTime = selectedTime;
        OnSelectedTimeChanged = onSelectedTimeChanged;
        Use24HourFormat = use24HourFormat;
        UseMaterial3 = useMaterial3;
        HourDialType = hourDialType;
        Orientation = orientation;
        Theme = theme;
        DefaultTheme = defaultTheme;
    }

    public TimePickerEntryMode EntryMode { get; }
    public HourMinuteMode HourMinuteMode { get; }
    public Action<HourMinuteMode> OnHourMinuteModeChanged { get; }
    public Action OnHourDoubleTapped { get; }
    public Action OnMinuteDoubleTapped { get; }
    public TimeOfDay SelectedTime { get; }
    public Action<TimeOfDay> OnSelectedTimeChanged { get; }
    public bool Use24HourFormat { get; }
    public bool UseMaterial3 { get; }
    public HourDialType HourDialType { get; }
    public Orientation Orientation { get; }
    public TimePickerThemeData Theme { get; }
    public TimePickerDefaults DefaultTheme { get; }
    private static TimePickerModel Of(BuildContext context, TimePickerAspect aspect) =>
        InheritFrom<TimePickerModel>(context, aspect)
        ?? throw new InvalidOperationException("No TimePickerModel found in context.");

    public static TimePickerEntryMode EntryModeOf(BuildContext context) =>
        Of(context, TimePickerAspect.EntryMode).EntryMode;

    public static HourMinuteMode HourMinuteModeOf(BuildContext context) =>
        Of(context, TimePickerAspect.HourMinuteMode).HourMinuteMode;

    public static TimeOfDay SelectedTimeOf(BuildContext context) =>
        Of(context, TimePickerAspect.SelectedTime).SelectedTime;

    public static bool Use24HourFormatOf(BuildContext context) =>
        Of(context, TimePickerAspect.Use24HourFormat).Use24HourFormat;

    public static bool UseMaterial3Of(BuildContext context) =>
        Of(context, TimePickerAspect.UseMaterial3).UseMaterial3;

    public static HourDialType HourDialTypeOf(BuildContext context) =>
        Of(context, TimePickerAspect.HourDialType).HourDialType;

    public static Orientation OrientationOf(BuildContext context) =>
        Of(context, TimePickerAspect.Orientation).Orientation;

    public static TimePickerThemeData ThemeOf(BuildContext context) =>
        Of(context, TimePickerAspect.Theme).Theme;

    public static TimePickerDefaults DefaultThemeOf(BuildContext context) =>
        Of(context, TimePickerAspect.DefaultTheme).DefaultTheme;

    public static Action OnHourDoubleTappedOf(BuildContext context) =>
        Of(context, TimePickerAspect.OnHourDoubleTapped).OnHourDoubleTapped;

    public static Action OnMinuteDoubleTappedOf(BuildContext context) =>
        Of(context, TimePickerAspect.OnMinuteDoubleTapped).OnMinuteDoubleTapped;

    public static void SetSelectedTime(BuildContext context, TimeOfDay value) =>
        Of(context, TimePickerAspect.OnSelectedTimeChanged).OnSelectedTimeChanged(value);

    public static void SetHourMinuteMode(BuildContext context, HourMinuteMode value) =>
        Of(context, TimePickerAspect.OnHourMinuteModeChanged).OnHourMinuteModeChanged(value);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        var old = (TimePickerModel)oldWidget;
        return Use24HourFormat != old.Use24HourFormat
               || UseMaterial3 != old.UseMaterial3
               || EntryMode != old.EntryMode
               || HourMinuteMode != old.HourMinuteMode
               || OnHourMinuteModeChanged != old.OnHourMinuteModeChanged
               || OnHourDoubleTapped != old.OnHourDoubleTapped
               || OnMinuteDoubleTapped != old.OnMinuteDoubleTapped
               || HourDialType != old.HourDialType
               || SelectedTime != old.SelectedTime
               || OnSelectedTimeChanged != old.OnSelectedTimeChanged
               || Orientation != old.Orientation
               || !Equals(Theme, old.Theme)
               || !ReferenceEquals(DefaultTheme, old.DefaultTheme);
    }

    protected override bool UpdateShouldNotifyDependent(
        InheritedModel<TimePickerAspect> oldWidget,
        IReadOnlySet<TimePickerAspect> dependencies)
    {
        var old = (TimePickerModel)oldWidget;
        if (Use24HourFormat != old.Use24HourFormat
            && dependencies.Contains(TimePickerAspect.Use24HourFormat)) return true;
        if (UseMaterial3 != old.UseMaterial3
            && dependencies.Contains(TimePickerAspect.UseMaterial3)) return true;
        if (EntryMode != old.EntryMode && dependencies.Contains(TimePickerAspect.EntryMode)) return true;
        if (HourMinuteMode != old.HourMinuteMode
            && dependencies.Contains(TimePickerAspect.HourMinuteMode)) return true;
        if (OnHourMinuteModeChanged != old.OnHourMinuteModeChanged
            && dependencies.Contains(TimePickerAspect.OnHourMinuteModeChanged)) return true;
        if (OnHourDoubleTapped != old.OnHourDoubleTapped
            && dependencies.Contains(TimePickerAspect.OnHourDoubleTapped)) return true;
        if (OnMinuteDoubleTapped != old.OnMinuteDoubleTapped
            && dependencies.Contains(TimePickerAspect.OnMinuteDoubleTapped)) return true;
        if (HourDialType != old.HourDialType
            && dependencies.Contains(TimePickerAspect.HourDialType)) return true;
        if (SelectedTime != old.SelectedTime
            && dependencies.Contains(TimePickerAspect.SelectedTime)) return true;
        if (OnSelectedTimeChanged != old.OnSelectedTimeChanged
            && dependencies.Contains(TimePickerAspect.OnSelectedTimeChanged)) return true;
        if (Orientation != old.Orientation
            && dependencies.Contains(TimePickerAspect.Orientation)) return true;
        if (!Equals(Theme, old.Theme) && dependencies.Contains(TimePickerAspect.Theme)) return true;
        if (!ReferenceEquals(DefaultTheme, old.DefaultTheme)
            && dependencies.Contains(TimePickerAspect.DefaultTheme)) return true;
        return false;
    }
}

internal sealed class DialTimePickerHeader : StatelessWidget
{
    public DialTimePickerHeader(string helpText, Key? key = null) : base(key)
    {
        HelpText = helpText;
    }

    public string HelpText { get; }

    public override Widget Build(BuildContext context)
    {
        var localizations = MaterialLocalizations.Of(context);
        var timeOfDayFormat = localizations.TimeOfDayFormat(TimePickerModel.Use24HourFormatOf(context));
        var orientation = TimePickerModel.OrientationOf(context);
        var theme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        bool useMaterial3 = TimePickerModel.UseMaterial3Of(context);
        var hourDialType = TimePickerModel.HourDialTypeOf(context);
        double dayPeriodHeight = orientation == Orientation.Portrait
            ? defaultTheme.DayPeriodPortraitSize.Height
            : defaultTheme.DayPeriodLandscapeSize.Height;
        double minInteractiveVerticalPadding = Math.Max(
            0,
            WidgetConstants.MinInteractiveDimension * (orientation == Orientation.Portrait ? 2 : 1) - dayPeriodHeight);
        var helpStyle = theme.HelpTextStyle ?? defaultTheme.HelpTextStyle;

        Widget selector = new Row(
            crossAxisAlignment: CrossAxisAlignment.Center,
            textDirection: TextDirection.Ltr,
            children:
            [
                new Expanded(new DialHourControl()),
                new TimeSelectorSeparator(timeOfDayFormat),
                new Expanded(new DialMinuteControl()),
            ]);

        Widget label = new Text(HelpText, style: helpStyle);

        if (orientation == Orientation.Portrait)
        {
            var rowChildren = new List<Widget> { new Expanded(selector) };
            if (hourDialType == HourDialType.TwelveHour) rowChildren.Add(new DayPeriodControl());

            return new Semantics(
                label: localizations.FormatTimeOfDay(
                    TimePickerModel.SelectedTimeOf(context),
                    MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false),
                child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    crossAxisAlignment: CrossAxisAlignment.Start,
                    children:
                    [
                        new Padding(
                            EdgeInsetsGeometry.DirectionalOnly(
                                bottom: (useMaterial3 ? 20 : 24) - (minInteractiveVerticalPadding / 2)),
                            label),
                        new Row(
                            textDirection: timeOfDayFormat == TimeOfDayFormat.ASpaceHColonMm
                                ? TextDirection.Rtl
                                : TextDirection.Ltr,
                            spacing: 12,
                            children: rowChildren),
                    ]));
        }

        var columnChildren = new List<Widget> { selector };
        if (hourDialType == HourDialType.TwelveHour) columnChildren.Add(new DayPeriodControl());

        return new Semantics(
            label: localizations.FormatTimeOfDay(
                TimePickerModel.SelectedTimeOf(context),
                MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false),
            child: new SizedBox(
                width: TimePickerConstants.HeaderLandscapeWidth,
                child: new Stack(
                    alignment: AlignmentDirectional.TopStart,
                    children:
                    [
                        label,
                        new Column(
                            verticalDirection: timeOfDayFormat == TimeOfDayFormat.ASpaceHColonMm
                                ? VerticalDirection.Up
                                : VerticalDirection.Down,
                            mainAxisAlignment: MainAxisAlignment.Center,
                            crossAxisAlignment: CrossAxisAlignment.Start,
                            spacing: Math.Max(0, 16 - (minInteractiveVerticalPadding / 2)),
                            children: columnChildren),
                    ])));
    }
}

internal sealed class DialTimeSelectorControl : StatelessWidget
{
    public DialTimeSelectorControl(
        string text,
        Action onTap,
        Action onDoubleTap,
        bool isSelected,
        Key? key = null) : base(key)
    {
        Text = text;
        OnTap = onTap;
        OnDoubleTap = onDoubleTap;
        IsSelected = isSelected;
    }

    public string Text { get; }
    public Action OnTap { get; }
    public Action OnDoubleTap { get; }
    public bool IsSelected { get; }

    public override Widget Build(BuildContext context)
    {
        var theme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        var states = IsSelected ? new HashSet<WidgetState> { WidgetState.Selected } : new HashSet<WidgetState>();
        var backgroundColor = WidgetStateProperty<Color>.ResolveAs(
            (theme.HourMinuteColor ?? defaultTheme.HourMinuteColor),
            states);
        var textColor = WidgetStateProperty<Color>.ResolveAs(
            (theme.HourMinuteTextColor ?? defaultTheme.HourMinuteTextColor),
            states);
        var effectiveStyle = WidgetStateProperty<TextStyle>.ResolveAs(
                theme.HourMinuteTextStyle ?? defaultTheme.HourMinuteTextStyle, states)
            .CopyWith(color: textColor);

        return new SizedBox(
            height: defaultTheme.HourMinuteSize.Height,
            child: new Plumix.Material.Material(
                color: backgroundColor,
                clipBehavior: Clip.AntiAlias,
                shape: theme.HourMinuteShape ?? defaultTheme.HourMinuteShape,
                child: new InkWell(
                    onTap: OnTap,
                    onDoubleTap: IsSelected ? OnDoubleTap : null,
                    child: new Center(
                        child: new Text(Text, style: effectiveStyle, textScaler: TextScaler.NoScaling)))));
    }
}

internal sealed class DialHourControl : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        var localizations = MaterialLocalizations.Of(context);
        bool alwaysUse24HourFormat = MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false;
        var hourDialType = TimePickerModel.HourDialTypeOf(context);
        var selectedTime = TimePickerModel.SelectedTimeOf(context);
        string formattedHour = localizations.FormatHour(
            selectedTime,
            TimePickerModel.Use24HourFormatOf(context));

        TimeOfDay HoursFromSelected(int hoursToAdd) => hourDialType switch
        {
            HourDialType.TwentyFourHour or HourDialType.TwentyFourHourDoubleRing =>
                selectedTime.Replacing(
                    hour: (selectedTime.Hour + hoursToAdd + TimeOfDay.HoursPerDay) % TimeOfDay.HoursPerDay),
            _ => selectedTime.Replacing(
                hour: selectedTime.PeriodOffset
                      + ((selectedTime.HourOfPeriod + hoursToAdd + TimeOfDay.HoursPerPeriod)
                         % TimeOfDay.HoursPerPeriod)),
        };

        var nextHour = HoursFromSelected(1);
        var previousHour = HoursFromSelected(-1);

        return new Semantics(
            value: $"{localizations.TimePickerHourModeAnnouncement} {formattedHour}",
            increasedValue: localizations.FormatHour(nextHour, alwaysUse24HourFormat),
            decreasedValue: localizations.FormatHour(previousHour, alwaysUse24HourFormat),
            onIncrease: () => TimePickerModel.SetSelectedTime(context, nextHour),
            onDecrease: () => TimePickerModel.SetSelectedTime(context, previousHour),
            child: new ExcludeSemantics(new DialTimeSelectorControl(
                isSelected: TimePickerModel.HourMinuteModeOf(context) == HourMinuteMode.Hour,
                text: formattedHour,
                onTap: () => TimePickerModel.SetHourMinuteMode(context, HourMinuteMode.Hour),
                onDoubleTap: TimePickerModel.OnHourDoubleTappedOf(context))));
    }
}

internal sealed class DialMinuteControl : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        var localizations = MaterialLocalizations.Of(context);
        var selectedTime = TimePickerModel.SelectedTimeOf(context);
        string formattedMinute = localizations.FormatMinute(selectedTime);
        var nextMinute = selectedTime.Replacing(
            minute: (selectedTime.Minute + 1) % TimeOfDay.MinutesPerHour);
        var previousMinute = selectedTime.Replacing(
            minute: (selectedTime.Minute - 1 + TimeOfDay.MinutesPerHour) % TimeOfDay.MinutesPerHour);

        return new Semantics(
            value: $"{localizations.TimePickerMinuteModeAnnouncement} {formattedMinute}",
            increasedValue: localizations.FormatMinute(nextMinute),
            decreasedValue: localizations.FormatMinute(previousMinute),
            onIncrease: () => TimePickerModel.SetSelectedTime(context, nextMinute),
            onDecrease: () => TimePickerModel.SetSelectedTime(context, previousMinute),
            child: new ExcludeSemantics(new DialTimeSelectorControl(
                isSelected: TimePickerModel.HourMinuteModeOf(context) == HourMinuteMode.Minute,
                text: formattedMinute,
                onTap: () => TimePickerModel.SetHourMinuteMode(context, HourMinuteMode.Minute),
                onDoubleTap: TimePickerModel.OnMinuteDoubleTappedOf(context))));
    }
}

internal sealed class TimeSelectorSeparator : StatelessWidget
{
    public TimeSelectorSeparator(TimeOfDayFormat timeOfDayFormat, Key? key = null) : base(key)
    {
        Format = timeOfDayFormat;
    }

    public TimeOfDayFormat Format { get; }

    internal static string SeparatorFor(TimeOfDayFormat format) => format switch
    {
        TimeOfDayFormat.HHDotMm => ".",
        TimeOfDayFormat.FrenchCanadian => "h",
        _ => ":",
    };

    public override Widget Build(BuildContext context)
    {
        var theme = TimePickerTheme.Of(context);
        bool useMaterial3 = Theme.Of(context).UseMaterial3;
        var entryMode = TimePickerModel.EntryModeOf(context);
        TimePickerDefaults defaultTheme = useMaterial3
            ? new TimePickerDefaultsM3(context, TimePickerEntryMode.Dial)
            : new TimePickerDefaultsM2(context);
        var states = new HashSet<WidgetState>();
        var separatorColor = WidgetStateProperty<Color>.ResolveAs(
            theme.TimeSelectorSeparatorColor?.Resolve(states)
                ?? theme.HourMinuteTextColor
                ?? defaultTheme.TimeSelectorSeparatorColor?.Resolve(states)
                ?? defaultTheme.HourMinuteTextColor,
            states);
        var separatorStyle = WidgetStateProperty<TextStyle>.ResolveAs(
            theme.TimeSelectorSeparatorTextStyle?.Resolve(states)
                ?? theme.HourMinuteTextStyle
                ?? defaultTheme.TimeSelectorSeparatorTextStyle?.Resolve(states)
                ?? defaultTheme.HourMinuteTextStyle,
            states);
        double height = entryMode is TimePickerEntryMode.Dial or TimePickerEntryMode.DialOnly
            ? defaultTheme.HourMinuteSize.Height
            : defaultTheme.HourMinuteInputSize.Height;

        return new ExcludeSemantics(new SizedBox(
            width: Format == TimeOfDayFormat.FrenchCanadian ? 36 : 24,
            height: height,
            child: new Center(child: new Text(
                SeparatorFor(Format),
                style: separatorStyle!.CopyWith(color: separatorColor, height: 1.0),
                textScaler: TextScaler.NoScaling))));
    }
}

internal sealed class DayPeriodControl : StatelessWidget
{
    public DayPeriodControl(Action<TimeOfDay>? onPeriodChanged = null, Key? key = null) : base(key)
    {
        OnPeriodChanged = onPeriodChanged;
    }

    public Action<TimeOfDay>? OnPeriodChanged { get; }

    private void TogglePeriod(BuildContext context)
    {
        var selectedTime = TimePickerModel.SelectedTimeOf(context);
        int newHour = (selectedTime.Hour + TimeOfDay.HoursPerPeriod) % TimeOfDay.HoursPerDay;
        var newTime = selectedTime.Replacing(hour: newHour);
        if (OnPeriodChanged is not null) OnPeriodChanged(newTime);
        else TimePickerModel.SetSelectedTime(context, newTime);
    }

    public override Widget Build(BuildContext context)
    {
        var localizations = MaterialLocalizations.Of(context);
        var theme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        var entryMode = TimePickerModel.EntryModeOf(context);
        var selectedTime = TimePickerModel.SelectedTimeOf(context);
        bool dialMode = entryMode is TimePickerEntryMode.Dial or TimePickerEntryMode.DialOnly;
        var orientation = dialMode ? TimePickerModel.OrientationOf(context) : Orientation.Portrait;
        var dayPeriodSize = dialMode
            ? orientation == Orientation.Portrait
                ? defaultTheme.DayPeriodPortraitSize
                : defaultTheme.DayPeriodLandscapeSize
            : defaultTheme.DayPeriodInputSize;
        bool amSelected = selectedTime.Period == DayPeriod.Am;
        bool pmSelected = !amSelected;

        var resolvedShape = (theme.DayPeriodShape ?? defaultTheme.DayPeriodShape)
            .CopyWith(side: theme.DayPeriodBorderSide ?? defaultTheme.DayPeriodBorderSide);
        var amShape = resolvedShape;
        var pmShape = resolvedShape;
        if (resolvedShape is RoundedRectangleBorder rounded
            && rounded.BorderRadius.Directional == default)
        {
            var radius = rounded.BorderRadius.Physical;
            amShape = orientation == Orientation.Portrait
                ? rounded with
                {
                    BorderRadius = Plumix.Rendering.BorderRadius.Only(
                        topLeft: radius.TopLeft,
                        topRight: radius.TopRight),
                }
                : rounded with
                {
                    BorderRadius = Plumix.Rendering.BorderRadius.Only(
                        topLeft: radius.TopLeft,
                        bottomLeft: radius.BottomLeft),
                };
            pmShape = orientation == Orientation.Portrait
                ? rounded with
                {
                    BorderRadius = Plumix.Rendering.BorderRadius.Only(
                        bottomLeft: radius.BottomLeft,
                        bottomRight: radius.BottomRight),
                }
                : rounded with
                {
                    BorderRadius = Plumix.Rendering.BorderRadius.Only(
                        topRight: radius.TopRight,
                        bottomRight: radius.BottomRight),
                };
        }

        void SetAm()
        {
            if (selectedTime.Period == DayPeriod.Am) return;
            TogglePeriod(context);
        }

        void SetPm()
        {
            if (selectedTime.Period == DayPeriod.Pm) return;
            TogglePeriod(context);
        }

        if (orientation == Orientation.Portrait)
        {
            var minInteractiveSize = new Size(
                dayPeriodSize.Width,
                Math.Max(dayPeriodSize.Height, 2 * WidgetConstants.MinInteractiveDimension));
            double inset = (minInteractiveSize.Height - dayPeriodSize.Height) / 2;
            return new DayPeriodInputPadding(
                minSize: minInteractiveSize,
                orientation: Orientation.Portrait,
                child: new SizedBox(
                    width: minInteractiveSize.Width,
                    height: minInteractiveSize.Height,
                    child: new Column(children:
                    [
                        new Expanded(new AmPmButton(
                            onPressed: SetAm,
                            selected: amSelected,
                            label: localizations.AnteMeridiemAbbreviation,
                            padding: EdgeInsets.FromLTRB(0, inset, 0, 0),
                            shape: amShape)),
                        new Expanded(new AmPmButton(
                            onPressed: SetPm,
                            selected: pmSelected,
                            label: localizations.PostMeridiemAbbreviation,
                            padding: EdgeInsets.FromLTRB(0, 0, 0, inset),
                            shape: pmShape)),
                    ])));
        }

        var landscapeMinSize = new Size(
            dayPeriodSize.Width,
            Math.Max(dayPeriodSize.Height, WidgetConstants.MinInteractiveDimension));
        double landscapeInset = (landscapeMinSize.Height - dayPeriodSize.Height) / 2;
        return new DayPeriodInputPadding(
            minSize: landscapeMinSize,
            orientation: Orientation.Landscape,
            child: new SizedBox(
                height: landscapeMinSize.Height,
                child: new Row(children:
                [
                    new Expanded(new AmPmButton(
                        onPressed: SetAm,
                        selected: amSelected,
                        label: localizations.AnteMeridiemAbbreviation,
                        padding: EdgeInsets.Symmetric(vertical: landscapeInset),
                        shape: amShape)),
                    new Expanded(new AmPmButton(
                        onPressed: SetPm,
                        selected: pmSelected,
                        label: localizations.PostMeridiemAbbreviation,
                        padding: EdgeInsets.Symmetric(vertical: landscapeInset),
                        shape: pmShape)),
                ])));
    }
}

internal sealed class AmPmButton : StatelessWidget
{
    public AmPmButton(
        Action onPressed,
        bool selected,
        string label,
        EdgeInsets padding,
        OutlinedBorder shape,
        Key? key = null) : base(key)
    {
        OnPressed = onPressed;
        Selected = selected;
        Label = label;
        Padding = padding;
        Shape = shape;
    }

    public Action OnPressed { get; }
    public bool Selected { get; }
    public string Label { get; }
    public EdgeInsets Padding { get; }
    public OutlinedBorder Shape { get; }

    public override Widget Build(BuildContext context)
    {
        var theme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        var states = Selected ? new HashSet<WidgetState> { WidgetState.Selected } : new HashSet<WidgetState>();
        var backgroundColor = WidgetStateProperty<Color>.ResolveAs(
            (theme.DayPeriodColor ?? defaultTheme.DayPeriodColor),
            states);
        var textColor = WidgetStateProperty<Color>.ResolveAs(
            (theme.DayPeriodTextColor ?? defaultTheme.DayPeriodTextColor),
            states);
        var textStyle = WidgetStateProperty<TextStyle>.ResolveAs(
                theme.DayPeriodTextStyle ?? defaultTheme.DayPeriodTextStyle, states)
            .CopyWith(color: textColor);
        bool isIOS = PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

        return new Semantics(
            selected: isIOS ? Selected : null,
            @checked: isIOS ? null : Selected,
            inMutuallyExclusiveGroup: true,
            button: true,
            child: new Padding(
                Padding,
                new Plumix.Material.Material(
                    clipBehavior: Clip.AntiAlias,
                    color: backgroundColor,
                    shape: Shape,
                    child: new InkWell(
                        onTap: OnPressed,
                        child: new Center(child: new Text(
                            Label,
                            style: textStyle,
                            textScaler: MediaQuery.TextScalerOf(context)
                                .Clamp(maxScaleFactor: 2.0)))))));
    }
}

internal sealed class DayPeriodInputPadding : SingleChildRenderObjectWidget
{
    public DayPeriodInputPadding(Size minSize, Orientation orientation, Widget child) : base(child)
    {
        MinSize = minSize;
        Orientation = orientation;
    }

    public Size MinSize { get; }
    public Orientation Orientation { get; }

    public override RenderObject CreateRenderObject(BuildContext context) =>
        new RenderDayPeriodInputPadding(MinSize, Orientation);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var padding = (RenderDayPeriodInputPadding)renderObject;
        padding.MinSize = MinSize;
        padding.Orientation = Orientation;
    }
}

internal sealed class RenderDayPeriodInputPadding : RenderShiftedBox
{
    private Size _minSize;
    private Orientation _orientation;

    public RenderDayPeriodInputPadding(Size minSize, Orientation orientation) : base(null)
    {
        _minSize = minSize;
        _orientation = orientation;
    }

    public Size MinSize
    {
        get => _minSize;
        set
        {
            if (_minSize == value) return;
            _minSize = value;
            MarkNeedsLayout();
        }
    }

    public Orientation Orientation
    {
        get => _orientation;
        set
        {
            if (_orientation == value) return;
            _orientation = value;
            MarkNeedsLayout();
        }
    }

    protected override double ComputeMinIntrinsicWidth(double height) =>
        Child is null ? 0.0 : Math.Max(Child.GetMinIntrinsicWidth(height), MinSize.Width);

    protected override double ComputeMaxIntrinsicWidth(double height) =>
        Child is null ? 0.0 : Math.Max(Child.GetMaxIntrinsicWidth(height), MinSize.Width);

    protected override double ComputeMinIntrinsicHeight(double width) =>
        Child is null ? 0.0 : Math.Max(Child.GetMinIntrinsicHeight(width), MinSize.Height);

    protected override double ComputeMaxIntrinsicHeight(double width) =>
        Child is null ? 0.0 : Math.Max(Child.GetMaxIntrinsicHeight(width), MinSize.Height);

    protected override Size ComputeDryLayout(BoxConstraints constraints)
    {
        if (Child is null) return new Size();
        var childSize = Child.GetDryLayout(constraints);
        return constraints.Constrain(new Size(
            Math.Max(childSize.Width, MinSize.Width),
            Math.Max(childSize.Height, MinSize.Height)));
    }

    protected override void PerformLayout()
    {
        if (Child is null)
        {
            Size = new Size();
            return;
        }

        Child.Layout(Constraints, parentUsesSize: true);
        Size = Constraints.Constrain(new Size(
            Math.Max(Child.Size.Width, MinSize.Width),
            Math.Max(Child.Size.Height, MinSize.Height)));
        ((BoxParentData)Child.parentData!).offset = new Offset(
            (Size.Width - Child.Size.Width) / 2.0,
            (Size.Height - Child.Size.Height) / 2.0);
    }

    protected override double? ComputeDryBaseline(BoxConstraints constraints, TextBaseline baseline)
    {
        if (Child is null) return null;
        double? childBaseline = Child.GetDryBaseline(constraints, baseline);
        if (!childBaseline.HasValue) return null;
        var outerSize = ComputeDryLayout(constraints);
        var childSize = Child.GetDryLayout(constraints);
        return childBaseline.Value + ((outerSize.Height - childSize.Height) / 2.0);
    }

    public override bool HitTest(BoxHitTestResult result, Offset position)
    {
        if (base.HitTest(result, position)) return true;
        if (Child is null) return false;
        if (position.Dx < 0
            || position.Dx > Math.Max(Child.Size.Width, MinSize.Width)
            || position.Dy < 0
            || position.Dy > Math.Max(Child.Size.Height, MinSize.Height))
        {
            return false;
        }

        var center = new Offset(Child.Size.Width / 2.0, Child.Size.Height / 2.0);
        var newPosition = Orientation switch
        {
            Orientation.Portrait when position.Dy > center.Dy => new Offset(center.Dx, center.Dy + 1),
            Orientation.Portrait => new Offset(center.Dx, center.Dy - 1),
            _ when position.Dx > center.Dx => new Offset(center.Dx + 1, center.Dy),
            _ => new Offset(center.Dx - 1, center.Dy),
        };
        return result.AddWithRawTransform(
            MatrixUtils.ForceToPoint(newPosition),
            newPosition,
            (hitResult, hitPosition) => Child.HitTest(hitResult, hitPosition));
    }
}

internal sealed class TimePickerInput : StatefulWidget
{
    public TimePickerInput(
        TimeOfDay initialSelectedTime,
        string? errorInvalidText,
        string? hourLabelText,
        string? minuteLabelText,
        string helpText,
        bool? autofocusHour,
        bool? autofocusMinute,
        bool emptyInitialTime,
        string? restorationId = null,
        Key? key = null) : base(key)
    {
        RestorationId = restorationId;
        InitialSelectedTime = initialSelectedTime;
        ErrorInvalidText = errorInvalidText;
        HourLabelText = hourLabelText;
        MinuteLabelText = minuteLabelText;
        HelpText = helpText;
        AutofocusHour = autofocusHour;
        AutofocusMinute = autofocusMinute;
        EmptyInitialTime = emptyInitialTime;
    }

    public string? RestorationId { get; }

    public TimeOfDay InitialSelectedTime { get; }
    public string? ErrorInvalidText { get; }
    public string? HourLabelText { get; }
    public string? MinuteLabelText { get; }
    public string HelpText { get; }
    public bool? AutofocusHour { get; }
    public bool? AutofocusMinute { get; }
    public bool EmptyInitialTime { get; }

    public override State CreateState() => new TimePickerInputState();
}

internal sealed class TimePickerInputState : RestorationState<TimePickerInput>
{
    private RestorableTimeOfDay? _selectedTimeValue;
    private RestorableTimeOfDay _selectedTime => _selectedTimeValue ??= new(Current.InitialSelectedTime);
    private readonly RestorableBool _hourHasError = new(false);
    private readonly RestorableBool _minuteHasError = new(false);
    private Dictionary<string, int>? _cachedNumbers;
    private Locale? _cachedLocale;

    private TimePickerInput Current => Widget;

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        Locale locale = Localizations.LocaleOf(Context);
        if (_cachedLocale != locale)
        {
            _cachedNumbers = null;
            _cachedLocale = locale;
        }
    }

    protected override string? RestorationId => Current.RestorationId;

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        RegisterForRestoration(_selectedTime, "selected_time");
        RegisterForRestoration(_hourHasError, "hour_has_error");
        RegisterForRestoration(_minuteHasError, "minute_has_error");
    }

    public override void Dispose()
    {
        _selectedTime.Dispose();
        _hourHasError.Dispose();
        _minuteHasError.Dispose();
        base.Dispose();
    }

    private int? ParseHour(string? value)
    {
        if (value is null) return null;
        if (TryParseLocalizedNumber(value) is not { } newHour) return null;
        if (TimePickerModel.HourDialTypeOf(Context) != HourDialType.TwelveHour)
        {
            return newHour is >= 0 and < TimeOfDay.HoursPerDay ? newHour : null;
        }

        if (newHour is <= 0 or > TimeOfDay.HoursPerPeriod) return null;
        if ((_selectedTime.Value.Period == DayPeriod.Pm && newHour != 12)
            || (_selectedTime.Value.Period == DayPeriod.Am && newHour == 12))
        {
            newHour = (newHour + TimeOfDay.HoursPerPeriod) % TimeOfDay.HoursPerDay;
        }

        return newHour;
    }

    private int? ParseMinute(string? value)
    {
        if (value is null) return null;
        if (TryParseLocalizedNumber(value) is not { } newMinute) return null;
        return newMinute is >= 0 and < TimeOfDay.MinutesPerHour ? newMinute : null;
    }

    private int? TryParseLocalizedNumber(string number)
    {
        if (int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedNumber))
        {
            return parsedNumber;
        }

        Dictionary<string, int> cachedNumbers = _cachedNumbers ??= GenerateLocalizedNumbers();

        string trimmedNumber = RemoveLeadingZeros(number);

        return cachedNumbers.TryGetValue(trimmedNumber, out int localizedNumber) ? localizedNumber : null;
    }

    private Dictionary<string, int> GenerateLocalizedNumbers()
    {
        MaterialLocalizations localizations = MaterialLocalizations.Of(Context);

        // Supports 0 - 59.
        var numbers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < 60; i++)
        {
            numbers[localizations.FormatDecimal(i)] = i;
        }

        return numbers;
    }

    private string RemoveLeadingZeros(string value)
    {
        string localizedZero = MaterialLocalizations.Of(Context).FormatDecimal(0);
        while (value.StartsWith(localizedZero, StringComparison.Ordinal) && value.Length > localizedZero.Length)
        {
            value = value[localizedZero.Length..];
        }

        return value;
    }

    private string? ValidateHour(string? value)
    {
        int? newHour = ParseHour(value);
        SetState(() => _hourHasError.Value = newHour is null);
        // Return an empty error string so the field paints its error state without an inline message.
        return newHour is null ? string.Empty : null;
    }

    private string? ValidateMinute(string? value)
    {
        int? newMinute = ParseMinute(value);
        SetState(() => _minuteHasError.Value = newMinute is null);
        return newMinute is null ? string.Empty : null;
    }

    private void HandleHourSavedSubmitted(string? value)
    {
        int? newHour = ParseHour(value);
        if (newHour is null) return;
        _selectedTime.Value = new TimeOfDay(newHour.Value, _selectedTime.Value.Minute);
        TimePickerModel.SetSelectedTime(Context, _selectedTime.Value);
        FocusScope.Of(Context).RequestFocus();
    }

    private void HandleHourChanged(string value)
    {
        int? newHour = ParseHour(value);
        if (newHour is not null && value.Length == 2) FocusScope.Of(Context).NextFocus();
    }

    private void HandleMinuteSavedSubmitted(string? value)
    {
        int? newMinute = ParseMinute(value);
        if (newMinute is null) return;
        _selectedTime.Value = new TimeOfDay(_selectedTime.Value.Hour, newMinute.Value);
        TimePickerModel.SetSelectedTime(Context, _selectedTime.Value);
        FocusScope.Of(Context).Unfocus();
    }

    private void HandleDayPeriodChanged(TimeOfDay value)
    {
        _selectedTime.Value = value;
        TimePickerModel.SetSelectedTime(Context, value);
    }

    public override Widget Build(BuildContext context)
    {
        var theme = Theme.Of(context);
        var localizations = MaterialLocalizations.Of(context);
        var pickerTheme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        bool useMaterial3 = theme.UseMaterial3;
        var timeOfDayFormat = localizations.TimeOfDayFormat(
            MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false);
        bool use24HourDials = TimeOfDay.HourFormatOf(timeOfDayFormat) != HourFormat.H12;
        double minInteractiveVerticalPadding = Math.Max(
            0,
            (2 * WidgetConstants.MinInteractiveDimension) - defaultTheme.DayPeriodInputSize.Height);
        var hourStyle = pickerTheme.HourMinuteTextStyle ?? defaultTheme.HourMinuteTextStyle;

        var rowChildren = new List<Widget>();
        if (!use24HourDials && timeOfDayFormat == TimeOfDayFormat.ASpaceHColonMm)
        {
            rowChildren.Add(new Padding(
                EdgeInsetsGeometry.DirectionalOnly(end: 12),
                new DayPeriodControl(HandleDayPeriodChanged)));
        }

        rowChildren.Add(new Expanded(new Padding(
            EdgeInsetsGeometry.DirectionalOnly(top: minInteractiveVerticalPadding / 2),
            new Row(
                crossAxisAlignment: CrossAxisAlignment.Start,
                textDirection: TextDirection.Ltr,
                children:
                [
                    new Expanded(new Column(
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children:
                        [
                            new Padding(
                                EdgeInsets.FromLTRB(0, 0, 0, 10),
                                new HourTextField(
                                    restorationId: "hour_text_field",
                                    selectedTime: _selectedTime.Value,
                                    style: hourStyle,
                                    autofocus: Current.AutofocusHour,
                                    inputAction: TextInputActionType.Next,
                                    validator: ValidateHour,
                                    onSavedSubmitted: HandleHourSavedSubmitted,
                                    onChanged: HandleHourChanged,
                                    hourLabelText: Current.HourLabelText,
                                    emptyInitialTime: Current.EmptyInitialTime)),
                            .. _hourHasError.Value || _minuteHasError.Value
                                ? Array.Empty<Widget>()
                                : new Widget[]
                                {
                                    new ExcludeSemantics(new Text(
                                        Current.HourLabelText ?? localizations.TimePickerHourLabel,
                                        style: theme.TextTheme.BodySmall,
                                        maxLines: 1,
                                        overflow: TextOverflow.Ellipsis)),
                                },
                        ])),
                    new TimeSelectorSeparator(timeOfDayFormat),
                    new Expanded(new Column(
                        crossAxisAlignment: CrossAxisAlignment.Stretch,
                        children:
                        [
                            new Padding(
                                EdgeInsets.FromLTRB(0, 0, 0, 10),
                                new MinuteTextField(
                                    restorationId: "minute_text_field",
                                    selectedTime: _selectedTime.Value,
                                    style: hourStyle,
                                    autofocus: Current.AutofocusMinute,
                                    inputAction: TextInputActionType.Done,
                                    validator: ValidateMinute,
                                    onSavedSubmitted: HandleMinuteSavedSubmitted,
                                    minuteLabelText: Current.MinuteLabelText,
                                    emptyInitialTime: Current.EmptyInitialTime)),
                            .. _hourHasError.Value || _minuteHasError.Value
                                ? Array.Empty<Widget>()
                                : new Widget[]
                                {
                                    new ExcludeSemantics(new Text(
                                        Current.MinuteLabelText ?? localizations.TimePickerMinuteLabel,
                                        style: theme.TextTheme.BodySmall,
                                        maxLines: 1,
                                        overflow: TextOverflow.Ellipsis)),
                                },
                        ])),
                ]))));

        if (!use24HourDials && timeOfDayFormat != TimeOfDayFormat.ASpaceHColonMm)
        {
            rowChildren.Add(new Padding(
                EdgeInsetsGeometry.DirectionalOnly(start: 12),
                new DayPeriodControl(HandleDayPeriodChanged)));
        }

        return new Padding(
            useMaterial3 ? EdgeInsetsGeometry.Zero : EdgeInsetsGeometry.Symmetric(horizontal: 16),
            new Column(
                mainAxisSize: MainAxisSize.Min,
                crossAxisAlignment: CrossAxisAlignment.Start,
                children:
                [
                    new Padding(
                        EdgeInsetsGeometry.DirectionalOnly(
                            bottom: (useMaterial3 ? 20 : 24) - (minInteractiveVerticalPadding / 2)),
                        new Text(
                            Current.HelpText,
                            style: pickerTheme.HelpTextStyle ?? defaultTheme.HelpTextStyle)),
                    new Row(crossAxisAlignment: CrossAxisAlignment.Start, children: rowChildren),
                    _hourHasError.Value || _minuteHasError.Value
                        ? new Text(
                            Current.ErrorInvalidText ?? localizations.InvalidTimeLabel,
                            style: theme.TextTheme.BodyMedium.CopyWith(color: theme.ColorScheme.Error))
                        : new SizedBox(height: 2),
                ]));
    }
}

internal sealed class HourTextField : StatelessWidget
{
    public HourTextField(
        TimeOfDay selectedTime,
        TextStyle style,
        bool? autofocus,
        TextInputActionType inputAction,
        FormFieldValidator<string> validator,
        Action<string?> onSavedSubmitted,
        Action<string> onChanged,
        string? hourLabelText,
        bool emptyInitialTime,
        string? restorationId = null,
        Key? key = null) : base(key)
    {
        RestorationId = restorationId;
        SelectedTime = selectedTime;
        Style = style;
        Autofocus = autofocus;
        InputAction = inputAction;
        Validator = validator;
        OnSavedSubmitted = onSavedSubmitted;
        OnChanged = onChanged;
        HourLabelText = hourLabelText;
        EmptyInitialTime = emptyInitialTime;
    }

    public string? RestorationId { get; }

    public TimeOfDay SelectedTime { get; }
    public TextStyle Style { get; }
    public bool? Autofocus { get; }
    public TextInputActionType InputAction { get; }
    public FormFieldValidator<string> Validator { get; }
    public Action<string?> OnSavedSubmitted { get; }
    public Action<string> OnChanged { get; }
    public string? HourLabelText { get; }
    public bool EmptyInitialTime { get; }

    public override Widget Build(BuildContext context) => new HourMinuteTextField(
        restorationId: RestorationId,
        selectedTime: SelectedTime,
        isHour: true,
        autofocus: Autofocus,
        inputAction: InputAction,
        style: Style,
        semanticHintText: HourLabelText ?? MaterialLocalizations.Of(context).TimePickerHourLabel,
        validator: Validator,
        onSavedSubmitted: OnSavedSubmitted,
        onChanged: OnChanged,
        emptyInitialTime: EmptyInitialTime);
}

internal sealed class MinuteTextField : StatelessWidget
{
    public MinuteTextField(
        TimeOfDay selectedTime,
        TextStyle style,
        bool? autofocus,
        TextInputActionType inputAction,
        FormFieldValidator<string> validator,
        Action<string?> onSavedSubmitted,
        string? minuteLabelText,
        bool emptyInitialTime,
        string? restorationId = null,
        Key? key = null) : base(key)
    {
        RestorationId = restorationId;
        SelectedTime = selectedTime;
        Style = style;
        Autofocus = autofocus;
        InputAction = inputAction;
        Validator = validator;
        OnSavedSubmitted = onSavedSubmitted;
        MinuteLabelText = minuteLabelText;
        EmptyInitialTime = emptyInitialTime;
    }

    public string? RestorationId { get; }

    public TimeOfDay SelectedTime { get; }
    public TextStyle Style { get; }
    public bool? Autofocus { get; }
    public TextInputActionType InputAction { get; }
    public FormFieldValidator<string> Validator { get; }
    public Action<string?> OnSavedSubmitted { get; }
    public string? MinuteLabelText { get; }
    public bool EmptyInitialTime { get; }

    public override Widget Build(BuildContext context) => new HourMinuteTextField(
        restorationId: RestorationId,
        selectedTime: SelectedTime,
        isHour: false,
        autofocus: Autofocus,
        inputAction: InputAction,
        style: Style,
        semanticHintText: MinuteLabelText ?? MaterialLocalizations.Of(context).TimePickerMinuteLabel,
        validator: Validator,
        onSavedSubmitted: OnSavedSubmitted,
        emptyInitialTime: EmptyInitialTime);
}

internal sealed class HourMinuteTextField : StatefulWidget
{
    public HourMinuteTextField(
        TimeOfDay selectedTime,
        bool isHour,
        bool? autofocus,
        TextInputActionType inputAction,
        TextStyle style,
        string semanticHintText,
        FormFieldValidator<string> validator,
        Action<string?> onSavedSubmitted,
        bool emptyInitialTime,
        Action<string>? onChanged = null,
        string? restorationId = null,
        Key? key = null) : base(key)
    {
        RestorationId = restorationId;
        SelectedTime = selectedTime;
        IsHour = isHour;
        Autofocus = autofocus;
        InputAction = inputAction;
        Style = style;
        SemanticHintText = semanticHintText;
        Validator = validator;
        OnSavedSubmitted = onSavedSubmitted;
        EmptyInitialTime = emptyInitialTime;
        OnChanged = onChanged;
    }

    public string? RestorationId { get; }

    public TimeOfDay SelectedTime { get; }
    public bool IsHour { get; }
    public bool? Autofocus { get; }
    public TextInputActionType InputAction { get; }
    public TextStyle Style { get; }
    public string SemanticHintText { get; }
    public FormFieldValidator<string> Validator { get; }
    public Action<string?> OnSavedSubmitted { get; }
    public bool EmptyInitialTime { get; }
    public Action<string>? OnChanged { get; }

    public override State CreateState() => new HourMinuteTextFieldState();
}

internal sealed class HourMinuteTextFieldState : RestorationState<HourMinuteTextField>
{
    private readonly RestorableTextEditingController _controller = new();
    private readonly FocusNode _focusNode = new();
    private readonly RestorableBool _controllerHasBeenSet = new(false);

    private HourMinuteTextField Current => (HourMinuteTextField)StateWidget;

    protected override string? RestorationId => Current.RestorationId;

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        RegisterForRestoration(_controller, "text_editing_controller");
        RegisterForRestoration(_controllerHasBeenSet, "has_controller_been_set");
    }

    private string FormattedValue
    {
        get
        {
            bool alwaysUse24HourFormat = MediaQuery.MaybeAlwaysUse24HourFormatOf(Context) ?? false;
            var localizations = MaterialLocalizations.Of(Context);
            return Current.IsHour
                ? localizations.FormatHour(Current.SelectedTime, alwaysUse24HourFormat)
                : localizations.FormatMinute(Current.SelectedTime);
        }
    }

    public override void InitState()
    {
        base.InitState();
        _focusNode.AddListener(() => SetState(() =>
        {
            if (PlatformDefaults.IsWeb && _focusNode.HasFocus
                && FocusManager.Instance.PrimaryFocus?.Context is { } primaryContext)
            {
                Actions.MaybeInvoke(primaryContext, new SelectAllTextIntent(SelectionChangedCause.Keyboard));
            }
        }));
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        if (_controllerHasBeenSet.Value) return;
        _controllerHasBeenSet.Value = true;
        _controller.Value.Value = new TextEditingValue(
            text: Current.EmptyInitialTime ? string.Empty : FormattedValue);
    }

    public override void Dispose()
    {
        _controller.Dispose();
        _controllerHasBeenSet.Dispose();
        _focusNode.Dispose();

        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        var theme = Theme.Of(context);
        var pickerTheme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        bool alwaysUse24HourFormat = MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false;

        var inputDecorationTheme = pickerTheme.InputDecorationTheme ?? defaultTheme.InputDecorationTheme;
        var inputDecoration = new InputDecoration(errorStyle: defaultTheme.InputDecorationTheme.ErrorStyle)
            .ApplyDefaults(inputDecorationTheme);
        string? hintText = _focusNode.HasFocus || Current.EmptyInitialTime ? null : FormattedValue;

        // The fill color is specified in both the input decoration theme and the time picker theme;
        // an explicit input decoration theme wins, then the hour/minute color, then the default.
        var startingFillColor = pickerTheme.InputDecorationTheme?.FillColor is { } themeFill
            ? themeFill
            : pickerTheme.HourMinuteColor ?? defaultTheme.HourMinuteColor;
        var focusedStates = _focusNode.HasFocus
            ? new HashSet<WidgetState> { WidgetState.Focused, WidgetState.Selected }
            : new HashSet<WidgetState>();
        var fillColor = theme.UseMaterial3
            ? WidgetStateProperty<Color>.ResolveAs(startingFillColor, focusedStates)
            : _focusNode.HasFocus
                ? Colors.Transparent
                : startingFillColor;

        inputDecoration = inputDecoration with { HintText = hintText, FillColor = fillColor };

        var effectiveTextColor = WidgetStateProperty<Color>.ResolveAs((
            pickerTheme.HourMinuteTextColor ?? defaultTheme.HourMinuteTextColor)
            , focusedStates);
        var effectiveStyle = WidgetStateProperty<TextStyle>.ResolveAs(Current.Style, focusedStates)
            .CopyWith(color: effectiveTextColor);

        return new SizedBox(
            width: alwaysUse24HourFormat
                ? defaultTheme.HourMinuteInputSize24Hour.Width
                : defaultTheme.HourMinuteInputSize.Width,
            height: alwaysUse24HourFormat
                ? defaultTheme.HourMinuteInputSize24Hour.Height
                : defaultTheme.HourMinuteInputSize.Height,
            child: MediaQuery.WithNoTextScaling(
                context,
                new UnmanagedRestorationScope(
                    bucket: Bucket,
                    child: new Semantics(
                        label: Current.SemanticHintText,
                        child: new TextFormField(
                            restorationId: "hour_minute_text_form_field",
                            controller: _controller.Value,
                            focusNode: _focusNode,
                            autofocus: Current.Autofocus ?? false,
                            expands: true,
                            maxLines: null,
                            inputFormatters: [new LengthLimitingTextInputFormatter(2)],
                            textAlign: TextAlign.Center,
                            textInputAction: Current.InputAction,
                            keyboardType: TextInputType.Number,
                            style: effectiveStyle,
                            decoration: inputDecoration,
                            validator: Current.Validator,
                            onEditingComplete: () => Current.OnSavedSubmitted(_controller.Value.Text),
                            onSaved: value => Current.OnSavedSubmitted(value),
                            onFieldSubmitted: value => Current.OnSavedSubmitted(value),
                            onChanged: Current.OnChanged)))));
    }
}

internal sealed class TappableLabel
{
    public TappableLabel(int value, bool inner, TextPainter painter, Action onTap)
    {
        Value = value;
        Inner = inner;
        Painter = painter;
        OnTap = onTap;
    }

    /// The value this label is displaying.
    public int Value { get; }

    /// This value is part of the "inner" ring of values on the dial, used for 24 hour input.
    public bool Inner { get; }

    /// The painter for the text that is to be displayed.
    public TextPainter Painter { get; }

    /// The callback to call when this label is tapped.
    public Action OnTap { get; }
}

internal sealed class TimeDialPainter : CustomPainter
{
    public TimeDialPainter(
        List<TappableLabel> primaryLabels,
        List<TappableLabel> selectedLabels,
        Color backgroundColor,
        Color handColor,
        double handWidth,
        Color dotColor,
        double dotRadius,
        double centerRadius,
        double theta,
        double radius,
        TextDirection textDirection,
        int selectedValue) : base(PaintingBinding.Instance.SystemFonts)
    {
        PrimaryLabels = primaryLabels;
        SelectedLabels = selectedLabels;
        BackgroundColor = backgroundColor;
        HandColor = handColor;
        HandWidth = handWidth;
        DotColor = dotColor;
        DotRadius = dotRadius;
        CenterRadius = centerRadius;
        Theta = theta;
        Radius = radius;
        TextDirection = textDirection;
        SelectedValue = selectedValue;
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchCreated("material", "_DialPainter", this);
        }
    }

    public List<TappableLabel> PrimaryLabels { get; }
    public List<TappableLabel> SelectedLabels { get; }
    public Color BackgroundColor { get; }
    public Color HandColor { get; }
    public double HandWidth { get; }
    public Color DotColor { get; }
    public double DotRadius { get; }
    public double CenterRadius { get; }
    public double Theta { get; }
    public double Radius { get; }
    public TextDirection TextDirection { get; }
    public int SelectedValue { get; }

    public override void Dispose()
    {
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchDisposed(this);
        }
        foreach (TappableLabel label in PrimaryLabels)
        {
            label.Painter.Dispose();
        }

        foreach (TappableLabel label in SelectedLabels)
        {
            label.Painter.Dispose();
        }

        PrimaryLabels.Clear();
        SelectedLabels.Clear();
    }

    public override void Paint(PaintingContext context, Size size)
    {
        Canvas canvas = context.Canvas;
        double dialRadius = Math.Max(
            Math.Min(size.Width, size.Height) / 2,
            TimePickerConstants.DialMinRadius + DotRadius);
        double labelRadius = Math.Max(
            dialRadius - TimePickerConstants.DialPadding,
            TimePickerConstants.DialMinRadius);
        double innerLabelRadius = Math.Max(labelRadius - TimePickerConstants.InnerDialOffset, 0);
        double handleRadius = Math.Max(
            labelRadius - ((Radius < 0.5 ? 1 : 0) * (labelRadius - innerLabelRadius)),
            TimePickerConstants.DialMinRadius);
        var center = new Offset(size.Width / 2, size.Height / 2);
        Offset centerPoint = center;
        canvas.DrawCircle(centerPoint, dialRadius, new Paint { Color = BackgroundColor });

        Offset GetOffsetForTheta(double theta, double radius) => new(
            center.Dx + (radius * Math.Cos(theta)),
            center.Dy - (radius * Math.Sin(theta)));

        void PaintLabels(List<TappableLabel> labels, double radius)
        {
            if (labels.Count == 0)
            {
                return;
            }

            double labelThetaIncrement = -TimePickerConstants.TwoPi / labels.Count;
            double labelTheta = Math.PI / 2;

            foreach (TappableLabel label in labels)
            {
                TextPainter labelPainter = label.Painter;
                var labelOffset = new Offset(-labelPainter.Width / 2, -labelPainter.Height / 2);
                labelPainter.Paint(canvas, GetOffsetForTheta(labelTheta, radius) + labelOffset);
                labelTheta += labelThetaIncrement;
            }
        }

        void PaintInnerOuterLabels(List<TappableLabel>? labels)
        {
            if (labels is null)
            {
                return;
            }

            PaintLabels(labels.Where(label => !label.Inner).ToList(), labelRadius);
            PaintLabels(labels.Where(label => label.Inner).ToList(), innerLabelRadius);
        }

        PaintInnerOuterLabels(PrimaryLabels);

        var selectorPaint = new Paint { Color = HandColor };
        Offset focusedPoint = GetOffsetForTheta(Theta, handleRadius);
        canvas.DrawCircle(centerPoint, CenterRadius, selectorPaint);
        canvas.DrawCircle(focusedPoint, DotRadius, selectorPaint);
        selectorPaint.StrokeWidth = HandWidth;
        canvas.DrawLine(centerPoint, focusedPoint, selectorPaint);

        // Add a dot inside the selector but only when it isn't over the labels.
        // This checks that the selector's theta is between two labels. A remainder
        // between 0.1 and 0.45 indicates that the selector is roughly not above any
        // labels. The values were derived by manually testing the dial.
        double labelThetaIncrement = -TimePickerConstants.TwoPi / PrimaryLabels.Count;
        if (DartModulo(Theta, labelThetaIncrement) > 0.1 && DartModulo(Theta, labelThetaIncrement) < 0.45)
        {
            canvas.DrawCircle(focusedPoint, 2, new Paint { Color = DotColor });
        }

        Rect focusedRect = Rect.FromLTWH(
            focusedPoint.Dx - DotRadius,
            focusedPoint.Dy - DotRadius,
            DotRadius * 2,
            DotRadius * 2);
        var clip = new Plumix.UI.Path();
        clip.AddOval(focusedRect);
        canvas.Save();
        canvas.ClipPath(clip);
        PaintInnerOuterLabels(SelectedLabels);
        canvas.Restore();
    }

    // Dart's `num %`: the Euclidean remainder, never negative, even for a negative divisor.
    private static double DartModulo(double value, double divisor)
    {
        double result = value % divisor;
        return result < 0 ? result + Math.Abs(divisor) : result;
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate) => oldDelegate is not TimeDialPainter old
        || !ReferenceEquals(old.PrimaryLabels, PrimaryLabels)
        || !ReferenceEquals(old.SelectedLabels, SelectedLabels)
        || old.BackgroundColor != BackgroundColor
        || old.HandColor != HandColor
        || old.Theta != Theta;
}

internal sealed class Dial : StatefulWidget
{
    public Dial(
        TimeOfDay selectedTime,
        HourMinuteMode hourMinuteMode,
        HourDialType hourDialType,
        Action<TimeOfDay>? onChanged,
        Action? onHourSelected,
        Key? key = null) : base(key)
    {
        SelectedTime = selectedTime;
        HourMinuteMode = hourMinuteMode;
        HourDialType = hourDialType;
        OnChanged = onChanged;
        OnHourSelected = onHourSelected;
    }

    public TimeOfDay SelectedTime { get; }
    public HourMinuteMode HourMinuteMode { get; }
    public HourDialType HourDialType { get; }
    public Action<TimeOfDay>? OnChanged { get; }
    public Action? OnHourSelected { get; }

    public override State CreateState() => new DialState();
}

internal sealed class DialState : State<Dial>
{
    private static readonly int[] AmHours = [12, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11];
    private static readonly int[] TwentyFourHoursM2 = [0, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20, 22];

    private AnimationController? _controller;
    private DoubleTween? _thetaTween;
    private DoubleTween? _radiusTween;
    private Animation<double>? _theta;
    private Animation<double>? _radius;
    private bool _dragging;
    private Offset _position;
    private Offset _center;
    private Size _dialSize;
    private TimeDialPainter? _painter;

    private Dial Current => (Dial)StateWidget;

    public override void InitState()
    {
        _controller = new AnimationController(duration: TimePickerConstants.DialAnimateDuration, vsync: this);
        _thetaTween = new DoubleTween(begin: GetThetaForTime(Current.SelectedTime), end: 0);
        _thetaTween.End = _thetaTween.Begin;
        _radiusTween = new DoubleTween(begin: GetRadiusForTime(Current.SelectedTime), end: 0);
        _radiusTween.End = _radiusTween.Begin;
        var curve = new CurvedAnimation(_controller, Curves.FastOutSlowIn);
        _theta = _thetaTween.Animate(curve);
        _radius = _radiusTween.Animate(curve);
        _theta.AddListener(() => SetState(() => { }));
        _radius.AddListener(() => SetState(() => { }));
    }

    public override void DidUpdateWidget(Dial oldWidget)
    {
        var old = (Dial)oldWidget;
        if ((old.HourMinuteMode != Current.HourMinuteMode || old.SelectedTime != Current.SelectedTime)
            && !_dragging)
        {
            AnimateTo(GetThetaForTime(Current.SelectedTime), GetRadiusForTime(Current.SelectedTime));
        }
    }

    public override void Dispose()
    {
        _controller?.Dispose();
        _controller = null;
        _painter?.Dispose();

        base.Dispose();
    }

    private static double Nearest(double target, double a, double b) =>
        Math.Abs(target - a) < Math.Abs(target - b) ? a : b;

    private void AnimateTo(double targetTheta, double targetRadius)
    {
        void AnimateValue(double target, Animation<double> animation, DoubleTween tween, double min, double max)
        {
            double beginValue = Nearest(target, animation.Value, max);
            beginValue = Nearest(target, beginValue, min);
            tween.Begin = beginValue;
            tween.End = target;
            _controller!.SetValue(0);
            _controller.Forward();
        }

        AnimateValue(
            targetTheta,
            _theta!,
            _thetaTween!,
            _theta!.Value - TimePickerConstants.TwoPi,
            _theta.Value + TimePickerConstants.TwoPi);
        AnimateValue(targetRadius, _radius!, _radiusTween!, 0, 1);
    }

    private double GetRadiusForTime(TimeOfDay time)
    {
        if (Current.HourMinuteMode != HourMinuteMode.Hour) return 1;
        return Current.HourDialType == HourDialType.TwentyFourHourDoubleRing
            ? time.Hour >= 12 ? 0 : 1
            : 1;
    }

    private double GetThetaForTime(TimeOfDay time)
    {
        int hoursFactor = Current.HourDialType switch
        {
            HourDialType.TwentyFourHour => TimeOfDay.HoursPerDay,
            _ => TimeOfDay.HoursPerPeriod,
        };
        double fraction = Current.HourMinuteMode == HourMinuteMode.Hour
            ? (time.Hour / (double)hoursFactor) % hoursFactor
            : (time.Minute / (double)TimeOfDay.MinutesPerHour) % TimeOfDay.MinutesPerHour;
        return Modulo((Math.PI / 2) - (fraction * TimePickerConstants.TwoPi), TimePickerConstants.TwoPi);
    }

    private TimeOfDay GetTimeForTheta(double theta, bool roundMinutes, double radius)
    {
        double fraction = Modulo(0.25 - (Modulo(theta, TimePickerConstants.TwoPi) / TimePickerConstants.TwoPi), 1);
        if (Current.HourMinuteMode == HourMinuteMode.Hour)
        {
            int newHour;
            switch (Current.HourDialType)
            {
                case HourDialType.TwentyFourHour:
                    newHour = (int)Math.Round(
                        fraction * TimeOfDay.HoursPerDay,
                        MidpointRounding.AwayFromZero) % TimeOfDay.HoursPerDay;
                    break;
                case HourDialType.TwentyFourHourDoubleRing:
                    newHour = (int)Math.Round(
                        fraction * TimeOfDay.HoursPerPeriod,
                        MidpointRounding.AwayFromZero) % TimeOfDay.HoursPerPeriod;
                    if (radius < 0.5) newHour += TimeOfDay.HoursPerPeriod;
                    break;
                default:
                    newHour = (int)Math.Round(
                        fraction * TimeOfDay.HoursPerPeriod,
                        MidpointRounding.AwayFromZero) % TimeOfDay.HoursPerPeriod;
                    newHour += Current.SelectedTime.PeriodOffset;
                    break;
            }

            return Current.SelectedTime.Replacing(hour: newHour);
        }

        int minute = (int)Math.Round(
            fraction * TimeOfDay.MinutesPerHour,
            MidpointRounding.AwayFromZero) % TimeOfDay.MinutesPerHour;
        if (roundMinutes) minute = ((minute + 2) / 5 * 5) % TimeOfDay.MinutesPerHour;
        return Current.SelectedTime.Replacing(minute: minute);
    }

    private static double Modulo(double value, double modulus)
    {
        double result = value % modulus;
        return result < 0 ? result + modulus : result;
    }

    private void UpdateThetaForPan(bool roundMinutes = false)
    {
        SetState(() =>
        {
            var offset = new Offset(_position.Dx - _center.Dx, _position.Dy - _center.Dy);
            double labelRadius = (Math.Min(_dialSize.Width, _dialSize.Height) / 2) - TimePickerConstants.DialPadding;
            double innerRadius = labelRadius - TimePickerConstants.InnerDialOffset;
            double angle = Modulo(
                Math.Atan2(offset.Dx, offset.Dy) - (Math.PI / 2),
                TimePickerConstants.TwoPi);
            double distance = Math.Sqrt((offset.Dx * offset.Dx) + (offset.Dy * offset.Dy));
            double radius = Math.Clamp(
                (distance - innerRadius) / TimePickerConstants.InnerDialOffset,
                0,
                1);
            if (roundMinutes)
            {
                angle = GetThetaForTime(GetTimeForTheta(angle, roundMinutes: true, radius: radius));
            }

            _thetaTween!.Begin = angle;
            _thetaTween.End = angle;
            _radiusTween!.Begin = radius;
            _radiusTween.End = radius;
        });
    }

    private TimeOfDay NotifyOnChangedIfNeeded(bool roundMinutes = false)
    {
        var current = GetTimeForTheta(_theta!.Value, roundMinutes, _radius!.Value);
        if (Current.OnChanged is null) return current;
        if (current != Current.SelectedTime) Current.OnChanged(current);
        return current;
    }

    private void HandlePanStart(DragStartDetails details)
    {
        _dragging = true;
        var box = (RenderBox)Context.FindRenderObject()!;
        _position = box.GlobalToLocal(details.GlobalPosition);
        _dialSize = box.Size;
        _center = new Offset(_dialSize.Width / 2, _dialSize.Height / 2);
        UpdateThetaForPan();
        NotifyOnChangedIfNeeded();
    }

    private void HandlePanUpdate(DragUpdateDetails details)
    {
        _position = new Offset(_position.Dx + details.Delta.Dx, _position.Dy + details.Delta.Dy);
        UpdateThetaForPan();
        NotifyOnChangedIfNeeded();
    }

    private void HandlePanEnd()
    {
        _dragging = false;
        _position = default;
        _center = default;
        _dialSize = default;
        AnimateTo(GetThetaForTime(Current.SelectedTime), GetRadiusForTime(Current.SelectedTime));
        if (Current.HourMinuteMode == HourMinuteMode.Hour) Current.OnHourSelected?.Invoke();
    }

    private void HandleTapUp(Offset globalPosition)
    {
        var box = (RenderBox)Context.FindRenderObject()!;
        _position = box.GlobalToLocal(globalPosition);
        _dialSize = box.Size;
        _center = new Offset(_dialSize.Width / 2, _dialSize.Height / 2);
        UpdateThetaForPan(roundMinutes: true);
        NotifyOnChangedIfNeeded(roundMinutes: true);
        if (Current.HourMinuteMode == HourMinuteMode.Hour) Current.OnHourSelected?.Invoke();
        var time = GetTimeForTheta(_theta!.Value, roundMinutes: true, radius: _radius!.Value);
        AnimateTo(GetThetaForTime(time), GetRadiusForTime(time));
        _dragging = false;
        _position = default;
        _center = default;
        _dialSize = default;
    }

    private void SelectHour(int hour)
    {
        TimeOfDay time;

        TimeOfDay GetAmPmTime()
        {
            return Current.SelectedTime.Period switch
            {
                DayPeriod.Am => new TimeOfDay(hour, Current.SelectedTime.Minute),
                _ => new TimeOfDay(hour + TimeOfDay.HoursPerPeriod, Current.SelectedTime.Minute),
            };
        }

        switch (Current.HourMinuteMode)
        {
            case HourMinuteMode.Hour:
                time = Current.HourDialType switch
                {
                    HourDialType.TwentyFourHour or HourDialType.TwentyFourHourDoubleRing =>
                        new TimeOfDay(hour, Current.SelectedTime.Minute),
                    _ => GetAmPmTime(),
                };
                break;
            default:
                time = GetAmPmTime();
                break;
        }

        double angle = GetThetaForTime(time);
        _thetaTween!.Begin = angle;
        _thetaTween.End = angle;
        NotifyOnChangedIfNeeded();
    }

    private void SelectMinute(int minute)
    {
        var time = new TimeOfDay(Current.SelectedTime.Hour, minute);
        double angle = GetThetaForTime(time);
        _thetaTween!.Begin = angle;
        _thetaTween.End = angle;
        NotifyOnChangedIfNeeded();
    }

    private TappableLabel BuildTappableLabel(
        TextStyle? textStyle,
        int selectedValue,
        int value,
        bool inner,
        string label,
        Action onTap)
    {
        var painter = new TextPainter(
            text: new TextSpan(style: textStyle, text: label),
            textDirection: TextDirection.Ltr,
            textScaler: MediaQuery.TextScalerOf(Context).Clamp(maxScaleFactor: 2.0));
        painter.Layout();
        return new TappableLabel(value: value, inner: inner, painter: painter, onTap: onTap);
    }

    private List<TappableLabel> Build24HourRing(TextStyle? textStyle, int selectedValue)
    {
        var localizations = MaterialLocalizations.Of(Context);
        var labels = new List<TappableLabel>();
        if (Theme.Of(Context).UseMaterial3)
        {
            for (int hour = 0; hour < TimeOfDay.HoursPerDay; hour++)
            {
                var timeOfDay = new TimeOfDay(hour, 0);
                labels.Add(BuildTappableLabel(
                    textStyle: textStyle,
                    selectedValue: selectedValue,
                    inner: timeOfDay.Hour >= 12,
                    value: timeOfDay.Hour,
                    // The M3 specs for 24-hour ring show 0 hour as 00, but for 1-9, the specs show
                    // single digit.
                    label: timeOfDay.Hour != 0
                        ? localizations.FormatDecimal(timeOfDay.Hour)
                        : localizations.FormatHour(timeOfDay, alwaysUse24HourFormat: true),
                    onTap: () => SelectHour(timeOfDay.Hour)));
            }
        }
        else
        {
            foreach (int hour in TwentyFourHoursM2)
            {
                var timeOfDay = new TimeOfDay(hour, 0);
                labels.Add(BuildTappableLabel(
                    textStyle: textStyle,
                    selectedValue: selectedValue,
                    inner: false,
                    value: timeOfDay.Hour,
                    label: localizations.FormatHour(timeOfDay, alwaysUse24HourFormat: true),
                    onTap: () => SelectHour(timeOfDay.Hour)));
            }
        }

        return labels;
    }

    private List<TappableLabel> Build12HourRing(TextStyle? textStyle, int selectedValue)
    {
        var localizations = MaterialLocalizations.Of(Context);
        bool alwaysUse24HourFormat = MediaQuery.MaybeAlwaysUse24HourFormatOf(Context) ?? false;
        var labels = new List<TappableLabel>();
        foreach (int hour in AmHours)
        {
            var timeOfDay = new TimeOfDay(hour, 0);
            labels.Add(BuildTappableLabel(
                textStyle: textStyle,
                selectedValue: selectedValue,
                inner: false,
                value: timeOfDay.Hour,
                label: localizations.FormatHour(timeOfDay, alwaysUse24HourFormat),
                onTap: () => SelectHour(timeOfDay.Hour)));
        }

        return labels;
    }

    private List<TappableLabel> BuildMinutes(TextStyle? textStyle, int selectedValue)
    {
        var localizations = MaterialLocalizations.Of(Context);
        var labels = new List<TappableLabel>();
        for (int minute = 0; minute < TimeOfDay.MinutesPerHour; minute += 5)
        {
            var timeOfDay = new TimeOfDay(0, minute);
            labels.Add(BuildTappableLabel(
                textStyle: textStyle,
                selectedValue: selectedValue,
                inner: false,
                value: timeOfDay.Minute,
                label: localizations.FormatMinute(timeOfDay),
                onTap: () => SelectMinute(timeOfDay.Minute)));
        }

        return labels;
    }

    public override Widget Build(BuildContext context)
    {
        var theme = Theme.Of(context);
        var pickerTheme = TimePickerModel.ThemeOf(context);
        var defaultTheme = TimePickerModel.DefaultThemeOf(context);
        Color backgroundColor = pickerTheme.DialBackgroundColor ?? defaultTheme.DialBackgroundColor;
        Color dialHandColor = pickerTheme.DialHandColor ?? defaultTheme.DialHandColor;
        TextStyle labelStyle = pickerTheme.DialTextStyle ?? defaultTheme.DialTextStyle;
        Color dialTextUnselectedColor = WidgetStateProperty<Color>.ResolveAs(
            pickerTheme.DialTextColor ?? defaultTheme.DialTextColor,
            new HashSet<WidgetState>());
        Color dialTextSelectedColor = WidgetStateProperty<Color>.ResolveAs(
            pickerTheme.DialTextColor ?? defaultTheme.DialTextColor,
            new HashSet<WidgetState> { WidgetState.Selected });
        TextStyle resolvedUnselectedLabelStyle = labelStyle.CopyWith(color: dialTextUnselectedColor);
        TextStyle resolvedSelectedLabelStyle = labelStyle.CopyWith(color: dialTextSelectedColor);
        Color dotColor = dialTextSelectedColor;

        List<TappableLabel> primaryLabels;
        List<TappableLabel> selectedLabels;
        int selectedDialValue;
        double radiusValue;
        switch (Current.HourMinuteMode)
        {
            case HourMinuteMode.Hour when Current.HourDialType == HourDialType.TwelveHour:
                selectedDialValue = Current.SelectedTime.HourOfPeriod;
                primaryLabels = Build12HourRing(resolvedUnselectedLabelStyle, selectedDialValue);
                selectedLabels = Build12HourRing(resolvedSelectedLabelStyle, selectedDialValue);
                radiusValue = 1;
                break;
            case HourMinuteMode.Hour:
                selectedDialValue = Current.SelectedTime.Hour;
                primaryLabels = Build24HourRing(resolvedUnselectedLabelStyle, selectedDialValue);
                selectedLabels = Build24HourRing(resolvedSelectedLabelStyle, selectedDialValue);
                radiusValue = theme.UseMaterial3 ? _radius!.Value : 1;
                break;
            default:
                selectedDialValue = Current.SelectedTime.Minute;
                primaryLabels = BuildMinutes(resolvedUnselectedLabelStyle, selectedDialValue);
                selectedLabels = BuildMinutes(resolvedSelectedLabelStyle, selectedDialValue);
                radiusValue = 1;
                break;
        }

        _painter?.Dispose();
        _painter = new TimeDialPainter(
            selectedValue: selectedDialValue,
            primaryLabels: primaryLabels,
            selectedLabels: selectedLabels,
            backgroundColor: backgroundColor,
            handColor: dialHandColor,
            handWidth: defaultTheme.HandWidth,
            dotColor: dotColor,
            dotRadius: defaultTheme.DotRadius,
            centerRadius: defaultTheme.CenterRadius,
            theta: _theta!.Value,
            radius: radiusValue,
            textDirection: Directionality.Of(context));

        // Dart's `_Dial.build` uses a plain GestureDetector for the dial's pan and tap handling.
        return new GestureDetector(
            excludeFromSemantics: true,
            onPanStart: HandlePanStart,
            onPanUpdate: HandlePanUpdate,
            onPanEnd: _ => HandlePanEnd(),
            onTapUp: details => HandleTapUp(details.GlobalPosition),
            child: new CustomPaint(painter: _painter));
    }
}

internal sealed class TimePickerBody : StatefulWidget
{
    public TimePickerBody(
        TimeOfDay time,
        Action<TimeOfDay>? onTimeChanged,
        string? helpText = null,
        string? errorInvalidText = null,
        string? hourLabelText = null,
        string? minuteLabelText = null,
        TimePickerEntryMode entryMode = TimePickerEntryMode.Dial,
        Orientation? orientation = null,
        EntryModeChangeCallback? onEntryModeChanged = null,
        bool emptyInitialInput = false,
        string? restorationId = null,
        Key? key = null) : base(key)
    {
        RestorationId = restorationId;
        Time = time;
        OnTimeChanged = onTimeChanged;
        HelpText = helpText;
        ErrorInvalidText = errorInvalidText;
        HourLabelText = hourLabelText;
        MinuteLabelText = minuteLabelText;
        EntryMode = entryMode;
        Orientation = orientation;
        OnEntryModeChanged = onEntryModeChanged;
        EmptyInitialInput = emptyInitialInput;
    }

    public string? RestorationId { get; }

    public TimeOfDay Time { get; }
    public Action<TimeOfDay>? OnTimeChanged { get; }
    public string? HelpText { get; }
    public string? ErrorInvalidText { get; }
    public string? HourLabelText { get; }
    public string? MinuteLabelText { get; }
    public TimePickerEntryMode EntryMode { get; }
    public Orientation? Orientation { get; }
    public EntryModeChangeCallback? OnEntryModeChanged { get; }
    public bool EmptyInitialInput { get; }

    public override State CreateState() => new TimePickerBodyState();
}

internal sealed class TimePickerBodyState : RestorationState<TimePickerBody>
{
    private readonly RestorableEnum<HourMinuteMode> _hourMinuteMode =
        new(HourMinuteMode.Hour, Enum.GetValues<HourMinuteMode>());
    private readonly RestorableEnumN<HourMinuteMode> _lastModeAnnounced =
        new(null, Enum.GetValues<HourMinuteMode>());
    private readonly RestorableBoolN _autofocusHour = new(null);
    private readonly RestorableBoolN _autofocusMinute = new(null);
    private RestorableTimeOfDay? _selectedTimeValue;
    private RestorableTimeOfDay _selectedTime => _selectedTimeValue ??= new(Current.Time);
    private RestorableEnumN<Orientation>? _orientationValue;
    private RestorableEnumN<Orientation> _orientation =>
        _orientationValue ??= new(Current.Orientation, Enum.GetValues<Orientation>());
    private Timer? _vibrateTimer;

    private TimePickerBody Current => Widget;

    internal TimeOfDay SelectedTime => _selectedTime.Value;

    protected override string? RestorationId => Current.RestorationId;

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        RegisterForRestoration(_hourMinuteMode, "hour_minute_mode");
        RegisterForRestoration(_lastModeAnnounced, "last_mode_announced");
        RegisterForRestoration(_autofocusHour, "autofocus_hour");
        RegisterForRestoration(_autofocusMinute, "autofocus_minute");
        RegisterForRestoration(_selectedTime, "selected_time");
        RegisterForRestoration(_orientation, "orientation");
    }

    public override void DidUpdateWidget(TimePickerBody oldWidget)
    {
        var old = (TimePickerBody)oldWidget;
        if (old.Orientation != Current.Orientation) _orientation.Value = Current.Orientation;
        if (old.Time != Current.Time) _selectedTime.Value = Current.Time;
    }

    public override void Dispose()
    {
        _vibrateTimer?.Cancel();
        _vibrateTimer = null;
        _orientation.Dispose();
        _selectedTime.Dispose();
        _hourMinuteMode.Dispose();
        _lastModeAnnounced.Dispose();
        _autofocusHour.Dispose();
        _autofocusMinute.Dispose();
        base.Dispose();
    }

    private void Vibrate()
    {
        switch (Theme.Of(Context).Platform)
        {
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                _vibrateTimer?.Cancel();
                _vibrateTimer = new Timer(TimePickerConstants.VibrateCommitDelay, () =>
                {
                    HapticFeedback.Vibrate();
                    _vibrateTimer = null;
                });
                break;
            default:
                break;
        }
    }

    private void HandleHourMinuteModeChanged(HourMinuteMode mode)
    {
        Vibrate();
        SetState(() => _hourMinuteMode.Value = mode);
    }

    private void HandleEntryModeToggle()
    {
        var newMode = Current.EntryMode;
        SetState(() =>
        {
            switch (Current.EntryMode)
            {
                case TimePickerEntryMode.Dial:
                    newMode = TimePickerEntryMode.Input;
                    break;
                case TimePickerEntryMode.Input:
                    _autofocusHour.Value = false;
                    _autofocusMinute.Value = false;
                    newMode = TimePickerEntryMode.Dial;
                    break;
                default:
                    break;
            }
        });
        Current.OnEntryModeChanged?.Invoke(newMode);
    }

    private void HandleTimeChanged(TimeOfDay value)
    {
        Vibrate();
        SetState(() =>
        {
            _selectedTime.Value = value;
            Current.OnTimeChanged?.Invoke(value);
        });
    }

    private void HandleHourDoubleTapped()
    {
        _autofocusHour.Value = true;
        HandleEntryModeToggle();
    }

    private void HandleMinuteDoubleTapped()
    {
        _autofocusMinute.Value = true;
        HandleEntryModeToggle();
    }

    private void HandleHourSelected() => SetState(() => _hourMinuteMode.Value = HourMinuteMode.Minute);

    public override Widget Build(BuildContext context)
    {
        var theme = Theme.Of(context);
        var localizations = MaterialLocalizations.Of(context);
        bool alwaysUse24HourFormat = MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false;
        var timeOfDayFormat = localizations.TimeOfDayFormat(alwaysUse24HourFormat);
        TimePickerDefaults defaultTheme = theme.UseMaterial3
            ? new TimePickerDefaultsM3(context, Current.EntryMode)
            : new TimePickerDefaultsM2(context);
        var orientation = _orientation.Value ?? MediaQuery.MaybeOrientationOf(context) ?? Orientation.Portrait;
        var hourMode = TimeOfDay.HourFormatOf(timeOfDayFormat) switch
        {
            HourFormat.H12 => HourDialType.TwelveHour,
            _ => theme.UseMaterial3 ? HourDialType.TwentyFourHourDoubleRing : HourDialType.TwentyFourHour,
        };

        Widget picker;
        if (Current.EntryMode is TimePickerEntryMode.Dial or TimePickerEntryMode.DialOnly)
        {
            string helpText = Current.HelpText ?? (theme.UseMaterial3
                ? localizations.TimePickerDialHelpText
                : localizations.TimePickerDialHelpText.ToUpperInvariant());
            double portraitAdjustment = Math.Max(
                0,
                (2 * WidgetConstants.MinInteractiveDimension) - defaultTheme.DayPeriodPortraitSize.Height);
            var dialPadding = orientation == Orientation.Portrait
                ? EdgeInsetsGeometry.Only(left: 12, right: 12, top: 36 - (portraitAdjustment / 2))
                : EdgeInsetsGeometry.DirectionalOnly(start: 64);
            Widget dial = new Padding(
                dialPadding,
                new ExcludeSemantics(new SizedBox(
                    width: defaultTheme.DialSize.Width,
                    height: defaultTheme.DialSize.Height,
                    child: new AspectRatio(
                        aspectRatio: 1,
                        child: new Dial(
                            selectedTime: _selectedTime.Value,
                            hourMinuteMode: _hourMinuteMode.Value,
                            hourDialType: hourMode,
                            onChanged: HandleTimeChanged,
                            onHourSelected: HandleHourSelected)))));

            picker = orientation == Orientation.Portrait
                ? new Column(
                    mainAxisSize: MainAxisSize.Min,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    children:
                    [
                        new Padding(
                            EdgeInsetsGeometry.Symmetric(horizontal: theme.UseMaterial3 ? 0 : 16),
                            new DialTimePickerHeader(helpText)),
                        new Expanded(new Column(
                            mainAxisSize: MainAxisSize.Min,
                            children:
                            [
                                new Expanded(new Padding(
                                    EdgeInsetsGeometry.Symmetric(horizontal: theme.UseMaterial3 ? 0 : 16),
                                    dial)),
                            ])),
                    ])
                : new Column(children:
                [
                    new Expanded(new Padding(
                        EdgeInsetsGeometry.Symmetric(horizontal: theme.UseMaterial3 ? 0 : 16),
                        new Row(
                            crossAxisAlignment: CrossAxisAlignment.Stretch,
                            children: [new DialTimePickerHeader(helpText), new Expanded(dial)]))),
                ]);
        }
        else
        {
            string helpText = Current.HelpText ?? (theme.UseMaterial3
                ? localizations.TimePickerInputHelpText
                : localizations.TimePickerInputHelpText.ToUpperInvariant());
            picker = new Column(
                mainAxisSize: MainAxisSize.Min,
                children:
                [
                    new TimePickerInput(
                        restorationId: "time_picker_input",
                        initialSelectedTime: _selectedTime.Value,
                        errorInvalidText: Current.ErrorInvalidText,
                        hourLabelText: Current.HourLabelText,
                        minuteLabelText: Current.MinuteLabelText,
                        helpText: helpText,
                        autofocusHour: _autofocusHour.Value,
                        autofocusMinute: _autofocusMinute.Value,
                        emptyInitialTime: Current.EmptyInitialInput),
                ]);
        }

        return new TimePickerModel(
            entryMode: Current.EntryMode,
            selectedTime: _selectedTime.Value,
            hourMinuteMode: _hourMinuteMode.Value,
            orientation: orientation,
            onHourMinuteModeChanged: HandleHourMinuteModeChanged,
            onHourDoubleTapped: HandleHourDoubleTapped,
            onMinuteDoubleTapped: HandleMinuteDoubleTapped,
            hourDialType: hourMode,
            onSelectedTimeChanged: HandleTimeChanged,
            useMaterial3: theme.UseMaterial3,
            use24HourFormat: alwaysUse24HourFormat,
            theme: TimePickerTheme.Of(context),
            defaultTheme: defaultTheme,
            child: picker);
    }
}

public sealed class TimePickerDialog : StatefulWidget
{
    public TimePickerDialog(
        TimeOfDay initialTime,
        string? cancelText = null,
        string? confirmText = null,
        string? helpText = null,
        string? errorInvalidText = null,
        string? hourLabelText = null,
        string? minuteLabelText = null,
        string? restorationId = null,
        TimePickerEntryMode initialEntryMode = TimePickerEntryMode.Dial,
        Orientation? orientation = null,
        EntryModeChangeCallback? onEntryModeChanged = null,
        Icon? switchToInputEntryModeIcon = null,
        Icon? switchToTimerEntryModeIcon = null,
        bool emptyInitialInput = false,
        Key? key = null) : base(key)
    {
        InitialTime = initialTime;
        CancelText = cancelText;
        ConfirmText = confirmText;
        HelpText = helpText;
        ErrorInvalidText = errorInvalidText;
        HourLabelText = hourLabelText;
        MinuteLabelText = minuteLabelText;
        RestorationId = restorationId;
        InitialEntryMode = initialEntryMode;
        Orientation = orientation;
        OnEntryModeChanged = onEntryModeChanged;
        SwitchToInputEntryModeIcon = switchToInputEntryModeIcon;
        SwitchToTimerEntryModeIcon = switchToTimerEntryModeIcon;
        EmptyInitialInput = emptyInitialInput;
    }

    public TimeOfDay InitialTime { get; }
    public string? CancelText { get; }
    public string? ConfirmText { get; }
    public string? HelpText { get; }
    public string? ErrorInvalidText { get; }
    public string? HourLabelText { get; }
    public string? MinuteLabelText { get; }
    public string? RestorationId { get; }
    public TimePickerEntryMode InitialEntryMode { get; }
    public Orientation? Orientation { get; }
    public EntryModeChangeCallback? OnEntryModeChanged { get; }
    public Icon? SwitchToInputEntryModeIcon { get; }
    public Icon? SwitchToTimerEntryModeIcon { get; }
    public bool EmptyInitialInput { get; }

    public override State CreateState() => new TimePickerDialogState();
}

internal sealed class TimePickerDialogState : RestorationState<TimePickerDialog>
{
    internal static readonly Size PortraitSize = new(310, 468);
    internal static readonly Size LandscapeSize = new(524, 342);
    internal static readonly Size LandscapeSizeM2 = new(508, 300);
    internal static readonly Size InputSize = new(312, 252);
    internal const double InputMinimumHeight = 216;
    internal static readonly Size MinPortraitSize = new(238, 326);
    internal static readonly Size MinLandscapeSize = new(416, 248);
    internal static readonly Size MinInputSize = new(312, 196);

    private readonly LabeledGlobalKey<FormState> _formKey = new("time-picker-form");
    private RestorableTimeOfDay? _selectedTimeValue;
    private RestorableTimeOfDay _selectedTime => _selectedTimeValue ??= new(Current.InitialTime);
    private RestorableEnum<TimePickerEntryMode>? _entryModeValue;
    private RestorableEnum<TimePickerEntryMode> _entryMode =>
        _entryModeValue ??= new(Current.InitialEntryMode, Enum.GetValues<TimePickerEntryMode>());
    private readonly RestorableEnum<AutovalidateMode> _autovalidateMode =
        new(AutovalidateMode.Disabled, Enum.GetValues<AutovalidateMode>());
    private RestorableEnumN<Orientation>? _orientationValue;
    private RestorableEnumN<Orientation> _orientation =>
        _orientationValue ??= new(Current.Orientation, Enum.GetValues<Orientation>());

    private TimePickerDialog Current => Widget;

    protected override string? RestorationId => Current.RestorationId;

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        RegisterForRestoration(_selectedTime, "selected_time");
        RegisterForRestoration(_entryMode, "entry_mode");
        RegisterForRestoration(_autovalidateMode, "autovalidate_mode");
        RegisterForRestoration(_orientation, "orientation");
    }

    public override void Dispose()
    {
        _selectedTime.Dispose();
        _entryMode.Dispose();
        _autovalidateMode.Dispose();
        _orientation.Dispose();
        base.Dispose();
    }

    private void HandleTimeChanged(TimeOfDay value)
    {
        if (value == _selectedTime.Value) return;
        SetState(() => _selectedTime.Value = value);
    }

    private void HandleEntryModeChanged(TimePickerEntryMode value)
    {
        if (value == _entryMode.Value) return;
        SetState(() =>
        {
            switch (_entryMode.Value)
            {
                case TimePickerEntryMode.Dial:
                    _autovalidateMode.Value = AutovalidateMode.Disabled;
                    break;
                case TimePickerEntryMode.Input:
                    _formKey.CurrentState?.Save();
                    break;
                default:
                    break;
            }

            _entryMode.Value = value;
            Current.OnEntryModeChanged?.Invoke(value);
        });
    }

    private void ToggleEntryMode() => HandleEntryModeChanged(_entryMode.Value switch
    {
        TimePickerEntryMode.Dial => TimePickerEntryMode.Input,
        TimePickerEntryMode.Input => TimePickerEntryMode.Dial,
        _ => _entryMode.Value,
    });

    private void HandleCancel() => Navigator.Pop(Context);

    private void HandleOk()
    {
        if (_entryMode.Value is TimePickerEntryMode.Input or TimePickerEntryMode.InputOnly)
        {
            var form = _formKey.CurrentState;
            if (form is null || !form.Validate())
            {
                SetState(() => _autovalidateMode.Value = AutovalidateMode.Always);
                return;
            }

            form.Save();
        }

        Navigator.Pop(Context, _selectedTime.Value);
    }

    private double InputWidth(BuildContext context, TimePickerDefaults defaults, bool useMaterial3, double baseWidth)
    {
        var localizations = MaterialLocalizations.Of(context);
        var format = localizations.TimeOfDayFormat(MediaQuery.MaybeAlwaysUse24HourFormatOf(context) ?? false);
        return format switch
        {
            TimeOfDayFormat.ASpaceHColonMm or TimeOfDayFormat.HColonMmSpaceA =>
                baseWidth - (useMaterial3 ? 32 : 0),
            _ => baseWidth - defaults.DayPeriodPortraitSize.Width - 12,
        };
    }

    private Size MinDialogSize(BuildContext context, TimePickerDefaults defaults, bool useMaterial3)
    {
        var orientation = _orientation.Value ?? MediaQuery.MaybeOrientationOf(context) ?? Orientation.Portrait;
        if (_entryMode.Value is TimePickerEntryMode.Dial or TimePickerEntryMode.DialOnly)
        {
            return orientation == Orientation.Portrait ? MinPortraitSize : MinLandscapeSize;
        }

        return new Size(
            InputWidth(context, defaults, useMaterial3, MinInputSize.Width),
            MinInputSize.Height);
    }

    private Size DialogSize(BuildContext context, TimePickerDefaults defaults, bool useMaterial3)
    {
        var orientation = _orientation.Value ?? MediaQuery.MaybeOrientationOf(context) ?? Orientation.Portrait;
        var scaler = MediaQuery.TextScalerOf(context)
            .Clamp(maxScaleFactor: 1.1);
        double textScaleFactor = scaler.Scale(14.0) / 14.0;

        Size timePickerSize;
        if (_entryMode.Value is TimePickerEntryMode.Dial or TimePickerEntryMode.DialOnly)
        {
            timePickerSize = orientation == Orientation.Portrait
                ? PortraitSize
                : new Size(
                    LandscapeSize.Width * textScaleFactor,
                    useMaterial3 ? LandscapeSize.Height : LandscapeSizeM2.Height);
        }
        else
        {
            timePickerSize = new Size(
                InputWidth(context, defaults, useMaterial3, InputSize.Width),
                InputSize.Height);
        }

        return new Size(timePickerSize.Width, timePickerSize.Height * textScaleFactor);
    }

    public override Widget Build(BuildContext context)
    {
        var theme = Theme.Of(context);
        var localizations = MaterialLocalizations.Of(context);
        var pickerTheme = TimePickerTheme.Of(context);
        TimePickerDefaults defaultTheme = theme.UseMaterial3
            ? new TimePickerDefaultsM3(context, _entryMode.Value)
            : new TimePickerDefaultsM2(context);
        var shape = pickerTheme.Shape ?? defaultTheme.Shape;
        var entryModeIconColor = pickerTheme.EntryModeIconColor ?? defaultTheme.EntryModeIconColor;
        bool inputMode = _entryMode.Value is TimePickerEntryMode.Input or TimePickerEntryMode.InputOnly;

        var actionChildren = new List<Widget>();
        if (_entryMode.Value is TimePickerEntryMode.Dial or TimePickerEntryMode.Input)
        {
            bool dialMode = _entryMode.Value == TimePickerEntryMode.Dial;
            actionChildren.Add(new IconButton(
                color: theme.UseMaterial3 ? null : entryModeIconColor,
                style: theme.UseMaterial3
                    ? IconButton.StyleFrom(foregroundColor: entryModeIconColor)
                    : null,
                onPressed: ToggleEntryMode,
                icon: dialMode
                    ? Current.SwitchToInputEntryModeIcon ?? new Icon(Icons.KeyboardOutlined)
                    : Current.SwitchToTimerEntryModeIcon ?? new Icon(Icons.AccessTime),
                tooltip: dialMode
                    ? localizations.InputTimeModeButtonLabel
                    : localizations.DialModeButtonLabel));
        }

        actionChildren.Add(new Expanded(new ConstrainedBox(
            new BoxConstraints(MinHeight: 36),
            new Align(
                alignment: AlignmentDirectional.CenterEnd,
                child: new OverflowBar(
                    spacing: 8,
                    overflowAlignment: OverflowBarAlignment.End,
                    children:
                    [
                        new TextButton(
                            style: pickerTheme.CancelButtonStyle ?? defaultTheme.CancelButtonStyle,
                            onPressed: HandleCancel,
                            child: new Text(Current.CancelText ?? (theme.UseMaterial3
                                ? localizations.CancelButtonLabel
                                : localizations.CancelButtonLabel.ToUpperInvariant()))),
                        new TextButton(
                            style: pickerTheme.ConfirmButtonStyle ?? defaultTheme.ConfirmButtonStyle,
                            onPressed: HandleOk,
                            child: new Text(Current.ConfirmText ?? localizations.OkButtonLabel)),
                    ])))));

        Widget actions = new Padding(
            EdgeInsetsGeometry.DirectionalOnly(start: theme.UseMaterial3 ? 0 : 4),
            new Row(children: actionChildren));

        double tapTargetHeightOffset = theme.MaterialTapTargetSize == MaterialTapTargetSize.ShrinkWrap ? -12 : 0;
        var dialogSize = DialogSize(context, defaultTheme, theme.UseMaterial3);
        var minDialogSize = MinDialogSize(context, defaultTheme, theme.UseMaterial3);
        dialogSize = new Size(dialogSize.Width, dialogSize.Height + tapTargetHeightOffset);
        minDialogSize = new Size(minDialogSize.Width, minDialogSize.Height + tapTargetHeightOffset);

        Widget body = new TimePickerBody(
            restorationId: "time_picker",
            time: Current.InitialTime,
            onTimeChanged: HandleTimeChanged,
            helpText: Current.HelpText,
            errorInvalidText: Current.ErrorInvalidText,
            hourLabelText: Current.HourLabelText,
            minuteLabelText: Current.MinuteLabelText,
            entryMode: _entryMode.Value,
            orientation: Current.Orientation,
            onEntryModeChanged: HandleEntryModeChanged,
            emptyInitialInput: Current.EmptyInitialInput);
        body = new Form(key: _formKey, autovalidateMode: _autovalidateMode.Value, child: body);
        if (!inputMode) body = new Flexible(body);

        return new Dialog(
            shape: shape,
            elevation: pickerTheme.Elevation ?? defaultTheme.Elevation,
            backgroundColor: pickerTheme.BackgroundColor ?? defaultTheme.BackgroundColor,
            insetPadding: EdgeInsets.Symmetric(horizontal: 16, vertical: inputMode ? 0 : 24),
            child: new Padding(
                (pickerTheme.Padding ?? defaultTheme.Padding).Resolve(
                    Directionality.MaybeOf(context) ?? TextDirection.Ltr),
                new LayoutBuilder((_, constraints) =>
                {
                    var constrainedSize = constraints.Constrain(dialogSize);
                    var allowedSize = new Size(
                        Math.Max(constrainedSize.Width, minDialogSize.Width),
                        Math.Max(constrainedSize.Height, minDialogSize.Height));
                    return new SingleChildScrollView(
                        restorationId: "time_picker_scroll_view_horizontal",
                        scrollDirection: Axis.Horizontal,
                        child: new SingleChildScrollView(
                            restorationId: "time_picker_scroll_view_vertical",
                            child: new AnimatedContainer(
                                duration: TimePickerConstants.DialogSizeAnimationDuration,
                                curve: Curves.EaseIn,
                                width: allowedSize.Width,
                                constraints: new BoxConstraints(
                                    MinHeight: InputMinimumHeight,
                                    MaxHeight: allowedSize.Height),
                                child: new Column(
                                    mainAxisSize: MainAxisSize.Min,
                                    mainAxisAlignment: MainAxisAlignment.SpaceBetween,
                                    crossAxisAlignment: CrossAxisAlignment.Start,
                                    children: [body, actions]))));
                })));
    }
}

public static class MaterialTimePickers
{
    public static Task<TimeOfDay?> ShowTimePicker(
        BuildContext context,
        TimeOfDay initialTime,
        TimePickerTransitionBuilder? builder = null,
        bool barrierDismissible = true,
        Color? barrierColor = null,
        string? barrierLabel = null,
        bool useRootNavigator = true,
        TimePickerEntryMode initialEntryMode = TimePickerEntryMode.Dial,
        string? cancelText = null,
        string? confirmText = null,
        string? helpText = null,
        string? errorInvalidText = null,
        string? hourLabelText = null,
        string? minuteLabelText = null,
        RouteSettings? routeSettings = null,
        EntryModeChangeCallback? onEntryModeChanged = null,
        Orientation? orientation = null,
        Icon? switchToInputEntryModeIcon = null,
        Icon? switchToTimerEntryModeIcon = null,
        bool emptyInitialInput = false,
        Offset? anchorPoint = null)
    {
        DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
        Widget dialog = new TimePickerDialog(
            initialTime: initialTime,
            initialEntryMode: initialEntryMode,
            cancelText: cancelText,
            confirmText: confirmText,
            helpText: helpText,
            errorInvalidText: errorInvalidText,
            hourLabelText: hourLabelText,
            minuteLabelText: minuteLabelText,
            orientation: orientation,
            onEntryModeChanged: onEntryModeChanged,
            switchToInputEntryModeIcon: switchToInputEntryModeIcon,
            switchToTimerEntryModeIcon: switchToTimerEntryModeIcon,
            emptyInitialInput: emptyInitialInput);
        return MaterialDialogs.ShowDialog<TimeOfDay?>(
            context,
            routeContext => builder?.Invoke(routeContext, dialog) ?? dialog,
            barrierDismissible: barrierDismissible,
            barrierColor: barrierColor,
            barrierLabel: barrierLabel,
            useRootNavigator: useRootNavigator,
            routeSettings: routeSettings,
            anchorPoint: anchorPoint);
    }
}
