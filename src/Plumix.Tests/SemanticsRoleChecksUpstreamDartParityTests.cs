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

// Dart parity source: flutter/packages/flutter/test/widgets/semantics_role_checks_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsRoleChecksUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "tab failure case, empty")]
    public void FailureCaseEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.Tab, child: new Text("a tab"))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A tab needs selected states", error.Message);
    }

    [DebugOnlyFact(DisplayName = "tab failure case, no tap")]
    public void FailureCaseNoTap()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.Tab, selected: false, child: new Text("a tab"))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A tab must have a tap action", error.Message);
    }

    [Fact(DisplayName = "tab success case")]
    public void SuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Tab,
                selected: false,
                onTap: () => { },
                child: new Text("a tab"))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "list failure case, list item without list parent")]
    public void FailureCaseListItemWithoutListParent()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.ListItem, child: new Text("some child"))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith($"Semantics node 1 has role SemanticsRole.listItem, but its parent", error.Message);
    }

    [Fact(DisplayName = "list Success case")]
    public void ListSuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.List,
                explicitChildNodes: true,
                child: new Semantics(role: SemanticsRole.ListItem, child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "tabBar failure case, empty child")]
    public void FailureCaseEmptyChild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.TabBar,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("a TabBar cannot be empty", error.Message);
    }

    [DebugOnlyFact(DisplayName = "tabBar failure case, non tab child")]
    public void FailureCaseNonTabChild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.TabBar,
                explicitChildNodes: true,
                child: new Semantics(child: new Text("some child")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("Children of TabBar must have the tab role", error.Message);
    }

    [Fact(DisplayName = "tabBar Success case")]
    public void TabBarSuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.TabBar,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.Tab,
                    selected: false,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "radioGroup success case, child is not mutually exclusive")]
    public void SuccessCaseChildIsNotMutuallyExclusive()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Semantics(
                    @checked: false,
                    inMutuallyExclusiveGroup: false,
                    child: SizedBox.Square(dimension: 1.0)))));
        object? exception = tester.TakeException();
        Assert.Null(exception);
    }

    [DebugOnlyFact(DisplayName = "radioGroup failure case, multiple checked children")]
    public void FailureCaseMultipleCheckedChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            @checked: true,
                            inMutuallyExclusiveGroup: true,
                            child: SizedBox.Square(dimension: 1.0)),
                        new Semantics(
                            @checked: true,
                            inMutuallyExclusiveGroup: true,
                            child: SizedBox.Square(dimension: 1.0)),
                    ]))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("Radio groups must not have multiple checked children", error.Message);
    }

    [Fact(DisplayName = "radioGroup success case")]
    public void RadioGroupSuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            @checked: false,
                            inMutuallyExclusiveGroup: true,
                            child: SizedBox.Square(dimension: 1.0)),
                        new Semantics(
                            @checked: true,
                            inMutuallyExclusiveGroup: true,
                            child: SizedBox.Square(dimension: 1.0)),
                    ]))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "radioGroup success case, radio buttons with labels")]
    public void SuccessCaseRadioButtonsWithLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            label: "Option A",
                            child: new Semantics(
                                @checked: false,
                                inMutuallyExclusiveGroup: true,
                                child: SizedBox.Square(dimension: 1.0))),
                        new Semantics(
                            label: "Option B",
                            child: new Semantics(
                                @checked: true,
                                inMutuallyExclusiveGroup: true,
                                child: SizedBox.Square(dimension: 1.0))),
                    ]))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "radioGroup success case, radio group with no checkable children")]
    public void SuccessCaseRadioGroupWithNoCheckableChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Semantics(toggled: true, child: SizedBox.Square(dimension: 1.0)))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "radioGroup success case, radio group can have checkbox children")]
    public void SuccessCaseRadioGroupCanHaveCheckboxChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        var node0 = new FocusNode();
        var node1 = new FocusNode();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TestRadioGroup<int>(child: new Column(
                children:
                [
                    new TestCheckbox(value: false, onChanged: value => { }),
                    new TestRadio<int>(value: 0),
                    new TestRadio<int>(value: 1),
                ]))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "radioGroup success case, radio group can nest")]
    public void SuccessCaseRadioGroupCanNest()
    {
        using FrameworkDartTester tester = CreateTester();
        var stringNode = new FocusNode();
        var node0 = new FocusNode();
        var node1 = new FocusNode();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TestRadioGroup<int>(child: new Column(
                children:
                [
                    new TestRadioGroup<string>(child: new TestRadio<string>(value: "string")),
                    new TestRadio<int>(value: 0),
                    new TestRadio<int>(value: 1),
                ]))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "menu failure case, empty child")]
    public void MenuFailureCaseEmptyChild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Menu,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("a menu cannot be empty", error.Message);
    }

    [Fact(DisplayName = "menu Success case")]
    public void MenuSuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Menu,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.MenuItem,
                    selected: false,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "menuBar failure case, empty child")]
    public void MenuBarFailureCaseEmptyChild()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuBar,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("a menu bar cannot be empty", error.Message);
    }

    [Fact(DisplayName = "menuBar Success case")]
    public void MenuBarSuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuBar,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.MenuItem,
                    selected: false,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "menuItem failure case, no menu or menuBar as ancester")]
    public void FailureCaseNoMenuOrMenuBarAsAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuItem,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A menu item must be a child of a menu or a menu bar", error.Message);
    }

    [Fact(DisplayName = "menuItem Success case with menu as an ancester")]
    public void SuccessCaseWithMenuAsAnAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Menu,
                explicitChildNodes: true,
                child: new Semantics(role: SemanticsRole.MenuItem, onTap: () => { }, child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "menuItem Success case with menuBar as an ancester")]
    public void SuccessCaseWithMenuBarAsAnAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuBar,
                explicitChildNodes: true,
                child: new Semantics(role: SemanticsRole.MenuItem, onTap: () => { }, child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "menuItemCheckbox failure case, no checked flag")]
    public void FailureCaseNoCheckedFlag()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuItemCheckbox,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("a menu item checkbox must be checkable", error.Message);
    }

    [DebugOnlyFact(DisplayName = "menuItemCheckbox failure case, no menu or menuBar as its ancestor")]
    public void FailureCaseNoMenuOrMenuBarAsItsAncestor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuItemCheckbox,
                @checked: false,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A menu item checkbox must be a child of a menu or a menu bar", error.Message);
    }

    [Fact(DisplayName = "menuItemCheckbox Success case with menu as an ancester")]
    public void MenuItemCheckboxSuccessCaseWithMenuAsAnAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Menu,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.MenuItemCheckbox,
                    @checked: true,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "menuItemCheckbox Success case with menuBar as an ancester")]
    public void MenuItemCheckboxSuccessCaseWithMenuBarAsAnAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuBar,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.MenuItemCheckbox,
                    @checked: false,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "menuItemRadio failure case, no checked flag")]
    public void MenuItemRadioFailureCaseNoCheckedFlag()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuItemRadio,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("a menu item radio must be checkable", error.Message);
    }

    [DebugOnlyFact(DisplayName = "menuItemRadio failure case, no menu or menuBar as its ancestor")]
    public void MenuItemRadioFailureCaseNoMenuOrMenuBarAsItsAncestor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuItemRadio,
                @checked: false,
                child: new ExcludeSemantics(child: new Text("something")))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A menu item radio must be a child of a menu or a menu bar", error.Message);
    }

    [Fact(DisplayName = "menuItemRadio Success case with menu as an ancester")]
    public void MenuItemRadioSuccessCaseWithMenuAsAnAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Menu,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.MenuItemRadio,
                    @checked: true,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "menuItemRadio Success case with menuBar as an ancester")]
    public void MenuItemRadioSuccessCaseWithMenuBarAsAnAncester()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.MenuBar,
                explicitChildNodes: true,
                child: new Semantics(
                    role: SemanticsRole.MenuItemRadio,
                    @checked: false,
                    onTap: () => { },
                    child: new Text("some child")))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "alert and status failure case, status and live region")]
    public void FailureCaseStatusAndLiveRegion()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Status,
                liveRegion: true,
                child: SizedBox.Square(dimension: 1.0))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith("Node 1 has role SemanticsRole.status but is also a live region.", error.Message);
    }

    [Fact(DisplayName = "alert and status success case")]
    public void AlertAndStatusSuccessCase()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(role: SemanticsRole.Status, child: SizedBox.Square(dimension: 1.0)),
                        new Semantics(role: SemanticsRole.Alert, child: SizedBox.Square(dimension: 1.0)),
                    ]))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "alert and status success case, radio buttons with labels")]
    public void AlertAndStatusSuccessCaseRadioButtonsWithLabels()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Column(
                    children:
                    [
                        new Semantics(
                            label: "Option A",
                            child: new Semantics(
                                @checked: false,
                                inMutuallyExclusiveGroup: true,
                                child: SizedBox.Square(dimension: 1.0))),
                        new Semantics(
                            label: "Option B",
                            child: new Semantics(
                                @checked: true,
                                inMutuallyExclusiveGroup: true,
                                child: SizedBox.Square(dimension: 1.0))),
                    ]))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "alert and status success case, radio group with no checkable children")]
    public void AlertAndStatusSuccessCaseRadioGroupWithNoCheckableChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.RadioGroup,
                explicitChildNodes: true,
                child: new Semantics(toggled: true, child: SizedBox.Square(dimension: 1.0)))));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, complementary role is contained by other landmark roles")]
    public void FailureCaseComplementaryRoleIsContainedByOtherLandmarkRoles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Main,
                child: new SizedBox(child: new Semantics(
                    role: SemanticsRole.Complementary,
                    child: new Text("some child"))))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The complementary landmark role should not contained within any other landmark roles.",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, multiple nodes have the same complementary role")]
    public void FailureCaseMultipleNodesHaveTheSameComplementaryRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(role: SemanticsRole.Complementary, child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        container: true,
                        child: new SizedBox(child: new Semantics(
                            role: SemanticsRole.Complementary,
                            child: SizedBox.Square(dimension: 1.0)))),
                ])));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The complementary landmark role should have a unique label as it is used more than once.",
            error.Message);
    }

    [Fact(DisplayName = "landmarks Success case, complementary role")]
    public void SuccessCaseComplementaryRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.Complementary, child: new Text("some child"))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "landmarks Success case, complementary role is used more than once")]
    public void SuccessCaseComplementaryRoleIsUsedMoreThanOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(
                        label: "complementary 1",
                        role: SemanticsRole.Complementary,
                        child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        label: "complementary 2",
                        role: SemanticsRole.Complementary,
                        child: SizedBox.Square(dimension: 1.0)),
                ])));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, multiple nodes have the same contentInfo role")]
    public void FailureCaseMultipleNodesHaveTheSameContentInfoRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(role: SemanticsRole.ContentInfo, child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        container: true,
                        child: new SizedBox(child: new Semantics(
                            role: SemanticsRole.ContentInfo,
                            child: SizedBox.Square(dimension: 1.0)))),
                ])));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The contentInfo landmark role should have a unique label as it is used more than once.",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, contentInfo role is contained by other landmark roles")]
    public void FailureCaseContentInfoRoleIsContainedByOtherLandmarkRoles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Complementary,
                child: new SizedBox(child: new Semantics(
                    role: SemanticsRole.ContentInfo,
                    child: new Text("some child"))))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The contentInfo landmark role should not contained within any other landmark roles.",
            error.Message);
    }

    [Fact(DisplayName = "landmarks Success case, contentInfo role")]
    public void SuccessCaseContentInfoRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.ContentInfo, child: new Text("some child"))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "landmarks Success case, contentInfo role is used more than once")]
    public void SuccessCaseContentInfoRoleIsUsedMoreThanOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(
                        label: "contentInfo 1",
                        role: SemanticsRole.ContentInfo,
                        child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        label: "contentInfo 2",
                        role: SemanticsRole.ContentInfo,
                        child: SizedBox.Square(dimension: 1.0)),
                ])));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, multiple nodes have the same main role")]
    public void FailureCaseMultipleNodesHaveTheSameMainRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(role: SemanticsRole.Main, child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        container: true,
                        child: new SizedBox(child: new Semantics(
                            role: SemanticsRole.Main,
                            child: SizedBox.Square(dimension: 1.0)))),
                ])));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The main landmark role should have a unique label as it is used more than once.",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, main role is contained by other landmark roles")]
    public void FailureCaseMainRoleIsContainedByOtherLandmarkRoles()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ContentInfo,
                child: new SizedBox(child: new Semantics(role: SemanticsRole.Main, child: new Text("some child"))))));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The main landmark role should not contained within any other landmark roles.",
            error.Message);
    }

    [Fact(DisplayName = "landmarks Success case, main role")]
    public void SuccessCaseMainRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.Main, child: new Text("some child"))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "landmarks Success case, main role is used more than once")]
    public void SuccessCaseMainRoleIsUsedMoreThanOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(label: "main 1", role: SemanticsRole.Main, child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(label: "main 2", role: SemanticsRole.Main, child: SizedBox.Square(dimension: 1.0)),
                ])));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, multiple nodes have the same navigation role")]
    public void FailureCaseMultipleNodesHaveTheSameNavigationRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(role: SemanticsRole.Navigation, child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        container: true,
                        child: new SizedBox(child: new Semantics(
                            role: SemanticsRole.Navigation,
                            child: SizedBox.Square(dimension: 1.0)))),
                ])));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "The navigation landmark role should have a unique label as it is used more than once.",
            error.Message);
    }

    [Fact(DisplayName = "landmarks Success case, navigation role")]
    public void SuccessCaseNavigationRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.Navigation, child: new Text("some child"))));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "landmarks Success case, navigation role is used more than once")]
    public void SuccessCaseNavigationRoleIsUsedMoreThanOnce()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Semantics(
                        label: "navigation 1",
                        role: SemanticsRole.Navigation,
                        child: SizedBox.Square(dimension: 1.0)),
                    new Semantics(
                        label: "navigation 2",
                        role: SemanticsRole.Navigation,
                        child: SizedBox.Square(dimension: 1.0)),
                ])));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "landmarks failure case, region role without label")]
    public void FailureCaseRegionRoleWithoutLabel()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.Region, child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.StartsWith(
            "A region role should include a label that describes the purpose of the content.",
            error.Message);
    }

    [Fact(DisplayName = "landmarks Success case, region role")]
    public void SuccessCaseRegionRole()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(label: "Header 1", role: SemanticsRole.Region, child: new SizedBox())));
        Assert.Null(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, missing value, min, and max")]
    public void FailureCaseMissingValueMinAndMax()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.ProgressBar, child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A progress bar must have a value, a minValue, a maxValue.", error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, has min and max but not value")]
    public void FailureCaseHasMinAndMaxButNotValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                minValue: "0",
                maxValue: "10",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A progress bar must have a value, a minValue, a maxValue.", error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, has value but not min and max")]
    public void FailureCaseHasValueButNotMinAndMax()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(role: SemanticsRole.ProgressBar, value: "5", child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("A progress bar must have a value, a minValue, a maxValue.", error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, valid min and max but invalid value")]
    public void FailureCaseValidMinAndMaxButInvalidValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "invalid",
                minValue: "0",
                maxValue: "10",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(
            "Progress bar value, minValue, and maxValue must be valid numbers. "
                + "value: \"invalid\", minValue: \"0\", maxValue: \"10\"",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, min and max are percentages, invalid value")]
    public void FailureCaseMinAndMaxArePercentagesInvalidValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "invalid",
                minValue: "0%",
                maxValue: "100%",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(
            "Progress bar value, minValue, and maxValue must be valid numbers. "
                + "value: \"invalid\", minValue: \"0%\", maxValue: \"100%\"",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, invalid numbers")]
    public void FailureCaseInvalidNumbers()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "invalid",
                minValue: "invalid",
                maxValue: "invalid",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal(
            "Progress bar value, minValue, and maxValue must be valid numbers. "
                + "value: \"invalid\", minValue: \"invalid\", maxValue: \"invalid\"",
            error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, min >= max")]
    public void FailureCaseMinMax()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "5",
                minValue: "10",
                maxValue: "0",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("Progress bar minValue (10) must be less than maxValue (0)", error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, value out of range (number)")]
    public void FailureCaseValueOutOfRangeNumber()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "20",
                minValue: "0",
                maxValue: "10",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("Progress bar value (20) must be between minValue (0) and maxValue (10)", error.Message);
    }

    [DebugOnlyFact(DisplayName = "progressBar failure case, value out of range (percentage)")]
    public void FailureCaseValueOutOfRangePercentage()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "150%",
                minValue: "0",
                maxValue: "10",
                child: new SizedBox())));
        object? exception = tester.TakeException();
        Assert.IsAssignableFrom<FlutterError>(exception);
        var error = (FlutterError)exception!;
        Assert.Equal("Progress bar percentage value (150%) must be between 0% and 100%", error.Message);
    }

    [Fact(DisplayName = "progressBar success case, value is a valid number")]
    public void SuccessCaseValueIsAValidNumber()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "5",
                minValue: "0",
                maxValue: "10",
                child: new SizedBox())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "progressBar success case, value is a valid percentage")]
    public void SuccessCaseValueIsAValidPercentage()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.ProgressBar,
                value: "50%",
                minValue: "0",
                maxValue: "10",
                child: new SizedBox())));
        Assert.Null(tester.TakeException());
    }
}
