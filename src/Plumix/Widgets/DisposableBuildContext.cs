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
        ArgumentNullException.ThrowIfNull(state);
        if (!state.Mounted)
        {
            throw new ArgumentException(
                "A DisposableBuildContext was given a BuildContext for an Element that is not mounted.",
                nameof(state));
        }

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
            Validate();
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

    private void Validate()
    {
        if (_state is not null && !_state.Mounted)
        {
            throw new InvalidOperationException(
                "A DisposableBuildContext tried to access the BuildContext of a disposed State object. "
                + "This can happen when its creator fails to dispose the DisposableBuildContext.");
        }
    }
}
