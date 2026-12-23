using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/restorable_property_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RestorablePropertyUpstreamDartParityTests
{
    [DebugOnlyFact(DisplayName = "value is not accessible when not registered")]
    public void ValueIsNotAccessibleWhenNotRegistered()
    {
        using var tester = new FrameworkDartTester();
        var numValue = new RestorableNum<double>(0);
        tester.AddTearDown(() => numValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => numValue.Value);
        var doubleValue = new RestorableDouble(1.0);
        tester.AddTearDown(() => doubleValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => doubleValue.Value);
        var intValue = new RestorableInt(1);
        tester.AddTearDown(() => intValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => intValue.Value);
        var stringValue = new RestorableString("hello");
        tester.AddTearDown(() => stringValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => stringValue.Value);
        var boolValue = new RestorableBool(true);
        tester.AddTearDown(() => boolValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => boolValue.Value);
        var nullableNumValue = new RestorableNumN<double>(0);
        tester.AddTearDown(() => nullableNumValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableNumValue.Value);
        var nullableDoubleValue = new RestorableDoubleN(1.0);
        tester.AddTearDown(() => nullableDoubleValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableDoubleValue.Value);
        var nullableIntValue = new RestorableIntN(1);
        tester.AddTearDown(() => nullableIntValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableIntValue.Value);
        var nullableStringValue = new RestorableStringN("hello");
        tester.AddTearDown(() => nullableStringValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableStringValue.Value);
        var nullableBoolValue = new RestorableBoolN(true);
        tester.AddTearDown(() => nullableBoolValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableBoolValue.Value);
        var controllerValue = new RestorableTextEditingController();
        tester.AddTearDown(() => controllerValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => controllerValue.Value);
        var dateTimeValue = new RestorableDateTime(new DateTime(2020, 4, 3));
        tester.AddTearDown(() => dateTimeValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => dateTimeValue.Value);
        var nullableDateTimeValue = new RestorableDateTimeN(new DateTime(2020, 4, 3));
        tester.AddTearDown(() => nullableDateTimeValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableDateTimeValue.Value);
        var nullableEnumValue = new RestorableEnumN<TestEnum>(TestEnum.One, values: Enum.GetValues<TestEnum>());
        tester.AddTearDown(() => nullableEnumValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableEnumValue.Value);
        var enumValue = new RestorableEnum<TestEnum>(TestEnum.One, values: Enum.GetValues<TestEnum>());
        tester.AddTearDown(() => enumValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => enumValue.Value);
        var objectValue = new TestRestorableValue();
        tester.AddTearDown(() => objectValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => objectValue.Value);
    }

    [DebugOnlyFact(DisplayName = "X dispatches creation in constructor")]
    public void XDispatchesCreationInConstructor()
    {
        using var widgetTester = new FrameworkDartTester();
        Assert.Equal(
            ["Created", "Disposed"],
            DartTestUtils.MemoryEvents<RestorableDateTimeN>(() => new RestorableDateTimeN(null).Dispose()));
    }

    [Fact(DisplayName = "work when not in restoration scope")]
    public void WorkWhenNotInRestorationScope()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new LocalRestorableWidget());

        Finds.OneWidget(Find.Text("hello world"));
        LocalRestorableWidgetState state = tester.State<LocalRestorableWidgetState>(
            Find.ByType<LocalRestorableWidget>());

        // Initialized to default values.
        Assert.Equal(99, state.NumValue.Value);
        Assert.Equal(123.2, state.DoubleValue.Value);
        Assert.Equal(42, state.IntValue.Value);
        Assert.Equal("hello world", state.StringValue.Value);
        Assert.False(state.BoolValue.Value);
        Assert.Equal(new DateTime(2021, 3, 16), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.One, state.EnumValue.Value);
        Assert.Null(state.NullableNumValue.Value);
        Assert.Null(state.NullableDoubleValue.Value);
        Assert.Null(state.NullableIntValue.Value);
        Assert.Null(state.NullableStringValue.Value);
        Assert.Null(state.NullableBoolValue.Value);
        Assert.Null(state.NullableDateTimeValue.Value);
        Assert.Null(state.NullableEnumValue.Value);
        Assert.Equal("FooBar", state.ControllerValue.Value.Text);
        Assert.Equal(55, state.ObjectValue.Value);

        // Modify values.
        state.SetProperties(() =>
        {
            state.NumValue.Value = 42.2;
            state.DoubleValue.Value = 441.3;
            state.IntValue.Value = 10;
            state.StringValue.Value = "guten tag";
            state.BoolValue.Value = true;
            state.DateTimeValue.Value = new DateTime(2020, 7, 4);
            state.EnumValue.Value = TestEnum.Two;
            state.NullableNumValue.Value = 5.0;
            state.NullableDoubleValue.Value = 2.0;
            state.NullableIntValue.Value = 1;
            state.NullableStringValue.Value = "hullo";
            state.NullableBoolValue.Value = false;
            state.NullableDateTimeValue.Value = new DateTime(2020, 4, 4);
            state.NullableEnumValue.Value = TestEnum.Three;
            state.ControllerValue.Value.Text = "blabla";
            state.ObjectValue.Value = 53;
        });
        tester.Pump();

        Assert.Equal(42.2, state.NumValue.Value);
        Assert.Equal(441.3, state.DoubleValue.Value);
        Assert.Equal(10, state.IntValue.Value);
        Assert.Equal("guten tag", state.StringValue.Value);
        Assert.True(state.BoolValue.Value);
        Assert.Equal(new DateTime(2020, 7, 4), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.Two, state.EnumValue.Value);
        Assert.Equal(5.0, state.NullableNumValue.Value);
        Assert.Equal(2.0, state.NullableDoubleValue.Value);
        Assert.Equal(1, state.NullableIntValue.Value);
        Assert.Equal("hullo", state.NullableStringValue.Value);
        Assert.False(state.NullableBoolValue.Value);
        Assert.Equal(new DateTime(2020, 4, 4), state.NullableDateTimeValue.Value);
        Assert.Equal(TestEnum.Three, state.NullableEnumValue.Value);
        Assert.Equal("blabla", state.ControllerValue.Value.Text);
        Assert.Equal(53, state.ObjectValue.Value);
        Finds.OneWidget(Find.Text("guten tag"));
    }

    [Fact(DisplayName = "restart and restore")]
    public void RestartAndRestore()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new LocalRestorableWidget()));

        Finds.OneWidget(Find.Text("hello world"));
        LocalRestorableWidgetState state = tester.State<LocalRestorableWidgetState>(
            Find.ByType<LocalRestorableWidget>());

        // Initialized to default values.
        Assert.Equal(99, state.NumValue.Value);
        Assert.Equal(123.2, state.DoubleValue.Value);
        Assert.Equal(42, state.IntValue.Value);
        Assert.Equal("hello world", state.StringValue.Value);
        Assert.False(state.BoolValue.Value);
        Assert.Equal(new DateTime(2021, 3, 16), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.One, state.EnumValue.Value);
        Assert.Null(state.NullableNumValue.Value);
        Assert.Null(state.NullableDoubleValue.Value);
        Assert.Null(state.NullableIntValue.Value);
        Assert.Null(state.NullableStringValue.Value);
        Assert.Null(state.NullableBoolValue.Value);
        Assert.Null(state.NullableDateTimeValue.Value);
        Assert.Null(state.NullableEnumValue.Value);
        Assert.Equal("FooBar", state.ControllerValue.Value.Text);
        Assert.Equal(55, state.ObjectValue.Value);

        // Modify values.
        state.SetProperties(() =>
        {
            state.NumValue.Value = 42.2;
            state.DoubleValue.Value = 441.3;
            state.IntValue.Value = 10;
            state.StringValue.Value = "guten tag";
            state.BoolValue.Value = true;
            state.DateTimeValue.Value = new DateTime(2020, 7, 4);
            state.EnumValue.Value = TestEnum.Two;
            state.NullableNumValue.Value = 5.0;
            state.NullableDoubleValue.Value = 2.0;
            state.NullableIntValue.Value = 1;
            state.NullableStringValue.Value = "hullo";
            state.NullableBoolValue.Value = false;
            state.NullableDateTimeValue.Value = new DateTime(2020, 4, 4);
            state.NullableEnumValue.Value = TestEnum.Three;
            state.ControllerValue.Value.Text = "blabla";
            state.ObjectValue.Value = 53;
        });
        tester.Pump();

        Assert.Equal(42.2, state.NumValue.Value);
        Assert.Equal(441.3, state.DoubleValue.Value);
        Assert.Equal(10, state.IntValue.Value);
        Assert.Equal("guten tag", state.StringValue.Value);
        Assert.True(state.BoolValue.Value);
        Assert.Equal(new DateTime(2020, 7, 4), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.Two, state.EnumValue.Value);
        Assert.Equal(5.0, state.NullableNumValue.Value);
        Assert.Equal(2.0, state.NullableDoubleValue.Value);
        Assert.Equal(1, state.NullableIntValue.Value);
        Assert.Equal("hullo", state.NullableStringValue.Value);
        Assert.False(state.NullableBoolValue.Value);
        Assert.Equal(new DateTime(2020, 4, 4), state.NullableDateTimeValue.Value);
        Assert.Equal(TestEnum.Three, state.NullableEnumValue.Value);
        Assert.Equal("blabla", state.ControllerValue.Value.Text);
        Assert.Equal(53, state.ObjectValue.Value);
        Finds.OneWidget(Find.Text("guten tag"));

        // Restores to previous values.
        tester.RestartAndRestore();
        var oldState = state;
        state = tester.State<LocalRestorableWidgetState>(Find.ByType<LocalRestorableWidget>());
        Assert.NotSame(oldState, state);

        Assert.Equal(42.2, state.NumValue.Value);
        Assert.Equal(441.3, state.DoubleValue.Value);
        Assert.Equal(10, state.IntValue.Value);
        Assert.Equal("guten tag", state.StringValue.Value);
        Assert.True(state.BoolValue.Value);
        Assert.Equal(new DateTime(2020, 7, 4), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.Two, state.EnumValue.Value);
        Assert.Equal(5.0, state.NullableNumValue.Value);
        Assert.Equal(2.0, state.NullableDoubleValue.Value);
        Assert.Equal(1, state.NullableIntValue.Value);
        Assert.Equal("hullo", state.NullableStringValue.Value);
        Assert.False(state.NullableBoolValue.Value);
        Assert.Equal(new DateTime(2020, 4, 4), state.NullableDateTimeValue.Value);
        Assert.Equal(TestEnum.Three, state.NullableEnumValue.Value);
        Assert.Equal("blabla", state.ControllerValue.Value.Text);
        Assert.Equal(53, state.ObjectValue.Value);
        Finds.OneWidget(Find.Text("guten tag"));
    }

    [Fact(DisplayName = "restore to older state")]
    public void RestoreToOlderState()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new LocalRestorableWidget()));

        Finds.OneWidget(Find.Text("hello world"));
        LocalRestorableWidgetState state = tester.State<LocalRestorableWidgetState>(
            Find.ByType<LocalRestorableWidget>());

        // Modify values.
        state.SetProperties(() =>
        {
            state.NumValue.Value = 42.2;
            state.DoubleValue.Value = 441.3;
            state.IntValue.Value = 10;
            state.StringValue.Value = "guten tag";
            state.BoolValue.Value = true;
            state.DateTimeValue.Value = new DateTime(2020, 7, 4);
            state.EnumValue.Value = TestEnum.Two;
            state.NullableNumValue.Value = 5.0;
            state.NullableDoubleValue.Value = 2.0;
            state.NullableIntValue.Value = 1;
            state.NullableStringValue.Value = "hullo";
            state.NullableBoolValue.Value = false;
            state.NullableDateTimeValue.Value = new DateTime(2020, 4, 4);
            state.NullableEnumValue.Value = TestEnum.Three;
            state.ControllerValue.Value.Text = "blabla";
            state.ObjectValue.Value = 53;
        });
        tester.Pump();
        Finds.OneWidget(Find.Text("guten tag"));

        TestRestorationData restorationData = tester.GetRestorationData();

        // Modify values.
        state.SetProperties(() =>
        {
            state.NumValue.Value = 20;
            state.DoubleValue.Value = 20.0;
            state.IntValue.Value = 20;
            state.StringValue.Value = "ciao";
            state.BoolValue.Value = false;
            state.DateTimeValue.Value = new DateTime(2020, 3, 2);
            state.EnumValue.Value = TestEnum.Four;
            state.NullableNumValue.Value = 20.0;
            state.NullableDoubleValue.Value = 20.0;
            state.NullableIntValue.Value = 20;
            state.NullableStringValue.Value = "ni hao";
            state.NullableBoolValue.Value = null;
            state.NullableDateTimeValue.Value = new DateTime(2020, 5, 5);
            state.NullableEnumValue.Value = TestEnum.Two;
            state.ControllerValue.Value.Text = "blub";
            state.ObjectValue.Value = 20;
        });
        tester.Pump();
        Finds.OneWidget(Find.Text("ciao"));
        TextEditingController controller = state.ControllerValue.Value;

        // Restore to previous.
        tester.RestoreFrom(restorationData);
        Assert.Equal(42.2, state.NumValue.Value);
        Assert.Equal(441.3, state.DoubleValue.Value);
        Assert.Equal(10, state.IntValue.Value);
        Assert.Equal("guten tag", state.StringValue.Value);
        Assert.True(state.BoolValue.Value);
        Assert.Equal(new DateTime(2020, 7, 4), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.Two, state.EnumValue.Value);
        Assert.Equal(5.0, state.NullableNumValue.Value);
        Assert.Equal(2.0, state.NullableDoubleValue.Value);
        Assert.Equal(1, state.NullableIntValue.Value);
        Assert.Equal("hullo", state.NullableStringValue.Value);
        Assert.False(state.NullableBoolValue.Value);
        Assert.Equal(new DateTime(2020, 4, 4), state.NullableDateTimeValue.Value);
        Assert.Equal(TestEnum.Three, state.NullableEnumValue.Value);
        Assert.Equal("blabla", state.ControllerValue.Value.Text);
        Assert.Equal(53, state.ObjectValue.Value);
        Finds.OneWidget(Find.Text("guten tag"));
        Assert.NotSame(controller, state.ControllerValue.Value);

        // Restore to empty data will re-initialize to default values.
        tester.RestoreFrom(TestRestorationData.Empty);
        Assert.Equal(99, state.NumValue.Value);
        Assert.Equal(123.2, state.DoubleValue.Value);
        Assert.Equal(42, state.IntValue.Value);
        Assert.Equal("hello world", state.StringValue.Value);
        Assert.False(state.BoolValue.Value);
        Assert.Equal(new DateTime(2021, 3, 16), state.DateTimeValue.Value);
        Assert.Equal(TestEnum.One, state.EnumValue.Value);
        Assert.Null(state.NullableNumValue.Value);
        Assert.Null(state.NullableDoubleValue.Value);
        Assert.Null(state.NullableIntValue.Value);
        Assert.Null(state.NullableStringValue.Value);
        Assert.Null(state.NullableBoolValue.Value);
        Assert.Null(state.NullableDateTimeValue.Value);
        Assert.Null(state.NullableEnumValue.Value);
        Assert.Equal("FooBar", state.ControllerValue.Value.Text);
        Assert.Equal(55, state.ObjectValue.Value);
        Finds.OneWidget(Find.Text("hello world"));
    }

    [Fact(DisplayName = "call notifiers when value changes")]
    public void CallNotifiersWhenValueChanges()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new LocalRestorableWidget()));

        Finds.OneWidget(Find.Text("hello world"));
        LocalRestorableWidgetState state = tester.State<LocalRestorableWidgetState>(
            Find.ByType<LocalRestorableWidget>());

        List<string> notifyLog = [];

        state.NumValue.AddListener(() => notifyLog.Add("num"));
        state.DoubleValue.AddListener(() => notifyLog.Add("double"));
        state.IntValue.AddListener(() => notifyLog.Add("int"));
        state.StringValue.AddListener(() => notifyLog.Add("string"));
        state.BoolValue.AddListener(() => notifyLog.Add("bool"));
        state.DateTimeValue.AddListener(() => notifyLog.Add("date-time"));
        state.EnumValue.AddListener(() => notifyLog.Add("enum"));
        state.NullableNumValue.AddListener(() => notifyLog.Add("nullable-num"));
        state.NullableDoubleValue.AddListener(() => notifyLog.Add("nullable-double"));
        state.NullableIntValue.AddListener(() => notifyLog.Add("nullable-int"));
        state.NullableStringValue.AddListener(() => notifyLog.Add("nullable-string"));
        state.NullableBoolValue.AddListener(() => notifyLog.Add("nullable-bool"));
        state.NullableDateTimeValue.AddListener(() => notifyLog.Add("nullable-date-time"));
        state.NullableEnumValue.AddListener(() => notifyLog.Add("nullable-enum"));
        state.ControllerValue.AddListener(() => notifyLog.Add("controller"));
        state.ObjectValue.AddListener(() => notifyLog.Add("object"));

        state.SetProperties(() => state.NumValue.Value = 42.2);
        Assert.Equal("num", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.DoubleValue.Value = 42.2);
        Assert.Equal("double", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.IntValue.Value = 45);
        Assert.Equal("int", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.StringValue.Value = "bar");
        Assert.Equal("string", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.BoolValue.Value = true);
        Assert.Equal("bool", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.DateTimeValue.Value = new DateTime(2020, 7, 4));
        Assert.Equal("date-time", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.EnumValue.Value = TestEnum.Two);
        Assert.Equal("enum", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableNumValue.Value = 42.2);
        Assert.Equal("nullable-num", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableDoubleValue.Value = 42.2);
        Assert.Equal("nullable-double", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableIntValue.Value = 45);
        Assert.Equal("nullable-int", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableStringValue.Value = "bar");
        Assert.Equal("nullable-string", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableBoolValue.Value = true);
        Assert.Equal("nullable-bool", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableDateTimeValue.Value = new DateTime(2020, 4, 4));
        Assert.Equal("nullable-date-time", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.NullableEnumValue.Value = TestEnum.Three);
        Assert.Equal("nullable-enum", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.ControllerValue.Value.Text = "foo");
        Assert.Equal("controller", notifyLog.Single());
        notifyLog.Clear();

        state.SetProperties(() => state.ObjectValue.Value = 42);
        Assert.Equal("object", notifyLog.Single());
        notifyLog.Clear();

        tester.Pump();
        Finds.OneWidget(Find.Text("bar"));

        // Does not notify when set to same value.
        state.SetProperties(() =>
        {
            state.NumValue.Value = 42.2;
            state.DoubleValue.Value = 42.2;
            state.IntValue.Value = 45;
            state.StringValue.Value = "bar";
            state.BoolValue.Value = true;
            state.DateTimeValue.Value = new DateTime(2020, 7, 4);
            state.EnumValue.Value = TestEnum.Two;
            state.NullableNumValue.Value = 42.2;
            state.NullableDoubleValue.Value = 42.2;
            state.NullableIntValue.Value = 45;
            state.NullableStringValue.Value = "bar";
            state.NullableBoolValue.Value = true;
            state.NullableDateTimeValue.Value = new DateTime(2020, 4, 4);
            state.NullableEnumValue.Value = TestEnum.Three;
            state.ControllerValue.Value.Text = "foo";
            state.ObjectValue.Value = 42;
        });

        Assert.Empty(notifyLog);
    }

    [DebugOnlyFact(DisplayName = "RestorableEnum and RestorableEnumN assert if default value is not in enum")]
    public void RestorableEnumAndRestorableEnumNAssertIfDefaultValueIsNotInEnum()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new RestorableEnum<TestEnum>(
            TestEnum.Four,
            values: Enum.GetValues<TestEnum>().ToHashSet().Except([TestEnum.Four]).ToHashSet()));
        Assert.ThrowsAny<AssertionError>(() => new RestorableEnumN<TestEnum>(
            TestEnum.Four,
            values: Enum.GetValues<TestEnum>().ToHashSet().Except([TestEnum.Four]).ToHashSet()));
    }

    [DebugOnlyFact(DisplayName = "RestorableEnum and RestorableEnumN assert if unknown values are set")]
    public void RestorableEnumAndRestorableEnumNAssertIfUnknownValuesAreSet()
    {
        using var tester = new FrameworkDartTester();
        var enumMissingValue = new RestorableEnum<TestEnum>(
            TestEnum.One,
            values: Enum.GetValues<TestEnum>().ToHashSet().Except([TestEnum.Four]).ToHashSet());
        tester.AddTearDown(() => enumMissingValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => enumMissingValue.Value = TestEnum.Four);
        var nullableEnumMissingValue = new RestorableEnumN<TestEnum>(
            null,
            values: Enum.GetValues<TestEnum>().ToHashSet().Except([TestEnum.Four]).ToHashSet());
        tester.AddTearDown(() => nullableEnumMissingValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableEnumMissingValue.Value = TestEnum.Four);
    }

    [DebugOnlyFact(DisplayName = "RestorableEnum and RestorableEnumN assert if unknown values are restored")]
    public void RestorableEnumAndRestorableEnumNAssertIfUnknownValuesAreRestored()
    {
        using var tester = new FrameworkDartTester();
        var enumMissingValue = new RestorableEnum<TestEnum>(
            TestEnum.One,
            values: Enum.GetValues<TestEnum>().ToHashSet().Except([TestEnum.Four]).ToHashSet());
        tester.AddTearDown(() => enumMissingValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => enumMissingValue.FromPrimitives("four"));
        var nullableEnumMissingValue = new RestorableEnumN<TestEnum>(
            null,
            values: Enum.GetValues<TestEnum>().ToHashSet().Except([TestEnum.Four]).ToHashSet());
        tester.AddTearDown(() => nullableEnumMissingValue.Dispose());
        Assert.ThrowsAny<AssertionError>(() => nullableEnumMissingValue.FromPrimitives("four"));
    }

    [Fact(DisplayName = "RestorableN types are properly defined")]
    public void RestorableNTypesAreProperlyDefined()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new LocalRestorableWidget()));

        Finds.OneWidget(Find.Text("hello world"));
        LocalRestorableWidgetState state = tester.State<LocalRestorableWidgetState>(
            Find.ByType<LocalRestorableWidget>());
        state.SetProperties(() =>
        {
            state.NullableIntValue.Value = 24;
            state.NullableDoubleValue.Value = 1.5;
        });

        // The following types of asserts do not work. They pass even when the
        // type of `value` is a `num` and not an `int` because `num` is a
        // superclass of `int`. This test is intended to prevent a regression
        // where RestorableIntN's value is of type `num?`, but it is passed into
        // a function which requires an `int?` value. This resulted in Dart
        // compile-time errors.
        //
        // expect(state.nullableIntValue.value, isA<int>());
        // expect(state.nullableIntValue.value.runtimeType, int);
        // A function that takes a nullable int value.
        void TakesInt(int? value)
        {
        }
        // The following would result in a Dart compile-time error if `value` is
        // a `num?` instead of an `int?`.
        TakesInt(state.NullableIntValue.Value);

        // A function that takes a nullable double value.
        void TakesDouble(double? value)
        {
        }
        // The following would result in a Dart compile-time error if `value` is
        // a `num?` instead of a `double?`.
        TakesDouble(state.NullableDoubleValue.Value);
    }

    private sealed class TestRestorableValue : RestorableValue<object?>
    {
        public int DidUpdateValueCallCount { get; set; } = 0;

        public override object? CreateDefaultValue()
        {
            return 55;
        }

        protected override void DidUpdateValue(object? oldValue)
        {
            DidUpdateValueCallCount++;
            NotifyListeners();
        }

        public override object? FromPrimitives(object? data)
        {
            return data;
        }

        public override object? ToPrimitives()
        {
            return Value;
        }
    }

    private sealed class LocalRestorableWidget : StatefulWidget
    {
        public LocalRestorableWidget()
        {
        }

        public override State CreateState() => new LocalRestorableWidgetState();
    }

    private sealed class LocalRestorableWidgetState : RestorationState
    {
        public RestorableNum<double> NumValue { get; } = new RestorableNum<double>(99);

        public RestorableDouble DoubleValue { get; } = new RestorableDouble(123.2);

        public RestorableInt IntValue { get; } = new RestorableInt(42);

        public RestorableString StringValue { get; } = new RestorableString("hello world");

        public RestorableBool BoolValue { get; } = new RestorableBool(false);

        public RestorableDateTime DateTimeValue { get; } = new RestorableDateTime(new DateTime(2021, 3, 16));

        public RestorableEnum<TestEnum> EnumValue { get; } = new RestorableEnum<TestEnum>(
            TestEnum.One,
            values: Enum.GetValues<TestEnum>());

        public RestorableNumN<double> NullableNumValue { get; } = new RestorableNumN<double>(null);

        public RestorableDoubleN NullableDoubleValue { get; } = new RestorableDoubleN(null);

        public RestorableIntN NullableIntValue { get; } = new RestorableIntN(null);

        public RestorableStringN NullableStringValue { get; } = new RestorableStringN(null);

        public RestorableBoolN NullableBoolValue { get; } = new RestorableBoolN(null);

        public RestorableDateTimeN NullableDateTimeValue { get; } = new RestorableDateTimeN(null);

        public RestorableEnumN<TestEnum> NullableEnumValue { get; } = new RestorableEnumN<TestEnum>(
            null,
            values: Enum.GetValues<TestEnum>());

        public RestorableTextEditingController ControllerValue { get; } = new RestorableTextEditingController(
            text: "FooBar");

        public TestRestorableValue ObjectValue { get; } = new TestRestorableValue();

        private LocalRestorableWidget Widget => (LocalRestorableWidget)StateWidget;

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(NumValue, "num");
            RegisterForRestoration(DoubleValue, "double");
            RegisterForRestoration(IntValue, "int");
            RegisterForRestoration(StringValue, "string");
            RegisterForRestoration(BoolValue, "bool");
            RegisterForRestoration(DateTimeValue, "dateTime");
            RegisterForRestoration(EnumValue, "enum");
            RegisterForRestoration(NullableNumValue, "nullableNum");
            RegisterForRestoration(NullableDoubleValue, "nullableDouble");
            RegisterForRestoration(NullableIntValue, "nullableInt");
            RegisterForRestoration(NullableStringValue, "nullableString");
            RegisterForRestoration(NullableBoolValue, "nullableBool");
            RegisterForRestoration(NullableDateTimeValue, "nullableDateTime");
            RegisterForRestoration(NullableEnumValue, "nullableEnum");
            RegisterForRestoration(ControllerValue, "controller");
            RegisterForRestoration(ObjectValue, "object");
        }

        public override void Dispose()
        {
            NumValue.Dispose();
            DoubleValue.Dispose();
            IntValue.Dispose();
            StringValue.Dispose();
            BoolValue.Dispose();
            DateTimeValue.Dispose();
            EnumValue.Dispose();
            NullableNumValue.Dispose();
            NullableDoubleValue.Dispose();
            NullableIntValue.Dispose();
            NullableStringValue.Dispose();
            NullableBoolValue.Dispose();
            NullableDateTimeValue.Dispose();
            NullableEnumValue.Dispose();
            ControllerValue.Dispose();
            ObjectValue.Dispose();
            base.Dispose();
        }

        public void SetProperties(Action callback)
        {
            SetState(callback);
        }

        public override Widget Build(BuildContext context)
        {
            return new Text(StringValue.Value, textDirection: TextDirection.Ltr);
        }

        protected override string? RestorationId => "widget";
    }

    public enum TestEnum
    {
        One,
        Two,
        Three,
        Four,
    }
}
