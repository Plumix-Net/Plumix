using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/search_anchor.dart
// Mirrors the SearchBar tests of material-ui-src/test/search_anchor_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class SearchBarDartParityTests : IDisposable
{
    private static readonly Color Pressed = MaterialColors.Red;
    private static readonly Color Hovered = MaterialColors.Orange;
    private static readonly Color Focused = MaterialColors.Yellow;
    private static readonly Color Default = MaterialColors.Green;

    private readonly FrameworkDartTester _tester;

    public SearchBarDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
        _tester = new FrameworkDartTester(
            fakeGestureTimers: true,
            semanticsEnabled: true,
            registerTestTextInput: true);
    }

    public void Dispose()
    {
        _tester.Dispose();
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static readonly Finder Bar = Find.ByType<SearchBar>();

    private MaterialWidget BarMaterial =>
        _tester.Widget<MaterialWidget>(Find.Descendant(of: Bar, matching: Find.ByType<MaterialWidget>()));

    private void PumpBar(SearchBar bar) => _tester.PumpWidget(
        new MaterialApp(home: new Center(child: new MaterialWidget(child: bar))));

    private static WidgetStateProperty<T> ByState<T>(T pressed, T hovered, T focused, T other) =>
        WidgetStateProperty<T>.ResolveWith(states =>
            states.Contains(WidgetState.Pressed) ? pressed
            : states.Contains(WidgetState.Hovered) ? hovered
            : states.Contains(WidgetState.Focused) ? focused
            : other);

    private static WidgetStateProperty<Color?> StateColor() => ByState<Color?>(Pressed, Hovered, Focused, Default);

    private static WidgetStateProperty<TextStyle?> StateTextStyle()
    {
        TextStyle style = new ThemeData().TextTheme.BodyLarge!;
        return ByState<TextStyle?>(
            style.CopyWith(color: Pressed),
            style.CopyWith(color: Hovered),
            style.CopyWith(color: Focused),
            null);
    }

    // The upstream state tests all hover the bar, press it and leave it focused.
    private void ExpectStates<T>(Func<T> read, T hovered, T pressed, T focused)
    {
        TestGesture gesture = _tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();
        gesture.MoveTo(_tester.GetCenter(Bar));
        _tester.Pump();
        Assert.Equal(hovered, read());

        gesture.Down(_tester.GetCenter(Bar));
        _tester.PumpAndSettle();
        Assert.Equal(pressed, read());

        gesture.Up();
        _tester.Pump();
        // Remove the pointer so we are no longer hovering.
        gesture.RemovePointer();
        _tester.Pump();
        Assert.Equal(focused, read());
    }

    private void ExpectColorStates(Func<Color?> read) =>
        ExpectStates(() => read()?.Value, Hovered.Value, Pressed.Value, Focused.Value);

    [Fact]
    public void Defaults()
    {
        var theme = new ThemeData();
        _tester.PumpWidget(new MaterialApp(
            theme: theme,
            home: new MaterialWidget(child: new SearchBar(hintText: "hint text"))));

        MaterialWidget material = BarMaterial;
        Assert.Equal(TimeSpan.FromMilliseconds(200), material.AnimationDuration);
        Assert.True(material.BorderOnForeground);
        Assert.Null(material.BorderRadius);
        Assert.Equal(Clip.None, material.ClipBehavior);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.SurfaceContainerHigh, material.Color!);
        Assert.Equal(6.0, material.Elevation);
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.Shadow, material.ShadowColor!);
        ColorMatchers.AssertSameColorAs(MaterialColors.Transparent, material.SurfaceTintColor!);
        Assert.Equal(new StadiumBorder(), material.Shape);

        TextStyle hint = _tester.Widget<Text>(Find.Text("hint text")).Style!;
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.OnSurfaceVariant, hint.Color!);
        Assert.Equal(16.0, hint.FontSize);
        Assert.Equal(FontWeight.W400, hint.FontWeight);

        _tester.EnterText(Bar, "entered text");
        TextStyle input = _tester.Widget<EditableText>(Find.ByType<EditableText>()).Style!;
        ColorMatchers.AssertSameColorAs(theme.ColorScheme.OnSurface, input.Color!);
        Assert.Equal(16.0, input.FontSize);
        Assert.Equal(FontWeight.W400, input.FontWeight);
    }

    [Fact]
    public void RespectsController()
    {
        using var controller = new TextEditingController("default text");
        PumpBar(new SearchBar(controller: controller));
        Finds.OneWidget(Find.Text("default text"));

        _tester.EnterText(Bar, "updated text");
        Assert.Equal("updated text", controller.Text);
        Finds.Nothing(Find.Text("default text"));
        Finds.OneWidget(Find.Text("updated text"));
    }

    [Fact]
    public void FocusNodeIsHotSwappable()
    {
        using var node1 = new FocusNode();
        using var node2 = new FocusNode();
        PumpBar(new SearchBar(focusNode: node1));
        Assert.False(node1.HasFocus);
        node1.RequestFocus();
        _tester.Pump();
        Assert.True(node1.HasFocus);
        node1.Unfocus();
        _tester.Pump();
        Assert.False(node1.HasFocus);

        PumpBar(new SearchBar(focusNode: node2));
        Assert.False(node1.HasFocus);
        Assert.False(node2.HasFocus);
        node2.RequestFocus();
        _tester.Pump();
        Assert.False(node1.HasFocus);
        Assert.True(node2.HasFocus);
        node2.Unfocus();
        _tester.Pump();
        Assert.False(node2.HasFocus);

        PumpBar(new SearchBar());
        _tester.Tap(Bar);
        _tester.Pump();
        Assert.False(node1.HasFocus);
        Assert.False(node2.HasFocus);
    }

    [Theory]
    [InlineData(TextDirection.Ltr)]
    [InlineData(TextDirection.Rtl)]
    public void DefaultLayoutAndPadding(TextDirection direction)
    {
        _tester.PumpWidget(new MaterialApp(home: new Directionality(
            direction,
            new Center(child: new SearchBar(
                leading: new IconButton(icon: new Icon(Icons.Search), onPressed: () => { }),
                trailing: [new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })])))));

        Rect bar = _tester.GetRect(Bar);
        Assert.Equal(Rect.FromLTRB(0.0, 272.0, 800.0, 328.0), bar);
        Rect leading = _tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Search));
        Rect field = _tester.GetRect(Find.ByType<TextField>());
        Rect trailing = _tester.GetRect(Find.WidgetWithIcon<IconButton>(Icons.Menu));
        if (direction == TextDirection.Ltr)
        {
            // The icon button has 8.0 padding, so the icon is 16.0 from the edge, which matches the spec.
            Assert.Equal(bar.Left + 8.0, leading.Left);
            Assert.Equal(leading.Right + 8.0, field.Left);
            Assert.Equal(field.Right + 8.0, trailing.Left);
            Assert.Equal(bar.Right - 8.0, trailing.Right);
        }
        else
        {
            Assert.Equal(bar.Right - 8.0, leading.Right);
            Assert.Equal(leading.Left - 8.0, field.Right);
            Assert.Equal(field.Left - 8.0, trailing.Right);
            Assert.Equal(bar.Left + 8.0, trailing.Left);
        }
    }

    [Fact]
    public void LeadingAndTrailingHaveDefaultIconColors()
    {
        ColorScheme colorScheme = new ThemeData().ColorScheme;
        PumpBar(new SearchBar(
            leading: new IconButton(icon: new Icon(Icons.Search), onPressed: () => { }),
            trailing: [new IconButton(icon: new Icon(Icons.Menu), onPressed: () => { })]));

        ColorMatchers.AssertSameColorAs(colorScheme.OnSurface, IconColor(Icons.Search));
        ColorMatchers.AssertSameColorAs(colorScheme.OnSurfaceVariant, IconColor(Icons.Menu));

        Color IconColor(IconData icon) => _tester.Widget<RichText>(
            Find.Descendant(of: Find.ByIcon(icon), matching: Find.ByType<RichText>())).Text.Style!.Color!;
    }

    [Fact]
    public void RespectsCallbacks()
    {
        int taps = 0;
        int changes = 0;
        string submitted = "";
        PumpBar(new SearchBar(
            onTap: () => taps++,
            onChanged: _ => changes++,
            onSubmitted: text => submitted = text));
        _tester.Tap(Bar);
        Assert.Equal(1, taps);
        _tester.Tap(Bar);
        Assert.Equal(2, taps);

        _tester.EnterText(Bar, "a");
        Assert.Equal(1, changes);
        _tester.EnterText(Bar, "query");
        Assert.Equal(2, changes);
        _tester.TestTextInput.ReceiveAction(TextInputAction.Done);
        Assert.Equal("query", submitted);
    }

    [Fact]
    public void RespectsConstraints()
    {
        PumpBar(new SearchBar(constraints: new BoxConstraints(MaxWidth: 350.0, MinHeight: 80.0)));
        Assert.Equal(new Size(350.0, 80.0), _tester.GetSize(Bar));
    }

    [Fact]
    public void RespectsElevation()
    {
        PumpBar(new SearchBar(elevation: ByState<double?>(0.0, 1.0, 2.0, 3.0)));
        Assert.Equal(3.0, BarMaterial.Elevation);
        ExpectStates(() => BarMaterial.Elevation, hovered: 1.0, pressed: 0.0, focused: 2.0);
    }

    [Fact]
    public void RespectsBackgroundColor()
    {
        PumpBar(new SearchBar(backgroundColor: StateColor()));
        ExpectColorStates(() => BarMaterial.Color);
    }

    [Fact]
    public void RespectsShadowColor()
    {
        PumpBar(new SearchBar(shadowColor: StateColor()));
        ExpectColorStates(() => BarMaterial.ShadowColor);
    }

    [Fact]
    public void RespectsSurfaceTintColor()
    {
        PumpBar(new SearchBar(surfaceTintColor: StateColor()));
        ExpectColorStates(() => BarMaterial.SurfaceTintColor);
    }

    [Fact]
    public void RespectsSideAndShape()
    {
        var pressedSide = new BorderSide(color: MaterialColors.Black, width: 2.0);
        var hoveredSide = new BorderSide(color: MaterialColors.Black, width: 3.0);
        var focusedSide = new BorderSide(color: MaterialColors.Black, width: 4.0);
        PumpBar(new SearchBar(
            side: ByState<BorderSide?>(
                pressedSide,
                hoveredSide,
                focusedSide,
                new BorderSide(color: MaterialColors.Black, width: 5.0)),
            shape: ByState<OutlinedBorder?>(
                new RoundedRectangleBorder(),
                new ContinuousRectangleBorder(),
                new CircleBorder(),
                new StadiumBorder())));
        ExpectStates<ShapeBorder?>(
            () => BarMaterial.Shape,
            hovered: new ContinuousRectangleBorder(side: hoveredSide),
            pressed: new RoundedRectangleBorder(side: pressedSide),
            focused: new CircleBorder(side: focusedSide));
    }

    [Fact]
    public void RespectsPadding()
    {
        PumpBar(new SearchBar(
            leading: new Icon(Icons.Search),
            padding: WidgetStateProperty<EdgeInsetsGeometry?>.All(EdgeInsets.All(16.0)),
            trailing: [new Icon(Icons.Menu)]));
        Rect bar = _tester.GetRect(Bar);
        Rect leading = _tester.GetRect(Find.ByIcon(Icons.Search));
        Rect field = _tester.GetRect(Find.ByType<TextField>());
        Rect trailing = _tester.GetRect(Find.ByIcon(Icons.Menu));
        Assert.Equal(leading.Left - 16.0, bar.Left);
        Assert.Equal(field.Left - 16.0, leading.Right);
        Assert.Equal(trailing.Left - 16.0, field.Right);
        Assert.Equal(bar.Right - 16.0, trailing.Right);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RespectsHintStyle_WhichOverridesTextStyle(bool hasTextStyle)
    {
        PumpBar(new SearchBar(
            hintText: "hint text",
            hintStyle: StateTextStyle(),
            textStyle: hasTextStyle
                ? WidgetStateProperty<TextStyle?>.All(new TextStyle(Color: MaterialColors.Pink))
                : null));
        ExpectColorStates(() => _tester.Widget<Text>(Find.Text("hint text")).Style?.Color);
    }

    [Fact]
    public void RespectsTextStyle()
    {
        using var controller = new TextEditingController("input text");
        PumpBar(new SearchBar(controller: controller, textStyle: StateTextStyle()));
        ExpectColorStates(() => _tester.Widget<EditableText>(Find.ByType<EditableText>()).Style?.Color);
    }

    // Regression test for https://github.com/flutter/flutter/issues/127092.
    [Fact]
    public void TextIsStillCenteredWhenTheFieldIsSmallerThan48()
    {
        PumpBar(new SearchBar(constraints: BoxConstraints.TightFor(height: 35.0)));
        _tester.EnterText(Find.ByType<TextField>(), "input text");
        Assert.Equal(_tester.GetCenter(Bar).Dy, _tester.GetCenter(Find.ByType<EditableText>()).Dy, precision: 6);
    }

    [Fact]
    public void ThemeInputDecorationDoesNotOverrideTheTextFieldStyle()
    {
        _tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(inputDecorationTheme: new InputDecorationThemeData(
                filled: true,
                fillColor: MaterialColors.Yellow,
                hintStyle: new TextStyle(Color: MaterialColors.Purple),
                border: new OutlineInputBorder(),
                enabledBorder: new OutlineInputBorder(),
                focusedBorder: new OutlineInputBorder(),
                contentPadding: EdgeInsets.All(20.0))),
            home: new Center(child: new MaterialWidget(child: new SearchBar(hintText: "hint text")))));
        InputDecoration decoration = _tester.Widget<TextField>(Find.ByType<TextField>()).Decoration!;
        Assert.Equal(EdgeInsetsGeometry.Zero, decoration.ContentPadding);
        Assert.Same(InputBorder.None, decoration.Border);
        Assert.Same(InputBorder.None, decoration.EnabledBorder);
        Assert.Same(InputBorder.None, decoration.FocusedBorder);
        ColorMatchers.AssertSameColorAs(
            new ThemeData().ColorScheme.OnSurfaceVariant,
            _tester.Widget<Text>(Find.Text("hint text")).Style!.Color!);
    }

    [Fact]
    public void Disabled_BlocksInputAndFades()
    {
        using var controller = new TextEditingController("init");
        PumpBar(new SearchBar(controller: controller, enabled: false));
        _tester.EnterText(Bar, "abcdefghi");
        Assert.Equal("init", controller.Text);
        Assert.Equal(
            0.38,
            _tester.Widget<Opacity>(Find.Descendant(of: Bar, matching: Find.ByType<Opacity>())).Value);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SemanticsNodeHasSearchInputType(bool enabled)
    {
        using var controller = new TextEditingController("text");
        using var semantics = new SemanticsTester(_tester);
        PumpBar(new SearchBar(controller: controller, enabled: enabled));
        Assert.Contains(
            semantics.NodesWith(value: "text"),
            node => node.GetSemanticsData().InputType == SemanticsInputType.Search);
    }
}
