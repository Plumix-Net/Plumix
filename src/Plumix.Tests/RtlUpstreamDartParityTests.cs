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

// Dart parity source: flutter/packages/flutter/test/widgets/rtl_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RtlUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Padding RTL")]
    public void PaddingRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Padding(insets: EdgeInsetsDirectional.Only(start: 10.0), child: new Placeholder());
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: child));
        Assert.Equal(new Offset(10.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: child));
        Assert.Equal(Offset.Zero, tester.GetTopLeft(Find.ByType<Placeholder>()));

        tester.PumpWidget(new Padding(
            key: new GlobalObjectKey<State>(new object()),
            insets: EdgeInsets.Only(left: 1.0)));
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Rtl,
            child: new Padding(
                key: new GlobalObjectKey<State>(new object()),
                insets: EdgeInsetsDirectional.Only(start: 1.0))));
        tester.PumpWidget(new Padding(
            key: new GlobalObjectKey<State>(new object()),
            insets: EdgeInsets.Only(left: 1.0)));
    }

    [Fact(DisplayName = "Container padding/margin RTL")]
    public void ContainerPaddingMarginRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Container(
            padding: EdgeInsetsDirectional.Only(start: 6.0),
            margin: EdgeInsetsDirectional.Only(end: 20.0, start: 4.0),
            child: new Placeholder());
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: child));
        Assert.Equal(new Offset(10.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 0.0), tester.GetTopRight(Find.ByType<Placeholder>()));
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: child));
        Assert.Equal(new Offset(20.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(790.0, 0.0), tester.GetTopRight(Find.ByType<Placeholder>()));
    }

    [Fact(DisplayName = "Container padding/margin mixed RTL/absolute")]
    public void ContainerPaddingMarginMixedRTLAbsolute()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget child = new Container(
            padding: EdgeInsets.Only(left: 6.0),
            margin: EdgeInsetsDirectional.Only(end: 20.0, start: 4.0),
            child: new Placeholder());
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: child));
        Assert.Equal(new Offset(10.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(780.0, 0.0), tester.GetTopRight(Find.ByType<Placeholder>()));
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: child));
        Assert.Equal(new Offset(26.0, 0.0), tester.GetTopLeft(Find.ByType<Placeholder>()));
        Assert.Equal(new Offset(796.0, 0.0), tester.GetTopRight(Find.ByType<Placeholder>()));
    }

    [DebugOnlyFact(DisplayName = "EdgeInsetsDirectional without Directionality")]
    public void EdgeInsetsDirectionalWithoutDirectionality()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Padding(insets: EdgeInsetsDirectional.Only(start: 1.0)));
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }
}
