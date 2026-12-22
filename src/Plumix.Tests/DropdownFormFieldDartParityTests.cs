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

// Dart parity source: material_ui/lib/src/dropdown.dart
// Mirrors material-ui-src/test/dropdown_test.dart and dropdown_form_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownFormFieldDartParityTests : IDisposable
{
    public DropdownFormFieldDartParityTests()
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

    private static IReadOnlyList<DropdownMenuItem<int>> OneAndTwo() =>
    [
        new DropdownMenuItem<int>(new Text("one"), value: 1),
        new DropdownMenuItem<int>(new Text("two"), value: 2),
    ];

    private static Widget App(Widget child) => new MaterialApp(home: new MaterialWidget(child: child));

    // Flutter: 'DropdownButtonFormField underline is at the bottom of the expanded height'
    [DebugOnlyFact]
    public void UnderlineIsAtTheBottomOfTheExpandedHeight()
    {
        const double containerHeight = 200.0;
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SizedBox(
                    height: containerHeight,
                    child: new DropdownButtonFormField<string>(
                        isExpanded: true,
                        isVerticallyExpanded: true,
                        items: [new DropdownMenuItem<string>(new Text("Option 1"), value: "option1")],
                        onChanged: _ => { })))));

        Finder decorator = Find.ByType<InputDecorator>();
        double width = tester.GetSize(decorator).Width;
        PaintAssert.Paints(decorator, PaintPattern.Paints.Line(
            p1: new Offset(0, containerHeight - 0.5),
            p2: new Offset(width, containerHeight - 0.5)));
    }

    // Flutter: 'DropdownButtonFormField enabled: true without onChanged updates FormFieldState.value'
    [Fact]
    public void EnabledTrueWithoutOnChangedUpdatesTheFieldValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(App(new DropdownButtonFormField<int>(
            initialValue: 1,
            items: OneAndTwo(),
            enabled: true)));

        // Open the menu.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();

        // Select the second item.
        tester.Tap(Find.Text("two").Last);
        tester.PumpAndSettle();

        // Menu should be closed and value updated.
        Assert.Equal(2, tester.State<FormFieldState<int>>(Find.ByType<DropdownButtonFormField<int>>()).Value);
        Finds.OneWidget(Find.Text("two"));
    }

    // Flutter: 'DropdownButtonFormField enabled: false with onChanged does not open menu'
    [Fact]
    public void EnabledFalseWithOnChangedDoesNotOpenTheMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(App(new DropdownButtonFormField<int>(
            initialValue: 1,
            items: OneAndTwo(),
            enabled: false,
            onChanged: _ => { })));

        // Attempt to open the menu.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();

        // Menu should not open, so 'two' should not be visible.
        Finds.Nothing(Find.Text("two"));
    }

    // Flutter: 'DropdownButtonFormField decoration is disabled when the field is disabled'
    [Fact]
    public void DecorationIsDisabledWhenTheFieldIsDisabled()
    {
        // Regression test for https://github.com/flutter/flutter/issues/195192.
        using FrameworkDartTester tester = CreateTester();

        bool IsDecorationEnabled(bool? enabled, Action<int>? onChanged)
        {
            tester.PumpWidget(App(new DropdownButtonFormField<int>(
                initialValue: 1,
                items: OneAndTwo(),
                enabled: enabled,
                onChanged: onChanged)));
            return tester.Widget<InputDecorator>(Find.ByType<InputDecorator>()).Decoration.Enabled;
        }

        Assert.True(IsDecorationEnabled(null, _ => { }));
        Assert.False(IsDecorationEnabled(false, _ => { }));
        // Without `enabled`, a null onChanged disables the field.
        Assert.False(IsDecorationEnabled(null, null));
    }

    // Flutter: 'DropdownButtonFormField with onChanged: null still autovalidates'
    [Fact]
    public void WithOnChangedNullStillAutovalidates()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(App(new DropdownButtonFormField<int>(
            initialValue: 1,
            items: OneAndTwo(),
            autovalidateMode: AutovalidateMode.Always,
            validator: _ => "error text")));

        Finds.OneWidget(Find.Text("error text"));
    }
}
