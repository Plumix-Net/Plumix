using Plumix.Rendering;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.UI;

namespace Plumix.Widgets;

// Dart parity source: flutter/packages/flutter/lib/src/widgets/form.dart

// Duration for delay before announcement in IOS so that the announcement won't be interrupted.
// Dart's file-level `_kIOSAnnouncementDelayDuration`.
file static class FormConstants
{
    public static readonly TimeSpan IOSAnnouncementDelayDuration = TimeSpan.FromSeconds(1);
}

public enum AutovalidateMode
{
    Disabled,
    Always,
    OnUserInteraction,
    OnUnfocus,
    OnUserInteractionIfError,
}

public delegate string? FormFieldValidator<T>(T? value);
public delegate Widget FormFieldErrorBuilder(BuildContext context, string errorText);
public delegate void FormFieldSetter<T>(T? value);
public delegate Widget FormFieldBuilder<T>(FormFieldState<T> field);

public class Form : StatefulWidget
{
    public Form(
        Widget child,
        Action? onChanged = null,
        AutovalidateMode autovalidateMode = AutovalidateMode.Disabled,
        Key? key = null,
        bool? canPop = null,
        PopInvokedCallback? onPopInvoked = null,
        PopInvokedWithResultCallback<object?>? onPopInvokedWithResult = null,
#pragma warning disable CS0618
        WillPopCallback? onWillPop = null) : base(key)
#pragma warning restore CS0618
    {
        if (onPopInvokedWithResult != null && onPopInvoked != null)
        {
            throw new ArgumentException(
                "onPopInvoked and onPopInvokedWithResult cannot both be provided.",
                nameof(onPopInvoked));
        }

        if ((onPopInvokedWithResult ?? (object?)onPopInvoked ?? canPop) != null && onWillPop != null)
        {
            throw new ArgumentException(
                "onWillPop is deprecated; use canPop and/or onPopInvokedWithResult.",
                nameof(onWillPop));
        }

        Child = child ?? throw new ArgumentNullException(nameof(child));
        CanPop = canPop;
#pragma warning disable CS0618
        OnPopInvoked = onPopInvoked;
        OnWillPop = onWillPop;
#pragma warning restore CS0618
        OnPopInvokedWithResult = onPopInvokedWithResult;
        OnChanged = onChanged;
        AutovalidateMode = autovalidateMode;
    }

    public Widget Child { get; }
    public bool? CanPop { get; }
    [Obsolete("Use OnPopInvokedWithResult instead.")]
    public PopInvokedCallback? OnPopInvoked { get; }

    /// <summary>
    /// Enables the form to veto attempts by the user to dismiss the enclosing <see cref="ModalRoute"/>.
    /// </summary>
#pragma warning disable CS0618
    [Obsolete(
        "Use CanPop and/or OnPopInvokedWithResult instead. "
        + "Mirrors Flutter's deprecation after v3.12.0-1.0.pre.")]
    public WillPopCallback? OnWillPop { get; }
#pragma warning restore CS0618
    public PopInvokedWithResultCallback<object?>? OnPopInvokedWithResult { get; }
    public Action? OnChanged { get; }
    public AutovalidateMode AutovalidateMode { get; }

    public static FormState? MaybeOf(BuildContext context) =>
        context.DependOnInheritedWidgetOfExactType<FormScope>()?.FormState;

    public static FormState Of(BuildContext context) => MaybeOf(context)
        ?? throw new InvalidOperationException("Form.Of() was called with a context that does not contain a Form widget.");

    public override State CreateState() => new FormState();
}

public class FormState : State<Form>
{
    // Dart's `Set` literal is a LinkedHashSet: iteration follows registration order, which decides
    // whose error `_validate` announces. A list with an add-once guard keeps that order.
    private readonly List<FormFieldState> _fields = [];
    private int _generation;
    private bool _hasInteractedByUser;

    private Form Current => (Form)StateWidget;

    public IEnumerable<FormFieldState> Fields => _fields;
    internal AutovalidateMode CurrentAutovalidateMode => Current.AutovalidateMode;

    internal void Register(FormFieldState field)
    {
        if (!_fields.Contains(field))
        {
            _fields.Add(field);
        }
    }

    internal void Unregister(FormFieldState field) => _fields.Remove(field);

    internal void FieldDidChange()
    {
        Current.OnChanged?.Invoke();
        _hasInteractedByUser = _fields.Any(field => field.HasInteractedByUser);
        ForceRebuild();
    }

    public void Save()
    {
        foreach (var field in _fields.ToArray()) field.Save();
    }

    public void Reset()
    {
        foreach (var field in _fields.ToArray()) field.Reset();
        _hasInteractedByUser = false;
        FieldDidChange();
    }

