using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/theme.dart

/// <summary>Applies a visual styling theme to descendant Cupertino widgets.</summary>
public sealed class CupertinoTheme : StatelessWidget
{
    internal static readonly CupertinoThemeDefaults KDefaultTheme = new(
        brightness: null,
        primaryColor: CupertinoColors.SystemBlue,
        primaryContrastingColor: CupertinoColors.White,
        barBackgroundColor: CupertinoDynamicColor.WithBrightness(
            new Color(0xF0F9F9F9),
            new Color(0xF01D1D1D)),
        scaffoldBackgroundColor: CupertinoColors.SystemBackground,
        selectionHandleColor: CupertinoColors.SystemBlue,
        applyThemeToAll: false,
        textThemeDefaults: new CupertinoTextThemeDefaults(
            CupertinoColors.Label,
            CupertinoColors.InactiveGray));

    public CupertinoTheme(CupertinoThemeData data, Widget child, Key? key = null) : base(key)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        Child = child ?? throw new ArgumentNullException(nameof(child));
    }

    public CupertinoThemeData Data { get; }

    public Widget Child { get; }

    /// <summary>The nearest ancestor theme, with every dynamic color resolved against the context.</summary>
    public static CupertinoThemeData Of(BuildContext context)
    {
        InheritedCupertinoTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedCupertinoTheme>();
        return (inheritedTheme?.Theme.Data ?? new CupertinoThemeData()).ResolveFrom(context);
    }

    /// <summary>
    /// The brightness the nearest ancestor theme declares, falling back to the platform brightness.
    /// </summary>
    public static Brightness BrightnessOf(BuildContext context)
    {
        InheritedCupertinoTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedCupertinoTheme>();
        return inheritedTheme?.Theme.Data.Brightness ?? MediaQuery.PlatformBrightnessOf(context);
    }

    /// <summary>The null-tolerant form of <see cref="BrightnessOf"/>.</summary>
    public static Brightness? MaybeBrightnessOf(BuildContext context)
    {
        InheritedCupertinoTheme? inheritedTheme = context.DependOnInheritedWidgetOfExactType<InheritedCupertinoTheme>();
        return inheritedTheme?.Theme.Data.Brightness ?? MediaQuery.MaybePlatformBrightnessOf(context);
    }

    public override Widget Build(BuildContext context)
    {
        return new InheritedCupertinoTheme(
            theme: this,
            child: new IconTheme(
                data: new CupertinoIconThemeData(Color: Data.PrimaryColor),
                child: Child));
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        Data.DebugFillProperties(properties);
    }
}

/// <summary>Provides a <see cref="CupertinoTheme"/> to the widgets below it.</summary>
public sealed class InheritedCupertinoTheme : InheritedTheme
{
    public InheritedCupertinoTheme(CupertinoTheme theme, Widget child, Key? key = null) : base(child, key)
    {
        Theme = theme ?? throw new ArgumentNullException(nameof(theme));
    }

    public CupertinoTheme Theme { get; }

    public override Widget Wrap(BuildContext context, Widget child)
    {
        return new CupertinoTheme(Theme.Data, child);
    }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return !Equals(((InheritedCupertinoTheme)oldWidget).Theme.Data, Theme.Data);
    }
}

/// <summary>
/// Styling specifications for a <see cref="CupertinoTheme"/>. Unspecified members fall back to the
/// iOS defaults; use <see cref="NoDefault"/> to observe what was actually specified.
/// </summary>
public class CupertinoThemeData : NoDefaultCupertinoThemeData, IDiagnosticable
{
    private readonly CupertinoThemeDefaults _defaults;

