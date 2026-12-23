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

// Dart parity source: flutter/packages/flutter/test/rendering/error_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ErrorUpstreamDartParityTests : UpstreamDartTestBase
{
    private const string ErrorMessage = "Some error message";

    [DebugOnlyFact(DisplayName = "test draw error paragraph")]
    public void TestDrawErrorParagraph()
    {
        double minimumWidth = RenderErrorBox.MinimumWidth;
        Color backgroundColor = RenderErrorBox.BackgroundColor;
        AddTearDown(() =>
        {
            RenderErrorBox.MinimumWidth = minimumWidth;
            RenderErrorBox.BackgroundColor = backgroundColor;
        });
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new ErrorWidget(new Exception(ErrorMessage)));
        PaintAssert.Paints(
            Find.ByType<ErrorWidget>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 800.0, 600.0))
                .Paragraph(offset: new Offset(64.0, 96.0)));

        Widget error = new Builder(builder: context => throw new Exception("pillow"));

        tester.PumpWidget(new Center(child: new SizedBox(width: 100.0, child: error)));
        Assert.Equal("pillow", Assert.IsType<Exception>(tester.TakeException()).Message);
        PaintAssert.Paints(
            Find.ByType<ErrorWidget>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 100.0, 600.0))
                .Paragraph(offset: new Offset(0.0, 96.0)));

        tester.PumpWidget(new Center(child: new SizedBox(height: 100.0, child: error)));
        Assert.Null(tester.TakeException());

        tester.PumpWidget(new Center(child: new SizedBox(key: new UniqueKey(), height: 100.0, child: error)));
        Assert.Equal("pillow", Assert.IsType<Exception>(tester.TakeException()).Message);
        PaintAssert.Paints(
            Find.ByType<ErrorWidget>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 800.0, 100.0))
                .Paragraph(offset: new Offset(64.0, 0.0)));

        RenderErrorBox.MinimumWidth = 800.0;
        tester.PumpWidget(new Center(child: error));
        Assert.Equal("pillow", Assert.IsType<Exception>(tester.TakeException()).Message);
        PaintAssert.Paints(
            Find.ByType<ErrorWidget>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(0.0, 0.0, 800.0, 600.0))
                .Paragraph(offset: new Offset(0.0, 96.0)));

        tester.PumpWidget(new Center(child: error));
        Assert.Null(tester.TakeException());
        PaintAssert.Paints(
            Find.ByType<ErrorWidget>(),
            PaintPattern.Paints.Rect(color: new Color(0xF0900000)).Paragraph());

        RenderErrorBox.BackgroundColor = new Color(0xFF112233);
        tester.PumpWidget(new Center(child: error));
        Assert.Null(tester.TakeException());
        PaintAssert.Paints(
            Find.ByType<ErrorWidget>(),
            PaintPattern.Paints.Rect(color: new Color(0xFF112233)).Paragraph());
    }
}
