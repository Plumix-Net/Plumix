using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix.Material;

// Dart parity source: material_ui/lib/src/text_form_field.dart

/// <summary>A <see cref="FormField{T}"/> that contains a <see cref="TextField"/>.</summary>
public class TextFormField : FormField<string>
{
    public TextFormField(
        object? groupId = null,
        TextEditingController? controller = null,
        string? initialValue = null,
        FocusNode? focusNode = null,
        string? forceErrorText = null,
        UndoHistoryController? undoController = null,
        InputDecoration? decoration = null,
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
        bool scribbleEnabled = true,
        bool stylusHandwritingEnabled = EditableText.DefaultStylusHandwritingEnabled,
        bool enableIMEPersonalizedLearning = true,
        bool? enableInlinePrediction = null,
        EditableTextContextMenuBuilder? contextMenuBuilder = null,
        bool canRequestFocus = true,
        SpellCheckConfiguration? spellCheckConfiguration = null,
        TextMagnifierConfiguration? magnifierConfiguration = null,
        IReadOnlyList<Locale>? hintLocales = null,
        Action<string>? onFieldSubmitted = null,
        FormFieldSetter<string>? onSaved = null,
        FormFieldValidator<string>? validator = null,
        FormFieldErrorBuilder? errorBuilder = null,
        AutovalidateMode? autovalidateMode = null,
        string? restorationId = null,
        Key? key = null)
        : base(
            initialValue: controller is not null ? controller.Text : initialValue ?? string.Empty,
            enabled: enabled ?? decoration?.Enabled ?? true,
            autovalidateMode: autovalidateMode ?? AutovalidateMode.Disabled,
            onSaved: onSaved,
            forceErrorText: forceErrorText,
            validator: validator,
            errorBuilder: errorBuilder,
            restorationId: restorationId,
            key: key,
            builder: field => new UnmanagedRestorationScope(
                bucket: field.Bucket,
                child: new TextField(
                    groupId: groupId,
                    controller: ((TextFormFieldState)field).EffectiveController,
                    focusNode: focusNode,
                    undoController: undoController,
                    decoration: EffectiveDecoration(field, decoration, errorBuilder),
                    keyboardType: keyboardType,
                    textInputAction: textInputAction,
                    textCapitalization: textCapitalization,
                    style: style,
                    strutStyle: strutStyle,
                    textAlign: textAlign,
                    textAlignVertical: textAlignVertical,
                    textDirection: textDirection,
                    readOnly: readOnly,
                    toolbarOptions: toolbarOptions,
                    showCursor: showCursor,
                    autofocus: autofocus,
                    statesController: statesController,
                    obscuringCharacter: obscuringCharacter,
                    obscureText: obscureText,
                    autocorrect: autocorrect,
                    smartDashesType: smartDashesType,
                    smartQuotesType: smartQuotesType,
                    enableSuggestions: enableSuggestions,
                    maxLines: maxLines,
                    minLines: minLines,
                    expands: expands,
                    maxLength: maxLength,
                    maxLengthEnforcement: maxLengthEnforcement,
                    onChanged: value =>
                        {
                            field.DidChange(value);
                            onChanged?.Invoke(value);
                        },
                    onEditingComplete: onEditingComplete,
                    onSubmitted: onFieldSubmitted,
                    onAppPrivateCommand: onAppPrivateCommand,
                    inputFormatters: inputFormatters,
                    enabled: enabled ?? decoration?.Enabled ?? true,
                    ignorePointers: ignorePointers,
                    cursorWidth: cursorWidth,
                    cursorHeight: cursorHeight,
                    cursorRadius: cursorRadius,
                    cursorOpacityAnimates: cursorOpacityAnimates,
                    cursorColor: cursorColor,
                    cursorErrorColor: cursorErrorColor,
                    selectionHeightStyle: selectionHeightStyle,
                    selectionWidthStyle: selectionWidthStyle,
                    keyboardAppearance: keyboardAppearance,
                    scrollPadding: scrollPadding,
                    dragStartBehavior: dragStartBehavior,
                    enableInteractiveSelection: enableInteractiveSelection,
                    selectAllOnFocus: selectAllOnFocus,
                    selectionControls: selectionControls,
                    onTap: onTap,
                    onTapAlwaysCalled: onTapAlwaysCalled,
                    onTapOutside: onTapOutside,
                    onTapUpOutside: onTapUpOutside,
                    mouseCursor: mouseCursor,
                    buildCounter: buildCounter,
                    scrollController: scrollController,
                    scrollPhysics: scrollPhysics,
                    autofillHints: autofillHints,
                    contentInsertionConfiguration: contentInsertionConfiguration,
                    clipBehavior: clipBehavior,
                    restorationId: restorationId,
                    scribbleEnabled: scribbleEnabled,
                    stylusHandwritingEnabled: stylusHandwritingEnabled,
                    enableIMEPersonalizedLearning: enableIMEPersonalizedLearning,
                    enableInlinePrediction: enableInlinePrediction,
                    contextMenuBuilder: contextMenuBuilder,
                    canRequestFocus: canRequestFocus,
                    spellCheckConfiguration: spellCheckConfiguration,
                    magnifierConfiguration: magnifierConfiguration,
                    hintLocales: hintLocales)))
    {
        if (initialValue is not null && controller is not null)
        {
            throw new ArgumentException(
                "initialValue must be null when controller is provided.",
                nameof(initialValue));
        }

        if (errorBuilder is not null && decoration?.ErrorText is not null)
        {
            throw new ArgumentException(
                "Declaring both errorBuilder and decoration.errorText is not supported.",
                nameof(errorBuilder));
        }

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

        if (maxLength is <= 0 and not TextField.NoMaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLength));
        }

        Controller = controller;
        GroupId = groupId ?? typeof(EditableText);
        OnChanged = onChanged;
    }

    /// <summary>Controls the text being edited; null makes the field create its own controller with
    /// <see cref="FormField{T}.InitialValue"/> as its text.</summary>
    public TextEditingController? Controller { get; }

    /// <summary>The group identifier for the <see cref="TextFieldTapRegion"/> of the field.</summary>
    public object GroupId { get; }

    /// <summary>Called when the user initiates a change to the field's value, or when the form resets the
    /// field.</summary>
    public Action<string>? OnChanged { get; }

    public override State CreateState() => new TextFormFieldState();

    private static InputDecoration EffectiveDecoration(
        FormFieldState<string> field,
        InputDecoration? decoration,
        FormFieldErrorBuilder? errorBuilder)
    {
        InputDecoration effectiveDecoration = (decoration ?? new InputDecoration())
            .ApplyDefaults(InputDecorationTheme.Of(field.Context));
        if (field.ErrorText is { } errorText)
        {
            effectiveDecoration = errorBuilder is not null
                ? effectiveDecoration.CopyWith(error: errorBuilder(field.Context, errorText))
                : effectiveDecoration.CopyWith(errorText: errorText);
        }

        return effectiveDecoration;
    }
}

