using System.Globalization;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/input_decorator.dart

public enum FloatingLabelBehavior { Never, Auto, Always }

// Dart parity source: material_ui/lib/src/input_decorator.dart (FloatingLabelAlignment).
/// <summary>
/// Defines <b>where</b> the floating label should be displayed within an <see cref="InputDecorator"/>.
/// </summary>
/// <remarks>
/// See <see cref="FloatingLabelBehavior"/>, which defines <b>when</b> the label should float.
/// </remarks>
public sealed class FloatingLabelAlignment : IEquatable<FloatingLabelAlignment>
{
    /// <summary>
    /// Align the floating label on the leading edge of the <see cref="InputDecorator"/>: on the left for
    /// <see cref="TextDirection.Ltr"/>, on the right for <see cref="TextDirection.Rtl"/>.
    /// </summary>
    public static readonly FloatingLabelAlignment Start = new(-1.0);

    /// <summary>Aligns the floating label to the center of an <see cref="InputDecorator"/>.</summary>
    public static readonly FloatingLabelAlignment Center = new(0.0);

    private FloatingLabelAlignment(double x)
    {
        DebugAssertions.Assert(x is >= -1.0 and <= 1.0);
        X = x;
    }

    // -1 denotes start, 0 denotes center, and 1 denotes end.
    internal double X { get; }

    public bool Equals(FloatingLabelAlignment? other) => other is not null && X.Equals(other.X);

    public override bool Equals(object? obj) => Equals(obj as FloatingLabelAlignment);

    public override int GetHashCode() => X.GetHashCode();

    public static bool operator ==(FloatingLabelAlignment? left, FloatingLabelAlignment? right) =>
        Equals(left, right);

    public static bool operator !=(FloatingLabelAlignment? left, FloatingLabelAlignment? right) =>
        !Equals(left, right);

    public override string ToString() => X switch
    {
        -1.0 => "FloatingLabelAlignment.start",
        0.0 => "FloatingLabelAlignment.center",
        _ => $"FloatingLabelAlignment(x: {Diagnostics.ToStringAsFixed(X, 1)})",
    };
}


public sealed partial record InputDecoration
{
    internal const double FinalLabelScale = 0.75;
    internal const double InputExtraPadding = 4.0;
    internal static readonly TimeSpan TransitionDuration = TimeSpan.FromMilliseconds(167);
    internal static readonly TimeSpan HintFadeTransitionDuration = TimeSpan.FromMilliseconds(20);

    public InputDecoration(
        Widget? icon = null,
        Color? iconColor = null,
        Widget? label = null,
        string? labelText = null,
        TextStyle? labelStyle = null,
        TextStyle? floatingLabelStyle = null,
        Widget? helper = null,
        string? helperText = null,
        TextStyle? helperStyle = null,
        int? helperMaxLines = null,
        string? hintText = null,
        Widget? hint = null,
        TextStyle? hintStyle = null,
        TextDirection? hintTextDirection = null,
        int? hintMaxLines = null,
        TimeSpan? hintFadeDuration = null,
        bool maintainHintSize = true,
        bool maintainLabelSize = false,
        Widget? error = null,
        string? errorText = null,
        TextStyle? errorStyle = null,
        int? errorMaxLines = null,
        FloatingLabelBehavior? floatingLabelBehavior = null,
        FloatingLabelAlignment? floatingLabelAlignment = null,
        bool? isCollapsed = null,
        bool? isDense = null,
        EdgeInsetsGeometry? contentPadding = null,
        Widget? prefixIcon = null,
        BoxConstraints? prefixIconConstraints = null,
        Widget? prefix = null,
        string? prefixText = null,
        TextStyle? prefixStyle = null,
        Color? prefixIconColor = null,
        Widget? suffixIcon = null,
        Widget? suffix = null,
        string? suffixText = null,
        TextStyle? suffixStyle = null,
        Color? suffixIconColor = null,
        BoxConstraints? suffixIconConstraints = null,
        Widget? counter = null,
        string? counterText = null,
        TextStyle? counterStyle = null,
        bool? filled = null,
        Color? fillColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        InputBorder? errorBorder = null,
        InputBorder? focusedBorder = null,
        InputBorder? focusedErrorBorder = null,
        InputBorder? disabledBorder = null,
        InputBorder? enabledBorder = null,
        InputBorder? border = null,
        bool enabled = true,
        string? semanticCounterText = null,
        bool? alignLabelWithHint = null,
        BoxConstraints? constraints = null,
        VisualDensity? visualDensity = null,
        bool maintainHintHeight = true,
        TextDirection? labelTextDirection = null,
        EdgeInsetsGeometry? supportingTextPadding = null)
    {
        DebugAssertions.Assert(
            label is null || labelText is null,
            "Declaring both label and labelText is not supported.");

        DebugAssertions.Assert(
            hint is null || hintText is null,
            "Declaring both hint and hintText is not supported.");

        DebugAssertions.Assert(
            helper is null || helperText is null,
            "Declaring both helper and helperText is not supported.");

        DebugAssertions.Assert(
            prefix is null || prefixText is null,
            "Declaring both prefix and prefixText is not supported.");

        DebugAssertions.Assert(
            suffix is null || suffixText is null,
            "Declaring both suffix and suffixText is not supported.");

        DebugAssertions.Assert(
            error is null || errorText is null,
            "Declaring both error and errorText is not supported.");

        Icon = icon;
        IconColor = iconColor;
        Label = label;
        LabelText = labelText;
        LabelStyle = labelStyle;
        FloatingLabelStyle = floatingLabelStyle;
        LabelTextDirection = labelTextDirection;
        Helper = helper;
        HelperText = helperText;
        HelperStyle = helperStyle;
        HelperMaxLines = helperMaxLines;
        HintText = hintText;
        Hint = hint;
        HintStyle = hintStyle;
        HintTextDirection = hintTextDirection;
        HintMaxLines = hintMaxLines;
        HintFadeDuration = hintFadeDuration;
        MaintainHintSize = maintainHintSize;
        _maintainHintHeight = maintainHintHeight;
        MaintainLabelSize = maintainLabelSize;
        Error = error;
        ErrorText = errorText;
        ErrorStyle = errorStyle;
        ErrorMaxLines = errorMaxLines;
        FloatingLabelBehavior = floatingLabelBehavior;
        FloatingLabelAlignment = floatingLabelAlignment;
        IsCollapsed = isCollapsed;
        IsDense = isDense;
        ContentPadding = contentPadding;
        PrefixIcon = prefixIcon;
        PrefixIconConstraints = prefixIconConstraints;
        Prefix = prefix;
        PrefixText = prefixText;
        PrefixStyle = prefixStyle;
        PrefixIconColor = prefixIconColor;
        SuffixIcon = suffixIcon;
        Suffix = suffix;
        SuffixText = suffixText;
        SuffixStyle = suffixStyle;
        SuffixIconColor = suffixIconColor;
        SuffixIconConstraints = suffixIconConstraints;
        Counter = counter;
        CounterText = counterText;
        CounterStyle = counterStyle;
        Filled = filled;
        FillColor = fillColor;
        FocusColor = focusColor;
        HoverColor = hoverColor;
        ErrorBorder = errorBorder;
        FocusedBorder = focusedBorder;
        FocusedErrorBorder = focusedErrorBorder;
        DisabledBorder = disabledBorder;
        EnabledBorder = enabledBorder;
        Border = border;
        Enabled = enabled;
        SemanticCounterText = semanticCounterText;
        AlignLabelWithHint = alignLabelWithHint;
        Constraints = constraints;
        VisualDensity = visualDensity;
        SupportingTextPadding = supportingTextPadding;
    }

    public Widget? Icon { get; init; }
    public Color? IconColor { get; init; }
    public Widget? Label { get; init; }
    public string? LabelText { get; init; }
    public TextStyle? LabelStyle { get; init; }
    public TextStyle? FloatingLabelStyle { get; init; }

    /// <summary>The direction to use for the <see cref="LabelText"/>.</summary>
    /// <remarks>
    /// If null, defaults to a value derived from <see cref="Directionality"/> for the input field and the
    /// current context.
    /// <para>
    /// This is ignored if <see cref="Label"/> is provided instead of <see cref="LabelText"/>. If you need
    /// to set the direction for a custom <see cref="Label"/> widget, wrap that widget in a
    /// <see cref="Directionality"/> widget or use a <see cref="Text"/> widget with its own text direction.
    /// </para>
    /// </remarks>
    public TextDirection? LabelTextDirection { get; init; }