    // Dart's `CupertinoThemeData.raw` is the same constructor with positional parameters, kept
    // separate only because Dart's default constructor is named-only; C# cannot declare both, so a
    // subclass reaches Dart's `raw` behavior by calling this one positionally.
    public CupertinoThemeData(
        Brightness? brightness = null,
        Color? primaryColor = null,
        Color? primaryContrastingColor = null,
        CupertinoTextThemeData? textTheme = null,
        Color? barBackgroundColor = null,
        Color? scaffoldBackgroundColor = null,
        Color? selectionHandleColor = null,
        bool? applyThemeToAll = null)
        : this(
            brightness,
            primaryColor,
            primaryContrastingColor,
            textTheme,
            barBackgroundColor,
            scaffoldBackgroundColor,
            selectionHandleColor,
            applyThemeToAll,
            CupertinoTheme.KDefaultTheme)
    {
    }

    private protected CupertinoThemeData(
        Brightness? brightness,
        Color? primaryColor,
        Color? primaryContrastingColor,
        CupertinoTextThemeData? textTheme,
        Color? barBackgroundColor,
        Color? scaffoldBackgroundColor,
        Color? selectionHandleColor,
        bool? applyThemeToAll,
        CupertinoThemeDefaults defaults)
        : base(
            brightness,
            primaryColor,
            primaryContrastingColor,
            textTheme,
            barBackgroundColor,
            scaffoldBackgroundColor,
            selectionHandleColor,
            applyThemeToAll)
    {
        _defaults = defaults;
    }

    public override Color PrimaryColor => base.PrimaryColor ?? _defaults.PrimaryColor;

    public override Color PrimaryContrastingColor =>
        base.PrimaryContrastingColor ?? _defaults.PrimaryContrastingColor;

    public override CupertinoTextThemeData TextTheme =>
        base.TextTheme ?? _defaults.TextThemeDefaults.CreateDefaults(PrimaryColor);

    public override Color BarBackgroundColor =>
        base.BarBackgroundColor ?? _defaults.BarBackgroundColor;

    public override Color ScaffoldBackgroundColor =>
        base.ScaffoldBackgroundColor ?? _defaults.ScaffoldBackgroundColor;

    public override Color SelectionHandleColor =>
        base.SelectionHandleColor ?? _defaults.SelectionHandleColor;

    // Dart overrides `applyThemeToAll` to a non-nullable `bool`; C# covariant returns do not cover
    // `bool?` -> `bool`, so the defaulted value hides the nullable one instead of overriding it.
    public new bool ApplyThemeToAll => base.ApplyThemeToAll ?? _defaults.ApplyThemeToAll;

    public override NoDefaultCupertinoThemeData NoDefault()
    {
        return new NoDefaultCupertinoThemeData(
            base.Brightness,
            base.PrimaryColor,
            base.PrimaryContrastingColor,
            base.TextTheme,
            base.BarBackgroundColor,
            base.ScaffoldBackgroundColor,
            base.SelectionHandleColor,
            base.ApplyThemeToAll);
    }

    public override CupertinoThemeData ResolveFrom(BuildContext context)
    {
        return new CupertinoThemeData(
            Brightness,
            CupertinoDynamicColor.MaybeResolve(base.PrimaryColor, context),
            CupertinoDynamicColor.MaybeResolve(base.PrimaryContrastingColor, context),
            base.TextTheme?.ResolveFrom(context),
            CupertinoDynamicColor.MaybeResolve(base.BarBackgroundColor, context),
            CupertinoDynamicColor.MaybeResolve(base.ScaffoldBackgroundColor, context),
            CupertinoDynamicColor.MaybeResolve(base.SelectionHandleColor, context),
            ApplyThemeToAll,
            _defaults.ResolveFrom(context, resolveTextTheme: base.TextTheme is null));
    }

    public override CupertinoThemeData CopyWith(
        Brightness? brightness = null,
        Color? primaryColor = null,
        Color? primaryContrastingColor = null,
        CupertinoTextThemeData? textTheme = null,
        Color? barBackgroundColor = null,
        Color? scaffoldBackgroundColor = null,
        Color? selectionHandleColor = null,
        bool? applyThemeToAll = null)
    {
        return new CupertinoThemeData(
            brightness ?? base.Brightness,
            primaryColor ?? base.PrimaryColor,
            primaryContrastingColor ?? base.PrimaryContrastingColor,
            textTheme ?? base.TextTheme,
            barBackgroundColor ?? base.BarBackgroundColor,
            scaffoldBackgroundColor ?? base.ScaffoldBackgroundColor,
            selectionHandleColor ?? base.SelectionHandleColor,
            applyThemeToAll ?? base.ApplyThemeToAll,
            _defaults);
    }

