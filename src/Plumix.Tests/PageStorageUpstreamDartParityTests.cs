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

// Dart parity source: flutter/packages/flutter/test/widgets/page_storage_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PageStorageUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PageStorage read and write")]
    public void PageStorageReadAndWrite()
    {
        using FrameworkDartTester tester = CreateTester();
        Key builderKey = new PageStorageKey<string>("builderKey");
        StateSetter setState = null!;
        int storedValue = 0;

        tester.PumpWidget(new TestWidgetsApp(home: new StatefulBuilder(
            key: builderKey,
            builder: (context, setter) =>
            {
                PageStorage.Of(context).WriteState(context, storedValue);
                setState = setter;
                return new Center(child: new Text($"storedValue: {storedValue}"));
            })));

        Element builderElement = tester.Element(Find.ByKey(builderKey));
        Assert.NotNull(PageStorage.Of(builderElement));
        Assert.Equal(storedValue, PageStorage.Of(builderElement).ReadState(builderElement));

        setState(() => storedValue = 1);
        tester.Pump();
        Assert.Equal(storedValue, PageStorage.Of(builderElement).ReadState(builderElement));
    }

    [Fact(DisplayName = "PageStorage read and write by identifier")]
    public void PageStorageReadAndWriteByIdentifier()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter setState = null!;
        int storedValue = 0;

        Widget BuildWidthKey(Key key)
        {
            return new TestWidgetsApp(home: new StatefulBuilder(
                key: key,
                builder: (context, setter) =>
                {
                    PageStorage.Of(context).WriteState(context, storedValue, identifier: 123);
                    setState = setter;
                    return new Center(child: new Text($"storedValue: {storedValue}"));
                }));
        }

        var key = new ValueKey<string>("Key one");
        tester.PumpWidget(BuildWidthKey(key));
        Element builderElement = tester.Element(Find.ByKey(key));
        Assert.NotNull(PageStorage.Of(builderElement));
        Assert.Null(PageStorage.Of(builderElement).ReadState(builderElement));
        Assert.Equal(storedValue, PageStorage.Of(builderElement).ReadState(builderElement, identifier: 123));

        // New StatefulBuilder widget - different key - but the same PageStorage identifier.
        key = new ValueKey<string>("Key two");
        tester.PumpWidget(BuildWidthKey(key));
        builderElement = tester.Element(Find.ByKey(key));
        Assert.NotNull(PageStorage.Of(builderElement));
        Assert.Null(PageStorage.Of(builderElement).ReadState(builderElement));
        Assert.Equal(storedValue, PageStorage.Of(builderElement).ReadState(builderElement, identifier: 123));

        setState(() => storedValue = 1);
        tester.Pump();
        Assert.Equal(storedValue, PageStorage.Of(builderElement).ReadState(builderElement, identifier: 123));
    }
}
