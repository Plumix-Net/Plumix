using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/restoration_mixin_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RestorationMixinUpstreamDartParityTests
{
    [Fact(DisplayName = "claims bucket")]
    public void ClaimsBucket()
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
            child: new TestRestorableWidget(restorationId: id)));
        manager.DoSerialization();

        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal(id, state.Bucket?.RestorationId);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey(id));
        Assert.Equal(10, state.Property.Value);
        Assert.Equal(
            10,
            ((Dictionary<object, object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)[id]!)["v"]!).GetValueOrDefault("foo"));
        Assert.Equal((string[])["createDefaultValue", "initWithValue", "toPrimitives"], state.Property.Log);
        Assert.Empty(state.ToggleBucketLog);
        Assert.Null(state.RestoreStateLog.Single());
    }

    [Fact(DisplayName = "claimed bucket with data")]
    public void ClaimedBucketWithData()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        var root = RestorationBucket.Root(manager: manager, rawData: CreateRawDataSet());
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new TestRestorableWidget(restorationId: "child1")));
        manager.DoSerialization();

        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal("child1", state.Bucket!.RestorationId);
        Assert.Equal(22, state.Property.Value);
        Assert.Equal((string[])["fromPrimitives", "initWithValue"], state.Property.Log);
        Assert.Empty(state.ToggleBucketLog);
        Assert.Null(state.RestoreStateLog.Single());
    }

    [Fact(DisplayName = "renames existing bucket when new ID is provided via widget")]
    public void RenamesExistingBucketWhenNewIDIsProvidedViaWidget()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        var root = RestorationBucket.Root(manager: manager, rawData: CreateRawDataSet());
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new TestRestorableWidget(restorationId: "child1")));
        manager.DoSerialization();

        // Claimed existing bucket with data.
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal("child1", state.Bucket!.RestorationId);
        Assert.Equal(22, state.Bucket!.Read<int>("foo"));
        RestorationBucket bucket = state.Bucket!;

        state.Property.Log.Clear();
        state.RestoreStateLog.Clear();

        // Rename the existing bucket.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new TestRestorableWidget(restorationId: "something else")));
        manager.DoSerialization();

        Assert.Equal("something else", state.Bucket!.RestorationId);
        Assert.Equal(22, state.Bucket!.Read<int>("foo"));
        Assert.Same(bucket, state.Bucket);
        Assert.Empty(state.Property.Log);
        Assert.Empty(state.RestoreStateLog);
        Assert.Empty(state.ToggleBucketLog);
    }

    [Fact(DisplayName = "renames existing bucket when didUpdateRestorationId is called")]
    public void RenamesExistingBucketWhenDidUpdateRestorationIdIsCalled()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        var root = RestorationBucket.Root(manager: manager, rawData: CreateRawDataSet());
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new TestRestorableWidget(restorationId: "child1")));
        manager.DoSerialization();

        // Claimed existing bucket with data.
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal("child1", state.Bucket!.RestorationId);
        Assert.Equal(22, state.Bucket!.Read<int>("foo"));
        RestorationBucket bucket = state.Bucket!;

        state.Property.Log.Clear();
        state.RestoreStateLog.Clear();

        // Rename the existing bucket.
        state.InjectId("newnewnew");
        manager.DoSerialization();

        Assert.Equal("newnewnew", state.Bucket!.RestorationId);
        Assert.Equal(22, state.Bucket!.Read<int>("foo"));
        Assert.Same(bucket, state.Bucket);
        Assert.Empty(state.Property.Log);
        Assert.Empty(state.RestoreStateLog);
        Assert.Empty(state.ToggleBucketLog);
    }

    [Fact(DisplayName = "Disposing widget removes its data")]
    public void DisposingWidgetRemovesItsData()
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
            child: new TestRestorableWidget(restorationId: "child1")));
        manager.DoSerialization();
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));

        tester.PumpWidget(new UnmanagedRestorationScope(bucket: root, child: new Container()));
        manager.DoSerialization();

        Assert.False(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));
    }

    [Fact(DisplayName = "toggling id between null and non-null")]
    public void TogglingIdBetweenNullAndNonNull()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = CreateRawDataSet();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new UnmanagedRestorationScope(bucket: root, child: new TestRestorableWidget()));
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Null(state.Bucket);
        Assert.Equal(10, state.Property.Value);
        // Initialized to default.
        Assert.Equal(
            22,
            ((Dictionary<object, object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)["child1"]!)["v"]!).GetValueOrDefault("foo"));
        Assert.Equal((string[])["createDefaultValue", "initWithValue"], state.Property.Log);
        state.Property.Log.Clear();
        Assert.Null(state.RestoreStateLog.Single());
        Assert.Empty(state.ToggleBucketLog);
        state.RestoreStateLog.Clear();
        state.ToggleBucketLog.Clear();

        // Change id to non-null.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new TestRestorableWidget(restorationId: "child1")));
        manager.DoSerialization();
        Assert.NotNull(state.Bucket);
        Assert.Equal("child1", state.Bucket!.RestorationId);
        Assert.Equal(10, state.Property.Value);
        Assert.Equal(
            10,
            ((Dictionary<object, object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)["child1"]!)["v"]!).GetValueOrDefault("foo"));
        Assert.Equal((string[])["toPrimitives"], state.Property.Log);
        state.Property.Log.Clear();
        Assert.Empty(state.RestoreStateLog);
        Assert.Null(state.ToggleBucketLog.Single());
        state.RestoreStateLog.Clear();
        state.ToggleBucketLog.Clear();

        RestorationBucket bucket = state.Bucket!;

        // Change id back to null.
        tester.PumpWidget(new UnmanagedRestorationScope(bucket: root, child: new TestRestorableWidget()));
        manager.DoSerialization();
        Assert.Null(state.Bucket);
        Assert.False(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));
        Assert.Empty(state.Property.Log);
        Assert.Empty(state.RestoreStateLog);
        Assert.Same(bucket, state.ToggleBucketLog.Single());
    }

    [Fact(DisplayName = "move in and out of scope")]
    public void MoveInAndOutOfScope()
    {
        using var tester = new FrameworkDartTester();
        Key key = new LabeledGlobalKey<State>(null);
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = CreateRawDataSet();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());

        tester.PumpWidget(new TestRestorableWidget(key: key, restorationId: "child1"));
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Null(state.Bucket);
        Assert.Equal(10, state.Property.Value);
        // Initialized to default.
        Assert.Equal(
            22,
            ((Dictionary<object, object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)["child1"]!)["v"]!).GetValueOrDefault("foo"));
        Assert.Equal((string[])["createDefaultValue", "initWithValue"], state.Property.Log);
        state.Property.Log.Clear();
        Assert.Null(state.RestoreStateLog.Single());
        Assert.Empty(state.ToggleBucketLog);
        state.RestoreStateLog.Clear();
        state.ToggleBucketLog.Clear();

        // Move it under a valid scope.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new TestRestorableWidget(key: key, restorationId: "child1")));
        manager.DoSerialization();
        Assert.NotNull(state.Bucket);
        Assert.Equal("child1", state.Bucket!.RestorationId);
        Assert.Equal(10, state.Property.Value);
        Assert.Equal(
            10,
            ((Dictionary<object, object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)["child1"]!)["v"]!).GetValueOrDefault("foo"));
        Assert.Equal((string[])["toPrimitives"], state.Property.Log);
        state.Property.Log.Clear();
        Assert.Empty(state.RestoreStateLog);
        Assert.Null(state.ToggleBucketLog.Single());
        state.RestoreStateLog.Clear();
        state.ToggleBucketLog.Clear();

        RestorationBucket bucket = state.Bucket!;

        // Move out of scope again.
        tester.PumpWidget(new TestRestorableWidget(key: key, restorationId: "child1"));
        manager.DoSerialization();
        Assert.Null(state.Bucket);
        Assert.False(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("child1"));
        Assert.Empty(state.Property.Log);
        Assert.Empty(state.RestoreStateLog);
        Assert.Same(bucket, state.ToggleBucketLog.Single());
    }

    [Fact(DisplayName = "moving scope moves its data")]
    public void MovingScopeMovesItsData()
    {
        using var tester = new FrameworkDartTester();
        var manager = new MockRestorationManager();
        tester.AddTearDown(() => manager.Dispose());
        Dictionary<object, object?> rawData = new Dictionary<object, object?>();
        var root = RestorationBucket.Root(manager: manager, rawData: rawData);
        tester.AddTearDown(() => root.Dispose());
        Key key = new LabeledGlobalKey<State>(null);

        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new Row(
                textDirection: TextDirection.Ltr,
                children:
                [
                    new RestorationScope(
                        restorationId: "fixed",
                        child: new TestRestorableWidget(key: key, restorationId: "moving-child")),
                ])));
        manager.DoSerialization();
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal("moving-child", state.Bucket!.RestorationId);
        Assert.True(((Dictionary<object,
            object?>)((Dictionary<object,
                object?>)((Dictionary<object, object?>)rawData["c"]!)["fixed"]!)["c"]!).ContainsKey(
            "moving-child"));
        RestorationBucket bucket = state.Bucket!;
        state.Property.Log.Clear();
        state.RestoreStateLog.Clear();

        state.Bucket!.Write("value", 11);
        manager.DoSerialization();

        // Move widget.
        tester.PumpWidget(new UnmanagedRestorationScope(
            bucket: root,
            child: new Row(
                textDirection: TextDirection.Ltr,
                children:
                [
                    new RestorationScope(restorationId: "fixed", child: new Container()),
                    new TestRestorableWidget(key: key, restorationId: "moving-child"),
                ])));
        manager.DoSerialization();
        Assert.Equal("moving-child", state.Bucket!.RestorationId);
        Assert.Same(bucket, state.Bucket);
        Assert.Equal(11, state.Bucket!.Read<int>("value"));
        Assert.Empty(state.Property.Log);
        Assert.Empty(state.ToggleBucketLog);
        Assert.Empty(state.RestoreStateLog);

        Assert.Empty((Dictionary<object, object?>)((Dictionary<object, object?>)rawData["c"]!)["fixed"]!);
        Assert.True(((Dictionary<object, object?>)rawData["c"]!).ContainsKey("moving-child"));
    }

    [Fact(DisplayName = "restartAndRestore")]
    public void RestartAndRestore()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new TestRestorableWidget(restorationId: "widget")));

        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.NotNull(state.Bucket);
        Assert.Equal(10, state.Property.Value);
        // default
        Assert.Equal((string[])["createDefaultValue", "initWithValue", "toPrimitives"], state.Property.Log);
        Assert.Null(state.RestoreStateLog.Single());
        Assert.Empty(state.ToggleBucketLog);
        ClearLogs(state);

        state.SetProperties(() => state.Property.SetValue(20));
        tester.Pump();
        Assert.Equal(20, state.Property.Value);
        Assert.Equal((string[])["toPrimitives"], state.Property.Log);
        Assert.Empty(state.RestoreStateLog);
        Assert.Empty(state.ToggleBucketLog);
        ClearLogs(state);

        var oldState = state;
        tester.RestartAndRestore();
        state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());

        Assert.NotSame(oldState, state);
        Assert.Equal(20, state.Property.Value);
        Assert.Equal((string[])["fromPrimitives", "initWithValue"], state.Property.Log);
        Assert.Null(state.RestoreStateLog.Single());
        Assert.Empty(state.ToggleBucketLog);
    }

    [Fact(DisplayName = "restore while running")]
    public void RestoreWhileRunning()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new TestRestorableWidget(restorationId: "widget")));

        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());

        state.SetProperties(() => state.Property.SetValue(20));
        tester.Pump();
        Assert.Equal(20, state.Property.Value);

        TestRestorationData data = tester.GetRestorationData();

        state.SetProperties(() => state.Property.SetValue(30));
        tester.Pump();
        Assert.Equal(30, state.Property.Value);
        ClearLogs(state);

        var oldState = state;
        RestorationBucket oldBucket = oldState.Bucket!;
        tester.RestoreFrom(data);
        state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());

        Assert.Same(oldState, state);
        Assert.Equal(20, state.Property.Value);
        Assert.Equal((string[])["fromPrimitives", "initWithValue"], state.Property.Log);
        Assert.Equal(oldBucket, state.RestoreStateLog.Single());
        Assert.Empty(state.ToggleBucketLog);
    }

    [Fact(DisplayName = "can register additional property outside of restoreState")]
    public void CanRegisterAdditionalPropertyOutsideOfRestoreState()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new TestRestorableWidget(restorationId: "widget")));

        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        state.RegisterAdditionalProperty();
        Assert.Equal(11, state.AdditionalProperty!.Value);
        Assert.Equal((string[])["createDefaultValue", "initWithValue", "toPrimitives"], state.AdditionalProperty!.Log);

        state.SetProperties(() => state.AdditionalProperty!.SetValue(33));
        tester.Pump();
        Assert.Equal(33, state.AdditionalProperty!.Value);

        TestRestorationData data = tester.GetRestorationData();

        state.SetProperties(() => state.AdditionalProperty!.SetValue(44));
        tester.Pump();
        Assert.Equal(44, state.AdditionalProperty!.Value);
        ClearLogs(state);

        tester.RestoreFrom(data);

        Assert.Same(tester.State<State>(Find.ByType<TestRestorableWidget>()), state);
        Assert.Equal(33, state.AdditionalProperty!.Value);
        Assert.Equal((string[])["fromPrimitives", "initWithValue"], state.Property.Log);
    }

    [DebugOnlyFact(DisplayName = "cannot register under ID that is already in use")]
    public void CannotRegisterUnderIDThatIsAlreadyInUse()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new TestRestorableWidget(restorationId: "widget")));

        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.ThrowsAny<AssertionError>(() => state.RegisterPropertyUnderSameId());
    }

    [Fact(DisplayName = "data of disabled property is not stored")]
    public void DataOfDisabledPropertyIsNotStored()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new TestRestorableWidget(restorationId: "widget")));
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());

        state.SetProperties(() => state.Property.SetValue(30));
        tester.Pump();
        Assert.Equal(30, state.Property.Value);
        Assert.Equal(30, state.Bucket!.Read<int>("foo"));
        ClearLogs(state);

        state.SetProperties(() => state.Property.SetEnabled(false));
        tester.Pump();
        Assert.Equal(30, state.Property.Value);
        Assert.False(state.Bucket!.Contains("foo"));
        Assert.Empty(state.Property.Log);

        state.SetProperties(() => state.Property.SetValue(40));
        tester.Pump();
        Assert.False(state.Bucket!.Contains("foo"));
        Assert.Empty(state.Property.Log);

        tester.RestartAndRestore();
        state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal((string[])["createDefaultValue", "initWithValue", "toPrimitives"], state.Property.Log);
        Assert.Equal(10, state.Property.Value);
    }

    [Fact(DisplayName = "Enabling property stores its data again")]
    public void EnablingPropertyStoresItsDataAgain()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(
            restorationId: "root-child",
            child: new TestRestorableWidget(restorationId: "widget")));
        TestRestorableWidgetState state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        ClearLogs(state);

        state.SetProperties(() => state.Property.SetEnabled(false));
        tester.Pump();
        Assert.False(state.Bucket!.Contains("foo"));
        state.SetProperties(() => state.Property.SetValue(40));
        tester.Pump();
        Assert.Equal(40, state.Property.Value);
        Assert.False(state.Bucket!.Contains("foo"));
        Assert.Empty(state.Property.Log);

        state.SetProperties(() => state.Property.SetEnabled(true));
        tester.Pump();
        Assert.Equal(40, state.Bucket!.Read<int>("foo"));
        Assert.Equal((string[])["toPrimitives"], state.Property.Log);

        tester.RestartAndRestore();
        state = tester.State<TestRestorableWidgetState>(Find.ByType<TestRestorableWidget>());
        Assert.Equal((string[])["fromPrimitives", "initWithValue"], state.Property.Log);
        Assert.Equal(40, state.Property.Value);
    }

    private static void ClearLogs(TestRestorableWidgetState state)
    {
        state.Property.Log.Clear();
        state.AdditionalProperty?.Log.Clear();
        state.RestoreStateLog.Clear();
        state.ToggleBucketLog.Clear();
    }

    private sealed class TestRestorableWidget : StatefulWidget
    {
        public string? RestorationId { get; }

        public TestRestorableWidget(Key? key = null, string? restorationId = null) : base(key: key)
        {
            RestorationId = restorationId;
        }

        public override State CreateState() => new TestRestorableWidgetState();
    }

    private sealed class TestRestorableWidgetState : RestorationState
    {
        public LocalTestRestorableProperty Property { get; } = new LocalTestRestorableProperty(10);

        public LocalTestRestorableProperty? AdditionalProperty { get; set; }

        private bool _reregisterAdditionalProperty = false;

        public List<RestorationBucket?> RestoreStateLog { get; } = [];

        public List<RestorationBucket?> ToggleBucketLog { get; } = [];

        private string? _injectedId;

        private TestRestorableWidget Widget => (TestRestorableWidget)StateWidget;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RestoreStateLog.Add(oldBucket);
            RegisterForRestoration(Property, "foo");
            if (_reregisterAdditionalProperty && AdditionalProperty != null)
            {
                RegisterForRestoration(AdditionalProperty!, "additional");
            }
        }

        protected override void DidToggleBucket(RestorationBucket? oldBucket)
        {
            ToggleBucketLog.Add(oldBucket);
            base.DidToggleBucket(oldBucket);
        }

        public override void Dispose()
        {
            base.Dispose();
            Property.Dispose();
            AdditionalProperty?.Dispose();
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }

        public void SetProperties(Action fn) => SetState(fn);

        public void InjectId(string id)
        {
            _injectedId = id;
            DidUpdateRestorationId();
        }

        public void RegisterAdditionalProperty(bool reregister = true)
        {
            AdditionalProperty ??= new LocalTestRestorableProperty(11);
            RegisterForRestoration(AdditionalProperty!, "additional");
            _reregisterAdditionalProperty = reregister;
        }

        public void UnregisterAdditionalProperty()
        {
            UnregisterFromRestoration(AdditionalProperty!);
        }

        public void RegisterPropertyUnderSameId()
        {
            RegisterForRestoration(new LocalTestRestorableProperty(11), "foo");
        }

        protected override string? RestorationId => _injectedId ?? Widget.RestorationId;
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

    private sealed class LocalTestRestorableProperty : RestorableProperty<object?>
    {
        public List<string> Log { get; set; } = [];

        private bool _enabled = true;

        private object? _value;

        public LocalTestRestorableProperty(object? value)
        {
            _value = value;
        }

        public override bool Enabled => _enabled;

        // setter
        public void SetEnabled(bool value)
        {
            _enabled = value;
            NotifyListeners();
        }

        public override object? CreateDefaultValue()
        {
            Log.Add("createDefaultValue");
            return _value;
        }

        public override object? FromPrimitives(object? data)
        {
            Log.Add("fromPrimitives");
            return data;
        }

        public object? Value
        {
            get
            {
                Assert.True(IsRegistered);
                return _value;
            }
        }

        // setter
        public void SetValue(object? value)
        {
            _value = value;
            NotifyListeners();
        }

        public override void InitWithValue(object? v)
        {
            Log.Add("initWithValue");
            _value = v;
        }

        public override object? ToPrimitives()
        {
            Log.Add("toPrimitives");
            return _value;
        }
    }
}