    public virtual void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        var defaultData = new CupertinoThemeData();
        properties.Add(new EnumProperty<Brightness>(
            "brightness", Brightness, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(CupertinoColors.CreateCupertinoColorProperty(
            "primaryColor", PrimaryColor, defaultValue: defaultData.PrimaryColor));
        properties.Add(CupertinoColors.CreateCupertinoColorProperty(
            "primaryContrastingColor", PrimaryContrastingColor, defaultValue: defaultData.PrimaryContrastingColor));
        properties.Add(CupertinoColors.CreateCupertinoColorProperty(
            "barBackgroundColor", BarBackgroundColor, defaultValue: defaultData.BarBackgroundColor));
        properties.Add(CupertinoColors.CreateCupertinoColorProperty(
            "scaffoldBackgroundColor", ScaffoldBackgroundColor, defaultValue: defaultData.ScaffoldBackgroundColor));
        properties.Add(CupertinoColors.CreateCupertinoColorProperty(
            "selectionHandleColor", SelectionHandleColor, defaultValue: defaultData.SelectionHandleColor));
        properties.Add(new DiagnosticsProperty<bool>(
            "applyThemeToAll", ApplyThemeToAll, defaultValue: defaultData.ApplyThemeToAll));
        TextTheme.DebugFillProperties(properties);
    }

    public override string ToString() => ToString(DiagnosticLevel.Info);

    /// <summary>Dart's <c>toString({DiagnosticLevel minLevel})</c>.</summary>
    public virtual string ToString(DiagnosticLevel minLevel)
    {
        IDiagnosticable diagnosticable = this;
        return Constants.KDebugMode
            ? diagnosticable.ToDiagnosticsNode(style: DiagnosticsTreeStyle.SingleLine).ToString(null, minLevel)
            : diagnosticable.ToStringShort();
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        var other = (CupertinoThemeData)obj;
        return other.Brightness == Brightness
               && other.PrimaryColor == PrimaryColor
               && other.PrimaryContrastingColor == PrimaryContrastingColor
               && Equals(other.TextTheme, TextTheme)
               && other.BarBackgroundColor == BarBackgroundColor
               && other.ScaffoldBackgroundColor == ScaffoldBackgroundColor
               && other.SelectionHandleColor == SelectionHandleColor
               && other.ApplyThemeToAll == ApplyThemeToAll;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Brightness);
        hash.Add(PrimaryColor);
        hash.Add(PrimaryContrastingColor);
        hash.Add(TextTheme);
        hash.Add(BarBackgroundColor);
        hash.Add(ScaffoldBackgroundColor);
        hash.Add(SelectionHandleColor);
        hash.Add(ApplyThemeToAll);
        return hash.ToHashCode();
    }
}

/// <summary>
/// A <see cref="CupertinoThemeData"/> that reports what was actually specified — every member is
/// null unless a value was given. Used by widgets that need to distinguish "unset" from "default".
/// </summary>
public class NoDefaultCupertinoThemeData
{
    private readonly Brightness? _brightness;
    private readonly Color? _primaryColor;
    private readonly Color? _primaryContrastingColor;
    private readonly CupertinoTextThemeData? _textTheme;
    private readonly Color? _barBackgroundColor;
    private readonly Color? _scaffoldBackgroundColor;
    private readonly Color? _selectionHandleColor;
    private readonly bool? _applyThemeToAll;

