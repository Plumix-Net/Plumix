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

// Dart parity source: flutter/packages/flutter/test/widgets/multi_view_tree_updates_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MultiViewTreeUpdatesUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Widgets in view update as expected")]
    public void WidgetsInViewUpdateAsExpected()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget widget = new View(view: tester.View, child: new TestWidget());

        tester.PumpWidget(widget, wrapWithView: false);

        Finds.OneWidget(Find.Text("Hello"));
        Assert.Equal("Hello", tester.RenderObject<RenderParagraph>(Find.ByType<Text>()).Text.ToPlainText());

        tester.State<TestWidgetState>(Find.ByType<TestWidget>()).Text = "World";
        tester.Pump();
        Finds.Nothing(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("World"));
        Assert.Equal("World", tester.RenderObject<RenderParagraph>(Find.ByType<Text>()).Text.ToPlainText());

        tester.PumpWidget(new ViewCollection(views: [widget]), wrapWithView: false);
        Finds.Nothing(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("World"));
        Assert.Equal("World", tester.RenderObject<RenderParagraph>(Find.ByType<Text>()).Text.ToPlainText());

        tester.State<TestWidgetState>(Find.ByType<TestWidget>()).Text = "FooBar";
        tester.PumpWidget(widget, wrapWithView: false);
        Finds.Nothing(Find.Text("World"));
        Finds.OneWidget(Find.Text("FooBar"));
        Assert.Equal("FooBar", tester.RenderObject<RenderParagraph>(Find.ByType<Text>()).Text.ToPlainText());
    }

    [Fact(DisplayName = "Views in ViewAnchor update as expected")]
    public void ViewsInViewAnchorUpdateAsExpected()
    {
        using FrameworkDartTester tester = CreateTester();
        IEnumerable<string> RenderParagraphTexts()
        {
            return tester.RenderObjectList<RenderParagraph>(Find.ByType<Text>()).Select(r => r.Text.ToPlainText());
        }

        Key insideAnchoredViewKey = new UniqueKey();
        Key outsideAnchoredViewKey = new UniqueKey();
        Widget view = new View(view: new FakeView(tester.View), child: new TestWidget(key: insideAnchoredViewKey));

        tester.PumpWidget(new ViewAnchor(view: view, child: new TestWidget(key: outsideAnchoredViewKey)));

        Finds.NWidgets(Find.Text("Hello"), 2);
        Assert.Equal((string[])["Hello", "Hello"], RenderParagraphTexts());

        tester.State<TestWidgetState>(Find.ByKey(outsideAnchoredViewKey)).Text = "Guten";
        tester.State<TestWidgetState>(Find.ByKey(insideAnchoredViewKey)).Text = "Tag";
        tester.Pump();
        Finds.Nothing(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("Guten"));
        Finds.OneWidget(Find.Text("Tag"));
        Assert.Equal((string[])["Guten", "Tag"], RenderParagraphTexts());

        tester.State<TestWidgetState>(Find.ByKey(insideAnchoredViewKey)).Text = "Abend";
        tester.Pump();
        Finds.Nothing(Find.Text("Tag"));
        Finds.OneWidget(Find.Text("Guten"));
        Finds.OneWidget(Find.Text("Abend"));
        Assert.Equal((string[])["Guten", "Abend"], RenderParagraphTexts());

        tester.State<TestWidgetState>(Find.ByKey(outsideAnchoredViewKey)).Text = "Schönen";
        tester.Pump();
        Finds.Nothing(Find.Text("Guten"));
        Finds.OneWidget(Find.Text("Schönen"));
        Finds.OneWidget(Find.Text("Abend"));
        Assert.Equal((string[])["Schönen", "Abend"], RenderParagraphTexts());

        tester.State<TestWidgetState>(Find.ByKey(insideAnchoredViewKey)).Text = "Tag";
        tester.PumpWidget(new ViewAnchor(
            view: new ViewCollection(views: [view]),
            child: new TestWidget(key: outsideAnchoredViewKey)));
        tester.Pump();
        Finds.Nothing(Find.Text("Abend"));
        Finds.OneWidget(Find.Text("Schönen"));
        Finds.OneWidget(Find.Text("Tag"));
        Assert.Equal((string[])["Schönen", "Tag"], RenderParagraphTexts());

        tester.State<TestWidgetState>(Find.ByKey(insideAnchoredViewKey)).Text = "Morgen";
        tester.PumpWidget(new SizedBox(child: new ViewAnchor(
            view: new ViewCollection(views: [view]),
            child: new TestWidget(key: outsideAnchoredViewKey))));
        tester.Pump();
        Finds.Nothing(Find.Text("Schönen"));
        // The `outsideAnchoredViewKey` is not a global key, its state is lost in the move above.
        Finds.Nothing(Find.Text("Tag"));
        Finds.OneWidget(Find.Text("Hello"));
        Finds.OneWidget(Find.Text("Morgen"));
        Assert.Equal((string[])["Hello", "Morgen"], RenderParagraphTexts());
    }

    private sealed class TestWidget : StatefulWidget
    {
        public TestWidget(Key? key = null) : base(key: key)
        {
        }

        public override State CreateState() => new TestWidgetState();
    }

    private sealed class TestWidgetState : State<TestWidget>
    {
        private string _text = "Hello";

        public string Text
        {
            get => _text;
            set
            {
                if (_text == value)
                {
                    return;
                }
                SetState(() => _text = value);
            }
        }

        public override Widget Build(BuildContext context)
        {
            return new Text(Text, textDirection: TextDirection.Ltr);
        }
    }
}
