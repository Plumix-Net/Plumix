using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/title_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TitleUpstreamDartParityTests
{
    [Fact(DisplayName = "toString control test")]
    public void ToStringControlTest()
    {
        using var tester = new FrameworkDartTester();
        Widget widget = new Title(color: new Color(0xFF00FF00), title: "Awesome app", child: new Container());
        Assert.Null(Record.Exception(() => { widget.ToString(); }));
    }

    [Fact(DisplayName = "should handle having no title")]
    public void ShouldHandleHavingNoTitle()
    {
        using var tester = new FrameworkDartTester();
        var widget = new Title(color: new Color(0xFF00FF00), child: new Container());
        Assert.Null(Record.Exception(() => { widget.ToString(); }));
        Assert.Equal("", widget.TitleText);
        Assert.Equal(new Color(0xFF00FF00), widget.Color);
    }

    [DebugOnlyFact(DisplayName = "should not allow non-opaque color")]
    public void ShouldNotAllowNonOpaqueColor()
    {
        using var tester = new FrameworkDartTester();
        Assert.ThrowsAny<AssertionError>(() => new Title(color: new Color(0x00000000), child: new Container()));
    }

    [Fact(DisplayName = "should not pass \"null\" to setApplicationSwitcherDescription")]
    public void ShouldNotPassNullToSetApplicationSwitcherDescription()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];

        SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.AddTearDown(() => SystemChannels.Platform.SetPlatformMethodCallHandler(null));

        tester.PumpWidget(new Title(color: new Color(0xFF00FF00), child: new Container()));

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "SystemChrome.setApplicationSwitcherDescription",
            new Dictionary<string, object?>
            {
                ["label"] = "",
                ["primaryColor"] = 4278255360,
            },
            log.Single());
    }

    [Fact(DisplayName = "should call setApplicationSwitcherDescription once when widget is rebuilt with same values")]
    public void ShouldCallSetApplicationSwitcherDescriptionOnceWhenWidgetIsRebuiltWithSameValues()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];

        SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.AddTearDown(() => SystemChannels.Platform.SetPlatformMethodCallHandler(null));

        var title = new Title(color: new Color(0xFF00FF00), child: new Container());

        tester.PumpWidget(title);
        tester.PumpWidget(title);
        tester.PumpWidget(title);

        Assert.Equal(1, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "SystemChrome.setApplicationSwitcherDescription",
            new Dictionary<string, object?>
            {
                ["label"] = "",
                ["primaryColor"] = 4278255360,
            },
            log.Single());
    }

    [Fact(DisplayName = "should call setApplicationSwitcherDescription again only when title or color changes")]
    public void ShouldCallSetApplicationSwitcherDescriptionAgainOnlyWhenTitleOrColorChanges()
    {
        using var tester = new FrameworkDartTester();
        List<MethodCall> log = [];

        SystemChannels.Platform.SetPlatformMethodCallHandler((MethodCall methodCall) =>
        {
            log.Add(methodCall);
            return Task.FromResult<object?>(null);
        });

        tester.AddTearDown(() => SystemChannels.Platform.SetPlatformMethodCallHandler(null));

        var title = new Title(title: "title", color: new Color(0xFF00FF00), child: new Container());
        var title2 = new Title(title: "title2", color: new Color(0xFF00FF02), child: new Container());

        tester.PumpWidget(title);
        tester.PumpWidget(title);
        tester.PumpWidget(title2);
        tester.PumpWidget(title2);

        Assert.Equal(2, log.Count);
        WidgetsTestUtils.AssertMethodCall(
            "SystemChrome.setApplicationSwitcherDescription",
            new Dictionary<string, object?>
            {
                ["label"] = "title",
                ["primaryColor"] = 4278255360,
            },
            log[0]);
        WidgetsTestUtils.AssertMethodCall(
            "SystemChrome.setApplicationSwitcherDescription",
            new Dictionary<string, object?>
            {
                ["label"] = "title2",
                ["primaryColor"] = 4278255362,
            },
            log[^1]);
    }

}
