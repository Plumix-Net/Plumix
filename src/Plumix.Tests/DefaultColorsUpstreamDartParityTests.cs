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

// Dart parity source: flutter/packages/flutter/test/widgets/default_colors_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class DefaultColorsUpstreamDartParityTests : UpstreamDartTestBase
{
    private const double CrispText = 100.0;

    private const string ExpText = "Éxp";

    [Fact(DisplayName = "Default background")]
    public void DefaultBackground()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(
            alignment: Alignment.TopLeft,
            child: new Text(
                ExpText,
                textDirection: TextDirection.Ltr,
                style: new TextStyle(Color: new Color(0xFF345678), FontSize: CrispText))));
        ExpectColors(
            tester,
            Find.ByType<Align>(),
            [new Color(0x00000000), new Color(0xFF345678)],
            new Dictionary<Offset, Color>
            {
                [Offset.Zero] = new Color(0xFF345678),
                [new Offset(10.0, 10.0)] = new Color(0xFF345678),
                [new Offset(50.0, 95.0)] = new Color(0x00000000),
                [new Offset(250.0, 50.0)] = new Color(0x00000000),
                [new Offset(250.0, 95.0)] = new Color(0xFF345678),
                [new Offset(400.0, 400.0)] = new Color(0x00000000),
                [new Offset(799.0, 599.0)] = new Color(0x00000000),
            });
    }

    // "Default text color" is left out: the engine's default is white, Plumix keeps black (DIVERGENCES.md).

    [Fact(DisplayName = "Default text selection color")]
    public void DefaultTextSelectionColor()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new LabeledGlobalKey<State>(null);
        var overlayEntry = new OverlayEntry(builder: context => new SelectableRegion(
            selectionControls: EmptyTextSelectionControls.Instance,
            child: new Align(
                key: key,
                alignment: Alignment.TopLeft,
                child: new Text(
                    "Éxp",
                    textDirection: TextDirection.Ltr,
                    style: new TextStyle(FontSize: CrispText, Color: new Color(0xFF000000))))));
        AddTearDown(() => DartMatchers.Also(
            overlayEntry,
            it =>
            {
                it.Remove();
                it.Dispose();
            }));
        tester.PumpWidget(new ColoredBox(
            color: new Color(0xFFFFFFFF),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: new MediaQueryData(),
                    child: new Overlay(initialEntries: [overlayEntry])))));
        tester.PumpAndSettle();
        ExpectColors(tester, Find.ByType<Align>(), [new Color(0xFFFFFFFF), new Color(0xFF000000)]);
        // fake a "select all" event to select the text
        Actions.Invoke(key.CurrentContext!, new SelectAllTextIntent(SelectionChangedCause.Keyboard));
        tester.Pump();
        ExpectColors(
            tester,
            Find.ByType<Align>(),
            [new Color(0xFFFFFFFF), new Color(0xFF000000), new Color(0xFFBFBFBF)],
            new Dictionary<Offset, Color>
            {
                [Offset.Zero] = new Color(0xFF000000),
                [new Offset(10.0, 10.0)] = new Color(0xFF000000),
                [new Offset(50.0, 95.0)] = new Color(0xFFBFBFBF),
                [new Offset(250.0, 50.0)] = new Color(0xFFBFBFBF),
                [new Offset(250.0, 95.0)] = new Color(0xFF000000),
                [new Offset(400.0, 400.0)] = new Color(0xFFFFFFFF),
                [new Offset(799.0, 599.0)] = new Color(0xFFFFFFFF),
            });
    }

    private static RasterImage CaptureImage(Element element)
    {
        RenderObject renderObject = element.RenderObject!;
        while (!renderObject.IsRepaintBoundary)
        {
            renderObject = renderObject.Parent!;
        }

        return Await(((OffsetLayer)renderObject.DebugLayer!).ToImage(renderObject.PaintBounds));
    }

    private static Color GetPixel(ByteData bytes, int x, int y, int width)
    {
        int offset = (x + y * width) * 4;
        return Color.FromARGB(
            bytes.GetUint8(offset + 3),
            bytes.GetUint8(offset + 0),
            bytes.GetUint8(offset + 1),
            bytes.GetUint8(offset + 2));
    }

    private static void ExpectColors(
        FrameworkDartTester tester,
        Finder finder,
        HashSet<Color> allowedColors,
        Dictionary<Offset, Color>? spotChecks = null)
    {
        RasterImage image = CaptureImage(finder.Evaluate().Single());
        ByteData bytes = Await(image.ToByteData(format: ImageByteFormat.RawStraightRgba))!;
        HashSet<uint> actualColorValues = [];
        for (int offset = 0; offset < bytes.LengthInBytes; offset += 4)
        {
            actualColorValues.Add(
                ((uint)bytes.GetUint8(offset + 3) << 24)
                    + ((uint)bytes.GetUint8(offset + 0) << 16)
                    + ((uint)bytes.GetUint8(offset + 1) << 8)
                    + (bytes.GetUint8(offset + 2)));
        }
        HashSet<Color> actualColors = actualColorValues.Select(value => new Color(value)).ToHashSet();
        Assert.Equal(allowedColors, actualColors);
        foreach ((Offset position, Color expected) in spotChecks ?? [])
        {
            Assert.True((int)Math.Round(position.Dx) >= 0);
            Assert.True((int)Math.Round(position.Dx) < image.Width);
            Assert.True((int)Math.Round(position.Dy) >= 0);
            Assert.True((int)Math.Round(position.Dy) < image.Height);
            Offset precisePosition = position * tester.View.DevicePixelRatio;
            Color actual = GetPixel(
                bytes,
                (int)Math.Round(precisePosition.Dx),
                (int)Math.Round(precisePosition.Dy),
                image.Width);
            Assert.Equal(expected, actual);
        }
    }
}
