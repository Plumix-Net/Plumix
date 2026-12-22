using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/text_field.dart

public enum OverlayVisibilityMode
{
    Never,
    Editing,
    NotEditing,
    Always,
}

/// <summary>An iOS-style editable text field with optional prefix, suffix, placeholder, and clear button.</summary>
public sealed class CupertinoTextField : StatefulWidget
{
    // Value inspected from Xcode 11 & iOS 13.0 Simulator.
    private static readonly BorderSide DefaultRoundedBorderSide = new(
        CupertinoDynamicColor.WithBrightness(
            color: new Color(0x33000000),
            darkColor: new Color(0x33FFFFFF)),
        width: 0.0);

    private static readonly Border DefaultRoundedBorder = new(
        top: DefaultRoundedBorderSide,
        bottom: DefaultRoundedBorderSide,
        left: DefaultRoundedBorderSide,
        right: DefaultRoundedBorderSide);

    internal static readonly BoxDecoration DefaultRoundedBorderDecoration = new(
        Color: CupertinoDynamicColor.WithBrightness(
            color: CupertinoColors.White,
            darkColor: CupertinoColors.Black),
        Border: DefaultRoundedBorder,
        BorderRadius: BorderRadius.All(Radius.Circular(5.0)));

    internal static readonly CupertinoDynamicColor DisabledBackground = CupertinoDynamicColor.WithBrightness(
        color: new Color(0xFFFAFAFA),
        darkColor: new Color(0xFF050505));

    // Value inspected from Xcode 12 & iOS 14.0 Simulator.
    // Note it may not be consistent with https://developer.apple.com/design/resources/.
    internal static readonly CupertinoDynamicColor ClearButtonColor = CupertinoDynamicColor.WithBrightness(
        color: new Color(0x33000000),
        darkColor: new Color(0x33FFFFFF));

    internal static readonly TextStyle DefaultPlaceholderStyle = new(
        FontWeight: FontWeight.W400,
        Color: CupertinoColors.PlaceholderText);

    public CupertinoTextField(
        object? groupId = null,
        TextEditingController? controller = null,
        FocusNode? focusNode = null,
        UndoHistoryController? undoController = null,
        BoxDecoration? decoration = null,
        EdgeInsetsGeometry? padding = null,
        string? placeholder = null,
        TextStyle? placeholderStyle = null,
        Widget? prefix = null,
        OverlayVisibilityMode prefixMode = OverlayVisibilityMode.Always,
        Widget? suffix = null,
        OverlayVisibilityMode suffixMode = OverlayVisibilityMode.Always,
        CrossAxisAlignment crossAxisAlignment = CrossAxisAlignment.Center,
        OverlayVisibilityMode clearButtonMode = OverlayVisibilityMode.Never,
        string? clearButtonSemanticLabel = null,
        TextInputType? keyboardType = null,
        TextInputActionType? textInputAction = null,
        TextCapitalization textCapitalization = TextCapitalization.None,
        TextStyle? style = null,
        StrutStyle? strutStyle = null,
        TextAlign textAlign = TextAlign.Start,
        TextAlignVertical? textAlignVertical = null,
        TextDirection? textDirection = null,
        bool readOnly = false,
        ToolbarOptions? toolbarOptions = null,
        bool? showCursor = null,
        bool autofocus = false,
        string obscuringCharacter = "•",
        bool obscureText = false,
        bool? autocorrect = true,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        bool enableSuggestions = true,
        int? maxLines = 1,
        int? minLines = null,
        bool expands = false,
        int? maxLength = null,
        MaxLengthEnforcement? maxLengthEnforcement = null,
        Action<string>? onChanged = null,
        Action? onEditingComplete = null,
        Action<string>? onSubmitted = null,
        Action<PointerDownEvent>? onTapOutside = null,
        Action<PointerUpEvent>? onTapUpOutside = null,
        IReadOnlyList<TextInputFormatter>? inputFormatters = null,
        bool enabled = true,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        bool cursorOpacityAnimates = true,
        Color? cursorColor = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        Brightness? keyboardAppearance = null,
        EdgeInsets? scrollPadding = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        bool? enableInteractiveSelection = null,
        bool? selectAllOnFocus = null,
        TextSelectionControls? selectionControls = null,
        Action? onTap = null,
        ScrollController? scrollController = null,
        ScrollPhysics? scrollPhysics = null,
        IReadOnlyList<string>? autofillHints = null,
        ContentInsertionConfiguration? contentInsertionConfiguration = null,
        Clip clipBehavior = Clip.HardEdge,
        string? restorationId = null,
        bool scribbleEnabled = true,
        bool stylusHandwritingEnabled = true,
        bool enableIMEPersonalizedLearning = true,
        bool? enableInlinePrediction = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        SpellCheckConfiguration? spellCheckConfiguration = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        Key? key = null) : this(
            borderless: false,
            groupId,
            controller,
            focusNode,
            undoController,
            decoration,
            padding,
            placeholder,
            placeholderStyle,
            prefix,
            prefixMode,
            suffix,
            suffixMode,
            crossAxisAlignment,
            clearButtonMode,
            clearButtonSemanticLabel,
            keyboardType,
            textInputAction,
            textCapitalization,
            style,
            strutStyle,
            textAlign,
            textAlignVertical,
            textDirection,
            readOnly,
            toolbarOptions,
            showCursor,
            autofocus,
            obscuringCharacter,
            obscureText,
            autocorrect,
            smartDashesType,
            smartQuotesType,
            enableSuggestions,
            maxLines,
            minLines,
            expands,
            maxLength,
            maxLengthEnforcement,
            onChanged,
            onEditingComplete,
            onSubmitted,
            onTapOutside,
            onTapUpOutside,
            inputFormatters,
            enabled,
            cursorWidth,
            cursorHeight,
            cursorRadius,
            cursorOpacityAnimates,
            cursorColor,
            selectionHeightStyle,
            selectionWidthStyle,
            keyboardAppearance,
            scrollPadding,
            dragStartBehavior,
            enableInteractiveSelection,
            selectAllOnFocus,
            selectionControls,
            onTap,
            scrollController,
            scrollPhysics,
            autofillHints,
            contentInsertionConfiguration,
            clipBehavior,
            restorationId,
            scribbleEnabled,
            stylusHandwritingEnabled,
            enableIMEPersonalizedLearning,
            enableInlinePrediction,
            contextMenuBuilder,
            spellCheckConfiguration,
            magnifierConfiguration,
            key)
    {
    }

