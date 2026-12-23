using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/app_navigator_key_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class AppNavigatorKeyUpstreamDartParityTests
{
    [Fact(DisplayName = "WidgetsApp.navigatorKey")]
    public void WidgetsAppNavigatorKey()
    {
        using var tester = new FrameworkDartTester();
        var key = new LabeledGlobalKey<NavigatorState>(null);
        tester.PumpWidget(new WidgetsApp(
            navigatorKey: key,
            color: new Color(0xFF112233),
            onGenerateRoute: GenerateRoute));
        Assert.IsAssignableFrom<NavigatorState>(key.CurrentState);
        tester.PumpWidget(new WidgetsApp(color: new Color(0xFF112233), onGenerateRoute: GenerateRoute));
        Assert.Null(key.CurrentState);
        tester.PumpWidget(new WidgetsApp(
            navigatorKey: key,
            color: new Color(0xFF112233),
            onGenerateRoute: GenerateRoute));
        Assert.IsAssignableFrom<NavigatorState>(key.CurrentState);
    }

    private static Route GenerateRoute(RouteSettings settings) => new PageRouteBuilder(
        settings: settings,
        pageBuilder: (context, animation1, animation2) => new Placeholder());
}