    public Widget? Helper { get; init; }
    public string? HelperText { get; init; }
    public TextStyle? HelperStyle { get; init; }
    public int? HelperMaxLines { get; init; }
    public string? HintText { get; init; }
    public Widget? Hint { get; init; }
    public TextStyle? HintStyle { get; init; }
    public TextDirection? HintTextDirection { get; init; }
    public int? HintMaxLines { get; init; }
    public TimeSpan? HintFadeDuration { get; init; }
    public bool MaintainHintSize { get; init; }
    private readonly bool _maintainHintHeight = true;

    [Obsolete("Use MaintainHintSize instead. Deprecated in Flutter after v3.28.0-2.0.pre.")]
    public bool MaintainHintHeight
    {
        get => _maintainHintHeight;
        init => _maintainHintHeight = value;
    }

    public bool MaintainLabelSize { get; init; }
    public Widget? Error { get; init; }
    public string? ErrorText { get; init; }
    public TextStyle? ErrorStyle { get; init; }
    public int? ErrorMaxLines { get; init; }
    public FloatingLabelBehavior? FloatingLabelBehavior { get; init; }
    public FloatingLabelAlignment? FloatingLabelAlignment { get; init; }
    public bool? IsCollapsed { get; init; }
    public bool? IsDense { get; init; }
    public EdgeInsetsGeometry? ContentPadding { get; init; }
    public Widget? PrefixIcon { get; init; }
    public BoxConstraints? PrefixIconConstraints { get; init; }
    public Widget? Prefix { get; init; }
    public string? PrefixText { get; init; }
    public TextStyle? PrefixStyle { get; init; }
    public Color? PrefixIconColor { get; init; }
    public Widget? SuffixIcon { get; init; }
    public Widget? Suffix { get; init; }
    public string? SuffixText { get; init; }
    public TextStyle? SuffixStyle { get; init; }
    public Color? SuffixIconColor { get; init; }
    public BoxConstraints? SuffixIconConstraints { get; init; }
    public Widget? Counter { get; init; }
    public string? CounterText { get; init; }
    public TextStyle? CounterStyle { get; init; }
    public bool? Filled { get; init; }
    public Color? FillColor { get; init; }
    public Color? FocusColor { get; init; }
    public Color? HoverColor { get; init; }
    public InputBorder? ErrorBorder { get; init; }
    public InputBorder? FocusedBorder { get; init; }
    public InputBorder? FocusedErrorBorder { get; init; }
    public InputBorder? DisabledBorder { get; init; }
    public InputBorder? EnabledBorder { get; init; }
    public InputBorder? Border { get; init; }
    public bool Enabled { get; init; }
    public string? SemanticCounterText { get; init; }
    public bool? AlignLabelWithHint { get; init; }
    public BoxConstraints? Constraints { get; init; }
    public VisualDensity? VisualDensity { get; init; }

    /// <summary>
    /// The padding around the supporting text row, which contains the helper text, the error text, and
    /// the counter.
    /// </summary>
    /// <remarks>
    /// The start and end values set the horizontal position of the row, the same way
    /// <see cref="InputDecoration.ContentPadding"/> does for the input. The top value is the gap between
    /// the bottom of the decoration's container and the row, and the bottom value is the space below the
    /// row.
    /// <para>
    /// If null, start and end default to those of <see cref="InputDecoration.ContentPadding"/>, top to 4.0
    /// for Material 3 and 8.0 for Material 2, and bottom to 0.0.
    /// </para>
    /// <para>
    /// If non-null, every side of this value is used as is, including sides that are zero. For example,
    /// a value with only a start of 24.0 sets the top gap to zero, so the supporting text sits directly
    /// against the container. To change the horizontal padding while keeping the default Material 3 gap,
    /// set the top value to 4.0 explicitly.
    /// </para>
    /// <para>
    /// If both this and <see cref="InputDecorationThemeData.SupportingTextPadding"/> are non-null, this
    /// value replaces the theme value entirely. The two are not merged side by side.
    /// </para>
    /// </remarks>
    public EdgeInsetsGeometry? SupportingTextPadding { get; init; }

    public static InputDecoration Collapsed(
        string? hintText = null,
        TextStyle? hintStyle = null,
        Widget? hint = null,
        TextDirection? hintTextDirection = null,
        int? hintMaxLines = null,
        TimeSpan? hintFadeDuration = null,
        bool maintainHintSize = true,
        bool? filled = false,
        Color? fillColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        bool enabled = true,
        BoxConstraints? constraints = null,
        FloatingLabelBehavior? floatingLabelBehavior = null,
        FloatingLabelAlignment? floatingLabelAlignment = null,
        bool maintainHintHeight = true,
        bool maintainLabelSize = false) => Collapsed(
        hintText,
        InputBorder.None,
        hintStyle,
        hint,
        hintTextDirection,
        hintMaxLines,
        hintFadeDuration,
        maintainHintSize,
        filled,
        fillColor,
        focusColor,
        hoverColor,
        enabled,
        constraints,
        floatingLabelBehavior,
        floatingLabelAlignment,
        maintainHintHeight,
        maintainLabelSize);

    /// <summary>Collapsed decoration with an explicit border, including a null border.</summary>
    /// <remarks>The floating-label arguments and maintainHintHeight are deprecated in Flutter.</remarks>
    public static InputDecoration Collapsed(
        string? hintText,
        InputBorder? border,
        TextStyle? hintStyle = null,
        Widget? hint = null,
        TextDirection? hintTextDirection = null,
        int? hintMaxLines = null,
        TimeSpan? hintFadeDuration = null,
        bool maintainHintSize = true,
        bool? filled = false,
        Color? fillColor = null,
        Color? focusColor = null,
        Color? hoverColor = null,
        bool enabled = true,
        BoxConstraints? constraints = null,
        FloatingLabelBehavior? floatingLabelBehavior = null,
        FloatingLabelAlignment? floatingLabelAlignment = null,
        bool maintainHintHeight = true,
        bool maintainLabelSize = false) => new InputDecoration(
        hintStyle: hintStyle,
        hintTextDirection: hintTextDirection,
        hintMaxLines: hintMaxLines,
        hintFadeDuration: hintFadeDuration,
        maintainHintSize: maintainHintSize,
        maintainHintHeight: maintainHintHeight,
        maintainLabelSize: maintainLabelSize,
        floatingLabelBehavior: floatingLabelBehavior,
        floatingLabelAlignment: floatingLabelAlignment,
        isCollapsed: true,
        isDense: false,
        contentPadding: EdgeInsetsGeometry.Zero,
        filled: filled,
        fillColor: fillColor,
        focusColor: focusColor,
        hoverColor: hoverColor,
        border: border,
        enabled: enabled,
        alignLabelWithHint: false,
        constraints: constraints) with { HintText = hintText, Hint = hint };

    /// Applies the ambient theme to every field Flutter's `applyDefaults` defaults, leaving the widget
    /// slots (icon/label/helper/error/prefix/suffix/counter content, `enabled`, `semanticCounterText`)
    /// untouched. The theme's six non-nullable fields make `IsDense`, `IsCollapsed`, `Filled`,
    /// `AlignLabelWithHint`, `FloatingLabelBehavior` and `FloatingLabelAlignment` non-null afterwards.
    public InputDecoration ApplyDefaults(InputDecorationTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        return ApplyDefaults(theme.Data);
    }

    public InputDecoration ApplyDefaults(InputDecorationThemeData theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        return CopyWith(
            labelStyle: LabelStyle ?? theme.LabelStyle,
            floatingLabelStyle: FloatingLabelStyle ?? theme.FloatingLabelStyle,
            helperStyle: HelperStyle ?? theme.HelperStyle,
            helperMaxLines: HelperMaxLines ?? theme.HelperMaxLines,
            hintStyle: HintStyle ?? theme.HintStyle,
            hintFadeDuration: HintFadeDuration ?? theme.HintFadeDuration,
            hintMaxLines: HintMaxLines ?? theme.HintMaxLines,
            errorStyle: ErrorStyle ?? theme.ErrorStyle,
            errorMaxLines: ErrorMaxLines ?? theme.ErrorMaxLines,
            floatingLabelBehavior: FloatingLabelBehavior ?? theme.FloatingLabelBehavior,
            floatingLabelAlignment: FloatingLabelAlignment ?? theme.FloatingLabelAlignment,
            isDense: IsDense ?? theme.IsDense,
            contentPadding: ContentPadding ?? theme.ContentPadding,
            isCollapsed: IsCollapsed ?? theme.IsCollapsed,
            iconColor: IconColor ?? theme.IconColor,
            prefixStyle: PrefixStyle ?? theme.PrefixStyle,
            prefixIconColor: PrefixIconColor ?? theme.PrefixIconColor,
            prefixIconConstraints: PrefixIconConstraints ?? theme.PrefixIconConstraints,
            suffixStyle: SuffixStyle ?? theme.SuffixStyle,
            suffixIconColor: SuffixIconColor ?? theme.SuffixIconColor,
            suffixIconConstraints: SuffixIconConstraints ?? theme.SuffixIconConstraints,
            counterStyle: CounterStyle ?? theme.CounterStyle,
            filled: Filled ?? theme.Filled,
            fillColor: FillColor ?? theme.FillColor,
            focusColor: FocusColor ?? theme.FocusColor,
            hoverColor: HoverColor ?? theme.HoverColor,
            errorBorder: ErrorBorder ?? theme.ErrorBorder,
            focusedBorder: FocusedBorder ?? theme.FocusedBorder,
            focusedErrorBorder: FocusedErrorBorder ?? theme.FocusedErrorBorder,
            disabledBorder: DisabledBorder ?? theme.DisabledBorder,
            enabledBorder: EnabledBorder ?? theme.EnabledBorder,
            border: Border ?? theme.Border,
            alignLabelWithHint: AlignLabelWithHint ?? theme.AlignLabelWithHint,
            constraints: Constraints ?? theme.Constraints,
            visualDensity: VisualDensity ?? theme.VisualDensity,
            supportingTextPadding: SupportingTextPadding ?? theme.SupportingTextPadding);
    }