    public static CupertinoTextField Borderless(
        object? groupId = null,
        TextEditingController? controller = null,
        FocusNode? focusNode = null,
        UndoHistoryController? undoController = null,
        BoxDecoration? decoration = null,
        EdgeInsetsGeometry? padding = null,
        string? placeholder = null,
        TextStyle? placeholderStyle = null,
        Widget? prefix = null,
        OverlayVisibilityMode prefixMode = OverlayVisibilityMode.Always,
        Widget? suffix = null,
        OverlayVisibilityMode suffixMode = OverlayVisibilityMode.Always,
        CrossAxisAlignment crossAxisAlignment = CrossAxisAlignment.Center,
        OverlayVisibilityMode clearButtonMode = OverlayVisibilityMode.Never,
        string? clearButtonSemanticLabel = null,
        TextInputType? keyboardType = null,
        TextInputActionType? textInputAction = null,
        TextCapitalization textCapitalization = TextCapitalization.None,
        TextStyle? style = null,
        StrutStyle? strutStyle = null,
        TextAlign textAlign = TextAlign.Start,
        TextAlignVertical? textAlignVertical = null,
        TextDirection? textDirection = null,
        bool readOnly = false,
        ToolbarOptions? toolbarOptions = null,
        bool? showCursor = null,
        bool autofocus = false,
        string obscuringCharacter = "•",
        bool obscureText = false,
        bool? autocorrect = null,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        bool enableSuggestions = true,
        int? maxLines = 1,
        int? minLines = null,
        bool expands = false,
        int? maxLength = null,
        MaxLengthEnforcement? maxLengthEnforcement = null,
        Action<string>? onChanged = null,
        Action? onEditingComplete = null,
        Action<string>? onSubmitted = null,
        Action<PointerDownEvent>? onTapOutside = null,
        Action<PointerUpEvent>? onTapUpOutside = null,
        IReadOnlyList<TextInputFormatter>? inputFormatters = null,
        bool enabled = true,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        bool cursorOpacityAnimates = true,
        Color? cursorColor = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        Brightness? keyboardAppearance = null,
        EdgeInsets? scrollPadding = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        bool? enableInteractiveSelection = null,
        bool? selectAllOnFocus = null,
        TextSelectionControls? selectionControls = null,
        Action? onTap = null,
        ScrollController? scrollController = null,
        ScrollPhysics? scrollPhysics = null,
        IReadOnlyList<string>? autofillHints = null,
        ContentInsertionConfiguration? contentInsertionConfiguration = null,
        Clip clipBehavior = Clip.HardEdge,
        string? restorationId = null,
        bool scribbleEnabled = true,
        bool stylusHandwritingEnabled = true,
        bool enableIMEPersonalizedLearning = true,
        bool? enableInlinePrediction = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        SpellCheckConfiguration? spellCheckConfiguration = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        Key? key = null)
    {
        return new CupertinoTextField(
            borderless: true,
            groupId,
            controller,
            focusNode,
            undoController,
            decoration,
            padding,
            placeholder,
            placeholderStyle,
            prefix,
            prefixMode,
            suffix,
            suffixMode,
            crossAxisAlignment,
            clearButtonMode,
            clearButtonSemanticLabel,
            keyboardType,
            textInputAction,
            textCapitalization,
            style,
            strutStyle,
            textAlign,
            textAlignVertical,
            textDirection,
            readOnly,
            toolbarOptions,
            showCursor,
            autofocus,
            obscuringCharacter,
            obscureText,
            autocorrect,
            smartDashesType,
            smartQuotesType,
            enableSuggestions,
            maxLines,
            minLines,
            expands,
            maxLength,
            maxLengthEnforcement,
            onChanged,
            onEditingComplete,
            onSubmitted,
            onTapOutside,
            onTapUpOutside,
            inputFormatters,
            enabled,
            cursorWidth,
            cursorHeight,
            cursorRadius,
            cursorOpacityAnimates,
            cursorColor,
            selectionHeightStyle,
            selectionWidthStyle,
            keyboardAppearance,
            scrollPadding,
            dragStartBehavior,
            enableInteractiveSelection,
            selectAllOnFocus,
            selectionControls,
            onTap,
            scrollController,
            scrollPhysics,
            autofillHints,
            contentInsertionConfiguration,
            clipBehavior,
            restorationId,
            scribbleEnabled,
            stylusHandwritingEnabled,
            enableIMEPersonalizedLearning,
            enableInlinePrediction,
            contextMenuBuilder,
            spellCheckConfiguration,
            magnifierConfiguration,
            key);
    }

    private CupertinoTextField(
        bool borderless,
        object? groupId,
        TextEditingController? controller,
        FocusNode? focusNode,
        UndoHistoryController? undoController,
        BoxDecoration? decoration,
        EdgeInsetsGeometry? padding,
        string? placeholder,
        TextStyle? placeholderStyle,
        Widget? prefix,
        OverlayVisibilityMode prefixMode,
        Widget? suffix,
        OverlayVisibilityMode suffixMode,
        CrossAxisAlignment crossAxisAlignment,
        OverlayVisibilityMode clearButtonMode,
        string? clearButtonSemanticLabel,
        TextInputType? keyboardType,
        TextInputActionType? textInputAction,
        TextCapitalization textCapitalization,
        TextStyle? style,
        StrutStyle? strutStyle,
        TextAlign textAlign,
        TextAlignVertical? textAlignVertical,
        TextDirection? textDirection,
        bool readOnly,
        ToolbarOptions? toolbarOptions,
        bool? showCursor,
        bool autofocus,
        string obscuringCharacter,
        bool obscureText,
        bool? autocorrect,
        SmartDashesType? smartDashesType,
        SmartQuotesType? smartQuotesType,
        bool enableSuggestions,
        int? maxLines,
        int? minLines,
        bool expands,
        int? maxLength,
        MaxLengthEnforcement? maxLengthEnforcement,
        Action<string>? onChanged,
        Action? onEditingComplete,
        Action<string>? onSubmitted,
        Action<PointerDownEvent>? onTapOutside,
        Action<PointerUpEvent>? onTapUpOutside,
        IReadOnlyList<TextInputFormatter>? inputFormatters,
        bool enabled,
        double cursorWidth,
        double? cursorHeight,
        Radius? cursorRadius,
        bool cursorOpacityAnimates,
        Color? cursorColor,
        BoxHeightStyle? selectionHeightStyle,
        BoxWidthStyle? selectionWidthStyle,
        Brightness? keyboardAppearance,
        EdgeInsets? scrollPadding,
        DragStartBehavior dragStartBehavior,
        bool? enableInteractiveSelection,
        bool? selectAllOnFocus,
        TextSelectionControls? selectionControls,
        Action? onTap,
        ScrollController? scrollController,
        ScrollPhysics? scrollPhysics,
        IReadOnlyList<string>? autofillHints,
        ContentInsertionConfiguration? contentInsertionConfiguration,
        Clip clipBehavior,
        string? restorationId,
        bool scribbleEnabled,
        bool stylusHandwritingEnabled,
        bool enableIMEPersonalizedLearning,
        bool? enableInlinePrediction,
        EditableTextContextMenuBuilder? contextMenuBuilder,
        SpellCheckConfiguration? spellCheckConfiguration,
        TextMagnifierConfiguration? magnifierConfiguration,
        Key? key) : base(key)
    {
        Validate(
            obscuringCharacter,
            maxLines,
            minLines,
            expands,
            obscureText,
            maxLength,
            textInputAction,
            keyboardType);
        GroupId = groupId ?? typeof(EditableText);
        Controller = controller;
        FocusNode = focusNode;
        UndoController = undoController;
        Decoration = borderless ? decoration : decoration ?? DefaultRoundedBorderDecoration;
        Padding = padding ?? EdgeInsetsGeometry.All(7.0);
        Placeholder = placeholder;
        PlaceholderStyle = placeholderStyle ?? DefaultPlaceholderStyle;
        Prefix = prefix;
        PrefixMode = prefixMode;
        Suffix = suffix;
        SuffixMode = suffixMode;
        CrossAxisAlignment = crossAxisAlignment;
        ClearButtonMode = clearButtonMode;
        ClearButtonSemanticLabel = clearButtonSemanticLabel;
        KeyboardType = keyboardType ?? (maxLines == 1 ? TextInputType.Text : TextInputType.Multiline);
        TextInputAction = textInputAction;
        TextCapitalization = textCapitalization;
        Style = style;
        StrutStyle = strutStyle;
        TextAlign = textAlign;
        TextAlignVertical = textAlignVertical;
        TextDirection = textDirection;
        ReadOnly = readOnly;
        ToolbarOptions = toolbarOptions;
        ShowCursor = showCursor;
        Autofocus = autofocus;
        ObscuringCharacter = obscuringCharacter;
        ObscureText = obscureText;
        Autocorrect = autocorrect;
        SmartDashesType = smartDashesType ?? (obscureText
            ? global::Plumix.UI.SmartDashesType.Disabled
            : global::Plumix.UI.SmartDashesType.Enabled);
        SmartQuotesType = smartQuotesType ?? (obscureText
            ? global::Plumix.UI.SmartQuotesType.Disabled
            : global::Plumix.UI.SmartQuotesType.Enabled);
        EnableSuggestions = enableSuggestions;
        MaxLines = maxLines;
        MinLines = minLines;
        Expands = expands;
        MaxLength = maxLength;
        MaxLengthEnforcement = maxLengthEnforcement;
        OnChanged = onChanged;
        OnEditingComplete = onEditingComplete;
        OnSubmitted = onSubmitted;
        OnTapOutside = onTapOutside;
        OnTapUpOutside = onTapUpOutside;
        InputFormatters = inputFormatters;
        Enabled = enabled;
        CursorWidth = cursorWidth;
        CursorHeight = cursorHeight;
        CursorRadius = cursorRadius ?? Radius.Circular(2.0);
        CursorOpacityAnimates = cursorOpacityAnimates;
        CursorColor = cursorColor;
        SelectionHeightStyle = selectionHeightStyle;
        SelectionWidthStyle = selectionWidthStyle;
        KeyboardAppearance = keyboardAppearance;
        ScrollPadding = scrollPadding ?? EdgeInsets.All(20.0);
        DragStartBehavior = dragStartBehavior;
        EnableInteractiveSelection = enableInteractiveSelection ?? (!readOnly || !obscureText);
        SelectAllOnFocus = selectAllOnFocus;
        SelectionControls = selectionControls;
        OnTap = onTap;
        ScrollController = scrollController;
        ScrollPhysics = scrollPhysics;
        AutofillHints = autofillHints ?? [];
        ContentInsertionConfiguration = contentInsertionConfiguration;
        ClipBehavior = clipBehavior;
        RestorationId = restorationId;
        ScribbleEnabled = scribbleEnabled;
        StylusHandwritingEnabled = stylusHandwritingEnabled;
        EnableIMEPersonalizedLearning = enableIMEPersonalizedLearning;
        EnableInlinePrediction = enableInlinePrediction;
        ContextMenuBuilder = contextMenuBuilder ?? DefaultContextMenuBuilder;
        SpellCheckConfiguration = spellCheckConfiguration;
        MagnifierConfiguration = magnifierConfiguration;
    }

