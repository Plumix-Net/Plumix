using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// Dart parity source: flutter/packages/flutter/test/widgets/editable_text_show_on_screen_test.dart

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class EditableTextShowOnScreenUpstreamDartParityTests
{
    private TextStyle _textStyle = new TextStyle();

    private Color _cursorColor = Color.FromARGB(0xFF, 0xFF, 0x00, 0x00);

    private Color _kGreyColor = new Color(0xFFAAAAAA);

    private Color _kRedColor = new Color(0xFFFF0000);

    private Color _kGreenColor = new Color(0xFF00FF00);

    private TextEditingController _controller = null!;

    private FocusNode _focusNode = null!;

    private void SetUp()
    {
        _controller = new TextEditingController();
        _focusNode = new FocusNode();
    }

    private void TearDown()
    {
        _controller.Dispose();
        _focusNode.Dispose();
    }

    [Fact(DisplayName = "tapping on a partly visible editable brings it fully on screen")]
    public void TappingOnAPartlyVisibleEditableBringsItFullyOnScreen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 300.0,
            child: new ListView(
                controller: scrollController,
                children:
                [
                    new EditableText(
                        backgroundCursorColor: _kGreyColor,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: _textStyle,
                        cursorColor: _cursorColor),
                    new SizedBox(height: 350.0),
                ])))));

        // Scroll the EditableText half off screen.
        RenderBox render = tester.RenderObject<RenderBox>(Find.ByType<EditableText>());
        scrollController.JumpTo(render.Size.Height / 2.0);
        tester.PumpAndSettle();
        Assert.Equal(render.Size.Height / 2.0, scrollController.Offset);

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
    }

    [Fact(DisplayName = "tapping on a partly visible editable brings it fully on screen with scrollInsets")]
    public void TappingOnAPartlyVisibleEditableBringsItFullyOnScreenWithScrollInsets()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 300.0,
            child: new ListView(
                controller: scrollController,
                children:
                [
                    new SizedBox(height: 200.0),
                    new EditableText(
                        backgroundCursorColor: _kGreyColor,
                        scrollPadding: EdgeInsets.All(50.0),
                        controller: _controller,
                        focusNode: _focusNode,
                        style: _textStyle,
                        cursorColor: _cursorColor),
                    new SizedBox(height: 850.0),
                ])))));

        // Scroll the EditableText half off screen.
        RenderBox render = tester.RenderObject<RenderBox>(Find.ByType<EditableText>());
        scrollController.JumpTo(200.0 + render.Size.Height / 2.0);
        tester.PumpAndSettle();
        Assert.Equal(200.0 + render.Size.Height / 2.0, scrollController.Offset);

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        // Container above the text is 200 in height, the scrollInsets are 50
        // Tolerance of 5 units (The actual value was 152.0 in the current tests instead of 150.0)
        Assert.True(scrollController.Offset < 200.0 - 50.0 + 5.0);
        Assert.True(scrollController.Offset > 200.0 - 50.0 - 5.0);
    }

    [Fact(DisplayName = "editable comes back on screen when entering text while it is off-screen")]
    public void EditableComesBackOnScreenWhenEnteringTextWhileItIsOffScreen()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController(initialScrollOffset: 100.0);
        tester.AddTearDown(() => scrollController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 300.0,
            child: new ListView(
                controller: scrollController,
                children:
                [
                    new SizedBox(height: 350.0),
                    new EditableText(
                        backgroundCursorColor: _kGreyColor,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: _textStyle,
                        cursorColor: _cursorColor),
                    new SizedBox(height: 350.0),
                ])))));

        // Focus the EditableText and scroll it off screen.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        Assert.True(_focusNode.HasFocus);
        scrollController.JumpTo(0.0);
        tester.PumpAndSettle();
        Assert.Equal(0.0, scrollController.Offset);
        Finds.Nothing(Find.ByType<EditableText>());

        // Entering text brings it back on screen.
        tester.TestTextInput.EnterText("Hello");
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset > 0.0);
        Finds.OneWidget(Find.ByType<EditableText>());
    }

    [Fact(DisplayName = "entering text does not scroll a surrounding PageView")]
    public void EnteringTextDoesNotScrollASurroundingPageView()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // regression test for https://github.com/flutter/flutter/issues/19523
        var pageController = new PageController(initialPage: 1);
        tester.AddTearDown(() => pageController.Dispose());

        tester.PumpWidget(new TestWidgetsApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new PageView(
                    controller: pageController,
                    children:
                    [
                        new Container(color: _kRedColor),
                        new ColoredBox(color: _kGreenColor, child: new TestTextField(controller: _controller)),
                        new Container(color: _kRedColor),
                    ])))));

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        Assert.Equal("", _controller.Text);
        tester.TestTextInput.EnterText("H");
        int frames = tester.PumpAndSettle();

        // The text input should not trigger any animations, which would indicate
        // that the surrounding PageView is incorrectly scrolling back-and-forth.
        Assert.Equal(1, frames);

        Assert.Equal("H", _controller.Text);
    }

    [Fact(DisplayName = "focused multi-line editable scrolls caret back into view when typing")]
    public void FocusedMultiLineEditableScrollsCaretBackIntoViewWhenTyping()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        _controller.Text = $"Start{string.Concat(Enumerable.Repeat("\n", 39))}End";

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 300.0,
            child: new ListView(
                controller: scrollController,
                children:
                [
                    new EditableText(
                        backgroundCursorColor: _kGreyColor,
                        maxLines: null,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: _textStyle,
                        cursorColor: _cursorColor),
                ])))));

        // Bring keyboard up and verify that end of EditableText is not on screen.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        scrollController.JumpTo(0.0);
        tester.PumpAndSettle();
        RenderBox render = tester.RenderObject<RenderBox>(Find.ByType<EditableText>());
        Assert.True(render.Size.Height > 500.0);
        Assert.Equal(0.0, scrollController.Offset);

        // Enter text at end, which is off-screen.
        string textToEnter = $"{_controller.Text} HELLO";
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(
            text: textToEnter,
            selection: TextSelection.Collapsed(offset: textToEnter.Length)));
        tester.PumpAndSettle();

        // Caret scrolls into view.
        Finds.OneWidget(Find.ByType<EditableText>());
        Assert.True(render.Size.Height > 500.0);
        Assert.True(scrollController.Offset > 0.0);
    }

    [Fact(DisplayName = "focused multi-line editable does not scroll to old position when non-collapsed selection set")]
    public void FocusedMultiLineEditableDoesNotScrollToOldPositionWhenNonCollapsedSelectionSet()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        string text = $"Start{string.Concat(Enumerable.Repeat("\n", 39))}End";
        _controller.Value = new TextEditingValue(
            text: text,
            selection: TextSelection.Collapsed(offset: text.Length - 3));

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: new SizedBox(
            height: 300.0,
            child: new ListView(
                controller: scrollController,
                children:
                [
                    new EditableText(
                        backgroundCursorColor: _kGreyColor,
                        maxLines: null,
                        controller: _controller,
                        focusNode: _focusNode,
                        style: _textStyle,
                        cursorColor: _cursorColor),
                ])))));

        // Bring keyboard up and verify that end of EditableText is not on screen.
        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();

        scrollController.JumpTo(0.0);
        tester.PumpAndSettle();
        RenderBox render = tester.RenderObject<RenderBox>(Find.ByType<EditableText>());
        Assert.True(render.Size.Height > 500.0);
        Assert.Equal(0.0, scrollController.Offset);

        // Change selection to non-collapsed so that cursor isn't shown
        // and the location requires a bit of scroll.
        tester.TestTextInput.UpdateEditingValue(new TextEditingValue(
            text: text,
            selection: new TextSelection(BaseOffset: 26, ExtentOffset: 27)));
        tester.PumpAndSettle();

        // Selection extent scrolls into view.
        Finds.OneWidget(Find.ByType<EditableText>());
        Assert.True(render.Size.Height > 500.0);
        Assert.Equal(28.0, scrollController.Offset);
    }

    [Fact(DisplayName = "scrolls into view with scrollInserts after the keyboard pops up")]
    public void ScrollsIntoViewWithScrollInsertsAfterTheKeyboardPopsUp()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        var container = new ValueKey<string>("container");

        tester.PumpWidget(new TestWidgetsApp(home: new Align(
            alignment: Alignment.BottomCenter,
            child: new SizedBox(
                height: 300.0,
                child: new ListView(
                    controller: scrollController,
                    children:
                    [
                        new SizedBox(key: container, height: 200.0),
                        new EditableText(
                            backgroundCursorColor: _kGreyColor,
                            scrollPadding: EdgeInsets.Only(bottom: 300.0),
                            controller: _controller,
                            focusNode: _focusNode,
                            style: _textStyle,
                            cursorColor: _cursorColor),
                        new SizedBox(height: 400.0),
                    ])))));

        Assert.Equal(0.0, scrollController.Offset);

        tester.ShowKeyboard(Find.ByType<EditableText>());
        tester.PumpAndSettle();
        Assert.True(scrollController.Offset > 0.0);
        Finds.Nothing(Find.ByKey(container));
    }

    [Fact(DisplayName = "A pinned persistent header should not scroll when its descendant EditableText gains focus")]
    public void APinnedPersistentHeaderShouldNotScrollWhenItsDescendantEditableTextGainsFocus()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/25507.
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());
        var headerKey = new ValueKey<string>("header");

        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: SizedBox.Square(
            dimension: 600.0,
            child: new CustomScrollView(
                controller: scrollController,
                slivers: Enumerable.Range(0, 50).Select<int, Widget>(
                    (int i) => i == 10
                        ? new SliverPersistentHeader(
                            pinned: true,
                            @delegate: new TestSliverPersistentHeaderDelegate(
                                minExtent: 50.0,
                                maxExtent: 50.0,
                                child: new Container(
                                    alignment: Alignment.TopCenter,
                                    child: new EditableText(
                                        key: headerKey,
                                        backgroundCursorColor: _kGreyColor,
                                        controller: _controller,
                                        focusNode: _focusNode,
                                        style: _textStyle,
                                        cursorColor: _cursorColor))))
                        : new SliverToBoxAdapter(child: new SizedBox(height: 100.0,
                            child: new Text($"Tile {i}")))).ToList())))));

        // The persistent header should now be pinned at the top.
        scrollController.JumpTo(100.0 * 15.0);
        tester.PumpAndSettle();
        Assert.Equal(100.0 * 15.0, scrollController.Offset);

        _focusNode.RequestFocus();
        tester.PumpAndSettle();
        // The scroll offset should remain the same.
        Assert.Equal(100.0 * 15.0, scrollController.Offset);
    }

    [Fact(DisplayName =
        "A pinned persistent header should not scroll when its descendant EditableText gains focus (no animation)")]
    public void APinnedPersistentHeaderShouldNotScrollWhenItsDescendantEditableTextGainsFocusNoA()
    {
        using var tester = new FrameworkDartTester();
        SetUp();
        tester.AddTearDown(TearDown);
        // Regression test for https://github.com/flutter/flutter/issues/25507.
        var scrollController = new ScrollController();
        tester.AddTearDown(() => scrollController.Dispose());

        var headerKey = new ValueKey<string>("header");
        tester.PumpWidget(new TestWidgetsApp(home: new Center(child: SizedBox.Square(
            dimension: 600.0,
            child: new CustomScrollView(
                controller: scrollController,
                slivers: Enumerable.Range(0, 50).Select<int, Widget>(
                    (int i) => i == 10
                        ? new SliverPersistentHeader(
                            pinned: true,
                            @delegate: new TestSliverPersistentHeaderDelegate(
                                minExtent: 50.0,
                                maxExtent: 50.0,
                                vsync: null,
                                child: new Container(
                                    alignment: Alignment.TopCenter,
                                    child: new EditableText(
                                        key: headerKey,
                                        backgroundCursorColor: _kGreyColor,
                                        controller: _controller,
                                        focusNode: _focusNode,
                                        style: _textStyle,
                                        cursorColor: _cursorColor))))
                        : new SliverToBoxAdapter(child: new SizedBox(height: 100.0,
                            child: new Text($"Tile {i}")))).ToList())))));

        // The persistent header should now be pinned at the top.
        scrollController.JumpTo(100.0 * 15.0);
        tester.PumpAndSettle();
        Assert.Equal(100.0 * 15.0, scrollController.Offset);

        _focusNode.RequestFocus();
        tester.PumpAndSettle();
        // The scroll offset should remain the same.
        Assert.Equal(100.0 * 15.0, scrollController.Offset);
    }

    /* TODO testShowCaretOnScreen(readOnly: true); */

    /* TODO testShowCaretOnScreen(readOnly: false); */

    private sealed class TestSliverPersistentHeaderDelegate : SliverPersistentHeaderDelegate
    {
        public Widget Child { get; }

        public override double MaxExtent { get; }

        public override double MinExtent { get; }

        public override ITickerProvider? Vsync { get; }

        public override PersistentHeaderShowOnScreenConfiguration? ShowOnScreenConfiguration { get; } =
            new PersistentHeaderShowOnScreenConfiguration();

        public TestSliverPersistentHeaderDelegate(
            double minExtent,
            double maxExtent,
            Widget child,
            ITickerProvider? vsync = null)
        {
            vsync ??= new TestVSync();
            MinExtent = minExtent;
            MaxExtent = maxExtent;
            Child = child;
            Vsync = vsync;
        }

        public override Widget Build(BuildContext context, double shrinkOffset, bool overlapsContent) => Child;

        public override bool ShouldRebuild(SliverPersistentHeaderDelegate oldDelegate) => true;
    }

    private sealed class NoImplicitScrollPhysics : AlwaysScrollableScrollPhysics
    {
        public NoImplicitScrollPhysics(ScrollPhysics? parent = null) : base(parent: parent)
        {
        }

        public override bool AllowImplicitScrolling => false;

        public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor)
        {
            return new NoImplicitScrollPhysics(parent: BuildParent(ancestor));
        }
    }
}
