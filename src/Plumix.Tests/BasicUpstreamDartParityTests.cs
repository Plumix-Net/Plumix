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

// Dart parity source: flutter/packages/flutter/test/widgets/basic_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class BasicUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "PhysicalShape hit test")]
    public void HitTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new PhysicalShape(
            clipper: new ShapeBorderClipper(shape: new CircleBorder()),
            elevation: 2.0,
            color: new Color(0xFF0000FF),
            shadowColor: new Color(0xFF00FF00),
            child: new Container(color: new Color(0xFF0000FF))));

        RenderPhysicalShape renderPhysicalShape = tester.RenderObject<RenderPhysicalShape>(
            Find.ByType<PhysicalShape>());

        // The viewport is 800x600, the CircleBorder is centered and fits
        // the shortest edge, so we get a circle of radius 300, centered at
        // (400, 300).
        //
        // We test by sampling a few points around the left-most point of the
        // circle (100, 300).
        ExpectDoesNotHit(renderPhysicalShape, tester.HitTestOnBinding(new Offset(99.0, 300.0)));
        ExpectHits(renderPhysicalShape, tester.HitTestOnBinding(new Offset(100.0, 300.0)));
        ExpectDoesNotHit(renderPhysicalShape, tester.HitTestOnBinding(new Offset(100.0, 299.0)));
        ExpectDoesNotHit(renderPhysicalShape, tester.HitTestOnBinding(new Offset(100.0, 301.0)));
    }

    [Fact(DisplayName = "FractionalTranslation hit test - entirely inside the bounding box")]
    public void HitTestEntirelyInsideTheBoundingBox()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new LabeledGlobalKey<State>(null);
        bool pointerDown = false;

        tester.PumpWidget(new Center(child: new FractionalTranslation(
            translation: Offset.Zero,
            child: new Listener(
                onPointerDown: @event => pointerDown = true,
                child: new SizedBox(
                    key: key1,
                    width: 100.0,
                    height: 100.0,
                    child: new Container(color: new Color(0xFF0000FF)))))));
        Assert.False(pointerDown);
        tester.Tap(Find.ByKey(key1));
        Assert.True(pointerDown);
    }

    [Fact(DisplayName = "FractionalTranslation hit test - partially inside the bounding box")]
    public void HitTestPartiallyInsideTheBoundingBox()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new LabeledGlobalKey<State>(null);
        bool pointerDown = false;

        tester.PumpWidget(new Center(child: new FractionalTranslation(
            translation: new Offset(0.5, 0.5),
            child: new Listener(
                onPointerDown: @event => pointerDown = true,
                child: new SizedBox(
                    key: key1,
                    width: 100.0,
                    height: 100.0,
                    child: new Container(color: new Color(0xFF0000FF)))))));
        Assert.False(pointerDown);
        tester.Tap(Find.ByKey(key1));
        Assert.True(pointerDown);
    }

    [Fact(DisplayName = "FractionalTranslation hit test - completely outside the bounding box")]
    public void HitTestCompletelyOutsideTheBoundingBox()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new LabeledGlobalKey<State>(null);
        bool pointerDown = false;

        tester.PumpWidget(new Center(child: new FractionalTranslation(
            translation: new Offset(1.0, 1.0),
            child: new Listener(
                onPointerDown: @event => pointerDown = true,
                child: new SizedBox(
                    key: key1,
                    width: 100.0,
                    height: 100.0,
                    child: new Container(color: new Color(0xFF0000FF)))))));
        Assert.False(pointerDown);
        tester.Tap(Find.ByKey(key1));
        Assert.True(pointerDown);
    }

    [Fact(DisplayName = "Semantics Semantics can set attributed Text")]
    public void SemanticsCanSetAttributedText()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key,
                attributedLabel: new AttributedString(
                    "label",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 5))]),
                attributedValue: new AttributedString(
                    "value",
                    attributes:
                    [
                        new LocaleStringAttribute(
                            Range: new TextRange(Start: 0, End: 5),
                            Locale: "en-MX"),
                    ]),
                attributedHint: new AttributedString(
                    "hint",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 1, End: 2))]),
                child: new Placeholder())));
        AttributedString attributedLabel = tester.GetSemantics(Find.ByKey(key)).AttributedLabel;
        Assert.Equal("label", attributedLabel.String);
        Assert.Equal(1, attributedLabel.Attributes.Count);
        Assert.True(attributedLabel.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 0, End: 5), attributedLabel.Attributes[0].Range);

        AttributedString attributedValue = tester.GetSemantics(Find.ByKey(key)).AttributedValue;
        Assert.Equal("value", attributedValue.String);
        Assert.Equal(1, attributedValue.Attributes.Count);
        Assert.True(attributedValue.Attributes[0] is LocaleStringAttribute);
        var valueLocale = (LocaleStringAttribute)attributedValue.Attributes[0];
        Assert.Equal(new TextRange(Start: 0, End: 5), valueLocale.Range);
        Assert.Equal("en-MX", valueLocale.Locale);

        AttributedString attributedHint = tester.GetSemantics(Find.ByKey(key)).AttributedHint;
        Assert.Equal("hint", attributedHint.String);
        Assert.Equal(1, attributedHint.Attributes.Count);
        Assert.True(attributedHint.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 1, End: 2), attributedHint.Attributes[0].Range);
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role")]
    public void SemanticsDoesNotMergeRole()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, role: SemanticsRole.AlertDialog, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.Equal(SemanticsRole.AlertDialog, node2.Role);
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - text field")]
    public void SemanticsDoesNotMergeRoleTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, textField: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.IsTextField));
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - link")]
    public void SemanticsDoesNotMergeRoleLink()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, link: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.IsLink));
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - scopes route")]
    public void SemanticsDoesNotMergeRoleScopesRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, scopesRoute: true, explicitChildNodes: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.ScopesRoute));
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - header on web")]
    public void SemanticsDoesNotMergeRoleHeaderOnWeb()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, header: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 == node2);
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - image")]
    public void SemanticsDoesNotMergeRoleImage()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, image: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.IsImage));
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - slider")]
    public void SemanticsDoesNotMergeRoleSlider()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, slider: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.IsSlider));
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - keyboard key")]
    public void SemanticsDoesNotMergeRoleKeyboardKey()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, keyboardKey: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.IsKeyboardKey));
    }

    [Fact(DisplayName = "Semantics Semantics does not merge role - scopes route")]
    public void SemanticsSemanticsDoesNotMergeRoleScopesRoute()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.Dialog,
            child: new Semantics(key: key2, slider: true, child: new Placeholder())));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode node2 = tester.GetSemantics(Find.ByKey(key2));
        Assert.True(node1 != node2);
        Assert.Equal(SemanticsRole.Dialog, node1.Role);
        Assert.True(node2.GetSemanticsData().HasFlag(SemanticsFlags.IsSlider));
    }

    [Fact(DisplayName = "Semantics Semantics can set controls visibility of nodes")]
    public void SemanticsCanSetControlsVisibilityOfNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key,
            controlsNodes: new HashSet<string>((string[])["abc"]),
            child: new Placeholder()));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsData data = node.GetSemanticsData();
        Assert.Equal(1, data.ControlsNodes!.Count);
        Assert.Equal("abc", data.ControlsNodes!.First());
    }

    [Fact(DisplayName = "Semantics Semantics can set controls visibility of nodes")]
    public void SemanticsSemanticsCanSetControlsVisibilityOfNodes()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key,
            controlsNodes: new HashSet<string>((string[])["abc", "ghi"]),
            child: new Semantics(
                controlsNodes: new HashSet<string>((string[])["abc", "def"]),
                child: new Placeholder())));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsData data = node.GetSemanticsData();
        Assert.Equal(3, data.ControlsNodes!.Count);
        Assert.Equal(["abc", "ghi", "def"], data.ControlsNodes);
    }

    [Fact(DisplayName = "Semantics Semantics can set semantics input type")]
    public void SemanticsCanSetSemanticsInputType()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            inputType: SemanticsInputType.Phone,
            child: new SizedBox(width: 10.0, height: 10.0)));
        SemanticsNode node1 = tester.GetSemantics(Find.ByKey(key1));
        Assert.Equal(SemanticsInputType.Phone, node1.InputType);
    }

    [Fact(DisplayName = "Semantics Semantics can set alert rule")]
    public void SemanticsCanSetAlertRule()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Semantics(key: key, role: SemanticsRole.Alert, child: new Placeholder()));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsData data = node.GetSemanticsData();
        Assert.Equal(SemanticsRole.Alert, data.Role);
    }

    [Fact(DisplayName = "Semantics Semantics can set status rule")]
    public void SemanticsCanSetStatusRule()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Semantics(key: key, role: SemanticsRole.Status, child: new Placeholder()));
        SemanticsNode node = tester.GetSemantics(Find.ByKey(key));
        SemanticsData data = node.GetSemanticsData();
        Assert.Equal(SemanticsRole.Status, data.Role);
    }

    [Fact(DisplayName = "Semantics Semantics can merge attributed strings")]
    public void SemanticsCanMergeAttributedStrings()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key,
                attributedLabel: new AttributedString(
                    "label",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 5))]),
                attributedHint: new AttributedString(
                    "hint",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 1, End: 2))]),
                child: new Semantics(
                    attributedLabel: new AttributedString(
                        "label",
                        attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 5))]),
                    attributedHint: new AttributedString(
                        "hint",
                        attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 1, End: 2))]),
                    child: new Placeholder()))));
        AttributedString attributedLabel = tester.GetSemantics(Find.ByKey(key)).AttributedLabel;
        Assert.Equal("label\n" + "label", attributedLabel.String);
        Assert.Equal(2, attributedLabel.Attributes.Count);
        Assert.True(attributedLabel.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 0, End: 5), attributedLabel.Attributes[0].Range);
        Assert.True(attributedLabel.Attributes[1] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 6, End: 11), attributedLabel.Attributes[1].Range);

        AttributedString attributedHint = tester.GetSemantics(Find.ByKey(key)).AttributedHint;
        Assert.Equal("hint\n" + "hint", attributedHint.String);
        Assert.Equal(2, attributedHint.Attributes.Count);
        Assert.True(attributedHint.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 1, End: 2), attributedHint.Attributes[0].Range);
        Assert.True(attributedHint.Attributes[1] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 6, End: 7), attributedHint.Attributes[1].Range);
    }

    [Fact(DisplayName = "Semantics Semantics can use list and list item")]
    public void SemanticsCanUseListAndListItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        tester.PumpWidget(new Semantics(
            key: key1,
            role: SemanticsRole.List,
            container: true,
            child: new Semantics(key: key2, role: SemanticsRole.ListItem, container: true, child: new Placeholder())));
        SemanticsNode listNode = tester.GetSemantics(Find.ByKey(key1));
        SemanticsNode listItemNode = tester.GetSemantics(Find.ByKey(key2));

        Assert.Equal(SemanticsRole.List, listNode.Role);
        Assert.Equal(SemanticsRole.ListItem, listItemNode.Role);
    }

    [Fact(DisplayName = "Semantics Semantics can use form")]
    public void SemanticsCanUseForm()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        tester.PumpWidget(new Semantics(key: key1, role: SemanticsRole.Form, container: true));
        SemanticsNode formNode = tester.GetSemantics(Find.ByKey(key1));

        Assert.Equal(SemanticsRole.Form, formNode.Role);
    }

    [Fact(DisplayName = "Semantics Semantics can merge attributed strings with non attributed string")]
    public void SemanticsCanMergeAttributedStringsWithNonAttributedString()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                key: key,
                attributedLabel: new AttributedString(
                    "label1",
                    attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 0, End: 5))]),
                child: new Semantics(
                    label: "label2",
                    child: new Semantics(
                        attributedLabel: new AttributedString(
                            "label3",
                            attributes: [new SpellOutStringAttribute(Range: new TextRange(Start: 1, End: 3))]),
                        child: new Placeholder())))));
        AttributedString attributedLabel = tester.GetSemantics(Find.ByKey(key)).AttributedLabel;
        Assert.Equal("label1\n" + "label2\n" + "label3", attributedLabel.String);
        Assert.Equal(2, attributedLabel.Attributes.Count);
        Assert.True(attributedLabel.Attributes[0] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 0, End: 5), attributedLabel.Attributes[0].Range);
        Assert.True(attributedLabel.Attributes[1] is SpellOutStringAttribute);
        Assert.Equal(new TextRange(Start: 15, End: 17), attributedLabel.Attributes[1].Range);
    }

    [Fact(DisplayName =
        "Semantics Semantics with attributedValue should be recognized as containing text and not fail")]
    public void SemanticsWithAttributedValueShouldBeRecognizedAsContainingTextAndNotFail()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(attributedValue: new AttributedString("test value"), child: new Placeholder())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName =
        "Semantics Semantics with attributedDecreasedValue should be recognized as containing text and not fail")]
    public void SemanticsWithAttributedDecreasedValueShouldBeRecognizedAsContainingTextAndNotFai()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                attributedDecreasedValue: new AttributedString("test value"),
                child: new Placeholder())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName =
        "Semantics Semantics with attributedIncreasedValue should be recognized as containing text and not fail")]
    public void SemanticsWithAttributedIncreasedValueShouldBeRecognizedAsContainingTextAndNotFai()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(
                attributedIncreasedValue: new AttributedString("test value"),
                child: new Placeholder())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Semantics Semantics with decreasedValue should be recognized as containing text and not fail")]
    public void SemanticsWithDecreasedValueShouldBeRecognizedAsContainingTextAndNotFail()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(decreasedValue: "test value", child: new Placeholder())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Semantics Semantics with increasedValue should be recognized as containing text and not fail")]
    public void SemanticsWithIncreasedValueShouldBeRecognizedAsContainingTextAndNotFail()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(increasedValue: "test value", child: new Placeholder())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Semantics Semantics with attributedHint should be recognized as containing text and not fail")]
    public void SemanticsWithAttributedHintShouldBeRecognizedAsContainingTextAndNotFail()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new Semantics(attributedHint: new AttributedString("test value"), child: new Placeholder())));
        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "Row multiple baseline aligned children")]
    public void MultipleBaselineAlignedChildren()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        // The point size of the font must be a multiple of 4 until
        // https://github.com/flutter/flutter/issues/122066 is resolved.
        const double fontSize1 = 52.0;
        const double fontSize2 = 12.0;

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Row(
                crossAxisAlignment: CrossAxisAlignment.Baseline,
                textBaseline: TextBaseline.Alphabetic,
                children:
                [
                    new Text(
                        "big text",
                        key: key1,
                        style: new TextStyle(FontFamily: "FlutterTest", FontSize: fontSize1, Height: 1.0)),
                    new Text(
                        "one\n" + "two\n" + "three\n" + "four\n" + "five\n" + "six\n" + "seven",
                        key: key2,
                        style: new TextStyle(FontFamily: "FlutterTest", FontSize: fontSize2, Height: 1.0)),
                ]))));

        RenderBox textBox1 = tester.RenderObject<RenderBox>(Find.ByKey(key1));
        RenderBox textBox2 = tester.RenderObject<RenderBox>(Find.ByKey(key2));
        RenderBox rowBox = tester.RenderObject<RenderBox>(Find.ByType<Row>());

        // The two Texts are baseline aligned, so some portion of them extends
        // both above and below the baseline. The first has a huge font size, so
        // it extends higher above the baseline than usual. The second has many
        // lines, but being aligned by the first line's baseline, they hang far
        // below the baseline. The size of the parent row is just enough to
        // contain both of them.
        const double ascentRatio = 0.75;
        const double aboveBaseline1 = fontSize1 * ascentRatio;
        const double belowBaseline1 = fontSize1 * (1.0 - ascentRatio);
        const double aboveBaseline2 = fontSize2 * ascentRatio;
        const double belowBaseline2 = fontSize2 * (1.0 - ascentRatio) + fontSize2 * 6.0;
        double aboveBaseline = Math.Max(aboveBaseline1, aboveBaseline2);
        double belowBaseline = Math.Max(belowBaseline1, belowBaseline2);
        Assert.True(rowBox.Size.Height > textBox1.Size.Height);
        Assert.True(rowBox.Size.Height > textBox2.Size.Height);
        Assert.Equal(aboveBaseline + belowBaseline, rowBox.Size.Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(key1)).Dy);
        Assert.Equal(aboveBaseline1 - aboveBaseline2, tester.GetTopLeft(Find.ByKey(key2)).Dy);
    }

    [Fact(DisplayName = "Row baseline aligned children account for a larger, no-baseline child size")]
    public void BaselineAlignedChildrenAccountForALargerNoBaselineChildSize()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/58898
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        // The point size of the font must be a multiple of 4 until
        // https://github.com/flutter/flutter/issues/122066 is resolved.
        const double fontSize1 = 52.0;
        const double fontSize2 = 12.0;

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.TopLeft,
            child: new Row(
                crossAxisAlignment: CrossAxisAlignment.Baseline,
                textBaseline: TextBaseline.Alphabetic,
                children:
                [
                    new Text(
                        "big text",
                        key: key1,
                        style: new TextStyle(FontFamily: "FlutterTest", FontSize: fontSize1, Height: 1.0)),
                    new Text(
                        "one\n" + "two\n" + "three\n" + "four\n" + "five\n" + "six\n" + "seven",
                        key: key2,
                        style: new TextStyle(FontFamily: "FlutterTest", FontSize: fontSize2, Height: 1.0)),
                    new FlutterLogo(size: 250.0),
                ]))));

        RenderBox textBox1 = tester.RenderObject<RenderBox>(Find.ByKey(key1));
        RenderBox textBox2 = tester.RenderObject<RenderBox>(Find.ByKey(key2));
        RenderBox rowBox = tester.RenderObject<RenderBox>(Find.ByType<Row>());

        // The two Texts are baseline aligned, so some portion of them extends
        // both above and below the baseline. The first has a huge font size, so
        // it extends higher above the baseline than usual. The second has many
        // lines, but being aligned by the first line's baseline, they hang far
        // below the baseline. The FlutterLogo extends further than both Texts,
        // so the size of the parent row should contain the FlutterLogo as well.
        const double ascentRatio = 0.75;
        const double aboveBaseline1 = fontSize1 * ascentRatio;
        const double aboveBaseline2 = fontSize2 * ascentRatio;
        Assert.True(rowBox.Size.Height > textBox1.Size.Height);
        Assert.True(rowBox.Size.Height > textBox2.Size.Height);
        Assert.Equal(250.0, rowBox.Size.Height);
        Assert.Equal(0.0, tester.GetTopLeft(Find.ByKey(key1)).Dy);
        Assert.Equal(aboveBaseline1 - aboveBaseline2, tester.GetTopLeft(Find.ByKey(key2)).Dy);
    }

    [DebugOnlyFact(DisplayName = "UnconstrainedBox UnconstrainedBox toString")]
    public void UnconstrainedBoxToString()
    {
        Assert.Equal(
            "UnconstrainedBox(alignment: Alignment.center, constrainedAxis: vertical)",
            new UnconstrainedBox(constrainedAxis: Axis.Vertical).ToString());

        Assert.Equal(
            "UnconstrainedBox(alignment: Alignment.topRight, constrainedAxis: horizontal, textDirection: rtl)",
            new UnconstrainedBox(
                constrainedAxis: Axis.Horizontal,
                textDirection: TextDirection.Rtl,
                alignment: Alignment.TopRight).ToString());
    }

    [DebugOnlyFact(DisplayName = "UnconstrainedBox UnconstrainedBox warns only when clipBehavior is Clip.none")]
    public void UnconstrainedBoxWarnsOnlyWhenClipBehaviorIsClipNone()
    {
        using FrameworkDartTester tester = CreateTester();
        foreach (var clip in (Clip?[])[null, .. Enum.GetValues<Clip>()])
        {
            // Clear any render objects that were there before so that we can see more
            // than one error. Otherwise, it just throws the first one and skips the
            // rest, since the render objects haven't changed.
            tester.PumpWidget(new SizedBox());
            tester.PumpWidget(new Center(child: new ConstrainedBox(
                constraints: new BoxConstraints(MaxHeight: 200.0, MaxWidth: 200.0),
                child: clip == null
                    ? new UnconstrainedBox(child: new SizedBox(width: 400.0, height: 400.0))
                    : new UnconstrainedBox(
                        clipBehavior: clip.Value, child: new SizedBox(width: 400.0, height: 400.0)))));

            RenderConstraintsTransformBox renderObject =
                tester.AllRenderObjects.OfType<RenderConstraintsTransformBox>().First();

            // Defaults to Clip.none
            Assert.Equal(clip ?? Clip.None, renderObject.ClipBehavior);

            switch (clip)
            {
                case null:
                case Clip.None:
                {
                    // the UnconstrainedBox overflows.
                    var exception = (FlutterError)tester.TakeException()!;
                    Assert.IsAssignableFrom<FlutterError>(exception);
                    Assert.Equal(DiagnosticLevel.Summary, exception.Diagnostics[0].Level);
                    Assert.StartsWith(
                        "A RenderConstraintsTransformBox overflowed",
                        exception.Diagnostics[0].ToString());
                    break;
                }
                case Clip.HardEdge:
                case Clip.AntiAlias:
                case Clip.AntiAliasWithSaveLayer:
                {
                    Assert.Null(tester.TakeException());
                    break;
                }
            }
        }
    }

    private MockCanvas _mockCanvas = null!;

    private MockPaintingContext _mockContext = null!;

    private Color _colorToPaint = new Color(0xFFABCDEF);

    private void ColoredBoxSetUp()
    {
        _mockContext = new MockPaintingContext();
        _mockCanvas = new MockCanvas(_mockContext.Canvas);
    }

    [Fact(DisplayName = "ColoredBox ColoredBox - default isAntiAlias")]
    public void ColoredBoxDefaultIsAntiAlias()
    {
        using FrameworkDartTester tester = CreateTester();
        ColoredBoxSetUp();
        tester.PumpWidget(new ColoredBox(color: _colorToPaint));
        Finds.OneWidget(Find.ByType<ColoredBox>());
        RenderObject renderColoredBox = tester.RenderObject<RenderObject>(Find.ByType<ColoredBox>());

        renderColoredBox.Paint(_mockContext, Offset.Zero);
        Assert.True(_mockCanvas.Paints.Single().IsAntiAlias);
    }

    [Fact(DisplayName = "ColoredBox ColoredBox - passing isAntiAlias = false")]
    public void ColoredBoxPassingIsAntiAliasFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        ColoredBoxSetUp();
        tester.PumpWidget(new ColoredBox(color: _colorToPaint, isAntiAlias: false));
        Finds.OneWidget(Find.ByType<ColoredBox>());
        RenderObject renderColoredBox = tester.RenderObject<RenderObject>(Find.ByType<ColoredBox>());

        renderColoredBox.Paint(_mockContext, Offset.Zero);
        Assert.False(_mockCanvas.Paints.Single().IsAntiAlias);
    }

    [Fact(DisplayName = "ColoredBox ColoredBox golden test - anti-aliasing and rotation variations")]
    public void ColoredBoxGoldenTestAntiAliasingAndRotationVariations()
    {
        using FrameworkDartTester tester = CreateTester();
        ColoredBoxSetUp();
        tester.PumpWidget(new Center(child: new Directionality(
            textDirection: TextDirection.Ltr,
            child: new RepaintBoundary(child: new Padding(
                insets: EdgeInsets.Symmetric(horizontal: 16.0, vertical: 8.0),
                child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    spacing: 8.0,
                    children:
                    [
                        Transform.Scale(
                            scale: 1.04,
                            child: new ColoredBox(
                                color: new Color(0xFFFF9800),
                                child: new Padding(
                                    insets: EdgeInsets.All(2.0),
                                    child: new Row(
                                        mainAxisSize: MainAxisSize.Min,
                                        crossAxisAlignment: CrossAxisAlignment.End,
                                        children:
                                        [
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        "Short",
                                                        style: new TextStyle(
                                                            FontSize: 16.0,
                                                            Color: new Color(0xFF000000))))),
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        "Just text ",
                                                        style: new TextStyle(
                                                            FontSize: 14.0,
                                                            Color: new Color(0xFF000000))))),
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        " Tall text ",
                                                        style: new TextStyle(
                                                            FontSize: 18.0,
                                                            Color: new Color(0xFF000000))))),
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        "Medium",
                                                        style: new TextStyle(
                                                            FontSize: 32.0,
                                                            Color: new Color(0xFF000000))))),
                                        ])))),
                        Transform.Scale(
                            scale: 1.04,
                            child: new ColoredBox(
                                color: new Color(0xFFFF9800),
                                isAntiAlias: false,
                                child: new Padding(
                                    insets: EdgeInsets.All(2.0),
                                    child: new Row(
                                        mainAxisSize: MainAxisSize.Min,
                                        crossAxisAlignment: CrossAxisAlignment.End,
                                        children:
                                        [
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                isAntiAlias: false,
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        "Short",
                                                        style: new TextStyle(
                                                            FontSize: 16.0,
                                                            Color: new Color(0xFF000000))))),
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                isAntiAlias: false,
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        "Just text ",
                                                        style: new TextStyle(
                                                            FontSize: 14.0,
                                                            Color: new Color(0xFF000000))))),
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                isAntiAlias: false,
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        " Tall text ",
                                                        style: new TextStyle(
                                                            FontSize: 18.0,
                                                            Color: new Color(0xFF000000))))),
                                            new ColoredBox(
                                                color: new Color(0xFFFFFFFF),
                                                isAntiAlias: false,
                                                child: new Padding(
                                                    insets: EdgeInsets.All(4.0),
                                                    child: new Text(
                                                        "Medium",
                                                        style: new TextStyle(
                                                            FontSize: 32.0,
                                                            Color: new Color(0xFF000000))))),
                                        ])))),
                        new Row(
                            mainAxisSize: MainAxisSize.Min,
                            children:
                            [
                                SizedBox.Square(
                                    dimension: 80.0,
                                    child: new Center(child: SizedBox.Square(
                                        dimension: 50.0,
                                        child: Transform.Rotate(
                                            angle: Math.PI / 5.0,
                                            child: new ColoredBox(color: new Color(0xFF2196F3)))))),
                                SizedBox.Square(
                                    dimension: 80.0,
                                    child: new Center(child: SizedBox.Square(
                                        dimension: 50.0,
                                        child: Transform.Rotate(
                                            angle: Math.PI / 5.0,
                                            child: new ColoredBox(color: new Color(0xFFFFC107), isAntiAlias: false))))),
                                SizedBox.Square(
                                    dimension: 80.0,
                                    child: new Center(child: SizedBox.Square(
                                        dimension: 50.0,
                                        child: Transform.Rotate(
                                            angle: Math.PI / 5.0,
                                            child: Transform.Scale(
                                                scale: 1.2,
                                                child: new ColoredBox(
                                                    color: new Color(0xFF009688),
                                                    isAntiAlias: false)))))),
                            ]),
                    ]))))));

        tester.PumpAndSettle();
        _ = 0 /* golden 'basic.ColoredBox.0.png' */;
    }

    [Fact(DisplayName = "Inconsequential golden test")]
    public void InconsequentialGoldenTest()
    {
        using FrameworkDartTester tester = CreateTester();
        // The test validates the Flutter Gold integration. Any changes to the
        // golden file can be approved at any time.
        tester.PumpWidget(new RepaintBoundary(child: new Container(color: new Color(0xAFF61145))));

        tester.PumpAndSettle();
        _ = 0 /* golden 'inconsequential_golden_file.png' */;
    }

    [Fact(DisplayName = "IgnorePointer ignores pointers")]
    public void IgnorePointerIgnoresPointers()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logs = [];
        Widget Target(bool ignoring) => new Align(
            alignment: Alignment.TopLeft,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: SizedBox.Square(
                    dimension: 100.0,
                    child: new Listener(
                        onPointerDown: _ => logs.Add("down1"),
                        child: new MouseRegion(
                            onEnter: _ => logs.Add("enter1"),
                            onExit: _ => logs.Add("exit1"),
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Stack(
                                children:
                                [
                                    new Listener(
                                        onPointerDown: _ => logs.Add("down2"),
                                        child: new MouseRegion(
                                            cursor: SystemMouseCursors.Click,
                                            onEnter: _ => logs.Add("enter2"),
                                            onExit: _ => logs.Add("exit2"))),
                                    new IgnorePointer(
                                        ignoring: ignoring,
                                        child: new Listener(
                                            onPointerDown: _ => logs.Add("down3"),
                                            child: new MouseRegion(
                                                cursor: SystemMouseCursors.Text,
                                                onEnter: _ => logs.Add("enter3"),
                                                onExit: _ => logs.Add("exit3")))),
                                ]))))));

        TestGesture gesture = tester.CreateGesture(pointer: 1, kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(200.0, 200.0));

        tester.PumpWidget(Target(ignoring: true));
        Assert.Empty(logs);

        gesture.MoveTo(new Offset(50.0, 50.0));
        Assert.Equal((string[])["enter1", "enter2"], logs);
        logs.Clear();

        gesture.Down(new Offset(50.0, 50.0));
        Assert.Equal((string[])["down2", "down1"], logs);
        logs.Clear();

        gesture.Up();
        Assert.Empty(logs);

        tester.PumpWidget(Target(ignoring: false));
        Assert.Equal((string[])["exit2", "enter3"], logs);
        logs.Clear();

        gesture.Down(new Offset(50.0, 50.0));
        Assert.Equal((string[])["down3", "down1"], logs);
        logs.Clear();

        gesture.Up();
        Assert.Empty(logs);

        tester.PumpWidget(Target(ignoring: true));
        Assert.Equal((string[])["exit3", "enter2"], logs);
        logs.Clear();
    }

    [Fact(DisplayName = "IgnorePointer semantics does not change semantics when not ignoring")]
    public void DoesNotChangeSemanticsWhenNotIgnoring()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IgnorePointer(
                ignoring: false,
                child: new TestButton(key: key, onPressed: () => { }, child: new Text("button")))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            SemanticsMatchers.MatchesSemantics(
                label: "button",
                hasTapAction: true,
                hasFocusAction: true,
                isButton: true,
                isFocusable: true,
                hasEnabledState: true,
                isEnabled: true));
    }

    [Fact(DisplayName = "IgnorePointer semantics can toggle the ignoring.")]
    public void CanToggleTheIgnoring()
    {
        using FrameworkDartTester tester = CreateTester();
        var key1 = new UniqueKey();
        var key2 = new UniqueKey();
        var key3 = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new TestIgnorePointer(child: new Semantics(
                key: key1,
                label: "1",
                onTap: () => { },
                container: true,
                child: new Semantics(
                    key: key2,
                    label: "2",
                    onTap: () => { },
                    container: true,
                    child: new Semantics(
                        key: key3,
                        label: "3",
                        onTap: () => { },
                        container: true,
                        child: new SizedBox(width: 10.0, height: 10.0)))))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "1"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "2"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key3)),
            SemanticsMatchers.MatchesSemantics(label: "3"));

        TestIgnorePointerState state = tester.State<TestIgnorePointerState>(Find.ByType<TestIgnorePointer>());
        state.SetIgnore(false);
        tester.Pump();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "1", hasTapAction: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "2", hasTapAction: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key3)),
            SemanticsMatchers.MatchesSemantics(label: "3", hasTapAction: true));

        state.SetIgnore(true);
        tester.Pump();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "1"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "2"));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key3)),
            SemanticsMatchers.MatchesSemantics(label: "3"));

        state.SetIgnore(false);
        tester.Pump();
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key1)),
            SemanticsMatchers.MatchesSemantics(label: "1", hasTapAction: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key2)),
            SemanticsMatchers.MatchesSemantics(label: "2", hasTapAction: true));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key3)),
            SemanticsMatchers.MatchesSemantics(label: "3", hasTapAction: true));
    }

    [Fact(DisplayName = "IgnorePointer semantics drops semantics when its ignoringSemantics is true")]
    public void DropsSemanticsWhenItsIgnoringSemanticsIsTrue()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IgnorePointer(
                ignoringSemantics: true,
                child: new TestButton(key: key, onPressed: () => { }, child: new Text("button")))));
        Assert.False(semantics.IncludesNodeWith(label: "button"));
        semantics.Dispose();
    }

    [Fact(DisplayName = "IgnorePointer semantics ignores user interactions")]
    public void IgnoresUserInteractions()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new UniqueKey();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new IgnorePointer(child: new TestButton(
                key: key,
                onPressed: () => { },
                child: new Text("button")))));
        SemanticsMatchers.ExpectSemantics(
            tester.GetSemantics(Find.ByKey(key)),
            SemanticsMatchers.MatchesSemantics(
                label: "button",
                isButton: true,
                isFocusable: true,
                hasEnabledState: true,
                isEnabled: true));
    }

    [Fact(DisplayName = "AbsorbPointer absorbs pointers")]
    public void AbsorbPointerAbsorbsPointers()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> logs = [];
        Widget Target(bool absorbing) => new Align(
            alignment: Alignment.TopLeft,
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: SizedBox.Square(
                    dimension: 100.0,
                    child: new Listener(
                        onPointerDown: _ => logs.Add("down1"),
                        child: new MouseRegion(
                            onEnter: _ => logs.Add("enter1"),
                            onExit: _ => logs.Add("exit1"),
                            cursor: SystemMouseCursors.Forbidden,
                            child: new Stack(
                                children:
                                [
                                    new Listener(
                                        onPointerDown: _ => logs.Add("down2"),
                                        child: new MouseRegion(
                                            cursor: SystemMouseCursors.Click,
                                            onEnter: _ => logs.Add("enter2"),
                                            onExit: _ => logs.Add("exit2"))),
                                    new AbsorbPointer(
                                        absorbing: absorbing,
                                        child: new Listener(
                                            onPointerDown: _ => logs.Add("down3"),
                                            child: new MouseRegion(
                                                cursor: SystemMouseCursors.Text,
                                                onEnter: _ => logs.Add("enter3"),
                                                onExit: _ => logs.Add("exit3")))),
                                ]))))));

        TestGesture gesture = tester.CreateGesture(pointer: 1, kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: new Offset(200.0, 200.0));

        tester.PumpWidget(Target(absorbing: true));
        Assert.Empty(logs);

        gesture.MoveTo(new Offset(50.0, 50.0));
        Assert.Equal((string[])["enter1"], logs);
        logs.Clear();

        gesture.Down(new Offset(50.0, 50.0));
        Assert.Equal((string[])["down1"], logs);
        logs.Clear();

        gesture.Up();
        Assert.Empty(logs);

        tester.PumpWidget(Target(absorbing: false));
        Assert.Equal((string[])["enter3"], logs);
        logs.Clear();

        gesture.Down(new Offset(50.0, 50.0));
        Assert.Equal((string[])["down3", "down1"], logs);
        logs.Clear();

        gesture.Up();
        Assert.Empty(logs);

        tester.PumpWidget(Target(absorbing: true));
        Assert.Equal((string[])["exit3"], logs);
        logs.Clear();
    }

    [Fact(DisplayName = "Row and IgnoreBaseline (control -- with baseline)")]
    public void RowAndIgnoreBaselineControlWithBaseline()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Row(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            textDirection: TextDirection.Ltr,
            children:
            [
                new Text(
                    "a",
                    textDirection: TextDirection.Ltr,
                    style: new TextStyle(FontSize: 128.0, FontFamily: "FlutterTest")),
                new Text(
                    "b",
                    textDirection: TextDirection.Ltr,
                    style: new TextStyle(FontSize: 32.0, FontFamily: "FlutterTest")),
            ]));

        Offset aPos = tester.GetTopLeft(Find.Text("a"));
        Offset bPos = tester.GetTopLeft(Find.Text("b"));
        Assert.Equal(0.0, aPos.Dy);
        Assert.Equal(96.0 - 24.0, bPos.Dy);
    }

    [Fact(DisplayName = "Row and IgnoreBaseline (with ignored baseline)")]
    public void RowAndIgnoreBaselineWithIgnoredBaseline()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Row(
            crossAxisAlignment: CrossAxisAlignment.Baseline,
            textBaseline: TextBaseline.Alphabetic,
            textDirection: TextDirection.Ltr,
            children:
            [
                new IgnoreBaseline(child: new Text(
                    "a",
                    textDirection: TextDirection.Ltr,
                    style: new TextStyle(FontSize: 128.0, FontFamily: "FlutterTest"))),
                new Text(
                    "b",
                    textDirection: TextDirection.Ltr,
                    style: new TextStyle(FontSize: 32.0, FontFamily: "FlutterTest")),
            ]));

        Offset aPos = tester.GetTopLeft(Find.Text("a"));
        Offset bPos = tester.GetTopLeft(Find.Text("b"));
        Assert.Equal(0.0, aPos.Dy);
        Assert.Equal(0.0, bPos.Dy);
    }

    private static void ExpectHits(RenderBox renderBox, HitTestResult result) =>
        Assert.Contains(result.Path, entry => ReferenceEquals(entry.Target, renderBox));

    private static void ExpectDoesNotHit(RenderBox renderBox, HitTestResult result) =>
        Assert.DoesNotContain(result.Path, entry => ReferenceEquals(entry.Target, renderBox));

    /// <summary>Dart's mock overrides <c>drawRect</c>; here the canvas records its calls.</summary>
    private sealed class MockPaintingContext() : PaintingContext(new OffsetLayer(), default)
    {
        public List<RenderObject> Children { get; } = [];

        public List<Offset> Offsets { get; } = [];

        public override Canvas Canvas { get; } = new Canvas(new PictureRecorder());

        public override void PaintChild(RenderObject child, Offset offset)
        {
            Children.Add(child);
            Offsets.Add(offset);
        }
    }

    private sealed class MockCanvas(Canvas canvas)
    {
        public List<Rect> Rects =>
            canvas.DebugCalls.Where(call => call.Method == "drawRect").Select(call => call.Rect!.Value).ToList();

        public List<Paint> Paints =>
            canvas.DebugCalls.Where(call => call.Method == "drawRect").Select(call => call.Paint!).ToList();
    }

    private sealed class TestIgnorePointer : StatefulWidget
    {
        public Widget Child { get; }

        public TestIgnorePointer(Widget child, Key? key = null) : base(key: key)
        {
            Child = child;
        }

        public override State CreateState() => new TestIgnorePointerState();
    }

    private sealed class TestIgnorePointerState : State<TestIgnorePointer>
    {
        public bool Ignore { get; set; } = true;

        public void SetIgnore(bool newIgnore)
        {
            SetState(() => Ignore = newIgnore);
        }

        public override Widget Build(BuildContext context)
        {
            return new IgnorePointer(ignoring: Ignore, child: Widget.Child);
        }
    }
}
