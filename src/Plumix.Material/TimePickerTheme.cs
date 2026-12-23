using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/time_picker_theme.dart

public sealed partial record TimePickerThemeData(
    Color? BackgroundColor = null,
    ButtonStyle? CancelButtonStyle = null,
    ButtonStyle? ConfirmButtonStyle = null,
    BorderSide? DayPeriodBorderSide = null,
    Color? DayPeriodColor = null,
    OutlinedBorder? DayPeriodShape = null,
    Color? DayPeriodTextColor = null,
    TextStyle? DayPeriodTextStyle = null,
    Color? DialBackgroundColor = null,
    Color? DialHandColor = null,
    Color? DialTextColor = null,
    TextStyle? DialTextStyle = null,
    double? Elevation = null,
    Color? EntryModeIconColor = null,
    TextStyle? HelpTextStyle = null,
    Color? HourMinuteColor = null,
    ShapeBorder? HourMinuteShape = null,
    Color? HourMinuteTextColor = null,
    TextStyle? HourMinuteTextStyle = null,
    InputDecorationThemeData? InputDecorationTheme = null,
    EdgeInsetsGeometry? Padding = null,
    ShapeBorder? Shape = null,
    IWidgetStateProperty<Color?>? TimeSelectorSeparatorColor = null,
    IWidgetStateProperty<TextStyle?>? TimeSelectorSeparatorTextStyle = null) : IDiagnosticable
{
    private readonly Color? _dayPeriodColor = DayPeriodColor;

    /// Mirrors Dart's `dayPeriodColor` getter: a plain `Color` (one that reached this property through
    /// the implicit `Color` -> `WidgetStateColor` conversion) is wrapped so it only applies while
    /// selected and resolves to transparent otherwise. An explicitly built state color passes through.
    public Color? DayPeriodColor
    {
        get
        {
            if (_dayPeriodColor is null || _dayPeriodColor is WidgetStateColor)
            {
                return _dayPeriodColor;
            }

            var constant = _dayPeriodColor;
            return WidgetStateColor.ResolveWith(
                states => states.Contains(WidgetState.Selected) ? constant : Colors.Transparent);
        }
        init => _dayPeriodColor = value;
    }

    public TimePickerThemeData CopyWith(
        Color? backgroundColor = null,
        ButtonStyle? cancelButtonStyle = null,
        ButtonStyle? confirmButtonStyle = null,
        BorderSide? dayPeriodBorderSide = null,
        Color? dayPeriodColor = null,
        OutlinedBorder? dayPeriodShape = null,
        Color? dayPeriodTextColor = null,
        TextStyle? dayPeriodTextStyle = null,
        Color? dialBackgroundColor = null,
        Color? dialHandColor = null,
        Color? dialTextColor = null,
        TextStyle? dialTextStyle = null,
        double? elevation = null,
        Color? entryModeIconColor = null,
        TextStyle? helpTextStyle = null,
        Color? hourMinuteColor = null,
        ShapeBorder? hourMinuteShape = null,
        Color? hourMinuteTextColor = null,
        TextStyle? hourMinuteTextStyle = null,
        InputDecorationThemeData? inputDecorationTheme = null,
        EdgeInsetsGeometry? padding = null,
        ShapeBorder? shape = null,
        IWidgetStateProperty<Color?>? timeSelectorSeparatorColor = null,
        IWidgetStateProperty<TextStyle?>? timeSelectorSeparatorTextStyle = null) => this with
    {
        BackgroundColor = backgroundColor ?? BackgroundColor,
        CancelButtonStyle = cancelButtonStyle ?? CancelButtonStyle,
        ConfirmButtonStyle = confirmButtonStyle ?? ConfirmButtonStyle,
        DayPeriodBorderSide = dayPeriodBorderSide ?? DayPeriodBorderSide,
        DayPeriodColor = dayPeriodColor ?? _dayPeriodColor,
        DayPeriodShape = dayPeriodShape ?? DayPeriodShape,
        DayPeriodTextColor = dayPeriodTextColor ?? DayPeriodTextColor,
        DayPeriodTextStyle = dayPeriodTextStyle ?? DayPeriodTextStyle,
        DialBackgroundColor = dialBackgroundColor ?? DialBackgroundColor,
        DialHandColor = dialHandColor ?? DialHandColor,
        DialTextColor = dialTextColor ?? DialTextColor,
        DialTextStyle = dialTextStyle ?? DialTextStyle,
        Elevation = elevation ?? Elevation,
        EntryModeIconColor = entryModeIconColor ?? EntryModeIconColor,
        HelpTextStyle = helpTextStyle ?? HelpTextStyle,
        HourMinuteColor = hourMinuteColor ?? HourMinuteColor,
        HourMinuteShape = hourMinuteShape ?? HourMinuteShape,
        HourMinuteTextColor = hourMinuteTextColor ?? HourMinuteTextColor,
        HourMinuteTextStyle = hourMinuteTextStyle ?? HourMinuteTextStyle,
        InputDecorationTheme = inputDecorationTheme ?? InputDecorationTheme,
        Padding = padding ?? Padding,
        Shape = shape ?? Shape,
        TimeSelectorSeparatorColor = timeSelectorSeparatorColor ?? TimeSelectorSeparatorColor,
        TimeSelectorSeparatorTextStyle = timeSelectorSeparatorTextStyle ?? TimeSelectorSeparatorTextStyle,
    };

    public void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        properties.Add(new ColorProperty(
            "backgroundColor", BackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ButtonStyle?>(
            "cancelButtonStyle", CancelButtonStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ButtonStyle?>(
            "confirmButtonStyle", ConfirmButtonStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<BorderSide?>(
            "dayPeriodBorderSide", DayPeriodBorderSide, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "dayPeriodColor", DayPeriodColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "dayPeriodShape", DayPeriodShape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "dayPeriodTextColor", DayPeriodTextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "dayPeriodTextStyle", DayPeriodTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "dialBackgroundColor", DialBackgroundColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "dialHandColor", DialHandColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "dialTextColor", DialTextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "dialTextStyle", DialTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DoubleProperty("elevation", Elevation, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "entryModeIconColor", EntryModeIconColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "helpTextStyle", HelpTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "hourMinuteColor", HourMinuteColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "hourMinuteShape", HourMinuteShape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new ColorProperty(
            "hourMinuteTextColor", HourMinuteTextColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "hourMinuteTextStyle", HourMinuteTextStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<InputDecorationThemeData?>(
            "inputDecorationTheme", InputDecorationTheme, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry?>(
            "padding", Padding, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<ShapeBorder?>(
            "shape", Shape, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<Color?>?>(
            "timeSelectorSeparatorColor", TimeSelectorSeparatorColor, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<IWidgetStateProperty<TextStyle?>?>(
            "timeSelectorSeparatorTextStyle",
            TimeSelectorSeparatorTextStyle,
            defaultValue: DiagnosticsDefaults.NullValue));
    }

    /// <summary>Dart's <c>Diagnosticable.toString</c>.</summary>
    public override string ToString() => Diagnostics.DiagnosticableToString(this);
}

public class TimePickerTheme : InheritedTheme
{
    public TimePickerTheme(TimePickerThemeData data, Widget child, Key? key = null) : base(child, key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public TimePickerThemeData Data { get; }

    public override Widget Wrap(BuildContext context, Widget child) => new TimePickerTheme(Data, child);

    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        !Equals(Data, ((TimePickerTheme)oldWidget).Data);

    public static TimePickerThemeData Of(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<TimePickerTheme>()?.Data ?? Theme.Of(context).TimePickerTheme;
}

/// The non-nullable default surface Flutter models as `_TimePickerDefaults`. It also carries the
/// sizing members that never made it onto `TimePickerThemeData`.
internal abstract class TimePickerDefaults
{
    public abstract Color BackgroundColor { get; }

    public abstract ButtonStyle CancelButtonStyle { get; }

    public abstract ButtonStyle ConfirmButtonStyle { get; }

    public abstract BorderSide DayPeriodBorderSide { get; }

    public abstract Color DayPeriodColor { get; }

    public abstract OutlinedBorder DayPeriodShape { get; }

    public abstract Size DayPeriodInputSize { get; }

    public abstract Size DayPeriodLandscapeSize { get; }

    public abstract Size DayPeriodPortraitSize { get; }

    public abstract Color DayPeriodTextColor { get; }

    public abstract TextStyle DayPeriodTextStyle { get; }

    public abstract Color DialBackgroundColor { get; }

    public abstract Color DialHandColor { get; }

    public abstract Size DialSize { get; }

    public abstract double HandWidth { get; }

    public abstract double DotRadius { get; }

    public abstract double CenterRadius { get; }

    public abstract Color DialTextColor { get; }

    public abstract TextStyle DialTextStyle { get; }

    public abstract double Elevation { get; }

    public abstract Color EntryModeIconColor { get; }

    public abstract TextStyle HelpTextStyle { get; }

    public abstract Color HourMinuteColor { get; }

    public abstract ShapeBorder HourMinuteShape { get; }

    public abstract Size HourMinuteSize { get; }

    public abstract Size HourMinuteSize24Hour { get; }

    public abstract Size HourMinuteInputSize { get; }

    public abstract Size HourMinuteInputSize24Hour { get; }

    public abstract Color HourMinuteTextColor { get; }

    public abstract TextStyle HourMinuteTextStyle { get; }

    public abstract InputDecorationThemeData InputDecorationTheme { get; }

    public abstract EdgeInsetsGeometry Padding { get; }

    public abstract ShapeBorder Shape { get; }

    /// Null for Material 2, matching Dart, where only `_TimePickerDefaultsM3` overrides it.
    public virtual IWidgetStateProperty<Color?>? TimeSelectorSeparatorColor => null;

    /// Null for Material 2, matching Dart, where only `_TimePickerDefaultsM3` overrides it.
    public virtual IWidgetStateProperty<TextStyle?>? TimeSelectorSeparatorTextStyle => null;

    internal static Color WithOpacity(Color color, double opacity) => color.WithOpacity(opacity);

    internal static Color AlphaBlend(Color foreground, Color background) => Color.AlphaBlend(foreground, background);
}

// Dart parity source: material_ui/lib/src/time_picker.dart (_TimePickerDefaultsM2)
internal sealed class TimePickerDefaultsM2 : TimePickerDefaults
{
    private static readonly OutlinedBorder DefaultShape = new RoundedRectangleBorder(
        borderRadius: Plumix.Rendering.BorderRadius.Circular(4));

    private readonly ColorScheme _colors;
    private readonly TextTheme _textTheme;

    public TimePickerDefaultsM2(BuildContext context)
    {
        var theme = Theme.Of(context);
        _colors = theme.ColorScheme;
        _textTheme = theme.TextTheme;
    }

    public override Color BackgroundColor => _colors.Surface;

    public override ButtonStyle CancelButtonStyle => TextButton.StyleFrom();

    public override ButtonStyle ConfirmButtonStyle => TextButton.StyleFrom();

    public override BorderSide DayPeriodBorderSide =>
        new(AlphaBlend(WithOpacity(_colors.OnSurface, 0.38), _colors.Surface));

    public override Color DayPeriodColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Selected)
            ? WithOpacity(_colors.Primary, _colors.Brightness == Brightness.Dark ? 0.24 : 0.12)
            : Colors.Transparent);

    public override OutlinedBorder DayPeriodShape => DefaultShape;

    public override Size DayPeriodPortraitSize => new(52, 80);

    public override Size DayPeriodLandscapeSize => new(0, 40);

    public override Size DayPeriodInputSize => new(52, 70);

    public override Color DayPeriodTextColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Selected)
            ? _colors.Primary
            : WithOpacity(_colors.OnSurface, 0.60));

    public override TextStyle DayPeriodTextStyle => _textTheme.TitleMedium!.CopyWith(color: DayPeriodTextColor);

    public override Color DialBackgroundColor =>
        WithOpacity(_colors.OnSurface, _colors.Brightness == Brightness.Dark ? 0.12 : 0.08);

    public override Color DialHandColor => _colors.Primary;

    public override Size DialSize => new(280, 280);

    public override double HandWidth => 2;

    public override double DotRadius => 22;

    public override double CenterRadius => 4;

    public override Color DialTextColor => WidgetStateColor.ResolveWith(
        states => states.Contains(WidgetState.Selected) ? _colors.Surface : _colors.OnSurface);

    public override TextStyle DialTextStyle => _textTheme.BodyLarge!;

    public override double Elevation => 6;

    public override Color EntryModeIconColor =>
        WithOpacity(_colors.OnSurface, _colors.Brightness == Brightness.Dark ? 1.0 : 0.6);

    public override TextStyle HelpTextStyle => _textTheme.LabelSmall!;

    public override Color HourMinuteColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Selected)
            ? WithOpacity(_colors.Primary, _colors.Brightness == Brightness.Dark ? 0.24 : 0.12)
            : WithOpacity(_colors.OnSurface, 0.12));

    public override ShapeBorder HourMinuteShape => DefaultShape;

    public override Size HourMinuteSize => new(96, 80);

    public override Size HourMinuteSize24Hour => new(114, 80);

    public override Size HourMinuteInputSize => new(96, 70);

    public override Size HourMinuteInputSize24Hour => new(114, 70);

    public override Color HourMinuteTextColor => WidgetStateColor.ResolveWith(
        states => states.Contains(WidgetState.Selected) ? _colors.Primary : _colors.OnSurface);

    public override TextStyle HourMinuteTextStyle => _textTheme.DisplayMedium!;

    private Color HourMinuteInputColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Selected)
            ? Colors.Transparent
            : WithOpacity(_colors.OnSurface, 0.12));

    public override InputDecorationThemeData InputDecorationTheme => new(
        contentPadding: EdgeInsetsGeometry.Zero,
        filled: true,
        fillColor: HourMinuteInputColor,
        focusColor: Colors.Transparent,
        enabledBorder: new OutlineInputBorder(borderSide: new BorderSide(Colors.Transparent)),
        errorBorder: new OutlineInputBorder(borderSide: new BorderSide(_colors.Error, 2)),
        focusedBorder: new OutlineInputBorder(borderSide: new BorderSide(_colors.Primary, 2)),
        focusedErrorBorder: new OutlineInputBorder(borderSide: new BorderSide(_colors.Error, 2)),
        hintStyle: HourMinuteTextStyle.CopyWith(color: WithOpacity(_colors.OnSurface, 0.36)),
        errorStyle: new TextStyle(FontSize: 0, Height: 1));

    public override EdgeInsetsGeometry Padding => EdgeInsetsGeometry.FromLTRB(8, 18, 8, 8);

    public override ShapeBorder Shape => DefaultShape;
}

// Dart parity source: material_ui/lib/src/time_picker.dart (_TimePickerDefaultsM3)
internal sealed class TimePickerDefaultsM3 : TimePickerDefaults
{
    private readonly ColorScheme _colors;
    private readonly TextTheme _textTheme;
    private readonly TimePickerEntryMode _entryMode;

    public TimePickerDefaultsM3(BuildContext context, TimePickerEntryMode entryMode = TimePickerEntryMode.Dial)
    {
        var theme = Theme.Of(context);
        _colors = theme.ColorScheme;
        _textTheme = theme.TextTheme;
        _entryMode = entryMode;
    }

    public override Color BackgroundColor => _colors.SurfaceContainerHigh;

    public override ButtonStyle CancelButtonStyle => TextButton.StyleFrom();

    public override ButtonStyle ConfirmButtonStyle => TextButton.StyleFrom();

    public override BorderSide DayPeriodBorderSide => new(_colors.Outline);

    public override Color DayPeriodColor => WidgetStateColor.ResolveWith(
        states => states.Contains(WidgetState.Selected) ? _colors.TertiaryContainer : Colors.Transparent);

    public override OutlinedBorder DayPeriodShape =>
        new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(8))
            .CopyWith(side: DayPeriodBorderSide);

    public override Size DayPeriodPortraitSize => new(52, 80);

    public override Size DayPeriodLandscapeSize => new(216, 38);

    // Input size is eight pixels smaller than the portrait size in the spec, but there's no token yet.
    public override Size DayPeriodInputSize =>
        new(DayPeriodPortraitSize.Width, DayPeriodPortraitSize.Height - 8);

    public override Color DayPeriodTextColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Selected)
            ? _colors.OnTertiaryContainer
            : _colors.OnSurfaceVariant);

    public override TextStyle DayPeriodTextStyle => _textTheme.TitleMedium!.CopyWith(color: DayPeriodTextColor);

    public override Color DialBackgroundColor => _colors.SurfaceContainerHighest;

    public override Color DialHandColor => _colors.Primary;

    public override Size DialSize => new(256, 256);

    public override double HandWidth => 2;

    public override double DotRadius => 24;

    public override double CenterRadius => 4;

    public override Color DialTextColor => WidgetStateColor.ResolveWith(
        states => states.Contains(WidgetState.Selected) ? _colors.OnPrimary : _colors.OnSurface);

    public override TextStyle DialTextStyle => _textTheme.BodyLarge!;

    public override double Elevation => 6;

    public override Color EntryModeIconColor => _colors.OnSurface;

    public override TextStyle HelpTextStyle => WidgetStateTextStyle.ResolveWith(
        _ => _textTheme.LabelMedium!.CopyWith(color: _colors.OnSurfaceVariant));

    public override Color HourMinuteColor => WidgetStateColor.ResolveWith(states =>
        {
            if (states.Contains(WidgetState.Selected))
            {
                var selectedOverlay = _colors.PrimaryContainer;
                if (states.Contains(WidgetState.Pressed))
                {
                    selectedOverlay = _colors.OnPrimaryContainer;
                }
                else if (states.Contains(WidgetState.Hovered))
                {
                    selectedOverlay = WithOpacity(_colors.OnPrimaryContainer, 0.08);
                }
                else if (states.Contains(WidgetState.Focused))
                {
                    selectedOverlay = WithOpacity(_colors.OnPrimaryContainer, 0.1);
                }

                return AlphaBlend(selectedOverlay, _colors.PrimaryContainer);
            }

            var overlay = _colors.SurfaceContainerHighest;
            if (states.Contains(WidgetState.Pressed))
            {
                overlay = _colors.OnSurface;
            }
            else if (states.Contains(WidgetState.Hovered))
            {
                overlay = WithOpacity(_colors.OnSurface, 0.08);
            }
            else if (states.Contains(WidgetState.Focused))
            {
                overlay = WithOpacity(_colors.OnSurface, 0.1);
            }

            return AlphaBlend(overlay, _colors.SurfaceContainerHighest);
        });

    public override ShapeBorder HourMinuteShape =>
        new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(8));

    public override Size HourMinuteSize => new(96, 80);

    public override Size HourMinuteSize24Hour => new(114, HourMinuteSize.Height);

    public override Size HourMinuteInputSize => new(HourMinuteSize.Width, HourMinuteSize.Height - 8);

    public override Size HourMinuteInputSize24Hour =>
        new(HourMinuteSize24Hour.Width, HourMinuteSize24Hour.Height - 8);

    public override Color HourMinuteTextColor => WidgetStateColor.ResolveWith(
        states => states.Contains(WidgetState.Selected) ? _colors.OnPrimaryContainer : _colors.OnSurface);

    public override TextStyle HourMinuteTextStyle => WidgetStateTextStyle.ResolveWith(states =>
        (_entryMode is TimePickerEntryMode.Dial or TimePickerEntryMode.DialOnly
            ? _textTheme.DisplayLarge!
            : _textTheme.DisplayMedium!).CopyWith(
                color: WidgetStateProperty<Color>.ResolveAs(HourMinuteTextColor, states)));

    // This is NOT correct, but there's no token for 'time-input.container.shape', so this reuses the
    // radius from the hour/minute selector shape, exactly as Dart does.
    public override InputDecorationThemeData InputDecorationTheme => new(
        contentPadding: EdgeInsetsGeometry.Zero,
        filled: true,
        fillColor: HourMinuteColor,
        focusColor: _colors.PrimaryContainer,
        enabledBorder: new OutlineInputBorder(
            borderRadius: Plumix.Rendering.BorderRadius.Circular(8),
            borderSide: new BorderSide(Colors.Transparent)),
        errorBorder: new OutlineInputBorder(
            borderRadius: Plumix.Rendering.BorderRadius.Circular(8),
            borderSide: new BorderSide(_colors.Error, 2)),
        focusedBorder: new OutlineInputBorder(
            borderRadius: Plumix.Rendering.BorderRadius.Circular(8),
            borderSide: new BorderSide(_colors.Primary, 2)),
        focusedErrorBorder: new OutlineInputBorder(
            borderRadius: Plumix.Rendering.BorderRadius.Circular(8),
            borderSide: new BorderSide(_colors.Error, 2)),
        hintStyle: HourMinuteTextStyle.CopyWith(color: WithOpacity(_colors.OnSurface, 0.36)),
        errorStyle: new TextStyle(FontSize: 0));

    public override EdgeInsetsGeometry Padding => EdgeInsetsGeometry.All(24);

    public override ShapeBorder Shape =>
        new RoundedRectangleBorder(borderRadius: Plumix.Rendering.BorderRadius.Circular(28));

    // TODO(port): update when Material tokens expose these; taken from the Material 3 time picker spec.
    public override IWidgetStateProperty<Color?>? TimeSelectorSeparatorColor =>
        WidgetStateProperty<Color?>.All(_colors.OnSurface);

    public override IWidgetStateProperty<TextStyle?>? TimeSelectorSeparatorTextStyle =>
        WidgetStateProperty<TextStyle?>.All(_textTheme.DisplayLarge);
}
