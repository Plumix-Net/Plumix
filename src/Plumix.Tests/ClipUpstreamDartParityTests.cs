using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using Path = Plumix.UI.Path;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/clip_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ClipUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<string> Log = [];

    private Color _black = new Color(0xff000000);

    private Color _white = new Color(0xffffffff);

    private Color _red = new Color(0xffff0000);

    private Color _blue = new Color(0xff0000ff);

    [Fact(DisplayName = "ClipRect with a FittedBox child sized to zero works with semantics")]
    public void ClipRectWithAFittedBoxChildSizedToZeroWorksWithSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ClipRect(child: new FittedBox(child: SizedBox.FromSize(
                size: Size.Zero,
                child: new Semantics(image: true, label: "Image"))))));
        Finds.OneWidget(Find.ByType<FittedBox>());
    }

    [Fact(DisplayName = "ClipRRect constructs with the right default values")]
    public void ClipRRectConstructsWithTheRightDefaultValues()
    {
        var clipRRect = new ClipRRect();
        Assert.Equal(Clip.AntiAlias, clipRRect.ClipBehavior);
        Assert.Equal(BorderRadius.Zero, clipRRect.BorderRadius);
    }

    [Fact(DisplayName = "ClipRect")]
    public void ClipRectTest()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 100.0,
                child: new ClipRect(
                    clipper: new ValueClipper<Rect>("a", Rect.FromLTWH(5.0, 5.0, 10.0, 10.0)),
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => Log.Add("tap"))))));
        Assert.Equal((string[])["a"], Log);

        tester.TapAt(new Offset(10.0, 10.0));
        Assert.Equal((string[])["a", "tap"], Log);

        tester.TapAt(new Offset(100.0, 100.0));
        Assert.Equal((string[])["a", "tap"], Log);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 100.0,
                child: new ClipRect(
                    clipper: new ValueClipper<Rect>("a", Rect.FromLTWH(5.0, 5.0, 10.0, 10.0)),
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => Log.Add("tap"))))));
        Assert.Equal((string[])["a", "tap"], Log);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 200.0,
                child: new ClipRect(
                    clipper: new ValueClipper<Rect>("a", Rect.FromLTWH(5.0, 5.0, 10.0, 10.0)),
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => Log.Add("tap"))))));
        Assert.Equal((string[])["a", "tap", "a"], Log);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 200.0,
                child: new ClipRect(
                    clipper: new ValueClipper<Rect>("a", Rect.FromLTWH(5.0, 5.0, 10.0, 10.0)),
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => Log.Add("tap"))))));
        Assert.Equal((string[])["a", "tap", "a"], Log);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 200.0,
                child: new ClipRect(
                    clipper: new ValueClipper<Rect>("b", Rect.FromLTWH(5.0, 5.0, 10.0, 10.0)),
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => Log.Add("tap"))))));
        Assert.Equal((string[])["a", "tap", "a", "b"], Log);

        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: SizedBox.Square(
                dimension: 200.0,
                child: new ClipRect(
                    clipper: new ValueClipper<Rect>("c", Rect.FromLTWH(25.0, 25.0, 10.0, 10.0)),
                    child: new GestureDetector(behavior: HitTestBehavior.Opaque, onTap: () => Log.Add("tap"))))));
        Assert.Equal((string[])["a", "tap", "a", "b", "c"], Log);

        tester.TapAt(new Offset(30.0, 30.0));
        Assert.Equal((string[])["a", "tap", "a", "b", "c", "tap"], Log);

        tester.TapAt(new Offset(100.0, 100.0));
        Assert.Equal((string[])["a", "tap", "a", "b", "c", "tap"], Log);
        Log.Clear();
    }

    private Center GenPhysicalModel(Clip clipBehavior)
    {
        return new Center(child: new RepaintBoundary(child: new ColoredBox(
            color: _white,
            child: new Padding(
                insets: EdgeInsets.All(100.0),
                child: SizedBox.Square(
                    dimension: 100.0,
                    child: Transform.Rotate(
                        angle: 1.0,
                        child: new PhysicalModel(
                            borderRadius: BorderRadius.All(Radius.Circular(20.0)),
                            color: _red,
                            clipBehavior: clipBehavior,
                            child: new ColoredBox(
                                color: _white,
                                child: new RepaintBoundary(child: new Center(child: new Container(
                                    color: _black,
                                    height: 10.0,
                                    width: 10.0)))))))))));
    }

    private Center GenPhysicalShape(Clip clipBehavior)
    {
        return new Center(child: new RepaintBoundary(child: new ColoredBox(
            color: _white,
            child: new Padding(
                insets: EdgeInsets.All(100.0),
                child: SizedBox.Square(
                    dimension: 100.0,
                    child: Transform.Rotate(
                        angle: 1.0,
                        child: new PhysicalShape(
                            clipper: new ShapeBorderClipper(
                                shape: new BeveledRectangleBorder(borderRadius: BorderRadius.All(Radius.Circular(
                                20.0)))),
                            clipBehavior: clipBehavior,
                            color: _red,
                            child: new ColoredBox(
                                color: _white,
                                child: new RepaintBoundary(child: new Center(child: new Container(
                                    color: _black,
                                    height: 10.0,
                                    width: 10.0)))))))))));
    }

    [DebugOnlyFact(DisplayName = "CustomClipper reclips when notified")]
    public void CustomClipperReclipsWhenNotified()
    {
        using FrameworkDartTester tester = CreateTester();
        var clip = new ValueNotifier<Rect>(Rect.FromLTWH(50.0, 50.0, 100.0, 100.0));

        tester.PumpWidget(new ClipRect(clipper: new NotifyClipper<Rect>(clip: clip), child: new Placeholder()));

        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<ClipRect>()),
            PaintPattern.Paints
                .Save()
                .ClipRect(rect: Rect.FromLTWH(50.0, 50.0, 100.0, 100.0))
                .Save()
                .Path()
                .Restore()
                .Restore());

        Assert.False(tester.RenderObject<RenderObject>(Find.ByType<ClipRect>()).DebugNeedsPaint);
        clip.Value = Rect.FromLTWH(50.0, 50.0, 150.0, 100.0);
        Assert.True(tester.RenderObject<RenderObject>(Find.ByType<ClipRect>()).DebugNeedsPaint);

        PaintAssert.Paints(
            tester.RenderObject<RenderObject>(Find.ByType<ClipRect>()),
            PaintPattern.Paints
                .Save()
                .ClipRect(rect: Rect.FromLTWH(50.0, 50.0, 150.0, 100.0))
                .Save()
                .Path()
                .Restore()
                .Restore());
    }

    [Fact(DisplayName = "ClipRRect supports BorderRadiusDirectional")]
    public void ClipRRectSupportsBorderRadiusDirectional()
    {
        using FrameworkDartTester tester = CreateTester();
        var startRadius = Radius.Circular(15.0);
        var endRadius = Radius.Circular(30.0);

        Widget BuildClipRRect(TextDirection textDirection)
        {
            return new Directionality(
                textDirection: textDirection,
                child: new ClipRRect(borderRadius: BorderRadiusDirectional.Horizontal(
                    start: startRadius,
                    end: endRadius)));
        }

        foreach (TextDirection textDirection in Enum.GetValues<TextDirection>())
        {
            tester.PumpWidget(BuildClipRRect(textDirection));
            RenderClipRRect renderClip = tester.AllRenderObjects.OfType<RenderClipRRect>().First();
            bool isRtl = textDirection == TextDirection.Rtl;
            Assert.Equal(isRtl ? endRadius : startRadius, renderClip.BorderRadius.Resolve(textDirection).TopLeft);
            Assert.Equal(isRtl ? startRadius : endRadius, renderClip.BorderRadius.Resolve(textDirection).TopRight);
            Assert.Equal(isRtl ? endRadius : startRadius, renderClip.BorderRadius.Resolve(textDirection).BottomLeft);
            Assert.Equal(isRtl ? startRadius : endRadius, renderClip.BorderRadius.Resolve(textDirection).BottomRight);
        }
    }

    private sealed class ValueClipper<T> : CustomClipper<T>
    {
        public string Message { get; }

        public T Value { get; }

        public ValueClipper(string message, T value)
        {
            Message = message;
            Value = value;
        }

        public override T GetClip(Size size)
        {
            Log.Add(Message);
            return Value;
        }

        public override bool ShouldReclip(CustomClipper<T> oldClipper)
        {
            return ((ValueClipper<T>)oldClipper).Message != Message || !Equals(
                ((ValueClipper<T>)oldClipper).Value, Value);
        }
    }

    private sealed class NotifyClipper<T> : CustomClipper<T>
    {
        public ValueNotifier<T> Clip { get; }

        public NotifyClipper(ValueNotifier<T> clip) : base(reclip: clip)
        {
            Clip = clip;
        }

        public override T GetClip(Size size) => Clip.Value;

        public override bool ShouldReclip(CustomClipper<T> oldClipper) => Clip != ((NotifyClipper<T>)oldClipper).Clip;
    }
}