    public object GroupId { get; }
    public TextEditingController? Controller { get; }
    public FocusNode? FocusNode { get; }
    public UndoHistoryController? UndoController { get; }
    public BoxDecoration? Decoration { get; }
    public EdgeInsetsGeometry Padding { get; }
    public string? Placeholder { get; }
    public TextStyle PlaceholderStyle { get; }
    public Widget? Prefix { get; }
    public OverlayVisibilityMode PrefixMode { get; }
    public Widget? Suffix { get; }
    public OverlayVisibilityMode SuffixMode { get; }
    public CrossAxisAlignment CrossAxisAlignment { get; }
    public OverlayVisibilityMode ClearButtonMode { get; }
    public string? ClearButtonSemanticLabel { get; }
    public TextInputType KeyboardType { get; }
    public TextInputActionType? TextInputAction { get; }
    public TextCapitalization TextCapitalization { get; }
    public TextStyle? Style { get; }
    public StrutStyle? StrutStyle { get; }
    public TextAlign TextAlign { get; }
    public TextAlignVertical? TextAlignVertical { get; }
    public TextDirection? TextDirection { get; }
    public bool ReadOnly { get; }
    public ToolbarOptions? ToolbarOptions { get; }
    public bool? ShowCursor { get; }
    public bool Autofocus { get; }
    public string ObscuringCharacter { get; }
    public bool ObscureText { get; }
    public bool? Autocorrect { get; }
    public SmartDashesType SmartDashesType { get; }
    public SmartQuotesType SmartQuotesType { get; }
    public bool EnableSuggestions { get; }
    public int? MaxLines { get; }
    public int? MinLines { get; }
    public bool Expands { get; }
    public int? MaxLength { get; }
    public MaxLengthEnforcement? MaxLengthEnforcement { get; }
    public Action<string>? OnChanged { get; }
    public Action? OnEditingComplete { get; }
    public Action<string>? OnSubmitted { get; }
    public Action<PointerDownEvent>? OnTapOutside { get; }
    public Action<PointerUpEvent>? OnTapUpOutside { get; }
    public IReadOnlyList<TextInputFormatter>? InputFormatters { get; }
    public bool Enabled { get; }
    public double CursorWidth { get; }
    public double? CursorHeight { get; }
    public Radius CursorRadius { get; }
    public bool CursorOpacityAnimates { get; }
    public Color? CursorColor { get; }
    public BoxHeightStyle? SelectionHeightStyle { get; }
    public BoxWidthStyle? SelectionWidthStyle { get; }
    public Brightness? KeyboardAppearance { get; }
    public EdgeInsets ScrollPadding { get; }
    public DragStartBehavior DragStartBehavior { get; }
    public bool EnableInteractiveSelection { get; }
    public bool SelectionEnabled => EnableInteractiveSelection;
    public bool? SelectAllOnFocus { get; }
    public TextSelectionControls? SelectionControls { get; }
    public Action? OnTap { get; }
    public ScrollController? ScrollController { get; }
    public ScrollPhysics? ScrollPhysics { get; }
    public IReadOnlyList<string>? AutofillHints { get; }
    public ContentInsertionConfiguration? ContentInsertionConfiguration { get; }
    public Clip ClipBehavior { get; }
    public string? RestorationId { get; }
    public bool ScribbleEnabled { get; }
    public bool StylusHandwritingEnabled { get; }
    public bool EnableIMEPersonalizedLearning { get; }
    public bool? EnableInlinePrediction { get; }
    public EditableTextContextMenuBuilder? ContextMenuBuilder { get; }
    public SpellCheckConfiguration? SpellCheckConfiguration { get; }
    public TextMagnifierConfiguration? MagnifierConfiguration { get; }

    public static TextStyle CupertinoMisspelledTextStyle { get; } = new(
        Decoration: global::Plumix.UI.TextDecoration.Underline,
        DecorationColor: CupertinoColors.SystemRed,
        DecorationStyle: global::Plumix.UI.TextDecorationStyle.Dotted);

    public static Color KMisspelledSelectionColor { get; } = new Color(0x62FF9699);