    public void ClearError()
    {
        foreach (var field in _fields.ToArray()) field.ClearErrorInternal();
        FieldDidChange();
    }

    public bool Validate()
    {
        _hasInteractedByUser = true;
        ForceRebuild();
        return ValidateFields(View.Of(Context));
    }

    public IReadOnlySet<FormFieldState> ValidateGranularly()
    {
        var invalidFields = new HashSet<FormFieldState>();
        _hasInteractedByUser = true;
        ForceRebuild();
        ValidateFields(View.Of(Context), invalidFields);
        return invalidFields;
    }

    public override Widget Build(BuildContext context)
    {
        bool hasError = _fields.Any(field => field.HasError);
        switch (Current.AutovalidateMode)
        {
            case AutovalidateMode.Always:
                ValidateFields(View.Of(context));
                break;
            case AutovalidateMode.OnUserInteraction when _hasInteractedByUser:
                ValidateFields(View.Of(context));
                break;
            case AutovalidateMode.OnUserInteractionIfError when _hasInteractedByUser && hasError:
                ValidateFields(View.Of(context));
                break;
        }

        Widget scope = new FormScope(this, _generation, Current.Child);
        Widget form;
#pragma warning disable CS0618
        if (Current.CanPop != null
            || (Current.OnPopInvokedWithResult ?? (object?)Current.OnPopInvoked) != null)
        {
            form = new PopScope<object?>(
                canPop: Current.CanPop ?? true,
                onPopInvokedWithResult: CallPopInvoked,
                child: scope);
        }
        else
        {
            form = new WillPopScope(child: scope, onWillPop: Current.OnWillPop);
        }
#pragma warning restore CS0618

        return new Semantics(
            container: true,
            explicitChildNodes: true,
            role: SemanticsRole.Form,
            child: form);
    }

    private void CallPopInvoked(bool didPop, object? result)
    {
        if (Current.OnPopInvokedWithResult != null)
        {
            Current.OnPopInvokedWithResult(didPop, result);
            return;
        }

#pragma warning disable CS0618
        Current.OnPopInvoked?.Invoke(didPop);
#pragma warning restore CS0618
    }

    private void ForceRebuild() => SetState(() => _generation++);

    // Dart's `_validate`.
    private bool ValidateFields(FlutterView view, ISet<FormFieldState>? invalidFields = null)
    {
        bool hasError = false;
        string errorMessage = string.Empty;
        bool validateOnFocusChange = Current.AutovalidateMode == AutovalidateMode.OnUnfocus;

        foreach (var field in _fields.ToArray())
        {
            // Dart's `field._focusNode.hasFocus`.
            bool hasFocus = field.FieldFocusNode.HasFocus;

            if (!validateOnFocusChange || !hasFocus || (validateOnFocusChange && hasFocus))
            {
                bool isFieldValid = field.Validate();
                hasError |= !isFieldValid;
                // Ensure that only the first error message gets announced to the user.
                if (errorMessage.Length == 0)
                {
                    errorMessage = field.ErrorText ?? string.Empty;
                }

                if (invalidFields != null && !isFieldValid)
                {
                    invalidFields.Add(field);
                }
            }
        }

        if (errorMessage.Length != 0 && MediaQuery.SupportsAnnounceOf(Context))
        {
            TextDirection directionality = Directionality.Of(Context);
            if (PlatformDefaults.TargetPlatform == TargetPlatform.IOS)
            {
                // Dart's `unawaited(Future<void>(() async { ... }))`.
                EventLoop.RunAsync(async () =>
                {
                    await Delayed(FormConstants.IOSAnnouncementDelayDuration);
                    try
                    {
                        await SemanticsService.SendAnnouncement(
                            view,
                            errorMessage,
                            directionality,
                            assertiveness: Assertiveness.Assertive);
                    }
                    catch (Exception exception)
                    {
                        ReportAnnouncementError(exception);
                    }
                });
            }
            else
            {
                Task announcement = SemanticsService.SendAnnouncement(
                    view,
                    errorMessage,
                    directionality,
                    assertiveness: Assertiveness.Assertive);
                EventLoop.RunAsync(() => CatchAnnouncementError(announcement));
            }
        }

        return !hasError;
    }

    // Dart's `.catchError` on the announcement future.
    private static async Task CatchAnnouncementError(Task announcement)
    {
        try
        {
            await announcement;
        }
        catch (Exception exception)
        {
            ReportAnnouncementError(exception);
        }
    }

    private static void ReportAnnouncementError(Exception exception)
    {
        FlutterError.ReportError(new FlutterErrorDetails(
            exception: exception,
            stack: exception.StackTrace,
            library: "widgets library",
            context: new ErrorDescription("while sending semantics announcement")));
    }

