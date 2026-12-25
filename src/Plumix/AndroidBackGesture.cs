using Plumix.Gestures;
using Plumix.UI;
using Plumix.Widgets;

namespace Plumix;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/android/io/flutter/embedding/android/FlutterActivity.java
// (createOnBackInvokedCallback). Not in the engine: a touch at the screen's edge is watched by the system's back
// gesture and delivered to the app at once, and on a quick flick the system claims it too late to cancel it. The
// app has then seen a whole tap (the app bar's back button sits right there) and gets a back for the same touch:
// the tap pops the page and the back leaves the app. Such a back is dropped.
// Android 14 also starts the gesture as soon as a finger lands on the edge, before it is known to be a swipe. The
// framework is told of the start only once the system has the touch: a tap that pops a page during a started gesture
// would run the page's gesture transition, which without a commit shrinks the page slowly and never fades it.

/// <summary>Forwards Android's back callbacks to the framework, one end for every started gesture.</summary>
internal sealed class AndroidBackGesture
{
    // The system sends the back when the finger lifts; the allowance is for a busy main thread.
    private const long SameTouchMilliseconds = 500;

    private (double X, double Y)? _edgeDown;
    private long? _edgeTapTime;
    private bool _touching;
    private PredictiveBackEvent? _pendingStart;
    private bool _inProgress;

    /// <summary>A finger went down, in physical pixels; <paramref name="inGestureArea"/> is the edge strip the
    /// system watches for back.</summary>
    public void TouchDown(double x, double y, bool inGestureArea)
    {
        _touching = true;
        _edgeDown = inGestureArea ? (x, y) : null;
        _edgeTapTime = null;
    }

    /// <summary>The touch ended in the app: the system did not take it over.</summary>
    public void TouchUp(double x, double y, double devicePixelRatio, long time)
    {
        if (_edgeDown is { } down)
        {
            double slop = GestureConstants.TouchSlop * devicePixelRatio;
            double dx = x - down.X;
            double dy = y - down.Y;
            _edgeTapTime = dx * dx + dy * dy <= slop * slop ? time : null;
        }

        _touching = false;
        _edgeDown = null;
        _pendingStart = null;
    }

    /// <summary>The system took the touch over.</summary>
    public void TouchCancelled()
    {
        _touching = false;
        _edgeDown = null;
        _edgeTapTime = null;
        ForwardStart();
    }

    /// <summary>Whether a back arriving at <paramref name="time"/> comes from a touch the app took as a tap.</summary>
    public bool IsFromHandledTap(long time) => _edgeTapTime is { } tap && time - tap <= SameTouchMilliseconds;

    public void Started(PredictiveBackEvent backEvent, long time)
    {
        if (IsFromHandledTap(time))
        {
            return;
        }

        _pendingStart = backEvent;
    }

    public void Progressed(PredictiveBackEvent backEvent)
    {
        // Without a touch in the app the system had it from the start.
        if (!_touching)
        {
            ForwardStart();
        }

        if (_inProgress)
        {
            WidgetsBinding.Instance.HandleUpdateBackGestureProgress(backEvent);
        }
    }

    // Android cancels a gesture both when its callback is unregistered and when its own animation ends.
    public void Cancelled()
    {
        _pendingStart = null;
        if (_inProgress)
        {
            _inProgress = false;
            WidgetsBinding.Instance.HandleCancelBackGesture();
        }
    }

    public void Invoked(long time)
    {
        if (IsFromHandledTap(time))
        {
            _edgeTapTime = null;
            Cancelled();
            return;
        }

        if (!_touching)
        {
            ForwardStart();
        }

        // Without a start (Android 13, a quick flick) the binding still holds the last gesture's observers.
        bool started = _inProgress;
        _inProgress = false;
        _pendingStart = null;
        EventLoop.RunAsync(() => started
            ? WidgetsBinding.Instance.HandleCommitBackGesture()
            : WidgetsBinding.Instance.HandlePopRoute());
    }

    private void ForwardStart()
    {
        if (_pendingStart is { } start)
        {
            _pendingStart = null;
            _inProgress = true;
            _ = WidgetsBinding.Instance.HandleStartBackGesture(start);
        }
    }
}
