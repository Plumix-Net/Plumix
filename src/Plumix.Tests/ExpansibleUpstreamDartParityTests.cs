using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/expansible_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ExpansibleUpstreamDartParityTests
{
    [Fact(DisplayName = "Controller expands and collapses the widget")]
    public void ControllerExpandsAndCollapsesTheWidget()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            bodyBuilder: (context, animation) => new Text("Body"),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")))));

        Finds.Nothing(Find.Text("Body"));
        controller.Expand();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));

        controller.Collapse();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Body"));

        controller.Dispose();
    }

    [Fact(DisplayName = "Can listen to the expansion state")]
    public void CanListenToTheExpansionState()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        bool? expansionState = null;
        controller.AddListener(() => expansionState = controller.IsExpanded);

        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            bodyBuilder: (context, animation) => new Text("Body"),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")))));

        // Tap on the header to toggle the expansion.
        tester.Tap(Find.Text("Header"));
        tester.PumpAndSettle();
        Assert.True(expansionState);

        tester.Tap(Find.Text("Header"));
        tester.PumpAndSettle();
        Assert.False(expansionState);

        // Use the controller to toggle the expansion.
        controller.Expand();
        tester.PumpAndSettle();
        Assert.True(expansionState);

        controller.Collapse();
        tester.PumpAndSettle();
        Assert.False(expansionState);

        controller.Dispose();
    }

    [Fact(DisplayName = "Can set expansible to be initially expanded")]
    public void CanSetExpansibleToBeInitiallyExpanded()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        controller.Expand();
        tester.PumpWidget(new TestWidgetsApp(home: new SingleChildScrollView(child: new Column(
            children:
            [
                new Expansible(
                    controller: controller,
                    bodyBuilder: (context, animation) => new Text("Body"),
                    headerBuilder: (context, animation) => new GestureDetector(
                        onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                        child: new Text("Header"))),
            ]))));

        Finds.OneWidget(Find.Text("Body"));

        tester.Tap(Find.Text("Header"));
        tester.PumpAndSettle();

        Finds.Nothing(Find.Text("Body"));

        controller.Dispose();
    }

    [Fact(DisplayName = "Can compose header and body with expansibleBuilder")]
    public void CanComposeHeaderAndBodyWithExpansibleBuilder()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            bodyBuilder: (context, animation) => new Text("Body"),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")),
            expansibleBuilder: (context, header, body, animation) => header)));

        // Tap on the header to toggle the expansion.
        tester.Tap(Find.Text("Header"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header"));
        Finds.Nothing(Find.Text("Body"));

        tester.Tap(Find.Text("Header"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header"));
        Finds.Nothing(Find.Text("Body"));

        // Use the controller to toggle the expansion.
        controller.Expand();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header"));
        Finds.Nothing(Find.Text("Body"));

        controller.Collapse();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Header"));
        Finds.Nothing(Find.Text("Body"));

        controller.Dispose();
    }

    [Fact(DisplayName = "Respects maintainState")]
    public void RespectsMaintainState()
    {
        using var tester = new FrameworkDartTester();
        var controller1 = new ExpansibleController();
        var controller2 = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new SingleChildScrollView(child: new Column(
            children:
            [
                new Expansible(
                    controller: controller1,
                    maintainState: false,
                    bodyBuilder: (context, animation) => new Text("Maintaining State"),
                    headerBuilder: (context, animation) => new GestureDetector(
                        onTap: controller1.IsExpanded ? controller1.Collapse : controller1.Expand,
                        child: new Text("Header"))),
                new Expansible(
                    controller: controller2,
                    bodyBuilder: (context, animation) => new Text("Discarding State"),
                    headerBuilder: (context, animation) => new GestureDetector(
                        onTap: controller2.IsExpanded ? controller2.Collapse : controller2.Expand,
                        child: new Text("Header"))),
            ]))));

        // This text is not offstage while the expansible widget is collapsed.
        Finds.Nothing(Find.Text("Maintaining State", skipOffstage: false));
        Finds.Nothing(Find.Text("Maintaining State"));
        // This text is not displayed while the expansible widget is collapsed.
        Finds.Nothing(Find.Text("Discarding State"));

        controller1.Dispose();
        controller2.Dispose();
    }

    [Fact(DisplayName = "Respects animation duration and curves")]
    public void RespectsAnimationDurationAndCurves()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            duration: TimeSpan.FromMilliseconds(120),
            curve: Curves.EaseOut,
            reverseCurve: Curves.EaseIn,
            bodyBuilder: (context, animation) => new SizedBox(height: 50.0, child: new Placeholder()),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")))));

        Finds.Nothing(Find.ByType<Placeholder>());

        tester.Tap(Find.Text("Header"));

        // Check that the curve is respected.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(60));
        Assert.Equal(56.08984375, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // The animation has completed.
        tester.Pump(TimeSpan.FromMilliseconds(60) + TimeSpan.FromMicroseconds(1));
        Assert.Equal(64.0, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // Since the animation has completed, the vertical position doesn't change.
        tester.Pump(TimeSpan.FromMilliseconds(60));
        Assert.Equal(64.0, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        tester.PumpAndSettle();
        tester.Tap(Find.Text("Header"));

        // Check that the reverse curve is respected.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(60));
        Assert.Equal(46.91015625, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // The animation has completed.
        tester.Pump(TimeSpan.FromMilliseconds(60) + TimeSpan.FromMicroseconds(1));
        Finds.Nothing(Find.ByType<Placeholder>());

        controller.Dispose();
    }

    [Fact(DisplayName = "ExpansionTile can accept a new controller")]
    public void ExpansionTileCanAcceptANewController()
    {
        using var tester = new FrameworkDartTester();
        var controller1 = new ExpansibleController();
        var controller2 = new ExpansibleController();
        tester.AddTearDown(() =>
        {
            controller1.Dispose();
            controller2.Dispose();
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller1,
            headerBuilder: (_, _) => new Text("Header"),
            bodyBuilder: (_, _) => new Text("Body"))));

        Finds.Nothing(Find.Text("Body"));
        Assert.False(controller1.IsExpanded);

        controller1.Expand();
        Assert.True(controller1.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));

        controller1.Collapse();
        Assert.False(controller1.IsExpanded);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Body"));

        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller2,
            headerBuilder: (_, _) => new Text("Header"),
            bodyBuilder: (_, _) => new Text("Body"))));

        Finds.Nothing(Find.Text("Body"));
        Assert.False(controller2.IsExpanded);

        controller2.Expand();
        Assert.True(controller2.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));

        controller2.Collapse();
        Assert.False(controller2.IsExpanded);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Body"));
    }

    [Fact(DisplayName = "Expansible can accept a new controller with a different state")]
    public void ExpansibleCanAcceptANewControllerWithADifferentState()
    {
        using var tester = new FrameworkDartTester();
        var controller1 = new ExpansibleController();
        var controller2 = new ExpansibleController();
        tester.AddTearDown(() =>
        {
            controller1.Dispose();
            controller2.Dispose();
        });

        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller1,
            headerBuilder: (_, _) => new Text("Header"),
            bodyBuilder: (_, _) => new Text("Body"))));

        Finds.Nothing(Find.Text("Body"));
        Assert.False(controller1.IsExpanded);

        controller1.Expand();
        Assert.True(controller1.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));

        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller2,
            headerBuilder: (_, _) => new Text("Header"),
            bodyBuilder: (_, _) => new Text("Body"))));
        tester.PumpAndSettle();

        Assert.False(controller2.IsExpanded);
        Finds.Nothing(Find.Text("Body"));

        controller2.Expand();
        Assert.True(controller2.IsExpanded);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));

        controller2.Collapse();
        Assert.False(controller2.IsExpanded);
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Body"));
    }

    [Fact(DisplayName = "Respects animationStyle duration and curves")]
    public void RespectsAnimationStyleDurationAndCurves()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            animationStyle: new AnimationStyle(
                Duration: TimeSpan.FromMilliseconds(120),
                Curve: Curves.EaseOut,
                ReverseCurve: Curves.EaseIn),
            bodyBuilder: (context, animation) => new SizedBox(height: 50.0, child: new Placeholder()),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")))));

        Finds.Nothing(Find.ByType<Placeholder>());

        tester.Tap(Find.Text("Header"));

        // Check that the curve is respected.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(60));
        Assert.Equal(56.08984375, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // The animation has completed.
        tester.Pump(TimeSpan.FromMilliseconds(60) + TimeSpan.FromMicroseconds(1));
        Assert.Equal(64.0, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // Since the animation has completed, the vertical position doesn't change.
        tester.Pump(TimeSpan.FromMilliseconds(60));
        Assert.Equal(64.0, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        tester.PumpAndSettle();
        tester.Tap(Find.Text("Header"));

        // Check that the reverse curve is respected.
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(60));
        Assert.Equal(46.91015625, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        // The animation has completed.
        tester.Pump(TimeSpan.FromMilliseconds(60) + TimeSpan.FromMicroseconds(1));
        Finds.Nothing(Find.ByType<Placeholder>());

        controller.Dispose();
    }

    [Fact(DisplayName = "AnimationStyle takes precedence over deprecated properties")]
    public void AnimationStyleTakesPrecedenceOverDeprecatedProperties()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            animationStyle: new AnimationStyle(Duration: TimeSpan.FromMilliseconds(100), Curve: Curves.Linear),
            bodyBuilder: (context, animation) => new SizedBox(height: 50.0, child: new Placeholder()),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")))));

        Finds.Nothing(Find.ByType<Placeholder>());

        tester.Tap(Find.Text("Header"));

        // Check that the animationStyle duration (100ms) is used
        tester.Pump();
        tester.Pump(TimeSpan.FromMilliseconds(50));
        // With linear curve at 50ms out of 100ms, should be at approximately 50% height
        double midAnimationY = tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy;
        // Should be more than base (14.0) and less than fully expanded (64.0)
        Assert.True(midAnimationY > 14.0);
        Assert.True(midAnimationY < 64.0);

        // Animation should complete at 100ms
        tester.Pump(TimeSpan.FromMilliseconds(50) + TimeSpan.FromMicroseconds(1));
        Assert.Equal(64.0, tester.GetBottomLeft(Find.ByType<Placeholder>()).Dy);

        controller.Dispose();
    }

    [Fact(DisplayName = "AnimationStyle.noAnimation disables animation")]
    public void AnimationStyleNoAnimationDisablesAnimation()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            animationStyle: AnimationStyle.NoAnimation,
            bodyBuilder: (context, animation) => new Text("Body"),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.IsExpanded ? controller.Collapse : controller.Expand,
                child: new Text("Header")))));

        Finds.Nothing(Find.Text("Body"));

        controller.Expand();
        tester.Pump();

        Finds.OneWidget(Find.Text("Body"));

        controller.Collapse();
        tester.Pump();

        Finds.Nothing(Find.Text("Body"));

        controller.Dispose();
    }

    [Fact(DisplayName = "Expansible does not crash at zero area")]
    public void ExpansibleDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new ExpansibleController();
        tester.AddTearDown(() => tester.View.Reset());
        tester.AddTearDown(() => controller.Dispose());
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new Expansible(
                headerBuilder: (_, _) => new Text("X"),
                bodyBuilder: (_, _) => new Text("Y"),
                controller: controller))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<Expansible>()));
        controller.Expand();
        tester.Pump();
    }

    [Fact(DisplayName = "Controller can be toggled")]
    public void ControllerCanBeToggled()
    {
        using var tester = new FrameworkDartTester();
        var controller = new ExpansibleController();
        tester.AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Expansible(
            controller: controller,
            bodyBuilder: (context, animation) => new Text("Body"),
            headerBuilder: (context, animation) => new GestureDetector(
                onTap: controller.Toggle,
                child: new Text("Header")))));

        Finds.Nothing(Find.Text("Body"));
        controller.Toggle();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));

        controller.Toggle();
        tester.PumpAndSettle();
        Finds.Nothing(Find.Text("Body"));

        Finds.Nothing(Find.Text("Body"));
        controller.Toggle();
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Body"));
    }
}
