using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/root_restoration_scope_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RootRestorationScopeUpstreamDartParityTests
{
    private RootBucketRestorationManager _manager = null!;
    private RestorationManager _previous = null!;

    private static bool FirstFrameIsDeferred => !RendererBinding.Instance.SendFramesToEngine;

    private void SetUp()
    {
        RendererBinding.Instance.ResetFirstFrameSent();
        _previous = RestorationManager.Instance;
        _manager = new RootBucketRestorationManager();
        RestorationManager.Instance = _manager;
    }

    private void TearDown()
    {
        RestorationManager.Instance = _previous;
        _manager.Dispose();
    }

    [Fact(DisplayName = "does not inject root bucket if inside scope")]
    public void DoesNotInjectRootBucketIfInsideScope()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = new Dictionary<object, object?>();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());
        Assert.Empty(rawData);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnmanagedRestorationScope(
                bucket: root,
                child: new RootRestorationScope(
                    restorationId: "root-child",
                    child: new BucketSpy(child: new Text("Hello"))))));
        manager.DoSerialization();

        Assert.Equal(0, _manager.RootBucketAccessed);
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal("root-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("root-child"));

        Finds.OneWidget(Find.Text("Hello"));
    }

    [Fact(DisplayName = "waits for root bucket")]
    public void WaitsForRootBucket()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var bucketCompleter = new TaskCompletionSource<RestorationBucket?>();
        _manager.RootBucket = bucketCompleter.Task;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(
                restorationId: "root-child",
                child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        // Child rendering is delayed until root bucket is available.
        Finds.Nothing(Find.Text("Hello"));
        Assert.True(FirstFrameIsDeferred);

        // Complete the future.
        Dictionary<object, object?> rawData = new Dictionary<object, object?>();
        var root = RestorationBucket.Root(manager: tester.RestorationManager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());
        bucketCompleter.SetResult(root);
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.False(FirstFrameIsDeferred);

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal("root-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("root-child"));
    }

    [Fact(DisplayName = "no delay when root is available synchronously")]
    public void NoDelayWhenRootIsAvailableSynchronously()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Dictionary<object, object?> rawData = new Dictionary<object, object?>();
        var root = RestorationBucket.Root(manager: tester.RestorationManager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());
        _manager.RootBucket = Task.FromResult<RestorationBucket?>(root);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(
                restorationId: "root-child",
                child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.False(FirstFrameIsDeferred);

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal("root-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("root-child"));
    }

    [Fact(DisplayName = "does not insert root when restoration id is null")]
    public void DoesNotInsertRootWhenRestorationIdIsNull()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(restorationId: null, child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(0, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.False(FirstFrameIsDeferred);

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Null(state.Bucket);

        // Change restoration id to non-null.
        var bucketCompleter = new TaskCompletionSource<RestorationBucket?>();
        _manager.RootBucket = bucketCompleter.Task;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(
                restorationId: "root-child",
                child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Null(state.Bucket);
        // root bucket future has not completed yet.
        // Complete the future.
        var root = RestorationBucket.Root(
            manager: tester.RestorationManager,
            rawData: new Dictionary<object, object?>());
        tester.AddTearDown(() => root.Dispose());
        bucketCompleter.SetResult(root);
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Equal("root-child", state.Bucket!.RestorationId);

        // Change ID back to null.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(restorationId: null, child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Null(state.Bucket);
    }

    [Fact(DisplayName = "injects root bucket when moved out of scope")]
    public void InjectsRootBucketWhenMovedOutOfScope()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        Key rootScopeKey = new LabeledGlobalKey<State>(null);
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> inScopeRawData = new Dictionary<object, object?>();
        var inScopeRootBucket = RestorationBucket.Root(manager: manager, rawData: inScopeRawData);
        tester.AddTearDown(() => inScopeRootBucket.Dispose());

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnmanagedRestorationScope(
                bucket: inScopeRootBucket,
                child: new RootRestorationScope(
                    key: rootScopeKey,
                    restorationId: "root-child",
                    child: new BucketSpy(child: new Text("Hello"))))));

        Assert.Equal(0, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal("root-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object, object?>)inScopeRawData["c"]!).ContainsKey("root-child"));

        // Move out of scope.
        var bucketCompleter = new TaskCompletionSource<RestorationBucket?>();
        _manager.RootBucket = bucketCompleter.Task;
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(
                key: rootScopeKey,
                restorationId: "root-child",
                child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));

        Dictionary<object, object?> outOfScopeRawData = new Dictionary<object, object?>();
        var outOfScopeRootBucket = RestorationBucket.Root(
            manager: tester.RestorationManager,
            rawData: outOfScopeRawData);
        tester.AddTearDown(() => outOfScopeRootBucket.Dispose());
        bucketCompleter.SetResult(outOfScopeRootBucket);
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Equal("root-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object, object?>)outOfScopeRawData["c"]!).ContainsKey("root-child"));
        Assert.Empty(inScopeRawData);

        // Move into scope.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new UnmanagedRestorationScope(
                bucket: inScopeRootBucket,
                child: new RootRestorationScope(
                    key: rootScopeKey,
                    restorationId: "root-child",
                    child: new BucketSpy(child: new Text("Hello"))))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Equal("root-child", state.Bucket!.RestorationId);
        Assert.Empty(outOfScopeRawData);
        Assert.True(((Dictionary<object, object?>)inScopeRawData["c"]!).ContainsKey("root-child"));
    }

    [Fact(DisplayName = "injects null when rootBucket is null")]
    public void InjectsNullWhenRootBucketIsNull()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var completer = new TaskCompletionSource<RestorationBucket?>();
        _manager.RootBucket = completer.Task;

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(
                restorationId: "root-child",
                child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.Nothing(Find.Text("Hello"));

        completer.SetResult(null);
        tester.Pump(TimeSpan.FromMilliseconds(100));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Null(state.Bucket);

        var root = RestorationBucket.Root(manager: tester.RestorationManager, rawData: null);
        tester.AddTearDown(() => root.Dispose());
        _manager.RootBucket = Task.FromResult<RestorationBucket?>(root);
        tester.Pump();

        Assert.Equal(2, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.NotNull(state.Bucket);
    }

    [Fact(DisplayName = "can switch to null")]
    public void CanSwitchToNull()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var root = RestorationBucket.Root(manager: tester.RestorationManager, rawData: null);
        tester.AddTearDown(() => root.Dispose());
        _manager.RootBucket = Task.FromResult<RestorationBucket?>(root);

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RootRestorationScope(
                restorationId: "root-child",
                child: new BucketSpy(child: new Text("Hello")))));

        Assert.Equal(1, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.NotNull(state.Bucket);

        _manager.RootBucket = Task.FromResult<RestorationBucket?>(null);
        tester.Pump();

        Assert.Equal(2, _manager.RootBucketAccessed);
        Finds.OneWidget(Find.Text("Hello"));
        Assert.Null(state.Bucket);
    }

    /// <summary>services/restoration.dart's <c>MockRestorationManager</c> with its settable root bucket.</summary>
    private sealed class RootBucketRestorationManager : RestorationManager
    {
        private Task<RestorationBucket?> _rootBucket = null!;

        public int RootBucketAccessed { get; private set; }

        public Task<RestorationBucket?> RootBucket
        {
            set
            {
                _rootBucket = value;
                NotifyListeners();
            }
        }

        public override void GetRootBucket(Action<RestorationBucket?> callback)
        {
            RootBucketAccessed++;
            if (_rootBucket.IsCompleted)
            {
                callback(_rootBucket.Result);
                return;
            }

            _rootBucket.Then(callback);
        }

        public override void ScheduleSerializationFor(RestorationBucket bucket)
        {
        }

        public override void UnscheduleSerializationFor(RestorationBucket bucket)
        {
        }

        protected override void InitChannels()
        {
        }
    }
}
