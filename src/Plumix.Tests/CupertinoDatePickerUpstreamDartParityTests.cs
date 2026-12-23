using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/date_picker_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoDatePickerUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "initialTimerDuration falls within limit")]
    public void InitialTimerDurationFallsWithinLimit()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, initialTimerDuration: TimeSpan.FromDays(1));
        });

        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(
                onTimerDurationChanged: _ => { },
                initialTimerDuration: TimeSpan.FromSeconds(-1));
        });
    }

    [DebugOnlyFact(DisplayName = "minuteInterval is positive and is a factor of 60")]
    public void MinuteIntervalIsPositiveAndIsAFactorOf60()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, minuteInterval: 0);
        });
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, minuteInterval: -1);
        });
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, minuteInterval: 7);
        });
    }

    [DebugOnlyFact(DisplayName = "secondInterval is positive and is a factor of 60")]
    public void SecondIntervalIsPositiveAndIsAFactorOf60()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, secondInterval: 0);
        });
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, secondInterval: -1);
        });
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoTimerPicker(onTimerDurationChanged: _ => { }, secondInterval: 7);
        });
    }

    [Fact(DisplayName = "background color default value")]
    public void BackgroundColorDefaultValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTimerPicker(onTimerDurationChanged: _ => { })));

        IEnumerable<CupertinoPicker> pickers = tester.AllWidgets.OfType<CupertinoPicker>();
        Assert.DoesNotContain(pickers, picker => picker.BackgroundColor is not null);
    }

    [Fact(DisplayName = "background color can be null")]
    public void BackgroundColorCanBeNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTimerPicker(onTimerDurationChanged: _ => { })));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "specified background color is applied")]
    public void SpecifiedBackgroundColorIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            backgroundColor: CupertinoColors.Black)));

        IEnumerable<CupertinoPicker> pickers = tester.AllWidgets.OfType<CupertinoPicker>();
        Assert.DoesNotContain(pickers, picker => !Equals(picker.BackgroundColor, CupertinoColors.Black));
    }

    [Fact(DisplayName = "specified item extent value is applied")]
    public void SpecifiedItemExtentValueIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTimerPicker(
            itemExtent: 42,
            onTimerDurationChanged: _ => { })));

        IEnumerable<CupertinoPicker> pickers = tester.AllWidgets.OfType<CupertinoPicker>();
        Assert.DoesNotContain(pickers, picker => picker.ItemExtent != 42);
    }

    [Fact(DisplayName = "columns are ordered correctly when text direction is ltr")]
    public void ColumnsAreOrderedCorrectlyWhenTextDirectionIsLtr()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            initialTimerDuration: new TimeSpan(hours: 12, minutes: 30, seconds: 59))));

        Offset lastOffset = tester.GetTopLeft(Find.Text("12"));

        Assert.True(tester.GetTopLeft(Find.Text("hours")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("hours"));

        Assert.True(tester.GetTopLeft(Find.Text("30")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("30"));

        Assert.True(tester.GetTopLeft(Find.Text("min.")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("min."));

        Assert.True(tester.GetTopLeft(Find.Text("59")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("59"));

        Assert.True(tester.GetTopLeft(Find.Text("sec.")).Dx > lastOffset.Dx);
    }

    [Fact(DisplayName = "columns are ordered correctly when text direction is rtl")]
    public void ColumnsAreOrderedCorrectlyWhenTextDirectionIsRtl()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Directionality(
            textDirection: TextDirection.Rtl,
            child: new CupertinoTimerPicker(
                onTimerDurationChanged: _ => { },
                initialTimerDuration: new TimeSpan(hours: 12, minutes: 30, seconds: 59)))));

        Offset lastOffset = tester.GetTopLeft(Find.Text("12"));

        Assert.False(tester.GetTopLeft(Find.Text("hours")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("hours"));

        Assert.False(tester.GetTopLeft(Find.Text("30")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("30"));

        Assert.False(tester.GetTopLeft(Find.Text("min.")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("min."));

        Assert.False(tester.GetTopLeft(Find.Text("59")).Dx > lastOffset.Dx);
        lastOffset = tester.GetTopLeft(Find.Text("59"));

        Assert.False(tester.GetTopLeft(Find.Text("sec.")).Dx > lastOffset.Dx);
    }

    [Fact(DisplayName = "onScrollEnd behavior reports changes correctly")]
    public void OnScrollEndBehaviorReportsChangesCorrectly()
    {
        using FrameworkDartTester tester = CreateTester();
        List<TimeSpan> selectedDurations = [];
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoTimerPicker(
                initialTimerDuration: new TimeSpan(hours: 1, minutes: 30, seconds: 15),
                changeReportingBehavior: ChangeReportingBehavior.OnScrollEnd,
                onTimerDurationChanged: duration => selectedDurations.Add(duration))))));
        Offset initialOffset = tester.GetTopLeft(Find.Text("30"));

        TestGesture scrollGesture = tester.StartGesture(initialOffset, PointerDeviceKind.Touch);
        // Should not report changes until the gesture ends.
        scrollGesture.MoveBy(new Offset(0.0, 32.0));
        Assert.Empty(selectedDurations);

        scrollGesture.MoveBy(new Offset(0.0, 32.0));
        Assert.Empty(selectedDurations);

        scrollGesture.Up();
        tester.PumpAndSettle();

        // Only reports the last change.
        Assert.Equal(1, selectedDurations.Count);
        Assert.Equal(new TimeSpan(hours: 1, minutes: 28, seconds: 15), selectedDurations.First());
    }

    [DebugOnlyFact(DisplayName = "showDayOfWeek is only supported in date mode")]
    public void ShowDayOfWeekIsOnlySupportedInDateMode()
    {
        using FrameworkDartTester tester = CreateTester();
        _ = new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Date,
            onDateTimeChanged: _ => { },
            showDayOfWeek: true);

        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Time,
            onDateTimeChanged: _ => { },
            showDayOfWeek: true));
        Assert.Contains("showDayOfWeek is only supported in date mode", error1.Message ?? "Unknown error");

        AssertionError error2 = Assert.ThrowsAny<AssertionError>(() => new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.MonthYear,
            onDateTimeChanged: _ => { },
            showDayOfWeek: true));
        Assert.Contains("showDayOfWeek is only supported in date mode", error2.Message ?? "Unknown error");

        AssertionError error3 = Assert.ThrowsAny<AssertionError>(() => new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            showDayOfWeek: true));
        Assert.Contains("showDayOfWeek is only supported in date mode", error3.Message ?? "Unknown error");
    }

    [Fact(DisplayName = "initial date is set to default value")]
    public void InitialDateIsSetToDefaultValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var picker = new CupertinoDatePicker(onDateTimeChanged: _ => { });
    }

    [Fact(DisplayName = "background color default value")]
    public void BackgroundColorDefaultValue2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoDatePicker(onDateTimeChanged: _ => { })));

        IEnumerable<CupertinoPicker> pickers = tester.AllWidgets.OfType<CupertinoPicker>();
        Assert.DoesNotContain(pickers, picker => picker.BackgroundColor is not null);
    }

    [Fact(DisplayName = "background color can be null")]
    public void BackgroundColorCanBeNull2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoDatePicker(onDateTimeChanged: _ => { })));

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "specified background color is applied")]
    public void SpecifiedBackgroundColorIsApplied2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            backgroundColor: CupertinoColors.Black)));

        IEnumerable<CupertinoPicker> pickers = tester.AllWidgets.OfType<CupertinoPicker>();
        Assert.DoesNotContain(pickers, picker => !Equals(picker.BackgroundColor, CupertinoColors.Black));
    }

    [Fact(DisplayName = "specified item extent value is applied")]
    public void SpecifiedItemExtentValueIsApplied2()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new CupertinoDatePicker(
            itemExtent: 55,
            onDateTimeChanged: _ => { })));

        IEnumerable<CupertinoPicker> pickers = tester.AllWidgets.OfType<CupertinoPicker>();
        Assert.DoesNotContain(pickers, picker => picker.ItemExtent != 55);
    }

    [DebugOnlyFact(DisplayName = "initial date honors minimumDate & maximumDate")]
    public void InitialDateHonorsMinimumDateMaximumDate()
    {
        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoDatePicker(
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 10, 10),
                minimumDate: new DateTime(2018, 10, 11));
        });

        Assert.Throws<AssertionError>(() =>
        {
            new CupertinoDatePicker(
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 10, 10),
                maximumDate: new DateTime(2018, 10, 9));
        });
    }

    [Fact(DisplayName = "datetime picker has expected string")]
    public void DatetimePickerHasExpectedString()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 9, 15, 3, 14, 0))))));

        Finds.OneWidget(Find.Text("Sat Sep 15"));
        Finds.OneWidget(Find.Text("3"));
        Finds.OneWidget(Find.Text("14"));
        Finds.OneWidget(Find.Text("AM"));
    }

    [Fact(DisplayName = "monthYear picker has expected string")]
    public void MonthYearPickerHasExpectedString()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.MonthYear,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 9, 1))))));

        Finds.OneWidget(Find.Text("September"));
        Finds.OneWidget(Find.Text("2018"));
    }

    [Fact(DisplayName = "width of picker in date and time mode is consistent")]
    public void WidthOfPickerInDateAndTimeModeIsConsistent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoDatePicker(
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 1, 1, 10, 30, 0)))));

        // Distance between the first column and the last column.
        double distance = tester.GetCenter(Find.Text("Mon Jan 1 ")).Dx - tester.GetCenter(Find.Text("AM")).Dx;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new SizedBox(
            height: 400.0,
            width: 800.0,
            child: new CupertinoDatePicker(
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 1, 1, 10, 30, 0))))));

        // Distance between the first and the last column should be the same.
        Assert.Equal(distance, tester.GetCenter(Find.Text("Mon Jan 1 ")).Dx - tester.GetCenter(Find.Text("AM")).Dx);
    }

    [Fact(DisplayName = "width of picker in monthYear mode is consistent")]
    public void WidthOfPickerInMonthYearModeIsConsistent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.MonthYear,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 1, 1))))));

        // Distance between the first column and the last column.
        double distance = tester.GetCenter(Find.Text("January")).Dx - tester.GetCenter(Find.Text("2018")).Dx;

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new SizedBox(
            height: 400.0,
            width: 800.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.MonthYear,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 1, 1))))));

        // Distance between the first and the last column should be the same.
        Assert.Equal(distance, tester.GetCenter(Find.Text("January")).Dx - tester.GetCenter(Find.Text("2018")).Dx);
    }

    [Fact(DisplayName = "non-selectable dates are greyed out, when minimum date is unconstrained")]
    public void NonSelectableDatesAreGreyedOutWhenMinimumDateIsUnconstrained()
    {
        using FrameworkDartTester tester = CreateTester();
        var maximum = new DateTime(2018, 6, 15);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Date,
                maximumDate: maximum,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 6, 15))))));

        // unconstrained bounds are not affected.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("14")).Style!.Color);

        // the selected day is not affected.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("15")).Style!.Color);

        // out of bounds and should be greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("16")).Style!.Color);
    }

    [Fact(DisplayName = "non-selectable dates are greyed out, when maximum date is unconstrained")]
    public void NonSelectableDatesAreGreyedOutWhenMaximumDateIsUnconstrained()
    {
        using FrameworkDartTester tester = CreateTester();
        var minimum = new DateTime(2018, 6, 15);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Date,
                minimumDate: minimum,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 6, 15))))));

        // out of bounds and should be greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("14")).Style!.Color);

        // the selected day is not affected.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("15")).Style!.Color);

        // unconstrained bounds are not affected.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("16")).Style!.Color);
    }

    [Fact(DisplayName =
        "date picker automatically scrolls away from invalid date, and onDateTimeChanged doesn't report these dates")]
    public void DatePickerAutomaticallyScrollsAwayFromInvalidDateAndOnDateTimeChangedDoesnTReportTheseDate()
    {
        using FrameworkDartTester tester = CreateTester();
        DateTime date = default;
        // 2016 is a leap year.
        var minimum = new DateTime(2016, 2, 29);
        var maximum = new DateTime(2018, 12, 31);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Date,
                minimumDate: minimum,
                maximumDate: maximum,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                    // Callback doesn't transiently go into invalid dates.
                    Assert.True(newDate == minimum || newDate > minimum);
                    Assert.True(newDate == maximum || newDate < maximum);
                },
                initialDateTime: new DateTime(2017, 2, 28))))));

        // 2017 has 28 days in Feb so 29 is greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("29")).Style!.Color);

        tester.Drag(Find.Text("2017"), new Offset(0.0, 32.0), touchSlopY: 0.0); // see top of file
        tester.Pump();
        tester.PumpAndSettle(); // Now the autoscrolling should happen.

        Assert.Equal(new DateTime(2016, 2, 29), date);

        // 2016 has 29 days in Feb so 29 is not greyed out.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("29")).Style!.Color);

        tester.Drag(Find.Text("2016"), new Offset(0.0, -32.0), touchSlopY: 0.0); // see top of file
        tester.Pump(); // Once to trigger the post frame animate call.
        tester.PumpAndSettle();

        Assert.Equal(new DateTime(2017, 2, 28), date);

        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("29")).Style!.Color);
    }

    [Fact(DisplayName =
        "dateTime picker automatically scrolls away from invalid date, and onDateTimeChanged doesn't report "
        + "these dates")]
    public void DateTimePickerAutomaticallyScrollsAwayFromInvalidDateAndOnDateTimeChangedDoesnTReportThese()
    {
        using FrameworkDartTester tester = CreateTester();
        DateTime date = default;
        var minimum = new DateTime(2019, 11, 11, 3, 30, 0);
        var maximum = new DateTime(2019, 11, 11, 14, 59, 59);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                minimumDate: minimum,
                maximumDate: maximum,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                    // Callback doesn't transiently go into invalid dates.
                    Assert.False(minimum > newDate);
                    Assert.False(maximum < newDate);
                },
                initialDateTime: new DateTime(2019, 11, 11, 4, 0, 0))))));

        // 3:00 is valid but 2:00 should be invalid.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("3")).Style!.Color);

        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("2")).Style!.Color);

        // 'PM' is greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("PM")).Style!.Color);

        tester.Drag(Find.Text("AM"), new Offset(0.0, -32.0), touchSlopY: 0.0); // see top of file
        tester.Pump();
        tester.PumpAndSettle(); // Now the autoscrolling should happen.

        Assert.Equal(new DateTime(2019, 11, 11, 14, 59, 0), date);

        // 3'o clock and 'AM' are now greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("AM")).Style!.Color);
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("3")).Style!.Color);

        tester.Drag(Find.Text("PM"), new Offset(0.0, 32.0), touchSlopY: 0.0); // see top of file
        tester.Pump(); // Once to trigger the post frame animate call.
        tester.PumpAndSettle();

        // Returns to min date.
        Assert.Equal(new DateTime(2019, 11, 11, 3, 30, 0), date);
    }

    [Fact(DisplayName =
        "time picker automatically scrolls away from invalid date, and onDateTimeChanged doesn't report these dates")]
    public void TimePickerAutomaticallyScrollsAwayFromInvalidDateAndOnDateTimeChangedDoesnTReportTheseDate()
    {
        using FrameworkDartTester tester = CreateTester();
        DateTime date = default;
        var minimum = new DateTime(2019, 11, 11, 3, 30, 0);
        var maximum = new DateTime(2019, 11, 11, 14, 59, 59);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Time,
                minimumDate: minimum,
                maximumDate: maximum,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                    // Callback doesn't transiently go into invalid dates.
                    Assert.False(minimum > newDate);
                    Assert.False(maximum < newDate);
                },
                initialDateTime: new DateTime(2019, 11, 11, 4, 0, 0))))));

        // 3:00 is valid but 2:00 should be invalid.
        AssertNotSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("3")).Style!.Color);

        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("2")).Style!.Color);

        // 'PM' is greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("PM")).Style!.Color);

        tester.Drag(Find.Text("AM"), new Offset(0.0, -32.0), touchSlopY: 0.0); // see top of file
        tester.Pump();
        tester.PumpAndSettle(); // Now the autoscrolling should happen.

        Assert.Equal(new DateTime(2019, 11, 11, 14, 59, 0), date);

        // 3'o clock and 'AM' are now greyed out.
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("AM")).Style!.Color);
        AssertSameColor(CupertinoColors.InactiveGray.Color, tester.Widget<Text>(Find.Text("3")).Style!.Color);

        tester.Drag(Find.Text("PM"), new Offset(0.0, 32.0), touchSlopY: 0.0); // see top of file
        tester.Pump(); // Once to trigger the post frame animate call.
        tester.PumpAndSettle();

        // Returns to min date.
        Assert.Equal(new DateTime(2019, 11, 11, 3, 30, 0), date);
    }

    [Fact(DisplayName =
        "monthYear picker automatically scrolls away from invalid date, and onDateTimeChanged doesn't report "
        + "these dates")]
    public void MonthYearPickerAutomaticallyScrollsAwayFromInvalidDateAndOnDateTimeChangedDoesnTReportThes()
    {
        using FrameworkDartTester tester = CreateTester();
        DateTime date = default;
        var minimum = new DateTime(2016, 2, 1);
        var maximum = new DateTime(2018, 12, 1);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.MonthYear,
                minimumDate: minimum,
                maximumDate: maximum,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                    // Callback doesn't transiently go into invalid dates.
                    Assert.True(newDate == minimum || newDate > minimum);
                    Assert.True(newDate == maximum || newDate < maximum);
                },
                initialDateTime: new DateTime(2017, 2, 1))))));

        tester.Drag(Find.Text("2017"), new Offset(0.0, 100.0), touchSlopY: 0.0); // see top of file
        tester.Pump();
        tester.PumpAndSettle(); // Now the autoscrolling should happen.

        Assert.Equal(new DateTime(2016, 2, 1), date);

        tester.Drag(Find.Text("2016"), new Offset(0.0, -100.0), touchSlopY: 0.0); // see top of file
        tester.Pump(); // Once to trigger the post frame animate call.
        tester.PumpAndSettle();

        Assert.Equal(new DateTime(2018, 12, 1), date);

        tester.Drag(Find.Text("2016"), new Offset(0.0, 32.0), touchSlopY: 0.0); // see top of file
        tester.Pump(); // Once to trigger the post frame animate call.
        tester.PumpAndSettle();

        Assert.Equal(new DateTime(2017, 12, 1), date);
    }

    [Fact(DisplayName = "date picker should only take into account the date part of minimumDate and maximumDate")]
    public void DatePickerShouldOnlyTakeIntoAccountTheDatePartOfMinimumDateAndMaximumDate()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/49606.
        DateTime date = default;
        var minDate = new DateTime(2020, 1, 1, 12, 0, 0);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Date,
                minimumDate: minDate,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                },
                initialDateTime: new DateTime(2020, 1, 12))))));

        // Scroll to 2019.
        tester.Drag(Find.Text("2020"), new Offset(0.0, 32.0), touchSlopY: 0.0); // see top of file
        tester.Pump();
        tester.PumpAndSettle();
        Assert.Equal(minDate.Year, date.Year);
        Assert.Equal(minDate.Month, date.Month);
        Assert.Equal(minDate.Day, date.Day);
    }

    [Fact(DisplayName = "date picker does not display previous day of minimumDate if it is set at midnight")]
    public void DatePickerDoesNotDisplayPreviousDayOfMinimumDateIfItIsSetAtMidnight()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/72932
        var minDate = new DateTime(2019, 12, 31);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                minimumDate: minDate,
                onDateTimeChanged: _ => { },
                initialDateTime: minDate.Add(TimeSpan.FromDays(1)))))));

        Finds.Nothing(Find.Text("Mon Dec 30"));
    }

    [Fact(DisplayName = "noon in 24 hour time")]
    public void NoonIn24HourTime()
    {
        using FrameworkDartTester tester = CreateTester();
        DateTime date = default;
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                use24hFormat: true,
                mode: CupertinoDatePickerMode.Time,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                },
                initialDateTime: new DateTime(2019, 1, 1, 12, 25, 0))))));

        // 12:25 -> 12:26
        tester.Drag(Find.Text("25"), KRowOffset); // see top of file
        tester.Pump();
        tester.Pump(Ms(500));

        Assert.Equal(new DateTime(2019, 1, 1, 12, 26, 0), date);
    }

    [DebugOnlyFact(DisplayName = "date picker given too narrow space horizontally shows message")]
    public void DatePickerGivenTooNarrowSpaceHorizontallyShowsMessage()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new SizedBox(
            width: 100,
            child: new CupertinoDatePicker(
                initialDateTime: new DateTime(2019, 1, 1, 4, 0, 0),
                onDateTimeChanged: _ => { })))));

        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        Assert.Contains("Insufficient horizontal space to render the CupertinoDatePicker", exception!.ToString());
    }

    [Fact(DisplayName = "DatePicker displays the date in correct order")]
    public void DatePickerDisplaysTheDateInCorrectOrder()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                dateOrder: DatePickerDateOrder.Ydm,
                mode: CupertinoDatePickerMode.Date,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2018, 1, 14, 10, 30, 0))))));

        Assert.True(tester.GetTopLeft(Find.Text("2018")).Dx < tester.GetTopLeft(Find.Text("14")).Dx);

        Assert.True(tester.GetTopLeft(Find.Text("14")).Dx < tester.GetTopLeft(Find.Text("January")).Dx);
    }

    [Fact(DisplayName = "onScrollEnd behavior reports changes correctly")]
    public void OnScrollEndBehaviorReportsChangesCorrectly2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DateTime> selectedDateTime = [];
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Date,
                changeReportingBehavior: ChangeReportingBehavior.OnScrollEnd,
                onDateTimeChanged: dateTime => selectedDateTime.Add(dateTime),
                initialDateTime: new DateTime(2025, 1, 1))))));
        Offset initialOffset = tester.GetTopLeft(Find.Text("2025"));

        TestGesture scrollGesture = tester.StartGesture(initialOffset, PointerDeviceKind.Touch);
        // Should not report changes until the gesture ends.
        scrollGesture.MoveBy(new Offset(0.0, -32.0));
        Assert.Empty(selectedDateTime);

        scrollGesture.MoveBy(new Offset(0.0, -32.0));
        Assert.Empty(selectedDateTime);

        scrollGesture.Up();
        tester.PumpAndSettle();

        // Only reports the last change.
        Assert.Equal(1, selectedDateTime.Count);
        Assert.Equal(new DateTime(2027, 1, 1), selectedDateTime.First());
    }

    [Fact(DisplayName = "scrollController can be removed or added")]
    public void ScrollControllerCanBeRemovedOrAdded()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        int lastSelectedItem = default;
        void OnSelectedItemChanged(int index)
        {
            lastSelectedItem = index;
        }

        var scrollController1 = new FixedExtentScrollController();
        AddTearDown(() => scrollController1.Dispose());
        tester.PumpWidget(BuildPicker(controller: scrollController1, onSelectedItemChanged: OnSelectedItemChanged));

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(1, SemanticsActions.Increase);
        tester.PumpAndSettle();
        Assert.Equal(1, lastSelectedItem);

        tester.PumpWidget(BuildPicker(onSelectedItemChanged: OnSelectedItemChanged));

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(1, SemanticsActions.Increase);
        tester.PumpAndSettle();
        Assert.Equal(2, lastSelectedItem);

        var scrollController2 = new FixedExtentScrollController();
        AddTearDown(() => scrollController2.Dispose());
        tester.PumpWidget(BuildPicker(controller: scrollController2, onSelectedItemChanged: OnSelectedItemChanged));

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(1, SemanticsActions.Increase);
        tester.PumpAndSettle();
        Assert.Equal(3, lastSelectedItem);

        handle.Dispose();
    }

    [Fact(DisplayName = "CupertinoDataPicker does not provide invalid MediaQuery")]
    public void CupertinoDataPickerDoesNotProvideInvalidMediaQuery()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/47989.
        Brightness brightness = Brightness.Light;
        StateSetter setState = null!;

        tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(textTheme: new CupertinoTextThemeData(
                dateTimePickerTextStyle: new TextStyle(Color: CupertinoDynamicColor.WithBrightness(
                color: new Color(0xFFFFFFFF),
                darkColor: new Color(0xFF000000))))),
            home: new StatefulBuilder(builder: (context, stateSetter) =>
            {
                setState = stateSetter;
                return new MediaQuery(
                    data: MediaQuery.Of(context).CopyWith(platformBrightness: brightness),
                    child: new CupertinoDatePicker(
                        initialDateTime: new DateTime(2019, 1, 1),
                        mode: CupertinoDatePickerMode.Date,
                        onDateTimeChanged: _ => { }));
            })));

        AssertSameColor(new Color(0xFFFFFFFF), tester.Widget<Text>(Find.Text("2019")).Style!.Color);

        setState(() =>
        {
            brightness = Brightness.Dark;
        });
        tester.Pump();

        AssertSameColor(new Color(0xFF000000), tester.Widget<Text>(Find.Text("2019")).Style!.Color);
    }

    [Fact(DisplayName = "picker exports semantics")]
    public void PickerExportsSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsNode.DebugResetSemanticsIdCounter();
        int? lastSelectedItem = null;
        tester.PumpWidget(BuildPicker(onSelectedItemChanged: index =>
        {
            lastSelectedItem = index;
        }));

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<CupertinoPicker>()),
            MatchesSemantics(children: [
                MatchesSemantics(
                    hasIncreaseAction: true,
                    increasedValue: "1",
                    value: "0",
                    textDirection: TextDirection.Ltr)
            ]));

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(1, SemanticsActions.Increase);
        tester.PumpAndSettle();

        ExpectSemantics(
            tester.GetSemantics(Find.ByType<CupertinoPicker>()),
            MatchesSemantics(children: [
                MatchesSemantics(
                    hasIncreaseAction: true,
                    hasDecreaseAction: true,
                    increasedValue: "2",
                    decreasedValue: "0",
                    value: "1",
                    textDirection: TextDirection.Ltr)
            ]));
        Assert.Equal(1, lastSelectedItem);
        handle.Dispose();
    }

    // Regression test for https://github.com/flutter/flutter/issues/98567
    [Fact(DisplayName = "picker semantics action test")]
    public void PickerSemanticsActionTest()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        SemanticsNode.DebugResetSemanticsIdCounter();
        var initialDate = new DateTime(2018, 6, 8);
        DateTime? date = null;
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                onDateTimeChanged: newDate => date = newDate,
                initialDateTime: initialDate,
                maximumDate: initialDate.Add(TimeSpan.FromDays(2)),
                minimumDate: initialDate.Subtract(TimeSpan.FromDays(2)))))));

        tester.Binding.PipelineOwner.SemanticsOwner!.PerformAction(4, SemanticsActions.Decrease);
        tester.PumpAndSettle();

        Assert.Equal(new DateTime(2018, 6, 7), date);

        handle.Dispose();
    }

    [Fact(DisplayName = "TimerPicker minDate - maxDate with minuteInterval")]
    public void TimerPickerMinDateMaxDateWithMinuteInterval()
    {
        using FrameworkDartTester tester = CreateTester();
        DateTime date = default;
        var minimum = new DateTime(2022, 6, 14, 3, 31, 0);
        var initial = new DateTime(2022, 6, 14, 3, 40, 0);
        var maximum = new DateTime(2022, 6, 14, 3, 49, 0);
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                initialDateTime: initial,
                minimumDate: minimum,
                maximumDate: maximum,
                minuteInterval: 5,
                use24hFormat: true,
                onDateTimeChanged: newDate =>
                {
                    date = newDate;
                })))));

        // Drag picker minutes to min date
        tester.Drag(Find.Text("40"), new Offset(0.0, 32.0), touchSlopY: 0.0);
        tester.PumpAndSettle();

        // Returns to min date.
        Assert.Equal(new DateTime(2022, 6, 14, 3, 35, 0), date);

        // Drag picker minutes to max date
        tester.Drag(Find.Text("50"), new Offset(0.0, -64.0), touchSlopY: 0.0);
        tester.PumpAndSettle();

        // Returns to max date.
        Assert.Equal(new DateTime(2022, 6, 14, 3, 45, 0), date);
    }

    [Fact(DisplayName = "CupertinoDatePicker selectionOverlayBuilder with monthYear mode")]
    public void CupertinoDatePickerSelectionOverlayBuilderWithMonthYearMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoDatePickerMode.monthYear
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.MonthYear,
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 2);
    }

    [Fact(DisplayName = "CupertinoDatePicker selectionOverlayBuilder with date mode")]
    public void CupertinoDatePickerSelectionOverlayBuilderWithDateMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoDatePickerMode.date
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Date,
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 3);
    }

    [Fact(DisplayName = "CupertinoDatePicker selectionOverlayBuilder with time mode")]
    public void CupertinoDatePickerSelectionOverlayBuilderWithTimeMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoDatePickerMode.time
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Time,
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 3);
    }

    [Fact(DisplayName = "CupertinoDatePicker selectionOverlayBuilder with dateAndTime mode")]
    public void CupertinoDatePickerSelectionOverlayBuilderWithDateAndTimeMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoDatePickerMode.dateAndTime
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 4);
    }

    [Fact(DisplayName = "CupertinoTimerPicker selectionOverlayBuilder with hms mode")]
    public void CupertinoTimerPickerSelectionOverlayBuilderWithHmsMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoTimerPickerMode.hms
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            initialTimerDuration: new TimeSpan(hours: 1, minutes: 1, seconds: 1),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 3);
    }

    [Fact(DisplayName = "CupertinoTimerPicker selectionOverlayBuilder with ms mode")]
    public void CupertinoTimerPickerSelectionOverlayBuilderWithMsMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoTimerPickerMode.ms
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            mode: CupertinoTimerPickerMode.Ms,
            initialTimerDuration: new TimeSpan(hours: 1, minutes: 1, seconds: 1),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 2);
    }

    [Fact(DisplayName = "CupertinoTimerPicker selectionOverlayBuilder with hm mode")]
    public void CupertinoTimerPickerSelectionOverlayBuilderWithHmMode()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget selectionOverlay = new Container(color: new Color(0x12345678));

        // For mode = CupertinoTimerPickerMode.hm
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            mode: CupertinoTimerPickerMode.Hm,
            initialTimerDuration: new TimeSpan(hours: 1, minutes: 1, seconds: 1),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return selectionOverlay;
            }))));

        // Find the selection overlay.
        Finds.NWidgets(Find.ByWidget(selectionOverlay), 2);
    }

    [Fact(DisplayName = "CupertinoDatePicker selectionOverlayBuilder returns null")]
    public void CupertinoDatePickerSelectionOverlayBuilderReturnsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return null;
            }))));

        foreach (Element picker in Find.ByType<CupertinoPicker>().Evaluate())
        {
            PaintAssert.DoesNotPaint(picker.RenderObject!, PaintPattern.Paints.RRect());
        }
    }

    [Fact(DisplayName = "CupertinoTimerPicker selectionOverlayBuilder returns null")]
    public void CupertinoTimerPickerSelectionOverlayBuilderReturnsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            mode: CupertinoTimerPickerMode.Hm,
            initialTimerDuration: new TimeSpan(hours: 1, minutes: 1, seconds: 1),
            selectionOverlayBuilder: (BuildContext context, int selectedIndex, int columnCount) =>
            {
                return null;
            }))));

        foreach (Element picker in Find.ByType<CupertinoPicker>().Evaluate())
        {
            PaintAssert.DoesNotPaint(picker.RenderObject!, PaintPattern.Paints.RRect());
        }
    }

    [Fact(DisplayName = "CupertinoTimerPicker selectionOverlayBuilder is explicitly passed null")]
    public void CupertinoTimerPickerSelectionOverlayBuilderIsExplicitlyPassedNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoTimerPicker(
            onTimerDurationChanged: _ => { },
            mode: CupertinoTimerPickerMode.Hm,
            initialTimerDuration: new TimeSpan(hours: 1, minutes: 1, seconds: 1)))));

        Finds.NWidgets(Find.ByType<CupertinoPickerDefaultSelectionOverlay>(), 2);
    }

    [Fact(DisplayName = "CupertinoDatePicker selectionOverlayBuilder is explicitly passed null")]
    public void CupertinoDatePickerSelectionOverlayBuilderIsExplicitlyPassedNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15)))));

        Finds.NWidgets(Find.ByType<CupertinoPickerDefaultSelectionOverlay>(), 4);
    }

    [Fact(DisplayName = "CupertinoDatePicker accommodates widest text using table codepoints")]
    public void CupertinoDatePickerAccommodatesWidestTextUsingTableCodepoints()
    {
        using FrameworkDartTester tester = CreateTester();
        // |---------|
        // |  0x2002 | // EN SPACE - 1/2 Advance
        // |  0x2005 | // FOUR-PER-EM SPACE - 1/4 Advance
        // |---------|
        List<string> testWords = [
            string.Concat(Enumerable.Repeat(" ", 10)),
            string.Concat(Enumerable.Repeat(" ", 20))
        ];

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            initialDateTime: new DateTime(2018, 9, 15)))));

        BuildContext context = tester.Element(Find.ByType<CupertinoDatePicker>());

        var textStyle = new TextStyle(
            FontSize: 21,
            LetterSpacing: 0.4,
            FontWeight: FontWeight.Normal,
            Color: CupertinoColors.Label);

        List<double> widths = testWords.Select<string, double>(word => GetColumnWidth(
            word,
            textStyle,
            context)).ToList();

        double largestWidth = widths.Aggregate(Math.Max);

        double testWidth = CupertinoDatePicker.GetColumnWidth(
            texts: testWords,
            context: context,
            textStyle: textStyle);

        Assert.Equal(largestWidth, testWidth);
        Assert.Equal(1, widths.IndexOf(largestWidth));
    }

    [DebugOnlyFact(DisplayName = "showTimeSeparator is only supported in time or dateAndTime mode")]
    public void ShowTimeSeparatorIsOnlySupportedInTimeOrDateAndTimeMode()
    {
        _ = new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Time,
            onDateTimeChanged: _ => { },
            showTimeSeparator: true);

        _ = new CupertinoDatePicker(onDateTimeChanged: _ => { }, showTimeSeparator: true);

        AssertionError error4 = Assert.ThrowsAny<AssertionError>(() => new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Date,
            onDateTimeChanged: _ => { },
            showTimeSeparator: true));
        Assert.Contains(
            "showTimeSeparator is only supported in time or dateAndTime modes",
            error4.Message ?? "Unknown error");

        AssertionError error5 = Assert.ThrowsAny<AssertionError>(() => new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.MonthYear,
            onDateTimeChanged: _ => { },
            showTimeSeparator: true));
        Assert.Contains(
            "showTimeSeparator is only supported in time or dateAndTime modes",
            error5.Message ?? "Unknown error");
    }

    [Fact(DisplayName = "Time separator widget should be rendered when flag is set to true")]
    public void TimeSeparatorWidgetShouldBeRenderedWhenFlagIsSetToTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Time,
            onDateTimeChanged: _ => { },
            showTimeSeparator: true))));

        Finds.OneWidget(Find.Text(":"));
    }

    [Fact(DisplayName = "Time separator widget should not be rendered when flag is set to false")]
    public void TimeSeparatorWidgetShouldNotBeRenderedWhenFlagIsSetToFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            mode: CupertinoDatePickerMode.Time,
            onDateTimeChanged: _ => { }))));

        Finds.Nothing(Find.Text(":"));
    }

    [DebugOnlyFact(DisplayName = "CupertinoDatePicker selectableDayPredicate parameter validation")]
    public void CupertinoDatePickerSelectableDayPredicateParameterValidation()
    {
        _ = new CupertinoDatePicker(onDateTimeChanged: _ => { });

        _ = new CupertinoDatePicker(
            initialDateTime: new DateTime(2025, 1, 1),
            onDateTimeChanged: _ => { },
            selectableDayPredicate: date =>
            {
                return date.Year == 2025;
            });

        _ = new CupertinoDatePicker(
            onDateTimeChanged: _ => { },
            selectableDayPredicate: date =>
            {
                return date.Year == 2025;
            });

        AssertionError error6 = Assert.ThrowsAny<AssertionError>(() => new CupertinoDatePicker(
            initialDateTime: new DateTime(2025, 7, 4),
            onDateTimeChanged: _ => { },
            selectableDayPredicate: date =>
            {
                return date.Month == 6;
            }));
        Assert.Contains("must satisfy provided selectableDayPredicate.", error6.Message ?? "Unknown error");
    }

    [Fact(DisplayName = "DatePicker with workdays predicate test case")]
    public void DatePickerWithWorkdaysPredicateTestCase()
    {
        using FrameworkDartTester tester = CreateTester();
        // Set initial date time to a work day.
        var initialDateTime = new DateTime(2025, 6, 13);
        var selectedDate = initialDateTime;
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            initialDateTime: initialDateTime,
            selectableDayPredicate: date =>
            {
                return date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
            },
            onDateTimeChanged: dateTime =>
            {
                selectedDate = dateTime;
            }))));

        // Scrolling to Saturday should trigger automatic scroll to the next workday (Monday).
        tester.Drag(Find.Text("Sat Jun 14"), new Offset(0.0, -100.0));
        Assert.Equal(new DateTime(2025, 6, 16), selectedDate);
    }

    [Fact(DisplayName = "DatePicker with weekend predicate test case")]
    public void DatePickerWithWeekendPredicateTestCase()
    {
        using FrameworkDartTester tester = CreateTester();
        // Set initial date time to a weekend day.
        var initialDateTime = new DateTime(2025, 6, 14);
        var selectedDate = initialDateTime;
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            initialDateTime: initialDateTime,
            selectableDayPredicate: date =>
            {
                return date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            },
            onDateTimeChanged: dateTime =>
            {
                selectedDate = dateTime;
            }))));

        // Pressing on the friday day item should trigger automatic scroll back to
        // saturday.
        tester.StartGesture(tester.GetCenter(Find.Text("Fri Jun 13")), PointerDeviceKind.Touch);
        tester.Pump();

        Assert.Equal(new DateTime(2025, 6, 14), selectedDate);
    }

    [Fact(DisplayName = "DatePicker with custom predicate test case")]
    public void DatePickerWithCustomPredicateTestCase()
    {
        using FrameworkDartTester tester = CreateTester();
        // Set initial date time to a work day.
        var initialDateTime = new DateTime(2025, 6, 16);
        var selectedDate = initialDateTime;
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoDatePicker(
            initialDateTime: initialDateTime,
            selectableDayPredicate: date =>
            {
                return date.Day >= 16;
            },
            onDateTimeChanged: dateTime =>
            {
                selectedDate = dateTime;
            }))));

        tester.Drag(Find.Text("Sun Jun 15"), new Offset(0.0, 64.0));
        tester.Pump();

        Assert.Equal(initialDateTime, selectedDate);
    }

    // Regression test for https://github.com/flutter/flutter/issues/161773
    [Fact(DisplayName = "CupertinoDatePicker date value baseline alignment")]
    public void CupertinoDatePickerDateValueBaselineAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: SizedBox.Square(
            dimension: 400.0,
            child: new CupertinoDatePicker(
                mode: CupertinoDatePickerMode.Date,
                onDateTimeChanged: _ => { },
                initialDateTime: new DateTime(2025, 2, 14))))));

        Offset lastOffset = tester.GetTopLeft(Find.Text("November"));
        Assert.Equal(lastOffset.Dy, tester.GetTopLeft(Find.Text("11")).Dy);

        lastOffset = tester.GetTopLeft(Find.Text("11"));
        Assert.Equal(lastOffset.Dy, tester.GetTopLeft(Find.Text("2022")).Dy);
    }

    private static readonly Offset KRowOffset = new(0.0, -50.0);

    private static Widget BuildPicker(
        Action<int> onSelectedItemChanged,
        FixedExtentScrollController? controller = null)
    {
        return new Directionality(
            textDirection: TextDirection.Ltr,
            child: new CupertinoPicker(
                scrollController: controller,
                itemExtent: 100.0,
                onSelectedItemChanged: onSelectedItemChanged,
                children: Enumerable.Range(0, 100)
                    .Select<int, Widget>(index =>
                    {
                        return new Center(child: new SizedBox(
                            width: 400.0,
                            height: 100.0,
                            child: new Text(index.ToString())));
                    })
                    .ToList()));
    }

    private static double GetColumnWidth(string text, TextStyle textStyle, BuildContext context)
    {
        return TextPainter.ComputeMaxIntrinsicWidth(
            text: new TextSpan(text: text, style: textStyle),
            textDirection: Directionality.Of(context));
    }
}