    internal InputDecoration WithFormError(string? errorText, Widget? error = null, bool clearHintText = false) =>
        this with
        {
            HintText = clearHintText && HintText is not null ? string.Empty : HintText,
            Error = error,
            ErrorText = error is null ? errorText : null,
        };

    internal InputDecoration WithSuffixIcon(Widget? suffixIcon) => this with { SuffixIcon = suffixIcon };

    internal InputDecoration WithLabels(Widget? label, string? hintText, string? helperText) => this with
    {
        Label = label ?? Label,
        HintText = hintText ?? HintText,
        HelperText = helperText ?? HelperText,
    };

}

public class InputDecorator : StatefulWidget
{
    public InputDecorator(
        InputDecoration decoration,
        TextStyle? baseStyle = null,
        TextAlign? textAlign = null,
        TextAlignVertical? textAlignVertical = null,
        bool isFocused = false,
        bool isHovering = false,
        bool expands = false,
        bool isEmpty = false,
        Widget? child = null,
        Key? key = null) : base(key)
    {
        Decoration = decoration ?? throw new ArgumentNullException(nameof(decoration));
        BaseStyle = baseStyle;
        TextAlign = textAlign;
        TextAlignVertical = textAlignVertical;
        IsFocused = isFocused;
        IsHovering = isHovering;
        Expands = expands;
        IsEmpty = isEmpty;
        Child = child;
    }

    public InputDecoration Decoration { get; }
    public TextStyle? BaseStyle { get; }
    public TextAlign? TextAlign { get; }
    public TextAlignVertical? TextAlignVertical { get; }
    public bool IsFocused { get; }
    public bool IsHovering { get; }
    public bool Expands { get; }
    public bool IsEmpty { get; }
    public Widget? Child { get; }