internal sealed class TextFormFieldState : FormFieldState<string>
{
    private RestorableTextEditingController? _controller;
    private string _initialValue = string.Empty;

    private TextFormField Current => (TextFormField)StateWidget;
    public TextEditingController EffectiveController => Current.Controller ?? _controller!.Value;

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        base.RestoreState(oldBucket, initialRestore);
        if (_controller is not null)
        {
            RegisterController();
        }
        SetValue(EffectiveController.Text);
    }

    public override void InitState()
    {
        base.InitState();
        _initialValue = Current.InitialValue ?? Current.Controller?.Text ?? string.Empty;
        if (Current.Controller is null)
        {
            CreateLocalController(new TextEditingValue(_initialValue));
        }
        else
        {
            Current.Controller.AddListener(HandleControllerChanged);
        }
    }

    public override void DidUpdateWidget(StatefulWidget oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        var old = (TextFormField)oldWidget;
        if (ReferenceEquals(old.Controller, Current.Controller)) return;

        old.Controller?.RemoveListener(HandleControllerChanged);
        Current.Controller?.AddListener(HandleControllerChanged);
        if (old.Controller is not null && Current.Controller is null)
        {
            CreateLocalController(old.Controller.Value);
        }
        if (Current.Controller is not null)
        {
            SetValue(Current.Controller.Text);
            if (old.Controller is null)
            {
                UnregisterFromRestoration(_controller!);
                _controller!.Dispose();
                _controller = null;
            }
        }
    }

    public override void Dispose()
    {
        Current.Controller?.RemoveListener(HandleControllerChanged);
        _controller?.Dispose();
        base.Dispose();
    }

    public override void DidChange(string? value)
    {
        base.DidChange(value);
        string normalized = value ?? string.Empty;
        if (!string.Equals(EffectiveController.Text, normalized, StringComparison.Ordinal))
            EffectiveController.Value = new TextEditingValue(normalized);
    }

    public override void Reset()
    {
        EffectiveController.Value = new TextEditingValue(_initialValue);
        base.Reset();
        Current.OnChanged?.Invoke(EffectiveController.Text);
    }

    private void RegisterController()
    {
        RegisterForRestoration(_controller!, "controller");
    }

    private void CreateLocalController(TextEditingValue? value)
    {
        _controller = value is null
            ? new RestorableTextEditingController()
            : RestorableTextEditingController.FromValue(value.Value);
        if (!RestorePending)
        {
            RegisterController();
        }
    }

    private void HandleControllerChanged()
    {
        if (!string.Equals(EffectiveController.Text, Value, StringComparison.Ordinal))
            DidChange(EffectiveController.Text);
    }
}
