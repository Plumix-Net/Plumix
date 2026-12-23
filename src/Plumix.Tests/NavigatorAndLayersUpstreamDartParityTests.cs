using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/navigator_and_layers_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class NavigatorAndLayersUpstreamDartParityTests
{
    [Fact(DisplayName = "Do we paint when coming back from a navigation")]
    public void DoWePaintWhenComingBackFromANavigation()
    {
        using var tester = new FrameworkDartTester();
        List<string> log = [];
        log.Add("0");
        tester.PumpWidget(new TestWidgetsApp(routes: new Dictionary<string, WidgetBuilder>
        {
            ["/"] = (BuildContext context) => new RepaintBoundary(
                child: new RepaintBoundary(child: new FrameworkDartFlipWidget(
                    left: new CustomPaint(painter: new TestCustomPainter(log: log, name: "left")),
                    right: new CustomPaint(painter: new TestCustomPainter(log: log, name: "right"))))),
            ["/second"] = (BuildContext context) => new Container(),
        }));
        log.Add("1");
        NavigatorState navigator = tester.State<NavigatorState>(Find.ByType<Navigator>());
        navigator.PushNamed("/second");
        log.Add("2");
        Assert.Equal(2, tester.PumpAndSettle(TimeSpan.FromMinutes(1)));
        log.Add("3");
        FrameworkDartTestWidgets.FlipStatefulWidget(tester, skipOffstage: false);
        log.Add("4");
        navigator.Pop();
        log.Add("5");
        Assert.Equal(2, tester.PumpAndSettle(TimeSpan.FromMinutes(1)));
        log.Add("6");
        FrameworkDartTestWidgets.FlipStatefulWidget(tester);
        Assert.Equal(1, tester.PumpAndSettle());
        log.Add("7");
        Assert.Equal((string[])["0", "left", "1", "2", "3", "4", "5", "right", "6", "left", "7"], log);
    }

    private sealed class TestCustomPainter : CustomPainter
    {
        public List<string> Log { get; }

        public string Name { get; }

        public TestCustomPainter(List<string> log, string name)
        {
            Log = log;
            Name = name;
        }

        public override void Paint(Canvas canvas, Size size)
        {
            Log.Add(Name);
        }

        public override bool ShouldRepaint(CustomPainter oldPainter)
        {
            return Name != ((TestCustomPainter)oldPainter).Name || Log != ((TestCustomPainter)oldPainter).Log;
        }
    }
}
