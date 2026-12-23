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

// Dart parity source: flutter/packages/flutter/test/widgets/lookup_boundary_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class LookupBoundaryUpstreamDartParityTests : UpstreamDartTestBase
{
    private Color _kBlue = new Color(0xFF0000FF);

    private Color _kRed = new Color(0xFFFF0000);

    [Fact(DisplayName = "LookupBoundary.dependOnInheritedWidgetOfExactType respects boundary")]
    public void RespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        InheritedWidget? containerThroughBoundary = null;
        InheritedWidget? containerStoppedAtBoundary = null;

        Key inheritedKey = new UniqueKey();

        tester.PumpWidget(new MyInheritedWidget(
            value: 2,
            key: inheritedKey,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                containerThroughBoundary = context.DependOnInheritedWidgetOfExactType<MyInheritedWidget>();
                containerStoppedAtBoundary = LookupBoundary.DependOnInheritedWidgetOfExactType<MyInheritedWidget>(
                    context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.Widget<Widget>(Find.ByKey(inheritedKey)), containerThroughBoundary);
        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.dependOnInheritedWidgetOfExactType ignores ancestor boundary")]
    public void IgnoresAncestorBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        InheritedWidget? inheritedWidget = null;

        Key inheritedKey = new UniqueKey();

        tester.PumpWidget(new LookupBoundary(child: new MyInheritedWidget(
            value: 2,
            key: inheritedKey,
            child: new Builder(builder: context =>
            {
                inheritedWidget = LookupBoundary.DependOnInheritedWidgetOfExactType<MyInheritedWidget>(context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.Widget<Widget>(Find.ByKey(inheritedKey)), inheritedWidget);
    }

    [Fact(DisplayName = "LookupBoundary.dependOnInheritedWidgetOfExactType finds widget before boundary")]
    public void FindsWidgetBeforeBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        InheritedWidget? containerThroughBoundary = null;
        InheritedWidget? containerStoppedAtBoundary = null;

        Key inheritedKey = new UniqueKey();

        tester.PumpWidget(new MyInheritedWidget(
            value: 2,
            child: new LookupBoundary(child: new MyInheritedWidget(
                key: inheritedKey,
                value: 1,
                child: new Builder(builder: context =>
                {
                    containerThroughBoundary = context.DependOnInheritedWidgetOfExactType<MyInheritedWidget>();
                    containerStoppedAtBoundary = LookupBoundary.DependOnInheritedWidgetOfExactType<MyInheritedWidget>(
                        context);
                    return SizedBox.Expand();
                })))));

        Assert.Equal(tester.Widget<Widget>(Find.ByKey(inheritedKey)), containerThroughBoundary);
        Assert.Equal(tester.Widget<Widget>(Find.ByKey(inheritedKey)), containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.dependOnInheritedWidgetOfExactType creates dependency")]
    public void CreatesDependency()
    {
        using FrameworkDartTester tester = CreateTester();
        MyInheritedWidget? inheritedWidget = null;

        Widget widgetTree = new DidChangeDependencySpy(
            onDidChangeDependencies: context => inheritedWidget =
                LookupBoundary.DependOnInheritedWidgetOfExactType<MyInheritedWidget>(
            context));

        tester.PumpWidget(new MyInheritedWidget(value: 1, child: widgetTree));
        Assert.Equal(1, inheritedWidget!.Value);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new MyInheritedWidget(value: 2, child: widgetTree));
        Assert.Equal(2, inheritedWidget!.Value);
        Assert.Equal(
            2,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName =
        "LookupBoundary.dependOnInheritedWidgetOfExactType causes didChangeDependencies to be called on "
        + "move even if dependency was not fulfilled due to boundary")]
    public void CausesDidChangeDependenciesToBeCalledOnMoveEvenIfDependencyWasNotFulfilledDueToB()
    {
        using FrameworkDartTester tester = CreateTester();
        MyInheritedWidget? inheritedWidget = null;
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new DidChangeDependencySpy(
            key: globalKey,
            onDidChangeDependencies: context => inheritedWidget =
                LookupBoundary.DependOnInheritedWidgetOfExactType<MyInheritedWidget>(
                context));

        tester.PumpWidget(new MyInheritedWidget(value: 1, child: new LookupBoundary(child: widgetTree)));
        Assert.Null(inheritedWidget);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Value of inherited widget changes, but there should be no dependency due to boundary.
        tester.PumpWidget(new MyInheritedWidget(value: 2, child: new LookupBoundary(child: widgetTree)));
        Assert.Null(inheritedWidget);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Widget is moved, didChangeDependencies is called, but dependency is still not found due to boundary.
        tester.PumpWidget(new SizedBox(child: new MyInheritedWidget(
            value: 2,
            child: new LookupBoundary(child: widgetTree))));
        Assert.Null(inheritedWidget);
        Assert.Equal(
            2,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new SizedBox(child: new MyInheritedWidget(
            value: 2,
            child: new LookupBoundary(child: new MyInheritedWidget(value: 4, child: widgetTree)))));
        Assert.Equal(4, inheritedWidget!.Value);
        Assert.Equal(
            3,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName =
        "LookupBoundary.dependOnInheritedWidgetOfExactType causes didChangeDependencies to be called on "
        + "move even if dependency was non-existent")]
    public void CausesDidChangeDependenciesToBeCalledOnMoveEvenIfDependencyWasNonExistent()
    {
        using FrameworkDartTester tester = CreateTester();
        MyInheritedWidget? inheritedWidget = null;
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new DidChangeDependencySpy(
            key: globalKey,
            onDidChangeDependencies: context => inheritedWidget =
                LookupBoundary.DependOnInheritedWidgetOfExactType<MyInheritedWidget>(
                context));

        tester.PumpWidget(widgetTree);
        Assert.Null(inheritedWidget);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Widget moved, didChangeDependencies must be called.
        tester.PumpWidget(new SizedBox(child: widgetTree));
        Assert.Null(inheritedWidget);
        Assert.Equal(
            2,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Widget moved, didChangeDependencies must be called.
        tester.PumpWidget(new MyInheritedWidget(value: 6, child: new SizedBox(child: widgetTree)));
        Assert.Equal(6, inheritedWidget!.Value);
        Assert.Equal(
            3,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName = "LookupBoundary.getElementForInheritedWidgetOfExactType respects boundary")]
    public void LookupBoundaryGetElementForInheritedWidgetOfExactTypeRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        InheritedElement? containerThroughBoundary = null;
        InheritedElement? containerStoppedAtBoundary = null;

        Key inheritedKey = new UniqueKey();

        tester.PumpWidget(new MyInheritedWidget(
            value: 2,
            key: inheritedKey,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                containerThroughBoundary = context.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>();
                containerStoppedAtBoundary = LookupBoundary.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>(
                    context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.Element(Find.ByKey(inheritedKey)), containerThroughBoundary);
        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.getElementForInheritedWidgetOfExactType ignores ancestor boundary")]
    public void LookupBoundaryGetElementForInheritedWidgetOfExactTypeIgnoresAncestorBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        InheritedElement? inheritedWidget = null;

        Key inheritedKey = new UniqueKey();

        tester.PumpWidget(new LookupBoundary(child: new MyInheritedWidget(
            value: 2,
            key: inheritedKey,
            child: new Builder(builder: context =>
            {
                inheritedWidget = LookupBoundary.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>(context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.Element(Find.ByKey(inheritedKey)), inheritedWidget);
    }

    [Fact(DisplayName = "LookupBoundary.getElementForInheritedWidgetOfExactType finds widget before boundary")]
    public void LookupBoundaryGetElementForInheritedWidgetOfExactTypeFindsWidgetBeforeBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        InheritedElement? containerThroughBoundary = null;
        InheritedElement? containerStoppedAtBoundary = null;

        Key inheritedKey = new UniqueKey();

        tester.PumpWidget(new MyInheritedWidget(
            value: 2,
            child: new LookupBoundary(child: new MyInheritedWidget(
                key: inheritedKey,
                value: 1,
                child: new Builder(builder: context =>
                {
                    containerThroughBoundary = context.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>();
                    containerStoppedAtBoundary =
                        LookupBoundary.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>(
                        context);
                    return SizedBox.Expand();
                })))));

        Assert.Equal(tester.Element(Find.ByKey(inheritedKey)), containerThroughBoundary);
        Assert.Equal(tester.Element(Find.ByKey(inheritedKey)), containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.getElementForInheritedWidgetOfExactType does not creates dependency")]
    public void DoesNotCreatesDependency()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widgetTree = new DidChangeDependencySpy(
            onDidChangeDependencies: context =>
                LookupBoundary.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>(
            context));

        tester.PumpWidget(new MyInheritedWidget(value: 1, child: widgetTree));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new MyInheritedWidget(value: 2, child: widgetTree));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName =
        "LookupBoundary.getElementForInheritedWidgetOfExactType does not cause didChangeDependencies to be "
        + "called on move when found")]
    public void DoesNotCauseDidChangeDependenciesToBeCalledOnMoveWhenFound()
    {
        using FrameworkDartTester tester = CreateTester();
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new DidChangeDependencySpy(
            key: globalKey,
            onDidChangeDependencies: context =>
                LookupBoundary.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>(
                context));

        tester.PumpWidget(new MyInheritedWidget(value: 1, child: new LookupBoundary(child: widgetTree)));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Value of inherited widget changes, but there should be no dependency due to boundary.
        tester.PumpWidget(new MyInheritedWidget(value: 2, child: new LookupBoundary(child: widgetTree)));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Widget is moved, didChangeDependencies is called, but dependency is still not found due to boundary.
        tester.PumpWidget(new SizedBox(child: new MyInheritedWidget(
            value: 2,
            child: new LookupBoundary(child: widgetTree))));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new SizedBox(child: new MyInheritedWidget(
            value: 2,
            child: new LookupBoundary(child: new MyInheritedWidget(value: 4, child: widgetTree)))));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName =
        "LookupBoundary.getElementForInheritedWidgetOfExactType does not cause didChangeDependencies to be "
        + "called on move when nothing was found")]
    public void DoesNotCauseDidChangeDependenciesToBeCalledOnMoveWhenNothingWasFound()
    {
        using FrameworkDartTester tester = CreateTester();
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new DidChangeDependencySpy(
            key: globalKey,
            onDidChangeDependencies: context =>
                LookupBoundary.GetElementForInheritedWidgetOfExactType<MyInheritedWidget>(
                context));

        tester.PumpWidget(widgetTree);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Widget moved, didChangeDependencies must be called.
        tester.PumpWidget(new SizedBox(child: widgetTree));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        // Widget moved, didChangeDependencies must be called.
        tester.PumpWidget(new MyInheritedWidget(value: 6, child: new SizedBox(child: widgetTree)));
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorWidgetOfExactType respects boundary")]
    public void LookupBoundaryFindAncestorWidgetOfExactTypeRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget? containerThroughBoundary = null;
        Widget? containerStoppedAtBoundary = null;
        Widget? boundaryThroughBoundary = null;
        Widget? boundaryStoppedAtBoundary = null;

        Key containerKey = new UniqueKey();
        Key boundaryKey = new UniqueKey();

        tester.PumpWidget(new Container(
            key: containerKey,
            child: new LookupBoundary(
                key: boundaryKey,
                child: new Builder(builder: context =>
                {
                    containerThroughBoundary = context.FindAncestorWidgetOfExactType<Container>();
                    containerStoppedAtBoundary = LookupBoundary.FindAncestorWidgetOfExactType<Container>(context);
                    boundaryThroughBoundary = context.FindAncestorWidgetOfExactType<LookupBoundary>();
                    boundaryStoppedAtBoundary = LookupBoundary.FindAncestorWidgetOfExactType<LookupBoundary>(context);
                    return SizedBox.Expand();
                }))));

        Assert.Equal(tester.Widget<Widget>(Find.ByKey(containerKey)), containerThroughBoundary);
        Assert.Null(containerStoppedAtBoundary);
        Assert.Equal(tester.Widget<Widget>(Find.ByKey(boundaryKey)), boundaryThroughBoundary);
        Assert.Equal(tester.Widget<Widget>(Find.ByKey(boundaryKey)), boundaryStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorWidgetOfExactType finds right widget before boundary")]
    public void FindsRightWidgetBeforeBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget? containerThroughBoundary = null;
        Widget? containerStoppedAtBoundary = null;

        Key outerContainerKey = new UniqueKey();
        Key innerContainerKey = new UniqueKey();

        tester.PumpWidget(new Container(
            key: outerContainerKey,
            child: new LookupBoundary(child: new Container(
                padding: EdgeInsets.All(10.0),
                color: _kBlue,
                child: new Container(
                    key: innerContainerKey,
                    child: new Builder(builder: context =>
                    {
                        containerThroughBoundary = context.FindAncestorWidgetOfExactType<Container>();
                        containerStoppedAtBoundary = LookupBoundary.FindAncestorWidgetOfExactType<Container>(context);
                        return SizedBox.Expand();
                    }))))));

        Assert.Equal(tester.Widget<Widget>(Find.ByKey(innerContainerKey)), containerThroughBoundary);
        Assert.Equal(tester.Widget<Widget>(Find.ByKey(innerContainerKey)), containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorWidgetOfExactType works if nothing is found")]
    public void WorksIfNothingIsFound()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget? containerStoppedAtBoundary = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            containerStoppedAtBoundary = LookupBoundary.FindAncestorWidgetOfExactType<Container>(context);
            return SizedBox.Expand();
        }));

        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorWidgetOfExactType does not establish a dependency")]
    public void DoesNotEstablishADependency()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget? containerThroughBoundary = null;
        Widget? containerStoppedAtBoundary = null;
        Widget? containerStoppedAtBoundaryUnfulfilled = null;

        Key innerContainerKey = new UniqueKey();
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new LookupBoundary(child: new Container(
            key: innerContainerKey,
            child: new DidChangeDependencySpy(
                key: globalKey,
                onDidChangeDependencies: context =>
                {
                    containerThroughBoundary = context.FindAncestorWidgetOfExactType<Container>();
                    containerStoppedAtBoundary = LookupBoundary.FindAncestorWidgetOfExactType<Container>(context);
                    containerStoppedAtBoundaryUnfulfilled = LookupBoundary.FindAncestorWidgetOfExactType<Wrap>(
                        context);
                })));

        tester.PumpWidget(widgetTree);

        Assert.Equal(tester.Widget<Widget>(Find.ByKey(innerContainerKey)), containerThroughBoundary);
        Assert.Equal(tester.Widget<Widget>(Find.ByKey(innerContainerKey)), containerStoppedAtBoundary);
        Assert.Null(containerStoppedAtBoundaryUnfulfilled);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new SizedBox(child: widgetTree));

        // Tree restructuring above would have called didChangeDependencies if dependency had been established.
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorStateOfType respects boundary")]
    public void LookupBoundaryFindAncestorStateOfTypeRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerThroughBoundary = null;
        State? containerStoppedAtBoundary = null;

        Key containerKey = new UniqueKey();

        tester.PumpWidget(new MyStatefulContainer(
            key: containerKey,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                containerThroughBoundary = context.FindAncestorStateOfType<MyStatefulContainerState>();
                containerStoppedAtBoundary = LookupBoundary.FindAncestorStateOfType<MyStatefulContainerState>(context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.State<State>(Find.ByKey(containerKey)), containerThroughBoundary);
        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorStateOfType finds right widget before boundary")]
    public void LookupBoundaryFindAncestorStateOfTypeFindsRightWidgetBeforeBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerThroughBoundary = null;
        State? containerStoppedAtBoundary = null;

        Key outerContainerKey = new UniqueKey();
        Key innerContainerKey = new UniqueKey();

        tester.PumpWidget(new MyStatefulContainer(
            key: outerContainerKey,
            child: new LookupBoundary(child: new MyStatefulContainer(child: new MyStatefulContainer(
                key: innerContainerKey,
                child: new Builder(builder: context =>
                {
                    containerThroughBoundary = context.FindAncestorStateOfType<MyStatefulContainerState>();
                    containerStoppedAtBoundary = LookupBoundary.FindAncestorStateOfType<MyStatefulContainerState>(
                        context);
                    return SizedBox.Expand();
                }))))));

        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerThroughBoundary);
        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorStateOfType works if nothing is found")]
    public void LookupBoundaryFindAncestorStateOfTypeWorksIfNothingIsFound()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerStoppedAtBoundary = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            containerStoppedAtBoundary = LookupBoundary.FindAncestorStateOfType<MyStatefulContainerState>(context);
            return SizedBox.Expand();
        }));

        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorStateOfType does not establish a dependency")]
    public void LookupBoundaryFindAncestorStateOfTypeDoesNotEstablishADependency()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerThroughBoundary = null;
        State? containerStoppedAtBoundary = null;
        State? containerStoppedAtBoundaryUnfulfilled = null;

        Key innerContainerKey = new UniqueKey();
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new LookupBoundary(child: new MyStatefulContainer(
            key: innerContainerKey,
            child: new DidChangeDependencySpy(
                key: globalKey,
                onDidChangeDependencies: context =>
                {
                    containerThroughBoundary = context.FindAncestorStateOfType<MyStatefulContainerState>();
                    containerStoppedAtBoundary = LookupBoundary.FindAncestorStateOfType<MyStatefulContainerState>(
                        context);
                    containerStoppedAtBoundaryUnfulfilled =
                        LookupBoundary.FindAncestorStateOfType<MyOtherStatefulContainerState>(
                        context);
                })));

        tester.PumpWidget(widgetTree);

        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerThroughBoundary);
        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerStoppedAtBoundary);
        Assert.Null(containerStoppedAtBoundaryUnfulfilled);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new SizedBox(child: widgetTree));

        // Tree restructuring above would have called didChangeDependencies if dependency had been established.
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName = "LookupBoundary.findRootAncestorStateOfType respects boundary")]
    public void LookupBoundaryFindRootAncestorStateOfTypeRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerThroughBoundary = null;
        State? containerStoppedAtBoundary = null;

        Key containerKey = new UniqueKey();

        tester.PumpWidget(new MyStatefulContainer(
            key: containerKey,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                containerThroughBoundary = context.FindRootAncestorStateOfType<MyStatefulContainerState>();
                containerStoppedAtBoundary = LookupBoundary.FindRootAncestorStateOfType<MyStatefulContainerState>(
                    context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.State<State>(Find.ByKey(containerKey)), containerThroughBoundary);
        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findRootAncestorStateOfType finds right widget before boundary")]
    public void LookupBoundaryFindRootAncestorStateOfTypeFindsRightWidgetBeforeBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerThroughBoundary = null;
        State? containerStoppedAtBoundary = null;

        Key outerContainerKey = new UniqueKey();
        Key innerContainerKey = new UniqueKey();

        tester.PumpWidget(new MyStatefulContainer(
            key: outerContainerKey,
            child: new LookupBoundary(child: new MyStatefulContainer(
                key: innerContainerKey,
                child: new MyStatefulContainer(child: new Builder(builder: context =>
                {
                    containerThroughBoundary = context.FindRootAncestorStateOfType<MyStatefulContainerState>();
                    containerStoppedAtBoundary = LookupBoundary.FindRootAncestorStateOfType<MyStatefulContainerState>(
                        context);
                    return SizedBox.Expand();
                }))))));

        Assert.Equal(tester.State<State>(Find.ByKey(outerContainerKey)), containerThroughBoundary);
        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findRootAncestorStateOfType works if nothing is found")]
    public void LookupBoundaryFindRootAncestorStateOfTypeWorksIfNothingIsFound()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerStoppedAtBoundary = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            containerStoppedAtBoundary = LookupBoundary.FindRootAncestorStateOfType<MyStatefulContainerState>(context);
            return SizedBox.Expand();
        }));

        Assert.Null(containerStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findRootAncestorStateOfType does not establish a dependency")]
    public void LookupBoundaryFindRootAncestorStateOfTypeDoesNotEstablishADependency()
    {
        using FrameworkDartTester tester = CreateTester();
        State? containerThroughBoundary = null;
        State? containerStoppedAtBoundary = null;
        State? containerStoppedAtBoundaryUnfulfilled = null;

        Key innerContainerKey = new UniqueKey();
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new LookupBoundary(child: new MyStatefulContainer(
            key: innerContainerKey,
            child: new DidChangeDependencySpy(
                key: globalKey,
                onDidChangeDependencies: context =>
                {
                    containerThroughBoundary = context.FindRootAncestorStateOfType<MyStatefulContainerState>();
                    containerStoppedAtBoundary = LookupBoundary.FindRootAncestorStateOfType<MyStatefulContainerState>(
                        context);
                    containerStoppedAtBoundaryUnfulfilled =
                        LookupBoundary.FindRootAncestorStateOfType<MyOtherStatefulContainerState>(
                        context);
                })));

        tester.PumpWidget(widgetTree);

        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerThroughBoundary);
        Assert.Equal(tester.State<State>(Find.ByKey(innerContainerKey)), containerStoppedAtBoundary);
        Assert.Null(containerStoppedAtBoundaryUnfulfilled);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new SizedBox(child: widgetTree));

        // Tree restructuring above would have called didChangeDependencies if dependency had been established.
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorRenderObjectOfType respects boundary")]
    public void LookupBoundaryFindAncestorRenderObjectOfTypeRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderPadding? paddingThroughBoundary = null;
        RenderPadding? passingStoppedAtBoundary = null;

        Key paddingKey = new UniqueKey();

        tester.PumpWidget(new Padding(
            insets: EdgeInsets.Zero,
            key: paddingKey,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                paddingThroughBoundary = context.FindAncestorRenderObjectOfType<RenderPadding>();
                passingStoppedAtBoundary = LookupBoundary.FindAncestorRenderObjectOfType<RenderPadding>(context);
                return SizedBox.Expand();
            }))));

        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByKey(paddingKey)), paddingThroughBoundary);
        Assert.Null(passingStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorRenderObjectOfType finds right widget before boundary")]
    public void LookupBoundaryFindAncestorRenderObjectOfTypeFindsRightWidgetBeforeBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderPadding? paddingThroughBoundary = null;
        RenderPadding? paddingStoppedAtBoundary = null;

        Key outerPaddingKey = new UniqueKey();
        Key innerPaddingKey = new UniqueKey();

        tester.PumpWidget(new Padding(
            insets: EdgeInsets.Zero,
            key: outerPaddingKey,
            child: new LookupBoundary(child: new Padding(
                insets: EdgeInsets.Zero,
                child: new Padding(
                    insets: EdgeInsets.Zero,
                    key: innerPaddingKey,
                    child: new Builder(builder: context =>
                    {
                        paddingThroughBoundary = context.FindAncestorRenderObjectOfType<RenderPadding>();
                        paddingStoppedAtBoundary = LookupBoundary.FindAncestorRenderObjectOfType<RenderPadding>(
                            context);
                        return SizedBox.Expand();
                    }))))));

        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByKey(innerPaddingKey)), paddingThroughBoundary);
        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByKey(innerPaddingKey)), paddingStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorRenderObjectOfType works if nothing is found")]
    public void LookupBoundaryFindAncestorRenderObjectOfTypeWorksIfNothingIsFound()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderPadding? paddingStoppedAtBoundary = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            paddingStoppedAtBoundary = LookupBoundary.FindAncestorRenderObjectOfType<RenderPadding>(context);
            return SizedBox.Expand();
        }));

        Assert.Null(paddingStoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.findAncestorRenderObjectOfType does not establish a dependency")]
    public void LookupBoundaryFindAncestorRenderObjectOfTypeDoesNotEstablishADependency()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderPadding? paddingThroughBoundary = null;
        RenderPadding? paddingStoppedAtBoundary = null;
        RenderWrap? wrapStoppedAtBoundaryUnfulfilled = null;

        Key innerPaddingKey = new UniqueKey();
        Key globalKey = new LabeledGlobalKey<State>(null);

        Widget widgetTree = new LookupBoundary(child: new Padding(
            insets: EdgeInsets.Zero,
            key: innerPaddingKey,
            child: new DidChangeDependencySpy(
                key: globalKey,
                onDidChangeDependencies: context =>
                {
                    paddingThroughBoundary = context.FindAncestorRenderObjectOfType<RenderPadding>();
                    paddingStoppedAtBoundary = LookupBoundary.FindAncestorRenderObjectOfType<RenderPadding>(context);
                    wrapStoppedAtBoundaryUnfulfilled = LookupBoundary.FindAncestorRenderObjectOfType<RenderWrap>(
                        context);
                })));

        tester.PumpWidget(widgetTree);

        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByKey(innerPaddingKey)), paddingThroughBoundary);
        Assert.Equal(tester.RenderObject<RenderObject>(Find.ByKey(innerPaddingKey)), paddingStoppedAtBoundary);
        Assert.Null(wrapStoppedAtBoundaryUnfulfilled);
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);

        tester.PumpWidget(new SizedBox(child: widgetTree));

        // Tree restructuring above would have called didChangeDependencies if dependency had been established.
        Assert.Equal(
            1,
            tester.State<DidChangeDependencySpyState>(Find.ByType<DidChangeDependencySpy>())
                .DidChangeDependenciesCount);
    }

    [Fact(DisplayName = "LookupBoundary.visitAncestorElements respects boundary")]
    public void LookupBoundaryVisitAncestorElementsRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        List<Element> throughBoundary = [];
        List<Element> stoppedAtBoundary = [];
        List<Element> stoppedAtBoundaryTerminatedEarly = [];

        Key level0 = new UniqueKey();
        Key level1 = new UniqueKey();
        Key level2 = new UniqueKey();
        Key level3 = new UniqueKey();
        Key level4 = new UniqueKey();

        tester.PumpWidget(new Container(
            key: level0,
            child: new Container(
                key: level1,
                child: new LookupBoundary(
                    key: level2,
                    child: new Container(
                        key: level3,
                        child: new Container(
                            key: level4,
                            child: new Builder(builder: context =>
                            {
                                context.VisitAncestorElements(element =>
                                {
                                    throughBoundary.Add(element);
                                    return element.Widget.Key != level0;
                                });
                                LookupBoundary.VisitAncestorElements(
                                    context,
                                    element =>
                                    {
                                        stoppedAtBoundary.Add(element);
                                        return element.Widget.Key != level0;
                                    });
                                LookupBoundary.VisitAncestorElements(
                                    context,
                                    element =>
                                    {
                                        stoppedAtBoundaryTerminatedEarly.Add(element);
                                        return element.Widget.Key != level3;
                                    });
                                return new SizedBox();
                            })))))));

        Assert.Equal(
            (Element[])
            [
                tester.Element(Find.ByKey(level4)),
                tester.Element(Find.ByKey(level3)),
                tester.Element(Find.ByKey(level2)),
                tester.Element(Find.ByKey(level1)),
                tester.Element(Find.ByKey(level0)),
            ],
            throughBoundary);

        Assert.Equal(
            (Element[])
            [
                tester.Element(Find.ByKey(level4)),
                tester.Element(Find.ByKey(level3)),
                tester.Element(Find.ByKey(level2)),
            ],
            stoppedAtBoundary);

        Assert.Equal(
            (Element[])[tester.Element(Find.ByKey(level4)), tester.Element(Find.ByKey(level3))],
            stoppedAtBoundaryTerminatedEarly);
    }

    [Fact(DisplayName = "LookupBoundary.visitChildElements respects boundary")]
    public void LookupBoundaryVisitChildElementsRespectsBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        Key root = new UniqueKey();
        Key child1 = new UniqueKey();
        Key child2 = new UniqueKey();
        Key child3 = new UniqueKey();

        tester.PumpWidget(new Column(
            key: root,
            children:
            [
                new LookupBoundary(key: child1, child: new Container()),
                new Container(key: child2, child: new LookupBoundary(child: new Container())),
                new Container(key: child3),
            ]));

        List<Element> throughBoundary = [];
        List<Element> stoppedAtBoundary = [];

        BuildContext context = tester.Element(Find.ByKey(root));

        context.VisitChildElements(element => throughBoundary.Add(element));
        LookupBoundary.VisitChildElements(context, element => stoppedAtBoundary.Add(element));

        Assert.Equal(
            (Element[])
            [
                tester.Element(Find.ByKey(child1)),
                tester.Element(Find.ByKey(child2)),
                tester.Element(Find.ByKey(child3)),
            ],
            throughBoundary);

        Assert.Equal(
            (Element[])[tester.Element(Find.ByKey(child2)), tester.Element(Find.ByKey(child3))],
            stoppedAtBoundary);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorWidgetOfExactType is hiding")]
    public void IsHiding()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Container(
            padding: EdgeInsets.All(10.0),
            color: _kBlue,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                isHidden = LookupBoundary.DebugIsHidingAncestorWidgetOfExactType<Container>(context);
                return new Container();
            }))));
        Assert.True(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorWidgetOfExactType is not hiding entity within boundary")]
    public void IsNotHidingEntityWithinBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Container(
            padding: EdgeInsets.All(10.0),
            color: _kBlue,
            child: new LookupBoundary(child: new Container(
                padding: EdgeInsets.All(10.0),
                color: _kRed,
                child: new Builder(builder: context =>
                {
                    isHidden = LookupBoundary.DebugIsHidingAncestorWidgetOfExactType<Container>(context);
                    return new Container();
                })))));
        Assert.False(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorWidgetOfExactType is not hiding if no boundary exists")]
    public void IsNotHidingIfNoBoundaryExists()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Container(
            padding: EdgeInsets.All(10.0),
            color: _kBlue,
            child: new Builder(builder: context =>
            {
                isHidden = LookupBoundary.DebugIsHidingAncestorWidgetOfExactType<Container>(context);
                return new Container();
            })));
        Assert.False(isHidden);
    }

    [Fact(DisplayName =
        "LookupBoundary.debugIsHidingAncestorWidgetOfExactType is not hiding if no boundary and no entity exists")]
    public void IsNotHidingIfNoBoundaryAndNoEntityExists()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Builder(builder: context =>
        {
            isHidden = LookupBoundary.DebugIsHidingAncestorWidgetOfExactType<Container>(context);
            return new Container();
        }));
        Assert.False(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorStateOfType is hiding")]
    public void LookupBoundaryDebugIsHidingAncestorStateOfTypeIsHiding()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new MyStatefulContainer(child: new LookupBoundary(child: new Builder(builder: context =>
        {
            isHidden = LookupBoundary.DebugIsHidingAncestorStateOfType<MyStatefulContainerState>(context);
            return new Container();
        }))));
        Assert.True(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorStateOfType is not hiding entity within boundary")]
    public void LookupBoundaryDebugIsHidingAncestorStateOfTypeIsNotHidingEntityWithinBoundary()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new MyStatefulContainer(
            child: new LookupBoundary(child: new MyStatefulContainer(child: new Builder(builder: context =>
        {
            isHidden = LookupBoundary.DebugIsHidingAncestorStateOfType<MyStatefulContainerState>(context);
            return new Container();
        })))));
        Assert.False(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorStateOfType is not hiding if no boundary exists")]
    public void LookupBoundaryDebugIsHidingAncestorStateOfTypeIsNotHidingIfNoBoundaryExists()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new MyStatefulContainer(child: new Builder(builder: context =>
        {
            isHidden = LookupBoundary.DebugIsHidingAncestorStateOfType<MyStatefulContainerState>(context);
            return new Container();
        })));
        Assert.False(isHidden);
    }

    [Fact(DisplayName =
        "LookupBoundary.debugIsHidingAncestorStateOfType is not hiding if no boundary and no entity exists")]
    public void LookupBoundaryDebugIsHidingAncestorStateOfTypeIsNotHidingIfNoBoundaryAndNoEntity()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Builder(builder: context =>
        {
            isHidden = LookupBoundary.DebugIsHidingAncestorStateOfType<MyStatefulContainerState>(context);
            return new Container();
        }));
        Assert.False(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorRenderObjectOfType is hiding")]
    public void LookupBoundaryDebugIsHidingAncestorRenderObjectOfTypeIsHiding()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Padding(
            insets: EdgeInsets.Zero,
            child: new LookupBoundary(child: new Builder(builder: context =>
            {
                isHidden = LookupBoundary.DebugIsHidingAncestorRenderObjectOfType<RenderPadding>(context);
                return new Container();
            }))));
        Assert.True(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorRenderObjectOfType is not hiding entity within boundary")]
    public void LookupBoundaryDebugIsHidingAncestorRenderObjectOfTypeIsNotHidingEntityWithinBoun()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Padding(
            insets: EdgeInsets.Zero,
            child: new LookupBoundary(child: new Padding(
                insets: EdgeInsets.Zero,
                child: new Builder(builder: context =>
                {
                    isHidden = LookupBoundary.DebugIsHidingAncestorRenderObjectOfType<RenderPadding>(context);
                    return new Container();
                })))));
        Assert.False(isHidden);
    }

    [Fact(DisplayName = "LookupBoundary.debugIsHidingAncestorRenderObjectOfType is not hiding if no boundary exists")]
    public void LookupBoundaryDebugIsHidingAncestorRenderObjectOfTypeIsNotHidingIfNoBoundaryExis()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Padding(
            insets: EdgeInsets.Zero,
            child: new Builder(builder: context =>
            {
                isHidden = LookupBoundary.DebugIsHidingAncestorRenderObjectOfType<RenderPadding>(context);
                return new Container();
            })));
        Assert.False(isHidden);
    }

    [Fact(DisplayName =
        "LookupBoundary.debugIsHidingAncestorRenderObjectOfType is not hiding if no boundary and no entity exists")]
    public void LookupBoundaryDebugIsHidingAncestorRenderObjectOfTypeIsNotHidingIfNoBoundaryAndN()
    {
        using FrameworkDartTester tester = CreateTester();
        bool? isHidden = null;
        tester.PumpWidget(new Builder(builder: context =>
        {
            isHidden = LookupBoundary.DebugIsHidingAncestorRenderObjectOfType<RenderPadding>(context);
            return new Container();
        }));
        Assert.False(isHidden);
    }

    private sealed class MyStatefulContainer : StatefulWidget
    {
        public Widget Child { get; }

        public MyStatefulContainer(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new MyStatefulContainerState();
    }

    private sealed class MyStatefulContainerState : State<MyStatefulContainer>
    {
        public override Widget Build(BuildContext context)
        {
            return Widget.Child;
        }
    }

    private sealed class MyOtherStatefulContainerState : State<MyStatefulContainer>
    {
        public override Widget Build(BuildContext context)
        {
            return Widget.Child;
        }
    }

    private sealed class MyInheritedWidget : InheritedWidget
    {
        public int Value { get; }

        public MyInheritedWidget(int value, Widget child, Key? key = null) : base(key: key, child: child)
        {
            Value = value;
        }

        public override bool UpdateShouldNotify(InheritedWidget oldWidget) =>
            ((MyInheritedWidget)oldWidget).Value != Value;
    }

    private sealed class DidChangeDependencySpy : StatefulWidget
    {
        public Action<BuildContext> OnDidChangeDependencies { get; }

        public DidChangeDependencySpy(Action<BuildContext> onDidChangeDependencies, Key? key = null) : base(key: key)
        {
            OnDidChangeDependencies = onDidChangeDependencies;
        }

        public override State CreateState() => new DidChangeDependencySpyState();
    }

    private sealed class DidChangeDependencySpyState : State<DidChangeDependencySpy>
    {
        public int DidChangeDependenciesCount { get; set; } = 0;

        public override void DidChangeDependencies()
        {
            base.DidChangeDependencies();
            DidChangeDependenciesCount += 1;
            Widget.OnDidChangeDependencies(Context);
        }

        public override Widget Build(BuildContext context)
        {
            return new Container();
        }
    }
}