    public static RenderBox? ContainerOf(BuildContext context) =>
        context.FindAncestorRenderObjectOfType<RenderDecoration>()?.ContainerBox;

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new DiagnosticsProperty<InputDecoration>("decoration", Decoration));
        properties.Add(new DiagnosticsProperty<TextStyle?>(
            "baseStyle", BaseStyle, defaultValue: DiagnosticsDefaults.NullValue));
        properties.Add(new DiagnosticsProperty<bool>("isFocused", IsFocused));
        properties.Add(new DiagnosticsProperty<bool>("expands", Expands, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool>("isEmpty", IsEmpty));
    }

    internal bool LabelShouldWithdraw => !IsEmpty || (IsFocused && Decoration.Enabled);

    internal static readonly SemanticsTag PrefixSemanticsTag = new("_InputDecoratorState.prefix");
    internal static readonly SemanticsTag PrefixIconSemanticsTag = new("_InputDecoratorState.prefixIcon");
    internal static readonly SemanticsTag SuffixSemanticsTag = new("_InputDecoratorState.suffix");
    internal static readonly SemanticsTag SuffixIconSemanticsTag = new("_InputDecoratorState.suffixIcon");

    /// The affix tags in the order the render object groups them into sibling semantics nodes.
    internal static readonly SemanticsTag[] AffixSemanticsTags =
    [
        PrefixSemanticsTag,
        PrefixIconSemanticsTag,
        SuffixSemanticsTag,
        SuffixIconSemanticsTag,
    ];

    public override State CreateState() => new InputDecoratorState();

    private sealed class InputDecoratorState : State<InputDecorator>
    {
        private AnimationController _floatingLabelController = null!;
        private CurvedAnimation _floatingLabelAnimation = null!;
        private CurvedAnimation? _curvedAnimation;
        private AnimationController _shakingLabelController = null!;
        private readonly InputBorderGap _borderGap = new();
        private InputDecoration? _effectiveDecoration;

        // Provide a unique name to avoid mixing up sort order with sibling input decorators.
        private OrdinalSortKey _prefixSemanticsSortOrder = null!;
        private OrdinalSortKey _inputSemanticsSortOrder = null!;
        private OrdinalSortKey _suffixSemanticsSortOrder = null!;

        private InputDecorator Current => (InputDecorator)StateWidget;

        public override void InitState()
        {
            bool labelIsInitiallyFloating =
                Current.Decoration.FloatingLabelBehavior != Plumix.Material.FloatingLabelBehavior.Never
                && Current.LabelShouldWithdraw;
            _floatingLabelController = new AnimationController(
                duration: InputDecoration.TransitionDuration,
                vsync: this);
            _floatingLabelController.SetValue(labelIsInitiallyFloating ? 1.0 : 0.0);
            _floatingLabelController.AddListener(HandleChange);
            _floatingLabelAnimation = new CurvedAnimation(
                _floatingLabelController,
                Curves.FastOutSlowIn,
                new FlippedCurve(Curves.FastOutSlowIn));
            _shakingLabelController = new AnimationController(
                duration: InputDecoration.TransitionDuration,
                vsync: this);

            string group = GetHashCode().ToString(CultureInfo.InvariantCulture);
            _prefixSemanticsSortOrder = new OrdinalSortKey(0, group);
            _inputSemanticsSortOrder = new OrdinalSortKey(1, group);
            _suffixSemanticsSortOrder = new OrdinalSortKey(2, group);
        }

        public override void DidChangeDependencies()
        {
            _effectiveDecoration = null;
            bool labelIsFloating =
                Decoration.FloatingLabelBehavior != Plumix.Material.FloatingLabelBehavior.Never
                && LabelShouldWithdraw;
            _floatingLabelController.SetValue(labelIsFloating ? 1.0 : 0.0);
        }

        public override void DidUpdateWidget(InputDecorator oldWidget)
        {
            var old = (InputDecorator)oldWidget;
            if (!Equals(Current.Decoration, old.Decoration))
            {
                _effectiveDecoration = null;
            }

            bool floatBehaviorChanged =
                Current.Decoration.FloatingLabelBehavior != old.Decoration.FloatingLabelBehavior;
            if (Current.LabelShouldWithdraw != old.LabelShouldWithdraw || floatBehaviorChanged)
            {
                if (FloatingLabelEnabled && LabelShouldWithdraw)
                {
                    _floatingLabelController.Forward();
                }
                else
                {
                    _floatingLabelController.Reverse();
                }
            }

            string? errorText = Current.Decoration.ErrorText;
            string? oldErrorText = old.Decoration.ErrorText;
            if (_floatingLabelController.Status == AnimationStatus.Completed
                && errorText is not null
                && errorText != oldErrorText)
            {
                _shakingLabelController.Forward(from: 0.0);
            }
        }

        public override void Dispose()
        {
            _floatingLabelController.RemoveListener(HandleChange);
            _floatingLabelController.Dispose();
            _floatingLabelAnimation.Dispose();
            _curvedAnimation?.Dispose();
            _shakingLabelController.Dispose();
            _borderGap.Dispose();

            base.Dispose();
        }

        private void HandleChange() => SetState(() => { });

        private InputDecoration Decoration =>
            _effectiveDecoration ??= Current.Decoration.ApplyDefaults(InputDecorationTheme.Of(Context));

        private bool LabelShouldWithdraw => Current.LabelShouldWithdraw
                                            || Decoration.FloatingLabelBehavior
                                            == Plumix.Material.FloatingLabelBehavior.Always;

        private bool FloatingLabelEnabled =>
            Decoration.FloatingLabelBehavior != Plumix.Material.FloatingLabelBehavior.Never;

        private bool HasInlineLabel =>
            !LabelShouldWithdraw && (Decoration.LabelText is not null || Decoration.Label is not null);

        private bool ShouldShowLabel => HasInlineLabel || FloatingLabelEnabled;

        private bool HasError => Decoration.ErrorText is not null || Decoration.Error is not null;

        private bool IsHovering => Current.IsHovering && Decoration.Enabled;

        /// The only four states an `InputDecorator` ever produces; `pressed`, `selected`, `dragged` and
        /// `scrolledUnder` are never part of the set.
        private IReadOnlySet<WidgetState> WidgetStates
        {
            get
            {
                var states = new HashSet<WidgetState>();
                if (!Decoration.Enabled) states.Add(WidgetState.Disabled);
                if (Current.IsFocused) states.Add(WidgetState.Focused);
                if (IsHovering) states.Add(WidgetState.Hovered);
                if (HasError) states.Add(WidgetState.Error);
                return states;
            }
        }

        public override Widget Build(BuildContext context)
        {
            var themeData = Theme.Of(context);
            InputDecoration decoration = Decoration;
            IReadOnlySet<WidgetState> states = WidgetStates;
            IReadOnlySet<Plumix.Widgets.WidgetState> stateSet = states;
            InputDecorationThemeData defaults = InputDecoratorDefaults.Resolve(themeData);
            IconButtonThemeData iconButtonTheme = IconButtonTheme.Of(context);
            var textDirection = Directionality.Of(context);
            bool flipHorizontal = textDirection == TextDirection.Rtl;

            InputBorder border = ResolveBorder(themeData, defaults, states, stateSet, context);
            bool isDense = decoration.IsDense ?? false;
            bool isCollapsed = decoration.IsCollapsed ?? false;
            bool filled = decoration.Filled ?? false;
            VisualDensity visualDensity = decoration.VisualDensity ?? themeData.VisualDensity;

            TextStyle labelStyle = themeData.TextTheme.TitleMedium!
                .Merge(Current.BaseStyle)
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(defaults.LabelStyle, stateSet))
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(decoration.LabelStyle, stateSet))
                .CopyWith(height: 1.0);
            TextStyle hintStyle = (themeData.UseMaterial3
                    ? themeData.TextTheme.BodyLarge!
                    : themeData.TextTheme.TitleMedium)
                .Merge(Current.BaseStyle)
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(defaults.HintStyle, stateSet))
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(decoration.HintStyle, stateSet));
            TextStyle floatingLabelStyle = BuildFloatingLabelStyle(themeData, defaults, decoration, stateSet);
            TextStyle helperStyle = (WidgetStateProperty<TextStyle?>.ResolveAs(defaults.HelperStyle, stateSet)
                                     ?? new TextStyle())
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(decoration.HelperStyle, stateSet));
            // Flutter merges the decoration's error style unresolved here, unlike the helper style.
            TextStyle errorStyle = (WidgetStateProperty<TextStyle?>.ResolveAs(defaults.ErrorStyle, stateSet)
                                     ?? new TextStyle())
                .Merge(decoration.ErrorStyle);
            TextStyle counterStyle = helperStyle
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(decoration.CounterStyle, stateSet));

            double inputGap = 0.0;
            if (themeData.UseMaterial3)
            {
                inputGap = border is OutlineInputBorder outline
                    ? outline.GapPadding
                    : border.IsOutline || filled ? InputDecoration.InputExtraPadding : 0.0;
            }

            double floatingLabelHeight = isCollapsed || border.IsOutline
                ? 0.0
                : MediaQuery.TextScalerOf(context).Scale(4.0 + (0.75 * labelStyle.FontSize!.Value));

            EdgeInsetsGeometry contentPadding = ResolveContentPadding(
                decoration,
                themeData.UseMaterial3,
                border.IsOutline,
                isCollapsed,
                isDense,
                filled,
                textDirection,
                flipHorizontal);

            double iconSize = isDense ? 18.0 : 24.0;
            Color fillColor = !filled
                ? Colors.Transparent
                : WidgetStateProperty<Color?>.ResolveAs(
                    (decoration.FillColor ?? defaults.FillColor),
                    stateSet) ?? Colors.Transparent;
            Color hoverColor = !filled || !decoration.Enabled
                ? Colors.Transparent
                : decoration.HoverColor ?? themeData.HoverColor;

            Widget container = new BorderContainer(
                border: border,
                gap: _borderGap,
                gapAnimation: _floatingLabelAnimation,
                fillColor: fillColor,
                hoverColor: hoverColor,
                isHovering: IsHovering);

            Widget? icon = decoration.Icon is null
                ? null
                : new MouseRegion(
                    cursor: SystemMouseCursors.Basic,
                    child: new Padding(
                        EdgeInsetsGeometry.Directional(end: 16.0).Resolve(textDirection),
                        IconTheme.Merge(
                            new IconThemeData(
                                Color: WidgetStateProperty<Color?>.ResolveAs(
                                    (decoration.IconColor ?? defaults.IconColor),
                                    stateSet),
                                Size: iconSize),
                            decoration.Icon)));

            // An ambient IconButtonTheme foreground sits between the decoration and the defaults.
            Color? prefixIconColor = WidgetStateProperty<Color?>.ResolveAs(decoration.PrefixIconColor, stateSet)
                                     ?? iconButtonTheme.Style?.ForegroundColor?.Resolve(states)
                                     ?? WidgetStateProperty<Color?>.ResolveAs(defaults.PrefixIconColor, stateSet);
            Color? suffixIconColor = WidgetStateProperty<Color?>.ResolveAs(decoration.SuffixIconColor, stateSet)
                                     ?? iconButtonTheme.Style?.ForegroundColor?.Resolve(states)
                                     ?? WidgetStateProperty<Color?>.ResolveAs(defaults.SuffixIconColor, stateSet);
            Widget? prefixIcon = BuildIconSlot(
                decoration.PrefixIcon,
                decoration.PrefixIconConstraints,
                prefixIconColor,
                iconSize,
                visualDensity,
                iconButtonTheme,
                InputDecorator.PrefixIconSemanticsTag);
            Widget? suffixIcon = BuildIconSlot(
                decoration.SuffixIcon,
                decoration.SuffixIconConstraints,
                suffixIconColor,
                iconSize,
                visualDensity,
                iconButtonTheme,
                InputDecorator.SuffixIconSemanticsTag);

            bool hasPrefix = decoration.Prefix is not null || decoration.PrefixText is not null;
            bool hasSuffix = decoration.Suffix is not null || decoration.SuffixText is not null;
            Widget? input = Current.Child;

            // If at least two out of the three are visible, it needs semantics sort order.
            bool needsSemanticsSortOrder = LabelShouldWithdraw
                                           && (input is not null
                                               ? hasPrefix || hasSuffix
                                               : hasPrefix && hasSuffix);

            Widget? prefix = BuildAffix(
                decoration.Prefix,
                decoration.PrefixText,
                WidgetStateProperty<TextStyle?>.ResolveAs(decoration.PrefixStyle, stateSet) ?? hintStyle,
                needsSemanticsSortOrder ? _prefixSemanticsSortOrder : null,
                InputDecorator.PrefixSemanticsTag);
            Widget? suffix = BuildAffix(
                decoration.Suffix,
                decoration.SuffixText,
                WidgetStateProperty<TextStyle?>.ResolveAs(decoration.SuffixStyle, stateSet) ?? hintStyle,
                needsSemanticsSortOrder ? _suffixSemanticsSortOrder : null,
                InputDecorator.SuffixSemanticsTag);

            if (input is not null && needsSemanticsSortOrder)
            {
                input = new Semantics(sortKey: _inputSemanticsSortOrder, child: input);
            }

            Widget? label = BuildLabel(decoration, labelStyle, floatingLabelStyle);
            Widget? hint = BuildHint(decoration, hintStyle);
            Widget helperError = new HelperError(
                textAlign: Current.TextAlign,
                helper: decoration.Helper,
                helperText: decoration.HelperText,
                helperStyle: helperStyle,
                helperMaxLines: decoration.HelperMaxLines,
                error: decoration.Error,
                errorText: decoration.ErrorText,
                errorStyle: errorStyle,
                errorMaxLines: decoration.ErrorMaxLines);

            Widget? counter = decoration.Counter;
            if (counter is null && !string.IsNullOrEmpty(decoration.CounterText))
            {
                counter = new Semantics(
                    container: true,
                    liveRegion: Current.IsFocused,
                    child: new Text(
                        decoration.CounterText!,
                        style: counterStyle,
                        overflow: TextOverflow.Ellipsis,
                        semanticsLabel: decoration.SemanticCounterText));
            }

            var spec = new DecorationSpec(
                ContentPadding: contentPadding,
                IsCollapsed: isCollapsed,
                FloatingLabelHeight: floatingLabelHeight,
                FloatingLabelProgress: _floatingLabelAnimation.Value,
                FloatingLabelAlignment: decoration.FloatingLabelAlignment
                                        ?? Plumix.Material.FloatingLabelAlignment.Start,
                Border: border,
                BorderGap: _borderGap,
                AlignLabelWithHint: decoration.AlignLabelWithHint ?? false,
                IsDense: isDense,
                IsEmpty: Current.IsEmpty,
                VisualDensity: visualDensity,
                InputGap: inputGap,
                MaintainHintSize: decoration.MaintainHintSize,
                MaintainLabelSize: decoration.MaintainLabelSize,
                Icon: icon,
                Input: input,
                Label: label,
                Hint: hint,
                Prefix: prefix,
                Suffix: suffix,
                PrefixIcon: prefixIcon,
                SuffixIcon: suffixIcon,
                HelperError: helperError,
                Counter: counter,
                Container: container,
                SupportingTextPadding: decoration.SupportingTextPadding is { } supportingTextPadding
                    ? ResolveDirectional(supportingTextPadding, textDirection, flipHorizontal)
                    : null);

            Widget decorator = new DecoratorRenderWidget(
                decoration: spec,
                textDirection: textDirection,
                textBaseline: labelStyle.TextBaseline ?? Plumix.UI.TextBaseline.Alphabetic,
                textAlignVertical: Current.TextAlignVertical,
                isFocused: Current.IsFocused,
                expands: Current.Expands,
                material3: themeData.UseMaterial3);

            Widget result = new Semantics(hint: decoration.ErrorText, child: decorator);
            if (decoration.Constraints.HasValue)
            {
                result = new ConstrainedBox(decoration.Constraints.Value, result);
            }

            return result;
        }

        private TextStyle BuildFloatingLabelStyle(
            ThemeData themeData,
            InputDecorationThemeData defaults,
            InputDecoration decoration,
            IReadOnlySet<Plumix.Widgets.WidgetState> stateSet)
        {
            TextStyle defaultTextStyle = WidgetStateProperty<TextStyle?>
                .ResolveAs(defaults.FloatingLabelStyle, stateSet) ?? new TextStyle();
            if ((decoration.ErrorText is not null || decoration.Error is not null)
                && decoration.ErrorStyle?.Color is { } errorColor)
            {
                defaultTextStyle = defaultTextStyle.CopyWith(color: errorColor);
            }

            // Flutter merges the unresolved widget style here, then the resolved one on top.
            defaultTextStyle = defaultTextStyle.Merge(decoration.FloatingLabelStyle ?? decoration.LabelStyle);
            return themeData.TextTheme.TitleMedium!
                .Merge(Current.BaseStyle)
                .Merge(defaultTextStyle)
                .Merge(WidgetStateProperty<TextStyle?>.ResolveAs(decoration.FloatingLabelStyle, stateSet))
                .CopyWith(height: 1.0);
        }

        private Widget? BuildLabel(
            InputDecoration decoration,
            TextStyle labelStyle,
            TextStyle floatingLabelStyle)
        {
            if (decoration.Label is null && decoration.LabelText is null)
            {
                return null;
            }

            Widget content = decoration.Label
                             ?? new Text(
                                 decoration.LabelText!,
                                 overflow: TextOverflow.Ellipsis,
                                 textAlign: Current.TextAlign,
                                 textDirection: decoration.LabelTextDirection);
            return new MatrixTransition(
                animation: _shakingLabelController,
                onTransform: ShakeTransform,
                child: new AnimatedOpacity(
                    opacity: ShouldShowLabel ? 1.0 : 0.0,
                    duration: InputDecoration.TransitionDuration,
                    curve: Curves.FastOutSlowIn,
                    child: new AnimatedDefaultTextStyle(
                        child: content,
                        style: LabelShouldWithdraw ? floatingLabelStyle : labelStyle,
                        duration: InputDecoration.TransitionDuration,
                        curve: Curves.FastOutSlowIn)));
        }

        private static Matrix4 ShakeTransform(double value)
        {
            double shakeOffset = value <= 0.25
                ? -value
                : value < 0.75 ? value - 0.5 : (1.0 - value) * 4.0;
            return Matrix4.TranslationValues(shakeOffset * 4.0, 0.0, 0.0);
        }

        private Widget? BuildHint(InputDecoration decoration, TextStyle hintStyle)
        {
            if (decoration.Hint is null && decoration.HintText is null)
            {
                return null;
            }

            bool showHint = Current.IsEmpty && !HasInlineLabel;
            Widget hintWidget = decoration.Hint
                ?? new Text(
                    decoration.HintText!,
                    style: hintStyle,
                    textDirection: decoration.HintTextDirection,
                    overflow: hintStyle.Overflow
                              ?? (decoration.HintMaxLines is null ? null : TextOverflow.Ellipsis),
                    textAlign: Current.TextAlign,
                    maxLines: decoration.HintMaxLines);
            TimeSpan fadeDuration = decoration.HintFadeDuration ?? InputDecoration.HintFadeTransitionDuration;

            if (decoration.MaintainHintSize)
            {
                return new AnimatedOpacity(
                    opacity: showHint ? 1.0 : 0.0,
                    duration: fadeDuration,
                    curve: Curves.FastOutSlowIn,
                    child: hintWidget);
            }

            return new AnimatedSwitcher(
                duration: fadeDuration,
                transitionBuilder: BuildTransition,
                layoutBuilder: (currentChild, previousChildren) => new Stack(
                    children: [.. previousChildren, .. currentChild is null ? Array.Empty<Widget>() : [currentChild]]),
                child: showHint ? hintWidget : new SizedBox());
        }

        private Widget BuildTransition(Widget child, Animation<double> animation)
        {
            if (!ReferenceEquals(_curvedAnimation?.Parent, animation))
            {
                _curvedAnimation?.Dispose();
                _curvedAnimation = new CurvedAnimation(animation, Curves.FastOutSlowIn);
            }

            return new FadeTransition(opacity: _curvedAnimation, child: child);
        }

        private Widget? BuildAffix(
            Widget? affix,
            string? affixText,
            TextStyle style,
            SemanticsSortKey? semanticsSortKey,
            SemanticsTag semanticsTag)
        {
            if (affix is null && affixText is null)
            {
                return null;
            }

            Widget content = new Semantics(
                sortKey: semanticsSortKey,
                tagForChildren: semanticsTag,
                child: affix ?? new Text(affixText!, style: style));
            return Styled(
                new IgnorePointer(
                    ignoring: !LabelShouldWithdraw,
                    child: new AnimatedOpacity(
                        opacity: LabelShouldWithdraw ? 1.0 : 0.0,
                        duration: InputDecoration.TransitionDuration,
                        curve: Curves.FastOutSlowIn,
                        child: content)),
                style);
        }

        private static Widget? BuildIconSlot(
            Widget? icon,
            BoxConstraints? constraints,
            Color? color,
            double iconSize,
            VisualDensity visualDensity,
            IconButtonThemeData iconButtonTheme,
            SemanticsTag semanticsTag)
        {
            if (icon is null)
            {
                return null;
            }

            BoxConstraints effective = constraints ?? visualDensity.EffectiveConstraints(
                new BoxConstraints(MinWidth: 48.0, MinHeight: 48.0));
            return new Center(
                widthFactor: 1.0,
                heightFactor: 1.0,
                child: new MouseRegion(
                    cursor: SystemMouseCursors.Basic,
                    child: new ConstrainedBox(
                        effective,
                        IconTheme.Merge(
                            new IconThemeData(Color: color, Size: iconSize),
                            new IconButtonTheme(
                                new IconButtonThemeData(new ButtonStyle(
                                    ForegroundColor: WidgetStateProperty<Color?>.All(color),
                                    IconSize: WidgetStateProperty<double?>.All(iconSize)).Merge(iconButtonTheme.Style)),
                                new Semantics(tagForChildren: semanticsTag, child: icon))))));
        }

        private InputBorder ResolveBorder(
            ThemeData themeData,
            InputDecorationThemeData defaults,
            IReadOnlySet<WidgetState> states,
            IReadOnlySet<Plumix.Widgets.WidgetState> stateSet,
            BuildContext context)
        {
            InputDecoration decoration = Decoration;
            InputBorder? border;
            if (!decoration.Enabled)
            {
                border = HasError ? decoration.ErrorBorder : decoration.DisabledBorder;
            }
            else if (Current.IsFocused)
            {
                border = HasError ? decoration.FocusedErrorBorder : decoration.FocusedBorder;
            }
            else
            {
                border = HasError ? decoration.ErrorBorder : decoration.EnabledBorder;
            }

            return border ?? GetDefaultBorder(themeData, defaults, states, stateSet, context);
        }

        private InputBorder GetDefaultBorder(
            ThemeData themeData,
            InputDecorationThemeData defaults,
            IReadOnlySet<WidgetState> states,
            IReadOnlySet<Plumix.Widgets.WidgetState> stateSet,
            BuildContext context)
        {
            InputDecoration decoration = Decoration;
            InputBorder declared = decoration.Border ?? new UnderlineInputBorder();
            InputBorder border = declared is IStateInputBorder stateBorder
                ? stateBorder.Resolve(states)
                : declared;

            if (declared is IStateInputBorder)
            {
                return border;
            }

            if (border.BorderSide == BorderSide.None)
            {
                return border;
            }

            if (themeData.UseMaterial3)
            {
                if (decoration.Filled ?? false)
                {
                    // applyDefaults never copies activeIndicatorBorder onto the decoration, so the
                    // ambient theme is consulted directly here, exactly as Flutter does.
                    WidgetStateBorderSide? themeSide = InputDecorationTheme.Of(context).ActiveIndicatorBorder;
                    return border.CopyWith((themeSide ?? defaults.ActiveIndicatorBorder)?.Resolve(states));
                }

                return border.CopyWith(defaults.OutlineBorder?.Resolve(states));
            }

            double width = (decoration.IsCollapsed ?? false)
                           || decoration.Border == InputBorder.None
                           || !decoration.Enabled
                ? 0.0
                : Current.IsFocused ? 2.0 : 1.0;
            return border.CopyWith(new BorderSide(GetDefaultMaterial2BorderColor(themeData), width));
        }

        private Color GetDefaultMaterial2BorderColor(ThemeData themeData)
        {
            InputDecoration decoration = Decoration;
            if (!decoration.Enabled && !Current.IsFocused)
            {
                return (decoration.Filled ?? false) && !(decoration.Border?.IsOutline ?? false)
                    ? Colors.Transparent
                    : themeData.DisabledColor;
            }

            if (HasError)
            {
                return themeData.ColorScheme.Error;
            }

            if (Current.IsFocused)
            {
                return themeData.ColorScheme.Primary;
            }

            if (decoration.Filled ?? false)
            {
                return themeData.HintColor;
            }

            Color enabledColor = themeData.ColorScheme.OnSurface.WithOpacity(0.38);
            if (IsHovering)
            {
                Color hover = (decoration.HoverColor ?? themeData.HoverColor).WithOpacity(0.12);
                return Color.AlphaBlend(hover, enabledColor);
            }

            return enabledColor;
        }

        // The decorator's render object assumes that the paddings have been resolved to directional insets.
        private static EdgeInsetsGeometry ResolveDirectional(
            EdgeInsetsGeometry padding,
            TextDirection textDirection,
            bool flipHorizontal)
        {
            EdgeInsets resolved = padding.Resolve(textDirection);
            return EdgeInsetsGeometry.Directional(
                start: flipHorizontal ? resolved.Right : resolved.Left,
                top: resolved.Top,
                end: flipHorizontal ? resolved.Left : resolved.Right,
                bottom: resolved.Bottom);
        }

        private static EdgeInsetsGeometry ResolveContentPadding(
            InputDecoration decoration,
            bool useMaterial3,
            bool isOutline,
            bool isCollapsed,
            bool isDense,
            bool filled,
            TextDirection textDirection,
            bool flipHorizontal)
        {
            if (decoration.ContentPadding is { } declared)
            {
                return ResolveDirectional(declared, textDirection, flipHorizontal);
            }

            if (isCollapsed)
            {
                return EdgeInsetsGeometry.Zero;
            }

            if (!isOutline)
            {
                double horizontal = filled ? 12.0 : 0.0;
                double vertical = useMaterial3
                    ? isDense ? 4.0 : 8.0
                    : isDense ? 8.0 : 12.0;
                return EdgeInsetsGeometry.Directional(
                    start: horizontal,
                    top: vertical,
                    end: horizontal,
                    bottom: vertical);
            }

            return useMaterial3
                ? isDense
                    ? EdgeInsetsGeometry.Directional(start: 12.0, top: 16.0, end: 12.0, bottom: 8.0)
                    : EdgeInsetsGeometry.Directional(start: 12.0, top: 20.0, end: 12.0, bottom: 12.0)
                : isDense
                    ? EdgeInsetsGeometry.Directional(start: 12.0, top: 20.0, end: 12.0, bottom: 12.0)
                    : EdgeInsetsGeometry.Directional(start: 12.0, top: 24.0, end: 12.0, bottom: 16.0);
        }

        private static Widget Styled(Widget child, TextStyle style) => new DefaultTextStyle(style, child);
    }
}

