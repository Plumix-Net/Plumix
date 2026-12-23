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

// Dart parity source: flutter/packages/flutter/test/widgets/text_selection_toolbar_layout_delegate_test.dart (Flutter
// 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextSelectionToolbarLayoutDelegateUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "positions itself at anchorAbove if it fits")]
    public void PositionsItselfAtAnchorAboveIfItFits()
    {
        using FrameworkDartTester tester = CreateTester();
        StateSetter setState = null!;
        const double height = 43.0;
        const double anchorBelowY = 500.0;
        double anchorAboveY = 0.0;

        tester.PumpWidget(new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new StatefulBuilder(builder: (context, setter) =>
                {
                    setState = setter;
                    return new CustomSingleChildLayout(
                        @delegate: new TextSelectionToolbarLayoutDelegate(
                            anchorAbove: new Offset(50.0, anchorAboveY),
                            anchorBelow: new Offset(50.0, anchorBelowY)),
                        child: new Container(width: 200.0, height: height, color: new Color(0xffff0000)));
                }))));

        // When the toolbar doesn't fit above aboveAnchor, it positions itself below
        // belowAnchor.
        double toolbarY = tester.GetTopLeft(Find.ByType<Container>()).Dy;
        Assert.Equal(anchorBelowY, toolbarY);

        // Even when it barely doesn't fit.
        setState(() => anchorAboveY = height - 1.0);
        tester.Pump();
        toolbarY = tester.GetTopLeft(Find.ByType<Container>()).Dy;
        Assert.Equal(anchorBelowY, toolbarY);

        // When it does fit above aboveAnchor, it positions itself there.
        setState(() => anchorAboveY = height);
        tester.Pump();
        toolbarY = tester.GetTopLeft(Find.ByType<Container>()).Dy;
        Assert.Equal(anchorAboveY - height, toolbarY);
    }
}
