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

// Dart parity source: flutter/packages/flutter/test/widgets/hyperlink_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class HyperlinkUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Can tap a hyperlink")]
    public void CanTapAHyperlink()
    {
        using FrameworkDartTester tester = CreateTester();
        bool didTapLeft = false;
        var tapLeft = new TapGestureRecognizer();
        tapLeft.OnTap = () => didTapLeft = true;

        bool didTapRight = false;
        var tapRight = new TapGestureRecognizer();
        tapRight.OnTap = () => didTapRight = true;

        var textKey = new ValueKey<string>("text");

        tester.PumpWidget(new Center(child: new RichText(
            key: textKey,
            textDirection: TextDirection.Ltr,
            text: new TextSpan(
                children:
                [
                    new TextSpan(text: "xxxxxxxx", recognizer: tapLeft),
                    new TextSpan(text: "yyyyyyyy"),
                    new TextSpan(text: "zzzzzzzzz", recognizer: tapRight),
                ]))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByKey(textKey));

        Assert.False(didTapLeft);
        Assert.False(didTapRight);

        tester.TapAt(box.LocalToGlobal(Offset.Zero) + new Offset(2.0, 2.0));

        Assert.True(didTapLeft);
        Assert.False(didTapRight);

        didTapLeft = false;

        tester.TapAt(box.LocalToGlobal(Offset.Zero) + new Offset(30.0, 2.0));

        Assert.True(didTapLeft);
        Assert.False(didTapRight);

        didTapLeft = false;

        tester.TapAt(box.LocalToGlobal(new Offset(box.Size.Width, 0.0)) + new Offset(-2.0, 2.0));

        Assert.False(didTapLeft);
        Assert.True(didTapRight);
    }
}
