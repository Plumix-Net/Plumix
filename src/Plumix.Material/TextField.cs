using System.Globalization;
using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_field.dart

public delegate Widget TextFieldCounterBuilder(
    BuildContext context,
    int currentLength,
    int? maxLength,
    bool isFocused);

public sealed class TextField : StatefulWidget
{
    public const int NoMaxLength = -1;

    /// <summary>
    /// Dart's `iOSHorizontalOffset` (selectable_text.dart): the Apple caret's shift, in device pixels.
    /// </summary>
    public const int IOSHorizontalOffset = -2;

    public TextField(
        TextEditingController? controller = null,
        FocusNode? focusNode = null,
        InputDecoration? decoration = null,
        bool useDecoration = true,
        TextStyle? style = null,
        TextAlign textAlign = TextAlign.Start,
        TextAlignVertical? textAlignVertical = null,
        TextDirection? textDirection = null,
        TextInputType? keyboardType = null,
        TextInputActionType? textInputAction = null,
        TextCapitalization textCapitalization = TextCapitalization.None,
        SmartDashesType? smartDashesType = null,
        SmartQuotesType? smartQuotesType = null,
        bool autocorrect = true,
        bool enableSuggestions = true,
        bool readOnly = false,
        bool autofocus = false,
        string obscuringCharacter = "•",
        bool obscureText = false,
        int? maxLines = 1,
        int? minLines = null,
        bool expands = false,
        int? maxLength = null,
        MaxLengthEnforcement? maxLengthEnforcement = null,
        AppPrivateCommandCallback? onAppPrivateCommand = null,
        Action<string>? onChanged = null,
        Action? onEditingComplete = null,
        Action<string>? onSubmitted = null,
        bool? enabled = null,
        Action? onTap = null,
        bool onTapAlwaysCalled = false,
        Action<PointerDownEvent>? onTapOutside = null,
        EdgeInsets? scrollPadding = null,
        MouseCursor? mouseCursor = null,
        TextFieldCounterBuilder? buildCounter = null,
        bool canRequestFocus = true,
        IReadOnlyList<TextInputFormatter>? inputFormatters = null,
        IReadOnlyList<string>? autofillHints = null,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        bool? cursorOpacityAnimates = null,
        Color? cursorColor = null,
        Color? cursorErrorColor = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        UndoHistoryController? undoController = null,
        string? restorationId = null,
        bool? enableInteractiveSelection = null,
        TextSelectionControls? selectionControls = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        SpellCheckConfiguration? spellCheckConfiguration = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        Action<TextSelection, SelectionChangedCause?>? onSelectionChanged = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        bool? ignorePointers = null,
        Key? key = null,
        bool? enableInlinePrediction = null) : base(key)
    {
        DragStartBehavior = dragStartBehavior;
        if (string.IsNullOrEmpty(obscuringCharacter) || obscuringCharacter.Length != 1)
            throw new ArgumentException("obscuringCharacter must contain exactly one UTF-16 character.", nameof(obscuringCharacter));
        if (maxLines.HasValue && maxLines.Value <= 0) throw new ArgumentOutOfRangeException(nameof(maxLines));
        if (minLines.HasValue && minLines.Value <= 0) throw new ArgumentOutOfRangeException(nameof(minLines));
        if (maxLines.HasValue && minLines.HasValue && minLines.Value > maxLines.Value)
            throw new ArgumentException("minLines cannot be greater than maxLines.", nameof(minLines));
        if (expands && (maxLines.HasValue || minLines.HasValue))
            throw new ArgumentException("minLines and maxLines must be null when expands is true.", nameof(expands));
        if (obscureText && maxLines != 1) throw new ArgumentException("Obscured fields cannot be multiline.", nameof(obscureText));
        if (maxLength.HasValue && maxLength.Value != NoMaxLength && maxLength.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxLength));

