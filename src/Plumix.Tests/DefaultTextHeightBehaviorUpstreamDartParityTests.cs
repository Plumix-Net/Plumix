using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/default_text_height_behavior_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DefaultTextHeightBehaviorUpstreamDartParityTests
{
    [Fact(DisplayName = "Text widget parameter takes precedence over DefaultTextHeightBehavior")]
    public void TextWidgetParameterTakesPrecedenceOverDefaultTextHeightBehavior()
    {
        using var tester = new FrameworkDartTester();
        var behavior1 = new TextHeightBehavior(ApplyHeightToLastDescent: false, ApplyHeightToFirstAscent: false);
        var behavior2 = new TextHeightBehavior(ApplyHeightToFirstAscent: false);

        tester.PumpWidget(new DefaultTextHeightBehavior(
            textHeightBehavior: behavior2,
            child: new Text("Hello", textDirection: TextDirection.Ltr, textHeightBehavior: behavior1)));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(behavior1, text.TextHeightBehavior);
    }

    [Fact(DisplayName = "DefaultTextStyle.textHeightBehavior takes precedence over DefaultTextHeightBehavior ")]
    public void DefaultTextStyleTextHeightBehaviorTakesPrecedenceOverDefaultTextHeightBehavior()
    {
        using var tester = new FrameworkDartTester();
        var behavior1 = new TextHeightBehavior(ApplyHeightToLastDescent: false, ApplyHeightToFirstAscent: false);
        var behavior2 = new TextHeightBehavior(ApplyHeightToFirstAscent: false);

        tester.PumpWidget(new DefaultTextStyle(
            style: new TextStyle(),
            textHeightBehavior: behavior1,
            child: new DefaultTextHeightBehavior(
                textHeightBehavior: behavior2,
                child: new Text("Hello", textDirection: TextDirection.Ltr))));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(behavior1, text.TextHeightBehavior);

        tester.PumpWidget(new DefaultTextHeightBehavior(
            textHeightBehavior: behavior2,
            child: new DefaultTextStyle(
                style: new TextStyle(),
                textHeightBehavior: behavior1,
                child: new Text("Hello", textDirection: TextDirection.Ltr))));

        text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(behavior1, text.TextHeightBehavior);
    }

    [Fact(DisplayName = "DefaultTextHeightBehavior changes propagate to Text")]
    public void DefaultTextHeightBehaviorChangesPropagateToText()
    {
        using var tester = new FrameworkDartTester();
        var textWidget = new Text("Hello", textDirection: TextDirection.Ltr);
        var behavior1 = new TextHeightBehavior(ApplyHeightToLastDescent: false, ApplyHeightToFirstAscent: false);
        var behavior2 = new TextHeightBehavior(ApplyHeightToLastDescent: false, ApplyHeightToFirstAscent: false);

        tester.PumpWidget(new DefaultTextHeightBehavior(textHeightBehavior: behavior1, child: textWidget));

        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(behavior1, text.TextHeightBehavior);

        tester.PumpWidget(new DefaultTextHeightBehavior(textHeightBehavior: behavior2, child: textWidget));

        text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Equal(behavior2, text.TextHeightBehavior);
    }

    [Fact(DisplayName =
        "DefaultTextHeightBehavior.of(context) returns null if no DefaultTextHeightBehavior widget in tree")]
    public void DefaultTextHeightBehaviorOfContextReturnsNullIfNoDefaultTextHeightBehaviorWidget()
    {
        using var tester = new FrameworkDartTester();
        var textWidget = new Text("Hello", textDirection: TextDirection.Ltr);
        TextHeightBehavior? textHeightBehavior = null;

        tester.PumpWidget(new Builder(builder: context =>
        {
            textHeightBehavior = DefaultTextHeightBehavior.MaybeOf(context);
            return textWidget;
        }));

        Assert.Null(textHeightBehavior);
        RichText text = tester.FirstWidget<RichText>(Find.ByType<RichText>());
        Assert.NotNull(text);
        Assert.Null(text.TextHeightBehavior);
    }
}
