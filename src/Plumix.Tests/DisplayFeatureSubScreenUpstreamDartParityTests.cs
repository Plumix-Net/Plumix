using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/display_feature_sub_screen_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DisplayFeatureSubScreenUpstreamDartParityTests
{
    [DebugOnlyFact(DisplayName = "DisplayFeatureSubScreen without Directionality or anchor")]
    public void WithoutDirectionalityOrAnchor()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                    Type: DisplayFeatureType.Hinge,
                    State: DisplayFeatureState.Unknown),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new DisplayFeatureSubScreen(child: SizedBox.Expand(key: childKey))));

        // With no Directionality or anchorpoint, the widget throws
        string message = tester.TakeException()!.ToString()!;
        Assert.Contains("Directionality", message);
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen with anchorPoint")]
    public void WithAnchorPoint()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                    Type: DisplayFeatureType.Hinge,
                    State: DisplayFeatureState.Unknown),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new DisplayFeatureSubScreen(
                anchorPoint: new Offset(600.0, 300.0),
                child: SizedBox.Expand(key: childKey))));

        // anchorPoint is in the middle of the right screen
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(390.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);
        Assert.Equal(new Offset(410.0, 0.0), renderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen with infinity anchorpoint")]
    public void WithInfinityAnchorpoint()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                    Type: DisplayFeatureType.Hinge,
                    State: DisplayFeatureState.Unknown),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new DisplayFeatureSubScreen(anchorPoint: Offset.Infinite, child: SizedBox.Expand(key: childKey))));

        // anchorPoint is infinite, so the bottom-most & right-most screen is chosen
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(390.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);
        Assert.Equal(new Offset(410.0, 0.0), renderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen with horizontal hinge and anchorPoint")]
    public void WithHorizontalHingeAndAnchorPoint()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(0.0, 290.0, 800.0, 310.0),
                    Type: DisplayFeatureType.Hinge,
                    State: DisplayFeatureState.Unknown),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new DisplayFeatureSubScreen(
                anchorPoint: new Offset(1000.0, 1000.0),
                child: SizedBox.Expand(key: childKey))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(290.0, renderBox.Size.Height);
        Assert.Equal(new Offset(0.0, 310.0), renderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen with multiple display features and anchorPoint")]
    public void WithMultipleDisplayFeaturesAndAnchorPoint()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(0.0, 290.0, 800.0, 310.0),
                    Type: DisplayFeatureType.Hinge,
                    State: DisplayFeatureState.Unknown),
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(390.0, 0.0, 410.0, 600.0),
                    Type: DisplayFeatureType.Hinge,
                    State: DisplayFeatureState.Unknown),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new DisplayFeatureSubScreen(
                anchorPoint: new Offset(1000.0, 1000.0),
                child: SizedBox.Expand(key: childKey))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(390.0, renderBox.Size.Width);
        Assert.Equal(290.0, renderBox.Size.Height);
        Assert.Equal(new Offset(410.0, 310.0), renderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen with non-splitting display features and anchorPoint")]
    public void WithNonSplittingDisplayFeaturesAndAnchorPoint()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(100.0, 0.0, 700.0, 100.0),
                    Type: DisplayFeatureType.Cutout,
                    State: DisplayFeatureState.Unknown),
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(100.0, 500.0, 700.0, 600.0),
                    Type: DisplayFeatureType.Cutout,
                    State: DisplayFeatureState.Unknown),
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(0.0, 300.0, 800.0, 300.0),
                    Type: DisplayFeatureType.Fold,
                    State: DisplayFeatureState.PostureFlat),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new DisplayFeatureSubScreen(child: SizedBox.Expand(key: childKey)))));

        // The display features provided are not wide enough to produce sub-screens
        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(600.0, renderBox.Size.Height);
        Assert.Equal(Offset.Zero, renderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen with size 0 display feature in half-opened posture and anchorPoint")]
    public void WithSize0DisplayFeatureInHalfOpenedPostureAndAnchorPoint()
    {
        using var tester = new FrameworkDartTester();
        var childKey = new ValueKey<string>("childKey");
        MediaQueryData mediaQuery = MediaQueryData.FromView(tester.View).CopyWith(
            displayFeatures:
            [
                new DisplayFeature(
                    Bounds: Rect.FromLTRB(0.0, 300.0, 800.0, 300.0),
                    Type: DisplayFeatureType.Fold,
                    State: DisplayFeatureState.PostureHalfOpened),
            ]);

        tester.PumpWidget(new MediaQuery(
            data: mediaQuery,
            child: new DisplayFeatureSubScreen(
                anchorPoint: new Offset(1000.0, 1000.0),
                child: SizedBox.Expand(key: childKey))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(300.0, renderBox.Size.Height);
        Assert.Equal(new Offset(0.0, 300.0), renderBox.LocalToGlobal(Offset.Zero));
    }

    [Fact(DisplayName = "DisplayFeatureSubScreen does not crash at zero area")]
    public void DisplayFeatureSubScreenDoesNotCrashAtZeroArea()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: SizedBox.Shrink(child: new DisplayFeatureSubScreen(child: new Text("X"))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DisplayFeatureSubScreen>()));
    }
}
