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

// Dart parity source: flutter/packages/flutter/test/rendering/aligning_shifted_box_baseline_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AligningShiftedBoxBaselineUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName =
        "RenderAligningShiftedBox computeDryBaseline implementation test DropdownButtonFormField in Wrap in "
        + "AlertDialog should not crash due to missing computeDryBaseline")]
    public void DropdownButtonFormFieldInWrapInAlertDialogShouldNotCrashDueToMissingComputeDryBa()
    {
        using FrameworkDartTester tester = CreateTester();
        string? selectedValue = null;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Builder(builder: context => new ElevatedButton(
            key: new ValueKey<string>("show_dialog_button"),
            onPressed: () => MaterialDialogs.ShowDialog<object?>(
                barrierDismissible: false,
                context: context,
                builder: context => new AlertDialog(
                    scrollable: true,
                    title: new Text("Alert Dialog"),
                    content: new Wrap(
                        children:
                        [
                            new SizedBox(
                                width: 300.0,
                                child: new DropdownButtonFormField<string>(
                                    key: new ValueKey<string>("dropdown_button"),
                                    value: selectedValue,
                                    items:
                                    [
                                        new DropdownMenuItem<string>(value: "option1", child: new Text("Option 1")),
                                        new DropdownMenuItem<string>(value: "option2", child: new Text("Option 2")),
                                        new DropdownMenuItem<string>(value: "option3", child: new Text("Option 3")),
                                    ],
                                    onChanged: value => selectedValue = value)),
                        ]),
                    actions: [new TextButton(onPressed: () => Navigator.Of(context).Pop(), child: new Text("OK"))])),
            child: new Text("Show Alert"))))));

        // Verify the button is present
        Finds.OneWidget(Find.ByKey(new ValueKey<string>("show_dialog_button")));

        // Tap the button to show the dialog
        tester.Tap(Find.ByKey(new ValueKey<string>("show_dialog_button")));
        tester.PumpAndSettle();

        // Verify the dialog is shown
        Finds.OneWidget(Find.ByType<AlertDialog>());
        Finds.OneWidget(Find.Text("Alert Dialog"));

        // Find the dropdown button
        Finder dropdownButton = Find.ByKey(new ValueKey<string>("dropdown_button"));
        Finds.OneWidget(dropdownButton);

        // This is the critical test: tapping the dropdown should not crash
        // Before the computeDryBaseline implementation in RenderAligningShiftedBox,
        // this would throw an exception during baseline calculations
        tester.Tap(dropdownButton);
        tester.PumpAndSettle();

        // Verify the dropdown menu is opened without crashing
        Finds.OneWidget(Find.Text("Option 1"));
        Finds.OneWidget(Find.Text("Option 2"));
        Finds.OneWidget(Find.Text("Option 3"));

        // Test selecting an option to ensure full functionality
        tester.Tap(Find.Text("Option 2"));
        tester.PumpAndSettle();

        // Verify the dropdown closed and option was selected
        Assert.Equal("option2", selectedValue);
    }
}
