using Plumix.Foundation;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class MaterialBarControlsTests
{
    [Fact]
    public void BottomAppBar_ValidatesNumericContracts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BottomAppBar(elevation: -1));
    }

    [Fact]
    public void BottomAppBarTheme_CopyWithAndLerpMatchFlutterContracts()
    {
        var beginShape = new CircularNotchedRectangle();
        var endShape = new CircularNotchedRectangle(inverted: true);
        var begin = new BottomAppBarThemeData(
            Color: Colors.Red,
            Elevation: 2,
            Shape: beginShape,
            Height: 60,
            SurfaceTintColor: Colors.Green,
            ShadowColor: Colors.Black,
            Padding: EdgeInsets.All(4));
        var end = new BottomAppBarThemeData(
            Color: Colors.Blue,
            Elevation: 6,
            Shape: endShape,
            Height: 80,
            SurfaceTintColor: Colors.Yellow,
            ShadowColor: Colors.White,
            Padding: EdgeInsets.All(12));

        BottomAppBarThemeData copied = begin.CopyWith(
            color: Colors.Gold,
            height: 72);
        BottomAppBarThemeData? midpoint = BottomAppBarThemeData.Lerp(begin, end, 0.5);

        Assert.Equal(Colors.Gold, copied.Color);
        Assert.Equal(72, copied.Height);
        Assert.Same(beginShape, copied.Shape);
        Assert.NotNull(midpoint);
        Assert.Equal(4, midpoint!.Elevation);
        Assert.Equal(70, midpoint.Height);
        Assert.Equal(EdgeInsets.All(8), midpoint.Padding);
        Assert.Same(endShape, midpoint.Shape);
        Assert.Same(begin, BottomAppBarThemeData.Lerp(begin, begin, 0.5));

        ThemeData animated = ThemeData.Lerp(
            ThemeData.Light with { BottomAppBarTheme = begin },
            ThemeData.Light with { BottomAppBarTheme = end },
            0.5);
        Assert.Equal(midpoint, animated.BottomAppBarTheme);
    }

    [Fact]
    public void ButtonBar_ValidatesNumericContracts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ButtonBar(buttonMinWidth: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ButtonBar(buttonHeight: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ButtonBar(overflowButtonSpacing: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ButtonBarThemeData(ButtonMinWidth: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ButtonBarThemeData(ButtonHeight: -1));
        Assert.Equal(double.PositiveInfinity, new ButtonBar(buttonMinWidth: double.PositiveInfinity).ButtonMinWidth);
        Assert.Equal(
            double.PositiveInfinity,
            new ButtonBarThemeData(ButtonHeight: double.PositiveInfinity).ButtonHeight);
    }

    [Fact]
    public void ButtonBarThemeData_DefaultsCopyLerpAndDiagnosticsMatchSource()
    {
        var empty = new ButtonBarThemeData();
        Assert.Null(empty.Alignment);
        Assert.Null(empty.MainAxisSize);
        Assert.Null(empty.ButtonTextTheme);
        Assert.Null(empty.ButtonMinWidth);
        Assert.Null(empty.ButtonHeight);
        Assert.Null(empty.ButtonPadding);
        Assert.Null(empty.ButtonAlignedDropdown);
        Assert.Null(empty.LayoutBehavior);
        Assert.Null(empty.OverflowDirection);
        Assert.Equal(empty, empty.CopyWith());
        Assert.Null(ButtonBarThemeData.Lerp(null, null, 0));
        Assert.Same(empty, ButtonBarThemeData.Lerp(empty, empty, 0.5));

        var start = new ButtonBarThemeData(
            Alignment: MainAxisAlignment.End,
            MainAxisSize: MainAxisSize.Min,
            ButtonTextTheme: ButtonTextTheme.Primary,
            ButtonMinWidth: 20,
            ButtonHeight: 20,
            ButtonPadding: EdgeInsetsGeometry.Symmetric(vertical: 5),
            ButtonAlignedDropdown: false,
            LayoutBehavior: ButtonBarLayoutBehavior.Padded,
            OverflowDirection: VerticalDirection.Down);
        var end = new ButtonBarThemeData(
            Alignment: MainAxisAlignment.Center,
            MainAxisSize: MainAxisSize.Max,
            ButtonTextTheme: ButtonTextTheme.Accent,
            ButtonMinWidth: 10,
            ButtonHeight: 40,
            ButtonPadding: EdgeInsetsGeometry.Symmetric(horizontal: 10),
            ButtonAlignedDropdown: true,
            LayoutBehavior: ButtonBarLayoutBehavior.Constrained,
            OverflowDirection: VerticalDirection.Up);
        ButtonBarThemeData midpoint = ButtonBarThemeData.Lerp(start, end, 0.5)!;
        Assert.Equal(MainAxisAlignment.Center, midpoint.Alignment);
        Assert.Equal(MainAxisSize.Max, midpoint.MainAxisSize);
        Assert.Equal(ButtonTextTheme.Accent, midpoint.ButtonTextTheme);
        Assert.Equal(15, midpoint.ButtonMinWidth);
        Assert.Equal(30, midpoint.ButtonHeight);
        Assert.Equal(EdgeInsetsGeometry.FromLTRB(5, 2.5, 5, 2.5), midpoint.ButtonPadding);
        Assert.True(midpoint.ButtonAlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Constrained, midpoint.LayoutBehavior);
        Assert.Equal(VerticalDirection.Up, midpoint.OverflowDirection);

        if (!Constants.KDebugMode)
        {
            // `debugFillProperties` is an assert-only body in Dart, so it fills nothing outside a
            // debug build; the defaults/copy/lerp contract above holds in every build.
            return;
        }

        var defaultDiagnostics = new DiagnosticPropertiesBuilder();
        empty.DebugFillProperties(defaultDiagnostics);
        Assert.DoesNotContain(
            defaultDiagnostics.Properties,
            node => !node.IsFiltered(DiagnosticLevel.Info));
        var diagnostics = new DiagnosticPropertiesBuilder();
        midpoint.DebugFillProperties(diagnostics);
        Assert.Equal(9, diagnostics.Properties.Count(node => !node.IsFiltered(DiagnosticLevel.Info)));
    }

    [Fact]
    public void ButtonBar_DefaultsOverrideParentButtonTheme()
    {
        ButtonThemeData? captured = null;
        using var harness = new WidgetRenderHarness(Wrap(
            new ButtonTheme(
                new ButtonThemeData(
                    AlignedDropdown: true,
                    TextTheme: ButtonTextTheme.Normal,
                    MinWidth: 12,
                    Height: 13,
                    Padding: EdgeInsets.All(2),
                    LayoutBehavior: ButtonBarLayoutBehavior.Constrained),
                new ButtonBar(children: [new ButtonThemeProbe(value => captured = value)]))));
        harness.Pump(new Size(320, 100));

        Assert.NotNull(captured);
        Assert.Equal(ButtonTextTheme.Primary, captured!.TextTheme);
        Assert.Equal(64, captured.MinWidth);
        Assert.Equal(36, captured.Height);
        Assert.Equal(EdgeInsetsGeometry.Symmetric(horizontal: 8), captured.Padding);
        Assert.False(captured.AlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Padded, captured.LayoutBehavior);
    }

    [Fact]
    public void ButtonBar_LocalThemeAndWidgetValuesFollowPrecedence()
    {
        ButtonThemeData? themeCaptured = null;
        var data = new ButtonBarThemeData(
            Alignment: MainAxisAlignment.Center,
            MainAxisSize: MainAxisSize.Min,
            ButtonTextTheme: ButtonTextTheme.Accent,
            ButtonMinWidth: 70,
            ButtonHeight: 42,
            ButtonPadding: EdgeInsetsGeometry.DirectionalOnly(start: 14, top: 2, end: 6, bottom: 2),
            ButtonAlignedDropdown: true,
            LayoutBehavior: ButtonBarLayoutBehavior.Constrained,
            OverflowDirection: VerticalDirection.Up);
        using var themed = new WidgetRenderHarness(Wrap(
            new ButtonBarTheme(
                data,
                new ButtonBar(children: [new ButtonThemeProbe(value => themeCaptured = value)]))));
        themed.Pump(new Size(320, 100));
        Assert.NotNull(themeCaptured);
        Assert.Equal(ButtonTextTheme.Accent, themeCaptured!.TextTheme);
        Assert.Equal(70, themeCaptured.MinWidth);
        Assert.Equal(42, themeCaptured.Height);
        Assert.True(themeCaptured.AlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Constrained, themeCaptured.LayoutBehavior);

        ButtonThemeData? widgetCaptured = null;
        using var explicitHarness = new WidgetRenderHarness(Wrap(
            new ButtonBarTheme(
                data,
                new ButtonBar(
                    buttonTextTheme: ButtonTextTheme.Primary,
                    buttonMinWidth: 90,
                    buttonHeight: 48,
                    buttonPadding: EdgeInsetsGeometry.DirectionalOnly(start: 16, top: 4, end: 8, bottom: 4),
                    buttonAlignedDropdown: false,
                    layoutBehavior: ButtonBarLayoutBehavior.Padded,
                    children: [new ButtonThemeProbe(value => widgetCaptured = value)]))));
        explicitHarness.Pump(new Size(320, 100));
        Assert.NotNull(widgetCaptured);
        Assert.Equal(ButtonTextTheme.Primary, widgetCaptured!.TextTheme);
        Assert.Equal(90, widgetCaptured.MinWidth);
        Assert.Equal(48, widgetCaptured.Height);
        Assert.False(widgetCaptured.AlignedDropdown);
        Assert.Equal(ButtonBarLayoutBehavior.Padded, widgetCaptured.LayoutBehavior);
    }

    [Fact]
    public void ButtonBar_WideLayoutUsesRowAlignmentAndMainAxisSize()
    {
        using var maxHarness = new WidgetRenderHarness(Wrap(new ButtonBar(
            alignment: MainAxisAlignment.End,
            children:
            [
                new SizedBox(width: 40, height: 20),
                new SizedBox(width: 50, height: 20),
            ])));
        maxHarness.Pump(new Size(240, 100));
        var maxRow = FindDescendant<RenderButtonBarRow>(maxHarness.RenderView);
        Assert.NotNull(maxRow);
        Assert.True(maxRow!.Size.Width > 200);
        var first = maxRow.FirstChild!;
        var second = maxRow.ChildAfter(first)!;
        Assert.True(((FlexParentData)first.parentData!).offset.Dx > 100);
        Assert.True(((FlexParentData)second.parentData!).offset.Dx > ((FlexParentData)first.parentData!).offset.Dx);

        using var minHarness = new WidgetRenderHarness(Wrap(new ButtonBar(
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new SizedBox(width: 40, height: 20),
                new SizedBox(width: 50, height: 20),
            ])));
        minHarness.Pump(new Size(240, 100));
        var minRow = FindDescendant<RenderButtonBarRow>(minHarness.RenderView);
        Assert.NotNull(minRow);
        Assert.True(minRow!.Size.Width < 120);
    }

    [Fact]
    public void ButtonBar_NarrowLayoutStacksWithSpacingAndVerticalDirection()
    {
        using var downHarness = new WidgetRenderHarness(Wrap(new ButtonBar(
            alignment: MainAxisAlignment.End,
            overflowButtonSpacing: 10,
            children:
            [
                new SizedBox(width: 100, height: 20),
                new SizedBox(width: 100, height: 20),
            ])));
        downHarness.Pump(new Size(150, 120));
        var down = FindDescendant<RenderButtonBarRow>(downHarness.RenderView);
        Assert.NotNull(down);
        Assert.Equal(50, down!.Size.Height, 3);
        var downFirst = down.FirstChild!;
        var downSecond = down.ChildAfter(downFirst)!;
        Assert.Equal(0, ((FlexParentData)downFirst.parentData!).offset.Dy, 3);
        Assert.Equal(30, ((FlexParentData)downSecond.parentData!).offset.Dy, 3);

        using var upHarness = new WidgetRenderHarness(Wrap(new ButtonBar(
            overflowDirection: VerticalDirection.Up,
            overflowButtonSpacing: 10,
            children:
            [
                new SizedBox(width: 100, height: 20),
                new SizedBox(width: 100, height: 20),
            ])));
        upHarness.Pump(new Size(150, 120));
        var up = FindDescendant<RenderButtonBarRow>(upHarness.RenderView);
        Assert.NotNull(up);
        var upFirst = up!.FirstChild!;
        var upSecond = up.ChildAfter(upFirst)!;
        Assert.Equal(30, ((FlexParentData)upFirst.parentData!).offset.Dy, 3);
        Assert.Equal(0, ((FlexParentData)upSecond.parentData!).offset.Dy, 3);
    }

    [Theory]
    [InlineData(TextDirection.Ltr, MainAxisAlignment.End, 50)]
    [InlineData(TextDirection.Ltr, MainAxisAlignment.Start, 0)]
    [InlineData(TextDirection.Rtl, MainAxisAlignment.End, 0)]
    [InlineData(TextDirection.Rtl, MainAxisAlignment.Start, 50)]
    [InlineData(TextDirection.Rtl, MainAxisAlignment.SpaceEvenly, 50)]
    public void ButtonBar_OverflowAlignmentUsesSourceTextDirectionPolicy(
        TextDirection textDirection,
        MainAxisAlignment alignment,
        double expectedX)
    {
        using var harness = new WidgetRenderHarness(
            new Directionality(
                textDirection,
                new Theme(
                    ThemeData.Light,
                    new SizedBox(
                        width: 150,
                        child: new ButtonBar(
                            alignment: alignment,
                            buttonPadding: EdgeInsetsGeometry.Zero,
                            children:
                            [
                                new SizedBox(width: 100, height: 20),
                                new SizedBox(width: 100, height: 20),
                            ])))));
        harness.Pump(new Size(150, 100));

        RenderButtonBarRow row = Assert.IsType<RenderButtonBarRow>(
            FindDescendant<RenderButtonBarRow>(harness.RenderView));
        Assert.Equal(expectedX, ((FlexParentData)row.FirstChild!.parentData!).offset.Dx, 3);
        Assert.Equal(new Size(150, 40), row.GetDryLayout(new BoxConstraints(MaxWidth: 150, MaxHeight: 100)));
    }

    [Fact]
    public void ButtonBar_ConstrainedLayoutHasMinimumHeight52()
    {
        using var harness = new WidgetRenderHarness(Wrap(new ButtonBar(
            layoutBehavior: ButtonBarLayoutBehavior.Constrained,
            children: [new SizedBox(width: 40, height: 10)])));
        harness.Pump(new Size(200, 100));
        Assert.True(harness.RenderView.Child!.Size.Height >= 52);
    }

    private static Widget Wrap(Widget child, ThemeData? theme = null, EdgeInsets? mediaPadding = null) =>
        new Directionality(
            TextDirection.Ltr,
            new MediaQuery(
                new MediaQueryData(Size: new Size(400, 600), Padding: mediaPadding ?? default),
                new Theme(theme ?? ThemeData.Light, child)));

    private static T? FindDescendant<T>(RenderObject? root) where T : RenderObject
    {
        if (root is null) return null;
        if (root is T match) return match;
        T? result = null;
        root.VisitChildren(child => result ??= FindDescendant<T>(child));
        return result;
    }

    private static List<T> FindDescendants<T>(RenderObject? root) where T : RenderObject
    {
        var result = new List<T>();
        if (root is null) return result;
        if (root is T match) result.Add(match);
        root.VisitChildren(child => result.AddRange(FindDescendants<T>(child)));
        return result;
    }

    private sealed class ButtonThemeProbe(Action<ButtonThemeData> capture) : StatelessWidget
    {
        public override Widget Build(BuildContext context)
        {
            capture(ButtonTheme.Of(context));
            return new SizedBox(width: 20, height: 20);
        }
    }

    private sealed class WidgetRenderHarness : IDisposable
    {
        private readonly BuildOwner _owner = TestBuildOwner.Create();
        private readonly HarnessRootElement _rootElement;
        private readonly PipelineOwner _pipeline;

        public WidgetRenderHarness(Widget rootWidget)
        {
            RenderView = new RenderView(new FlutterView(new Size(800, 600)));
            _pipeline = new PipelineOwner(RenderView);
            _pipeline.Attach(RenderView);
            _rootElement = new HarnessRootElement(RenderView, rootWidget);
            _rootElement.Attach(_owner);
            _owner.BuildScope(_rootElement, () => _rootElement.Mount(parent: null, newSlot: null));
            _owner.PumpFrame();
        }

        public RenderView RenderView { get; }

        public void Pump(Size size)
        {
            _owner.PumpFrame(_pipeline, size);
        }

        public void Dispose() => _rootElement.UnmountRoot();

        private sealed class HarnessRootElement : Element, IRenderObjectHost
        {
            private readonly RenderView _renderView;
            private Element? _child;
            public HarnessRootElement(RenderView renderView, Widget widget) : base(widget) => _renderView = renderView;
            public override RenderObject? RenderObject => _child?.RenderObject;
            public override Element? RenderObjectAttachingChild => _child;
            protected override void OnMount() { base.OnMount(); Rebuild(); }
            protected override void PerformRebuild()
            {
                base.PerformRebuild();
                _child = UpdateChild(_child, Widget, Slot);
            }
            public override void Update(Widget newWidget)
            {
                base.Update(newWidget);
                Owner!.BuildScope(this, () => Rebuild(force: true));
            }
            public override void ForgetChild(Element child) { if (ReferenceEquals(_child, child)) _child = null; }
            public override void VisitChildren(Action<Element> visitor) { if (_child is not null) visitor(_child); }
            public void InsertRenderObjectChild(RenderObject child, object? slot) => _renderView.Child = (RenderBox)child;
            public void MoveRenderObjectChild(RenderObject child, object? oldSlot, object? newSlot) { }
            public void RemoveRenderObjectChild(RenderObject child, object? slot) { if (ReferenceEquals(_renderView.Child, child)) _renderView.Child = null; }
        }
    }
}
