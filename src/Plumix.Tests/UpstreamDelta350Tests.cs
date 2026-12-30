using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;

// Regression coverage for the Flutter 3.47.0 -> 3.50.4 upstream deltas absorbed into the existing ports.
//
// Dart parity sources:
// flutter/packages/flutter/lib/src/painting/box_border.dart
// flutter/packages/flutter/lib/src/painting/decoration_image.dart
// flutter/packages/flutter/lib/src/painting/image_provider.dart
// flutter/packages/flutter/lib/src/rendering/object.dart
// flutter/packages/flutter/lib/src/rendering/proxy_box.dart
// flutter/packages/flutter/lib/src/semantics/semantics.dart
// flutter/packages/flutter/lib/src/widgets/overlay.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class UpstreamDelta350Tests : UpstreamDartTestBase
{
    [Fact]
    public void BoxConstraints_LerpNormalizesTheResult()
    {
        BoxConstraints result = BoxConstraints.Lerp(
            new BoxConstraints(MinWidth: 10.0, MaxWidth: 100.0),
            new BoxConstraints(MinWidth: 90.0, MaxWidth: 100.0),
            2.0)!.Value;
        Assert.True(result.IsNormalized);
    }

    [Fact]
    public void ShapeBorder_HitTestMatchesTheOuterPath()
    {
        var rect = Rect.FromLTWH(10.0, 20.0, 100.0, 60.0);
        ShapeBorder[] shapes =
        [
            new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(20.0)),
            new StadiumBorder(),
            new CircleBorder(),
            new CircleBorder(eccentricity: 0.5),
            Border.All(width: 3.0),
            new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(8.0)) + new StadiumBorder(),
        ];
        foreach (ShapeBorder shape in shapes)
        {
            Plumix.UI.Path path = shape.GetOuterPath(rect, TextDirection.Ltr);
            for (double x = 5.25; x < 120.0; x += 7.0)
            {
                for (double y = 15.25; y < 90.0; y += 5.0)
                {
                    var position = new Offset(x, y);
                    Assert.True(
                        path.Contains(position) == shape.HitTest(rect, position, TextDirection.Ltr),
                        $"{shape} at {position}");
                }
            }
        }

        // The superellipse path only approximates the shape, so the points stay clear of its edge.
        var superellipse = new RoundedSuperellipseBorder(borderRadius: BorderRadius.Circular(20.0));
        Assert.False(superellipse.HitTest(rect, new Offset(11.0, 21.0), TextDirection.Ltr));
        Assert.True(superellipse.HitTest(rect, new Offset(20.0, 30.0), TextDirection.Ltr));
        Assert.False(superellipse.HitTest(rect, new Offset(111.0, 50.0), TextDirection.Ltr));
    }

    [Fact]
    public void Semantics_SiblingNodesFollowAResizeOfTheirGroup()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(Frame(200.0));
        SemanticsNode node = Assert.Single(semantics.NodesWith(label: "sibling"));
        Rect initial = node.Rect;

        tester.PumpWidget(Frame(400.0));
        Assert.NotEqual(initial, Assert.Single(semantics.NodesWith(label: "sibling")).Rect);
        semantics.Dispose();

        static Widget Frame(double width) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: new SizedBox(
                width: width,
                height: 100.0,
                child: new SiblingGroup(child: new Semantics(
                    label: "sibling",
                    child: new SizedBox(width: 50.0, height: 50.0))))));
    }

    // Regression test for https://github.com/flutter/flutter/issues/186178.
    [Fact]
    public void Semantics_GeometryIsUpdatedForANodeThatMovedWhileItsBranchWasBlocked()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var targetKey = new ValueKey<string>("target");
        tester.PumpWidget(Page(spacerHeight: 100.0, blocked: false, text: "a"));
        AssertTargetIsInPlace();

        tester.PumpWidget(Page(spacerHeight: 100.0, blocked: true, text: "a"));
        tester.PumpWidget(Page(spacerHeight: 300.0, blocked: true, text: "bb"));
        tester.PumpWidget(Page(spacerHeight: 300.0, blocked: false, text: "bb"));
        AssertTargetIsInPlace();

        // A blocked branch with a pending geometry update can be removed.
        tester.PumpWidget(Page(spacerHeight: 300.0, blocked: true, text: "bb"));
        tester.PumpWidget(Page(spacerHeight: 100.0, blocked: true, text: "c"));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(container: true, label: "other", child: SizedBox.Expand())));
        Assert.Single(semantics.NodesWith(label: "other"));
        semantics.Dispose();

        void AssertTargetIsInPlace()
        {
            SemanticsNode node = Assert.Single(semantics.NodesWith(label: "target"));
            Rect expected = tester.GetRect(Find.ByKey(targetKey));
            double scale = tester.View.DevicePixelRatio;
            Rect actual = node.GlobalRect;
            Assert.Equal(expected.Left, actual.Left / scale, 6);
            Assert.Equal(expected.Top, actual.Top / scale, 6);
            Assert.Equal(expected.Width, actual.Width / scale, 6);
            Assert.Equal(expected.Height, actual.Height / scale, 6);
        }

        Widget Page(double spacerHeight, bool blocked, string text) => new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Stack(children:
            [
                new Semantics(
                    container: true,
                    label: "page",
                    child: new Column(
                        crossAxisAlignment: CrossAxisAlignment.Start,
                        children:
                        [
                            new RichText(text: new TextSpan(
                                text: text,
                                style: new TextStyle(FontSize: 10.0),
                                children: [new WidgetSpan(child: new SizedBox(width: 5.0, height: 5.0))])),
                            new SizedBox(height: spacerHeight),
                            new Semantics(
                                container: true,
                                label: "target",
                                child: new SizedBox(key: targetKey, width: 100.0, height: 20.0)),
                        ])),
                .. blocked
                    ? new Widget[]
                    {
                        new BlockSemantics(child: new Semantics(
                            container: true,
                            label: "barrier",
                            child: SizedBox.Expand())),
                    }
                    : [],
            ]));
    }

    [DebugOnlyTheory]
    [InlineData(null, "0", "10", "A slider must have a value")]
    [InlineData("5", null, "10", "A slider must have a minValue")]
    [InlineData("5", "0", null, "A slider must have a maxValue")]
    [InlineData("a", "0", "10", "must be valid numbers")]
    [InlineData("5", "10", "10", "must be less than maxValue")]
    [InlineData("11", "0", "10", "must be between minValue")]
    [InlineData("101%", "0", "10", "must be between 0% and 100%")]
    [InlineData("50%", "0", "10", null)]
    [InlineData("5", "0", "10", null)]
    public void SemanticsRole_SliderIsChecked(string? value, string? minValue, string? maxValue, string? error)
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                role: SemanticsRole.Slider,
                value: value,
                minValue: minValue,
                maxValue: maxValue,
                child: new SizedBox(width: 10.0, height: 10.0))));
        object? exception = tester.TakeException();
        if (error is null)
        {
            Assert.Null(exception);
        }
        else
        {
            Assert.Contains(error, Assert.IsType<FlutterError>(exception).Message, StringComparison.Ordinal);
        }

        semantics.Dispose();
    }

    private sealed class SiblingGroup(Widget child) : SingleChildRenderObjectWidget(child)
    {
        public override RenderObject CreateRenderObject(BuildContext context) => new RenderSiblingGroup();

        private sealed class RenderSiblingGroup : RenderProxyBox
        {
            protected override void DescribeSemanticsConfiguration(SemanticsConfiguration configuration)
            {
                base.DescribeSemanticsConfiguration(configuration);
                configuration.ChildConfigurationsDelegate = children =>
                {
                    var builder = new ChildSemanticsConfigurationsResultBuilder();
                    builder.MarkAsSiblingMergeGroup(children);
                    return builder.Build();
                };
            }
        }
    }
}
