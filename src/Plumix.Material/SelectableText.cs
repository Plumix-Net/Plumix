using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/selectable_text.dart

/// Dart's `_TextSpanEditingController`: the text is the span itself, without the composing underline.
internal sealed class TextSpanEditingController(TextSpan textSpan)
    : TextEditingController(text: textSpan.ToPlainText(includeSemanticsLabels: false))
{
    internal TextSpan TextSpan { get; } = textSpan;

    public override TextSpan BuildTextSpan(BuildContext context, TextStyle? style, bool withComposing)
    {
        // This does not care about composing.
        return new TextSpan(style: style, children: [TextSpan]);
    }

    public override string Text
    {
        get => base.Text;
        // This should never be reached.
        set => throw new NotImplementedException();
    }
}

/// <summary>A run of selectable text with a single style.</summary>
public class SelectableText : StatefulWidget
{
    /// <summary>An eyeballed value that moves the cursor slightly left of where it is rendered for text on
    /// Android so its positioning more accurately matches the native iOS text cursor positioning, in device
    /// pixels. Dart's <c>iOSHorizontalOffset</c>.</summary>
    public const int IOSHorizontalOffset = -2;

    /// <summary>Creates a selectable text widget with a single style.</summary>
    public SelectableText(
        string data,
        FocusNode? focusNode = null,
        TextStyle? style = null,
        StrutStyle? strutStyle = null,
        TextAlign? textAlign = null,
        TextDirection? textDirection = null,
        double? textScaleFactor = null,
        TextScaler? textScaler = null,
        bool showCursor = false,
        bool autofocus = false,
        ToolbarOptions? toolbarOptions = null,
        int? minLines = null,
        int? maxLines = null,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        Color? cursorColor = null,
        Color? selectionColor = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        bool enableInteractiveSelection = true,
        TextSelectionControls? selectionControls = null,
        Action? onTap = null,
        ScrollPhysics? scrollPhysics = null,
        ScrollBehavior? scrollBehavior = null,
        string? semanticsLabel = null,
        TextHeightBehavior? textHeightBehavior = null,
        TextWidthBasis? textWidthBasis = null,
        Action<TextSelection, SelectionChangedCause?>? onSelectionChanged = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        Key? key = null)
        : this(
            data ?? throw new ArgumentNullException(nameof(data)),
            null,
            focusNode,
            style,
            strutStyle,
            textAlign,
            textDirection,
            textScaleFactor,
            textScaler,
            showCursor,
            autofocus,
            toolbarOptions,
            minLines,
            maxLines,
            cursorWidth,
            cursorHeight,
            cursorRadius,
            cursorColor,
            selectionColor,
            selectionHeightStyle,
            selectionWidthStyle,
            dragStartBehavior,
            enableInteractiveSelection,
            selectionControls,
            onTap,
            scrollPhysics,
            scrollBehavior,
            semanticsLabel,
            textHeightBehavior,
            textWidthBasis,
            onSelectionChanged,
            contextMenuBuilder,
            magnifierConfiguration,
            key)
    {
    }

