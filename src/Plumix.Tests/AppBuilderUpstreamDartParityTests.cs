using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/app_builder_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class AppBuilderUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "builder doesn't get called if app doesn't change")]
    public void BuilderDoesnTGetCalledIfAppDoesnTChange()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        Widget app = new MaterialApp(
            home: new Placeholder(),
            builder: (context, child) =>
            {
                log.Add("build");
                Assert.Equal(TextDirection.Ltr, Directionality.Of(context));
                Assert.IsAssignableFrom<FocusScope>(child);
                return new Placeholder();
            });
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Rtl, child: app));
        Assert.Equal(new List<string> { "build" }, log);
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: app));
        Assert.Equal(new List<string> { "build" }, log);
    }

    [Fact(DisplayName = "builder doesn't get called if app doesn't change")]
    public void BuilderDoesnTGetCalledIfAppDoesnTChange2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> log = [];
        tester.PumpWidget(new MaterialApp(
            home: new Builder(builder: context =>
            {
                log.Add("build");
                Assert.Equal(TextDirection.Rtl, Directionality.Of(context));
                return new Placeholder();
            }),
            builder: (_, child) =>
            {
                return new Directionality(textDirection: TextDirection.Rtl, child: child!);
            }));
        Assert.Equal(new List<string> { "build" }, log);
    }
}