    // Dart's `Future<void>.delayed(duration)`, which completes from a `Timer`.
    private static Task Delayed(TimeSpan duration)
    {
        var completer = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = new Timer(duration, completer.SetResult);
        return completer.Task;
    }
}

internal sealed class FormScope : InheritedWidget
{
    public FormScope(FormState formState, int generation, Widget child) : base(child)
    {
        FormState = formState;
        Generation = generation;
    }

    public FormState FormState { get; }
    public int Generation { get; }
    public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
        Generation != ((FormScope)oldWidget).Generation;
}

public abstract class FormFieldState : RestorationState
{
    private FormState? _registeredForm;

    /// <summary>
    /// The current value of the form field: Dart's <c>FormFieldState&lt;dynamic&gt;.value</c>, for the untyped
    /// states of <see cref="FormState.Fields"/>.
    /// </summary>
    public object? Value => UntypedValue;

    /// <summary>The widget of this state: Dart's <c>FormFieldState&lt;dynamic&gt;.widget</c>.</summary>
    public StatefulWidget Widget => StateWidget;

    private protected abstract object? UntypedValue { get; }

    public abstract string? ErrorText { get; }
    public bool HasError => ErrorText is not null;
    public abstract bool HasInteractedByUser { get; }
    public abstract bool IsValid { get; }

    public abstract void Save();
    public abstract void Reset();
    public abstract void ClearError();
    public abstract bool Validate();
    internal abstract void ClearErrorInternal();

    /// <summary>Dart's <c>_focusNode</c>: attached only while the field validates on unfocus.</summary>
    internal FocusNode FieldFocusNode { get; } = new();

    public override void Deactivate()
    {
        _registeredForm?.Unregister(this);
        _registeredForm = null;
    }

    public override void Dispose()
    {
        FieldFocusNode.Dispose();
        _registeredForm?.Unregister(this);
        _registeredForm = null;
        base.Dispose();
    }

    private protected void RegisterWithForm(BuildContext context)
    {
        var form = Form.MaybeOf(context);
        if (ReferenceEquals(form, _registeredForm)) return;
        _registeredForm?.Unregister(this);
        _registeredForm = form;
        _registeredForm?.Register(this);
    }

    private protected FormState? RegisteredForm => _registeredForm;
}

public class FormField<T> : StatefulWidget
{
    public FormField(
        FormFieldBuilder<T> builder,
        FormFieldSetter<T>? onSaved = null,
        Action? onReset = null,
        string? forceErrorText = null,
        FormFieldValidator<T>? validator = null,
        FormFieldErrorBuilder? errorBuilder = null,
        T? initialValue = default,
        bool enabled = true,
        AutovalidateMode autovalidateMode = AutovalidateMode.Disabled,
        string? restorationId = null,
        Key? key = null) : base(key)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        OnSaved = onSaved;
        OnReset = onReset;
        ForceErrorText = forceErrorText;
        Validator = validator;
        ErrorBuilder = errorBuilder;
        InitialValue = initialValue;
        Enabled = enabled;
        AutovalidateMode = autovalidateMode;
        RestorationId = restorationId;
    }

    public FormFieldBuilder<T> Builder { get; }
    public FormFieldSetter<T>? OnSaved { get; }
    public Action? OnReset { get; }
    public string? ForceErrorText { get; }
    public FormFieldValidator<T>? Validator { get; }
    public FormFieldErrorBuilder? ErrorBuilder { get; }
    public T? InitialValue { get; }
    public bool Enabled { get; }
    public AutovalidateMode AutovalidateMode { get; }
    public string? RestorationId { get; }

    public override State CreateState() => new FormFieldState<T>();
}

public class FormFieldState<T> : FormFieldState
{
    private readonly RestorableBool _hasInteractedByUser = new(false);
    private RestorableStringN _errorText = null!;
    private T? _value;

    private protected FormField<T> CurrentField => (FormField<T>)StateWidget;

    public new FormField<T> Widget => CurrentField;

    protected internal override bool DebugTypesAreRight(Widget widget) => widget is FormField<T>;

    public new T? Value => _value;
    private protected override object? UntypedValue => _value;
    public override string? ErrorText => _errorText.Value;
    public override bool HasInteractedByUser => _hasInteractedByUser.Value;
    protected override string? RestorationId => CurrentField.RestorationId;
    public override bool IsValid => CurrentField.ForceErrorText is null
        && CurrentField.Validator?.Invoke(_value) is null;

    public override void InitState()
    {
        _value = CurrentField.InitialValue;
        _errorText = new RestorableStringN(CurrentField.ForceErrorText);
        base.InitState();
    }

    protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
    {
        RegisterForRestoration(_errorText, "error_text");
        RegisterForRestoration(_hasInteractedByUser, "has_interacted_by_user");
    }

    public override void DidUpdateWidget(StatefulWidget oldWidget)
    {
        base.DidUpdateWidget(oldWidget);
        var oldField = (FormField<T>)oldWidget;
        if (!string.Equals(oldField.ForceErrorText, CurrentField.ForceErrorText, StringComparison.Ordinal))
            _errorText.Value = CurrentField.ForceErrorText;
    }

    public override void Dispose()
    {
        _errorText.Dispose();
        _hasInteractedByUser.Dispose();
        base.Dispose();
    }

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();
        if (Form.MaybeOf(Context)?.CurrentAutovalidateMode != AutovalidateMode.Always)
        {
            return;
        }

        // Dart defers to a post-frame callback: `IsValid` runs the field's validator, which is free
        // to call `setState` on an ancestor, and this hook runs in the middle of a build.
        SchedulerBinding.Instance.AddPostFrameCallback(_ =>
        {
            // If the form is already validated, don't validate again.
            if (Mounted && CurrentField.Enabled && !HasError && !IsValid)
            {
                Validate();
            }
        });
    }

    /// <summary>The validation result that <see cref="WrapWithSemantics"/> announces.</summary>
    protected virtual SemanticsValidationResult SemanticsValidationResult =>
        HasError ? SemanticsValidationResult.Invalid : SemanticsValidationResult.Valid;

    /// <summary>Whether the <see cref="Focus"/> of <see cref="WrapWithFocus"/> adds semantics.</summary>
    protected virtual bool FocusIncludesSemantics => true;

    /// <summary>Wraps the built field with the semantics of its validation result.</summary>
    /// <remarks>A subclass that announces the result elsewhere overrides this to return the child.</remarks>
    protected virtual Widget WrapWithSemantics(Widget child) =>
        new Semantics(validationResult: SemanticsValidationResult, child: child);

    /// <summary>
    /// Wraps the field with the focus node that validates it on losing focus. Called only while
    /// <see cref="AutovalidateMode.OnUnfocus"/> applies.
    /// </summary>
    protected virtual Widget WrapWithFocus(Widget child) => new Focus(
        canRequestFocus: false,
        skipTraversal: true,
        includeSemantics: FocusIncludesSemantics,
        onFocusChange: value =>
        {
            if (!value)
            {
                SetState(ValidateInternal);
            }
        },
        focusNode: FieldFocusNode,
        child: child);

    public override Widget Build(BuildContext context)
    {
        RegisterWithForm(context);
        if (CurrentField.Enabled)
        {
            switch (CurrentField.AutovalidateMode)
            {
                case AutovalidateMode.Always:
                    ValidateInternal();
                    break;
                case AutovalidateMode.OnUserInteraction when HasInteractedByUser:
                    ValidateInternal();
                    break;
                case AutovalidateMode.OnUserInteractionIfError when HasInteractedByUser && HasError:
                    ValidateInternal();
                    break;
            }
        }

        Widget child = WrapWithSemantics(CurrentField.Builder(this));
        bool validatesOnUnfocus = CurrentField.AutovalidateMode == AutovalidateMode.OnUnfocus
            || (RegisteredForm?.CurrentAutovalidateMode == AutovalidateMode.OnUnfocus
                && CurrentField.AutovalidateMode != AutovalidateMode.Always);
        return validatesOnUnfocus ? WrapWithFocus(child) : child;
    }

    public override void Save() => CurrentField.OnSaved?.Invoke(_value);

    public override void Reset()
    {
        SetState(() =>
        {
            _value = CurrentField.InitialValue;
            ClearErrorInternal();
        });
        CurrentField.OnReset?.Invoke();
        RegisteredForm?.FieldDidChange();
    }

    public override void ClearError()
    {
        SetState(ClearErrorInternal);
        RegisteredForm?.FieldDidChange();
    }

    internal override void ClearErrorInternal()
    {
        _errorText.Value = null;
        _hasInteractedByUser.Value = false;
    }

    public override bool Validate()
    {
        SetState(ValidateInternal);
        return !HasError;
    }

    public virtual void DidChange(T? value)
    {
        SetState(() =>
        {
            _value = value;
            _hasInteractedByUser.Value = true;
        });
        RegisteredForm?.FieldDidChange();
    }

    protected void SetValue(T? value) => _value = value;

    private void ValidateInternal()
    {
        _errorText.Value = CurrentField.ForceErrorText
            ?? CurrentField.Validator?.Invoke(_value);
    }
}