    private SelectableText(
        string? data,
        TextSpan? textSpan,
        FocusNode? focusNode,
        TextStyle? style,
        StrutStyle? strutStyle,
        TextAlign? textAlign,
        TextDirection? textDirection,
        double? textScaleFactor,
        TextScaler? textScaler,
        bool showCursor,
        bool autofocus,
        ToolbarOptions? toolbarOptions,
        int? minLines,
        int? maxLines,
        double cursorWidth,
        double? cursorHeight,
        Radius? cursorRadius,
        Color? cursorColor,
        Color? selectionColor,
        BoxHeightStyle? selectionHeightStyle,
        BoxWidthStyle? selectionWidthStyle,
        DragStartBehavior dragStartBehavior,
        bool enableInteractiveSelection,
        TextSelectionControls? selectionControls,
        Action? onTap,
        ScrollPhysics? scrollPhysics,
        ScrollBehavior? scrollBehavior,
        string? semanticsLabel,
        TextHeightBehavior? textHeightBehavior,
        TextWidthBasis? textWidthBasis,
        Action<TextSelection, SelectionChangedCause?>? onSelectionChanged,
        EditableTextContextMenuBuilder? contextMenuBuilder,
        TextMagnifierConfiguration? magnifierConfiguration,
        Key? key) : base(key)
    {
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

        if (textScaler is not null && textScaleFactor is not null)
        {
            throw new ArgumentException(
                "textScaleFactor is deprecated and cannot be specified when textScaler is specified.",
                nameof(textScaleFactor));
        }

        Data = data;
        TextSpan = textSpan;
        FocusNode = focusNode;
        Style = style;
        StrutStyle = strutStyle;
        TextAlign = textAlign;
        TextDirection = textDirection;
        TextScaleFactor = textScaleFactor;
        TextScaler = textScaler;
        ShowCursor = showCursor;
        Autofocus = autofocus;
        ToolbarOptions = toolbarOptions;
        MinLines = minLines;
        MaxLines = maxLines;
        CursorWidth = cursorWidth;
        CursorHeight = cursorHeight;
        CursorRadius = cursorRadius;
        CursorColor = cursorColor;
        SelectionColor = selectionColor;
        SelectionHeightStyle = selectionHeightStyle;
        SelectionWidthStyle = selectionWidthStyle;
        DragStartBehavior = dragStartBehavior;
        EnableInteractiveSelection = enableInteractiveSelection;
        SelectionControls = selectionControls;
        OnTap = onTap;
        ScrollPhysics = scrollPhysics;
        ScrollBehavior = scrollBehavior;
        SemanticsLabel = semanticsLabel;
        TextHeightBehavior = textHeightBehavior;
        TextWidthBasis = textWidthBasis;
        OnSelectionChanged = onSelectionChanged;
        ContextMenuBuilder = contextMenuBuilder ?? DefaultContextMenuBuilder;
        MagnifierConfiguration = magnifierConfiguration;
    }

    /// <summary>Creates a selectable text widget with a <see cref="Painting.TextSpan"/>. Dart's
    /// <c>SelectableText.rich</c>.</summary>
    public static SelectableText Rich(
        TextSpan textSpan,
        FocusNode? focusNode = null,
        TextStyle? style = null,
        StrutStyle? strutStyle = null,
        TextAlign? textAlign = null,
        TextDirection? textDirection = null,
        double? textScaleFactor = null,
        TextScaler? textScaler = null,
        bool showCursor = false,
        bool autofocus = false,
        ToolbarOptions? toolbarOptions = null,
        int? minLines = null,
        int? maxLines = null,
        double cursorWidth = 2.0,
        double? cursorHeight = null,
        Radius? cursorRadius = null,
        Color? cursorColor = null,
        Color? selectionColor = null,
        BoxHeightStyle? selectionHeightStyle = null,
        BoxWidthStyle? selectionWidthStyle = null,
        DragStartBehavior dragStartBehavior = DragStartBehavior.Start,
        bool enableInteractiveSelection = true,
        TextSelectionControls? selectionControls = null,
        Action? onTap = null,
        ScrollPhysics? scrollPhysics = null,
        ScrollBehavior? scrollBehavior = null,
        string? semanticsLabel = null,
        TextHeightBehavior? textHeightBehavior = null,
        TextWidthBasis? textWidthBasis = null,
        Action<TextSelection, SelectionChangedCause?>? onSelectionChanged = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        Key? key = null)
    {
        ArgumentNullException.ThrowIfNull(textSpan);
        return new SelectableText(
            null,
            textSpan,
            focusNode,
            style,
            strutStyle,
            textAlign,
            textDirection,
            textScaleFactor,
            textScaler,
            showCursor,
            autofocus,
            toolbarOptions,
            minLines,
            maxLines,
            cursorWidth,
            cursorHeight,
            cursorRadius,
            cursorColor,
            selectionColor,
            selectionHeightStyle,
            selectionWidthStyle,
            dragStartBehavior,
            enableInteractiveSelection,
            selectionControls,
            onTap,
            scrollPhysics,
            scrollBehavior,
            semanticsLabel,
            textHeightBehavior,
            textWidthBasis,
            onSelectionChanged,
            contextMenuBuilder,
            magnifierConfiguration,
            key);
    }

    /// <summary>The text to display; null when a <see cref="TextSpan"/> is provided instead.</summary>
    public string? Data { get; }

    /// <summary>The text to display as a <see cref="Painting.TextSpan"/>; null when <see cref="Data"/> is
    /// provided instead.</summary>
    public TextSpan? TextSpan { get; }

    /// <summary>Defines the focus for this widget; null makes the widget create its own, which tab traversal skips.
    /// </summary>
    public FocusNode? FocusNode { get; }

