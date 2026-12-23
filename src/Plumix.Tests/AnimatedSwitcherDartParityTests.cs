using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/animated_switcher_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AnimatedSwitcherDartParityTests
{
    [Fact(DisplayName = "AnimatedSwitcher fades in a new child.")]
    public void AnimatedSwitcherFadesInANewChild()
    {
        using var tester = new FrameworkDartTester();
        var containerOne = new UniqueKey();
        var containerTwo = new UniqueKey();
        var containerThree = new UniqueKey();
        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(key: containerOne, color: new Color(0x00000000))));

        Finds.OneWidget(Find.ByType<FadeTransition>());
        FadeTransition transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(1.0, transition.Opacity.Value);

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(key: containerTwo, color: new Color(0xff000000))));

        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.NWidgets(Find.ByType<FadeTransition>(), 2);
        transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(0.5, transition.Opacity.Value);

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(key: containerThree, color: new Color(0xffff0000))));

        tester.Pump(TimeSpan.FromMilliseconds(10));
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().At(0));
        Assert.Equal(0.4, transition.Opacity.Value, 0.01);
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().At(1));
        Assert.Equal(0.4, transition.Opacity.Value, 0.01);
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().At(2));
        Assert.Equal(0.1, transition.Opacity.Value, 0.01);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "AnimatedSwitcher can handle back-to-back changes.")]
    public void AnimatedSwitcherCanHandleBackToBackChanges()
    {
        using var tester = new FrameworkDartTester();
        var container1 = new UniqueKey();
        var container2 = new UniqueKey();
        var container3 = new UniqueKey();
        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(key: container1)));
        Finds.OneWidget(Find.ByKey(container1));
        Finds.Nothing(Find.ByKey(container2));
        Finds.Nothing(Find.ByKey(container3));

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(key: container2)));
        Finds.OneWidget(Find.ByKey(container1));
        Finds.OneWidget(Find.ByKey(container2));
        Finds.Nothing(Find.ByKey(container3));

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(key: container3)));
        Finds.OneWidget(Find.ByKey(container1));
        Finds.Nothing(Find.ByKey(container2));
        Finds.OneWidget(Find.ByKey(container3));
    }

    [Fact(DisplayName = "AnimatedSwitcher doesn't transition in a new child of the same type.")]
    public void AnimatedSwitcherDoesntTransitionInANewChildOfTheSameType()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(color: new Color(0x00000000))));

        Finds.OneWidget(Find.ByType<FadeTransition>());
        FadeTransition transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(1.0, transition.Opacity.Value);

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(color: new Color(0xff000000))));

        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.OneWidget(Find.ByType<FadeTransition>());
        transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(1.0, transition.Opacity.Value);
        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "AnimatedSwitcher handles null children.")]
    public void AnimatedSwitcherHandlesNullChildren()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new AnimatedSwitcher(duration: TimeSpan.FromMilliseconds(100)));

        Finds.Nothing(Find.ByType<FadeTransition>());

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(color: new Color(0xff000000))));

        tester.Pump(TimeSpan.FromMilliseconds(50));
        FadeTransition transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(0.5, transition.Opacity.Value);
        tester.PumpAndSettle();

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(color: new Color(0x00000000))));

        Finds.OneWidget(Find.ByType<FadeTransition>());
        transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(1.0, transition.Opacity.Value);

        tester.PumpWidget(new AnimatedSwitcher(duration: TimeSpan.FromMilliseconds(100)));

        tester.Pump(TimeSpan.FromMilliseconds(50));
        transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(0.5, transition.Opacity.Value);

        tester.PumpWidget(new AnimatedSwitcher(duration: TimeSpan.FromMilliseconds(100)));

        tester.Pump(TimeSpan.FromMilliseconds(50));
        transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(0.0, transition.Opacity.Value);

        tester.PumpAndSettle();
    }

    [Fact(DisplayName = "AnimatedSwitcher doesn't start any animations after dispose.")]
    public void AnimatedSwitcherDoesntStartAnyAnimationsAfterDispose()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new Container(color: new Color(0xff000000))));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        // Change the widget tree in the middle of the animation.
        tester.PumpWidget(new Container(color: new Color(0xffff0000)));
        Assert.Equal(1, tester.PumpAndSettle());
    }

    [Fact(DisplayName = "AnimatedSwitcher uses custom layout.")]
    public void AnimatedSwitcherUsesCustomLayout()
    {
        using var tester = new FrameworkDartTester();
        Widget NewLayoutBuilder(Widget? currentChild, IReadOnlyList<Widget> previousChildren)
        {
            return new Column(
                children: [.. previousChildren, .. currentChild is null ? (Widget[])[] : [currentChild]]);
        }

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            layoutBuilder: NewLayoutBuilder,
            child: new Container(color: new Color(0x00000000))));

        Finds.OneWidget(Find.ByType<Column>());
    }

    [Fact(DisplayName = "AnimatedSwitcher uses custom transitions.")]
    public void AnimatedSwitcherUsesCustomTransitions()
    {
        using var tester = new FrameworkDartTester();
        List<Widget> foundChildren = null!;
        Widget NewLayoutBuilder(Widget? currentChild, IReadOnlyList<Widget> previousChildren)
        {
            foundChildren = [.. currentChild is null ? (Widget[])[] : [currentChild], .. previousChildren];
            return new Column(children: foundChildren);
        }

        Widget NewTransitionBuilder(Widget child, Animation<double> animation)
        {
            return new SizeTransition(sizeFactor: animation, child: child);
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new AnimatedSwitcher(
                duration: TimeSpan.FromMilliseconds(100),
                layoutBuilder: NewLayoutBuilder,
                transitionBuilder: NewTransitionBuilder,
                child: new Container(color: new Color(0x00000000)))));

        Finds.OneWidget(Find.ByType<Column>());
        foreach (var child in foundChildren)
        {
            Assert.IsAssignableFrom<KeyedSubtree>(child);
        }

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new AnimatedSwitcher(
                duration: TimeSpan.FromMilliseconds(100),
                layoutBuilder: NewLayoutBuilder,
                transitionBuilder: NewTransitionBuilder)));
        tester.Pump(TimeSpan.FromMilliseconds(50));

        foreach (var child in foundChildren)
        {
            Assert.IsAssignableFrom<KeyedSubtree>(child);
            Finds.OneWidget(Find.Descendant(of: Find.ByWidget(child), matching: Find.ByType<SizeTransition>()));
        }
    }

    [Fact(DisplayName = "AnimatedSwitcher doesn't reset state of the children in transitions.")]
    public void AnimatedSwitcherDoesntResetStateOfTheChildrenInTransitions()
    {
        using var tester = new FrameworkDartTester();
        var statefulOne = new UniqueKey();
        var statefulTwo = new UniqueKey();
        var statefulThree = new UniqueKey();

        StatefulTestState.Generation = 0;

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new StatefulTest(key: statefulOne)));

        Finds.OneWidget(Find.ByType<FadeTransition>());
        FadeTransition transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(1.0, transition.Opacity.Value);
        Assert.Equal(1, StatefulTestState.Generation);

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new StatefulTest(key: statefulTwo)));

        tester.Pump(TimeSpan.FromMilliseconds(50));
        Finds.NWidgets(Find.ByType<FadeTransition>(), 2);
        transition = tester.FirstWidget<FadeTransition>(Find.ByType<FadeTransition>());
        Assert.Equal(0.5, transition.Opacity.Value);
        Assert.Equal(2, StatefulTestState.Generation);

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            child: new StatefulTest(key: statefulThree)));

        tester.Pump(TimeSpan.FromMilliseconds(10));
        Assert.Equal(3, StatefulTestState.Generation);
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().At(0));
        Assert.Equal(0.4, transition.Opacity.Value, 0.01);
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().At(1));
        Assert.Equal(0.4, transition.Opacity.Value, 0.01);
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().At(2));
        Assert.Equal(0.1, transition.Opacity.Value, 0.01);
        tester.PumpAndSettle();
        Assert.Equal(3, StatefulTestState.Generation);
    }

    [Fact(DisplayName = "AnimatedSwitcher updates widgets without animating if they are isomorphic.")]
    public void AnimatedSwitcherUpdatesWidgetsWithoutAnimatingIfTheyAreIsomorphic()
    {
        using var tester = new FrameworkDartTester();
        void PumpChild(Widget child)
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Rtl,
                child: new AnimatedSwitcher(duration: TimeSpan.FromMilliseconds(100), child: child)));
        }

        PumpChild(new Text("1"));
        tester.Pump(TimeSpan.FromMilliseconds(10));
        FadeTransition transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().First);
        Assert.Equal(1.0, transition.Opacity.Value);
        Finds.OneWidget(Find.Text("1"));
        Finds.Nothing(Find.Text("2"));
        PumpChild(new Text("2"));
        transition = tester.Widget<FadeTransition>(Find.ByType<FadeTransition>().First);
        tester.Pump(TimeSpan.FromMilliseconds(20));
        Assert.Equal(1.0, transition.Opacity.Value);
        Finds.Nothing(Find.Text("1"));
        Finds.OneWidget(Find.Text("2"));
    }

    [Fact(DisplayName = "AnimatedSwitcher updates previous child transitions if the transitionBuilder changes.")]
    public void AnimatedSwitcherUpdatesPreviousChildTransitionsIfTheTransitionBuilderChanges()
    {
        using var tester = new FrameworkDartTester();
        var containerOne = new UniqueKey();
        var containerTwo = new UniqueKey();
        var containerThree = new UniqueKey();

        List<Widget> foundChildren = null!;
        Widget NewLayoutBuilder(Widget? currentChild, IReadOnlyList<Widget> previousChildren)
        {
            foundChildren = [.. currentChild is null ? (Widget[])[] : [currentChild], .. previousChildren];
            return new Column(children: foundChildren);
        }

        // Insert three unique children so that we have some previous children.
        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            layoutBuilder: NewLayoutBuilder,
            child: new Container(key: containerOne, color: new Color(0xFFFF0000))));

        tester.Pump(TimeSpan.FromMilliseconds(10));

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            layoutBuilder: NewLayoutBuilder,
            child: new Container(key: containerTwo, color: new Color(0xFF00FF00))));

        tester.Pump(TimeSpan.FromMilliseconds(10));

        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            layoutBuilder: NewLayoutBuilder,
            child: new Container(key: containerThree, color: new Color(0xFF0000FF))));

        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(3, foundChildren.Count);
        foreach (var child in foundChildren)
        {
            Assert.IsAssignableFrom<KeyedSubtree>(child);
            Finds.OneWidget(Find.Descendant(of: Find.ByWidget(child), matching: Find.ByType<FadeTransition>()));
        }

        Widget NewTransitionBuilder(Widget child, Animation<double> animation)
        {
            return new ScaleTransition(scale: animation, child: child);
        }

        // Now set a new transition builder and make sure all the previous
        // transitions are replaced.
        tester.PumpWidget(new AnimatedSwitcher(
            duration: TimeSpan.FromMilliseconds(100),
            layoutBuilder: NewLayoutBuilder,
            transitionBuilder: NewTransitionBuilder,
            child: new Container(color: new Color(0x00000000))));

        tester.Pump(TimeSpan.FromMilliseconds(10));

        Assert.Equal(3, foundChildren.Count);
        foreach (var child in foundChildren)
        {
            Assert.IsAssignableFrom<KeyedSubtree>(child);
            Finds.OneWidget(Find.Descendant(of: Find.ByWidget(child), matching: Find.ByType<ScaleTransition>()));
        }
    }

    [Fact(DisplayName = "AnimatedSwitcher does not duplicate animations if the same child is entered twice.")]
    public void AnimatedSwitcherDoesNotDuplicateAnimationsIfTheSameChildIsEnteredTwice()
    {
        using var tester = new FrameworkDartTester();
        void PumpChild(Widget child)
        {
            tester.PumpWidget(new Directionality(
                textDirection: TextDirection.Ltr,
                child: new AnimatedSwitcher(duration: TimeSpan.FromMilliseconds(1000), child: child)));
        }

        PumpChild(new Text("1", key: new ValueKey<string>("1")));
        PumpChild(new Text("2", key: new ValueKey<string>("2")));
        PumpChild(new Text("1", key: new ValueKey<string>("1")));
        tester.Pump(TimeSpan.FromMilliseconds(1000));
        Finds.OneWidget(Find.Text("1"));
    }

    [Fact(DisplayName = "AnimatedSwitcher does not crash at zero area")]
    public void AnimatedSwitcherDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new AnimatedSwitcher(
                duration: TimeSpan.FromMicroseconds(500))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedSwitcher>()));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new AnimatedSwitcher(
                duration: TimeSpan.FromMicroseconds(500),
                child: new Text("X", key: new ValueKey<string>("x")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedSwitcher>()));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new AnimatedSwitcher(
                duration: TimeSpan.FromMicroseconds(500),
                child: new Text("Y", key: new ValueKey<string>("y")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<AnimatedSwitcher>()));
    }

    private sealed class StatefulTest : StatefulWidget
    {
        public StatefulTest(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new StatefulTestState();
    }

    private sealed class StatefulTestState : State<StatefulTest>
    {
        public static int Generation { get; set; } = 0;

        public StatefulTestState()
        {
        }

        public override void InitState()
        {
            base.InitState();
            Generation++;
        }

        public override Widget Build(BuildContext context) => new Container();
    }
}
