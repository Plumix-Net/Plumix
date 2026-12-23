using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/selection_container_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SelectionContainerUpstreamDartParityTests
{
    private static void PumpContainer(FrameworkDartTester tester, Widget child)
    {
        tester.PumpWidget(new TestWidgetsApp(home: child));
    }

    [Fact(DisplayName = "updates its registrar and delegate based on the number of selectables")]
    public void UpdatesItsRegistrarAndDelegateBasedOnTheNumberOfSelectables()
    {
        using var tester = new FrameworkDartTester();
        var registrar = new TestSelectionRegistrar();
        var @delegate = new TestContainerDelegate();
        tester.AddTearDown(() => @delegate.Dispose());

        PumpContainer(
            tester,
            new SelectionContainer(
                registrar: registrar,
                @delegate: @delegate,
                child: new Column(
                    children:
                    [
                        new Text("column1", textDirection: TextDirection.Ltr),
                        new Text("column2", textDirection: TextDirection.Ltr),
                        new Text("column3", textDirection: TextDirection.Ltr),
                    ])));
        tester.PumpAndSettle();
        Assert.Equal(1, registrar.Selectables.Count);
        Assert.Equal(3, @delegate.Selectables.Count);
    }

    [Fact(DisplayName = "disabled container")]
    public void DisabledContainer()
    {
        using var tester = new FrameworkDartTester();
        var registrar = new TestSelectionRegistrar();
        var @delegate = new TestContainerDelegate();
        tester.AddTearDown(() => @delegate.Dispose());

        PumpContainer(
            tester,
            new SelectionContainer(
                registrar: registrar,
                @delegate: @delegate,
                child: SelectionContainer.Disabled(child: new Column(
                    children:
                    [
                        new Text("column1", textDirection: TextDirection.Ltr),
                        new Text("column2", textDirection: TextDirection.Ltr),
                        new Text("column3", textDirection: TextDirection.Ltr),
                    ]))));
        Assert.Equal(0, registrar.Selectables.Count);
        Assert.Equal(0, @delegate.Selectables.Count);
    }

    [Fact(DisplayName = "Swapping out container delegate does not crash")]
    public void SwappingOutContainerDelegateDoesNotCrash()
    {
        using var tester = new FrameworkDartTester();
        var registrar = new TestSelectionRegistrar();
        var @delegate = new TestContainerDelegate();
        tester.AddTearDown(() => @delegate.Dispose());
        var childDelegate = new TestContainerDelegate();
        tester.AddTearDown(() => childDelegate.Dispose());

        PumpContainer(
            tester,
            new SelectionContainer(
                registrar: registrar,
                @delegate: @delegate,
                child: new Builder(builder: context => new SelectionContainer(
                    registrar: SelectionContainer.MaybeOf(context),
                    @delegate: childDelegate,
                    child: new Text("dummy")))));
        tester.PumpAndSettle();
        Assert.Equal(1, registrar.Selectables.Count);
        Assert.True(@delegate.Value.HasContent);

        var newDelegate = new TestContainerDelegate();
        tester.AddTearDown(() => newDelegate.Dispose());

        PumpContainer(
            tester,
            new SelectionContainer(
                registrar: registrar,
                @delegate: @delegate,
                child: new Builder(builder: context => new SelectionContainer(
                    registrar: SelectionContainer.MaybeOf(context),
                    @delegate: newDelegate,
                    child: new Text("dummy")))));
        tester.PumpAndSettle();
        Assert.Equal(1, registrar.Selectables.Count);
        Assert.True(@delegate.Value.HasContent);
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Can update within one frame")]
    public void CanUpdateWithinOneFrame()
    {
        using var tester = new FrameworkDartTester();
        var registrar = new TestSelectionRegistrar();
        var @delegate = new TestContainerDelegate();
        tester.AddTearDown(() => @delegate.Dispose());
        var childDelegate = new TestContainerDelegate();
        tester.AddTearDown(() => childDelegate.Dispose());

        PumpContainer(
            tester,
            new SelectionContainer(
                registrar: registrar,
                @delegate: @delegate,
                child: new Builder(builder: context => new SelectionContainer(
                    registrar: SelectionContainer.MaybeOf(context),
                    @delegate: childDelegate,
                    child: new Text("dummy")))));
        tester.Pump();
        // Should finish update after flushing the micro tasks.
        tester.Idle();
        Assert.Equal(1, registrar.Selectables.Count);
        Assert.True(@delegate.Value.HasContent);
    }

    [Fact(DisplayName = "selection container registers itself if there is a selectable child")]
    public void SelectionContainerRegistersItselfIfThereIsASelectableChild()
    {
        using var tester = new FrameworkDartTester();
        var registrar = new TestSelectionRegistrar();
        var @delegate = new TestContainerDelegate();
        tester.AddTearDown(() => @delegate.Dispose());

        PumpContainer(tester, new SelectionContainer(registrar: registrar, @delegate: @delegate, child: new Column()));
        Assert.Equal(0, registrar.Selectables.Count);

        PumpContainer(
            tester,
            new SelectionContainer(
                registrar: registrar,
                @delegate: @delegate,
                child: new Column(children: [new Text("column1", textDirection: TextDirection.Ltr)])));
        tester.PumpAndSettle();
        Assert.Equal(1, registrar.Selectables.Count);

        PumpContainer(tester, new SelectionContainer(registrar: registrar, @delegate: @delegate, child: new Column()));
        tester.PumpAndSettle();
        Assert.Equal(0, registrar.Selectables.Count);
    }

    [Fact(DisplayName = "selection container gets registrar from context if not provided")]
    public void SelectionContainerGetsRegistrarFromContextIfNotProvided()
    {
        using var tester = new FrameworkDartTester();
        var registrar = new TestSelectionRegistrar();
        var @delegate = new TestContainerDelegate();
        tester.AddTearDown(() => @delegate.Dispose());

        PumpContainer(
            tester,
            new SelectionRegistrarScope(
                registrar: registrar,
                child: new SelectionContainer(
                    @delegate: @delegate,
                    child: new Column(children: [new Text("column1", textDirection: TextDirection.Ltr)]))));
        tester.PumpAndSettle();
        Assert.Equal(1, registrar.Selectables.Count);
    }

    private sealed class TestContainerDelegate : MultiSelectableSelectionContainerDelegate
    {
        protected override SelectionResult DispatchSelectionEventToChild(
            ISelectable selectable,
            SelectionEvent @event)
        {
            throw new NotImplementedException();
        }

        protected override void EnsureChildUpdated(ISelectable selectable)
        {
            throw new NotImplementedException();
        }
    }

    private sealed class TestSelectionRegistrar : ISelectionRegistrar
    {
        public HashSet<ISelectable> Selectables { get; } = [];

        public void Add(ISelectable selectable) => Selectables.Add(selectable);

        public void Remove(ISelectable selectable) => Selectables.Remove(selectable);
    }
}
