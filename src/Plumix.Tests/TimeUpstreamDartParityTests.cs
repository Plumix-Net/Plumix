using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/time_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class TimeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "returns HourFormat.h for 12-hour formats")]
    public void ReturnsHourFormatHFor12HourFormats()
    {
        List<TimeOfDayFormat> formats = [TimeOfDayFormat.HColonMmSpaceA, TimeOfDayFormat.ASpaceHColonMm];
        foreach (var format in formats)
        {
            Assert.Equal(HourFormat.H12, TimeOfDay.HourFormatOf(format));
        }
    }

    [Fact(DisplayName = "returns HourFormat.H for non-padded 24-hour format")]
    public void ReturnsHourFormatHForNonPadded24HourFormat()
    {
        Assert.Equal(HourFormat.H, TimeOfDay.HourFormatOf(TimeOfDayFormat.HColonMm));
    }

    [Fact(DisplayName = "returns HourFormat.HH for zero-padded 24-hour formats")]
    public void ReturnsHourFormatHHForZeroPadded24HourFormats()
    {
        List<TimeOfDayFormat> formats = [
            TimeOfDayFormat.HHDotMm,
            TimeOfDayFormat.HHColonMm,
            TimeOfDayFormat.FrenchCanadian
        ];
        foreach (var format in formats)
        {
            Assert.Equal(HourFormat.HH, TimeOfDay.HourFormatOf(format));
        }
    }

    [Fact(DisplayName = "respects alwaysUse24HourFormat option")]
    public void RespectsAlwaysUse24HourFormatOption()
    {
        using FrameworkDartTester tester = CreateTester();
        string PumpTest(bool alwaysUse24HourFormat)
        {
            string formattedValue = null!;
            tester.PumpWidget(new MaterialApp(home: new MediaQuery(
                data: new MediaQueryData(AlwaysUse24HourFormat: alwaysUse24HourFormat),
                child: new Builder(builder: context =>
                {
                    formattedValue = new TimeOfDay(hour: 7, minute: 0).Format(context);
                    return new Container();
                }))));
            return formattedValue;
        }

        Assert.Equal("7:00 AM", PumpTest(false));
        Assert.Equal("07:00", PumpTest(true));
    }

    [Fact(DisplayName = "hourOfPeriod returns correct value")]
    public void HourOfPeriodReturnsCorrectValue()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/59158.
        Assert.Equal(12, new TimeOfDay(minute: 0, hour: 0).HourOfPeriod);
        Assert.Equal(1, new TimeOfDay(minute: 0, hour: 1).HourOfPeriod);
        Assert.Equal(2, new TimeOfDay(minute: 0, hour: 2).HourOfPeriod);
        Assert.Equal(3, new TimeOfDay(minute: 0, hour: 3).HourOfPeriod);
        Assert.Equal(4, new TimeOfDay(minute: 0, hour: 4).HourOfPeriod);
        Assert.Equal(5, new TimeOfDay(minute: 0, hour: 5).HourOfPeriod);
        Assert.Equal(6, new TimeOfDay(minute: 0, hour: 6).HourOfPeriod);
        Assert.Equal(7, new TimeOfDay(minute: 0, hour: 7).HourOfPeriod);
        Assert.Equal(8, new TimeOfDay(minute: 0, hour: 8).HourOfPeriod);
        Assert.Equal(9, new TimeOfDay(minute: 0, hour: 9).HourOfPeriod);
        Assert.Equal(10, new TimeOfDay(minute: 0, hour: 10).HourOfPeriod);
        Assert.Equal(11, new TimeOfDay(minute: 0, hour: 11).HourOfPeriod);
        Assert.Equal(12, new TimeOfDay(minute: 0, hour: 12).HourOfPeriod);
        Assert.Equal(1, new TimeOfDay(minute: 0, hour: 13).HourOfPeriod);
        Assert.Equal(2, new TimeOfDay(minute: 0, hour: 14).HourOfPeriod);
        Assert.Equal(3, new TimeOfDay(minute: 0, hour: 15).HourOfPeriod);
        Assert.Equal(4, new TimeOfDay(minute: 0, hour: 16).HourOfPeriod);
        Assert.Equal(5, new TimeOfDay(minute: 0, hour: 17).HourOfPeriod);
        Assert.Equal(6, new TimeOfDay(minute: 0, hour: 18).HourOfPeriod);
        Assert.Equal(7, new TimeOfDay(minute: 0, hour: 19).HourOfPeriod);
        Assert.Equal(8, new TimeOfDay(minute: 0, hour: 20).HourOfPeriod);
        Assert.Equal(9, new TimeOfDay(minute: 0, hour: 21).HourOfPeriod);
        Assert.Equal(10, new TimeOfDay(minute: 0, hour: 22).HourOfPeriod);
        Assert.Equal(11, new TimeOfDay(minute: 0, hour: 23).HourOfPeriod);
    }

    [DebugOnlyFact(DisplayName = "value is not accessible when not registered")]
    public void ValueIsNotAccessibleWhenNotRegistered()
    {
        using FrameworkDartTester tester = CreateTester();
        var property = new RestorableTimeOfDay(new TimeOfDay(hour: 20, minute: 4));
        AddTearDown(property.Dispose);
        Assert.Throws<AssertionError>(() => property.Value);
    }

    [Fact(DisplayName = "work when not in restoration scope")]
    public void WorkWhenNotInRestorationScope()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new RestorableWidget());

        RestorableWidgetState state = tester.State<RestorableWidgetState>(Find.ByType<RestorableWidget>());

        // Initialized to default values.
        Assert.Equal(new TimeOfDay(hour: 10, minute: 5), state.TimeOfDay.Value);

        // Modify values.
        state.SetProperties(() =>
        {
            state.TimeOfDay.Value = new TimeOfDay(hour: 2, minute: 2);
        });
        tester.Pump();

        Assert.Equal(new TimeOfDay(hour: 2, minute: 2), state.TimeOfDay.Value);
    }

    [Fact(DisplayName = "restart and restore")]
    public void RestartAndRestore()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new RestorableWidget()));

        RestorableWidgetState state = tester.State<RestorableWidgetState>(Find.ByType<RestorableWidget>());

        // Initialized to default values.
        Assert.Equal(new TimeOfDay(hour: 10, minute: 5), state.TimeOfDay.Value);

        // Modify values.
        state.SetProperties(() =>
        {
            state.TimeOfDay.Value = new TimeOfDay(hour: 2, minute: 2);
        });
        tester.Pump();

        Assert.Equal(new TimeOfDay(hour: 2, minute: 2), state.TimeOfDay.Value);

        // Restores to previous values.
        tester.RestartAndRestore();
        var oldState = state;
        state = tester.State<RestorableWidgetState>(Find.ByType<RestorableWidget>());
        Assert.NotSame(oldState, state);

        Assert.Equal(new TimeOfDay(hour: 2, minute: 2), state.TimeOfDay.Value);
    }

    [Fact(DisplayName = "restore to older state")]
    public void RestoreToOlderState()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new RestorableWidget()));

        RestorableWidgetState state = tester.State<RestorableWidgetState>(Find.ByType<RestorableWidget>());

        // Modify values.
        state.SetProperties(() =>
        {
            state.TimeOfDay.Value = new TimeOfDay(hour: 2, minute: 2);
        });
        tester.Pump();

        TestRestorationData restorationData = tester.GetRestorationData();

        // Modify values.
        state.SetProperties(() =>
        {
            state.TimeOfDay.Value = new TimeOfDay(hour: 4, minute: 4);
        });
        tester.Pump();

        // Restore to previous.
        tester.RestoreFrom(restorationData);
        Assert.Equal(new TimeOfDay(hour: 2, minute: 2), state.TimeOfDay.Value);

        // Restore to empty data will re-initialize to default values.
        tester.RestoreFrom(TestRestorationData.Empty);
        Assert.Equal(new TimeOfDay(hour: 10, minute: 5), state.TimeOfDay.Value);
    }

    [Fact(DisplayName = "call notifiers when value changes")]
    public void CallNotifiersWhenValueChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new RootRestorationScope(restorationId: "root-child", child: new RestorableWidget()));

        RestorableWidgetState state = tester.State<RestorableWidgetState>(Find.ByType<RestorableWidget>());

        List<string> notifyLog = [];

        state.TimeOfDay.AddListener(() =>
        {
            notifyLog.Add("hello world");
        });

        state.SetProperties(() =>
        {
            state.TimeOfDay.Value = new TimeOfDay(hour: 2, minute: 2);
        });
        Assert.Equal("hello world", notifyLog.Single());
        notifyLog.Clear();
        tester.Pump();

        // Does not notify when set to same value.
        state.SetProperties(() =>
        {
            state.TimeOfDay.Value = new TimeOfDay(hour: 2, minute: 2);
        });

        Assert.Empty(notifyLog);
    }

    [Fact(DisplayName = "correctly compares to other TimeOfDays")]
    public void CorrectlyComparesToOtherTimeOfDays()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.True(new TimeOfDay(hour: 0, minute: 0).CompareTo(new TimeOfDay(hour: 1, minute: 0)) < 0);
        Assert.True(new TimeOfDay(hour: 20, minute: 0).CompareTo(new TimeOfDay(hour: 20, minute: 1)) < 0);
        Assert.Equal(0, new TimeOfDay(hour: 0, minute: 0).CompareTo(new TimeOfDay(hour: 0, minute: 0)));
        Assert.True(new TimeOfDay(hour: 1, minute: 0).CompareTo(new TimeOfDay(hour: 0, minute: 0)) > 0);
        Assert.True(new TimeOfDay(hour: 20, minute: 1).CompareTo(new TimeOfDay(hour: 20, minute: 0)) > 0);

        Assert.True(new TimeOfDay(hour: 0, minute: 0).IsBefore(new TimeOfDay(hour: 1, minute: 0)));
        Assert.True(new TimeOfDay(hour: 0, minute: 0).IsBefore(new TimeOfDay(hour: 23, minute: 0)));
        Assert.True(new TimeOfDay(hour: 0, minute: 0).IsBefore(new TimeOfDay(hour: 0, minute: 10)));
        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsBefore(new TimeOfDay(hour: 0, minute: 0)));
        Assert.False(new TimeOfDay(hour: 1, minute: 0).IsBefore(new TimeOfDay(hour: 0, minute: 0)));
        Assert.False(new TimeOfDay(hour: 23, minute: 0).IsBefore(new TimeOfDay(hour: 0, minute: 0)));
        Assert.False(new TimeOfDay(hour: 0, minute: 10).IsBefore(new TimeOfDay(hour: 0, minute: 0)));

        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsAfter(new TimeOfDay(hour: 1, minute: 0)));
        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsAfter(new TimeOfDay(hour: 23, minute: 0)));
        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsAfter(new TimeOfDay(hour: 0, minute: 10)));
        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsAfter(new TimeOfDay(hour: 0, minute: 0)));
        Assert.True(new TimeOfDay(hour: 1, minute: 0).IsAfter(new TimeOfDay(hour: 0, minute: 0)));
        Assert.True(new TimeOfDay(hour: 23, minute: 0).IsAfter(new TimeOfDay(hour: 0, minute: 0)));
        Assert.True(new TimeOfDay(hour: 0, minute: 10).IsAfter(new TimeOfDay(hour: 0, minute: 0)));

        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsAtSameTimeAs(new TimeOfDay(hour: 1, minute: 0)));
        Assert.False(new TimeOfDay(hour: 0, minute: 0).IsAtSameTimeAs(new TimeOfDay(hour: 0, minute: 10)));
        Assert.True(new TimeOfDay(hour: 0, minute: 0).IsAtSameTimeAs(new TimeOfDay(hour: 0, minute: 0)));
        Assert.False(new TimeOfDay(hour: 1, minute: 0).IsAtSameTimeAs(new TimeOfDay(hour: 0, minute: 0)));
        Assert.False(new TimeOfDay(hour: 0, minute: 10).IsAtSameTimeAs(new TimeOfDay(hour: 0, minute: 0)));
    }

    private sealed class RestorableWidget : StatefulWidget
    {
        public RestorableWidget()
        {
        }

        public override State CreateState() => new RestorableWidgetState();
    }

    private sealed class RestorableWidgetState : RestorationState<RestorableWidget>
    {
        public RestorableTimeOfDay TimeOfDay { get; } = new RestorableTimeOfDay(new TimeOfDay(hour: 10, minute: 5));

        protected override void RestoreState(RestorationBucket? oldBucket, bool initialRestore)
        {
            RegisterForRestoration(TimeOfDay, "time_of_day");
        }

        public void SetProperties(Action callback)
        {
            SetState(callback);
        }

        public override Widget Build(BuildContext context)
        {
            return new SizedBox();
        }

        protected override string? RestorationId => "widget";

        public override void Dispose()
        {
            TimeOfDay.Dispose();
            base.Dispose();
        }
    }
}
