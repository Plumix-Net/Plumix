namespace Plumix.Widgets;

// C#-only: stands in for the `Completer<T?>` fields of flutter/packages/flutter/lib/src/widgets/{navigator,routes}.dart.

/// <summary>
/// A route's result future. Like a Dart completer it is completed at once but resumes its awaiters in a microtask:
/// a plain <see cref="TaskCompletionSource{T}"/> resumes them inside <c>SetResult</c>, that is in the middle of
/// <see cref="NavigatorState.Pop"/>, while the popped route still counts as present.
/// </summary>
internal sealed class RouteCompleter
{
    private readonly TaskCompletionSource<object?> _source = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private Action<object?>? _typedCompleters;

    public Task<object?> Future => _source.Task;

    public bool IsCompleted => _source.Task.IsCompleted;

    public void Complete(object? result)
    {
        if (!_source.TrySetResult(result))
        {
            return;
        }

        Action<object?>? typedCompleters = _typedCompleters;
        _typedCompleters = null;
        typedCompleters?.Invoke(result);
    }

    /// <summary>The same future with the typed result of a generic route subclass; completes together with it.</summary>
    public Task<T?> As<T>()
    {
        var typed = new TaskCompletionSource<T?>(TaskCreationOptions.RunContinuationsAsynchronously);
        void CompleteTyped(object? result)
        {
            if (result is null)
            {
                typed.SetResult(default);
            }
            else if (result is T value)
            {
                typed.SetResult(value);
            }
            else
            {
                typed.SetException(new InvalidCastException(
                    $"Route result of type {result.GetType().Name} cannot be converted to {typeof(T).Name}."));
            }
        }

        if (IsCompleted)
        {
            CompleteTyped(_source.Task.Result);
        }
        else
        {
            _typedCompleters += CompleteTyped;
        }

        return typed.Task;
    }
}
