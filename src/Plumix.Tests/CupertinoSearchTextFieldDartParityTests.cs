using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: cupertino_ui/test/search_field_test.dart (cupertino_ui 1.1.7): the interaction, placement and
// scroll cases; the constructor and the forwarded properties are in CupertinoSearchTextFieldTests.

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSearchTextFieldDartParityTests : CupertinoDartTestBase
{
    private static Finder Field => Find.ByType<CupertinoSearchTextField>();

    private static Finder SearchIcon => Find.ByIcon(CupertinoIcons.Search);

    private static Finder ClearIcon => Find.ByIcon(CupertinoIcons.XmarkCircleFill);

    private TextEditingController NewController(string? text = null) =>
        Track(new TextEditingController(text ?? ""), value => value.Dispose());

    private void PumpField(Widget field, TextDirection direction = TextDirection.Ltr) =>
        Tester.PumpWidget(new CupertinoApp(home: new Directionality(direction, new Center(child: field))));

    private double OpacityOf(Finder icon) =>
        Tester.Widget<Opacity>(Find.Ancestor(of: icon, matching: Find.ByType<Opacity>())).Value;

    [Fact(DisplayName = "default search field has a border radius / decoration overrides …")]
    public void Decoration()
    {
        BoxDecoration FieldDecoration() => (BoxDecoration)Tester.Widget<DecoratedBox>(
            Find.Descendant(of: Field, matching: Find.ByType<DecoratedBox>())).Decoration;

        PumpField(new CupertinoSearchTextField());
        Assert.Equal(BorderRadius.Circular(9.0), FieldDecoration().BorderRadius);

        PumpField(new CupertinoSearchTextField(decoration: new BoxDecoration(Color: Color.FromARGB(1, 1, 1, 1))));
        ColorMatchers.AssertSameColorAs(Color.FromARGB(1, 1, 1, 1), FieldDecoration().Color!);

        PumpField(new CupertinoSearchTextField(decoration: new BoxDecoration(BorderRadius: BorderRadius.Zero)));
        Assert.Equal(BorderRadius.Zero, FieldDecoration().BorderRadius);
    }

    [Fact(DisplayName = "text entries are padded by default / prefix widget is in front of the text")]
    public void EntriesArePadded()
    {
        PumpField(new CupertinoSearchTextField(controller: NewController("initial")));
        Assert.Equal(
            Tester.GetTopLeft(Field) + new Offset(31.5, 9.5),
            Tester.GetTopLeft(Find.Text("initial")));
        Assert.Equal(Tester.GetTopLeft(Find.ByType<EditableText>()).Dx, Tester.GetTopRight(SearchIcon).Dx + 5.5);
    }

    [Fact(DisplayName = "clear button shows with right visibility mode")]
    public void ClearButtonVisibility()
    {
        const string placeholder = "placeholder does not affect clear button";
        PumpField(new CupertinoSearchTextField(controller: NewController(), placeholder: placeholder));
        Finds.Nothing(ClearIcon);
        Tester.EnterText(Field, "text input");
        Tester.Pump();
        Finds.OneWidget(ClearIcon);
        Finds.OneWidget(Find.Text("text input"));

        TextEditingController controller = NewController();
        PumpField(new CupertinoSearchTextField(
            controller: controller,
            placeholder: placeholder,
            suffixMode: OverlayVisibilityMode.NotEditing));
        Finds.OneWidget(ClearIcon);
        controller.Text = "input";
        Tester.Pump();
        Finds.Nothing(ClearIcon);
    }

    [Fact(DisplayName = "clear button removes text / tapping clear button also calls onChanged when text not empty")]
    public void ClearButtonRemovesText()
    {
        string value = "text entry";
        TextEditingController controller = NewController();
        PumpField(new CupertinoSearchTextField(controller: controller, onChanged: newValue => value = newValue));
        controller.Text = value;
        Tester.Pump();
        Tester.Tap(ClearIcon);
        Tester.Pump();
        Assert.Equal("", controller.Text);
        Finds.OneWidget(Find.Text("Search"));
        Finds.Nothing(Find.Text("text entry"));
        Finds.Nothing(ClearIcon);
        Assert.Equal("", value);
    }

    [Fact(DisplayName = "Default prefix and suffix insets are aligned / RTL puts attachments to the right places / "
        + "Can modify prefix and suffix insets")]
    public void AttachmentPlacement()
    {
        PumpField(new CupertinoSearchTextField(suffixMode: OverlayVisibilityMode.Always));
        Assert.Equal(new Offset(6.0, 290.0), Tester.GetTopLeft(SearchIcon));
        Assert.Equal(new Offset(775.0, 290.0), Tester.GetTopLeft(ClearIcon));
        Assert.Equal(new Offset(26.0, 310.0), Tester.GetBottomRight(SearchIcon));
        Assert.Equal(new Offset(795.0, 310.0), Tester.GetBottomRight(ClearIcon));

        PumpField(new CupertinoSearchTextField(suffixMode: OverlayVisibilityMode.Always), TextDirection.Rtl);
        Assert.Equal(800.0 - 26.0, Tester.GetTopLeft(SearchIcon).Dx);
        Assert.Equal(25.0, Tester.GetTopRight(ClearIcon).Dx);

        PumpField(new CupertinoSearchTextField(
            suffixMode: OverlayVisibilityMode.Always,
            prefixInsets: EdgeInsets.Zero,
            suffixInsets: EdgeInsets.Zero));
        Assert.Equal(0.0, Tester.GetTopLeft(SearchIcon).Dx);
        Assert.Equal(800.0, Tester.GetTopRight(ClearIcon).Dx);
    }

    [Fact(DisplayName = "custom suffix onTap overrides default clearing behavior")]
    public void CustomSuffixTap()
    {
        TextEditingController controller = NewController("Text");
        PumpField(new CupertinoSearchTextField(controller: controller, onSuffixTap: () => { }));
        Tester.Pump();
        Tester.Tap(ClearIcon);
        Tester.Pump();
        Assert.Equal("Text", controller.Text);
        Finds.OneWidget(Find.Text("Text"));
    }

    [Fact(DisplayName = "onTap is properly forwarded to the inner text field / autofocus:true gives focus")]
    public void TapAndAutofocus()
    {
        int taps = 0;
        FocusNode node = NewFocusNode();
        PumpField(new CupertinoSearchTextField(focusNode: node, autofocus: true, onTap: () => taps++));
        Assert.True(node.HasFocus);
        Tester.Tap(Field);
        Tester.Pump();
        Assert.Equal(1, taps);
    }

    [Fact(DisplayName = "Icons and placeholder fade while resizing on scroll / Top padding animates while resizing "
        + "on scroll")]
    public void FadesWhileResizingOnScroll()
    {
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CustomScrollView(slivers:
        [
            new SliverResizingHeader(
                child: new CupertinoSearchTextField(suffixMode: OverlayVisibilityMode.Always)),
            new SliverFillRemaining(),
        ]))));
        Finder placeholder = Find.Descendant(of: Field, matching: Find.Text("Search"));
        double PlaceholderAlpha() => Tester.Widget<Text>(placeholder).Style!.Color!.A;
        double TopPadding() => Tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>())
            .Padding.Resolve(TextDirection.Ltr).Top;

        Assert.Equal(1.0, OpacityOf(SearchIcon));
        Assert.Equal(1.0, OpacityOf(ClearIcon));
        Close(0.6, PlaceholderAlpha());
        Assert.Equal(8.0, TopPadding());

        double height = Tester.GetSize(Field).Height;
        TestGesture gesture = StartGesture(Tester.GetCenter(Find.ByType<CustomScrollView>()));
        gesture.MoveBy(new Offset(0, -height / 5));
        gesture.Up();
        Tester.PumpAndSettle();
        // The icons and the placeholder start to fade.
        Assert.InRange(OpacityOf(SearchIcon), 1e-6, 1 - 1e-6);
        Assert.InRange(OpacityOf(ClearIcon), 1e-6, 1 - 1e-6);
        Assert.InRange(PlaceholderAlpha(), 1e-6, 1 - 1e-6);
        Assert.True(TopPadding() < 8.0);

        TestGesture gesture2 = StartGesture(Tester.GetCenter(Find.ByType<CustomScrollView>()));
        gesture2.MoveBy(new Offset(0, -4 * height / 5));
        gesture2.Up();
        Tester.PumpAndSettle();
        // The icons and the placeholder have faded completely.
        Assert.Equal(0.0, OpacityOf(SearchIcon));
        Assert.Equal(0.0, OpacityOf(ClearIcon));
        Assert.Equal(0.0, PlaceholderAlpha());
    }

    [Fact(DisplayName = "Fades and animates insets on scroll if search field starts out collapsed")]
    public void FadesWhenItStartsOutCollapsed()
    {
        const double scrollOffset = 200;
        Tester.PumpWidget(new CupertinoApp(home: new CupertinoPageScaffold(child: new CustomScrollView(slivers:
        [
            CupertinoSliverNavigationBar.Search(
                largeTitle: new Text("Large title"),
                searchField: new CupertinoSearchTextField()),
            new SliverToBoxAdapter(child: new SizedBox(height: 1000)),
        ]))));
        Finds.OneWidget(Field);
        double height = Tester.GetSize(Field).Height;

        Tester.Tap(Find.WidgetWithText<CupertinoSearchTextField>("Search"));
        TestGesture gesture = StartGesture(Tester.GetCenter(Find.ByType<CustomScrollView>()));
        gesture.MoveBy(new Offset(0, -scrollOffset));
        gesture.Up();
        Tester.PumpAndSettle();
        TapTextAndSettle("Cancel");

        TestGesture gesture2 = StartGesture(Tester.GetCenter(Find.ByType<CustomScrollView>()));
        gesture2.MoveBy(new Offset(0, scrollOffset - (height / 2)));
        gesture2.Up();
        Tester.Pump();
        Assert.True(OpacityOf(Find.Descendant(of: Field, matching: SearchIcon)) < 1.0);
    }

    [Fact(DisplayName = "Focused search field hides prefix in higher accessibility text scale modes")]
    public void FocusedFieldHidesThePrefixAtLargeScales()
    {
        const double iconSize = 10.0;
        FocusNode node = NewFocusNode();
        Widget Build(double scaleFactor) => new CupertinoApp(home: new Builder(context =>
            MediaQuery.WithClampedTextScaling(
                minScaleFactor: scaleFactor,
                maxScaleFactor: scaleFactor,
                child: new CupertinoPageScaffold(child: new Center(child: new CupertinoSearchTextField(
                    placeholder: "Search",
                    focusNode: node,
                    prefixIcon: new Icon(CupertinoIcons.Add),
                    suffixIcon: new Icon(CupertinoIcons.Xmark),
                    suffixMode: OverlayVisibilityMode.Always,
                    itemSize: iconSize))))));
        Finder prefix = Find.ByIcon(CupertinoIcons.Add);
        Finder suffix = Find.ByIcon(CupertinoIcons.Xmark);

        Tester.PumpWidget(Build(3.0));
        Assert.Equal(new Size(30, 30), Tester.GetSize(prefix));
        Assert.Equal(new Size(30, 30), Tester.GetSize(suffix));

        node.RequestFocus();
        Tester.PumpAndSettle();
        // The prefix icon is hidden at higher accessibility text scale modes.
        Assert.Equal(Size.Zero, Tester.GetSize(prefix));
        Assert.Equal(new Size(30, 30), Tester.GetSize(suffix));

        Tester.PumpWidget(Build(2.9));
        Tester.PumpAndSettle();
        Assert.Equal(new Size(29, 29), Tester.GetSize(prefix));
        Assert.Equal(new Size(29, 29), Tester.GetSize(suffix));
    }
}
