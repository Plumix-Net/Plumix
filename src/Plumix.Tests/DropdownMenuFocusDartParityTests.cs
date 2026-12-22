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

// Dart parity source: material_ui/lib/src/dropdown_menu.dart, dropdown_menu_form_field.dart
// Mirrors material-ui-src/test/dropdown_menu_test.dart and dropdown_menu_form_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownMenuFocusDartParityTests : IDisposable
{
    public DropdownMenuFocusDartParityTests()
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

    private static IReadOnlyList<DropdownMenuEntry<int>> Entries() =>
        [new DropdownMenuEntry<int>(value: 1, label: "One")];

    // The Dart tests' `StatefulBuilder` with a menu above an `ElevatedButton` that calls `setState`.
    private static Widget Host(Func<Widget> menu, Action onPressed) => new MaterialApp(
        home: new Scaffold(
            body: new StatefulBuilder((_, setState) => new Column(
                children:
                [
                    menu(),
                    new ElevatedButton(onPressed: () => setState(onPressed), child: new Text("Toggle")),
                ]))));

    private static TextField TextField(FrameworkDartTester tester) =>
        tester.Widget<TextField>(Find.ByType<TextField>());

    // Flutter: 'DropdownMenu retains text cursor after disable and enable'
    [Fact]
    public void RetainsTextCursorAfterDisableAndEnable()
    {
        using FrameworkDartTester tester = CreateTester();
        using var focusNode = new FocusNode();
        bool isEnabled = true;
        tester.PumpWidget(Host(
            () => new DropdownMenu<int>(enabled: isEnabled, focusNode: focusNode, dropdownMenuEntries: Entries()),
            () => isEnabled = !isEnabled));

        // Initial state: enabled.
        Assert.True(TextField(tester).Enabled);
        Assert.False(TextField(tester).ReadOnly);

        // Disable.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        Assert.False(TextField(tester).Enabled);

        // Enable again.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();
        Assert.True(TextField(tester).Enabled);
        Assert.False(TextField(tester).ReadOnly);
    }

    // Flutter: 'DropdownMenu updates internal state when focusNode is replaced'
    [Fact]
    public void UpdatesInternalStateWhenFocusNodeIsReplaced()
    {
        using FrameworkDartTester tester = CreateTester();
        using var focusNode1 = new FocusNode();
        using var focusNode2 = new FocusNode(canRequestFocus: false);
        FocusNode currentFocusNode = focusNode1;
        tester.PumpWidget(Host(
            () => new DropdownMenu<int>(focusNode: currentFocusNode, dropdownMenuEntries: Entries()),
            () => currentFocusNode = focusNode2));

        // Initial focus node is focusable.
        Assert.False(TextField(tester).ReadOnly);

        // Swap focus node.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();

        // New focus node cannot request focus, so it should be readOnly.
        Assert.True(TextField(tester).ReadOnly);
    }

    // Flutter: 'DropdownMenu updates when focusNode.canRequestFocus changes while enabled'
    [Fact]
    public void UpdatesWhenCanRequestFocusChangesWhileEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        using var focusNode = new FocusNode();
        tester.PumpWidget(Host(
            () => new DropdownMenu<int>(focusNode: focusNode, dropdownMenuEntries: Entries()),
            () => focusNode.CanRequestFocus = false));

        // Initially it can request focus.
        Assert.False(TextField(tester).ReadOnly);

        // Change canRequestFocus.
        tester.Tap(Find.ByType<ElevatedButton>());
        tester.Pump();

        // Should now be readOnly.
        Assert.True(TextField(tester).ReadOnly);
    }

    // Flutter: 'canRequestFocus set on the node survives an internal rebuild'
    [Fact]
    public void CanRequestFocusSetOnTheNodeSurvivesAnInternalRebuild()
    {
        using FrameworkDartTester tester = CreateTester();
        using var focusNode = new FocusNode();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(platform: TargetPlatform.MacOS),
            home: new Scaffold(
                body: new DropdownMenu<int>(focusNode: focusNode, dropdownMenuEntries: Entries()))));

        focusNode.CanRequestFocus = false; // set canRequestFocus
        tester.Tap(Find.ByType<IconButton>().First); // Opens the menu.
        tester.Pump();

        Assert.False(focusNode.CanRequestFocus);
        Assert.True(TextField(tester).ReadOnly);
    }

    // Flutter: 'Passes scrollPadding to underlying DropdownMenu'
    [Fact]
    public void FormFieldPassesScrollPaddingToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new DropdownMenuFormField<int>(dropdownMenuEntries: Entries()))));

        // Check default value.
        Assert.Equal(
            EdgeInsets.All(20.0),
            tester.Widget<DropdownMenu<int>>(Find.ByType<DropdownMenu<int>>()).ScrollPadding);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new DropdownMenuFormField<int>(
                    scrollPadding: EdgeInsets.Zero,
                    dropdownMenuEntries: Entries()))));

        Assert.Equal(
            EdgeInsets.Zero,
            tester.Widget<DropdownMenu<int>>(Find.ByType<DropdownMenu<int>>()).ScrollPadding);
    }
}