// Dart parity source: material_ui/lib/src/input_decorator.dart (_HelperError).
internal sealed class HelperError : StatefulWidget
{
    public HelperError(
        TextAlign? textAlign = null,
        Widget? helper = null,
        string? helperText = null,
        TextStyle? helperStyle = null,
        int? helperMaxLines = null,
        Widget? error = null,
        string? errorText = null,
        TextStyle? errorStyle = null,
        int? errorMaxLines = null,
        Key? key = null) : base(key)
    {
        TextAlign = textAlign;
        Helper = helper;
        HelperText = helperText;
        HelperStyle = helperStyle;
        HelperMaxLines = helperMaxLines;
        Error = error;
        ErrorText = errorText;
        ErrorStyle = errorStyle;
        ErrorMaxLines = errorMaxLines;
    }

    public TextAlign? TextAlign { get; }
    public Widget? Helper { get; }
    public string? HelperText { get; }
    public TextStyle? HelperStyle { get; }
    public int? HelperMaxLines { get; }
    public Widget? Error { get; }
    public string? ErrorText { get; }
    public TextStyle? ErrorStyle { get; }
    public int? ErrorMaxLines { get; }

    public override State CreateState() => new HelperErrorState();

    private sealed class HelperErrorState : State<HelperError>
    {
        // If the height of this widget and the counter are zero ("empty") at
        // layout time, no space is allocated for the subtext.
        private static readonly Widget Empty = SizedBox.Shrink();

