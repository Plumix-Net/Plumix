using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/foundation/change_notifier_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ChangeNotifierUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "ChangeNotifier can not dispose in callback")]
    public void ChangeNotifierCanNotDisposeInCallback()
    {
        using FrameworkDartTester tester = CreateTester();
        var test = new TestNotifier();
        bool callbackDidFinish = false;
        void Foo()
        {
            test.Dispose();
            callbackDidFinish = true;
        }

        test.AddListener(Foo);

        test.Notify();

        var error = (AssertionError)tester.TakeException()!;
        Assert.True(error.ToString().Contains("Dispose()"));
        // Make sure it crashes during dispose call.
        Assert.False(callbackDidFinish);
        test.Dispose();
    }

    [DebugOnlyFact(DisplayName = "ChangeNotifier")]
    public void ChangeNotifierTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        void Listener()
        {
            log.Add("listener");
        }

        void Listener1()
        {
            log.Add("listener1");
        }

        void Listener2()
        {
            log.Add("listener2");
        }

        void BadListener()
        {
            log.Add("badListener");
            throw new ArgumentException();
        }

        var test = new TestNotifier();

        test.AddListener(Listener);
        test.AddListener(Listener);
        test.Notify();
        Assert.Equal((string[])["listener", "listener"], log);
        log.Clear();

        test.RemoveListener(Listener);
        test.Notify();
        Assert.Equal((string[])["listener"], log);
        log.Clear();

        test.RemoveListener(Listener);
        test.Notify();
        Assert.Equal((string[])[], log);
        log.Clear();

        test.RemoveListener(Listener);
        test.Notify();
        Assert.Equal((string[])[], log);
        log.Clear();

        test.AddListener(Listener);
        test.Notify();
        Assert.Equal((string[])["listener"], log);
        log.Clear();

        test.AddListener(Listener1);
        test.Notify();
        Assert.Equal((string[])["listener", "listener1"], log);
        log.Clear();

        test.AddListener(Listener2);
        test.Notify();
        Assert.Equal((string[])["listener", "listener1", "listener2"], log);
        log.Clear();

        test.RemoveListener(Listener1);
        test.Notify();
        Assert.Equal((string[])["listener", "listener2"], log);
        log.Clear();

        test.AddListener(Listener1);
        test.Notify();
        Assert.Equal((string[])["listener", "listener2", "listener1"], log);
        log.Clear();

        test.AddListener(BadListener);
        test.Notify();
        Assert.Equal((string[])["listener", "listener2", "listener1", "badListener"], log);
        Assert.IsAssignableFrom<ArgumentException>(tester.TakeException());
        log.Clear();

        test.AddListener(Listener1);
        test.RemoveListener(Listener);
        test.RemoveListener(Listener1);
        test.RemoveListener(Listener2);
        test.AddListener(Listener2);
        test.Notify();
        Assert.Equal((string[])["badListener", "listener1", "listener2"], log);
        Assert.IsAssignableFrom<ArgumentException>(tester.TakeException());
        log.Clear();
        test.Dispose();
    }

    [Fact(DisplayName = "ChangeNotifier with mutating listener")]
    public void ChangeNotifierWithMutatingListener()
    {
        var test = new TestNotifier();
        List<string> log = [];

        void Listener1()
        {
            log.Add("listener1");
        }

        void Listener3()
        {
            log.Add("listener3");
        }

        void Listener4()
        {
            log.Add("listener4");
        }

        void Listener2()
        {
            log.Add("listener2");
            test.RemoveListener(Listener1);
            test.RemoveListener(Listener3);
            test.AddListener(Listener4);
        }

        test.AddListener(Listener1);
        test.AddListener(Listener2);
        test.AddListener(Listener3);
        test.Notify();
        Assert.Equal((string[])["listener1", "listener2"], log);
        log.Clear();

        test.Notify();
        Assert.Equal((string[])["listener2", "listener4"], log);
        log.Clear();

        test.Notify();
        Assert.Equal((string[])["listener2", "listener4", "listener4"], log);
        log.Clear();
    }

    [Fact(DisplayName =
        "If a listener in the middle of the list of listeners removes itself, notifyListeners still "
        + "notifies all listeners")]
    public void IfAListenerInTheMiddleOfTheListOfListenersRemovesItselfNotifyListenersStillNotif()
    {
        var source = new TestNotifier();
        List<string> log = [];

        void SelfRemovingListener()
        {
            log.Add("selfRemovingListener");
            source.RemoveListener(SelfRemovingListener);
        }

        void Listener1()
        {
            log.Add("listener1");
        }

        source.AddListener(Listener1);
        source.AddListener(SelfRemovingListener);
        source.AddListener(Listener1);

        source.Notify();

        Assert.Equal((string[])["listener1", "selfRemovingListener", "listener1"], log);
    }

    [Fact(DisplayName = "If the first listener removes itself, notifyListeners still notify all listeners")]
    public void IfTheFirstListenerRemovesItselfNotifyListenersStillNotifyAllListeners()
    {
        var source = new TestNotifier();
        List<string> log = [];

        void SelfRemovingListener()
        {
            log.Add("selfRemovingListener");
            source.RemoveListener(SelfRemovingListener);
        }

        void Listener1()
        {
            log.Add("listener1");
        }

        source.AddListener(SelfRemovingListener);
        source.AddListener(Listener1);

        source.NotifyListeners();

        Assert.Equal((string[])["selfRemovingListener", "listener1"], log);
    }

    [Fact(DisplayName = "Merging change notifiers")]
    public void MergingChangeNotifiers()
    {
        var source1 = new TestNotifier();
        var source2 = new TestNotifier();
        var source3 = new TestNotifier();
        List<string> log = [];

        var merged = Listenable.Merge([source1, source2]);
        void Listener1()
        {
            log.Add("listener1");
        }

        void Listener2()
        {
            log.Add("listener2");
        }

        merged.AddListener(Listener1);
        source1.Notify();
        source2.Notify();
        source3.Notify();
        Assert.Equal((string[])["listener1", "listener1"], log);
        log.Clear();

        merged.RemoveListener(Listener1);
        source1.Notify();
        source2.Notify();
        source3.Notify();
        Assert.Empty(log);
        log.Clear();

        merged.AddListener(Listener1);
        merged.AddListener(Listener2);
        source1.Notify();
        source2.Notify();
        source3.Notify();
        Assert.Equal((string[])["listener1", "listener2", "listener1", "listener2"], log);
        log.Clear();
    }

    [Fact(DisplayName = "Merging change notifiers supports any iterable")]
    public void MergingChangeNotifiersSupportsAnyIterable()
    {
        var source1 = new TestNotifier();
        var source2 = new TestNotifier();
        List<string> log = [];

        var merged = Listenable.Merge([source1, source2]);
        void Listener() => log.Add("listener");

        merged.AddListener(Listener);
        source1.Notify();
        source2.Notify();
        Assert.Equal((string[])["listener", "listener"], log);
        log.Clear();
    }

    [Fact(DisplayName = "Merging change notifiers ignores null")]
    public void MergingChangeNotifiersIgnoresNull()
    {
        var source1 = new TestNotifier();
        var source2 = new TestNotifier();
        List<string> log = [];

        var merged = Listenable.Merge([null, source1, null, source2, null]);
        void Listener()
        {
            log.Add("listener");
        }

        merged.AddListener(Listener);
        source1.Notify();
        source2.Notify();
        Assert.Equal((string[])["listener", "listener"], log);
        log.Clear();
    }

    [Fact(DisplayName = "Listenable.merge does not leak")]
    public void ListenableMergeDoesNotLeak()
    {
        // Regression test for https://github.com/flutter/flutter/issues/25163.
        var source1 = new TestNotifier();
        var source2 = new TestNotifier();
        void FakeListener()
        {
        }

        var listenableUnderTest = Listenable.Merge([source1, source2]);
        Assert.False(source1.IsListenedTo);
        Assert.False(source2.IsListenedTo);
        listenableUnderTest.AddListener(FakeListener);
        Assert.True(source1.IsListenedTo);
        Assert.True(source2.IsListenedTo);

        listenableUnderTest.RemoveListener(FakeListener);
        Assert.False(source1.IsListenedTo);
        Assert.False(source2.IsListenedTo);
    }

    [DebugOnlyFact(DisplayName = "Throws FlutterError when disposed and called")]
    public void ThrowsFlutterErrorWhenDisposedAndCalled()
    {
        var testNotifier = new TestNotifier();
        testNotifier.Dispose();
        FlutterError? error = null;
        try
        {
            testNotifier.Dispose();
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Equal(
            "FlutterError\n"
                + "   A TestNotifier was used after being disposed.\n"
                + "   Once you have called Dispose() on a TestNotifier, it can no\n"
                + "   longer be used.\n",
            FrameworkDartTester.IgnoringHashCodes(error!.ToStringDeep()));
    }

    [DebugOnlyFact(DisplayName = "Calling debugAssertNotDisposed works as intended")]
    public void CallingDebugAssertNotDisposedWorksAsIntended()
    {
        var testNotifier = new TestNotifier();
        Assert.True(ChangeNotifier.DebugAssertNotDisposed(testNotifier));
        testNotifier.Dispose();
        FlutterError? error = null;
        try
        {
            ChangeNotifier.DebugAssertNotDisposed(testNotifier);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.IsAssignableFrom<FlutterError>(error);
        Assert.Equal(
            "FlutterError\n"
                + "   A TestNotifier was used after being disposed.\n"
                + "   Once you have called Dispose() on a TestNotifier, it can no\n"
                + "   longer be used.\n",
            FrameworkDartTester.IgnoringHashCodes(error!.ToStringDeep()));
    }

    [Fact(DisplayName = "Remove Listeners while notifying on a list which will not resize")]
    public void RemoveListenersWhileNotifyingOnAListWhichWillNotResize()
    {
        var test = new TestNotifier();
        List<string> log = [];
        List<Action> listeners = [];

        void AutoRemove()
        {
            // We remove 4 listeners.
            // We will end up with (13-4 = 9) listeners.
            test.RemoveListener(listeners[1]);
            test.RemoveListener(listeners[3]);
            test.RemoveListener(listeners[4]);
            test.RemoveListener(AutoRemove);
        }

        test.AddListener(AutoRemove);

        // We add 12 more listeners.
        for (int index = 0; index < 12; index++)
        {
            int i = index;
            void Listener()
            {
                log.Add($"listener{i}");
            }

            listeners.Add(Listener);
            test.AddListener(Listener);
        }

        List<int> remainingListenerIndexes = [0, 2, 5, 6, 7, 8, 9, 10, 11];
        List<string> expectedLog = remainingListenerIndexes.Select(i => $"listener{i}").ToList();

        test.Notify();
        Assert.Equal(expectedLog, log);

        log.Clear();
        // We expect to have the same result after the removal of previous listeners.
        test.Notify();
        Assert.Equal(expectedLog, log);

        // We remove all other listeners.
        for (int i = 0; i < remainingListenerIndexes.Count; i++)
        {
            test.RemoveListener(listeners[remainingListenerIndexes[i]]);
        }

        log.Clear();
        test.Notify();
        Assert.Equal((string[])[], log);
    }

    private sealed class TestNotifier : ChangeNotifier
    {
        public void Notify()
        {
            NotifyListeners();
        }

        public bool IsListenedTo => HasListeners;
    }
}
