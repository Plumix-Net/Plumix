using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/painting/text_span_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextSpanDartParityTests
{
    [Fact(DisplayName = "TextSpan equals")]
    public void TextSpanEquals()
    {
        var a1 = new TextSpan(text: "a");
        var a2 = new TextSpan(text: "a");
        var b1 = new TextSpan(children: [a1]);
        var b2 = new TextSpan(children: [a2]);
        var c1 = new TextSpan();
        var c2 = new TextSpan();

        Assert.Equal(a1, a2);
        Assert.Equal(b1, b2);
        Assert.Equal(c1, c2);

        Assert.NotEqual(a1, b2);
        Assert.NotEqual(b1, c2);
        Assert.NotEqual(c1, a2);

        Assert.NotEqual(a1, c2);
        Assert.NotEqual(b1, a2);
        Assert.NotEqual(c1, b2);

        void Callback1(PointerEnterEvent _)
        {
        }
        void Callback2(PointerEnterEvent _)
        {
        }

        var d1 = new TextSpan(text: "a", onEnter: Callback1);
        var d2 = new TextSpan(text: "a", onEnter: Callback1);
        var d3 = new TextSpan(text: "a", onEnter: Callback2);
        var e1 = new TextSpan(text: "a", onEnter: Callback2, mouseCursor: SystemMouseCursors.Forbidden);
        var e2 = new TextSpan(text: "a", onEnter: Callback2, mouseCursor: SystemMouseCursors.Forbidden);

        Assert.NotEqual(a1, d1);
        Assert.Equal(d1, d2);
        Assert.NotEqual(d2, d3);
        Assert.NotEqual(d3, e1);
        Assert.Equal(e1, e2);
    }

    [DebugOnlyFact(DisplayName = "TextSpan toStringDeep")]
    public void TextSpanToStringDeep()
    {
        var test = new TextSpan(
            text: "a",
            style: new TextStyle(FontSize: 10.0),
            children: [new TextSpan(text: "b", children: [new TextSpan()]), new TextSpan(text: "c")]);
        Assert.Equal(
            "TextSpan:\n"
                + "  inherit: true\n"
                + "  size: 10.0\n"
                + "  \"a\"\n"
                + "  TextSpan:\n"
                + "    \"b\"\n"
                + "    TextSpan:\n"
                + "      (empty)\n"
                + "  TextSpan:\n"
                + "    \"c\"\n",
            test.ToStringDeep());
    }

    [DebugOnlyFact(DisplayName = "TextSpan toStringDeep for mouse")]
    public void TextSpanToStringDeepForMouse()
    {
        var test1 = new TextSpan(text: "a");
        Assert.Equal("TextSpan:\n" + "  \"a\"\n", test1.ToStringDeep());

        var test2 = new TextSpan(
            text: "a",
            onEnter: _ => { },
            onExit: _ => { },
            mouseCursor: SystemMouseCursors.Forbidden);
        Assert.Equal(
            "TextSpan:\n"
                + "  \"a\"\n"
                + "  callbacks: enter, exit\n"
                + "  mouseCursor: SystemMouseCursor(forbidden)\n",
            test2.ToStringDeep());
    }

    [Fact(DisplayName = "TextSpan toPlainText")]
    public void TextSpanToPlainText()
    {
        var textSpan = new TextSpan(text: "a", children: [new TextSpan(text: "b"), new TextSpan(text: "c")]);
        Assert.Equal("abc", textSpan.ToPlainText());
    }

    [Fact(DisplayName = "WidgetSpan toPlainText")]
    public void WidgetSpanToPlainText()
    {
        var textSpan = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: new SizedBox(width: 10.0, height: 10.0)),
                new TextSpan(text: "c"),
            ]);
        Assert.Equal("ab\ufffcc", textSpan.ToPlainText());
    }

    [Fact(DisplayName = "TextSpan toPlainText with semanticsLabel")]
    public void TextSpanToPlainTextWithSemanticsLabel()
    {
        var textSpan = new TextSpan(
            text: "a",
            children: [new TextSpan(text: "b", semanticsLabel: "foo"), new TextSpan(text: "c")]);
        Assert.Equal("afooc", textSpan.ToPlainText());
        Assert.Equal("abc", textSpan.ToPlainText(includeSemanticsLabels: false));
    }

    [Fact(DisplayName = "TextSpan widget change test")]
    public void TextSpanWidgetChangeTest()
    {
        var textSpan1 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: new SizedBox(width: 10.0, height: 10.0)),
                new TextSpan(text: "c"),
            ]);

        var textSpan2 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: new SizedBox(width: 10.0, height: 10.0)),
                new TextSpan(text: "c"),
            ]);

        var textSpan3 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: new SizedBox(width: 11.0, height: 10.0)),
                new TextSpan(text: "c"),
            ]);

        var textSpan4 = new TextSpan(
            text: "a",
            children: [new TextSpan(text: "b"), new WidgetSpan(child: new Text("test")), new TextSpan(text: "c")]);

        var textSpan5 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: new Text("different!")),
                new TextSpan(text: "c"),
            ]);

        var textSpan6 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: new SizedBox(width: 10.0, height: 10.0), alignment: PlaceholderAlignment.Top),
                new TextSpan(text: "c"),
            ]);

        Assert.Equal(RenderComparison.Layout, textSpan1.CompareTo(textSpan3));
        Assert.Equal(RenderComparison.Layout, textSpan1.CompareTo(textSpan4));
        Assert.Equal(RenderComparison.Identical, textSpan1.CompareTo(textSpan1));
        Assert.Equal(RenderComparison.Identical, textSpan2.CompareTo(textSpan2));
        Assert.Equal(RenderComparison.Identical, textSpan3.CompareTo(textSpan3));
        Assert.Equal(RenderComparison.Layout, textSpan2.CompareTo(textSpan3));
        Assert.Equal(RenderComparison.Layout, textSpan4.CompareTo(textSpan5));
        Assert.Equal(RenderComparison.Layout, textSpan3.CompareTo(textSpan5));
        Assert.Equal(RenderComparison.Layout, textSpan2.CompareTo(textSpan5));
        Assert.Equal(RenderComparison.Layout, textSpan1.CompareTo(textSpan5));
        Assert.Equal(RenderComparison.Layout, textSpan1.CompareTo(textSpan6));
    }

    [Fact(DisplayName = "TextSpan nested widget change test")]
    public void TextSpanNestedWidgetChangeTest()
    {
        var textSpan1 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: Text.Rich(new TextSpan(
                    children:
                    [
                        new WidgetSpan(child: new SizedBox(width: 10.0, height: 10.0)),
                        new TextSpan(text: "The sky is falling :)"),
                    ]))),
                new TextSpan(text: "c"),
            ]);

        var textSpan2 = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: Text.Rich(new TextSpan(
                    children:
                    [
                        new WidgetSpan(child: new SizedBox(width: 10.0, height: 11.0)),
                        new TextSpan(text: "The sky is falling :)"),
                    ]))),
                new TextSpan(text: "c"),
            ]);

        Assert.Equal(RenderComparison.Layout, textSpan1.CompareTo(textSpan2));
        Assert.Equal(RenderComparison.Identical, textSpan1.CompareTo(textSpan1));
        Assert.Equal(RenderComparison.Identical, textSpan2.CompareTo(textSpan2));
    }

    [Fact(DisplayName = "GetSpanForPosition")]
    public void GetSpanForPosition()
    {
        var textSpan = new TextSpan(
            text: "",
            children:
            [
                new TextSpan(text: "", children: [new TextSpan(text: "a")]),
                new TextSpan(text: "b"),
                new TextSpan(text: "c"),
            ]);

        Assert.Equal("a", ((TextSpan?)textSpan.GetSpanForPosition(new TextPosition(Offset: 0)))?.Text);
        Assert.Equal("b", ((TextSpan?)textSpan.GetSpanForPosition(new TextPosition(Offset: 1)))?.Text);
        Assert.Equal("c", ((TextSpan?)textSpan.GetSpanForPosition(new TextPosition(Offset: 2)))?.Text);
        Assert.Null(((TextSpan?)textSpan.GetSpanForPosition(new TextPosition(Offset: 3)))?.Text);
    }

    [Fact(DisplayName = "GetSpanForPosition with WidgetSpan")]
    public void GetSpanForPositionWithWidgetSpan()
    {
        var textSpan = new TextSpan(
            text: "a",
            children:
            [
                new TextSpan(text: "b"),
                new WidgetSpan(child: Text.Rich(new TextSpan(
                    children:
                    [
                        new WidgetSpan(child: new SizedBox(width: 10.0, height: 10.0)),
                        new TextSpan(text: "The sky is falling :)"),
                    ]))),
                new TextSpan(text: "c"),
            ]);

        Assert.Equal(typeof(TextSpan), textSpan.GetSpanForPosition(new TextPosition(Offset: 0))!.GetType());
        Assert.Equal(typeof(TextSpan), textSpan.GetSpanForPosition(new TextPosition(Offset: 1))!.GetType());
        Assert.Equal(typeof(WidgetSpan), textSpan.GetSpanForPosition(new TextPosition(Offset: 2))!.GetType());
        Assert.Equal(typeof(TextSpan), textSpan.GetSpanForPosition(new TextPosition(Offset: 3))!.GetType());
    }

    [Fact(DisplayName = "TextSpan computeSemanticsInformation")]
    public void TextSpanComputeSemanticsInformation()
    {
        List<InlineSpanSemanticsInformation> collector = [];
        new TextSpan(text: "aaa", semanticsLabel: "bbb", semanticsIdentifier: "ccc").ComputeSemanticsInformation(
            collector);
        Assert.Equal("aaa", collector[0].Text);
        Assert.Equal("bbb", collector[0].SemanticsLabel);
        Assert.Equal("ccc", collector[0].SemanticsIdentifier);
    }

    [Fact(DisplayName = "TextSpan visitDirectChildren")]
    public void TextSpanVisitDirectChildren()
    {
        List<InlineSpan> DirectChildrenOf(InlineSpan root)
        {
            List<InlineSpan> visitOrder = [];
            root.VisitDirectChildren(span =>
            {
                visitOrder.Add(span);
                return true;
            });
            return visitOrder;
        }

        var leaf1 = new TextSpan(text: "leaf1");
        var leaf2 = new TextSpan(text: "leaf2");

        var branch1 = new TextSpan(children: [leaf1, leaf2]);
        var branch2 = new TextSpan(text: "branch2");

        var root = new TextSpan(children: [branch1, branch2]);

        Assert.Equal((TextSpan[])[branch1, branch2], DirectChildrenOf(root));
        Assert.Equal((TextSpan[])[leaf1, leaf2], DirectChildrenOf(branch1));
        Assert.Empty(DirectChildrenOf(branch2));
        Assert.Empty(DirectChildrenOf(leaf1));
        Assert.Empty(DirectChildrenOf(leaf2));

        int? IndexInTree(InlineSpan target)
        {
            int index = 0;
            bool FindInSubtree(InlineSpan subtreeRoot)
            {
                if (ReferenceEquals(target, subtreeRoot))
                {
                    // return false to stop traversal.
                    return false;
                }
                index += 1;
                return subtreeRoot.VisitDirectChildren(FindInSubtree);
            }

            return FindInSubtree(root) ? null : index;
        }

        Assert.Equal(0, IndexInTree(root));
        Assert.Equal(1, IndexInTree(branch1));
        Assert.Equal(2, IndexInTree(leaf1));
        Assert.Equal(3, IndexInTree(leaf2));
        Assert.Equal(4, IndexInTree(branch2));
        Assert.Null(IndexInTree(new TextSpan(text: "foobar")));
    }

    [DebugOnlyFact(DisplayName = "handles mouse cursor")]
    public void HandlesMouseCursor()
    {
        using var tester = new FrameworkDartTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: Text.Rich(
                new TextSpan(
                    text: "xxxxx",
                    children:
                    [
                        new TextSpan(text: "yyyyy", mouseCursor: SystemMouseCursors.Forbidden),
                        new TextSpan(text: "xxxxx"),
                    ]),
                textAlign: TextAlign.Center))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        MouseCursor? Cursor() => RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(gesture.Pointer);

        gesture.MoveTo(tester.GetCenter(Find.ByType<RichText>()) - new Offset(40.0, 0.0));
        Assert.Equal(SystemMouseCursors.Basic, Cursor());

        gesture.MoveTo(tester.GetCenter(Find.ByType<RichText>()));
        Assert.Equal(SystemMouseCursors.Forbidden, Cursor());

        gesture.MoveTo(tester.GetCenter(Find.ByType<RichText>()) + new Offset(40.0, 0.0));
        Assert.Equal(SystemMouseCursors.Basic, Cursor());
    }

    [Fact(DisplayName = "handles onEnter and onExit")]
    public void HandlesOnEnterAndOnExit()
    {
        using var tester = new FrameworkDartTester();
        List<PointerEvent> logEvents = [];
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Center(child: Text.Rich(
                new TextSpan(
                    text: "xxxxx",
                    children:
                    [
                        new TextSpan(
                            text: "yyyyy",
                            onEnter: @event => logEvents.Add(@event),
                            onExit: @event => logEvents.Add(@event)),
                        new TextSpan(text: "xxxxx"),
                    ]),
                textAlign: TextAlign.Center))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        gesture.MoveTo(tester.GetCenter(Find.ByType<RichText>()) - new Offset(40.0, 0.0));
        Assert.Empty(logEvents);

        gesture.MoveTo(tester.GetCenter(Find.ByType<RichText>()));
        Assert.Equal(1, logEvents.Count);
        Assert.IsAssignableFrom<PointerEnterEvent>(logEvents[0]);

        gesture.MoveTo(tester.GetCenter(Find.ByType<RichText>()) + new Offset(40.0, 0.0));
        Assert.Equal(2, logEvents.Count);
        Assert.IsAssignableFrom<PointerExitEvent>(logEvents[1]);
    }

    [Fact(DisplayName = "TextSpan can compute StringAttributes")]
    public void TextSpanCanComputeStringAttributes()
    {
        using var tester = new FrameworkDartTester();
        var span = new TextSpan(
            text: "aaaaa",
            spellOut: true,
            children:
            [
                new TextSpan(text: "yyyyy", locale: "es-MX"),
                new TextSpan(
                    text: "xxxxx",
                    spellOut: false,
                    children: [new TextSpan(text: "zzzzz"), new TextSpan(text: "bbbbb", spellOut: true)]),
            ]);
        List<InlineSpanSemanticsInformation> collector = [];
        span.ComputeSemanticsInformation(collector);
        Assert.Equal(5, collector.Count);
        Assert.Equal(1, collector[0].StringAttributes.Count);
        Assert.IsAssignableFrom<SpellOutStringAttribute>(collector[0].StringAttributes[0]);
        Assert.Equal(new TextRange(Start: 0, End: 5), collector[0].StringAttributes[0].Range);
        Assert.Equal(2, collector[1].StringAttributes.Count);
        Assert.IsAssignableFrom<SpellOutStringAttribute>(collector[1].StringAttributes[0]);
        Assert.Equal(new TextRange(Start: 0, End: 5), collector[1].StringAttributes[0].Range);
        Assert.IsAssignableFrom<LocaleStringAttribute>(collector[1].StringAttributes[1]);
        Assert.Equal(new TextRange(Start: 0, End: 5), collector[1].StringAttributes[1].Range);
        var localeStringAttribute = (LocaleStringAttribute)collector[1].StringAttributes[1];
        Assert.Equal("es-MX", localeStringAttribute.Locale);
        Assert.Equal(0, collector[2].StringAttributes.Count);
        Assert.Equal(0, collector[3].StringAttributes.Count);
        Assert.Equal(1, collector[4].StringAttributes.Count);
        Assert.IsAssignableFrom<SpellOutStringAttribute>(collector[4].StringAttributes[0]);
        Assert.Equal(new TextRange(Start: 0, End: 5), collector[4].StringAttributes[0].Range);

        List<InlineSpanSemanticsInformation> combined = InlineSpan.CombineSemanticsInfo(collector);
        Assert.Equal(1, combined.Count);
        Assert.Equal(4, combined[0].StringAttributes.Count);
        Assert.IsAssignableFrom<SpellOutStringAttribute>(combined[0].StringAttributes[0]);
        Assert.Equal(new TextRange(Start: 0, End: 5), combined[0].StringAttributes[0].Range);
        Assert.IsAssignableFrom<SpellOutStringAttribute>(combined[0].StringAttributes[1]);
        Assert.Equal(new TextRange(Start: 5, End: 10), combined[0].StringAttributes[1].Range);
        Assert.IsAssignableFrom<LocaleStringAttribute>(combined[0].StringAttributes[2]);
        Assert.Equal(new TextRange(Start: 5, End: 10), combined[0].StringAttributes[2].Range);
        var combinedLocaleStringAttribute = (LocaleStringAttribute)combined[0].StringAttributes[2];
        Assert.Equal("es-MX", combinedLocaleStringAttribute.Locale);
        Assert.IsAssignableFrom<SpellOutStringAttribute>(combined[0].StringAttributes[3]);
        Assert.Equal(new TextRange(Start: 20, End: 25), combined[0].StringAttributes[3].Range);
    }
}
