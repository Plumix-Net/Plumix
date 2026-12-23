using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/restoration_scope_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RestorationScopeUpstreamDartParityTests
{
    [Fact(DisplayName = "UnmanagedRestorationScope makes bucket available to descendants")]
    public void MakesBucketAvailableToDescendants()
    {
        using var tester = new FrameworkDartTester();
        var bucket1 = RestorationBucket.Empty(restorationId: "foo", debugOwner: "owner");
        tester.AddTearDown(() => bucket1.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(bucket: bucket1, child: new BucketSpy()));

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal(bucket1, state.Bucket);

        // Notifies when bucket changes.
        var bucket2 = RestorationBucket.Empty(restorationId: "foo2", debugOwner: "owner");
        tester.AddTearDown(() => bucket2.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(bucket: bucket2, child: new BucketSpy()));
        Assert.Equal(bucket2, state.Bucket);
    }

    [DebugOnlyFact(DisplayName = "RestorationScope asserts when none is found")]
    public void AssertsWhenNoneIsFound()
    {
        using var tester = new FrameworkDartTester();
        BuildContext capturedContext = null!;
        tester.PumpWidget(new WidgetsApp(
            color: new Color(0xD0FF0000),
            builder: (_, _) => new RestorationScope(
                restorationId: "test",
                child: new Builder(builder: context =>
                {
                    capturedContext = context;
                    return new Container();
                }))));
        Assert.ThrowsAny<FlutterError>(() => RestorationScope.Of(capturedContext));

        tester.PumpWidget(new WidgetsApp(
            restorationScopeId: "test scope",
            color: new Color(0xD0FF0000),
            builder: (_, _) => new RestorationScope(
                restorationId: "test",
                child: new Builder(builder: context =>
                {
                    capturedContext = context;
                    return new Container();
                }))));
        UnmanagedRestorationScope scope = tester.Widget<UnmanagedRestorationScope>(
            Find.ByType<UnmanagedRestorationScope>().Last);
        Assert.Equal(scope.Bucket, RestorationScope.Of(capturedContext));
    }

    [Fact(DisplayName = "RestorationScope makes bucket available to descendants")]
    public void RestorationScopeMakesBucketAvailableToDescendants()
    {
        using var tester = new FrameworkDartTester();
        const string id = "hello world 1234";
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = new Dictionary<object, object?>();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());
        Assert.Empty(rawData);

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(restorationId: id, child: new BucketSpy())));
        manager.DoSerialization();

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal(id, state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey(id));
    }

    [Fact(DisplayName = "RestorationScope bucket for descendants contains data claimed from parent")]
    public void BucketForDescendantsContainsDataClaimedFromParent()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        var root = RestorationBucket.Root(manager: manager, rawData: CreateRawDataSet());
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(restorationId: "child1", child: new BucketSpy())));
        manager.DoSerialization();

        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal("child1", state.Bucket!.RestorationId);
        Assert.Equal(22, state.Bucket!.Read<int>("foo"));
    }

    [Fact(DisplayName = "RestorationScope Disposing a scope removes its data")]
    public void DisposingAScopeRemovesItsData()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = CreateRawDataSet();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());

        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(restorationId: "child1", child: new BucketSpy())));
        manager.DoSerialization();
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));

        tester.PumpWidget(new UnmanagedRestorationScope(bucket: root, child: new Container()));
        manager.DoSerialization();

        Assert.False(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));
    }

    [Fact(DisplayName = "RestorationScope no bucket for descendants when id is null")]
    public void NoBucketForDescendantsWhenIdIsNull()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        var root = RestorationBucket.Root(manager: manager, rawData: new Dictionary<object, object?>());
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(restorationId: null, child: new BucketSpy())));
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Null(state.Bucket);

        // Change id to non-null.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(restorationId: "foo", child: new BucketSpy())));
        manager.DoSerialization();
        Assert.NotNull(state.Bucket);
        Assert.Equal("foo", state.Bucket!.RestorationId);

        // Change id back to null.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(restorationId: null, child: new BucketSpy())));
        manager.DoSerialization();
        Assert.Null(state.Bucket);
    }

    [Fact(DisplayName = "RestorationScope no bucket for descendants when scope is null")]
    public void NoBucketForDescendantsWhenScopeIsNull()
    {
        using var tester = new FrameworkDartTester();
        Key scopeKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new RestorationScope(key: scopeKey, restorationId: "foo", child: new BucketSpy()));
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Null(state.Bucket);

        // Move it under a valid scope.
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        var root = RestorationBucket.Root(manager: manager, rawData: new Dictionary<object, object?>());
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new RestorationScope(key: scopeKey, restorationId: "foo", child: new BucketSpy())));
        manager.DoSerialization();
        Assert.NotNull(state.Bucket);
        Assert.Equal("foo", state.Bucket!.RestorationId);

        // Move out of scope again.
        tester.PumpWidget(new RestorationScope(key: scopeKey, restorationId: "foo", child: new BucketSpy()));
        manager.DoSerialization();
        Assert.Null(state.Bucket);
    }

    [Fact(DisplayName = "RestorationScope no bucket for descendants when scope and id are null")]
    public void NoBucketForDescendantsWhenScopeAndIdAreNull()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RestorationScope(restorationId: null, child: new BucketSpy()));
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Null(state.Bucket);
    }

    [Fact(DisplayName = "RestorationScope moving scope moves its data")]
    public void MovingScopeMovesItsData()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = new Dictionary<object, object?>();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());
        Key scopeKey = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new Row(
                textDirection: TextDirection.Ltr,
                children:
                [
                    new RestorationScope(
                        restorationId: "fixed",
                        child: new RestorationScope(
                            key: scopeKey,
                            restorationId: "moving-child",
                            child: new BucketSpy())),
                ])));
        manager.DoSerialization();
        BucketSpyState state = tester.State<BucketSpyState>(Find.ByType<BucketSpy>());
        Assert.Equal("moving-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object,
            object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)["fixed"]!)["c"]!).ContainsKey(
            "moving-child"));
        RestorationBucket bucket = state.Bucket!;

        state.Bucket!.Write("value", 11);
        manager.DoSerialization();

        // Move scope.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new Row(
                textDirection: TextDirection.Ltr,
                children:
                [
                    new RestorationScope(restorationId: "fixed", child: new Container()),
                    new RestorationScope(key: scopeKey, restorationId: "moving-child", child: new BucketSpy()),
                ])));
        manager.DoSerialization();
        Assert.Equal("moving-child", state.Bucket!.RestorationId);
        Assert.Same(bucket, state.Bucket);
        Assert.Equal(11, state.Bucket!.Read<int>("value"));

        Assert.Empty((Dictionary<object, object?>)((Dictionary<object, object?>)rawData["c"]!)["fixed"]!);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("moving-child"));
    }

    private static Dictionary<object, object?> CreateRawDataSet()
    {
        return new Dictionary<object, object?>
        {
            ["v"] = new Dictionary<object, object?>
            {
                ["value1"] = 10,
                ["value2"] = "Hello",
            },
            ["c"] = new Dictionary<object, object?>
            {
                ["child1"] = new Dictionary<object, object?>
                {
                    ["v"] = new Dictionary<object, object?>
                    {
                        ["foo"] = 22,
                    },
                },
                ["child2"] = new Dictionary<object, object?>
                {
                    ["v"] = new Dictionary<object, object?>
                    {
                        ["bar"] = 33,
                    },
                },
            },
        };
    }
}
