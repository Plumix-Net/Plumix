// Dart parity source: cupertino_ui/lib/src/date_picker.dart; ports cupertino-ui-src/test/date_picker_test.dart
// (goldens skipped, the bare-CupertinoPicker semantics cases live in CupertinoPickerTests, repeated layouts condensed).

using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoDatePickerDartParityTests : IDisposable
{
    // Scrolling by this offset will move the picker to the next item.
    private static readonly Offset KRowOffset = new(0.0, -50.0);

    private static readonly TimeSpan HalfASecond = TimeSpan.FromMilliseconds(500);

    private readonly FrameworkDartTester _tester;

    public CupertinoDatePickerDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester();
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private void PumpBoxed(Widget child, double width = 400.0, double height = 400.0) =>
        _tester.PumpWidget(new CupertinoApp(
            home: new Center(child: new SizedBox(width: width, height: height, child: child))));

    private void DragRow(string text, double dy)
    {
        _tester.Drag(Find.Text(text), new Offset(0.0, dy), touchSlopY: 0.0);
        _tester.Pump();
    }

    private void DragAndSettle(string text, double dy)
    {
        DragRow(text, dy);
        _tester.PumpAndSettle();
    }

    private void DragBy(string text, Offset offset)
    {
        _tester.Drag(Find.Text(text), offset);
        _tester.Pump();
        _tester.Pump(HalfASecond);
    }

    private void ExpectGrey(string text, bool grey) => Assert.Equal(
        grey,
        ColorMatchers.IsSameColorAs(
            _tester.Widget<Text>(Find.Text(text)).Style!.Color,
            CupertinoColors.InactiveGray.Color));

    private double Left(string text) => _tester.GetTopLeft(Find.Text(text)).Dx;

    private double Top(string text) => _tester.GetTopLeft(Find.Text(text)).Dy;

    private double CenterDistance(string first, string last) =>
        _tester.GetCenter(Find.Text(first)).Dx - _tester.GetCenter(Find.Text(last)).Dx;

    // --- Timer picker ---

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void TimerPicker_ColumnsFollowTheTextDirection(TextDirection direction)
    {
        _tester.PumpWidget(new CupertinoApp(
            home: new Directionality(
                direction,
                new CupertinoTimerPicker(_ => { }, initialTimerDuration: new TimeSpan(12, 30, 59)))));

        string[] texts = ["12", "hours", "30", "min.", "59", "sec."];
        double[] offsets = Array.ConvertAll(texts, Left);
        for (int i = 1; i < offsets.Length; i++)
        {
            Assert.Equal(direction == TextDirection.Ltr, offsets[i] > offsets[i - 1]);
        }
    }

    [Fact]
    public void TimerPicker_WidthIsConsistent()
    {
        Widget Build() => new CupertinoTimerPicker(_ => { }, initialTimerDuration: new TimeSpan(12, 30, 59));
        PumpBoxed(Build());
        double distance = CenterDistance("sec.", "12");
        PumpBoxed(Build(), width: 800.0);
        Assert.Equal(distance, CenterDistance("sec.", "12"), 9);
    }

    [Fact]
    public void TimerPicker_OnScrollEndReportsOnlyTheLastChange()
    {
        var selectedDurations = new List<TimeSpan>();
        PumpBoxed(new CupertinoTimerPicker(
            selectedDurations.Add,
            initialTimerDuration: new TimeSpan(1, 30, 15),
            changeReportingBehavior: ChangeReportingBehavior.OnScrollEnd));

        TestGesture gesture = _tester.StartGesture(
            _tester.GetTopLeft(Find.Text("30")),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, 32.0));
        Assert.Empty(selectedDurations);
        gesture.MoveBy(new Offset(0.0, 32.0));
        Assert.Empty(selectedDurations);
        gesture.Up();
        _tester.PumpAndSettle();

        Assert.Equal([new TimeSpan(1, 28, 15)], selectedDurations);
    }

    [Fact]
    public void TimerPicker_HonorsMinuteAndSecondInterval()
    {
        TimeSpan duration = default;
        PumpBoxed(new CupertinoTimerPicker(
            value => duration = value,
            minuteInterval: 10,
            secondInterval: 12,
            initialTimerDuration: new TimeSpan(10, 40, 48)));

        _tester.Drag(Find.Text("40"), KRowOffset);
        _tester.Pump();
        _tester.Drag(Find.Text("48"), -KRowOffset);
        _tester.Pump();

        Assert.Equal(new TimeSpan(10, 50, 36), duration);
    }

    [Fact]
    public void TimerPicker_OnlyChangesTheHourLabelAfterScrollingStops()
    {
        TimeSpan? duration = null;
        PumpBoxed(
            new CupertinoTimerPicker(
                value => duration = value,
                mode: CupertinoTimerPickerMode.Hm,
                initialTimerDuration: new TimeSpan(2, 30, 0)),
            width: 320.0,
            height: 216.0);

        Assert.Null(duration);
        Finds.Nothing(Find.Text("hour"));
        Finds.OneWidget(Find.Text("hours"));

        _tester.Drag(Find.Text("2"), -KRowOffset);
        // Duration should change but not the label.
        Assert.Equal(1, duration!.Value.Hours);
        Finds.Nothing(Find.Text("hour"));
        Finds.OneWidget(Find.Text("hours"));
        _tester.PumpAndSettle();

        Assert.Equal(1, duration!.Value.Hours);
        Finds.Nothing(Find.Text("hours"));
        Finds.OneWidget(Find.Text("hour"));
    }

    [Theory]
    [InlineData(CupertinoTimerPickerMode.Hm, 320.0)]
    [InlineData(CupertinoTimerPickerMode.Ms, 320.0)]
    [InlineData(CupertinoTimerPickerMode.Hms, 342.0)]
    public void TimerPicker_HasIntrinsicWidthAndHeight(CupertinoTimerPickerMode mode, double width)
    {
        _tester.PumpWidget(new CupertinoApp(
            home: new CupertinoTimerPicker(_ => { }, mode: mode, initialTimerDuration: new TimeSpan(5, 17, 19))));
        Assert.Equal(
            new Size(width, 216.0),
            _tester.GetSize(Find.Descendant(of: Find.ByType<CupertinoTimerPicker>(), matching: Find.ByType<Row>())));
    }

    [Fact]
    public void TimerPicker_NumbersAreReadOutWithTheirUnits()
    {
        PumpBoxed(new CupertinoTimerPicker(
            _ => { },
            mode: CupertinoTimerPickerMode.Hm,
            initialTimerDuration: new TimeSpan(1, 30, 0)));

        // Dart joins the number and its unit without a separator, and the items hide their own text.
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is Semantics { ExcludeSemantics: true, Properties.Label: "1hour" }));
        Finds.OneWidget(Find.ByWidgetPredicate(
            widget => widget is Semantics { ExcludeSemantics: true, Properties.Label: "30min." }));
    }

    [Fact]
    public void TimerPicker_DoesNotCrashAtZeroArea()
    {
        PumpBoxed(new CupertinoTimerPicker(_ => { }), width: 0.0, height: 0.0);
        Assert.Equal(Size.Zero, _tester.GetSize(Find.ByType<CupertinoTimerPicker>()));
    }

    [DebugOnlyTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void Pickers_AdaptToDarkMode(bool timer)
    {
        foreach (Brightness brightness in new[] { Brightness.Light, Brightness.Dark })
        {
            _tester.PumpWidget(new CupertinoApp(
                theme: new CupertinoThemeData(brightness: brightness),
                home: timer
                    ? new CupertinoTimerPicker(
                        _ => { },
                        mode: CupertinoTimerPickerMode.Hm,
                        initialTimerDuration: new TimeSpan(12, 30, 59))
                    : new CupertinoDatePicker(
                        _ => { },
                        mode: CupertinoDatePickerMode.Date,
                        initialDateTime: new DateTime(2018, 10, 10))));
            RenderParagraph paragraph = _tester.RenderObject<RenderParagraph>(
                Find.Text(timer ? "hours" : "October").First);
            Color expected = CupertinoColors.Label.ResolveFrom(_tester.Element(
                timer ? Find.ByType<CupertinoTimerPicker>() : Find.ByType<CupertinoDatePicker>()));
            ColorMatchers.AssertSameColorAs(expected, paragraph.Text.Style!.Color);
            Assert.DoesNotContain("UNRESOLVED", paragraph.Text.Style!.Color!.ToString());
        }
    }

    // --- Date picker ---

    [DebugOnlyFact]
    public void Constructor_BoundsAreCheckedByMode()
    {
        // Dart asserts minimumDate/maximumDate against the initial value in every mode but `time`, with the time part.
        DateTime initial = new(2018, 10, 10);
        Assert.Throws<AssertionError>(
            () => new CupertinoDatePicker(_ => { }, initialDateTime: initial, minimumDate: new DateTime(2018, 10, 11)));
        Assert.Throws<AssertionError>(
            () => new CupertinoDatePicker(_ => { }, initialDateTime: initial, maximumDate: new DateTime(2018, 10, 9)));
        Assert.Throws<AssertionError>(() => new CupertinoDatePicker(
            _ => { },
            mode: CupertinoDatePickerMode.Date,
            initialDateTime: initial,
            minimumDate: initial.AddHours(1.0)));
        _ = new CupertinoDatePicker(
            _ => { },
            mode: CupertinoDatePickerMode.Time,
            initialDateTime: initial,
            minimumDate: initial.AddHours(1.0));
    }

    [Fact]
    public void InitialDateHonorsMinuteInterval()
    {
        DateTime newDateTime = default;
        PumpBoxed(new CupertinoDatePicker(
            value => newDateTime = value,
            initialDateTime: new DateTime(2018, 10, 10, 10, 3, 0),
            minuteInterval: 3));

        _tester.Drag(Find.Text("03"), KRowOffset);
        _tester.Pump();
        Assert.Equal(6, newDateTime.Minute);
    }

    [Fact]
    public void ChangingInitialDateTimeAfterTheFirstBuildDoesNothing()
    {
        DateTime selected = default;
        PumpBoxed(new CupertinoDatePicker(
            value => selected = value,
            initialDateTime: new DateTime(2018, 1, 1, 10, 30, 0)));
        DragRow("10", 32.0);
        _tester.Pump(HalfASecond);
        Assert.Equal(new DateTime(2018, 1, 1, 9, 30, 0), selected);

        PumpBoxed(new CupertinoDatePicker(
            value => selected = value,
            initialDateTime: new DateTime(2016, 4, 5, 15, 0, 0)));
        DragRow("9", 32.0);
        _tester.Pump(HalfASecond);
        Assert.Equal(new DateTime(2018, 1, 1, 8, 30, 0), selected);
    }

    [Theory]
    [InlineData(CupertinoDatePickerMode.Date, new[] { "September", "9", "2018" })]
    [InlineData(CupertinoDatePickerMode.DateAndTime, new[] { "Sat Sep 15", "3", "14", "AM" })]
    [InlineData(CupertinoDatePickerMode.MonthYear, new[] { "September", "2018" })]
    public void HasTheExpectedStrings(CupertinoDatePickerMode mode, string[] texts)
    {
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            mode: mode,
            initialDateTime: new DateTime(2018, 9, 15, 3, 14, 0)));
        foreach (string text in texts)
        {
            Finds.OneWidget(Find.Text(text));
        }
    }

    [Fact]
    public void TodayIsNamed()
    {
        PumpBoxed(new CupertinoDatePicker(_ => { }, initialDateTime: DateTime.Now));
        Finds.OneWidget(Find.Text("Today"));
    }

    [Fact]
    public void HasTheExpectedDayOfWeek()
    {
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            mode: CupertinoDatePickerMode.Date,
            initialDateTime: new DateTime(2018, 9, 15),
            showDayOfWeek: true));
        Finds.OneWidget(Find.Text("September"));
        Finds.OneWidget(Find.Text(" Sat 15 "));
        Finds.OneWidget(Find.Text(" Sun 16 "));
        Finds.OneWidget(Find.Text("2018"));
    }

    [Theory]
    [InlineData(CupertinoDatePickerMode.DateAndTime, "Mon Jan 1 ", "AM")]
    [InlineData(CupertinoDatePickerMode.Date, "January", "2018")]
    [InlineData(CupertinoDatePickerMode.Time, "10", "AM")]
    [InlineData(CupertinoDatePickerMode.MonthYear, "January", "2018")]
    public void WidthIsConsistent(CupertinoDatePickerMode mode, string first, string last)
    {
        Widget Build() => new CupertinoDatePicker(
            _ => { },
            mode: mode,
            initialDateTime: new DateTime(2018, 1, 1, 10, 30, 0));
        // The date and time picker is wider than 400 px in the test font.
        PumpBoxed(Build(), width: mode == CupertinoDatePickerMode.DateAndTime ? 790.0 : 400.0);
        double distance = CenterDistance(first, last);
        PumpBoxed(Build(), width: 800.0);
        Assert.Equal(distance, CenterDistance(first, last), 6);
    }

    [Theory]
    [InlineData(300.0)]
    [InlineData(3000.0)]
    public void WheelDoesNotBendOutwards(double width)
    {
        _tester.PumpWidget(new CupertinoApp(
            home: new CupertinoPageScaffold(
                child: new Center(
                    child: new SizedBox(
                        height: 200.0,
                        width: width,
                        child: new CupertinoDatePicker(
                            _ => { },
                            mode: CupertinoDatePickerMode.Date,
                            initialDateTime: new DateTime(2018, 1, 1, 10, 30, 0)))))));

        double center = _tester.GetBottomLeft(Find.Text("January")).Dx;
        foreach (string month in new[]
                 {
                     "September", "October", "November", "December", "February", "March", "April", "May",
                 })
        {
            Assert.True(center < _tester.GetBottomLeft(Find.Text(month)).Dx, month);
        }
    }

    [Theory]
    [InlineData(null, "2018-06-15", false, true)]
    [InlineData("2018-06-15", null, true, false)]
    [InlineData("2018-05-15", "2018-07-15", false, false)]
    [InlineData("2017-06-15", "2019-06-15", false, false)]
    public void NonSelectableDaysAreGreyedOut(string? minimum, string? maximum, bool grey14, bool grey16)
    {
        static DateTime? Parse(string? value) => value is null
            ? null
            : DateTime.ParseExact(value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            mode: CupertinoDatePickerMode.Date,
            minimumDate: Parse(minimum),
            maximumDate: Parse(maximum),
            initialDateTime: new DateTime(2018, 6, 15)));
        ExpectGrey("14", grey14);
        ExpectGrey("15", false);
        ExpectGrey("16", grey16);
    }

    [Fact]
    public void ScrollsAwayFromAnInvalidDateOnMonthChange()
    {
        DateTime date = default;
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            mode: CupertinoDatePickerMode.Date,
            initialDateTime: new DateTime(2018, 3, 30)));

        _tester.Drag(Find.Text("March"), new Offset(0.0, 32.0), touchSlopY: 0.0);
        // Momentarily, the 2018 and the incorrect 30 of February is aligned.
        Assert.Equal(Top("2018"), Top("30"), 9);
        _tester.Pump(); // Once to trigger the post frame animate call.
        _tester.Pump(); // Once to start the DrivenScrollActivity.
        _tester.Pump(HalfASecond);

        Assert.Equal(new DateTime(2018, 2, 28), date);
        Assert.Equal(Top("2018"), Top("28"), 9);
    }

    [Fact]
    public void ScrollsAwayFromAnInvalidDateOnDayChange()
    {
        DateTime date = default;
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            mode: CupertinoDatePickerMode.Date,
            initialDateTime: new DateTime(2018, 2, 27)));

        DragRow("27", -32.0);
        Assert.Equal(new DateTime(2018, 2, 28), date);

        DragRow("28", -32.0);
        // Callback doesn't transiently go into invalid dates.
        Assert.Equal(new DateTime(2018, 2, 28), date);
        // Momentarily, the invalid 29th of Feb is dragged into the middle.
        Assert.Equal(Top("2018"), Top("29"), 9);

        _tester.Pump(); // Once to start the DrivenScrollActivity.
        _tester.Pump(HalfASecond);
        Assert.Equal(new DateTime(2018, 2, 28), date);
        Assert.Equal(Top("2018"), Top("28"), 9);
    }

    [Fact]
    public void DateMode_ScrollsAwayFromInvalidDatesWithoutReportingThem()
    {
        DateTime date = default;
        DateTime minimum = new(2016, 2, 29);
        DateTime maximum = new(2018, 12, 31);
        PumpBoxed(new CupertinoDatePicker(
            value =>
            {
                date = value;
                Assert.InRange(value, minimum, maximum);
            },
            mode: CupertinoDatePickerMode.Date,
            minimumDate: minimum,
            maximumDate: maximum,
            initialDateTime: new DateTime(2017, 2, 28)));

        // 2017 has 28 days in Feb so 29 is greyed out.
        ExpectGrey("29", true);
        DragAndSettle("2017", 32.0);
        Assert.Equal(new DateTime(2016, 2, 29), date);
        // 2016 has 29 days in Feb so 29 is not greyed out.
        ExpectGrey("29", false);
        DragAndSettle("2016", -32.0);
        Assert.Equal(new DateTime(2017, 2, 28), date);
        ExpectGrey("29", true);
    }

    [Theory]
    [InlineData(CupertinoDatePickerMode.DateAndTime)]
    [InlineData(CupertinoDatePickerMode.Time)]
    public void TimeModes_ScrollAwayFromInvalidDatesWithoutReportingThem(CupertinoDatePickerMode mode)
    {
        DateTime date = default;
        DateTime minimum = new(2019, 11, 11, 3, 30, 0);
        DateTime maximum = new(2019, 11, 11, 14, 59, 59);
        PumpBoxed(
            new CupertinoDatePicker(
                value =>
                {
                    date = value;
                    Assert.InRange(value, minimum, maximum);
                },
                mode: mode,
                minimumDate: minimum,
                maximumDate: maximum,
                initialDateTime: new DateTime(2019, 11, 11, 4, 0, 0)));

        // 3:00 is valid but 2:00 should be invalid, and 'PM' is greyed out.
        ExpectGrey("3", false);
        ExpectGrey("2", true);
        ExpectGrey("PM", true);

        DragAndSettle("AM", -32.0);
        Assert.Equal(new DateTime(2019, 11, 11, 14, 59, 0), date);
        ExpectGrey("AM", true);
        ExpectGrey("3", true);

        DragAndSettle("PM", 32.0);
        Assert.Equal(new DateTime(2019, 11, 11, 3, 30, 0), date);
    }

    [Fact]
    public void MonthYearMode_ScrollsAwayFromInvalidDatesWithoutReportingThem()
    {
        DateTime date = default;
        DateTime minimum = new(2016, 2, 1);
        DateTime maximum = new(2018, 12, 1);
        PumpBoxed(new CupertinoDatePicker(
            value =>
            {
                date = value;
                Assert.InRange(value, minimum, maximum);
            },
            mode: CupertinoDatePickerMode.MonthYear,
            minimumDate: minimum,
            maximumDate: maximum,
            initialDateTime: new DateTime(2017, 2, 1)));

        DragAndSettle("2017", 100.0);
        Assert.Equal(new DateTime(2016, 2, 1), date);
        DragAndSettle("2016", -100.0);
        Assert.Equal(new DateTime(2018, 12, 1), date);
        DragAndSettle("2016", 32.0);
        Assert.Equal(new DateTime(2017, 12, 1), date);
    }

    [Fact]
    public void DateMode_OnlyTakesTheDatePartOfTheBounds()
    {
        DateTime date = default;
        DateTime minimum = new(2020, 1, 1, 12, 0, 0);
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            mode: CupertinoDatePickerMode.Date,
            minimumDate: minimum,
            initialDateTime: new DateTime(2020, 1, 12)));
        DragAndSettle("2020", 32.0);
        Assert.Equal(minimum.Date, date);
    }

    [Fact]
    public void DateAndTimeMode_DoesNotDisplayTheDayBeforeAMidnightMinimum()
    {
        DateTime minimum = new(2019, 12, 31);
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            minimumDate: minimum,
            initialDateTime: minimum.AddDays(1.0)));
        Finds.Nothing(Find.Text("Mon Dec 30"));
        Finds.OneWidget(Find.Text("Tue Dec 31"));
    }

    [Theory]
    [InlineData(0, 15, false)]
    [InlineData(12, 15, false)]
    [InlineData(12, 25, true)]
    public void HandlesInitialNoonAndMidnight(int hour, int minute, bool use24hFormat)
    {
        DateTime date = default;
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            mode: CupertinoDatePickerMode.Time,
            use24hFormat: use24hFormat,
            initialDateTime: new DateTime(2019, 1, 1, hour, minute, 0)));
        DragBy($"{minute}", KRowOffset);
        Assert.Equal(new DateTime(2019, 1, 1, hour, minute + 1, 0), date);
    }

    [Fact]
    public void PersistsAmPmWhenScrollingHours()
    {
        DateTime date = default;
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            mode: CupertinoDatePickerMode.Time,
            initialDateTime: new DateTime(2019, 1, 1, 3, 0, 0)));

        DragBy("AM", KRowOffset);
        Assert.Equal(new DateTime(2019, 1, 1, 15, 0, 0), date);
        DragBy("3", KRowOffset);
        Assert.Equal(new DateTime(2019, 1, 1, 16, 0, 0), date);
        DragBy("PM", -KRowOffset);
        Assert.Equal(new DateTime(2019, 1, 1, 4, 0, 0), date);
        DragBy("4", -KRowOffset);
        Assert.Equal(new DateTime(2019, 1, 1, 3, 0, 0), date);
    }

    [Fact]
    public void ScrollsTheAmPmColumnWhenTheHourColumnChangesEnough()
    {
        DateTime date = default;
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            mode: CupertinoDatePickerMode.Time,
            initialDateTime: new DateTime(2018, 1, 1, 11, 59, 0)));
        Offset deltaOffset = new(0.0, -18.0);

        DragBy("11", KRowOffset);
        Assert.Equal(new DateTime(2018, 1, 1, 12, 59, 0), date);
        DragBy("12", -KRowOffset);
        Assert.Equal(new DateTime(2018, 1, 1, 11, 59, 0), date);
        DragBy("11", -(((KRowOffset - deltaOffset) * 2.0) + deltaOffset));
        Assert.Equal(new DateTime(2018, 1, 1, 9, 59, 0), date);
        DragBy("9", ((KRowOffset - deltaOffset) * 6.0) + deltaOffset);
        Assert.Equal(new DateTime(2018, 1, 1, 15, 59, 0), date);
    }

    [DebugOnlyFact]
    public void TooNarrowSpaceReportsAMessage()
    {
        _tester.PumpWidget(new CupertinoApp(
            home: new Center(
                child: new SizedBox(
                    width: 100.0,
                    child: new CupertinoDatePicker(
                        _ => { },
                        initialDateTime: new DateTime(2019, 1, 1, 4, 0, 0))))));

        FlutterError exception = Assert.IsType<FlutterError>(_tester.TakeException());
        Assert.Contains(
            "Insufficient horizontal space to render the CupertinoDatePicker because the parent is too narrow at "
                + "100.0px",
            exception.ToString());
    }

    [Fact]
    public void DateMode_DisplaysTheDateInTheGivenOrder()
    {
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            dateOrder: DatePickerDateOrder.Ydm,
            mode: CupertinoDatePickerMode.Date,
            initialDateTime: new DateTime(2018, 1, 14, 10, 30, 0)));
        Assert.True(Left("2018") < Left("14"));
        Assert.True(Left("14") < Left("January"));
    }

    [Theory]
    [InlineData(DatePickerDateOrder.Dmy, true)]
    [InlineData(DatePickerDateOrder.Mdy, true)]
    [InlineData(DatePickerDateOrder.Ydm, false)]
    [InlineData(DatePickerDateOrder.Ymd, false)]
    public void MonthYearMode_DisplaysTheDateInTheGivenOrder(DatePickerDateOrder order, bool monthFirst)
    {
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            dateOrder: order,
            mode: CupertinoDatePickerMode.MonthYear,
            initialDateTime: new DateTime(2018, 1, 14, 10, 30, 0)));
        Assert.Equal(monthFirst, Left("January") < Left("2018"));
    }

    [Fact]
    public void DisplaysHoursAndMinutesCorrectlyInRtl()
    {
        PumpBoxed(
            new Directionality(
                TextDirection.Rtl,
                new CupertinoDatePicker(_ => { }, initialDateTime: new DateTime(2019, 1, 1, 4, 0, 0))),
            width: 500.0);
        Assert.True(Left("4") < Left("00"));
    }

    [Fact]
    public void OnScrollEndReportsOnlyTheLastChange()
    {
        var selected = new List<DateTime>();
        PumpBoxed(new CupertinoDatePicker(
            selected.Add,
            mode: CupertinoDatePickerMode.Date,
            changeReportingBehavior: ChangeReportingBehavior.OnScrollEnd,
            initialDateTime: new DateTime(2025, 1, 1)));

        TestGesture gesture = _tester.StartGesture(
            _tester.GetTopLeft(Find.Text("2025")),
            PointerDeviceKind.Touch);
        gesture.MoveBy(new Offset(0.0, -32.0));
        Assert.Empty(selected);
        gesture.MoveBy(new Offset(0.0, -32.0));
        Assert.Empty(selected);
        gesture.Up();
        _tester.PumpAndSettle();
        Assert.Equal([new DateTime(2027, 1, 1)], selected);
    }

    [Fact]
    public void MediaQueryBrightnessReachesTheTextStyle()
    {
        // Regression test for https://github.com/flutter/flutter/issues/47989.
        Brightness brightness = Brightness.Light;
        Action<Action> setState = null!;
        _tester.PumpWidget(new CupertinoApp(
            theme: new CupertinoThemeData(
                textTheme: new CupertinoTextThemeData(
                    dateTimePickerTextStyle: new TextStyle(
                        Color: CupertinoDynamicColor.WithBrightness(
                            color: new Color(0xFFFFFFFF),
                            darkColor: new Color(0xFF000000))))),
            home: new StatefulBuilder((context, stateSetter) =>
            {
                setState = action => stateSetter(action);
                return new MediaQuery(
                    data: MediaQuery.Of(context).CopyWith(platformBrightness: brightness),
                    child: new CupertinoDatePicker(
                        _ => { },
                        initialDateTime: new DateTime(2019, 1, 1),
                        mode: CupertinoDatePickerMode.Date));
            })));
        ColorMatchers.AssertSameColorAs(
            new Color(0xFFFFFFFF),
            _tester.Widget<Text>(Find.Text("2019")).Style!.Color);

        setState(() => brightness = Brightness.Dark);
        _tester.Pump();
        ColorMatchers.AssertSameColorAs(
            new Color(0xFF000000),
            _tester.Widget<Text>(Find.Text("2019")).Style!.Color);
    }

    private SemanticsNode FindNodeWithValue(string value)
    {
        SemanticsNode? Search(SemanticsNode node)
        {
            if (node.Value == value)
            {
                return node;
            }

            foreach (SemanticsNode child in node.Children)
            {
                if (Search(child) is SemanticsNode found)
                {
                    return found;
                }
            }

            return null;
        }

        return Search(_tester.SemanticsRootNode!) ?? throw new InvalidOperationException($"No node reads {value}.");
    }

    [Fact]
    public void SemanticsDecreaseMovesToThePreviousDate()
    {
        // Regression test for https://github.com/flutter/flutter/issues/98567
        SemanticsHandle handle = _tester.EnsureSemantics();
        DateTime? date = null;
        DateTime initial = new(2018, 6, 8);
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            initialDateTime: initial,
            maximumDate: initial.AddDays(2.0),
            minimumDate: initial.AddDays(-2.0)));

        SemanticsNode node = FindNodeWithValue("Fri Jun 8 ");
        _tester.RenderView.Owner!.SemanticsOwner!.PerformAction(node.Id, SemanticsActions.Decrease);
        _tester.PumpAndSettle();
        Assert.Equal(new DateTime(2018, 6, 7), date);
        handle.Dispose();
    }

    [Fact]
    public void SemanticsExcludesDisabledDates()
    {
        SemanticsHandle handle = _tester.EnsureSemantics();
        DateTime minimum = new(2018, 6, 10);
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            minimumDate: minimum,
            maximumDate: new DateTime(2018, 6, 20),
            initialDateTime: minimum,
            mode: CupertinoDatePickerMode.Date));

        SemanticsNode node = FindNodeWithValue("10");
        // Day 9 is disabled (wrapped with ExcludeSemantics), day 11 is valid.
        Assert.False(node.Actions.HasFlag(SemanticsActions.Decrease));
        Assert.True(node.Actions.HasFlag(SemanticsActions.Increase));
        handle.Dispose();
    }

    [Fact]
    public void BoundsRoundToTheMinuteInterval()
    {
        DateTime date = default;
        PumpBoxed(new CupertinoDatePicker(
            value => date = value,
            initialDateTime: new DateTime(2022, 6, 14, 3, 40, 0),
            minimumDate: new DateTime(2022, 6, 14, 3, 31, 0),
            maximumDate: new DateTime(2022, 6, 14, 3, 49, 0),
            minuteInterval: 5,
            use24hFormat: true));

        DragAndSettle("40", 32.0);
        Assert.Equal(new DateTime(2022, 6, 14, 3, 35, 0), date);
        DragAndSettle("50", -64.0);
        Assert.Equal(new DateTime(2022, 6, 14, 3, 45, 0), date);
    }

    [Theory]
    [InlineData(false, 4)]
    [InlineData(true, 2)]
    public void SelectionOverlay_DefaultsToTheRoundedEndsAndCanBeRemoved(bool timer, int columns)
    {
        Widget Build(SelectionOverlayBuilder? builder) => new CupertinoApp(
            home: new Center(
                child: timer
                    ? new CupertinoTimerPicker(
                        _ => { },
                        mode: CupertinoTimerPickerMode.Hm,
                        initialTimerDuration: new TimeSpan(1, 1, 1),
                        selectionOverlayBuilder: builder)
                    : new CupertinoDatePicker(
                        _ => { },
                        initialDateTime: new DateTime(2018, 9, 15),
                        selectionOverlayBuilder: builder)));

        _tester.PumpWidget(Build(null));
        IReadOnlyList<CupertinoPickerDefaultSelectionOverlay> overlays =
            _tester.WidgetList<CupertinoPickerDefaultSelectionOverlay>(
                Find.ByType<CupertinoPickerDefaultSelectionOverlay>());
        Assert.Equal(columns, overlays.Count);
        for (int i = 0; i < columns; i++)
        {
            Assert.Equal(i == 0, overlays[i].CapStartEdge);
            Assert.Equal(i == columns - 1, overlays[i].CapEndEdge);
        }

        Widget overlay = new Container(color: new Color(0x12345678));
        _tester.PumpWidget(Build((_, _, _) => overlay));
        Finds.NWidgets(Find.ByWidget(overlay), columns);

        _tester.PumpWidget(Build((_, _, _) => null));
        Finds.Nothing(Find.ByType<CupertinoPickerDefaultSelectionOverlay>());
        Finds.NWidgets(Find.ByType<CupertinoPicker>(), columns);
    }

    [Fact]
    public void GetColumnWidth_AccommodatesTheWidestText()
    {
        // EN SPACE is 1/2 of the advance, FOUR-PER-EM SPACE is 1/4 of it.
        string[] testWords = [new string('\u2002', 10), new string('\u2005', 20)];
        PumpBoxed(new CupertinoDatePicker(_ => { }, initialDateTime: new DateTime(2018, 9, 15)));
        BuildContext context = _tester.Element(Find.ByType<CupertinoDatePicker>());
        var textStyle = new TextStyle(
            FontSize: 21.0,
            LetterSpacing: 0.4,
            FontWeight: FontWeight.Normal,
            Color: CupertinoColors.Label);
        double[] widths = Array.ConvertAll(testWords, word => TextPainter.ComputeMaxIntrinsicWidth(
            text: new TextSpan(text: word, style: textStyle),
            textDirection: Directionality.Of(context)));
        Assert.Equal(widths.Max(), CupertinoDatePicker.GetColumnWidth(testWords, context, textStyle));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TimeSeparatorFollowsTheFlag(bool show)
    {
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            mode: CupertinoDatePickerMode.Time,
            initialDateTime: new DateTime(2025, 1, 1, 10, 30, 0),
            showTimeSeparator: show));
        Finds.NWidgets(Find.Text(":"), show ? 1 : 0);
    }

    private DateTime PumpPredicate(DateTime initial, SelectableDayPredicate predicate, Action drag)
    {
        DateTime selected = initial;
        _tester.PumpWidget(new CupertinoApp(
            home: new Center(
                child: new CupertinoDatePicker(
                    value => selected = value,
                    initialDateTime: initial,
                    selectableDayPredicate: predicate))));
        drag();
        return selected;
    }

    [Fact]
    public void Predicate_WorkdaysSkipTheWeekend()
    {
        DateTime selected = PumpPredicate(
            new DateTime(2025, 6, 13),
            date => date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday,
            () => _tester.Drag(Find.Text("Sat Jun 14"), new Offset(0.0, -100.0)));
        Assert.Equal(new DateTime(2025, 6, 16), selected);
    }

    [Fact]
    public void Predicate_ScrollsForwardToTheNextSelectableDate()
    {
        DateTime selected = PumpPredicate(
            new DateTime(2025, 6, 13),
            date => date.Day != 14,
            () =>
            {
                _tester.Drag(Find.Text("Sat Jun 14"), new Offset(0.0, -32.0), touchSlopY: 0.0);
                _tester.PumpAndSettle();
            });
        Assert.Equal(new DateTime(2025, 6, 15), selected);
    }

    [Fact]
    public void Predicate_UnselectableDatesAreNotReported()
    {
        DateTime initial = new(2025, 6, 16);
        DateTime selected = PumpPredicate(
            initial,
            date => date.Day >= 16,
            () =>
            {
                ExpectGrey("Sun Jun 15", true);
                _tester.Drag(Find.Text("Sun Jun 15"), new Offset(0.0, 64.0));
                _tester.Pump();
            });
        Assert.Equal(initial, selected);
    }

    [Fact]
    public void ColumnsAreBaselineAligned()
    {
        // Regression test for https://github.com/flutter/flutter/issues/161773
        PumpBoxed(new CupertinoDatePicker(
            _ => { },
            mode: CupertinoDatePickerMode.Date,
            initialDateTime: new DateTime(2025, 2, 14)));
        Assert.Equal(Top("November"), Top("11"), 9);
        Assert.Equal(Top("11"), Top("2022"), 9);
    }
}
