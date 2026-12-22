using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/time_picker.dart
// Mirrors material-ui-src/test/time_picker_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TimePickerInputDartParityTests : IDisposable
{
    public TimePickerInputDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    private static void FinishPicker(FrameworkDartTester tester)
    {
        MaterialLocalizations localizations =
            MaterialLocalizations.Of(tester.Element(Find.ByType<ElevatedButton>()));
        tester.Tap(Find.Text(localizations.OkButtonLabel));
        tester.PumpAndSettle(TimeSpan.FromSeconds(1));
    }

    // Dart's `_TimePickerLauncher` without a restoration id.
    private static Widget Launcher(
        Action<Task<TimeOfDay?>> onOpened,
        TimePickerEntryMode entryMode = TimePickerEntryMode.Dial) => new MaterialWidget(
        child: new Center(child: new Builder(context => new ElevatedButton(
            onPressed: () => onOpened(MaterialTimePickers.ShowTimePicker(
                context: context,
                initialTime: new TimeOfDay(7, 0),
                initialEntryMode: entryMode)),
            child: new Text("X")))));

    // Flutter: 'parses localized digits in input fields'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ParsesLocalizedDigitsInInputFields(bool useMaterial3)
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (string language in new[] { "en", "ar", "fa", "bn", "my", "th", "ne", "fr", "de", "pt" })
        {
            var locale = new Locale(language);
            Task<TimeOfDay?>? result = null;
            tester.PumpWidget(new MaterialApp(
                localizationsDelegates: GlobalMaterialLocalizations.Delegates,
                supportedLocales: [new Locale("en"), locale],
                restorationScopeId: "app",
                locale: locale,
                theme: new ThemeData(useMaterial3: useMaterial3),
                home: Launcher(task => result = task)));

            // Open the picker.
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();

            // Switch to input mode and read the text fields.
            tester.Tap(Find.ByIcon(Icons.KeyboardOutlined));
            tester.PumpAndSettle();

            string hourText = tester.Widget<TextField>(Find.ByType<TextField>().First).Controller?.Text ?? "";
            string minuteText = tester.Widget<TextField>(Find.ByType<TextField>().Last).Controller?.Text ?? "";

            var timeOfDay = new TimeOfDay(7, 0);
            MaterialLocalizations localizations =
                MaterialLocalizations.Of(tester.Element(Find.ByType<TextField>().First));
            Assert.Equal(localizations.FormatHour(timeOfDay), hourText);
            Assert.Equal(localizations.FormatMinute(timeOfDay), minuteText);

            FinishPicker(tester);

            Assert.True(result!.IsCompleted, $"The {language} picker did not close.");
            Assert.Equal(timeOfDay, result.Result);
        }
    }

    // Flutter: 'Accepts 24-hour input for a 24-hour locale'
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Accepts24HourInputForA24HourLocale(bool useMaterial3)
    {
        // Regression test for https://github.com/flutter/flutter/issues/74018
        //
        // en_GB uses a 24-hour format (HH:mm), so the hour input must be parsed as a 24-hour value.
        using FrameworkDartTester tester = CreateTester();
        Task<TimeOfDay?>? result = null;
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: useMaterial3),
            restorationScopeId: "app",
            locale: new Locale("en", "GB"),
            supportedLocales: [new Locale("en", "GB")],
            localizationsDelegates: GlobalMaterialLocalizations.Delegates,
            // Make the 24-hour format come from the locale alone. The issue does not occur when
            // alwaysUse24HourFormat is true.
            builder: (context, child) => new MediaQuery(
                data: MediaQuery.Of(context).CopyWith(alwaysUse24HourFormat: false),
                child: child!),
            home: Launcher(task => result = task, TimePickerEntryMode.Input)));

        void OpenPicker()
        {
            tester.Tap(Find.Text("X"));
            tester.PumpAndSettle();
        }

        void SubmitHour(string hour)
        {
            tester.EnterText(Find.ByType<TextField>().First, hour);
            tester.EnterText(Find.ByType<TextField>().Last, "15");
            FinishPicker(tester);
        }

        // Hours from 0 to 23 are accepted as is. 0 and 13 to 23 used to be rejected, and 12 used to be
        // shifted to 0 because the initial time (07:00) is in the AM period.
        OpenPicker();
        SubmitHour("00");
        Assert.Equal(new TimeOfDay(0, 15), result!.Result);
        OpenPicker();
        SubmitHour("12");
        Assert.Equal(new TimeOfDay(12, 15), result!.Result);
        OpenPicker();
        SubmitHour("23");
        Assert.Equal(new TimeOfDay(23, 15), result!.Result);

        // Hours outside 0 to 23 are rejected and keep the dialog open.
        OpenPicker();
        SubmitHour("-1");
        Finds.OneWidget(Find.ByType<TimePickerDialog>());
        SubmitHour("24");
        Finds.OneWidget(Find.ByType<TimePickerDialog>());
    }
}