        Controller = controller;
        FocusNode = focusNode;
        Decoration = useDecoration ? decoration ?? new InputDecoration() : null;
        Style = style;
        TextAlign = textAlign;
        TextAlignVertical = textAlignVertical;
        TextDirection = textDirection;
        KeyboardType = keyboardType;
        TextInputAction = textInputAction;
        TextCapitalization = textCapitalization;
        SmartDashesType = smartDashesType;
        SmartQuotesType = smartQuotesType;
        Autocorrect = autocorrect;
        EnableSuggestions = enableSuggestions;
        ReadOnly = readOnly;
        Autofocus = autofocus;
        ObscuringCharacter = obscuringCharacter;
        ObscureText = obscureText;
        MaxLines = maxLines;
        MinLines = minLines;
        Expands = expands;
        MaxLength = maxLength;
        MaxLengthEnforcement = maxLengthEnforcement;
        OnAppPrivateCommand = onAppPrivateCommand;
        OnChanged = onChanged;
        OnEditingComplete = onEditingComplete;
        OnSubmitted = onSubmitted;
        Enabled = enabled;
        OnTap = onTap;
        OnTapAlwaysCalled = onTapAlwaysCalled;
        OnTapOutside = onTapOutside;
        ScrollPadding = scrollPadding ?? EdgeInsets.All(20);
        MouseCursor = mouseCursor;
        BuildCounter = buildCounter;
        CanRequestFocus = canRequestFocus;
        InputFormatters = inputFormatters;
        AutofillHints = autofillHints;
        CursorWidth = cursorWidth;
        CursorHeight = cursorHeight;
        CursorRadius = cursorRadius;
        CursorOpacityAnimates = cursorOpacityAnimates;
        UndoController = undoController;
        CursorColor = cursorColor;
        CursorErrorColor = cursorErrorColor;
        SelectionHeightStyle = selectionHeightStyle;
        SelectionWidthStyle = selectionWidthStyle;
        RestorationId = restorationId;
        EnableInlinePrediction = enableInlinePrediction;
        EnableInteractiveSelection = enableInteractiveSelection ?? (!readOnly || !obscureText);
        SelectionControls = selectionControls;
        ContextMenuBuilder = contextMenuBuilder ?? DefaultContextMenuBuilder;
        SpellCheckConfiguration = spellCheckConfiguration;
        MagnifierConfiguration = magnifierConfiguration ?? TextMagnifier.AdaptiveMagnifierConfiguration;
        OnSelectionChanged = onSelectionChanged;
        IgnorePointers = ignorePointers;
    }

    public TextEditingController? Controller { get; }
    public FocusNode? FocusNode { get; }
    public InputDecoration? Decoration { get; }
    public TextStyle? Style { get; }
    public TextAlign TextAlign { get; }
    public TextAlignVertical? TextAlignVertical { get; }
    public TextDirection? TextDirection { get; }
    public TextInputType? KeyboardType { get; }
    public TextInputActionType? TextInputAction { get; }
    public TextCapitalization TextCapitalization { get; }
    public SmartDashesType? SmartDashesType { get; }
    public SmartQuotesType? SmartQuotesType { get; }
    public bool Autocorrect { get; }
    public bool EnableSuggestions { get; }
    public bool ReadOnly { get; }
    public bool Autofocus { get; }

    /// <summary>Determines the way that drag start behavior is handled; passed to the
    /// <see cref="EditableText"/>.</summary>
    public DragStartBehavior DragStartBehavior { get; }
    public string ObscuringCharacter { get; }
    public bool ObscureText { get; }
    public int? MaxLines { get; }
    public int? MinLines { get; }
    public bool Expands { get; }
    public int? MaxLength { get; }

    /// <summary>How <see cref="MaxLength"/> is enforced; null uses
    /// <see cref="LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement"/>.</summary>
    public MaxLengthEnforcement? MaxLengthEnforcement { get; }

    /// <summary>Dart parity source: <c>TextField.onAppPrivateCommand</c>.</summary>
    public AppPrivateCommandCallback? OnAppPrivateCommand { get; }
    public Action<string>? OnChanged { get; }
    public Action? OnEditingComplete { get; }
    public Action<string>? OnSubmitted { get; }
    public bool? Enabled { get; }
    public Action? OnTap { get; }
    public bool OnTapAlwaysCalled { get; }
    public Action<PointerDownEvent>? OnTapOutside { get; }
    public EdgeInsets ScrollPadding { get; }
    public MouseCursor? MouseCursor { get; }
    public TextFieldCounterBuilder? BuildCounter { get; }
    public bool CanRequestFocus { get; }
    public IReadOnlyList<TextInputFormatter>? InputFormatters { get; }

    /// <summary>A list of strings that helps the autofill service identify the type of this field.
    /// </summary>
    /// <remarks>Pass <see cref="EditableText.AutofillDisabled"/> to turn autofill off, the way Dart
    /// passes <c>null</c>.</remarks>
    public IReadOnlyList<string>? AutofillHints { get; }

    public double CursorWidth { get; }
    public double? CursorHeight { get; }
    public Radius? CursorRadius { get; }
    public bool? CursorOpacityAnimates { get; }
    public UndoHistoryController? UndoController { get; }
    public Color? CursorColor { get; }
    public Color? CursorErrorColor { get; }

    /// <summary>Controls how tall the selection highlight boxes are computed to be; null uses
    /// <see cref="EditableText.DefaultSelectionHeightStyle"/>.</summary>
    public BoxHeightStyle? SelectionHeightStyle { get; }

    /// <summary>Controls how wide the selection highlight boxes are computed to be; null uses
    /// <see cref="EditableText.DefaultSelectionWidthStyle"/>.</summary>
    public BoxWidthStyle? SelectionWidthStyle { get; }

    public string? RestorationId { get; }
    public bool EnableInteractiveSelection { get; }
    public TextSelectionControls? SelectionControls { get; }
    public EditableTextContextMenuBuilder? ContextMenuBuilder { get; }
    public SpellCheckConfiguration? SpellCheckConfiguration { get; }
    public TextMagnifierConfiguration MagnifierConfiguration { get; }
    public Action<TextSelection, SelectionChangedCause?>? OnSelectionChanged { get; }

    /// <summary>Determines whether this widget ignores pointer events; null ignores them while the
    /// field is disabled. Dart's <c>TextField.ignorePointers</c>.</summary>
    public bool? IgnorePointers { get; }

    /// <summary>Whether to enable inline text prediction on iOS 17 and later; null leaves the choice to
    /// the platform. Dart's <c>TextField.enableInlinePrediction</c>.</summary>
    public bool? EnableInlinePrediction { get; }

    public override State CreateState() => new TextFieldState();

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

    public static TextStyle MaterialMisspelledTextStyle { get; } = new(Color: Colors.Red);

    public static Widget DefaultSpellCheckSuggestionsToolbarBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        return SpellCheckSuggestionsToolbar.EditableText(editableTextState);
    }

    public static SpellCheckConfiguration InferAndroidSpellCheckConfiguration(
        SpellCheckConfiguration? configuration)
    {
        if (configuration is null || !configuration.SpellCheckEnabled) return SpellCheckConfiguration.Disabled;
        return configuration.CopyWith(
            misspelledTextStyle: configuration.MisspelledTextStyle ?? MaterialMisspelledTextStyle,
            spellCheckSuggestionsToolbarBuilder: configuration.SpellCheckSuggestionsToolbarBuilder
                                                    ?? DefaultSpellCheckSuggestionsToolbarBuilder);
    }

    /// Dart's `_TextFieldSelectionGestureDetectorBuilder`: a user tap calls <see cref="OnTap"/>.
    private sealed class TextFieldSelectionGestureDetectorBuilder(TextFieldState state)
        : TextSelectionGestureDetectorBuilder(state)
    {
        protected override bool OnUserTapAlwaysCalled => state.Current.OnTapAlwaysCalled;

        protected override void OnUserTap() => state.Current.OnTap?.Invoke();
    }

    private sealed class TextFieldState : RestorationState<TextField>, ITextSelectionGestureDetectorBuilderDelegate
    {
        private readonly GlobalKey<EditableText.EditableTextState> _editableTextKey =
            new GlobalObjectKey<EditableText.EditableTextState>(new object());
        private TextFieldSelectionGestureDetectorBuilder? _selectionGestureDetectorBuilder;
        private bool _showSelectionHandles;
        private TextEditingController? _controller;
        private RestorableTextEditingController? _restorableController;
        private FocusNode? _focusNode;
        private bool _ownsController;
        private bool _ownsFocusNode;
        private bool _hovering;
        private MouseCursor? _resolvedMouseCursor;
        internal TextField Current => (TextField)StateWidget;

        protected override string? RestorationId => Current.RestorationId;

        public GlobalKey<EditableText.EditableTextState> EditableTextKey => _editableTextKey;

        /// Dart sets `forcePressEnabled` in `build`: only iOS has force press.
        public bool ForcePressEnabled => PlatformDefaults.TargetPlatform == TargetPlatform.IOS;

        public bool SelectionEnabled =>
            Current.EnableInteractiveSelection && (Current.Enabled ?? Current.Decoration?.Enabled ?? true);

        public override void InitState()
        {
            _selectionGestureDetectorBuilder = new TextFieldSelectionGestureDetectorBuilder(this);
            AttachController(Current.Controller);
            AttachFocusNode(Current.FocusNode);
            _focusNode!.CanRequestFocus = Current.CanRequestFocus && IsEnabled;
        }

        private bool IsEnabled => Current.Enabled ?? Current.Decoration?.Enabled ?? true;

        /// Dart's `_canRequestFocus`: directional navigation can always focus the field.
        private bool CanRequestFocus
        {
            get
            {
                NavigationMode mode = MediaQuery.MaybeNavigationModeOf(Context) ?? NavigationMode.Traditional;
                return mode switch
                {
                    NavigationMode.Directional => true,
                    _ => Current.CanRequestFocus && IsEnabled,
                };
            }
        }

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            _focusNode!.CanRequestFocus = CanRequestFocus;
        }

        private bool ShouldShowSelectionHandles(SelectionChangedCause? cause)
        {
            // When the text field is activated by something that doesn't trigger the selection
            // toolbar, we shouldn't show the handles either.
            if (!_selectionGestureDetectorBuilder!.ShouldShowSelectionToolbar
                || !_selectionGestureDetectorBuilder.ShouldShowSelectionHandles)
            {
                return false;
            }

            if (cause == SelectionChangedCause.Keyboard)
            {
                return false;
            }

            if (Current.ReadOnly && _controller!.Selection.IsCollapsed)
            {
                return false;
            }

            if (!(Current.Enabled ?? Current.Decoration?.Enabled ?? true))
            {
                return false;
            }

            if (cause is SelectionChangedCause.LongPress or SelectionChangedCause.StylusHandwriting)
            {
                return true;
            }

            return _controller!.Text.Length > 0;
        }

        private void HandleSelectionHandleTapped()
        {
            if (_controller!.Selection.IsCollapsed)
            {
                _editableTextKey.CurrentState!.ToggleToolbar();
            }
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
                _editableTextKey.CurrentState?.BringIntoView(selection.Extent);
            }

            switch (PlatformDefaults.TargetPlatform)
            {
                case TargetPlatform.MacOS:
                case TargetPlatform.Linux:
                case TargetPlatform.Windows:
                    if (cause == SelectionChangedCause.Drag)
                    {
                        _editableTextKey.CurrentState?.HideToolbar();
                    }

                    break;
            }

            Current.OnSelectionChanged?.Invoke(selection, cause);
        }

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            if (_restorableController is not null) RegisterForRestoration(_restorableController, "controller");
        }

        public override void DidUpdateWidget(TextField oldWidget)
        {
            base.DidUpdateWidget(oldWidget);
            var old = (TextField)oldWidget;
            if (!ReferenceEquals(old.Controller, Current.Controller))
            {
                TextEditingValue? previousValue = old.Controller?.Value;
                DetachController();
                AttachController(Current.Controller, previousValue);
            }
            if (!ReferenceEquals(old.FocusNode, Current.FocusNode)) { DetachFocusNode(); AttachFocusNode(Current.FocusNode); }
            _focusNode!.CanRequestFocus = CanRequestFocus;
        }

        public override Widget Build(BuildContext context)
        {
            DebugAssertions.Assert(MaterialDebug.DebugCheckHasMaterialLocalizations(context));
            EnsureController();
            var theme = Theme.Of(context);
            DefaultSelectionStyle selectionStyle = DefaultSelectionStyle.Of(context);
            bool enabled = Current.Enabled ?? Current.Decoration?.Enabled ?? true;
            _resolvedMouseCursor = Current.MouseCursor
                                   ?? selectionStyle.MouseCursor
                                   ?? (enabled ? SystemMouseCursors.Text : SystemMouseCursors.Basic);
            // Dart's `_TextFieldState.build` platform switch: iOS/macOS resolve the selection colors
            // against the ambient `CupertinoTheme`, every other platform against the color scheme.
            // `TextSelectionTheme` is not read here — it reaches the field as the
            // `DefaultSelectionStyle` that `Theme`/`MaterialApp`/`TextSelectionTheme` insert.
            Color primaryColor = PlatformPrimaryColor(context, theme);
            Color cursorColor = HasError
                ? ErrorColor(theme)
                : Current.CursorColor ?? selectionStyle.CursorColor ?? primaryColor;
            Color selectionColor = selectionStyle.SelectionColor ?? ApplyOpacity(primaryColor, 0.40);
            // Dart's platform switch: Apple platforms paint a rounded caret above the text, shifted by
            // iOSHorizontalOffset device pixels; only iOS fades it.
            bool applePlatform = theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS;
            bool cursorOpacityAnimates = Current.CursorOpacityAnimates ?? theme.Platform == TargetPlatform.IOS;
            Radius? cursorRadius = Current.CursorRadius ?? (applePlatform ? Radius.Circular(2.0) : null);
            Offset? cursorOffset = applePlatform
                ? new Offset(IOSHorizontalOffset / MediaQuery.DevicePixelRatioOf(context), 0)
                : null;
            // Dart resolves the input style with the field's interaction states.
            var states = new HashSet<WidgetState>();
            if (!enabled) states.Add(WidgetState.Disabled);
            if (_hovering) states.Add(WidgetState.Hovered);
            if (_focusNode!.HasFocus) states.Add(WidgetState.Focused);
            if (HasError) states.Add(WidgetState.Error);
            TextStyle defaultStyle = theme.UseMaterial3 ? theme.TextTheme.BodyLarge : theme.TextTheme.TitleMedium;
            Color? stateColor = enabled ? defaultStyle.Color
                : theme.UseMaterial3
                    ? defaultStyle.Color is { } color ? ApplyOpacity(color, 0.38) : null
                    : theme.DisabledColor;
            TextStyle? providedStyle = WidgetStateProperty<TextStyle?>.ResolveAs(Current.Style, states);
            TextStyle baseStyle = defaultStyle.CopyWith(color: stateColor).Merge(providedStyle);
            bool multiline = Current.MaxLines != 1;
            // Dart's `formatters`: the length limit is one more input formatter.
            List<TextInputFormatter> formatters = [.. Current.InputFormatters ?? []];
            if (Current.MaxLength is { } maxLength)
            {
                formatters.Add(new LengthLimitingTextInputFormatter(
                    maxLength,
                    maxLengthEnforcement: EffectiveMaxLengthEnforcement));
            }
            SpellCheckConfiguration spellCheckConfiguration = InferAndroidSpellCheckConfiguration(
                Current.SpellCheckConfiguration);
            TextSelectionControls selectionControls = Current.SelectionControls
                                                       ?? PlatformSelectionControls(theme.Platform);

            Widget editable = new EditableText(
                controller: _controller!,
                focusNode: _focusNode!,
                style: baseStyle,
                cursorColor: cursorColor,
                backgroundCursorColor: CupertinoColors.InactiveGray,
                onSelectionHandleTapped: HandleSelectionHandleTapped,
                dragStartBehavior: Current.DragStartBehavior,
                onChanged: Current.OnChanged,
                autofocus: Current.Autofocus,
                minLines: Current.MinLines,
                maxLines: Current.MaxLines,
                expands: Current.Expands,
                selectionColor: selectionColor,
                mouseCursor: _resolvedMouseCursor,
                readOnly: Current.ReadOnly || !enabled,
                obscureText: Current.ObscureText,
                obscuringCharacter: Current.ObscuringCharacter,
                onEditingComplete: Current.OnEditingComplete,
                onSubmitted: Current.OnSubmitted,
                onAppPrivateCommand: Current.OnAppPrivateCommand,
                textAlign: Current.TextAlign,
                textDirection: Current.TextDirection,
                keyboardType: ResolveKeyboardType(Current.KeyboardType, multiline),
                textInputAction: Current.TextInputAction,
                textCapitalization: Current.TextCapitalization,
                smartDashesType: Current.SmartDashesType,
                smartQuotesType: Current.SmartQuotesType,
                scrollPadding: Current.ScrollPadding,
                autocorrect: Current.Autocorrect,
                enableSuggestions: Current.EnableSuggestions,
                enableInlinePrediction: Current.EnableInlinePrediction,
                inputFormatters: formatters,
                autofillHints: Current.AutofillHints,
                cursorWidth: Current.CursorWidth,
                cursorHeight: Current.CursorHeight,
                cursorRadius: cursorRadius,
                cursorOpacityAnimates: cursorOpacityAnimates,
                cursorOffset: cursorOffset,
                paintCursorAboveText: applePlatform,
                selectionHeightStyle: Current.SelectionHeightStyle,
                selectionWidthStyle: Current.SelectionWidthStyle,
                undoController: Current.UndoController,
                enableInteractiveSelection: Current.EnableInteractiveSelection,
                contextMenuBuilder: Current.ContextMenuBuilder,
                selectionControls: Current.EnableInteractiveSelection ? selectionControls : null,
                spellCheckConfiguration: spellCheckConfiguration,
                magnifierConfiguration: Current.MagnifierConfiguration,
                onSelectionChanged: HandleSelectionChanged,
                showSelectionHandles: _showSelectionHandles,
                onTapOutside: Current.OnTapOutside,
                rendererIgnoresPointer: true,
                autocorrectionTextRectColor: theme.Platform == TargetPlatform.IOS ? selectionColor : null,
                restorationId: "editable",
                key: _editableTextKey);

            editable = new RepaintBoundary(new UnmanagedRestorationScope(bucket: Bucket, child: editable));

            Widget result;
            if (Current.Decoration is null)
            {
                result = editable;
            }
            else
            {
                string? generatedCounter = Current.MaxLength.HasValue
                    ? Current.MaxLength == NoMaxLength ? TextLength(_controller!.Text).ToString() : $"{TextLength(_controller!.Text)}/{Current.MaxLength}"
                    : null;
                var decoration = Current.Decoration.WithRuntime(
                        enabled,
                        Current.BuildCounter is null ? generatedCounter : null)
                    with
                    {
                        // Dart's `_getEffectiveDecoration`: the hint wraps like the field itself.
                        HintMaxLines = Current.Decoration.HintMaxLines
                                       ?? InputDecorationTheme.Of(context).HintMaxLines
                                       ?? Current.MaxLines,
                    };
                if (Current.BuildCounter is not null)
                {
                    decoration = decoration.WithCounter(
                        Current.BuildCounter(context, TextLength(_controller!.Text), Current.MaxLength, _focusNode!.HasFocus));
                }
                result = new InputDecorator(
                    decoration: decoration,
                    baseStyle: baseStyle,
                    textAlign: Current.TextAlign,
                    textAlignVertical: Current.TextAlignVertical,
                    isFocused: _focusNode!.HasFocus,
                    isHovering: _hovering,
                    expands: Current.Expands,
                    isEmpty: string.IsNullOrEmpty(_controller!.Text),
                    child: editable);
            }

            Action? handleDidGainAccessibilityFocus = null;
            Action? handleDidLoseAccessibilityFocus = null;
            if (theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS)
            {
                handleDidGainAccessibilityFocus = () =>
                {
                    // Automatically activate the TextField when it receives accessibility focus.
                    if (!_focusNode!.HasFocus && _focusNode.CanRequestFocus)
                    {
                        _focusNode.RequestFocus();
                    }
                };
                handleDidLoseAccessibilityFocus = () => _focusNode!.Unfocus();
            }

            int? semanticsMaxValueLength;
            if (EffectiveMaxLengthEnforcement != UI.MaxLengthEnforcement.None
                && Current.MaxLength is > 0)
            {
                semanticsMaxValueLength = Current.MaxLength;
            }
            else
            {
                semanticsMaxValueLength = null;
            }

            // Dart's `_TextFieldState.build` wraps the field in a `MouseRegion` that carries the
            // resolved cursor and reports hover; the cursor belongs to the region.
            return new MouseRegion(
                cursor: _resolvedMouseCursor ?? SystemMouseCursors.Text,
                onEnter: _ => BeginHover(),
                onExit: _ => EndHover(),
                child: new TextFieldTapRegion(
                    child: new IgnorePointer(
                        ignoring: Current.IgnorePointers ?? !enabled,
                        child: new AnimatedBuilder(
                            animation: _controller!, // changes the _currentLength
                            builder: (_, child) => new Semantics(
                                enabled: enabled,
                                maxValueLength: semanticsMaxValueLength,
                                currentValueLength: CurrentLength,
                                onTap: Current.ReadOnly ? null : HandleSemanticsTap,
                                onDidGainAccessibilityFocus: handleDidGainAccessibilityFocus,
                                onDidLoseAccessibilityFocus: handleDidLoseAccessibilityFocus,
                                onFocus: enabled ? HandleSemanticsFocus : null,
                                child: child),
                            child: _selectionGestureDetectorBuilder!.BuildGestureDetector(
                                behavior: HitTestBehavior.Translucent,
                                child: result)))));
        }

        /// Dart's `_TextFieldState._currentLength`.
        private int CurrentLength => TextLength(_controller!.Value.Text);

        /// Dart's `_requestKeyboard`.
        private void RequestKeyboard() => _editableTextKey.CurrentState?.RequestKeyboard();

        /// The semantics `onTap` of Dart's `_TextFieldState.build`.
        private void HandleSemanticsTap()
        {
            if (!_controller!.Selection.IsValid)
            {
                _controller.Selection = TextSelection.Collapsed(_controller.Text.Length);
            }

            RequestKeyboard();
        }

        /// The semantics `onFocus` of Dart's `_TextFieldState.build`.
        private void HandleSemanticsFocus()
        {
            DebugAssertions.Assert(
                _focusNode!.CanRequestFocus,
                "Received SemanticsAction.focus from the engine. However, the FocusNode "
                + "of this text field cannot gain focus. This likely indicates a bug. "
                + "If this text field cannot be focused (e.g. because it is not "
                + "enabled), then its corresponding semantics node must be configured "
                + "such that the assistive technology cannot request focus on it.");

            if (_focusNode.CanRequestFocus && !_focusNode.HasFocus)
            {
                _focusNode.RequestFocus();
            }
            else if (!Current.ReadOnly)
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

        public override void Dispose()
        {
            DetachController(unregister: false);
            DetachFocusNode();
            base.Dispose();
        }

        private void AttachController(TextEditingController? external, TextEditingValue? value = null)
        {
            if (external is null)
            {
                // Dart's `_TextFieldState._createLocalController`: the owned controller is restorable
                // so `restorationId` survives a state restoration. Its value only becomes readable
                // once `RestoreState` has registered it, so it is resolved lazily in `Build`.
                _restorableController = value is null
                    ? new RestorableTextEditingController()
                    : RestorableTextEditingController.FromValue(value.Value);
                if (!RestorePending) RegisterForRestoration(_restorableController, "controller");
                _ownsController = true;
                return;
            }

            _controller = external;
            _ownsController = false;
            _controller.AddListener(Changed);
        }

        /// <summary>Binds to the restorable controller's current value, re-binding after a restore.</summary>
        private void EnsureController()
        {
            if (_restorableController is null) return;
            TextEditingController restored = _restorableController.Value;
            if (ReferenceEquals(_controller, restored)) return;
            _controller?.RemoveListener(Changed);
            _controller = restored;
            _controller.AddListener(Changed);
        }
        private void DetachController(bool unregister = true)
        {
            _controller?.RemoveListener(Changed);
            if (_ownsController)
            {
                if (_restorableController is not null)
                {
                    if (unregister && _restorableController.RegisteredRestorationId is not null)
                        UnregisterFromRestoration(_restorableController);
                    _restorableController.Dispose();
                    _restorableController = null;
                }
                else
                {
                    _controller?.Dispose();
                }
            }
            _controller = null; _ownsController = false;
        }
        private void AttachFocusNode(FocusNode? external)
        {
            _focusNode = external ?? new FocusNode(); _ownsFocusNode = external is null; _focusNode.AddListener(Changed);
        }
        private void DetachFocusNode()
        {
            if (_focusNode is null) return; _focusNode.RemoveListener(Changed);
            if (_ownsFocusNode) _focusNode.Dispose(); _focusNode = null; _ownsFocusNode = false;
        }
        private void BeginHover()
        {
            if (!_hovering) SetState(() => _hovering = true);
        }
        private void EndHover()
        {
            if (_hovering && Mounted) SetState(() => _hovering = false); else _hovering = false;
        }
        private void Changed() { if (Mounted) SetState(() => { }); }
        private static int TextLength(string value) => new StringInfo(value).LengthInTextElements;

        /// <summary>Dart's `_TextFieldState._hasIntrinsicError`: the counter is over `maxLength`.</summary>
        private bool HasIntrinsicError
        {
            get
            {
                if (Current.MaxLength is not > 0) return false;
                if (Current.Controller is null && RestorePending) return false;
                return TextLength(_controller?.Text ?? string.Empty) > Current.MaxLength;
            }
        }

        /// <summary>Dart's `_TextFieldState._hasError`.</summary>
        /// Dart's `_effectiveMaxLengthEnforcement`.
        private MaxLengthEnforcement EffectiveMaxLengthEnforcement =>
            Current.MaxLengthEnforcement ?? LengthLimitingTextInputFormatter.GetDefaultMaxLengthEnforcement();

        private bool HasError => Current.Decoration?.ErrorText is not null
                                 || Current.Decoration?.Error is not null
                                 || HasIntrinsicError;

        /// <summary>Dart's `_TextFieldState._errorColor`.</summary>
        private Color ErrorColor(ThemeData theme)
        {
            return Current.CursorErrorColor
                   ?? Current.Decoration?.ErrorStyle?.Color
                   ?? theme.ColorScheme.Error;
        }

        private static Color PlatformPrimaryColor(BuildContext context, ThemeData theme)
        {
            // Dart reaches the Cupertino primary through the `MaterialBasedCupertinoThemeData` that
            // `Theme` installs, which defers to `colorScheme.primary` when no Cupertino override is
            // present.
            return theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS
                ? CupertinoTheme.Of(context).PrimaryColor
                : theme.ColorScheme.Primary;
        }

        private static TextSelectionControls PlatformSelectionControls(TargetPlatform platform)
        {
#pragma warning disable CS0618 // Flutter's platform defaults intentionally use the deprecated handle-only surface.
            return platform switch
            {
                TargetPlatform.IOS => CupertinoTextSelectionHandleControls.Instance,
                TargetPlatform.MacOS => CupertinoDesktopTextSelectionControls.HandleControls,
                TargetPlatform.Linux or TargetPlatform.Windows => DesktopTextSelectionControls.HandleControls,
                _ => MaterialTextSelectionHandleControls.Instance,
            };
#pragma warning restore CS0618
        }

        private static TextInputType ResolveKeyboardType(TextInputType? keyboardType, bool multiline)
        {
            return keyboardType ?? (multiline ? TextInputType.Multiline : TextInputType.Text);
        }


private static Color ApplyOpacity(Color c, double opacity) => c.WithOpacity(opacity);
    }
}