    public static Widget DefaultSpellCheckSuggestionsToolbarBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        return CupertinoSpellCheckSuggestionsToolbar.EditableText(editableTextState);
    }

    public static SpellCheckConfiguration InferIOSSpellCheckConfiguration(SpellCheckConfiguration? configuration)
    {
        if (configuration is null || !configuration.SpellCheckEnabled)
        {
            return SpellCheckConfiguration.Disabled;
        }

        return configuration.CopyWith(
            misspelledTextStyle: configuration.MisspelledTextStyle ?? CupertinoMisspelledTextStyle,
            misspelledSelectionColor: configuration.MisspelledSelectionColor ?? KMisspelledSelectionColor,
            spellCheckSuggestionsToolbarBuilder: configuration.SpellCheckSuggestionsToolbarBuilder
                                                    ?? DefaultSpellCheckSuggestionsToolbarBuilder);
    }

    public override State CreateState() => new CupertinoTextFieldState();

    /// <inheritdoc />
    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        object nullValue = DiagnosticsDefaults.NullValue;
        properties.Add(new DiagnosticsProperty<TextEditingController>(
            "controller", Controller, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<FocusNode>("focusNode", FocusNode, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<UndoHistoryController>(
            "undoController", UndoController, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<BoxDecoration>("decoration", Decoration));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry>("padding", Padding));
        properties.Add(new StringProperty("placeholder", Placeholder));
        properties.Add(new DiagnosticsProperty<TextStyle>("placeholderStyle", PlaceholderStyle));
        properties.Add(new DiagnosticsProperty<OverlayVisibilityMode?>("prefix", Prefix is null ? null : PrefixMode));
        properties.Add(new DiagnosticsProperty<OverlayVisibilityMode?>("suffix", Suffix is null ? null : SuffixMode));
        properties.Add(new DiagnosticsProperty<OverlayVisibilityMode>("clearButtonMode", ClearButtonMode));
        properties.Add(new DiagnosticsProperty<string>("clearButtonSemanticLabel", ClearButtonSemanticLabel));
        properties.Add(new DiagnosticsProperty<TextInputType>(
            "keyboardType", KeyboardType, defaultValue: TextInputType.Text));
        properties.Add(new DiagnosticsProperty<TextStyle>("style", Style, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<bool>("autofocus", Autofocus, defaultValue: false));
        properties.Add(new DiagnosticsProperty<string>(
            "obscuringCharacter", ObscuringCharacter, defaultValue: "•"));
        properties.Add(new DiagnosticsProperty<bool>("obscureText", ObscureText, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool?>("autocorrect", Autocorrect, defaultValue: nullValue));
        properties.Add(new EnumProperty<SmartDashesType>(
            "smartDashesType",
            SmartDashesType,
            defaultValue: ObscureText
                ? global::Plumix.UI.SmartDashesType.Disabled
                : global::Plumix.UI.SmartDashesType.Enabled));
        properties.Add(new EnumProperty<SmartQuotesType>(
            "smartQuotesType",
            SmartQuotesType,
            defaultValue: ObscureText
                ? global::Plumix.UI.SmartQuotesType.Disabled
                : global::Plumix.UI.SmartQuotesType.Enabled));
        properties.Add(new DiagnosticsProperty<bool>("enableSuggestions", EnableSuggestions, defaultValue: true));
        properties.Add(new IntProperty("maxLines", MaxLines, defaultValue: 1));
        properties.Add(new IntProperty("minLines", MinLines, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<bool>("expands", Expands, defaultValue: false));
        properties.Add(new IntProperty("maxLength", MaxLength, defaultValue: nullValue));
        properties.Add(new EnumProperty<MaxLengthEnforcement>(
            "maxLengthEnforcement", MaxLengthEnforcement, defaultValue: nullValue));
        properties.Add(new DoubleProperty("cursorWidth", CursorWidth, defaultValue: 2.0));
        properties.Add(new DoubleProperty("cursorHeight", CursorHeight, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<Radius>("cursorRadius", CursorRadius, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<bool>(
            "cursorOpacityAnimates", CursorOpacityAnimates, defaultValue: true));
        properties.Add(CupertinoColors.CreateCupertinoColorProperty(
            "cursorColor", CursorColor, defaultValue: nullValue));
        properties.Add(new FlagProperty(
            "selectionEnabled", value: SelectionEnabled, defaultValue: true, ifFalse: "selection disabled"));
        properties.Add(new DiagnosticsProperty<TextSelectionControls>(
            "selectionControls", SelectionControls, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<ScrollController>(
            "scrollController", ScrollController, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<ScrollPhysics>(
            "scrollPhysics", ScrollPhysics, defaultValue: nullValue));
        properties.Add(new EnumProperty<TextAlign>("textAlign", TextAlign, defaultValue: UI.TextAlign.Start));
        properties.Add(new DiagnosticsProperty<TextAlignVertical?>(
            "textAlignVertical", TextAlignVertical, defaultValue: nullValue));
        properties.Add(new EnumProperty<TextDirection>("textDirection", TextDirection, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.HardEdge));
        properties.Add(new DiagnosticsProperty<bool>("scribbleEnabled", ScribbleEnabled, defaultValue: true));
        properties.Add(new DiagnosticsProperty<bool>(
            "stylusHandwritingEnabled",
            StylusHandwritingEnabled,
            defaultValue: EditableText.DefaultStylusHandwritingEnabled));
        properties.Add(new DiagnosticsProperty<bool>(
            "enableIMEPersonalizedLearning", EnableIMEPersonalizedLearning, defaultValue: true));
        properties.Add(new DiagnosticsProperty<bool?>(
            "enableInlinePrediction", EnableInlinePrediction, defaultValue: nullValue));
        properties.Add(new DiagnosticsProperty<SpellCheckConfiguration>(
            "spellCheckConfiguration", SpellCheckConfiguration, defaultValue: nullValue));
        // Null stands for Dart's `kDefaultContentInsertionMimeTypes`, the default that is not printed.
        IReadOnlyList<string>? mimeTypes = ContentInsertionConfiguration?.AllowedMimeTypes;
        properties.Add(new DiagnosticsProperty<IReadOnlyList<string>>(
            "contentCommitMimeTypes", mimeTypes, defaultValue: nullValue));
    }

    private static Widget DefaultContextMenuBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        if (SystemContextMenu.IsSupportedByField(editableTextState))
        {
            return SystemContextMenu.EditableText(editableTextState);
        }

        return CupertinoAdaptiveTextSelectionToolbar.EditableText(editableTextState);
    }

    internal static TextMagnifierConfiguration IosMagnifierConfiguration { get; } = new(
        (context, controller, info) => PlatformDefaults.TargetPlatform is TargetPlatform.Android or TargetPlatform.IOS
            ? new CupertinoTextMagnifier(controller, info)
            : null);

    private static void Validate(
        string obscuringCharacter,
        int? maxLines,
        int? minLines,
        bool expands,
        bool obscureText,
        int? maxLength,
        TextInputActionType? textInputAction,
        TextInputType? keyboardType)
    {
        if (string.IsNullOrEmpty(obscuringCharacter) || obscuringCharacter.Length != 1)
        {
            throw new ArgumentException("obscuringCharacter must contain exactly one UTF-16 character.",
                nameof(obscuringCharacter));
        }
        if (maxLines.HasValue && maxLines.Value <= 0) throw new ArgumentOutOfRangeException(nameof(maxLines));
        if (minLines.HasValue && minLines.Value <= 0) throw new ArgumentOutOfRangeException(nameof(minLines));
        if (maxLines.HasValue && minLines.HasValue && maxLines.Value < minLines.Value)
        {
            throw new ArgumentException("minLines can't be greater than maxLines.", nameof(minLines));
        }
        if (expands && (maxLines.HasValue || minLines.HasValue))
        {
            throw new ArgumentException("minLines and maxLines must be null when expands is true.", nameof(expands));
        }
        if (obscureText && maxLines != 1)
        {
            throw new ArgumentException("Obscured fields cannot be multiline.", nameof(obscureText));
        }
        if (maxLength.HasValue && maxLength.Value <= 0) throw new ArgumentOutOfRangeException(nameof(maxLength));
        if (textInputAction == TextInputActionType.Newline
            && maxLines != 1
            && keyboardType == TextInputType.Text)
        {
            throw new ArgumentException(
                "Use keyboardType TextInputType.multiline when using TextInputAction.newline on a multiline field.",
                nameof(textInputAction));
        }
    }
}

/// <summary>Dart's <c>_CupertinoTextFieldState</c>.</summary>
/// <remarks>
/// Dart mixes in <c>AutomaticKeepAliveClientMixin</c> next to <c>RestorationMixin</c>; C# has one base class,
/// so the keep-alive half is <see cref="WantKeepAlive"/>, <see cref="UpdateKeepAlive"/> and the handle.
/// </remarks>
internal sealed class CupertinoTextFieldState
    : RestorationState<CupertinoTextField>, ITextSelectionGestureDetectorBuilderDelegate, IAutofillClient
{
    private const int IosHorizontalCursorOffsetPixels = -2;

    private readonly AutomaticKeepAliveClient _keepAlive = new();

    internal GlobalKey ClearGlobalKey { get; } = new LabeledGlobalKey<State>(null);

    private RestorableTextEditingController? _controller;

    private TextEditingController EffectiveController => Widget.Controller ?? _controller!.Value;

    private FocusNode? _focusNode;

    private FocusNode EffectiveFocusNode => Widget.FocusNode ?? (_focusNode ??= new FocusNode());

    private MaxLengthEnforcement EffectiveMaxLengthEnforcement =>
        Widget.MaxLengthEnforcement ?? LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement();

    private bool _showSelectionHandles;

    private CupertinoTextFieldSelectionGestureDetectorBuilder _selectionGestureDetectorBuilder = null!;

    // API for TextSelectionGestureDetectorBuilderDelegate.
    public bool ForcePressEnabled => true;

    public GlobalKey<EditableText.EditableTextState> EditableTextKey { get; } =
        new LabeledGlobalKey<EditableText.EditableTextState>(null);

    public bool SelectionEnabled => Widget.SelectionEnabled;
    // End of API for TextSelectionGestureDetectorBuilderDelegate.

    public override void InitState()
    {
        base.InitState();
        _selectionGestureDetectorBuilder = new CupertinoTextFieldSelectionGestureDetectorBuilder(this);
        if (Widget.Controller is null)
        {
            CreateLocalController();
        }

        EffectiveFocusNode.CanRequestFocus = Widget.Enabled;
        EffectiveFocusNode.AddListener(HandleFocusChanged);
    }

    public override void DidUpdateWidget(CupertinoTextField oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (Widget.Controller is null && oldWidget.Controller is not null)
        {
            CreateLocalController(oldWidget.Controller.Value);
        }
        else if (Widget.Controller is not null && oldWidget.Controller is null)
        {
            UnregisterFromRestoration(_controller!);
            _controller!.Dispose();
            _controller = null;
        }

        if (!ReferenceEquals(Widget.FocusNode, oldWidget.FocusNode))
        {
            (oldWidget.FocusNode ?? _focusNode)?.RemoveListener(HandleFocusChanged);
            (Widget.FocusNode ?? _focusNode)?.AddListener(HandleFocusChanged);
        }

        EffectiveFocusNode.CanRequestFocus = Widget.Enabled;
    }

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        if (_controller is not null)
        {
            RegisterController();
        }
    }

    private void RegisterController()
    {
        DebugAssertions.Assert(_controller is not null);
        RegisterForRestoration(_controller!, "controller");
        _controller!.Value.AddListener(UpdateKeepAlive);
    }

    private void CreateLocalController(TextEditingValue? value = null)
    {
        DebugAssertions.Assert(_controller is null);
        _controller = value is null
            ? new RestorableTextEditingController()
            : RestorableTextEditingController.FromValue(value.Value);
        if (!RestorePending)
        {
            RegisterController();
        }
    }

    protected override string? RestorationId => Widget.RestorationId;

    public override void Deactivate()
    {
        _keepAlive.Release();
        base.Deactivate();
    }

    public override void Dispose()
    {
        EffectiveFocusNode.RemoveListener(HandleFocusChanged);
        _focusNode?.Dispose();
        _controller?.Dispose();
        base.Dispose();
    }

    private EditableText.EditableTextState EditableTextState => EditableTextKey.CurrentState!;

    internal void RequestKeyboard() => EditableTextState.RequestKeyboard();

    private void HandleFocusChanged()
    {
        SetState(() =>
        {
            // Rebuild the widget on focus change to show/hide the text selection
            // highlight.
        });
    }

    private bool ShouldShowSelectionHandles(SelectionChangedCause? cause)
    {
        // When the text field is activated by something that doesn't trigger the
        // selection toolbar, we shouldn't show the handles either.
        if (!_selectionGestureDetectorBuilder.ShouldShowSelectionToolbar
            || !_selectionGestureDetectorBuilder.ShouldShowSelectionHandles)
        {
            return false;
        }

        // On iOS, we don't show handles when the selection is collapsed.
        if (EffectiveController.Selection.IsCollapsed)
        {
            return false;
        }

        if (cause == SelectionChangedCause.Keyboard)
        {
            return false;
        }

        if (cause == SelectionChangedCause.StylusHandwriting)
        {
            return true;
        }

        return EffectiveController.Text.Length > 0;
    }

    private void HandleSelectionChanged(TextSelection selection, SelectionChangedCause? cause)
    {
        bool willShowSelectionHandles = ShouldShowSelectionHandles(cause);
        if (willShowSelectionHandles != _showSelectionHandles)
        {
            SetState(() => _showSelectionHandles = willShowSelectionHandles);
        }

        // Every platform brings the extent of a long press into view.
        if (cause == SelectionChangedCause.LongPress)
        {
            EditableTextState.BringIntoView(selection.Extent);
        }

        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.MacOS:
            case TargetPlatform.Linux:
            case TargetPlatform.Windows:
                if (cause == SelectionChangedCause.Drag)
                {
                    EditableTextState.HideToolbar();
                }

                break;
        }
    }

    private bool WantKeepAlive => _controller is not null && _controller.Value.Text.Length > 0;

    private void UpdateKeepAlive()
    {
        if (WantKeepAlive)
        {
            _keepAlive.Ensure(Context);
        }
        else
        {
            _keepAlive.Release();
        }
    }

    private static bool ShouldShowAttachment(OverlayVisibilityMode attachment, bool hasText) => attachment switch
    {
        OverlayVisibilityMode.Never => false,
        OverlayVisibilityMode.Always => true,
        OverlayVisibilityMode.Editing => hasText,
        _ => !hasText,
    };

    // True if any surrounding decoration widgets will be shown.
    private bool HasDecoration =>
        Widget.Placeholder is not null
        || Widget.ClearButtonMode != OverlayVisibilityMode.Never
        || Widget.Prefix is not null
        || Widget.Suffix is not null;

    // Provide default behavior if widget.textAlignVertical is not set.
    // CupertinoTextField has top alignment by default, unless it has decoration
    // like a prefix or suffix, in which case it's aligned to the center.
    private TextAlignVertical TextAlignVertical =>
        Widget.TextAlignVertical
        ?? (HasDecoration
            ? Plumix.Rendering.TextAlignVertical.Center
            : Plumix.Rendering.TextAlignVertical.Top);

    private void OnClearButtonTapped()
    {
        bool hadText = EffectiveController.Text.Length > 0;
        EffectiveController.Clear();
        if (hadText)
        {
            // Tapping the clear button is also considered a "user initiated" change
            // (instead of a programmatical one), so call `onChanged` if the text
            // changed as a result.
            Widget.OnChanged?.Invoke(EffectiveController.Text);
        }
    }

    private Widget BuildClearButton()
    {
        string clearLabel = Widget.ClearButtonSemanticLabel
                            ?? CupertinoLocalizations.Of(Context).ClearButtonLabel;

        return new Semantics(
            button: true,
            label: clearLabel,
            child: new GestureDetector(
                key: ClearGlobalKey,
                onTap: Widget.Enabled ? OnClearButtonTapped : null,
                child: new Padding(
                    EdgeInsets.Symmetric(horizontal: 6.0),
                    new Icon(
                        CupertinoIcons.ClearThickCircled,
                        size: 18.0,
                        color: CupertinoDynamicColor.Resolve(
                            CupertinoTextField.ClearButtonColor,
                            Context)))));
    }

    private Widget AddTextDependentAttachments(
        Widget editableText,
        TextStyle textStyle,
        TextStyle placeholderStyle)
    {
        // If there are no surrounding widgets, just return the core editable text
        // part.
        if (!HasDecoration)
        {
            return editableText;
        }

        // Otherwise, listen to the current state of the text entry.
        return new ValueListenableBuilder<TextEditingValue>(
            valueListenable: EffectiveController,
            child: editableText,
            builder: (context, text, _) =>
            {
                bool hasText = text.Text.Length > 0;
                string? placeholderText = Widget.Placeholder;
                Widget? placeholder = placeholderText is null
                    ? null
                    // Make the placeholder invisible when hasText is true.
                    : new Visibility(
                        maintainAnimation: true,
                        maintainSize: true,
                        maintainState: true,
                        visible: !hasText,
                        child: new SizedBox(
                            width: double.PositiveInfinity,
                            child: new Padding(
                                Widget.Padding,
                                new Text(
                                    placeholderText,
                                    // This is to make sure the text field is always tall enough
                                    // to accommodate the first line of the placeholder, so the
                                    // text does not shrink vertically as you type (however in
                                    // rare circumstances, the height may still change when
                                    // there's no placeholder text).
                                    maxLines: hasText ? 1 : Widget.MaxLines,
                                    overflow: placeholderStyle.Overflow,
                                    style: placeholderStyle,
                                    textAlign: Widget.TextAlign))));

                Widget? prefixWidget = ShouldShowAttachment(Widget.PrefixMode, hasText) ? Widget.Prefix : null;

                // Show user specified suffix if applicable and fall back to clear button.
                bool showUserSuffix = ShouldShowAttachment(Widget.SuffixMode, hasText);
                bool showClearButton = ShouldShowAttachment(Widget.ClearButtonMode, hasText);
                Widget? suffixWidget = (showUserSuffix, showClearButton) switch
                {
                    (false, false) => null,
                    (true, false) => Widget.Suffix,
                    (true, true) => Widget.Suffix ?? BuildClearButton(),
                    (false, true) => BuildClearButton(),
                };

                var children = new List<Widget>();
                // Insert a prefix at the front if the prefix visibility mode matches
                // the current text state.
                if (prefixWidget is not null)
                {
                    children.Add(prefixWidget);
                }

                // In the middle part, stack the placeholder on top of the main EditableText
                // if needed.
                children.Add(new Expanded(
                    child: new Directionality(
                        Widget.TextDirection ?? Directionality.Of(context),
                        new BaselineAlignedStack(
                            placeholder: placeholder,
                            editableText: editableText,
                            textAlignVertical: TextAlignVertical,
                            editableTextBaseline: textStyle.TextBaseline ?? TextBaseline.Alphabetic,
                            placeholderBaseline: placeholderStyle.TextBaseline ?? TextBaseline.Alphabetic))));
                if (suffixWidget is not null)
                {
                    children.Add(suffixWidget);
                }

                return new Row(crossAxisAlignment: Widget.CrossAxisAlignment, children: children);
            });
    }

    // AutofillClient implementation start.
    public string AutofillId => EditableTextState.AutofillId;

    public void Autofill(TextEditingValue newEditingValue) => EditableTextState.Autofill(newEditingValue);

    public TextInputConfiguration TextInputConfiguration
    {
        get
        {
            IReadOnlyList<string>? autofillHints =
                ReferenceEquals(Widget.AutofillHints, EditableText.AutofillDisabled)
                    ? null
                    : Widget.AutofillHints;
            AutofillConfiguration autofillConfiguration = autofillHints is not null
                ? new AutofillConfiguration(
                    uniqueIdentifier: AutofillId,
                    autofillHints: autofillHints,
                    currentEditingValue: EffectiveController.Value,
                    hintText: Widget.Placeholder)
                : AutofillConfiguration.Disabled;

            return EditableTextState.TextInputConfiguration.CopyWith(
                autofillConfiguration: autofillConfiguration);
        }
    }
    // AutofillClient implementation end.

    public override Widget Build(BuildContext context)
    {
        // Dart's `AutomaticKeepAliveClientMixin.build`.
        if (WantKeepAlive)
        {
            _keepAlive.Ensure(context);
        }

        TextEditingController controller = EffectiveController;

        TextSelectionControls? textSelectionControls = Widget.SelectionControls;
        Action? handleDidGainAccessibilityFocus = null;
        Action? handleDidLoseAccessibilityFocus = null;
#pragma warning disable CS0618
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.Android:
            case TargetPlatform.Fuchsia:
                textSelectionControls ??= CupertinoTextSelectionHandleControls.Instance;
                break;

            case TargetPlatform.Linux:
            case TargetPlatform.MacOS:
            case TargetPlatform.Windows:
                textSelectionControls ??= CupertinoDesktopTextSelectionControls.HandleControls;
                handleDidGainAccessibilityFocus = () =>
                {
                    // Automatically activate the TextField when it receives accessibility focus.
                    if (!EffectiveFocusNode.HasFocus && EffectiveFocusNode.CanRequestFocus)
                    {
                        EffectiveFocusNode.RequestFocus();
                    }
                };
                handleDidLoseAccessibilityFocus = () => EffectiveFocusNode.Unfocus();
                break;
        }
#pragma warning restore CS0618

        bool enabled = Widget.Enabled;
        var cursorOffset = new Offset(
            IosHorizontalCursorOffsetPixels / MediaQuery.DevicePixelRatioOf(context),
            0.0);
        List<TextInputFormatter> formatters = [.. Widget.InputFormatters ?? []];
        if (Widget.MaxLength is not null)
        {
            formatters.Add(new LengthLimitingTextInputFormatter(
                Widget.MaxLength,
                maxLengthEnforcement: EffectiveMaxLengthEnforcement));
        }

        CupertinoThemeData themeData = CupertinoTheme.Of(context);

        TextStyle? resolvedStyle = Widget.Style?.CopyWith(
            color: CupertinoDynamicColor.MaybeResolve(Widget.Style.Color, context),
            backgroundColor: CupertinoDynamicColor.MaybeResolve(Widget.Style.BackgroundColor, context));

        TextStyle textStyle = themeData.TextTheme.TextStyle.Merge(resolvedStyle);

        TextStyle resolvedPlaceholderStyle = Widget.PlaceholderStyle.CopyWith(
            color: CupertinoDynamicColor.MaybeResolve(Widget.PlaceholderStyle.Color, context),
            backgroundColor: CupertinoDynamicColor.MaybeResolve(
                Widget.PlaceholderStyle.BackgroundColor,
                context));

        TextStyle placeholderStyle = textStyle.Merge(resolvedPlaceholderStyle);

        Brightness keyboardAppearance = Widget.KeyboardAppearance ?? CupertinoTheme.BrightnessOf(context);
        Color cursorColor = CupertinoDynamicColor.MaybeResolve(
                                Widget.CursorColor ?? DefaultSelectionStyle.Of(context).CursorColor,
                                context)
                            ?? themeData.PrimaryColor;

        Color disabledColor = CupertinoDynamicColor.Resolve(CupertinoTextField.DisabledBackground, context);

        Color? decorationColor = CupertinoDynamicColor.MaybeResolve(Widget.Decoration?.Color, context);

        // Dart casts with `border as Border?`, which throws for any other BoxBorder; such a border is
        // kept unresolved here.
        Border? resolvedBorder = null;
        if (Widget.Decoration?.Border is Border border)
        {
            BorderSide ResolveBorderSide(BorderSide side) => side == BorderSide.None
                ? side
                : side.CopyWith(color: CupertinoDynamicColor.Resolve(side.Color, context));

            resolvedBorder = new Border(
                top: ResolveBorderSide(border.Top),
                left: ResolveBorderSide(border.Left),
                bottom: ResolveBorderSide(border.Bottom),
                right: ResolveBorderSide(border.Right));
        }

        // Use the default disabled color only if the box decoration was not set.
        BoxDecoration? effectiveDecoration = Widget.Decoration?.CopyWith(
            border: resolvedBorder,
            color: enabled
                ? decorationColor
                : Equals(Widget.Decoration, CupertinoTextField.DefaultRoundedBorderDecoration)
                    ? disabledColor
                    : Widget.Decoration.Color);

        Color selectionColor = CupertinoDynamicColor.MaybeResolve(
                                   DefaultSelectionStyle.Of(context).SelectionColor,
                                   context)
                               ?? CupertinoTheme.Of(context).PrimaryColor.WithOpacity(0.2);

        // Set configuration as disabled if not otherwise specified. If specified,
        // ensure that configuration uses Cupertino text style for misspelled words
        // unless a custom style is specified.
        SpellCheckConfiguration spellCheckConfiguration =
            CupertinoTextField.InferIOSSpellCheckConfiguration(Widget.SpellCheckConfiguration);

        Widget paddedEditable = new Padding(
            Widget.Padding,
            new RepaintBoundary(
                child: new UnmanagedRestorationScope(
                    bucket: Bucket,
                    child: new EditableText(
                        key: EditableTextKey,
                        controller: controller,
                        undoController: Widget.UndoController,
                        readOnly: Widget.ReadOnly || !enabled,
                        toolbarOptions: Widget.ToolbarOptions,
                        showCursor: Widget.ShowCursor,
                        showSelectionHandles: _showSelectionHandles,
                        focusNode: EffectiveFocusNode,
                        keyboardType: Widget.KeyboardType,
                        textInputAction: Widget.TextInputAction,
                        textCapitalization: Widget.TextCapitalization,
                        style: textStyle,
                        strutStyle: Widget.StrutStyle,
                        textAlign: Widget.TextAlign,
                        textDirection: Widget.TextDirection,
                        autofocus: Widget.Autofocus,
                        obscuringCharacter: Widget.ObscuringCharacter,
                        obscureText: Widget.ObscureText,
                        autocorrect: Widget.Autocorrect,
                        smartDashesType: Widget.SmartDashesType,
                        smartQuotesType: Widget.SmartQuotesType,
                        enableSuggestions: Widget.EnableSuggestions,
                        maxLines: Widget.MaxLines,
                        minLines: Widget.MinLines,
                        expands: Widget.Expands,
                        magnifierConfiguration: Widget.MagnifierConfiguration
                                                ?? CupertinoTextField.IosMagnifierConfiguration,
                        // Only show the selection highlight when the text field is focused.
                        selectionColor: EffectiveFocusNode.HasFocus ? selectionColor : null,
                        selectionControls: Widget.SelectionEnabled ? textSelectionControls : null,
                        groupId: Widget.GroupId,
                        onChanged: Widget.OnChanged,
                        onSelectionChanged: HandleSelectionChanged,
                        onEditingComplete: Widget.OnEditingComplete,
                        onSubmitted: Widget.OnSubmitted,
                        onTapOutside: Widget.OnTapOutside,
                        inputFormatters: formatters,
                        rendererIgnoresPointer: true,
                        cursorWidth: Widget.CursorWidth,
                        cursorHeight: Widget.CursorHeight,
                        cursorRadius: Widget.CursorRadius,
                        cursorColor: cursorColor,
                        cursorOpacityAnimates: Widget.CursorOpacityAnimates,
                        cursorOffset: cursorOffset,
                        paintCursorAboveText: true,
                        autocorrectionTextRectColor: selectionColor,
                        backgroundCursorColor: CupertinoDynamicColor.Resolve(
                            CupertinoColors.InactiveGray,
                            context),
                        selectionHeightStyle: Widget.SelectionHeightStyle,
                        selectionWidthStyle: Widget.SelectionWidthStyle,
                        scrollPadding: Widget.ScrollPadding,
                        keyboardAppearance: keyboardAppearance,
                        dragStartBehavior: Widget.DragStartBehavior,
                        scrollController: Widget.ScrollController,
                        scrollPhysics: Widget.ScrollPhysics,
                        enableInteractiveSelection: Widget.EnableInteractiveSelection,
                        selectAllOnFocus: Widget.SelectAllOnFocus,
                        autofillClient: this,
                        clipBehavior: Widget.ClipBehavior,
                        restorationId: "editable",
                        scribbleEnabled: Widget.ScribbleEnabled,
                        stylusHandwritingEnabled: Widget.StylusHandwritingEnabled,
                        enableIMEPersonalizedLearning: Widget.EnableIMEPersonalizedLearning,
                        enableInlinePrediction: Widget.EnableInlinePrediction,
                        contentInsertionConfiguration: Widget.ContentInsertionConfiguration,
                        contextMenuBuilder: Widget.ContextMenuBuilder,
                        spellCheckConfiguration: spellCheckConfiguration))));

        return new Semantics(
            enabled: enabled,
            onTap: !enabled || Widget.ReadOnly
                ? null
                : () =>
                {
                    if (!controller.Selection.IsValid)
                    {
                        controller.Selection = TextSelection.Collapsed(controller.Text.Length);
                    }

                    RequestKeyboard();
                },
            onDidGainAccessibilityFocus: handleDidGainAccessibilityFocus,
            onDidLoseAccessibilityFocus: handleDidLoseAccessibilityFocus,
            onFocus: enabled
                ? () =>
                {
                    DebugAssertions.Assert(
                        EffectiveFocusNode.CanRequestFocus,
                        "Received SemanticsAction.focus from the engine. However, the FocusNode "
                        + "of this text field cannot gain focus. This likely indicates a bug. "
                        + "If this text field cannot be focused (e.g. because it is not "
                        + "enabled), then its corresponding semantics node must be configured "
                        + "such that the assistive technology cannot request focus on it.");

                    if (EffectiveFocusNode.CanRequestFocus && !EffectiveFocusNode.HasFocus)
                    {
                        EffectiveFocusNode.RequestFocus();
                    }
                    else if (!Widget.ReadOnly)
                    {
                        // If the platform requested focus, that means that previously the
                        // platform believed that the text field did not have focus (even
                        // though Flutter's widget system believed otherwise). This likely
                        // means that the on-screen keyboard is hidden, or more generally,
                        // there is no current editing session in this field. To correct
                        // that, keyboard must be requested.
                        RequestKeyboard();
                    }
                }
                : null,
            child: new TextFieldTapRegion(
                child: new IgnorePointer(
                    ignoring: !enabled,
                    child: new Container(
                        decoration: effectiveDecoration,
                        color: !enabled && effectiveDecoration is null ? disabledColor : null,
                        child: _selectionGestureDetectorBuilder.BuildGestureDetector(
                            behavior: HitTestBehavior.Translucent,
                            child: new Align(
                                alignment: new Alignment(-1.0, TextAlignVertical.Y),
                                widthFactor: 1.0,
                                heightFactor: 1.0,
                                child: AddTextDependentAttachments(
                                    paddedEditable,
                                    textStyle,
                                    placeholderStyle)))))));
    }
}

/// <summary>Dart's <c>_BaselineAlignedStackSlot</c>.</summary>
internal enum BaselineAlignedStackSlot
{
    Placeholder,
    EditableText,
}

/// <summary>Dart's <c>_BaselineAlignedStack</c>.</summary>
internal sealed class BaselineAlignedStack : SlottedMultiChildRenderObjectWidget<BaselineAlignedStackSlot>
{
    private static readonly IReadOnlyList<BaselineAlignedStackSlot> AllSlots =
        [BaselineAlignedStackSlot.Placeholder, BaselineAlignedStackSlot.EditableText];

    public BaselineAlignedStack(
        TextBaseline editableTextBaseline,
        TextBaseline placeholderBaseline,
        TextAlignVertical textAlignVertical,
        Widget editableText,
        Widget? placeholder = null)
    {
        EditableTextBaseline = editableTextBaseline;
        PlaceholderBaseline = placeholderBaseline;
        TextAlignVertical = textAlignVertical;
        EditableText = editableText;
        Placeholder = placeholder;
    }

    public TextBaseline EditableTextBaseline { get; }

    public TextBaseline PlaceholderBaseline { get; }

    public TextAlignVertical TextAlignVertical { get; }

    public Widget EditableText { get; }

    public Widget? Placeholder { get; }

    public override IReadOnlyList<BaselineAlignedStackSlot> Slots => AllSlots;

    public override Widget? ChildForSlot(BaselineAlignedStackSlot slot) => slot switch
    {
        BaselineAlignedStackSlot.Placeholder => Placeholder,
        _ => EditableText,
    };

    public override RenderObject CreateRenderObject(BuildContext context) => new RenderBaselineAlignedStack(
        textAlignVertical: TextAlignVertical,
        editableTextBaseline: EditableTextBaseline,
        placeholderBaseline: PlaceholderBaseline);

    public override void UpdateRenderObject(BuildContext context, RenderObject renderObject)
    {
        var stack = (RenderBaselineAlignedStack)renderObject;
        stack.TextAlignVertical = TextAlignVertical;
        stack.EditableTextBaseline = EditableTextBaseline;
        stack.PlaceholderBaseline = PlaceholderBaseline;
    }
}

/// <summary>Dart's <c>_BaselineAlignedStackParentData</c>.</summary>
internal sealed class BaselineAlignedStackParentData : ContainerBoxParentData<RenderBox>
{
}

/// <summary>Dart's <c>_RenderBaselineAlignedStack</c>.</summary>
/// <remarks>Dart mixes in <c>SlottedContainerRenderObjectMixin</c>; its slot map is spelled out here.</remarks>
internal sealed class RenderBaselineAlignedStack : RenderBox, ISlottedRenderObjectContainer
{
    private readonly Dictionary<BaselineAlignedStackSlot, RenderBox> _slotToChild = [];

    private TextAlignVertical _textAlignVertical;
    private TextBaseline _editableTextBaseline;
    private TextBaseline _placeholderBaseline;

    public RenderBaselineAlignedStack(
        TextAlignVertical textAlignVertical,
        TextBaseline editableTextBaseline,
        TextBaseline placeholderBaseline)
    {
        _textAlignVertical = textAlignVertical;
        _editableTextBaseline = editableTextBaseline;
        _placeholderBaseline = placeholderBaseline;
    }

    public TextAlignVertical TextAlignVertical
    {
        get => _textAlignVertical;
        set
        {
            if (_textAlignVertical == value)
            {
                return;
            }

            _textAlignVertical = value;
            MarkNeedsLayout();
        }
    }

    public TextBaseline EditableTextBaseline
    {
        get => _editableTextBaseline;
        set
        {
            if (_editableTextBaseline == value)
            {
                return;
            }

            _editableTextBaseline = value;
            MarkNeedsLayout();
        }
    }

    public TextBaseline PlaceholderBaseline
    {
        get => _placeholderBaseline;
        set
        {
            if (_placeholderBaseline == value)
            {
                return;
            }

            _placeholderBaseline = value;
            MarkNeedsLayout();
        }
    }

    private RenderBox? ChildForSlot(BaselineAlignedStackSlot slot) => _slotToChild.GetValueOrDefault(slot);

    void ISlottedRenderObjectContainer.SetChild(RenderObject? child, object slot)
    {
        var resolvedSlot = (BaselineAlignedStackSlot)slot;
        if (_slotToChild.Remove(resolvedSlot, out RenderBox? oldChild))
        {
            DropChild(oldChild);
        }

        if (child is not null)
        {
            _slotToChild[resolvedSlot] = (RenderBox)child;
            AdoptChild(child);
        }
    }

    public override void VisitChildren(Action<RenderObject> visitor)
    {
        if (PlaceholderChild is { } placeholder)
        {
            visitor(placeholder);
        }

        if (ChildForSlot(BaselineAlignedStackSlot.EditableText) is { } editableText)
        {
            visitor(editableText);
        }
    }

    public override List<DiagnosticsNode> DebugDescribeChildren()
    {
        var value = new List<DiagnosticsNode>();
        foreach (BaselineAlignedStackSlot slot in Enum.GetValues<BaselineAlignedStackSlot>())
        {
            if (ChildForSlot(slot) is { } child)
            {
                value.Add(child.ToDiagnosticsNode(name: Diagnostics.EnumName(slot)));
            }
        }

        return value;
    }

    public override void SetupParentData(RenderObject child)
    {
        if (child.parentData is not BaselineAlignedStackParentData)
        {
            child.parentData = new BaselineAlignedStackParentData();
        }
    }

    private RenderBox? PlaceholderChild => ChildForSlot(BaselineAlignedStackSlot.Placeholder);

    private RenderBox EditableTextChild
    {
        get
        {
            RenderBox? child = ChildForSlot(BaselineAlignedStackSlot.EditableText);
            DebugAssertions.Assert(child is not null);
            return child!;
        }
    }

    protected override double ComputeMinIntrinsicHeight(double width) => Math.Max(
        PlaceholderChild?.GetMinIntrinsicHeight(width) ?? 0.0,
        EditableTextChild.GetMinIntrinsicHeight(width));

    protected override double ComputeMaxIntrinsicHeight(double width) => Math.Max(
        PlaceholderChild?.GetMaxIntrinsicHeight(width) ?? 0.0,
        EditableTextChild.GetMaxIntrinsicHeight(width));

    protected override double ComputeMinIntrinsicWidth(double height) => Math.Max(
        PlaceholderChild?.GetMinIntrinsicWidth(height) ?? 0.0,
        EditableTextChild.GetMinIntrinsicWidth(height));

    protected override double ComputeMaxIntrinsicWidth(double height) => Math.Max(
        PlaceholderChild?.GetMaxIntrinsicWidth(height) ?? 0.0,
        EditableTextChild.GetMaxIntrinsicWidth(height));

    protected override void PerformLayout()
    {
        DebugAssertions.Assert(Constraints.HasTightWidth);

        RenderBox? placeholder = PlaceholderChild;
        RenderBox editableText = EditableTextChild;

        var editableTextParentData = (BaselineAlignedStackParentData)editableText.parentData!;
        var placeholderParentData = (BaselineAlignedStackParentData?)placeholder?.parentData;

        Size = ComputeSize(Constraints, ChildLayoutHelper.LayoutChild, ChildLayoutHelper.GetBaseline);

        double editableTextBaselineValue = editableText.GetDistanceToBaseline(EditableTextBaseline)!.Value;
        double? placeholderBaselineValue = placeholder?.GetDistanceToBaseline(PlaceholderBaseline);

        DebugAssertions.Assert(placeholder is not null || placeholderBaselineValue is null);
        Offset baselineDiff = placeholderBaselineValue is { } value
            ? new Offset(0.0, editableTextBaselineValue - value)
            : Offset.Zero;

        var verticalAlignment = new Alignment(0.0, TextAlignVertical.Y);
        editableTextParentData.offset = verticalAlignment.AlongOffset(Size, editableText.Size);
        if (placeholderParentData is not null)
        {
            placeholderParentData.offset = editableTextParentData.offset + baselineDiff;
        }
    }

    public override void Paint(PaintingContext context, Offset offset)
    {
        RenderBox? placeholder = PlaceholderChild;
        RenderBox editableText = EditableTextChild;

        if (placeholder is not null)
        {
            var placeholderParentData = (BaselineAlignedStackParentData)placeholder.parentData!;
            context.PaintChild(placeholder, offset + placeholderParentData.offset);
        }

        var editableTextParentData = (BaselineAlignedStackParentData)editableText.parentData!;
        context.PaintChild(editableText, offset + editableTextParentData.offset);
    }

    protected override Size ComputeDryLayout(BoxConstraints constraints) =>
        ComputeSize(constraints, ChildLayoutHelper.DryLayoutChild, ChildLayoutHelper.GetDryBaseline);

    private Size ComputeSize(
        BoxConstraints constraints,
        Func<RenderBox, BoxConstraints, Size> layoutChild,
        Func<RenderBox, BoxConstraints, TextBaseline, double?> getBaseline)
    {
        double width = constraints.MinWidth;
        double height = constraints.MinHeight;

        RenderBox editableText = EditableTextChild;
        Size editableTextSize = layoutChild(editableText, constraints);

        double editableTextBaselineValue = getBaseline(editableText, constraints, EditableTextBaseline)!.Value;
        double editableTextDescent = editableTextSize.Height - editableTextBaselineValue;

        RenderBox? placeholder = PlaceholderChild;
        if (placeholder is not null)
        {
            Size placeholderSize = layoutChild(placeholder, constraints);
            width = Math.Max(width, placeholderSize.Width);

            double placeholderBaselineValue = getBaseline(placeholder, constraints, PlaceholderBaseline)!.Value;
            double placeholderDescent = placeholderSize.Height - placeholderBaselineValue;

            double maxExtentBaseline = Math.Max(editableTextBaselineValue, placeholderBaselineValue)
                                       + Math.Max(editableTextDescent, placeholderDescent);
            height = Math.Max(height, maxExtentBaseline);
        }

        height = Math.Max(height, editableTextSize.Height);
        width = Math.Max(width, editableTextSize.Width);

        var size = new Size(width, height);
        DebugAssertions.Assert(size.IsFinite);
        return constraints.Constrain(size);
    }

    protected override bool HitTestChildren(BoxHitTestResult result, Offset position)
    {
        RenderBox editableText = EditableTextChild;
        var editableTextParentData = (BaselineAlignedStackParentData)editableText.parentData!;

        return result.AddWithPaintOffset(
            editableTextParentData.offset,
            position,
            (hitResult, transformed) =>
            {
                DebugAssertions.Assert(transformed == position - editableTextParentData.offset);
                return editableText.HitTest(hitResult, transformed);
            });
    }
}

/// Dart's `_CupertinoTextFieldSelectionGestureDetectorBuilder`: a tap on the clear button is left to
/// the button, the first tap of a series calls <see cref="CupertinoTextField.OnTap"/>, and the end
/// of a drag requests the keyboard.
internal sealed class CupertinoTextFieldSelectionGestureDetectorBuilder(CupertinoTextFieldState state)
    : TextSelectionGestureDetectorBuilder(state)
{
    protected override void OnSingleTapUp(TapDragUpDetails details)
    {
        // Because TextSelectionGestureDetector listens to taps that happen on widgets in front of
        // it, tapping the clear button will also trigger this handler. If the clear button widget
        // recognizes the up event, then do not handle it.
        if (state.ClearGlobalKey.CurrentContext is not null)
        {
            var renderBox = (RenderBox)state.ClearGlobalKey.CurrentContext.FindRenderObject()!;
            Offset localOffset = renderBox.GlobalToLocal(details.GlobalPosition);
            if (renderBox.HitTest(new BoxHitTestResult(), localOffset))
            {
                return;
            }
        }

        base.OnSingleTapUp(details);
        state.Widget.OnTap?.Invoke();
    }

    protected override void OnDragSelectionEnd(TapDragEndDetails details)
    {
        state.RequestKeyboard();
        base.OnDragSelectionEnd(details);
    }
}
