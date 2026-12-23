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

// Dart parity source: flutter/packages/flutter/test/widgets/row_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class RowUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "Row with MainAxisAlignment.center - no textDirection")]
    public void RowWithMainAxisAlignmentCenterNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        object exception = null!;
        FlutterError.OnError = details => exception ??= details.Exception;

        // More than one child, so it's not clear what direction to lay out in: should fail.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.Center,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
            ])));

        FlutterError.OnError = oldHandler;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains("textDirection", exception.ToString());
        Assert.Equal((int[])[], OrderPainter.Log);
    }

    [DebugOnlyFact(DisplayName = "Row with MainAxisAlignment.end - no textDirection")]
    public void RowWithMainAxisAlignmentEndNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        object exception = null!;
        FlutterError.OnError = details => exception ??= details.Exception;

        // No direction so this should fail, asking for a direction.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.End,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
            ])));

        FlutterError.OnError = oldHandler;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains("textDirection", exception.ToString());
        Assert.Equal((int[])[], OrderPainter.Log);
    }

    [DebugOnlyFact(DisplayName = "Row with MainAxisAlignment.spaceBetween - no textDirection")]
    public void RowWithMainAxisAlignmentSpaceBetweenNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        object exception = null!;
        FlutterError.OnError = details => exception ??= details.Exception;

        // More than one child, so it's not clear what direction to lay out in: should fail.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
            ])));

        FlutterError.OnError = oldHandler;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains("textDirection", exception.ToString());
        Assert.Equal((int[])[], OrderPainter.Log);
    }

    [DebugOnlyFact(DisplayName = "Row with MainAxisAlignment.spaceAround - no textDirection")]
    public void RowWithMainAxisAlignmentSpaceAroundNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        var child3Key = new ValueKey<string>("child3");

        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        object exception = null!;
        FlutterError.OnError = details => exception ??= details.Exception;

        // More than one child, so it's not clear what direction to lay out in: should fail.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
                new SizedBox(key: child3Key, width: 100.0, height: 100.0, child: Log(4)),
            ])));

        FlutterError.OnError = oldHandler;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains("textDirection", exception.ToString());
        Assert.Equal((int[])[], OrderPainter.Log);
    }

    [DebugOnlyFact(DisplayName = "Row with MainAxisAlignment.spaceEvenly - no textDirection")]
    public void RowWithMainAxisAlignmentSpaceEvenlyNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        object exception = null!;
        FlutterError.OnError = details => exception ??= details.Exception;

        // More than one child, so it's not clear what direction to lay out in: should fail.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            children:
            [
                new SizedBox(key: child0Key, width: 200.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 200.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 200.0, height: 100.0, child: Log(3)),
            ])));

        FlutterError.OnError = oldHandler;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains("textDirection", exception.ToString());
        Assert.Equal((int[])[], OrderPainter.Log);
    }

    [DebugOnlyFact(DisplayName = "Row and MainAxisSize.min - no textDirection")]
    public void RowAndMainAxisSizeMinNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("rowKey");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        object exception = null!;
        FlutterError.OnError = details => exception ??= details.Exception;

        // Default is MainAxisAlignment.start so this should fail, asking for a direction.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisSize: MainAxisSize.Min,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 150.0, height: 100.0, child: Log(2)),
            ])));

        FlutterError.OnError = oldHandler;
        Assert.IsAssignableFrom<AssertionError>(exception);
        Assert.Contains("textDirection", exception.ToString());
        Assert.Equal((int[])[], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row MainAxisSize.min layout at zero size - no textDirection")]
    public void RowMainAxisSizeMinLayoutAtZeroSizeNoTextDirection()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var childKey = new ValueKey<string>("childKey");

        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new Row(
            mainAxisSize: MainAxisSize.Min,
            mainAxisAlignment: MainAxisAlignment.Center,
            children: [new SizedBox(key: childKey, width: 100.0, height: 100.0)]))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(0.0, renderBox.Size.Height);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.center - LTR")]
    public void RowWithMainAxisAlignmentCenterLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's left edges should be at 300, 400
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.Center,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(400.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.end - LTR")]
    public void RowWithMainAxisAlignmentEndLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's left edges should be at 500, 600, 700.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            textDirection: TextDirection.Ltr,
            mainAxisAlignment: MainAxisAlignment.End,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(500.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(600.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(700.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.spaceBetween - LTR")]
    public void RowWithMainAxisAlignmentSpaceBetweenLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's left edges should be at 0, 350, 700
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(0.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(350.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(700.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.spaceAround - LTR")]
    public void RowWithMainAxisAlignmentSpaceAroundLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        var child3Key = new ValueKey<string>("child3");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's left edges should be at 50, 250, 450, 650
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
                new SizedBox(key: child3Key, width: 100.0, height: 100.0, child: Log(4)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(50.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(250.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(450.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child3Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(650.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3, 4], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.spaceEvenly - LTR")]
    public void RowWithMainAxisAlignmentSpaceEvenlyLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 200x100 children's left edges should be at 50, 300, 550
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            textDirection: TextDirection.Ltr,
            children:
            [
                new SizedBox(key: child0Key, width: 200.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 200.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 200.0, height: 100.0, child: Log(3)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(200.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(50.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(200.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(200.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(550.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row MainAxisSize.min layout at zero size - LTR")]
    public void RowMainAxisSizeMinLayoutAtZeroSizeLTR()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var childKey = new ValueKey<string>("childKey");

        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new Row(
            textDirection: TextDirection.Ltr,
            mainAxisSize: MainAxisSize.Min,
            mainAxisAlignment: MainAxisAlignment.Center,
            children: [new SizedBox(key: childKey, width: 100.0, height: 100.0)]))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(0.0, renderBox.Size.Height);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.center - RTL")]
    public void RowWithMainAxisAlignmentCenterRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's right edges should be at 300, 400 from the right
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.Center,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(400.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.end - RTL")]
    public void RowWithMainAxisAlignmentEndRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's right edges should be at 500, 600, 700 from the right.
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            textDirection: TextDirection.Rtl,
            mainAxisAlignment: MainAxisAlignment.End,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(200.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(100.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(0.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.spaceBetween - RTL")]
    public void RowWithMainAxisAlignmentSpaceBetweenRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's right edges should be at 0, 350, 700 from the right
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceBetween,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(700.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(350.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(0.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.spaceAround - RTL")]
    public void RowWithMainAxisAlignmentSpaceAroundRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");
        var child3Key = new ValueKey<string>("child3");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 100x100 children's right edges should be at 50, 250, 450, 650 from the right
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceAround,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(key: child0Key, width: 100.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 100.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 100.0, height: 100.0, child: Log(3)),
                new SizedBox(key: child3Key, width: 100.0, height: 100.0, child: Log(4)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(650.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(450.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(250.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child3Key));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(50.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3, 4], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row with MainAxisAlignment.spaceEvenly - RTL")]
    public void RowWithMainAxisAlignmentSpaceEvenlyRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var rowKey = new ValueKey<string>("row");
        var child0Key = new ValueKey<string>("child0");
        var child1Key = new ValueKey<string>("child1");
        var child2Key = new ValueKey<string>("child2");

        // Default is MainAxisSize.max so the Row should be as wide as the test: 800.
        // The 200x100 children's right edges should be at 50, 300, 550 from the right
        tester.PumpWidget(new Center(child: new Row(
            key: rowKey,
            mainAxisAlignment: MainAxisAlignment.SpaceEvenly,
            textDirection: TextDirection.Rtl,
            children:
            [
                new SizedBox(key: child0Key, width: 200.0, height: 100.0, child: Log(1)),
                new SizedBox(key: child1Key, width: 200.0, height: 100.0, child: Log(2)),
                new SizedBox(key: child2Key, width: 200.0, height: 100.0, child: Log(3)),
            ])));

        RenderBox renderBox = null!;
        BoxParentData boxParentData = null!;

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(rowKey));
        Assert.Equal(800.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child0Key));
        Assert.Equal(200.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(550.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child1Key));
        Assert.Equal(200.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(300.0, boxParentData.offset.Dx);

        renderBox = tester.RenderObject<RenderBox>(Find.ByKey(child2Key));
        Assert.Equal(200.0, renderBox.Size.Width);
        Assert.Equal(100.0, renderBox.Size.Height);
        boxParentData = (BoxParentData)renderBox.parentData!;
        Assert.Equal(50.0, boxParentData.offset.Dx);

        Assert.Equal((int[])[1, 2, 3], OrderPainter.Log);
    }

    [Fact(DisplayName = "Row MainAxisSize.min layout at zero size - RTL")]
    public void RowMainAxisSizeMinLayoutAtZeroSizeRTL()
    {
        using FrameworkDartTester tester = CreateTester();
        OrderPainter.Log.Clear();
        var childKey = new ValueKey<string>("childKey");

        tester.PumpWidget(new Center(child: SizedBox.Shrink(child: new Row(
            textDirection: TextDirection.Rtl,
            mainAxisSize: MainAxisSize.Min,
            mainAxisAlignment: MainAxisAlignment.Center,
            children: [new SizedBox(key: childKey, width: 100.0, height: 100.0)]))));

        RenderBox renderBox = tester.RenderObject<RenderBox>(Find.ByKey(childKey));
        Assert.Equal(100.0, renderBox.Size.Width);
        Assert.Equal(0.0, renderBox.Size.Height);
    }

    [Fact(DisplayName = "Default Row.spacing value")]
    public void DefaultRowSpacingValue()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(textDirection: TextDirection.Ltr, child: new Row()));

        Assert.Equal(0.0, tester.Widget<Row>(Find.ByType<Row>()).Spacing);
    }

    [Fact(DisplayName = "Can update Row.spacing value")]
    public void CanUpdateRowSpacingValue()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildRow(double spacing)
        {
            return new Center(child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Row(
                    spacing: spacing,
                    mainAxisSize: MainAxisSize.Min,
                    children:
                    [
                        new Container(height: 100.0, width: 100.0, color: new Color(0xFFFF0000)),
                        new Container(height: 100.0, width: 100.0, color: new Color(0xFF0000FF)),
                        new Container(height: 100.0, width: 100.0, color: new Color(0xff00FF00)),
                    ])));
        }

        tester.PumpWidget(BuildRow(spacing: 8.0));

        Assert.Equal(8.0, tester.Widget<Row>(Find.ByType<Row>()).Spacing);
        Assert.Equal(316.0, tester.GetSize(Find.ByType<Row>()).Width);
        Assert.Equal(100.0, tester.GetSize(Find.ByType<Row>()).Height);

        tester.PumpWidget(BuildRow(spacing: 18.0));

        Assert.Equal(18.0, tester.Widget<Row>(Find.ByType<Row>()).Spacing);
        Assert.Equal(336.0, tester.GetSize(Find.ByType<Row>()).Width);
        Assert.Equal(100.0, tester.GetSize(Find.ByType<Row>()).Height);
    }

    private sealed class OrderPainter : CustomPainter
    {
        public int Index { get; }

        public static List<int> Log { get; set; } = [];

        public OrderPainter(int index)
        {
            Index = index;
        }

        public override void Paint(Canvas canvas, Size size)
        {
            Log.Add(Index);
        }

        public override bool ShouldRepaint(CustomPainter old) => false;
    }

    private static Widget Log(int index) => new CustomPaint(painter: new OrderPainter(index));
}