    public NoDefaultCupertinoThemeData(
        Brightness? brightness = null,
        Color? primaryColor = null,
        Color? primaryContrastingColor = null,
        CupertinoTextThemeData? textTheme = null,
        Color? barBackgroundColor = null,
        Color? scaffoldBackgroundColor = null,
        Color? selectionHandleColor = null,
        bool? applyThemeToAll = null)
    {
        _brightness = brightness;
        _primaryColor = primaryColor;
        _primaryContrastingColor = primaryContrastingColor;
        _textTheme = textTheme;
        _barBackgroundColor = barBackgroundColor;
        _scaffoldBackgroundColor = scaffoldBackgroundColor;
        _selectionHandleColor = selectionHandleColor;
        _applyThemeToAll = applyThemeToAll;
    }

    /// <summary>The brightness descendants should assume, or null to defer to the platform.</summary>
    public virtual Brightness? Brightness => _brightness;

    public virtual Color? PrimaryColor => _primaryColor;

    public virtual Color? PrimaryContrastingColor => _primaryContrastingColor;

    public virtual CupertinoTextThemeData? TextTheme => _textTheme;

    public virtual Color? BarBackgroundColor => _barBackgroundColor;

    public virtual Color? ScaffoldBackgroundColor => _scaffoldBackgroundColor;

    public virtual Color? SelectionHandleColor => _selectionHandleColor;

    /// <summary>Whether Cupertino theming also applies to Material descendants.</summary>
    public virtual bool? ApplyThemeToAll => _applyThemeToAll;

    public virtual NoDefaultCupertinoThemeData NoDefault() => this;

    public virtual NoDefaultCupertinoThemeData ResolveFrom(BuildContext context)
    {
        return new NoDefaultCupertinoThemeData(
            _brightness,
            CupertinoDynamicColor.MaybeResolve(_primaryColor, context),
            CupertinoDynamicColor.MaybeResolve(_primaryContrastingColor, context),
            _textTheme?.ResolveFrom(context),
            CupertinoDynamicColor.MaybeResolve(_barBackgroundColor, context),
            CupertinoDynamicColor.MaybeResolve(_scaffoldBackgroundColor, context),
            CupertinoDynamicColor.MaybeResolve(_selectionHandleColor, context),
            _applyThemeToAll);
    }

    public virtual NoDefaultCupertinoThemeData CopyWith(
        Brightness? brightness = null,
        Color? primaryColor = null,
        Color? primaryContrastingColor = null,
        CupertinoTextThemeData? textTheme = null,
        Color? barBackgroundColor = null,
        Color? scaffoldBackgroundColor = null,
        Color? selectionHandleColor = null,
        bool? applyThemeToAll = null)
    {
        return new NoDefaultCupertinoThemeData(
            brightness ?? _brightness,
            primaryColor ?? _primaryColor,
            primaryContrastingColor ?? _primaryContrastingColor,
            textTheme ?? _textTheme,
            barBackgroundColor ?? _barBackgroundColor,
            scaffoldBackgroundColor ?? _scaffoldBackgroundColor,
            selectionHandleColor ?? _selectionHandleColor,
            applyThemeToAll ?? _applyThemeToAll);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        var other = (NoDefaultCupertinoThemeData)obj;
        return other._brightness == _brightness
               && other._primaryColor == _primaryColor
               && other._primaryContrastingColor == _primaryContrastingColor
               && Equals(other._textTheme, _textTheme)
               && other._barBackgroundColor == _barBackgroundColor
               && other._scaffoldBackgroundColor == _scaffoldBackgroundColor
               && other._selectionHandleColor == _selectionHandleColor
               && other._applyThemeToAll == _applyThemeToAll;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(_brightness);
        hash.Add(_primaryColor);
        hash.Add(_primaryContrastingColor);
        hash.Add(_textTheme);
        hash.Add(_barBackgroundColor);
        hash.Add(_scaffoldBackgroundColor);
        hash.Add(_selectionHandleColor);
        hash.Add(_applyThemeToAll);
        return hash.ToHashCode();
    }
}

