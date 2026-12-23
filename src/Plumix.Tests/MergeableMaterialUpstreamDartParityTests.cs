using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/mergeable_material_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class MergeableMaterialUpstreamDartParityTests : UpstreamDartTestBase
{
    private enum RadiusType
    {
        Sharp,
        Shifting,
        Round,
    }

    private static void Matches(BorderRadius? borderRadius, RadiusType top, RadiusType bottom)
    {
        Radius cardRadius = MaterialEdges.KMaterialEdges[MaterialType.Card]!.Value.TopLeft;

        switch (top)
        {
            case RadiusType.Sharp:
                Assert.Equal(Radius.Zero, borderRadius?.TopLeft);
                Assert.Equal(Radius.Zero, borderRadius?.TopRight);
                break;
            case RadiusType.Shifting:
                Assert.True(borderRadius?.TopLeft.X > 0.0);
                Assert.True(borderRadius?.TopLeft.X < cardRadius.X);
                Assert.True(borderRadius?.TopLeft.Y > 0.0);
                Assert.True(borderRadius?.TopLeft.Y < cardRadius.Y);
                Assert.True(borderRadius?.TopRight.X > 0.0);
                Assert.True(borderRadius?.TopRight.X < cardRadius.X);
                Assert.True(borderRadius?.TopRight.Y > 0.0);
                Assert.True(borderRadius?.TopRight.Y < cardRadius.Y);
                break;
            case RadiusType.Round:
                Assert.Equal(cardRadius, borderRadius?.TopLeft);
                Assert.Equal(cardRadius, borderRadius?.TopRight);
                break;
        }

        switch (bottom)
        {
            case RadiusType.Sharp:
                Assert.Equal(Radius.Zero, borderRadius?.BottomLeft);
                Assert.Equal(Radius.Zero, borderRadius?.BottomRight);
                break;
            case RadiusType.Shifting:
                Assert.True(borderRadius?.BottomLeft.X > 0.0);
                Assert.True(borderRadius?.BottomLeft.X < cardRadius.X);
                Assert.True(borderRadius?.BottomLeft.Y > 0.0);
                Assert.True(borderRadius?.BottomLeft.Y < cardRadius.Y);
                Assert.True(borderRadius?.BottomRight.X > 0.0);
                Assert.True(borderRadius?.BottomRight.X < cardRadius.X);
                Assert.True(borderRadius?.BottomRight.Y > 0.0);
                Assert.True(borderRadius?.BottomRight.Y < cardRadius.Y);
                break;
            case RadiusType.Round:
                Assert.Equal(cardRadius, borderRadius?.BottomLeft);
                Assert.Equal(cardRadius, borderRadius?.BottomRight);
                break;
        }
    }

    // Returns the border radius decoration of an item within a MergeableMaterial.
    // This depends on the exact structure of objects built by the Material and
    // MergeableMaterial widgets.
    private static BorderRadius? GetBorderRadius(FrameworkDartTester tester, int index)
    {
        List<Element> containers = tester.ElementList(Find.ByType<Container>()).ToList();

        var container = (Container)containers[index].Widget;
        BoxDecoration? boxDecoration = (BoxDecoration?)container.Decoration;

        return boxDecoration!.BorderRadius?.Resolve(TextDirection.Ltr);
    }

    [Fact(DisplayName = "MergeableMaterial empty")]
    public void MergeableMaterialEmpty()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new SingleChildScrollView(child: new MergeableMaterial()))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(0, box.Size.Height);
    }

    [Fact(DisplayName = "MergeableMaterial update slice")]
    public void MergeableMaterialUpdateSlice()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(100.0, box.Size.Height);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 200.0)),
                        ])))));

        box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200.0, box.Size.Height);
    }

    [Fact(DisplayName = "MergeableMaterial swap slices")]
    public void MergeableMaterialSwapSlices()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200.0, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200.0, box.Size.Height);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(200.0, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial paints shadows")]
    public void MergeableMaterialPaintsShadows()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RRect rrect = MaterialEdges.KMaterialEdges[MaterialType.Card]!.Value.ToRRect(Rect.FromLTRB(
            0.0,
            0.0,
            800.0,
            100.0));
        PaintAssert.Paints(
            Find.ByType<MergeableMaterial>(),
            PaintPattern.Paints
                .Shadow(elevation: 2.0)
                .RRect(rrect: rrect, color: MaterialColors.White, hasMaskFilter: false));
    }

    [Fact(DisplayName = "MergeableMaterial skips shadow for zero elevation")]
    public void MergeableMaterialSkipsShadowForZeroElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        elevation: 0,
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        PaintAssert.DoesNotPaint(Find.ByType<MergeableMaterial>(), PaintPattern.Paints.Shadow(elevation: 0.0));
    }

    [Fact(DisplayName = "MergeableMaterial merge gap")]
    public void MergeableMaterialMergeGap()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 216);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial separate slices")]
    public void MergeableMaterialSeparateSlices()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 216);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial separate merge separate")]
    public void MergeableMaterialSeparateMergeSeparate()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 216);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 216);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 216);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial insert slice")]
    public void MergeableMaterialInsertSlice()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        Assert.Equal(300, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 2), RadiusType.Sharp, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial remove slice")]
    public void MergeableMaterialRemoveSlice()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(300, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 2), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump();
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial insert chunk")]
    public void MergeableMaterialInsertChunk()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("y")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 332);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 2), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(332, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 2), RadiusType.Round, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial remove chunk")]
    public void MergeableMaterialRemoveChunk()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("y")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(332, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 2), RadiusType.Round, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 332);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(200, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Sharp);
        Matches(GetBorderRadius(tester, 1), RadiusType.Sharp, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial replace gap with chunk")]
    public void MergeableMaterialReplaceGapWithChunk()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("y")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("z")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 332);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 2), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(332, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 2), RadiusType.Round, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial replace chunk with gap")]
    public void MergeableMaterialReplaceChunkWithGap()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("y")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(332, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 2), RadiusType.Round, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("z")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 332);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
    }

    [Fact(DisplayName = "MergeableMaterial insert and separate slice")]
    public void MergeableMaterialInsertAndSeparateSlice()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<MergeableMaterial>());
        Assert.Equal(100, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);

        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.True(box.Size.Height < 216);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Shifting);
        Matches(GetBorderRadius(tester, 1), RadiusType.Shifting, RadiusType.Round);

        tester.Pump(TimeSpan.FromMilliseconds(100));
        Assert.Equal(216, box.Size.Height);

        Matches(GetBorderRadius(tester, 0), RadiusType.Round, RadiusType.Round);
        Matches(GetBorderRadius(tester, 1), RadiusType.Round, RadiusType.Round);
    }

    private bool IsDivider(BoxDecoration decoration, bool top, bool bottom)
    {
        var side = new BorderSide(color: new Color(0x1F000000), width: 0.5);

        return decoration
            == new BoxDecoration(
                Border: new Border(top: top ? side : BorderSide.None, bottom: bottom ? side : BorderSide.None));
    }

    [Fact(DisplayName = "MergeableMaterial dividers")]
    public void MergeableMaterialDividers()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        hasDividers: true,
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("D"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        List<Widget> animatedContainers = tester.WidgetList<Widget>(Find.ByType<AnimatedContainer>()).ToList();
        List<BoxDecoration> boxes = [];
        foreach (Widget container in animatedContainers)
        {
            boxes.Add((BoxDecoration)((AnimatedContainer)container).Decoration!);
        }

        int offset = 0;

        Assert.True(IsDivider(boxes[offset], false, true));
        Assert.True(IsDivider(boxes[offset + 1], true, true));
        Assert.True(IsDivider(boxes[offset + 2], true, true));
        Assert.True(IsDivider(boxes[offset + 3], true, false));

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        hasDividers: true,
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialGap(key: new ValueKey<string>("x")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("D"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        // Wait for dividers to shrink.
        tester.Pump(TimeSpan.FromMilliseconds(200));

        animatedContainers = tester.WidgetList<Widget>(Find.ByType<AnimatedContainer>()).ToList();
        boxes = [];

        foreach (Widget container in animatedContainers)
        {
            boxes.Add((BoxDecoration)((AnimatedContainer)container).Decoration!);
        }

        offset = 0;

        Assert.True(IsDivider(boxes[offset], false, true));
        Assert.True(IsDivider(boxes[offset + 1], true, false));
        Assert.True(IsDivider(boxes[offset + 2], false, true));
        Assert.True(IsDivider(boxes[offset + 3], true, false));
    }

    [Fact(DisplayName = "MergeableMaterial respects dividerColor")]
    public void MergeableMaterialRespectsDividerColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color dividerColor = MaterialColors.Red;
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        hasDividers: true,
                        dividerColor: dividerColor,
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                            new MaterialSlice(
                                key: new ValueKey<string>("B"),
                                child: new SizedBox(width: 100.0, height: 100.0)),
                        ])))));

        DecoratedBox decoratedBox = tester.Widget<DecoratedBox>(Find.ByType<DecoratedBox>().Last);
        var decoration = (BoxDecoration)decoratedBox.Decoration;
        // Since we are getting the last DecoratedBox, it will have a Border.top.
        Assert.Equal(dividerColor, decoration.Border!.Top.Color);
    }

    [Fact(DisplayName = "MergeableMaterial respects MaterialSlice.color")]
    public void MergeableMaterialRespectsMaterialSliceColor()
    {
        using FrameworkDartTester tester = CreateTester();
        Color themeCardColor = MaterialColors.Red;
        Color materialSliceColor = MaterialColors.Green;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(cardColor: themeCardColor),
            home: new Scaffold(
                body: new SingleChildScrollView(
                    child: new MergeableMaterial(
                        children: [
                            new MaterialSlice(
                                key: new ValueKey<string>("A"),
                                color: materialSliceColor,
                                child: new SizedBox(height: 100, width: 100)),
                            new MaterialGap(key: new ValueKey<string>("B")),
                            new MaterialSlice(
                                key: new ValueKey<string>("C"),
                                child: new SizedBox(height: 100, width: 100)),
                        ])))));

        var boxDecoration = (BoxDecoration)tester.Widget<Container>(Find.ByType<Container>().First).Decoration!;
        Assert.Equal(materialSliceColor, boxDecoration.Color);

        boxDecoration = (BoxDecoration)tester.Widget<Container>(Find.ByType<Container>().Last).Decoration!;
        Assert.Equal(themeCardColor, boxDecoration.Color);
    }

    [Fact(DisplayName = "MergeableMaterial does not crash at zero area")]
    public void MergeableMaterialDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        AddTearDown(() => tester.View.Reset());
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new SingleChildScrollView(child: new MergeableMaterial()))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<MergeableMaterial>()));
    }
}