        private AnimationController _controller = null!;
        private Widget? _helper;
        private Widget? _error;

        private HelperError Current => (HelperError)StateWidget;

        private bool HasHelper => Current.HelperText != null || Current.Helper != null;

        private bool HasError => Current.ErrorText != null || Current.Error != null;

        public override void InitState()
        {
            base.InitState();
            _controller = new AnimationController(duration: InputDecoration.TransitionDuration, vsync: this);
            if (HasError)
            {
                _error = BuildError();
                _controller.SetValue(1.0);
            }
            else if (HasHelper)
            {
                _helper = BuildHelper();
            }

            _controller.AddListener(HandleChange);
        }

        public override void Dispose()
        {
            _controller.Dispose();
            base.Dispose();
        }

        private void HandleChange()
        {
            SetState(() =>
            {
                // The _controller's value has changed.
            });
        }

        public override void DidUpdateWidget(HelperError oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            HelperError old = oldWidget;

            Widget? newError = Current.Error;
            string? newErrorText = Current.ErrorText;
            Widget? newHelper = Current.Helper;
            string? newHelperText = Current.HelperText;
            Widget? oldError = old.Error;
            string? oldErrorText = old.ErrorText;
            Widget? oldHelper = old.Helper;
            string? oldHelperText = old.HelperText;

            bool errorStateChanged = (newError != null) != (oldError != null);
            bool errorTextStateChanged = (newErrorText != null) != (oldErrorText != null);
            bool helperStateChanged = (newHelper != null) != (oldHelper != null);
            bool helperTextStateChanged =
                newErrorText == null && (newHelperText != null) != (oldHelperText != null);

            if (errorStateChanged
                || errorTextStateChanged
                || helperStateChanged
                || helperTextStateChanged)
            {
                if (newError != null || newErrorText != null)
                {
                    _error = BuildError();
                    _controller.Forward();
                }
                else if (newHelper != null || newHelperText != null)
                {
                    _helper = BuildHelper();
                    _controller.Reverse();
                }
                else
                {
                    _controller.Reverse();
                }
            }
        }

        private Widget BuildHelper()
        {
            DebugAssertions.Assert(Current.Helper != null || Current.HelperText != null);
            return new Semantics(
                container: true,
                child: new FadeTransition(
                    opacity: new Tween<double>(1.0, 0.0).Animate(_controller),
                    child:
                        Current.Helper
                        ?? new Text(
                            Current.HelperText!,
                            style: Current.HelperStyle,
                            textAlign: Current.TextAlign,
                            overflow: TextOverflow.Ellipsis,
                            maxLines: Current.HelperMaxLines)));
        }