/// <summary>Dart's private `_CupertinoThemeDefaults`: the iOS fallbacks a theme falls back to.</summary>
internal sealed class CupertinoThemeDefaults
{
    internal CupertinoThemeDefaults(
        Brightness? brightness,
        Color primaryColor,
        Color primaryContrastingColor,
        Color barBackgroundColor,
        Color scaffoldBackgroundColor,
        Color selectionHandleColor,
        bool applyThemeToAll,
        CupertinoTextThemeDefaults textThemeDefaults)
    {
        Brightness = brightness;
        PrimaryColor = primaryColor;
        PrimaryContrastingColor = primaryContrastingColor;
        BarBackgroundColor = barBackgroundColor;
        ScaffoldBackgroundColor = scaffoldBackgroundColor;
        SelectionHandleColor = selectionHandleColor;
        ApplyThemeToAll = applyThemeToAll;
        TextThemeDefaults = textThemeDefaults;
    }

    internal Brightness? Brightness { get; }

    internal Color PrimaryColor { get; }

    internal Color PrimaryContrastingColor { get; }

    internal Color BarBackgroundColor { get; }

    internal Color ScaffoldBackgroundColor { get; }

    internal Color SelectionHandleColor { get; }

    internal bool ApplyThemeToAll { get; }

    internal CupertinoTextThemeDefaults TextThemeDefaults { get; }

    internal CupertinoThemeDefaults ResolveFrom(BuildContext context, bool resolveTextTheme)
    {
        return new CupertinoThemeDefaults(
            Brightness,
            CupertinoDynamicColor.Resolve(PrimaryColor, context),
            CupertinoDynamicColor.Resolve(PrimaryContrastingColor, context),
            CupertinoDynamicColor.Resolve(BarBackgroundColor, context),
            CupertinoDynamicColor.Resolve(ScaffoldBackgroundColor, context),
            CupertinoDynamicColor.Resolve(SelectionHandleColor, context),
            ApplyThemeToAll,
            resolveTextTheme ? TextThemeDefaults.ResolveFrom(context) : TextThemeDefaults);
    }
}

/// <summary>Dart's private `_CupertinoTextThemeDefaults`.</summary>
internal sealed class CupertinoTextThemeDefaults
{
    internal CupertinoTextThemeDefaults(Color labelColor, Color inactiveGray)
    {
        LabelColor = labelColor;
        InactiveGray = inactiveGray;
    }

    internal Color LabelColor { get; }

    internal Color InactiveGray { get; }

    internal CupertinoTextThemeDefaults ResolveFrom(BuildContext context)
    {
        return new CupertinoTextThemeDefaults(
            CupertinoDynamicColor.Resolve(LabelColor, context),
            CupertinoDynamicColor.Resolve(InactiveGray, context));
    }

    internal CupertinoTextThemeData CreateDefaults(Color primaryColor)
    {
        return new DefaultCupertinoTextThemeData(LabelColor, InactiveGray, primaryColor);
    }
}

/// <summary>Dart's private `_DefaultCupertinoTextThemeData`.</summary>
internal sealed class DefaultCupertinoTextThemeData : CupertinoTextThemeData
{
    private readonly Color _labelColor;
    private readonly Color _inactiveGray;

    internal DefaultCupertinoTextThemeData(
        Color labelColor,
        Color inactiveGray,
        Color primaryColor) : base(primaryColor: primaryColor)
    {
        _labelColor = labelColor;
        _inactiveGray = inactiveGray;
    }

    public override TextStyle TextStyle => base.TextStyle.CopyWith(color: _labelColor);

    public override TextStyle TabLabelTextStyle => base.TabLabelTextStyle.CopyWith(color: _inactiveGray);

    public override TextStyle NavTitleTextStyle => base.NavTitleTextStyle.CopyWith(color: _labelColor);

    public override TextStyle NavLargeTitleTextStyle =>
        base.NavLargeTitleTextStyle.CopyWith(color: _labelColor);

    public override TextStyle PickerTextStyle => base.PickerTextStyle.CopyWith(color: _labelColor);

    public override TextStyle DateTimePickerTextStyle =>
        base.DateTimePickerTextStyle.CopyWith(color: _labelColor);
}
