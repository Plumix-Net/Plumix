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

// Dart parity source: flutter/packages/flutter/test/widgets/directionality_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DirectionalityUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Directionality")]
    public void DirectionalityTest()
    {
        using FrameworkDartTester tester = CreateTester();
        List<TextDirection> log = [];
        Widget inner = new Builder(builder: context =>
        {
            log.Add(Directionality.Of(context));
            return new Placeholder();
        });
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: inner));
        Assert.Equal((TextDirection[])[TextDirection.Ltr], log);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: inner));
        Assert.Equal((TextDirection[])[TextDirection.Ltr], log);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: inner));
        Assert.Equal((TextDirection[])[TextDirection.Ltr, TextDirection.Rtl], log);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: inner));
        Assert.Equal((TextDirection[])[TextDirection.Ltr, TextDirection.Rtl], log);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: inner));
        Assert.Equal((TextDirection[])[TextDirection.Ltr, TextDirection.Rtl, TextDirection.Ltr], log);
    }

    [Fact(DisplayName = "Directionality default")]
    public void DirectionalityDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        bool good = false;
        tester.PumpWidget(new Builder(builder: context =>
        {
            Assert.Null(Directionality.MaybeOf(context));
            good = true;
            return new Placeholder();
        }));
        Assert.True(good);
    }

    [Fact(DisplayName = "Directionality.maybeOf")]
    public void DirectionalityMaybeOf()
    {
        using FrameworkDartTester tester = CreateTester();
        var hasDirectionality = new LabeledGlobalKey<State>(null);
        var noDirectionality = new LabeledGlobalKey<State>(null);
        tester.PumpWidget(new Container(
            key: noDirectionality,
            child: new Directionality(
                textDirection: TextDirection.Rtl,
                child: new Container(key: hasDirectionality))));
        Assert.Null(Directionality.MaybeOf(noDirectionality.CurrentContext!));
        Assert.Equal(TextDirection.Rtl, Directionality.MaybeOf(hasDirectionality.CurrentContext!));
    }
}