        private Widget BuildError()
        {
            DebugAssertions.Assert(Current.Error != null || Current.ErrorText != null);
            string? capturedErrorText = Current.ErrorText;
            Widget? capturedError = Current.Error;
            if (capturedError != null && Current.ErrorStyle != null)
            {
                capturedError = new DefaultTextStyle(Current.ErrorStyle, capturedError);
            }

            return new Builder(
                builder: context => new Semantics(
                    container: true,
                    liveRegion: !MediaQuery.SupportsAnnounceOf(context),
                    child: new FadeTransition(
                        opacity: _controller,
                        child: new FractionalTranslation(
                            translation: new Tween<Offset>(new Offset(0.0, -0.25), new Offset(0.0, 0.0))
                                .Evaluate(_controller.View),
                            child:
                                capturedError
                                ?? new Text(
                                    capturedErrorText!,
                                    style: Current.ErrorStyle,
                                    textAlign: Current.TextAlign,
                                    overflow: TextOverflow.Ellipsis,
                                    maxLines: Current.ErrorMaxLines)))));
        }

        public override Widget Build(BuildContext context)
        {
            if (_controller.Status.IsDismissed())
            {
                _error = null;
                if (HasHelper)
                {
                    return _helper = BuildHelper();
                }

                _helper = null;
                return Empty;
            }

            if (_controller.Status.IsCompleted())
            {
                _helper = null;
                if (HasError)
                {
                    return _error = BuildError();
                }

                _error = null;
                return Empty;
            }

            if (_helper == null && HasError)
            {
                return BuildError();
            }

            if (_error == null && HasHelper)
            {
                return BuildHelper();
            }

            if (HasError)
            {
                return new Stack(
                    children:
                    [
                        new FadeTransition(
                            opacity: new Tween<double>(1.0, 0.0).Animate(_controller),
                            child: _helper),
                        BuildError(),
                    ]);
            }

            if (HasHelper)
            {
                return new Stack(
                    children:
                    [
                        BuildHelper(),
                        new FadeTransition(opacity: _controller, child: _error),
                    ]);
            }

            return Empty;
        }
    }
}

// Dart parity source: material_ui/lib/src/input_decorator.dart (_InputBorderTween).
/// <summary>Used to interpolate between two <see cref="InputBorder"/>s.</summary>
internal sealed class InputBorderTween(InputBorder? begin = null, InputBorder? end = null)
    : Tween<InputBorder>(begin!, end!)
{
    public override InputBorder Lerp(double t) => (InputBorder)ShapeBorder.Lerp(Begin, End, t)!;
}

// Dart parity source: material_ui/lib/src/input_decorator.dart (_InputBorderPainter).
/// <summary>Passes the <see cref="InputBorderGap"/> parameters along to an InputBorder's paint method.</summary>
internal sealed class InputBorderPainter : CustomPainter
{
    public InputBorderPainter(
        IListenable repaint,
        Animation<double> borderAnimation,
        InputBorderTween border,
        Animation<double> gapAnimation,
        InputBorderGap gap,
        TextDirection textDirection,
        Color fillColor,
        Animation<double> hoverAnimation,
        ColorTween hoverColorTween) : base(repaint)
    {
        BorderAnimation = borderAnimation;
        Border = border;
        GapAnimation = gapAnimation;
        Gap = gap;
        TextDirection = textDirection;
        FillColor = fillColor;
        HoverAnimation = hoverAnimation;
        HoverColorTween = hoverColorTween;
    }

    public Animation<double> BorderAnimation { get; }

    public InputBorderTween Border { get; }

    public Animation<double> GapAnimation { get; }

    public InputBorderGap Gap { get; }

    public TextDirection TextDirection { get; }

    public Color FillColor { get; }

    public ColorTween HoverColorTween { get; }

    public Animation<double> HoverAnimation { get; }

    public Color BlendedColor => Color.AlphaBlend(HoverColorTween.Evaluate(HoverAnimation)!, FillColor);

    public override void Paint(Canvas canvas, Size size)
    {
        InputBorder borderValue = Border.Evaluate(BorderAnimation);
        Rect canvasRect = Offset.Zero & size;
        Color blendedFillColor = BlendedColor;
        if (blendedFillColor.Alpha > 0)
        {
            var paint = new Plumix.UI.Paint { Color = blendedFillColor, Style = PaintingStyle.Fill };
            if (borderValue.PreferPaintInterior)
            {
                borderValue.PaintInterior(canvas, canvasRect, paint, textDirection: TextDirection);
            }
            else
            {
                canvas.DrawPath(borderValue.GetOuterPath(canvasRect, textDirection: TextDirection), paint);
            }
        }

        borderValue.Paint(
            canvas,
            canvasRect,
            gapStart: Gap.Start,
            gapExtent: Gap.Extent,
            gapPercentage: GapAnimation.Value,
            textDirection: TextDirection);
    }

    public override bool ShouldRepaint(CustomPainter oldDelegate)
    {
        var oldPainter = (InputBorderPainter)oldDelegate;
        return !Equals(BorderAnimation, oldPainter.BorderAnimation)
               || !Equals(HoverAnimation, oldPainter.HoverAnimation)
               || !Equals(GapAnimation, oldPainter.GapAnimation)
               || !Equals(Border, oldPainter.Border)
               || !Equals(Gap, oldPainter.Gap)
               || TextDirection != oldPainter.TextDirection;
    }

    public override string ToString() => Diagnostics.DescribeIdentity(this);
}

// Dart parity source: material_ui/lib/src/input_decorator.dart (_BorderContainer).
/// <summary>
/// An analog of AnimatedContainer, which can animate its shaped border, for <see cref="InputBorder"/>. This
/// specialized animated container is needed because the <see cref="InputBorderGap"/>, which is computed at
/// layout time, is required by the <see cref="InputBorder"/>'s paint method.
/// </summary>
internal sealed class BorderContainer : StatefulWidget
{
    public BorderContainer(
        InputBorder border,
        InputBorderGap gap,
        Animation<double> gapAnimation,
        Color fillColor,
        Color hoverColor,
        bool isHovering)
    {
        Border = border;
        Gap = gap;
        GapAnimation = gapAnimation;
        FillColor = fillColor;
        HoverColor = hoverColor;
        IsHovering = isHovering;
    }

    public InputBorder Border { get; }

    public InputBorderGap Gap { get; }

    public Animation<double> GapAnimation { get; }

    public Color FillColor { get; }

    public Color HoverColor { get; }

    public bool IsHovering { get; }

    public override State CreateState() => new BorderContainerState();
}

internal sealed class BorderContainerState : State<BorderContainer>
{
    private static readonly TimeSpan HoverDuration = TimeSpan.FromMilliseconds(15);

    private AnimationController _controller = null!;
    private AnimationController _hoverColorController = null!;
    private CurvedAnimation _borderAnimation = null!;
    private InputBorderTween _border = null!;
    private CurvedAnimation _hoverAnimation = null!;
    private ColorTween _hoverColorTween = null!;

    public override void InitState()
    {
        base.InitState();
        _hoverColorController = new AnimationController(
            duration: HoverDuration,
            value: Widget.IsHovering ? 1.0 : 0.0,
            vsync: this);
        _controller = new AnimationController(duration: InputDecoration.TransitionDuration, vsync: this);
        _borderAnimation = new CurvedAnimation(
            parent: _controller,
            curve: Curves.FastOutSlowIn,
            reverseCurve: Curves.FastOutSlowIn.Flipped);
        _border = new InputBorderTween(begin: Widget.Border, end: Widget.Border);
        _hoverAnimation = new CurvedAnimation(parent: _hoverColorController, curve: Curves.Linear);

        // Animate between transparent HoverColor and HoverColor.
        _hoverColorTween = new ColorTween(begin: Widget.HoverColor.WithAlpha(0), end: Widget.HoverColor);
    }

    public override void Dispose()
    {
        _controller.Dispose();
        _hoverColorController.Dispose();
        _borderAnimation.Dispose();
        _hoverAnimation.Dispose();
        base.Dispose();
    }

    public override void DidUpdateWidget(BorderContainer oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!Equals(Widget.Border, oldWidget.Border))
        {
            _border = new InputBorderTween(begin: oldWidget.Border, end: Widget.Border);
            _controller.SetValue(0.0);
            _controller.Forward();
        }

        if (Widget.HoverColor != oldWidget.HoverColor)
        {
            // Animate between transparent HoverColor and HoverColor.
            _hoverColorTween = new ColorTween(begin: Widget.HoverColor.WithAlpha(0), end: Widget.HoverColor);
        }

