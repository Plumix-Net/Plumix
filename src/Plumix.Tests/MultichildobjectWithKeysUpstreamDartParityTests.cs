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

// Dart parity source: flutter/packages/flutter/test/widgets/multichildobject_with_keys_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MultichildobjectWithKeysUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Render and element tree stay in sync when keyed children move around")]
    public void RenderAndElementTreeStayInSyncWhenKeyedChildrenMoveAround()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/48855.
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("0", key: new ValueKey<int>(0)),
                    new Text("1", key: new ValueKey<int>(1)),
                    new Text("2", key: new ValueKey<int>(2)),
                    new Text("3", key: new ValueKey<int>(3)),
                    new Text("4", key: new ValueKey<int>(4)),
                    new Text("5", key: new ValueKey<int>(5)),
                    new Text("6", key: new ValueKey<int>(6)),
                    new Text("7", key: new ValueKey<int>(7)),
                    new Text("8", key: new ValueKey<int>(8)),
                ])));

        Assert.Equal(
            (string[])["0", "1", "2", "3", "4", "5", "6", "7", "8"],
            GetChildOrder(tester.RenderObject<RenderFlex>(Find.ByType<Column>())));

        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Column(
                children:
                [
                    new Text("0", key: new ValueKey<int>(0)),
                    new Text("6", key: new ValueKey<int>(6)),
                    new Text("7", key: new ValueKey<int>(7)),
                    new Text("8", key: new ValueKey<int>(8)),
                    new Text("1", key: new ValueKey<int>(1)),
                    new Text("2", key: new ValueKey<int>(2)),
                    new Text("3", key: new ValueKey<int>(3)),
                    new Text("4", key: new ValueKey<int>(4)),
                    new Text("5", key: new ValueKey<int>(5)),
                ])));

        Assert.Equal(
            (string[])["0", "6", "7", "8", "1", "2", "3", "4", "5"],
            GetChildOrder(tester.RenderObject<RenderFlex>(Find.ByType<Column>())));
    }

    [DebugOnlyFact(DisplayName =
        "Building a new MultiChildRenderObjectElement with children having duplicated keys throws")]
    public void BuildingANewMultiChildRenderObjectElementWithChildrenHavingDuplicatedKeysThrows()
    {
        using FrameworkDartTester tester = CreateTester();
        var duplicatedKey = new ValueKey<int>(1);

        tester.PumpWidget(new Column(
            children:
            [
                new Text("Text 1", textDirection: TextDirection.Ltr, key: duplicatedKey),
                new Text("Text 2", textDirection: TextDirection.Ltr, key: duplicatedKey),
            ]));

        FlutterError actual1 = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.StartsWith("Duplicate keys found.", actual1.Message);
    }

    [DebugOnlyFact(DisplayName =
        "Updating a MultiChildRenderObjectElement to have children with duplicated keys throws")]
    public void UpdatingAMultiChildRenderObjectElementToHaveChildrenWithDuplicatedKeysThrows()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/81541
        var key1 = new ValueKey<int>(1);
        var key2 = new ValueKey<int>(2);

        void BuildWithKey(Key key)
        {
            tester.PumpWidget(new Column(
                children:
                [
                    new Text("Text 1", textDirection: TextDirection.Ltr, key: key1),
                    new Text("Text 2", textDirection: TextDirection.Ltr, key: key),
                ]));
        }

        // Initial build with two different keys.
        BuildWithKey(key2);
        Assert.Null(tester.TakeException());

        // Subsequent build with duplicated keys.
        BuildWithKey(key1);
        FlutterError actual2 = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.StartsWith("Duplicate keys found.", actual2.Message);
    }

    private static List<string> GetChildOrder(RenderFlex flex)
    {
        List<string> childOrder = [];
        flex.VisitChildren(child => childOrder.Add(((TextSpan)((RenderParagraph)child).Text).Text!));
        return childOrder;
    }
}