    /// <summary>The style to use for the text; null uses the ambient <see cref="DefaultTextStyle"/>.</summary>
    public TextStyle? Style { get; }

    /// <summary>The strut style used for the vertical layout.</summary>
    public StrutStyle? StrutStyle { get; }

    /// <summary>How the text should be aligned horizontally.</summary>
    public TextAlign? TextAlign { get; }

    /// <summary>The directionality of the text.</summary>
    public TextDirection? TextDirection { get; }

    /// <summary>Deprecated in Flutter; use <see cref="TextScaler"/>.</summary>
    public double? TextScaleFactor { get; }

    /// <summary>The font scaling strategy to use; null uses the ambient one.</summary>
    public TextScaler? TextScaler { get; }

    /// <summary>Whether to show the cursor.</summary>
    public bool ShowCursor { get; }

    /// <summary>Whether this text should focus itself if nothing else is already focused.</summary>
    public bool Autofocus { get; }

    /// <summary>Deprecated in Flutter; use <see cref="ContextMenuBuilder"/>.</summary>
    public ToolbarOptions? ToolbarOptions { get; }

    /// <summary>The minimum number of lines to occupy.</summary>
    public int? MinLines { get; }

    /// <summary>The maximum number of lines to show at one time.</summary>
    public int? MaxLines { get; }

    /// <summary>How thick the cursor will be.</summary>
    public double CursorWidth { get; }

    /// <summary>How tall the cursor will be.</summary>
    public double? CursorHeight { get; }

    /// <summary>How rounded the corners of the cursor should be.</summary>
    public Radius? CursorRadius { get; }

    /// <summary>The color of the cursor.</summary>
    public Color? CursorColor { get; }

    /// <summary>The color to use when painting the selection.</summary>
    public Color? SelectionColor { get; }

    /// <summary>Controls how tall the selection highlight boxes are computed to be; null uses
    /// <see cref="EditableText.DefaultSelectionHeightStyle"/>.</summary>
    public BoxHeightStyle? SelectionHeightStyle { get; }

    /// <summary>Controls how wide the selection highlight boxes are computed to be; null uses
    /// <see cref="EditableText.DefaultSelectionWidthStyle"/>.</summary>
    public BoxWidthStyle? SelectionWidthStyle { get; }

    /// <summary>Determines the way that drag start behavior is handled.</summary>
    public DragStartBehavior DragStartBehavior { get; }

    /// <summary>Whether to enable user interface affordances for changing the text selection.</summary>
    public bool EnableInteractiveSelection { get; }

    /// <summary>Optional delegate for building the text selection handles.</summary>
    public TextSelectionControls? SelectionControls { get; }

    /// <summary>Called when the user taps on this selectable text.</summary>
    public Action? OnTap { get; }

    /// <summary>The scroll physics of the text's own scrollable.</summary>
    public ScrollPhysics? ScrollPhysics { get; }

    /// <summary>The scroll behavior of the text's own scrollable.</summary>
    public ScrollBehavior? ScrollBehavior { get; }

    /// <summary>An alternative semantics label for this text.</summary>
    public string? SemanticsLabel { get; }

    /// <summary>Defines how to apply <see cref="TextStyle.Height"/> over and under the text.</summary>
    public TextHeightBehavior? TextHeightBehavior { get; }

    /// <summary>Defines how to measure the width of the rendered text.</summary>
    public TextWidthBasis? TextWidthBasis { get; }

    /// <summary>Called when the user changes the selection of text.</summary>
    public Action<TextSelection, SelectionChangedCause?>? OnSelectionChanged { get; }

    /// <summary>Builds the text selection toolbar when requested by the user; defaults to
    /// <see cref="AdaptiveTextSelectionToolbar"/>.</summary>
    public EditableTextContextMenuBuilder? ContextMenuBuilder { get; }

    /// <summary>The magnifier shown while dragging; null uses
    /// <see cref="TextMagnifier.AdaptiveMagnifierConfiguration"/>.</summary>
    public TextMagnifierConfiguration? MagnifierConfiguration { get; }

    /// <summary>Same as <see cref="EnableInteractiveSelection"/>.</summary>
    public bool SelectionEnabled => EnableInteractiveSelection;

    private static Widget DefaultContextMenuBuilder(
        BuildContext context,
        EditableText.EditableTextState editableTextState)
    {
        return AdaptiveTextSelectionToolbar.EditableText(editableTextState);
    }