        if (Widget.IsHovering != oldWidget.IsHovering)
        {
            if (Widget.IsHovering)
            {
                _hoverColorController.Forward();
            }
            else
            {
                _hoverColorController.Reverse();
            }
        }
    }

    public override Widget Build(BuildContext context)
    {
        return new CustomPaint(
            foregroundPainter: new InputBorderPainter(
                repaint: Listenable.Merge(_borderAnimation, Widget.Gap, _hoverColorController),
                borderAnimation: _borderAnimation,
                border: _border,
                gapAnimation: Widget.GapAnimation,
                gap: Widget.Gap,
                textDirection: Directionality.Of(context),
                fillColor: Widget.FillColor,
                hoverColorTween: _hoverColorTween,
                hoverAnimation: _hoverAnimation));
    }
}

// Dart parity source: material_ui/lib/src/input_decorator.dart (_InputDecoratorDefaultsM2).
internal sealed class InputDecoratorDefaultsM2 : InputDecorationThemeData
{
    private readonly ThemeData _theme;

    internal InputDecoratorDefaultsM2(ThemeData theme) => _theme = theme;

    private bool IsDark => _theme.Brightness == Brightness.Dark;

    private Color UnfocusedIconColor => IsDark
        ? Color.FromARGB(0xB3, 0xFF, 0xFF, 0xFF)
        : Color.FromARGB(0x73, 0x00, 0x00, 0x00);

    public override TextStyle HintStyle => WidgetStateTextStyle.ResolveWith(states =>
        new TextStyle(Color: states.Contains(WidgetState.Disabled) ? _theme.DisabledColor : _theme.HintColor));

    public override TextStyle LabelStyle => HintStyle;

    public override TextStyle FloatingLabelStyle => WidgetStateTextStyle.ResolveWith(states =>
    {
        if (states.Contains(WidgetState.Disabled)) return new TextStyle(Color: _theme.DisabledColor);
        if (states.Contains(WidgetState.Error)) return new TextStyle(Color: _theme.ColorScheme.Error);
        if (states.Contains(WidgetState.Focused)) return new TextStyle(Color: _theme.ColorScheme.Primary);
        return new TextStyle(Color: _theme.HintColor);
    });

    public override TextStyle HelperStyle => WidgetStateTextStyle.ResolveWith(states =>
        _theme.TextTheme.BodySmall!.CopyWith(
            color: states.Contains(WidgetState.Disabled) ? Colors.Transparent : _theme.HintColor));

    public override TextStyle ErrorStyle => WidgetStateTextStyle.ResolveWith(states =>
        _theme.TextTheme.BodySmall!.CopyWith(
            color: states.Contains(WidgetState.Disabled) ? Colors.Transparent : _theme.ColorScheme.Error));

    public override Color FillColor => WidgetStateColor.ResolveWith(states =>
        (IsDark, states.Contains(WidgetState.Disabled)) switch
        {
            (true, true) => Color.FromARGB(0x0D, 0xFF, 0xFF, 0xFF),
            (true, false) => Color.FromARGB(0x1A, 0xFF, 0xFF, 0xFF),
            (false, true) => Color.FromARGB(0x05, 0x00, 0x00, 0x00),
            (false, false) => Color.FromARGB(0x0A, 0x00, 0x00, 0x00),
        });

    public override Color IconColor => WidgetStateColor.ResolveWith(states =>
    {
        bool focused = states.Contains(WidgetState.Focused);
        if (states.Contains(WidgetState.Disabled) && !focused) return _theme.DisabledColor;
        if (focused) return _theme.ColorScheme.Primary;
        return UnfocusedIconColor;
    });

    public override Color PrefixIconColor => IconColor;

    public override Color SuffixIconColor => WidgetStateColor.ResolveWith(states =>
    {
        bool focused = states.Contains(WidgetState.Focused);
        if (states.Contains(WidgetState.Disabled) && !focused) return _theme.DisabledColor;
        if (states.Contains(WidgetState.Error)) return _theme.ColorScheme.Error;
        if (focused) return _theme.ColorScheme.Primary;
        return UnfocusedIconColor;
    });
}

// Dart parity source: material_ui/lib/src/input_decorator.dart (_InputDecoratorDefaultsM3).
//
// For InputDecorator, `focused` takes precedence over `hovered` — the inverse of most components.
internal sealed class InputDecoratorDefaultsM3 : InputDecorationThemeData
{
    private readonly ThemeData _theme;

    internal InputDecoratorDefaultsM3(ThemeData theme) => _theme = theme;

    private ColorScheme Colors_ => _theme.ColorScheme;

    private Color Disabled(double opacity) =>
        Colors_.OnSurface.WithOpacity(opacity);

    /// The shared error/focused/hovered chain both border sides use; only the enabled color differs.
    private BorderSide? ResolveSide(IReadOnlySet<WidgetState> states, Color enabledColor, Color disabledColor)
    {
        if (states.Contains(WidgetState.Disabled)) return new BorderSide(disabledColor);
        if (states.Contains(WidgetState.Error))
        {
            if (states.Contains(WidgetState.Focused)) return new BorderSide(Colors_.Error, 2.0);
            if (states.Contains(WidgetState.Hovered)) return new BorderSide(Colors_.OnErrorContainer);
            return new BorderSide(Colors_.Error);
        }

        if (states.Contains(WidgetState.Focused)) return new BorderSide(Colors_.Primary, 2.0);
        if (states.Contains(WidgetState.Hovered)) return new BorderSide(Colors_.OnSurface);
        return new BorderSide(enabledColor);
    }

    private Color ResolveLabelColor(IReadOnlySet<WidgetState> states)
    {
        if (states.Contains(WidgetState.Disabled)) return Disabled(0.38);
        if (states.Contains(WidgetState.Error))
        {
            if (states.Contains(WidgetState.Focused)) return Colors_.Error;
            if (states.Contains(WidgetState.Hovered)) return Colors_.OnErrorContainer;
            return Colors_.Error;
        }

        if (states.Contains(WidgetState.Focused)) return Colors_.Primary;
        return Colors_.OnSurfaceVariant;
    }

    public override TextStyle HintStyle => WidgetStateTextStyle.ResolveWith(states =>
        new TextStyle(Color: states.Contains(WidgetState.Disabled) ? Disabled(0.38) : Colors_.OnSurfaceVariant));

    public override Color FillColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Disabled) ? Disabled(0.04) : Colors_.SurfaceContainerHighest);

    public override WidgetStateBorderSide ActiveIndicatorBorder => WidgetStateBorderSide.ResolveWith(
        states => ResolveSide(states, Colors_.OnSurfaceVariant, Disabled(0.38)));

    public override WidgetStateBorderSide OutlineBorder => WidgetStateBorderSide.ResolveWith(
        states => ResolveSide(states, Colors_.Outline, Disabled(0.12)));

    /// Flutter's M3 `iconColor` is a plain color, not a state-resolving one.
    public override Color IconColor => Colors_.OnSurfaceVariant;

    public override Color PrefixIconColor => WidgetStateColor.ResolveWith(states =>
        states.Contains(WidgetState.Disabled) ? Disabled(0.38) : Colors_.OnSurfaceVariant);

    public override Color SuffixIconColor => WidgetStateColor.ResolveWith(states =>
    {
        if (states.Contains(WidgetState.Disabled)) return Disabled(0.38);
        if (states.Contains(WidgetState.Error))
        {
            return states.Contains(WidgetState.Hovered) ? Colors_.OnErrorContainer : Colors_.Error;
        }

        return Colors_.OnSurfaceVariant;
    });

    public override TextStyle LabelStyle => WidgetStateTextStyle.ResolveWith(states =>
        _theme.TextTheme.BodyLarge!.CopyWith(color: ResolveLabelColor(states)));

    public override TextStyle FloatingLabelStyle => LabelStyle;

    public override TextStyle HelperStyle => WidgetStateTextStyle.ResolveWith(states =>
        _theme.TextTheme.BodySmall!.CopyWith(
            color: states.Contains(WidgetState.Disabled) ? Disabled(0.38) : Colors_.OnSurfaceVariant));

    public override TextStyle ErrorStyle => WidgetStateTextStyle.ResolveWith(
        _ => _theme.TextTheme.BodySmall!.CopyWith(color: Colors_.Error));
}

// Dart parity source: material_ui/lib/src/input_decorator.dart.
//
// Flutter reaches these through `dart:ui`; Plumix's Material files each carry their own copy (see
// ElevationOverlay, DatePickerTheme, NavigationBar).
internal static class InputDecoratorDefaults
{
    internal static InputDecorationThemeData Resolve(ThemeData theme) => theme.UseMaterial3
        ? new InputDecoratorDefaultsM3(theme)
        : new InputDecoratorDefaultsM2(theme);


}
