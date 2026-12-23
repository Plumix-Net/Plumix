using Plumix.Foundation;

namespace Plumix.Widgets;

// Dart parity source:
// flutter/packages/flutter/lib/src/widgets/disposable_build_context.dart

/// <summary>The type-independent view of a <see cref="DisposableBuildContext{T}"/>.</summary>
/// <remarks>Dart's raw <c>DisposableBuildContext</c>, which its covariant generics allow.</remarks>
public interface IDisposableBuildContext
{
    /// <summary>The context, or null once the holder is disposed.</summary>
    BuildContext? Context { get; }
}

public class DisposableBuildContext<T> : IDisposableBuildContext, IDisposable where T : State
{
    private T? _state;

    public DisposableBuildContext(T state)
    {
        DebugAssertions.Assert(
            state.Mounted,
            "A DisposableBuildContext was given a BuildContext for an Element that is not mounted.");
        _state = state;
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchCreated("widgets", "DisposableBuildContext", this);
        }
    }

    public BuildContext? Context
    {
        get
        {
            DebugAssertions.Assert(DebugValidate());
            return _state?.Context;
        }
    }

    public void Dispose()
    {
        if (Constants.KDebugMode)
        {
            FoundationDebug.DebugMaybeDispatchDisposed(this);
        }
        _state = null;
    }

    private bool DebugValidate()
    {
        DebugAssertions.Assert(
            _state is null || _state.Mounted,
            "A DisposableBuildContext tried to access the BuildContext of a disposed "
            + "State object. This can happen when the creator of this "
            + "DisposableBuildContext fails to call dispose when it is disposed.");
        return true;
    }
}
