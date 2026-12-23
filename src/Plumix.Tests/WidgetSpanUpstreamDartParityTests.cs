using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/widget_span_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class WidgetSpanUpstreamDartParityTests
{
    [Fact(DisplayName = "WidgetSpan codeUnitAt")]
    public void WidgetSpanCodeUnitAt()
    {
        InlineSpan span = new WidgetSpan(child: new SizedBox());
        Assert.Null(span.CodeUnitAt(-1));
        Assert.Equal(PlaceholderSpan.PlaceholderCodeUnit, span.CodeUnitAt(0));
        Assert.Null(span.CodeUnitAt(1));
        Assert.Null(span.CodeUnitAt(2));

        InlineSpan nestedSpan = new TextSpan(text: "AAA", children: [span, span]);
        Assert.Null(nestedSpan.CodeUnitAt(-1));
        Assert.Equal(65, nestedSpan.CodeUnitAt(0));
        Assert.Equal(65, nestedSpan.CodeUnitAt(1));
        Assert.Equal(65, nestedSpan.CodeUnitAt(2));
        Assert.Equal(PlaceholderSpan.PlaceholderCodeUnit, nestedSpan.CodeUnitAt(3));
        Assert.Equal(PlaceholderSpan.PlaceholderCodeUnit, nestedSpan.CodeUnitAt(4));
        Assert.Null(nestedSpan.CodeUnitAt(5));
    }

    [Fact(DisplayName = "WidgetSpan.extractFromInlineSpan applies the correct scaling factor")]
    public void WidgetSpanExtractFromInlineSpanAppliesTheCorrectScalingFactor()
    {
        var a = new WidgetSpan(child: new SizedBox(), style: new TextStyle(FontSize: 0.0));
        var b = new WidgetSpan(child: new SizedBox(), style: new TextStyle(FontSize: 10.0));
        var c = new WidgetSpan(child: new SizedBox());
        var d = new WidgetSpan(child: new SizedBox(), style: new TextStyle(LetterSpacing: 999.0));

        var span = new TextSpan(
            children: [a, new TextSpan(children: [b, c], style: new TextStyle(FontSize: 20.0)), d]);

        double EffectiveTextScaleFactorFromWidget(Widget widget)
        {
            var child = (Semantics)((ProxyWidget)widget).Child;
            dynamic grandChild = child.Child!;
            double textScaleFactor = (double)grandChild.TextScaleFactor;
            // ignore: avoid_dynamic_calls
            return textScaleFactor;
        }

        List<double> textScaleFactors = WidgetSpan.ExtractFromInlineSpan(span, new QuadraticScaler()).Select(
            EffectiveTextScaleFactorFromWidget).ToList();

        Assert.Equal((double[])[0.0, 10.0, 20.0, 14.0], textScaleFactors);
    }

    private sealed record QuadraticScaler : TextScaler
    {
        public QuadraticScaler()
        {
        }

        public override double Scale(double fontSize) => fontSize * fontSize;

        public override double TextScaleFactor => throw new NotImplementedException();
    }
}
