using System.Globalization;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_field.dart

/// <summary>Signature for the <see cref="TextField.BuildCounter"/> callback; returning null shows no
/// counter.</summary>
public delegate Widget? InputCounterWidgetBuilder(
    BuildContext context,
    int currentLength,
    int? maxLength,
    bool isFocused);

/// <summary>A Material Design text field.</summary>
public class TextField : StatefulWidget
{
    /// <summary>If <see cref="MaxLength"/> is set to this value, only the "current input length" part of
    /// the character counter is shown.</summary>
    public const int NoMaxLength = -1;

    public TextField(
        object? groupId = null,
        TextEditingController? controller = null,
        FocusNode? focusNode = null,
        UndoHistoryController? undoController = null,
        InputDecoration? decoration = null,
        bool useDecoration = true,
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
        WidgetStatesController? statesController = null,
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
        AppPrivateCommandCallback? onAppPrivateCommand = null,
        IReadOnlyList<TextInputFormatter>? inputFormatters = null,
        bool? enabled = null,
        bool? ignorePointers = null,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        bool? cursorOpacityAnimates = null,
        Color? cursorColor = null,
        Color? cursorErrorColor = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        Brightness? keyboardAppearance = null,
        EdgeInsets? scrollPadding = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        bool? enableInteractiveSelection = null,
        bool? selectAllOnFocus = null,
        TextSelectionControls? selectionControls = null,
        Action? onTap = null,
        bool onTapAlwaysCalled = false,
        Action<PointerDownEvent>? onTapOutside = null,
        Action<PointerUpEvent>? onTapUpOutside = null,
        MouseCursor? mouseCursor = null,
        InputCounterWidgetBuilder? buildCounter = null,
        ScrollController? scrollController = null,
        ScrollPhysics? scrollPhysics = null,
        IReadOnlyList<string>? autofillHints = null,
        ContentInsertionConfiguration? contentInsertionConfiguration = null,
        Clip clipBehavior = Clip.HardEdge,
        string? restorationId = null,
        bool scribbleEnabled = true,
        bool stylusHandwritingEnabled = EditableText.DefaultStylusHandwritingEnabled,
        bool enableIMEPersonalizedLearning = true,
        bool? enableInlinePrediction = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        bool canRequestFocus = true,
        SpellCheckConfiguration? spellCheckConfiguration = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        IReadOnlyList<Locale>? hintLocales = null,
        Key? key = null) : base(key)
    {
        if (string.IsNullOrEmpty(obscuringCharacter) || obscuringCharacter.Length != 1)
        {
            throw new ArgumentException(
                "obscuringCharacter must contain exactly one UTF-16 character.",
                nameof(obscuringCharacter));
        }

        if (maxLines <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLines));
        }

        if (minLines <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minLines));
        }

        if (maxLines < minLines)
        {
            throw new ArgumentException("minLines can't be greater than maxLines", nameof(minLines));
        }

        if (expands && (maxLines.HasValue || minLines.HasValue))
        {
            throw new ArgumentException(
                "minLines and maxLines must be null when expands is true.",
                nameof(expands));
        }

        if (obscureText && maxLines != 1)
        {
            throw new ArgumentException("Obscured fields cannot be multiline.", nameof(obscureText));
        }

        if (maxLength is <= 0 and not NoMaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLength));
        }

        if (textInputAction == TextInputActionType.Newline
            && maxLines != 1
            && Equals(keyboardType, TextInputType.Text))
        {
            throw new ArgumentException(
                "Use keyboardType TextInputType.multiline when using TextInputAction.newline on a multiline "
                + "TextField.",
                nameof(keyboardType));
        }

        GroupId = groupId ?? typeof(EditableText);
        Controller = controller;
        FocusNode = focusNode;
        UndoController = undoController;
        Decoration = useDecoration ? decoration ?? new InputDecoration() : null;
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
        StatesController = statesController;
        ObscuringCharacter = obscuringCharacter;
        ObscureText = obscureText;
        Autocorrect = autocorrect;
        SmartDashesType = smartDashesType ?? (obscureText ? SmartDashesType.Disabled : SmartDashesType.Enabled);
        SmartQuotesType = smartQuotesType ?? (obscureText ? SmartQuotesType.Disabled : SmartQuotesType.Enabled);
        EnableSuggestions = enableSuggestions;
        MaxLines = maxLines;
        MinLines = minLines;
        Expands = expands;
        MaxLength = maxLength;
        MaxLengthEnforcement = maxLengthEnforcement;
        OnChanged = onChanged;
        OnEditingComplete = onEditingComplete;
        OnSubmitted = onSubmitted;
        OnAppPrivateCommand = onAppPrivateCommand;
        InputFormatters = inputFormatters;
        Enabled = enabled;
        IgnorePointers = ignorePointers;
        CursorWidth = cursorWidth;
        CursorHeight = cursorHeight;
        CursorRadius = cursorRadius;
        CursorOpacityAnimates = cursorOpacityAnimates;
        CursorColor = cursorColor;
        CursorErrorColor = cursorErrorColor;
        SelectionHeightStyle = selectionHeightStyle;
        SelectionWidthStyle = selectionWidthStyle;
        KeyboardAppearance = keyboardAppearance;
        ScrollPadding = scrollPadding ?? EdgeInsets.All(20.0);
        DragStartBehavior = dragStartBehavior;
        EnableInteractiveSelection = enableInteractiveSelection ?? (!readOnly || !obscureText);
        SelectAllOnFocus = selectAllOnFocus;
        SelectionControls = selectionControls;
        OnTap = onTap;
        OnTapAlwaysCalled = onTapAlwaysCalled;
        OnTapOutside = onTapOutside;
        OnTapUpOutside = onTapUpOutside;
        MouseCursor = mouseCursor;
        BuildCounter = buildCounter;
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
        CanRequestFocus = canRequestFocus;
        SpellCheckConfiguration = spellCheckConfiguration;
        MagnifierConfiguration = magnifierConfiguration;
        HintLocales = hintLocales;
    }

    /// <summary>The group identifier for the <see cref="TextFieldTapRegion"/> of this field; defaults to
    /// <c>typeof(EditableText)</c>.</summary>
    public object GroupId { get; }

    /// <summary>Controls the text being edited; null makes the field create its own.</summary>
    public TextEditingController? Controller { get; }

    /// <summary>Defines the keyboard focus for this widget; null makes the field create its own.</summary>
    public FocusNode? FocusNode { get; }

    /// <summary>Controls the undo state of the field.</summary>
    public UndoHistoryController? UndoController { get; }

    /// <summary>The decoration to show around the text field; defaults to an empty
    /// <see cref="InputDecoration"/>. The constructor's <c>useDecoration: false</c> is Dart's
    /// <c>decoration: null</c>, which removes the decoration entirely.</summary>
    public InputDecoration? Decoration { get; }

    /// <summary>The type of keyboard to use for editing the text; defaults to text for one line and multiline
    /// otherwise.</summary>
    public TextInputType KeyboardType { get; }

    /// <summary>The type of action button to use for the keyboard.</summary>
    public TextInputActionType? TextInputAction { get; }

    /// <summary>How the platform keyboard selects an uppercase or lowercase keyboard.</summary>
    public TextCapitalization TextCapitalization { get; }

    /// <summary>The style to use for the text being edited; can be a <see cref="WidgetStateTextStyle"/>.</summary>
    public TextStyle? Style { get; }

    /// <summary>The strut style used for the vertical layout.</summary>
    public StrutStyle? StrutStyle { get; }

    /// <summary>How the text should be aligned horizontally.</summary>
    public TextAlign TextAlign { get; }

    /// <summary>How the text should be aligned vertically.</summary>
    public TextAlignVertical? TextAlignVertical { get; }

    /// <summary>The directionality of the text; null uses the ambient <see cref="Directionality"/>.</summary>
    public TextDirection? TextDirection { get; }

    /// <summary>Whether the text can be changed.</summary>
    public bool ReadOnly { get; }

    /// <summary>Deprecated in Flutter; use <see cref="ContextMenuBuilder"/>.</summary>
    public ToolbarOptions? ToolbarOptions { get; }

    /// <summary>Whether to show the cursor; null shows it unless <see cref="ReadOnly"/>.</summary>
    public bool? ShowCursor { get; }

    /// <summary>Whether this text field should focus itself if nothing else is already focused.</summary>
    public bool Autofocus { get; }

    /// <summary>Represents the interactive states of this widget: disabled, hovered, error and focused. The state
    /// set can be read or listened to; null makes the field create its own.</summary>
    public WidgetStatesController? StatesController { get; }

    /// <summary>The character used for obscuring text if <see cref="ObscureText"/> is true.</summary>
    public string ObscuringCharacter { get; }

    /// <summary>Whether to hide the text being edited (e.g., for passwords).</summary>
    public bool ObscureText { get; }

    /// <summary>Whether to enable autocorrection; null infers it from <see cref="AutofillHints"/>.</summary>
    public bool? Autocorrect { get; }

    /// <summary>Whether to allow the platform to automatically format dashes.</summary>
    public SmartDashesType SmartDashesType { get; }

    /// <summary>Whether to allow the platform to automatically format quotes.</summary>
    public SmartQuotesType SmartQuotesType { get; }

    /// <summary>Whether to show input suggestions as the user types.</summary>
    public bool EnableSuggestions { get; }

    /// <summary>The maximum number of lines to show at one time, wrapping if necessary.</summary>
    public int? MaxLines { get; }

    /// <summary>The minimum number of lines to occupy when the content spans fewer lines.</summary>
    public int? MinLines { get; }

    /// <summary>Whether this widget's height will be sized to fill its parent.</summary>
    public bool Expands { get; }

    /// <summary>The maximum number of characters to allow; <see cref="NoMaxLength"/> only shows the count.</summary>
    public int? MaxLength { get; }

    /// <summary>How <see cref="MaxLength"/> is enforced; null uses
    /// <see cref="LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement"/>.</summary>
    public MaxLengthEnforcement? MaxLengthEnforcement { get; }

    /// <summary>Called when the user initiates a change to the text.</summary>
    public Action<string>? OnChanged { get; }

    /// <summary>Called when the user submits editable content.</summary>
    public Action? OnEditingComplete { get; }

    /// <summary>Called when the user indicates that they are done editing the text.</summary>
    public Action<string>? OnSubmitted { get; }

    /// <summary>Called when the result of an app private command is received.</summary>
    public AppPrivateCommandCallback? OnAppPrivateCommand { get; }

    /// <summary>Optional input validation and formatting overrides.</summary>
    public IReadOnlyList<TextInputFormatter>? InputFormatters { get; }

    /// <summary>Whether the field is enabled; null uses <see cref="InputDecoration.Enabled"/>.</summary>
    public bool? Enabled { get; }

    /// <summary>Whether this widget ignores pointer events; null ignores them while the field is disabled.</summary>
    public bool? IgnorePointers { get; }

    /// <summary>How thick the cursor will be.</summary>
    public double CursorWidth { get; }

    /// <summary>How tall the cursor will be.</summary>
    public double? CursorHeight { get; }

    /// <summary>How rounded the corners of the cursor should be.</summary>
    public Radius? CursorRadius { get; }

    /// <summary>Whether the cursor will animate from fully transparent to fully opaque; null animates on iOS.
    /// </summary>
    public bool? CursorOpacityAnimates { get; }

    /// <summary>The color of the cursor; null uses the <see cref="DefaultSelectionStyle"/>, then the theme.</summary>
    public Color? CursorColor { get; }

    /// <summary>The color of the cursor when the field is showing an error.</summary>
    public Color? CursorErrorColor { get; }

    /// <summary>Controls how tall the selection highlight boxes are computed to be; null uses
    /// <see cref="EditableText.DefaultSelectionHeightStyle"/>.</summary>
    public BoxHeightStyle? SelectionHeightStyle { get; }

    /// <summary>Controls how wide the selection highlight boxes are computed to be; null uses
    /// <see cref="EditableText.DefaultSelectionWidthStyle"/>.</summary>
    public BoxWidthStyle? SelectionWidthStyle { get; }

    /// <summary>The appearance of the keyboard, iOS only; null uses <see cref="ThemeData.Brightness"/>.</summary>
    public Brightness? KeyboardAppearance { get; }

    /// <summary>The padding kept around the field when it is scrolled into view; defaults to 20 on every side.
    /// </summary>
    public EdgeInsets ScrollPadding { get; }

    /// <summary>Determines the way that drag start behavior is handled.</summary>
    public DragStartBehavior DragStartBehavior { get; }

    /// <summary>Whether to enable user interface affordances for changing the text selection.</summary>
    public bool EnableInteractiveSelection { get; }

    /// <summary>Whether the whole text is selected when the field gets the focus; null uses the platform default.
    /// </summary>
    public bool? SelectAllOnFocus { get; }

    /// <summary>Optional delegate for building the text selection handles.</summary>
    public TextSelectionControls? SelectionControls { get; }

    /// <summary>Called for the first tap in a series of taps.</summary>
    public Action? OnTap { get; }

    /// <summary>Whether <see cref="OnTap"/> is called for every tap, consecutive ones included.</summary>
    public bool OnTapAlwaysCalled { get; }

    /// <summary>Called for each tap down that occurs outside of the <see cref="TextFieldTapRegion"/> group while
    /// the field is focused.</summary>
    public Action<PointerDownEvent>? OnTapOutside { get; }

    /// <summary>Called for each tap up that occurs outside of the <see cref="TextFieldTapRegion"/> group.</summary>
    public Action<PointerUpEvent>? OnTapUpOutside { get; }

    /// <summary>The cursor for a mouse pointer over the widget; can be a <see cref="WidgetStateMouseCursor"/>.
    /// </summary>
    public MouseCursor? MouseCursor { get; }

    /// <summary>Generates a custom <see cref="InputDecoration.Counter"/> widget.</summary>
    public InputCounterWidgetBuilder? BuildCounter { get; }

    /// <summary>The scroll controller of the field's own scrollable.</summary>
    public ScrollController? ScrollController { get; }

    /// <summary>The scroll physics of the field's own scrollable.</summary>
    public ScrollPhysics? ScrollPhysics { get; }

    /// <summary>Strings that help the autofill service identify the type of this field.
    /// </summary>
    /// <remarks>Pass <see cref="EditableText.AutofillDisabled"/> to turn autofill off, the way Dart passes
    /// <c>null</c>.</remarks>
    public IReadOnlyList<string>? AutofillHints { get; }

    /// <summary>Configures the ability to insert media content through the soft keyboard.</summary>
    public ContentInsertionConfiguration? ContentInsertionConfiguration { get; }

    /// <summary>How the content is clipped.</summary>
    public Clip ClipBehavior { get; }

    /// <summary>Restoration ID to save and restore the state of the text field.</summary>
    public string? RestorationId { get; }

    /// <summary>Deprecated in Flutter; use <see cref="StylusHandwritingEnabled"/>.</summary>
    public bool ScribbleEnabled { get; }

    /// <summary>Whether this input supports stylus handwriting.</summary>
    public bool StylusHandwritingEnabled { get; }

    /// <summary>Whether the IME may update personalized data such as typing history (Android).</summary>
    public bool EnableIMEPersonalizedLearning { get; }

    /// <summary>Whether to enable inline text prediction on iOS 17 and later; null leaves the choice to the platform.
    /// </summary>
    public bool? EnableInlinePrediction { get; }

    /// <summary>Builds the text selection toolbar when requested by the user; defaults to the system menu where
    /// supported and <see cref="AdaptiveTextSelectionToolbar"/> otherwise.</summary>
    public EditableTextContextMenuBuilder? ContextMenuBuilder { get; }

    /// <summary>Whether this text field can request the primary focus.</summary>
    public bool CanRequestFocus { get; }

    /// <summary>How spell check should be performed; null disables it.</summary>
    public SpellCheckConfiguration? SpellCheckConfiguration { get; }

    /// <summary>The magnifier shown while dragging; null uses
    /// <see cref="TextMagnifier.AdaptiveMagnifierConfiguration"/>.</summary>
    public TextMagnifierConfiguration? MagnifierConfiguration { get; }

    /// <summary>The languages the input method is asked to offer, most preferred first (Android).</summary>
    public IReadOnlyList<Locale>? HintLocales { get; }

    /// <summary>Same as <see cref="EnableInteractiveSelection"/>.</summary>
    public bool SelectionEnabled => EnableInteractiveSelection;

    internal static Widget DefaultContextMenuBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        if (SystemContextMenu.IsSupportedByField(editableTextState))
        {
            return SystemContextMenu.EditableText(editableTextState);
        }

        return AdaptiveTextSelectionToolbar.EditableText(editableTextState);
    }

    /// <summary>The <see cref="TextStyle"/> used to indicate misspelled words in the Material style.
    /// </summary>
    public static TextStyle MaterialMisspelledTextStyle { get; } = new(
        Decoration: TextDecoration.Underline,
        DecorationColor: Colors.Red,
        DecorationStyle: TextDecorationStyle.Wavy);

    /// <summary>Default builder for the spell check suggestions toolbar.</summary>
    public static Widget DefaultSpellCheckSuggestionsToolbarBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        switch (PlatformDefaults.TargetPlatform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                return CupertinoSpellCheckSuggestionsToolbar.EditableText(editableTextState);
            default:
                return SpellCheckSuggestionsToolbar.EditableText(editableTextState);
        }
    }

    /// <summary>Returns a new <see cref="SpellCheckConfiguration"/> with the missing values of
    /// <paramref name="configuration"/> replaced by the Android defaults.</summary>
    public static SpellCheckConfiguration InferAndroidSpellCheckConfiguration(
        SpellCheckConfiguration? configuration)
    {
        if (configuration is null || configuration == SpellCheckConfiguration.Disabled)
        {
            return SpellCheckConfiguration.Disabled;
        }

        return configuration.CopyWith(
            misspelledTextStyle: configuration.MisspelledTextStyle ?? MaterialMisspelledTextStyle,
            spellCheckSuggestionsToolbarBuilder: configuration.SpellCheckSuggestionsToolbarBuilder
                                                 ?? DefaultSpellCheckSuggestionsToolbarBuilder);
    }

    public override State CreateState() => new TextFieldState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        object nullDefault = DiagnosticsDefaults.NullValue;
        properties.Add(new DiagnosticsProperty<TextEditingController>(
            "controller", Controller, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<FocusNode>("focusNode", FocusNode, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<UndoHistoryController>(
            "undoController", UndoController, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool?>("enabled", Enabled, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<InputDecoration>(
            "decoration", Decoration, defaultValue: new InputDecoration()));
        properties.Add(new DiagnosticsProperty<TextInputType>(
            "keyboardType", KeyboardType, defaultValue: TextInputType.Text));
        properties.Add(new DiagnosticsProperty<TextStyle>("style", Style, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool>("autofocus", Autofocus, defaultValue: false));
        properties.Add(new DiagnosticsProperty<string>(
            "obscuringCharacter", ObscuringCharacter, defaultValue: "•"));
        properties.Add(new DiagnosticsProperty<bool>("obscureText", ObscureText, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool?>("autocorrect", Autocorrect, defaultValue: nullDefault));
        properties.Add(new EnumProperty<SmartDashesType>(
            "smartDashesType",
            SmartDashesType,
            defaultValue: ObscureText ? SmartDashesType.Disabled : SmartDashesType.Enabled));
        properties.Add(new EnumProperty<SmartQuotesType>(
            "smartQuotesType",
            SmartQuotesType,
            defaultValue: ObscureText ? SmartQuotesType.Disabled : SmartQuotesType.Enabled));
        properties.Add(new DiagnosticsProperty<bool>("enableSuggestions", EnableSuggestions, defaultValue: true));
        properties.Add(new IntProperty("maxLines", MaxLines, defaultValue: 1));
        properties.Add(new IntProperty("minLines", MinLines, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool>("expands", Expands, defaultValue: false));
        properties.Add(new IntProperty("maxLength", MaxLength, defaultValue: nullDefault));
        properties.Add(new EnumProperty<MaxLengthEnforcement>(
            "maxLengthEnforcement", MaxLengthEnforcement, defaultValue: nullDefault));
        properties.Add(new EnumProperty<TextInputActionType>(
            "textInputAction", TextInputAction, defaultValue: nullDefault));
        properties.Add(new EnumProperty<TextCapitalization>(
            "textCapitalization", TextCapitalization, defaultValue: TextCapitalization.None));
        properties.Add(new EnumProperty<TextAlign>("textAlign", TextAlign, defaultValue: TextAlign.Start));
        properties.Add(new DiagnosticsProperty<TextAlignVertical?>(
            "textAlignVertical", TextAlignVertical, defaultValue: nullDefault));
        properties.Add(new EnumProperty<TextDirection>(
            "textDirection", TextDirection, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("cursorWidth", CursorWidth, defaultValue: 2.0));
        properties.Add(new DoubleProperty("cursorHeight", CursorHeight, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Radius?>("cursorRadius", CursorRadius, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool?>(
            "cursorOpacityAnimates", CursorOpacityAnimates, defaultValue: nullDefault));
        properties.Add(new ColorProperty("cursorColor", CursorColor, defaultValue: nullDefault));
        properties.Add(new ColorProperty("cursorErrorColor", CursorErrorColor, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Brightness?>(
            "keyboardAppearance", KeyboardAppearance, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<EdgeInsetsGeometry>(
            "scrollPadding", ScrollPadding, defaultValue: (EdgeInsetsGeometry)EdgeInsets.All(20.0)));
        properties.Add(new FlagProperty(
            "selectionEnabled",
            value: SelectionEnabled,
            defaultValue: true,
            ifFalse: "selection disabled"));
        properties.Add(new DiagnosticsProperty<TextSelectionControls>(
            "selectionControls", SelectionControls, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ScrollController>(
            "scrollController", ScrollController, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ScrollPhysics>(
            "scrollPhysics", ScrollPhysics, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Clip>("clipBehavior", ClipBehavior, defaultValue: Clip.HardEdge));
        properties.Add(new DiagnosticsProperty<bool>("scribbleEnabled", ScribbleEnabled, defaultValue: true));
        properties.Add(new DiagnosticsProperty<bool>(
            "stylusHandwritingEnabled",
            StylusHandwritingEnabled,
            defaultValue: EditableText.DefaultStylusHandwritingEnabled));
        properties.Add(new DiagnosticsProperty<bool>(
            "enableIMEPersonalizedLearning", EnableIMEPersonalizedLearning, defaultValue: true));
        properties.Add(new DiagnosticsProperty<bool?>(
            "enableInlinePrediction", EnableInlinePrediction, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<SpellCheckConfiguration>(
            "spellCheckConfiguration", SpellCheckConfiguration, defaultValue: nullDefault));
        properties.Add(EditableText.ContentCommitMimeTypesProperty(ContentInsertionConfiguration));
        properties.Add(new DiagnosticsProperty<IReadOnlyList<Locale>>(
            "hintLocales", HintLocales, defaultValue: nullDefault));
    }

    /// Dart's `_TextFieldSelectionGestureDetectorBuilder`: a user tap calls <see cref="OnTap"/>.
    private sealed class TextFieldSelectionGestureDetectorBuilder(TextFieldState state)
        : TextSelectionGestureDetectorBuilder(state)
    {
        protected override bool OnUserTapAlwaysCalled => state.Widget.OnTapAlwaysCalled;

        protected override void OnUserTap() => state.Widget.OnTap?.Invoke();
    }

    private sealed class TextFieldState
        : RestorationState<TextField>, ITextSelectionGestureDetectorBuilderDelegate, IAutofillClient
    {
        private RestorableTextEditingController? _controller;
        private FocusNode? _focusNode;
        private bool _isHovering;
        private bool _showSelectionHandles;
        private TextFieldSelectionGestureDetectorBuilder? _selectionGestureDetectorBuilder;
        private WidgetStatesController? _internalStatesController;

        private TextEditingController EffectiveController => Widget.Controller ?? _controller!.Value;

        private FocusNode EffectiveFocusNode => Widget.FocusNode ?? (_focusNode ??= new FocusNode());

        private MaxLengthEnforcement EffectiveMaxLengthEnforcement =>
            Widget.MaxLengthEnforcement
            ?? LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement(Theme.Of(Context).Platform);

        // API for TextSelectionGestureDetectorBuilderDelegate.
        public bool ForcePressEnabled { get; private set; }

        public GlobalKey<EditableText.EditableTextState> EditableTextKey { get; } =
            new LabeledGlobalKey<EditableText.EditableTextState>(null);

        public bool SelectionEnabled => Widget.SelectionEnabled && IsEnabled;

        // End of API for TextSelectionGestureDetectorBuilderDelegate.
        private bool IsEnabled => Widget.Enabled ?? Widget.Decoration?.Enabled ?? true;

        private int CurrentLength => CharactersLength(EffectiveController.Value.Text);

        private bool HasIntrinsicError =>
            Widget.MaxLength is > 0
            && (Widget.Controller is null
                ? !RestorePending && CharactersLength(EffectiveController.Value.Text) > Widget.MaxLength
                : CharactersLength(EffectiveController.Value.Text) > Widget.MaxLength);

        private bool HasError => Widget.Decoration?.ErrorText is not null
                                 || Widget.Decoration?.Error is not null
                                 || HasIntrinsicError;

        private Color ErrorColor => Widget.CursorErrorColor
                                    ?? GetEffectiveDecoration().ErrorStyle?.Color
                                    ?? Theme.Of(Context).ColorScheme.Error;

        private static int CharactersLength(string value) => new StringInfo(value).LengthInTextElements;

        private InputDecoration GetEffectiveDecoration()
        {
            MaterialLocalizations localizations = MaterialLocalizations.Of(Context);
            ThemeData themeData = Theme.Of(Context);
            InputDecorationThemeData decorationTheme = InputDecorationTheme.Of(Context);
            InputDecoration effectiveDecoration = (Widget.Decoration ?? new InputDecoration())
                .ApplyDefaults(decorationTheme)
                .CopyWith(
                    enabled: IsEnabled,
                    hintMaxLines: Widget.Decoration?.HintMaxLines
                                  ?? decorationTheme.HintMaxLines
                                  ?? Widget.MaxLines);

            // No need to build anything if counter or counterText were given directly.
            if (effectiveDecoration.Counter is not null || effectiveDecoration.CounterText is not null)
            {
                return effectiveDecoration;
            }

            // If buildCounter was provided, use it to generate a counter widget.
            Widget? counter = null;
            int currentLength = CurrentLength;
            if (Widget.BuildCounter is { } buildCounter)
            {
                bool isFocused = EffectiveFocusNode.HasFocus;
                Widget? builtCounter = buildCounter(Context, currentLength, Widget.MaxLength, isFocused);
                // If buildCounter returns null, don't add a counter widget to the field.
                if (builtCounter is not null)
                {
                    counter = new Semantics(container: true, liveRegion: isFocused, child: builtCounter);
                }

                return effectiveDecoration.CopyWith(counter: counter);
            }

            if (Widget.MaxLength is not { } maxLength)
            {
                return effectiveDecoration; // No counter widget
            }

            string counterText = currentLength.ToString(CultureInfo.InvariantCulture);
            string semanticCounterText = string.Empty;

            // Handle a real maxLength (positive number)
            if (maxLength > 0)
            {
                // Show the maxLength in the counter
                counterText += string.Create(CultureInfo.InvariantCulture, $"/{maxLength}");
                int remaining = Math.Clamp(maxLength - currentLength, 0, maxLength);
                semanticCounterText = localizations.RemainingTextFieldCharacterCount(remaining);
            }

            if (HasIntrinsicError)
            {
                return effectiveDecoration.CopyWith(
                    errorText: effectiveDecoration.ErrorText ?? string.Empty,
                    counterStyle: effectiveDecoration.ErrorStyle ?? CounterErrorStyle(themeData),
                    counterText: counterText,
                    semanticCounterText: semanticCounterText);
            }

            return effectiveDecoration.CopyWith(
                counterText: counterText,
                semanticCounterText: semanticCounterText);
        }

        public override void InitState()
        {
            base.InitState();
            _selectionGestureDetectorBuilder = new TextFieldSelectionGestureDetectorBuilder(this);
            if (Widget.Controller is null)
            {
                CreateLocalController();
            }

            EffectiveFocusNode.CanRequestFocus = Widget.CanRequestFocus && IsEnabled;
            EffectiveFocusNode.AddListener(HandleFocusChanged);
            InitStatesController();
        }

        private bool CanRequestFocus
        {
            get
            {
                NavigationMode mode = MediaQuery.MaybeNavigationModeOf(Context) ?? NavigationMode.Traditional;
                return mode switch
                {
                    NavigationMode.Directional => true,
                    _ => Widget.CanRequestFocus && IsEnabled,
                };
            }
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            EffectiveFocusNode.CanRequestFocus = CanRequestFocus;
        }

        public override void DidUpdateWidget(TextField oldWidget)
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

            EffectiveFocusNode.CanRequestFocus = CanRequestFocus;

            if (EffectiveFocusNode.HasFocus && Widget.ReadOnly != oldWidget.ReadOnly && IsEnabled)
            {
                if (EffectiveController.Selection.IsCollapsed)
                {
                    _showSelectionHandles = !Widget.ReadOnly;
                }
            }

            if (ReferenceEquals(Widget.StatesController, oldWidget.StatesController))
            {
                UpdateStatesController();
            }
            else
            {
                oldWidget.StatesController?.RemoveListener(HandleStatesControllerChange);
                if (Widget.StatesController is not null)
                {
                    _internalStatesController?.Dispose();
                    _internalStatesController = null;
                }

                InitStatesController();
            }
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

        public override void Dispose()
        {
            EffectiveFocusNode.RemoveListener(HandleFocusChanged);
            _focusNode?.Dispose();
            _controller?.Dispose();
            StatesController.RemoveListener(HandleStatesControllerChange);
            _internalStatesController?.Dispose();
            base.Dispose();
        }

        private EditableText.EditableTextState? EditableTextState => EditableTextKey.CurrentState;

        private void RequestKeyboard() => EditableTextState?.RequestKeyboard();

        private bool ShouldShowSelectionHandles(SelectionChangedCause? cause)
        {
            // When the text field is activated by something that doesn't trigger the
            // selection toolbar, we shouldn't show the handles either.
            if (!_selectionGestureDetectorBuilder!.ShouldShowSelectionToolbar
                || !_selectionGestureDetectorBuilder.ShouldShowSelectionHandles)
            {
                return false;
            }

            if (cause == SelectionChangedCause.Keyboard)
            {
                return false;
            }

            if (Widget.ReadOnly && EffectiveController.Selection.IsCollapsed)
            {
                return false;
            }

            if (!IsEnabled)
            {
                return false;
            }

            if (cause is SelectionChangedCause.LongPress or SelectionChangedCause.StylusHandwriting)
            {
                return true;
            }

            return EffectiveController.Text.Length > 0;
        }

        private void HandleFocusChanged()
        {
            SetState(static () =>
            {
                // Rebuild the widget on focus change to show/hide the text selection
                // highlight.
            });
            StatesController.Update(WidgetState.Focused, EffectiveFocusNode.HasFocus);
        }

        private void HandleSelectionChanged(TextSelection selection, SelectionChangedCause? cause)
        {
            bool willShowSelectionHandles = ShouldShowSelectionHandles(cause);
            if (willShowSelectionHandles != _showSelectionHandles)
            {
                SetState(() => _showSelectionHandles = willShowSelectionHandles);
            }

            if (cause == SelectionChangedCause.LongPress)
            {
                EditableTextState?.BringIntoView(selection.Extent);
            }

            switch (Theme.Of(Context).Platform)
            {
                case TargetPlatform.IOS:
                case TargetPlatform.Fuchsia:
                case TargetPlatform.Android:
                    break;
                case TargetPlatform.MacOS:
                case TargetPlatform.Linux:
                case TargetPlatform.Windows:
                    if (cause == SelectionChangedCause.Drag)
                    {
                        EditableTextState?.HideToolbar();
                    }

                    break;
            }
        }

        /// Toggle the toolbar when a selection handle is tapped.
        private void HandleSelectionHandleTapped()
        {
            if (EffectiveController.Selection.IsCollapsed)
            {
                EditableTextState!.ToggleToolbar();
            }
        }

        private void HandleHover(bool hovering)
        {
            if (hovering != _isHovering)
            {
                SetState(() => _isHovering = hovering);
                StatesController.Update(WidgetState.Hovered, _isHovering);
            }
        }

        private void HandleStatesControllerChange()
        {
            // Force a rebuild to resolve WidgetStateProperty properties.
            SetState(static () => { });
        }

        private WidgetStatesController StatesController =>
            Widget.StatesController ?? _internalStatesController!;

        private void InitStatesController()
        {
            if (Widget.StatesController is null)
            {
                _internalStatesController = new WidgetStatesController();
            }

            UpdateStatesController();
            StatesController.AddListener(HandleStatesControllerChange);
        }

        private void UpdateStatesController()
        {
            StatesController.Update(WidgetState.Disabled, !IsEnabled);
            StatesController.Update(WidgetState.Hovered, _isHovering);
            StatesController.Update(WidgetState.Focused, EffectiveFocusNode.HasFocus);
            StatesController.Update(WidgetState.Error, HasError);
        }

        // AutofillClient implementation start.
        public string AutofillId => EditableTextState!.AutofillId;

        public void Autofill(TextEditingValue newEditingValue) => EditableTextState!.Autofill(newEditingValue);

        public TextInputConfiguration TextInputConfiguration
        {
            get
            {
                AutofillConfiguration autofillConfiguration =
                    Widget.AutofillHints is { } autofillHints
                    && !ReferenceEquals(autofillHints, EditableText.AutofillDisabled)
                        ? new AutofillConfiguration(
                            uniqueIdentifier: AutofillId,
                            autofillHints: [.. autofillHints],
                            currentEditingValue: EffectiveController.Value,
                            hintText: (Widget.Decoration ?? new InputDecoration()).HintText)
                        : AutofillConfiguration.Disabled;

                return EditableTextState!.TextInputConfiguration.CopyWith(
                    autofillConfiguration: autofillConfiguration);
            }
        }

        // AutofillClient implementation end.
        private TextStyle GetInputStyleForState(TextStyle style)
        {
            ThemeData theme = Theme.Of(Context);
            TextStyle stateStyle = theme.UseMaterial3 ? M3StateInputStyle(theme) : M2StateInputStyle(theme);
            TextStyle providedStyle = WidgetStateProperty<TextStyle>.ResolveAs(style, StatesController.Value);
            return providedStyle.Merge(stateStyle);
        }

        public override Widget Build(BuildContext context)
        {
            DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterial(context));
            DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
            DebugAssertions.Assert(WidgetsDebug.DebugCheckHasDirectionality(context));
            DebugAssertions.Assert(
                !(Widget.Style is { Inherit: false, FontSize: null } or { Inherit: false, TextBaseline: null }),
                "inherit false style must supply fontSize and textBaseline");

            ThemeData theme = Theme.Of(context);
            DefaultSelectionStyle selectionStyle = DefaultSelectionStyle.Of(context);
            TextStyle? providedStyle = WidgetStateProperty<TextStyle?>.ResolveAs(
                Widget.Style,
                StatesController.Value);
            TextStyle style = GetInputStyleForState(
                theme.UseMaterial3 ? theme.TextTheme.BodyLarge : theme.TextTheme.TitleMedium).Merge(providedStyle);
            Brightness keyboardAppearance = Widget.KeyboardAppearance ?? theme.Brightness;
            TextEditingController controller = EffectiveController;
            FocusNode focusNode = EffectiveFocusNode;
            List<TextInputFormatter> formatters = [.. Widget.InputFormatters ?? []];
            if (Widget.MaxLength is { } maxLength)
            {
                formatters.Add(new LengthLimitingTextInputFormatter(
                    maxLength,
                    maxLengthEnforcement: EffectiveMaxLengthEnforcement));
            }

            // Set configuration as disabled if not otherwise specified. If specified,
            // ensure that configuration uses the correct style for misspelled words for
            // the current platform, unless a custom style is specified.
            SpellCheckConfiguration spellCheckConfiguration = PlatformDefaults.TargetPlatform switch
            {
                TargetPlatform.IOS or TargetPlatform.MacOS =>
                    CupertinoTextField.InferIOSSpellCheckConfiguration(Widget.SpellCheckConfiguration),
                _ => InferAndroidSpellCheckConfiguration(Widget.SpellCheckConfiguration),
            };

            TextSelectionControls? textSelectionControls = Widget.SelectionControls;
            bool paintCursorAboveText;
            bool? cursorOpacityAnimates = Widget.CursorOpacityAnimates;
            Offset? cursorOffset = null;
            Color primaryColor;
            bool colorizesAutocorrection = false;
            Radius? cursorRadius = Widget.CursorRadius;
            Action? handleDidGainAccessibilityFocus = null;
            Action? handleDidLoseAccessibilityFocus = null;

#pragma warning disable CS0618 // Flutter's platform defaults intentionally use the deprecated handle-only surface.
            switch (theme.Platform)
            {
                case TargetPlatform.IOS:
                    ForcePressEnabled = true;
                    textSelectionControls ??= CupertinoTextSelectionHandleControls.Instance;
                    paintCursorAboveText = true;
                    cursorOpacityAnimates ??= true;
                    primaryColor = CupertinoTheme.Of(context).PrimaryColor;
                    cursorRadius ??= Radius.Circular(2.0);
                    cursorOffset = new Offset(
                        SelectableText.IOSHorizontalOffset / MediaQuery.DevicePixelRatioOf(context),
                        0);
                    colorizesAutocorrection = true;
                    break;

                case TargetPlatform.MacOS:
                    ForcePressEnabled = false;
                    textSelectionControls ??= CupertinoDesktopTextSelectionControls.HandleControls;
                    paintCursorAboveText = true;
                    cursorOpacityAnimates ??= false;
                    primaryColor = CupertinoTheme.Of(context).PrimaryColor;
                    cursorRadius ??= Radius.Circular(2.0);
                    cursorOffset = new Offset(
                        SelectableText.IOSHorizontalOffset / MediaQuery.DevicePixelRatioOf(context),
                        0);
                    handleDidGainAccessibilityFocus = HandleDidGainAccessibilityFocus;
                    handleDidLoseAccessibilityFocus = HandleDidLoseAccessibilityFocus;
                    break;

                case TargetPlatform.Linux:
                case TargetPlatform.Windows:
                    ForcePressEnabled = false;
                    textSelectionControls ??= DesktopTextSelectionControls.HandleControls;
                    paintCursorAboveText = false;
                    cursorOpacityAnimates ??= false;
                    primaryColor = theme.ColorScheme.Primary;
                    handleDidGainAccessibilityFocus = HandleDidGainAccessibilityFocus;
                    handleDidLoseAccessibilityFocus = HandleDidLoseAccessibilityFocus;
                    break;

                default:
                    ForcePressEnabled = false;
                    textSelectionControls ??= MaterialTextSelectionHandleControls.Instance;
                    paintCursorAboveText = false;
                    cursorOpacityAnimates ??= false;
                    primaryColor = theme.ColorScheme.Primary;
                    break;
            }
#pragma warning restore CS0618

            Color cursorColor = HasError
                ? ErrorColor
                : Widget.CursorColor ?? selectionStyle.CursorColor ?? primaryColor;
            Color selectionColor = selectionStyle.SelectionColor ?? primaryColor.WithOpacity(0.40);
            Color? autocorrectionTextRectColor = colorizesAutocorrection ? selectionColor : null;

            Widget child = new RepaintBoundary(
                child: new UnmanagedRestorationScope(
                    bucket: Bucket,
                    child: new EditableText(
                        key: EditableTextKey,
                        readOnly: Widget.ReadOnly || !IsEnabled,
                        toolbarOptions: Widget.ToolbarOptions,
                        showCursor: Widget.ShowCursor,
                        showSelectionHandles: _showSelectionHandles,
                        controller: controller,
                        focusNode: focusNode,
                        undoController: Widget.UndoController,
                        keyboardType: Widget.KeyboardType,
                        textInputAction: Widget.TextInputAction,
                        textCapitalization: Widget.TextCapitalization,
                        style: style,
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
                        // Only show the selection highlight when the text field is focused.
                        selectionColor: focusNode.HasFocus ? selectionColor : null,
                        selectionControls: Widget.SelectionEnabled ? textSelectionControls : null,
                        onChanged: Widget.OnChanged,
                        onSelectionChanged: HandleSelectionChanged,
                        onEditingComplete: Widget.OnEditingComplete,
                        onSubmitted: Widget.OnSubmitted,
                        onAppPrivateCommand: Widget.OnAppPrivateCommand,
                        groupId: Widget.GroupId,
                        onSelectionHandleTapped: HandleSelectionHandleTapped,
                        onTapOutside: Widget.OnTapOutside,
                        onTapUpOutside: Widget.OnTapUpOutside,
                        inputFormatters: formatters,
                        rendererIgnoresPointer: true,
                        mouseCursor: UI.MouseCursor.Defer, // TextField will handle the cursor
                        cursorWidth: Widget.CursorWidth,
                        cursorHeight: Widget.CursorHeight,
                        cursorRadius: cursorRadius,
                        cursorColor: cursorColor,
                        selectionHeightStyle: Widget.SelectionHeightStyle,
                        selectionWidthStyle: Widget.SelectionWidthStyle,
                        cursorOpacityAnimates: cursorOpacityAnimates.Value,
                        cursorOffset: cursorOffset,
                        paintCursorAboveText: paintCursorAboveText,
                        backgroundCursorColor: CupertinoColors.InactiveGray,
                        scrollPadding: Widget.ScrollPadding,
                        keyboardAppearance: keyboardAppearance,
                        enableInteractiveSelection: Widget.EnableInteractiveSelection,
                        selectAllOnFocus: Widget.SelectAllOnFocus,
                        dragStartBehavior: Widget.DragStartBehavior,
                        scrollController: Widget.ScrollController,
                        scrollPhysics: Widget.ScrollPhysics,
                        autofillHints: Widget.AutofillHints,
                        autofillClient: this,
                        autocorrectionTextRectColor: autocorrectionTextRectColor,
                        clipBehavior: Widget.ClipBehavior,
                        restorationId: "editable",
                        scribbleEnabled: Widget.ScribbleEnabled,
                        stylusHandwritingEnabled: Widget.StylusHandwritingEnabled,
                        enableIMEPersonalizedLearning: Widget.EnableIMEPersonalizedLearning,
                        enableInlinePrediction: Widget.EnableInlinePrediction,
                        contentInsertionConfiguration: Widget.ContentInsertionConfiguration,
                        contextMenuBuilder: Widget.ContextMenuBuilder,
                        spellCheckConfiguration: spellCheckConfiguration,
                        magnifierConfiguration: Widget.MagnifierConfiguration
                                                ?? TextMagnifier.AdaptiveMagnifierConfiguration,
                        hintLocales: Widget.HintLocales)));

            if (Widget.Decoration is not null)
            {
                child = new AnimatedBuilder(
                    animation: Listenable.Merge(focusNode, controller),
                    builder: (_, editable) => new InputDecorator(
                        decoration: GetEffectiveDecoration(),
                        baseStyle: Widget.Style,
                        textAlign: Widget.TextAlign,
                        textAlignVertical: Widget.TextAlignVertical,
                        isHovering: _isHovering,
                        isFocused: focusNode.HasFocus,
                        isEmpty: controller.Value.Text.Length == 0,
                        expands: Widget.Expands,
                        child: editable),
                    child: child);
            }

            MouseCursor effectiveMouseCursor = WidgetStateProperty<MouseCursor>.ResolveAs(
                Widget.MouseCursor ?? WidgetStateMouseCursor.Textable,
                StatesController.Value);

            int? semanticsMaxValueLength =
                EffectiveMaxLengthEnforcement != UI.MaxLengthEnforcement.None && Widget.MaxLength is > 0
                    ? Widget.MaxLength
                    : null;

            return new MouseRegion(
                cursor: effectiveMouseCursor,
                onEnter: _ => HandleHover(true),
                onExit: _ => HandleHover(false),
                child: new TextFieldTapRegion(
                    child: new IgnorePointer(
                        ignoring: Widget.IgnorePointers ?? !IsEnabled,
                        child: new AnimatedBuilder(
                            animation: controller, // changes the _currentLength
                            builder: (_, field) => new Semantics(
                                enabled: IsEnabled,
                                maxValueLength: semanticsMaxValueLength,
                                currentValueLength: CurrentLength,
                                onTap: Widget.ReadOnly ? null : HandleSemanticsTap,
                                onDidGainAccessibilityFocus: handleDidGainAccessibilityFocus,
                                onDidLoseAccessibilityFocus: handleDidLoseAccessibilityFocus,
                                onFocus: IsEnabled ? HandleSemanticsFocus : null,
                                child: field),
                            child: _selectionGestureDetectorBuilder!.BuildGestureDetector(
                                behavior: HitTestBehavior.Translucent,
                                child: child)))));
        }

        private void HandleDidGainAccessibilityFocus()
        {
            // Automatically activate the TextField when it receives accessibility focus.
            if (!EffectiveFocusNode.HasFocus && EffectiveFocusNode.CanRequestFocus)
            {
                EffectiveFocusNode.RequestFocus();
            }
        }

        private void HandleDidLoseAccessibilityFocus() => EffectiveFocusNode.Unfocus();

        /// The semantics `onTap` of Dart's `_TextFieldState.build`.
        private void HandleSemanticsTap()
        {
            if (!EffectiveController.Selection.IsValid)
            {
                EffectiveController.Selection = TextSelection.Collapsed(EffectiveController.Text.Length);
            }

            RequestKeyboard();
        }

        /// The semantics `onFocus` of Dart's `_TextFieldState.build`.
        private void HandleSemanticsFocus()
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
                //
                // A concrete scenario where this can happen is when the user
                // dismisses the keyboard on the web. The editing session is
                // closed by the engine, but the text field widget stays focused
                // in the framework.
                RequestKeyboard();
            }
        }

        // Dart's `_m2StateInputStyle`.
        private TextStyle M2StateInputStyle(ThemeData theme) => new(
            Color: StatesController.Value.Contains(WidgetState.Disabled)
                ? theme.DisabledColor
                : theme.TextTheme.TitleMedium.Color);

        // Dart's generated `_m3StateInputStyle`.
        private TextStyle M3StateInputStyle(ThemeData theme) => new(
            Color: StatesController.Value.Contains(WidgetState.Disabled)
                ? theme.TextTheme.BodyLarge.Color?.WithOpacity(0.38)
                : theme.TextTheme.BodyLarge.Color);

        // Dart's `_m2CounterErrorStyle` and `_m3CounterErrorStyle`, which are the same.
        private static TextStyle CounterErrorStyle(ThemeData theme) =>
            theme.TextTheme.BodySmall.CopyWith(color: theme.ColorScheme.Error);
    }
}
