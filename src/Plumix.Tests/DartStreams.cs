namespace Plumix.Tests;

/// <summary>
/// dart:async's <c>StreamController</c> as the ported tests use it: a single-subscription stream that keeps
/// its events until somebody listens and delivers every event in its own microtask.
/// </summary>
internal sealed class StreamController<T> : IObservable<T>, IDisposable
{
    private readonly Queue<Action<IObserver<T>>> _pending = new();
    private IObserver<T>? _observer;
    private bool _scheduled;

    /// <summary>Dart's <c>controller.stream</c>.</summary>
    public IObservable<T> Stream => this;

    /// <summary>Dart's <c>controller.hasListener</c>.</summary>
    public bool HasListener => _observer is not null;

    /// <summary>Dart's <c>controller.add</c>.</summary>
    public void Add(T value) => Enqueue(observer => observer.OnNext(value));

    /// <summary>Dart's <c>controller.addError</c>; the C# exception carries its own stack trace.</summary>
    public void AddError(object error, string? stackTrace = null) => Enqueue(observer =>
        observer.OnError(error as Exception ?? new DartStreamError(error, stackTrace)));

    /// <summary>Dart's <c>controller.close</c>.</summary>
    public void Close() => Enqueue(observer => observer.OnCompleted());

    public IDisposable Subscribe(IObserver<T> observer)
    {
        if (_observer is not null)
        {
            throw new InvalidOperationException("Stream has already been listened to.");
        }

        _observer = observer;
        ScheduleDelivery();
        return this;
    }

    void IDisposable.Dispose() => _observer = null;

    private void Enqueue(Action<IObserver<T>> deliver)
    {
        _pending.Enqueue(deliver);
        ScheduleDelivery();
    }

    private void ScheduleDelivery()
    {
        if (_scheduled || _observer is null || _pending.Count == 0)
        {
            return;
        }

        _scheduled = true;
        EventLoop.ScheduleMicrotask(() =>
        {
            _scheduled = false;
            if (_observer is { } observer)
            {
                _pending.Dequeue()(observer);
            }

            ScheduleDelivery();
        });
    }
}

/// <summary>dart:async's <c>Stream</c> constructors.</summary>
internal static class DartStreams
{
    /// <summary>Dart's <c>future.asStream()</c>.</summary>
    public static IObservable<T> AsStream<T>(this Task<T> future)
    {
        var controller = new StreamController<T>();
        _ = future.ContinueWith(
            task =>
            {
                if (task.IsFaulted)
                {
                    controller.AddError(task.Exception!.InnerException!);
                }
                else
                {
                    controller.Add(task.Result);
                }

                controller.Close();
            },
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
        return controller.Stream;
    }

    /// <summary>Dart's <c>Stream.fromIterable</c>.</summary>
    public static IObservable<T> FromIterable<T>(IEnumerable<T> values)
    {
        var controller = new StreamController<T>();
        foreach (T value in values)
        {
            controller.Add(value);
        }

        controller.Close();
        return controller.Stream;
    }
}

/// <summary>An error that Dart passes as a plain object, wrapped for <see cref="IObserver{T}.OnError"/>.</summary>
internal sealed class DartStreamError(object error, string? stackTrace) : Exception(error.ToString())
{
    public object Error { get; } = error;

    public override string? StackTrace => stackTrace;

    public override string ToString() => Message;
}