    public override State CreateState() => new SelectableTextState();

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        object nullDefault = DiagnosticsDefaults.NullValue;
        properties.Add(new DiagnosticsProperty<string>("data", Data, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<string>(
            "semanticsLabel", SemanticsLabel, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<FocusNode>("focusNode", FocusNode, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextStyle>("style", Style, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<bool>("autofocus", Autofocus, defaultValue: false));
        properties.Add(new DiagnosticsProperty<bool>("showCursor", ShowCursor, defaultValue: false));
        properties.Add(new IntProperty("minLines", MinLines, defaultValue: nullDefault));
        properties.Add(new IntProperty("maxLines", MaxLines, defaultValue: nullDefault));
        properties.Add(new EnumProperty<TextAlign>("textAlign", TextAlign, defaultValue: nullDefault));
        properties.Add(new EnumProperty<TextDirection>(
            "textDirection", TextDirection, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("textScaleFactor", TextScaleFactor, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextScaler>("textScaler", TextScaler, defaultValue: nullDefault));
        properties.Add(new DoubleProperty("cursorWidth", CursorWidth, defaultValue: 2.0));
        properties.Add(new DoubleProperty("cursorHeight", CursorHeight, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Radius?>("cursorRadius", CursorRadius, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Color?>("cursorColor", CursorColor, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<Color?>(
            "selectionColor", SelectionColor, defaultValue: nullDefault));
        properties.Add(new FlagProperty(
            "selectionEnabled",
            value: SelectionEnabled,
            defaultValue: true,
            ifFalse: "selection disabled"));
        properties.Add(new DiagnosticsProperty<TextSelectionControls>(
            "selectionControls", SelectionControls, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ScrollPhysics>(
            "scrollPhysics", ScrollPhysics, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<ScrollBehavior>(
            "scrollBehavior", ScrollBehavior, defaultValue: nullDefault));
        properties.Add(new DiagnosticsProperty<TextHeightBehavior?>(
            "textHeightBehavior", TextHeightBehavior, defaultValue: nullDefault));
    }
}

/// Dart's `_SelectableTextSelectionGestureDetectorBuilder`: a single tap up calls
/// <see cref="SelectableText.OnTap"/>.
internal sealed class SelectableTextSelectionGestureDetectorBuilder(SelectableTextState state)
    : TextSelectionGestureDetectorBuilder(state)
{
    protected override void OnSingleTapUp(TapDragUpDetails details)
    {
        if (!Delegate.SelectionEnabled)
        {
            return;
        }

        base.OnSingleTapUp(details);
        state.Widget.OnTap?.Invoke();
    }
}

internal sealed class SelectableTextState : State<SelectableText>, ITextSelectionGestureDetectorBuilderDelegate
{
    private TextSpanEditingController? _controller;
    private FocusNode? _focusNode;
    private bool _showSelectionHandles;
    private SelectableTextSelectionGestureDetectorBuilder? _selectionGestureDetectorBuilder;

    private EditableText.EditableTextState? EditableTextState => EditableTextKey.CurrentState;

    private FocusNode EffectiveFocusNode =>
        Widget.FocusNode ?? (_focusNode ??= new FocusNode(skipTraversal: true));

    // API for TextSelectionGestureDetectorBuilderDelegate.
    public bool ForcePressEnabled { get; private set; }

    public GlobalKey<EditableText.EditableTextState> EditableTextKey { get; } =
        new LabeledGlobalKey<EditableText.EditableTextState>(null);

    public bool SelectionEnabled => Widget.SelectionEnabled;

    // End of API for TextSelectionGestureDetectorBuilderDelegate.
    public override void InitState()
    {
        base.InitState();
        _selectionGestureDetectorBuilder = new SelectableTextSelectionGestureDetectorBuilder(this);
        _controller = new TextSpanEditingController(Widget.TextSpan ?? new TextSpan(text: Widget.Data));
        _controller.AddListener(OnControllerChanged);
        EffectiveFocusNode.AddListener(HandleFocusChanged);
    }

    public override void DidUpdateWidget(SelectableText oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        if (!string.Equals(Widget.Data, oldWidget.Data, StringComparison.Ordinal)
            || !Equals(Widget.TextSpan, oldWidget.TextSpan))
        {
            _controller!.RemoveListener(OnControllerChanged);
            _controller.Dispose();
            _controller = new TextSpanEditingController(Widget.TextSpan ?? new TextSpan(text: Widget.Data));
            _controller.AddListener(OnControllerChanged);
        }

        if (!ReferenceEquals(Widget.FocusNode, oldWidget.FocusNode))
        {
            (oldWidget.FocusNode ?? _focusNode)?.RemoveListener(HandleFocusChanged);
            (Widget.FocusNode ?? _focusNode)?.AddListener(HandleFocusChanged);
        }

        _showSelectionHandles = !(EffectiveFocusNode.HasFocus && _controller!.Selection.IsCollapsed);
    }

    public override void Dispose()
    {
        EffectiveFocusNode.RemoveListener(HandleFocusChanged);
        _focusNode?.Dispose();
        _controller!.Dispose();
        base.Dispose();
    }

    private void OnControllerChanged()
    {
        bool showSelectionHandles = !EffectiveFocusNode.HasFocus || !_controller!.Selection.IsCollapsed;
        if (showSelectionHandles == _showSelectionHandles)
        {
            return;
        }

        SetState(() => _showSelectionHandles = showSelectionHandles);
    }

    private void HandleFocusChanged()
    {
        if (!EffectiveFocusNode.HasFocus
            && SchedulerBinding.Instance.LifecycleState == AppLifecycleState.Resumed)
        {
            // We should only clear the selection when this SelectableText loses
            // focus while the application is currently running. It is possible
            // that the application is not currently running, for example on desktop
            // platforms, clicking on a different window switches the focus to
            // the new window causing the Flutter application to go inactive. In this
            // case we want to retain the selection so it remains when we return to
            // the Flutter application.
            _controller!.Value = new TextEditingValue(text: _controller.Value.Text);
        }
    }

    private void HandleSelectionChanged(TextSelection selection, SelectionChangedCause? cause)
    {
        bool willShowSelectionHandles = ShouldShowSelectionHandles(cause);
        if (willShowSelectionHandles != _showSelectionHandles)
        {
            SetState(() => _showSelectionHandles = willShowSelectionHandles);
        }

        Widget.OnSelectionChanged?.Invoke(selection, cause);

        switch (Theme.Of(Context).Platform)
        {
            case TargetPlatform.IOS:
            case TargetPlatform.MacOS:
                if (cause == SelectionChangedCause.LongPress)
                {
                    EditableTextState?.BringIntoView(selection.Base);
                }

                break;
            default:
                break; // Do nothing.
        }
    }

    /// Toggle the toolbar when a selection handle is tapped.
    private void HandleSelectionHandleTapped()
    {
        if (_controller!.Selection.IsCollapsed)
        {
            EditableTextState!.ToggleToolbar();
        }
    }

    private bool ShouldShowSelectionHandles(SelectionChangedCause? cause)
    {
        // When the text field is activated by something that doesn't trigger the
        // selection toolbar, we shouldn't show the handles either.
        if (!_selectionGestureDetectorBuilder!.ShouldShowSelectionToolbar)
        {
            return false;
        }

        if (_controller!.Selection.IsCollapsed)
        {
            return false;
        }

        return cause switch
        {
            SelectionChangedCause.Keyboard => false,
            SelectionChangedCause.LongPress => true,
            _ => _controller.Text.Length > 0,
        };
    }

    public override Widget Build(BuildContext context)
    {
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasMediaQuery(context));
        DebugAssertions.Assert(WidgetsDebug.DebugCheckHasDirectionality(context));
        DebugAssertions.Assert(
            !(Widget.Style is { Inherit: false, FontSize: null } or { Inherit: false, TextBaseline: null }),
            "inherit false style must supply fontSize and textBaseline");

        ThemeData theme = Theme.Of(context);
        DefaultSelectionStyle selectionStyle = DefaultSelectionStyle.Of(context);
        FocusNode focusNode = EffectiveFocusNode;

        TextSelectionControls? textSelectionControls = Widget.SelectionControls;
        bool applePlatform = theme.Platform is TargetPlatform.IOS or TargetPlatform.MacOS;
        ForcePressEnabled = theme.Platform == TargetPlatform.IOS;
#pragma warning disable CS0618 // Flutter's platform defaults intentionally use the deprecated handle-only surface.
        textSelectionControls ??= theme.Platform switch
        {
            TargetPlatform.IOS => CupertinoTextSelectionHandleControls.Instance,
            TargetPlatform.MacOS => CupertinoDesktopTextSelectionControls.HandleControls,
            TargetPlatform.Linux or TargetPlatform.Windows => DesktopTextSelectionControls.HandleControls,
            _ => MaterialTextSelectionHandleControls.Instance,
        };
#pragma warning restore CS0618
        Color primaryColor = applePlatform
            ? Cupertino.CupertinoTheme.Of(context).PrimaryColor
            : theme.ColorScheme.Primary;
        Color cursorColor = Widget.CursorColor ?? selectionStyle.CursorColor ?? primaryColor;
        Color selectionColor = selectionStyle.SelectionColor ?? primaryColor.WithOpacity(0.40);
        Radius? cursorRadius = Widget.CursorRadius ?? (applePlatform ? Radius.Circular(2.0) : null);
        Offset? cursorOffset = applePlatform
            ? new Offset(SelectableText.IOSHorizontalOffset / MediaQuery.DevicePixelRatioOf(context), 0)
            : null;

        DefaultTextStyle defaultTextStyle = DefaultTextStyle.Of(context);
        TextStyle? effectiveTextStyle = Widget.Style;
        if (effectiveTextStyle is null || effectiveTextStyle.Inherit)
        {
            effectiveTextStyle = defaultTextStyle.Style.Merge(Widget.Style ?? _controller!.TextSpan.Style);
        }

        TextScaler? effectiveScaler = Widget.TextScaler
                                      ?? (Widget.TextScaleFactor is { } textScaleFactor
                                          ? TextScaler.Linear(textScaleFactor)
                                          : null);
        Widget child = new RepaintBoundary(
            child: new EditableText(
                key: EditableTextKey,
                style: effectiveTextStyle,
                readOnly: true,
                toolbarOptions: Widget.ToolbarOptions,
                textWidthBasis: Widget.TextWidthBasis ?? defaultTextStyle.TextWidthBasis,
                textHeightBehavior: Widget.TextHeightBehavior ?? defaultTextStyle.TextHeightBehavior,
                showSelectionHandles: _showSelectionHandles,
                showCursor: Widget.ShowCursor,
                controller: _controller!,
                focusNode: focusNode,
                strutStyle: Widget.StrutStyle ?? new StrutStyle(),
                textAlign: Widget.TextAlign ?? defaultTextStyle.TextAlign ?? TextAlign.Start,
                textDirection: Widget.TextDirection,
                textScaler: effectiveScaler,
                autofocus: Widget.Autofocus,
                forceLine: false,
                minLines: Widget.MinLines,
                maxLines: Widget.MaxLines ?? defaultTextStyle.MaxLines,
                selectionColor: Widget.SelectionColor ?? selectionColor,
                selectionControls: Widget.SelectionEnabled ? textSelectionControls : null,
                onSelectionChanged: HandleSelectionChanged,
                onSelectionHandleTapped: HandleSelectionHandleTapped,
                rendererIgnoresPointer: true,
                cursorWidth: Widget.CursorWidth,
                cursorHeight: Widget.CursorHeight,
                cursorRadius: cursorRadius,
                cursorColor: cursorColor,
                selectionHeightStyle: Widget.SelectionHeightStyle,
                selectionWidthStyle: Widget.SelectionWidthStyle,
                cursorOpacityAnimates: applePlatform,
                cursorOffset: cursorOffset,
                paintCursorAboveText: applePlatform,
                backgroundCursorColor: CupertinoColors.InactiveGray,
                enableInteractiveSelection: Widget.EnableInteractiveSelection,
                magnifierConfiguration: Widget.MagnifierConfiguration
                                        ?? TextMagnifier.AdaptiveMagnifierConfiguration,
                dragStartBehavior: Widget.DragStartBehavior,
                scrollPhysics: Widget.ScrollPhysics,
                scrollBehavior: Widget.ScrollBehavior,
                autofillHints: EditableText.AutofillDisabled,
                contextMenuBuilder: Widget.ContextMenuBuilder));

        return new Semantics(
            label: Widget.SemanticsLabel,
            excludeSemantics: Widget.SemanticsLabel is not null,
            onLongPress: () => EffectiveFocusNode.RequestFocus(),
            child: _selectionGestureDetectorBuilder!.BuildGestureDetector(
                behavior: HitTestBehavior.Translucent,
                child: child));
    }
}
