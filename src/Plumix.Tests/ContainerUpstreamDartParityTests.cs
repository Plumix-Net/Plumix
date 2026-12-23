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

// Dart parity source: flutter/packages/flutter/test/widgets/container_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ContainerUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly Color KGreen = new Color(0xFF00FF00);

    private static readonly Color KSemiTransparentBlue = new Color(0x7F0000FF);

    private static readonly Color KYellow = new Color(0xFFFFFF00);

    private Color _kBlack = new Color(0xFF000000);

    private Color _kCustomYellowHalfOpacity = new Color(0x80FFEB3B);

    private Color _kCustomRed = new Color(0xFFF44336);

    private Color _kCustomBlue = new Color(0xFF2196F3);

    private readonly Container _container = new Container(
        alignment: Alignment.BottomRight,
        padding: EdgeInsets.All(7.0),
        color: KGreen,
        foregroundDecoration: new BoxDecoration(Color: KSemiTransparentBlue),
        width: 53.0,
        height: 76.0,
        constraints: new BoxConstraints(MinWidth: 50.0, MaxWidth: 55.0, MinHeight: 78.0, MaxHeight: 82.0),
        margin: EdgeInsets.All(5.0),
        child: new SizedBox(
            width: 25.0,
            height: 33.0,
            child: new DecoratedBox(decoration: new BoxDecoration(Color: KYellow))));

    [Fact(DisplayName = "Container control tests: paints as expected")]
    public void PaintsAsExpected()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());
        Assert.NotNull(box);

        PaintAssert.Paints(
            box,
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTWH(5.0, 5.0, 53.0, 78.0), color: KGreen)
                .Rect(rect: Rect.FromLTWH(26.0, 43.0, 25.0, 33.0), color: KYellow)
                .Rect(rect: Rect.FromLTWH(5.0, 5.0, 53.0, 78.0), color: KSemiTransparentBlue));
    }

    [Fact(DisplayName = "Container control tests: diagnostics has reasonable default diagnostics")]
    public void HasReasonableDefaultDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());

        DartMatchers.HasOneLineDescription(_container.ToString());
    }

    [DebugOnlyFact(DisplayName = "Container control tests: diagnostics has expected info diagnostics")]
    public void HasExpectedInfoDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());

        DartMatchers.DumpEquals(
            "RenderPadding#00000 relayoutBoundary=up1\n"
                + " │ parentData: offset=Offset(0.0, 0.0) (can use size)\n"
                + " │ constraints: BoxConstraints(0.0<=w<=800.0, 0.0<=h<=600.0)\n"
                + " │ size: Size(63.0, 88.0)\n"
                + " │ padding: EdgeInsets.all(5.0)\n"
                + " │\n"
                + " └─child: RenderConstrainedBox#00000 relayoutBoundary=up2\n"
                + "   │ parentData: offset=Offset(5.0, 5.0) (can use size)\n"
                + "   │ constraints: BoxConstraints(0.0<=w<=790.0, 0.0<=h<=590.0)\n"
                + "   │ size: Size(53.0, 78.0)\n"
                + "   │ additionalConstraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "   │\n"
                + "   └─child: RenderDecoratedBox#00000\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "     │ size: Size(53.0, 78.0)\n"
                + "     │ decoration: BoxDecoration:\n"
                + $"     │   color: {KSemiTransparentBlue}\n"
                + "     │ configuration: ImageConfiguration(bundle: PlatformAssetBundle#00000(), devicePixelRatio: "
                + "3.0, platform: android)\n"
                + "     │\n"
                + "     └─child: RenderColoredBox#00000\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "       │ size: Size(53.0, 78.0)\n"
                + "       │ behavior: opaque\n"
                + "       │\n"
                + "       └─child: RenderPadding#00000\n"
                + "         │ parentData: <none> (can use size)\n"
                + "         │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "         │ size: Size(53.0, 78.0)\n"
                + "         │ padding: EdgeInsets.all(7.0)\n"
                + "         │\n"
                + "         └─child: RenderPositionedBox#00000\n"
                + "           │ parentData: offset=Offset(7.0, 7.0) (can use size)\n"
                + "           │ constraints: BoxConstraints(w=39.0, h=64.0)\n"
                + "           │ size: Size(39.0, 64.0)\n"
                + "           │ alignment: Alignment.bottomRight\n"
                + "           │ widthFactor: expand\n"
                + "           │ heightFactor: expand\n"
                + "           │\n"
                + "           └─child: RenderConstrainedBox#00000 relayoutBoundary=up1\n"
                + "             │ parentData: offset=Offset(14.0, 31.0) (can use size)\n"
                + "             │ constraints: BoxConstraints(0.0<=w<=39.0, 0.0<=h<=64.0)\n"
                + "             │ size: Size(25.0, 33.0)\n"
                + "             │ additionalConstraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "             │\n"
                + "             └─child: RenderDecoratedBox#00000\n"
                + "                 parentData: <none> (can use size)\n"
                + "                 constraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "                 size: Size(25.0, 33.0)\n"
                + "                 decoration: BoxDecoration:\n"
                + $"                   color: {KYellow}\n"
                + "                 configuration: ImageConfiguration(bundle: PlatformAssetBundle#00000(), "
                + "devicePixelRatio: 3.0, platform: android)\n",
            box.ToStringDeep(minLevel: DiagnosticLevel.Info, wrapWidth: 640));
    }

    [DebugOnlyFact(DisplayName = "Container control tests: diagnostics has expected debug diagnostics")]
    public void HasExpectedDebugDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());

        DartMatchers.DumpEquals(
            "RenderPadding#00000 relayoutBoundary=up1\n"
                + " │ creator: Padding ← Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← "
                + "_PipelineOwnerScope ← _ViewScope ← ⋯\n"
                + " │ parentData: offset=Offset(0.0, 0.0) (can use size)\n"
                + " │ constraints: BoxConstraints(0.0<=w<=800.0, 0.0<=h<=600.0)\n"
                + " │ size: Size(63.0, 88.0)\n"
                + " │ padding: EdgeInsets.all(5.0)\n"
                + " │\n"
                + " └─child: RenderConstrainedBox#00000 relayoutBoundary=up2\n"
                + "   │ creator: ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← FocusTraversalGroup ← MediaQuery ← "
                + "_MediaQueryFromView ← _PipelineOwnerScope ← ⋯\n"
                + "   │ parentData: offset=Offset(5.0, 5.0) (can use size)\n"
                + "   │ constraints: BoxConstraints(0.0<=w<=790.0, 0.0<=h<=590.0)\n"
                + "   │ size: Size(53.0, 78.0)\n"
                + "   │ additionalConstraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "   │\n"
                + "   └─child: RenderDecoratedBox#00000\n"
                + "     │ creator: DecoratedBox ← ConstrainedBox ← Padding ← "
                + "Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← ⋯\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "     │ size: Size(53.0, 78.0)\n"
                + "     │ decoration: BoxDecoration:\n"
                + $"     │   color: {KSemiTransparentBlue}\n"
                + "     │ configuration: ImageConfiguration(bundle: "
                + "PlatformAssetBundle#00000(), devicePixelRatio: 3.0, platform: "
                + "android)\n"
                + "     │\n"
                + "     └─child: _RenderColoredBox#00000\n"
                + "       │ creator: ColoredBox ← DecoratedBox ← ConstrainedBox ← "
                + "Padding ← Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← ⋯\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "       │ size: Size(53.0, 78.0)\n"
                + "       │ behavior: opaque\n"
                + "       │\n"
                + "       └─child: RenderPadding#00000\n"
                + "         │ creator: Padding ← ColoredBox ← DecoratedBox ← "
                + "ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← FocusTraversalGroup ← ⋯\n"
                + "         │ parentData: <none> (can use size)\n"
                + "         │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "         │ size: Size(53.0, 78.0)\n"
                + "         │ padding: EdgeInsets.all(7.0)\n"
                + "         │\n"
                + "         └─child: RenderPositionedBox#00000\n"
                + "           │ creator: Align ← Padding ← ColoredBox ← "
                + "DecoratedBox ← ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← ⋯\n"
                + "           │ parentData: offset=Offset(7.0, 7.0) (can use size)\n"
                + "           │ constraints: BoxConstraints(w=39.0, h=64.0)\n"
                + "           │ size: Size(39.0, 64.0)\n"
                + "           │ alignment: Alignment.bottomRight\n"
                + "           │ widthFactor: expand\n"
                + "           │ heightFactor: expand\n"
                + "           │\n"
                + "           └─child: RenderConstrainedBox#00000 relayoutBoundary=up1\n"
                + "             │ creator: SizedBox ← Align ← Padding ← ColoredBox ← "
                + "DecoratedBox ← ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← ⋯\n"
                + "             │ parentData: offset=Offset(14.0, 31.0) (can use size)\n"
                + "             │ constraints: BoxConstraints(0.0<=w<=39.0, 0.0<=h<=64.0)\n"
                + "             │ size: Size(25.0, 33.0)\n"
                + "             │ additionalConstraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "             │\n"
                + "             └─child: RenderDecoratedBox#00000\n"
                + "                 creator: DecoratedBox ← SizedBox ← Align ← "
                + "Padding ← ColoredBox ← DecoratedBox ← ConstrainedBox ← Padding ← "
                + "Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← ⋯\n"
                + "                 parentData: <none> (can use size)\n"
                + "                 constraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "                 size: Size(25.0, 33.0)\n"
                + "                 decoration: BoxDecoration:\n"
                + $"                   color: {KYellow}\n"
                + "                 configuration: ImageConfiguration(bundle: "
                + "PlatformAssetBundle#00000(), devicePixelRatio: 3.0, platform: "
                + "android)\n",
            box.ToStringDeep(minLevel: DiagnosticLevel.Debug, wrapWidth: 600));
    }

    [DebugOnlyFact(DisplayName = "Container control tests: diagnostics has expected fine diagnostics")]
    public void HasExpectedFineDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());

        DartMatchers.DumpEquals(
            "RenderPadding#00000 relayoutBoundary=up1\n"
                + " │ creator: Padding ← Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← "
                + "_PipelineOwnerScope ← _ViewScope ← ⋯\n"
                + " │ parentData: offset=Offset(0.0, 0.0) (can use size)\n"
                + " │ constraints: BoxConstraints(0.0<=w<=800.0, 0.0<=h<=600.0)\n"
                + " │ layer: null\n"
                + " │ semantics node: null\n"
                + " │ size: Size(63.0, 88.0)\n"
                + " │ padding: EdgeInsets.all(5.0)\n"
                + " │ textDirection: null\n"
                + " │\n"
                + " └─child: RenderConstrainedBox#00000 relayoutBoundary=up2\n"
                + "   │ creator: ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← FocusTraversalGroup ← MediaQuery ← "
                + "_MediaQueryFromView ← _PipelineOwnerScope ← ⋯\n"
                + "   │ parentData: offset=Offset(5.0, 5.0) (can use size)\n"
                + "   │ constraints: BoxConstraints(0.0<=w<=790.0, 0.0<=h<=590.0)\n"
                + "   │ layer: null\n"
                + "   │ semantics node: null\n"
                + "   │ size: Size(53.0, 78.0)\n"
                + "   │ additionalConstraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "   │\n"
                + "   └─child: RenderDecoratedBox#00000\n"
                + "     │ creator: DecoratedBox ← ConstrainedBox ← Padding ← "
                + "Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← ⋯\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "     │ layer: null\n"
                + "     │ semantics node: null\n"
                + "     │ size: Size(53.0, 78.0)\n"
                + "     │ decoration: BoxDecoration:\n"
                + $"     │   color: {KSemiTransparentBlue}\n"
                + "     │   image: null\n"
                + "     │   border: null\n"
                + "     │   borderRadius: null\n"
                + "     │   boxShadow: null\n"
                + "     │   gradient: null\n"
                + "     │   shape: rectangle\n"
                + "     │ configuration: ImageConfiguration(bundle: "
                + "PlatformAssetBundle#00000(), devicePixelRatio: 3.0, platform: android)\n"
                + "     │\n"
                + "     └─child: _RenderColoredBox#00000\n"
                + "       │ creator: ColoredBox ← DecoratedBox ← ConstrainedBox ← "
                + "Padding ← Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← ⋯\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "       │ layer: null\n"
                + "       │ semantics node: null\n"
                + "       │ size: Size(53.0, 78.0)\n"
                + "       │ behavior: opaque\n"
                + "       │\n"
                + "       └─child: RenderPadding#00000\n"
                + "         │ creator: Padding ← ColoredBox ← DecoratedBox ← "
                + "ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← FocusTraversalGroup ← ⋯\n"
                + "         │ parentData: <none> (can use size)\n"
                + "         │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "         │ layer: null\n"
                + "         │ semantics node: null\n"
                + "         │ size: Size(53.0, 78.0)\n"
                + "         │ padding: EdgeInsets.all(7.0)\n"
                + "         │ textDirection: null\n"
                + "         │\n"
                + "         └─child: RenderPositionedBox#00000\n"
                + "           │ creator: Align ← Padding ← ColoredBox ← "
                + "DecoratedBox ← ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← ⋯\n"
                + "           │ parentData: offset=Offset(7.0, 7.0) (can use size)\n"
                + "           │ constraints: BoxConstraints(w=39.0, h=64.0)\n"
                + "           │ layer: null\n"
                + "           │ semantics node: null\n"
                + "           │ size: Size(39.0, 64.0)\n"
                + "           │ alignment: Alignment.bottomRight\n"
                + "           │ textDirection: null\n"
                + "           │ widthFactor: expand\n"
                + "           │ heightFactor: expand\n"
                + "           │\n"
                + "           └─child: RenderConstrainedBox#00000 relayoutBoundary=up1\n"
                + "             │ creator: SizedBox ← Align ← Padding ← ColoredBox ← "
                + "DecoratedBox ← ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← ⋯\n"
                + "             │ parentData: offset=Offset(14.0, 31.0) (can use size)\n"
                + "             │ constraints: BoxConstraints(0.0<=w<=39.0, 0.0<=h<=64.0)\n"
                + "             │ layer: null\n"
                + "             │ semantics node: null\n"
                + "             │ size: Size(25.0, 33.0)\n"
                + "             │ additionalConstraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "             │\n"
                + "             └─child: RenderDecoratedBox#00000\n"
                + "                 creator: DecoratedBox ← SizedBox ← Align ← "
                + "Padding ← ColoredBox ← DecoratedBox ← ConstrainedBox ← Padding ← "
                + "Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← ⋯\n"
                + "                 parentData: <none> (can use size)\n"
                + "                 constraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "                 layer: null\n"
                + "                 semantics node: null\n"
                + "                 size: Size(25.0, 33.0)\n"
                + "                 decoration: BoxDecoration:\n"
                + $"                   color: {KYellow}\n"
                + "                   image: null\n"
                + "                   border: null\n"
                + "                   borderRadius: null\n"
                + "                   boxShadow: null\n"
                + "                   gradient: null\n"
                + "                   shape: rectangle\n"
                + "                 configuration: ImageConfiguration(bundle: "
                + "PlatformAssetBundle#00000(), devicePixelRatio: 3.0, platform: android)\n",
            box.ToStringDeep(minLevel: DiagnosticLevel.Fine, wrapWidth: 600));
    }

    [DebugOnlyFact(DisplayName = "Container control tests: diagnostics has expected hidden diagnostics")]
    public void HasExpectedHiddenDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<Container>());

        DartMatchers.DumpEquals(
            "RenderPadding#00000 relayoutBoundary=up1\n"
                + " │ needsCompositing: false\n"
                + " │ creator: Padding ← Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← "
                + "_PipelineOwnerScope ← _ViewScope ← ⋯\n"
                + " │ parentData: offset=Offset(0.0, 0.0) (can use size)\n"
                + " │ constraints: BoxConstraints(0.0<=w<=800.0, 0.0<=h<=600.0)\n"
                + " │ layer: null\n"
                + " │ semantics node: null\n"
                + " │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + " │ isSemanticBoundary: false\n"
                + " │ size: Size(63.0, 88.0)\n"
                + " │ padding: EdgeInsets.all(5.0)\n"
                + " │ textDirection: null\n"
                + " │\n"
                + " └─child: RenderConstrainedBox#00000 relayoutBoundary=up2\n"
                + "   │ needsCompositing: false\n"
                + "   │ creator: ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← FocusTraversalGroup ← MediaQuery ← "
                + "_MediaQueryFromView ← _PipelineOwnerScope ← ⋯\n"
                + "   │ parentData: offset=Offset(5.0, 5.0) (can use size)\n"
                + "   │ constraints: BoxConstraints(0.0<=w<=790.0, 0.0<=h<=590.0)\n"
                + "   │ layer: null\n"
                + "   │ semantics node: null\n"
                + "   │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "   │ isSemanticBoundary: false\n"
                + "   │ size: Size(53.0, 78.0)\n"
                + "   │ additionalConstraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "   │\n"
                + "   └─child: RenderDecoratedBox#00000\n"
                + "     │ needsCompositing: false\n"
                + "     │ creator: DecoratedBox ← ConstrainedBox ← Padding ← "
                + "Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← _MediaQueryFromView ← ⋯\n"
                + "     │ parentData: <none> (can use size)\n"
                + "     │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "     │ layer: null\n"
                + "     │ semantics node: null\n"
                + "     │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "     │ isSemanticBoundary: false\n"
                + "     │ size: Size(53.0, 78.0)\n"
                + "     │ decoration: BoxDecoration:\n"
                + $"     │   color: {KSemiTransparentBlue}\n"
                + "     │   image: null\n"
                + "     │   border: null\n"
                + "     │   borderRadius: null\n"
                + "     │   boxShadow: null\n"
                + "     │   gradient: null\n"
                + "     │   shape: rectangle\n"
                + "     │ configuration: ImageConfiguration(bundle: "
                + "PlatformAssetBundle#00000(), devicePixelRatio: 3.0, platform: "
                + "android)\n"
                + "     │\n"
                + "     └─child: _RenderColoredBox#00000\n"
                + "       │ needsCompositing: false\n"
                + "       │ creator: ColoredBox ← DecoratedBox ← ConstrainedBox ← "
                + "Padding ← Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← _FocusInheritedScope ← Focus ← "
                + "FocusTraversalGroup ← MediaQuery ← ⋯\n"
                + "       │ parentData: <none> (can use size)\n"
                + "       │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "       │ layer: null\n"
                + "       │ semantics node: null\n"
                + "       │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "       │ isSemanticBoundary: false\n"
                + "       │ size: Size(53.0, 78.0)\n"
                + "       │ behavior: opaque\n"
                + "       │\n"
                + "       └─child: RenderPadding#00000\n"
                + "         │ needsCompositing: false\n"
                + "         │ creator: Padding ← ColoredBox ← DecoratedBox ← "
                + "ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← FocusTraversalGroup ← ⋯\n"
                + "         │ parentData: <none> (can use size)\n"
                + "         │ constraints: BoxConstraints(w=53.0, h=78.0)\n"
                + "         │ layer: null\n"
                + "         │ semantics node: null\n"
                + "         │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "         │ isSemanticBoundary: false\n"
                + "         │ size: Size(53.0, 78.0)\n"
                + "         │ padding: EdgeInsets.all(7.0)\n"
                + "         │ textDirection: null\n"
                + "         │\n"
                + "         └─child: RenderPositionedBox#00000\n"
                + "           │ needsCompositing: false\n"
                + "           │ creator: Align ← Padding ← ColoredBox ← DecoratedBox "
                + "← ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← Focus ← ⋯\n"
                + "           │ parentData: offset=Offset(7.0, 7.0) (can use size)\n"
                + "           │ constraints: BoxConstraints(w=39.0, h=64.0)\n"
                + "           │ layer: null\n"
                + "           │ semantics node: null\n"
                + "           │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "           │ isSemanticBoundary: false\n"
                + "           │ size: Size(39.0, 64.0)\n"
                + "           │ alignment: Alignment.bottomRight\n"
                + "           │ textDirection: null\n"
                + "           │ widthFactor: expand\n"
                + "           │ heightFactor: expand\n"
                + "           │\n"
                + "           └─child: RenderConstrainedBox#00000 relayoutBoundary=up1\n"
                + "             │ needsCompositing: false\n"
                + "             │ creator: SizedBox ← Align ← Padding ← ColoredBox ← "
                + "DecoratedBox ← ConstrainedBox ← Padding ← Container ← Align ← "
                + "_FocusInheritedScope ← _FocusScopeWithExternalFocusNode ← "
                + "_FocusInheritedScope ← ⋯\n"
                + "             │ parentData: offset=Offset(14.0, 31.0) (can use size)\n"
                + "             │ constraints: BoxConstraints(0.0<=w<=39.0, 0.0<=h<=64.0)\n"
                + "             │ layer: null\n"
                + "             │ semantics node: null\n"
                + "             │ isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "             │ isSemanticBoundary: false\n"
                + "             │ size: Size(25.0, 33.0)\n"
                + "             │ additionalConstraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "             │\n"
                + "             └─child: RenderDecoratedBox#00000\n"
                + "                 needsCompositing: false\n"
                + "                 creator: DecoratedBox ← SizedBox ← Align ← "
                + "Padding ← ColoredBox ← DecoratedBox ← ConstrainedBox ← Padding ← "
                + "Container ← Align ← _FocusInheritedScope ← "
                + "_FocusScopeWithExternalFocusNode ← ⋯\n"
                + "                 parentData: <none> (can use size)\n"
                + "                 constraints: BoxConstraints(w=25.0, h=33.0)\n"
                + "                 layer: null\n"
                + "                 semantics node: null\n"
                + "                 isBlockingSemanticsOfPreviouslyPaintedNodes: false\n"
                + "                 isSemanticBoundary: false\n"
                + "                 size: Size(25.0, 33.0)\n"
                + "                 decoration: BoxDecoration:\n"
                + $"                   color: {KYellow}\n"
                + "                   image: null\n"
                + "                   border: null\n"
                + "                   borderRadius: null\n"
                + "                   boxShadow: null\n"
                + "                   gradient: null\n"
                + "                   shape: rectangle\n"
                + "                 configuration: ImageConfiguration(bundle: "
                + "PlatformAssetBundle#00000(), devicePixelRatio: 3.0, platform: android)\n",
            box.ToStringDeep(minLevel: DiagnosticLevel.Hidden, wrapWidth: 600));
    }

    [DebugOnlyFact(DisplayName = "Container control tests: diagnostics painting error has expected diagnostics")]
    public void PaintingErrorHasExpectedDiagnostics()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Align(alignment: Alignment.TopLeft, child: _container));

        RenderBox decoratedBox = tester.RenderObject<RenderBox>(Find.ByType<DecoratedBox>().Last);
        PaintingContext context = new MockPaintingContext();
        FlutterError error = null!;
        try
        {
            decoratedBox.Paint(context, Offset.Zero);
        }
        catch (FlutterError e)
        {
            error = e;
        }
        Assert.NotNull(error);
        Assert.Equal(
            "FlutterError\n"
                + "   BoxDecoration painter had mismatching save and restore calls.\n"
                + "   Before painting the decoration, the canvas save count was 0. "
                + "After painting it, the canvas save count was 2. Every call to "
                + "save() or saveLayer() must be matched by a call to restore().\n"
                + "   The decoration was:\n"
                + $"     BoxDecoration(color: {KYellow})\n"
                + "   The painter was:\n"
                + "     BoxPainter for BoxDecoration(color: "
                + $"{KYellow})\n",
            error.ToStringDeep(wrapWidth: 600));
    }

    [Fact(DisplayName = "Can be placed in an infinite box")]
    public void CanBePlacedInAnInfiniteBox()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new ListView(children: [new Container()])));
    }

    [Fact(DisplayName = "giving clipBehaviour Clip.None, will not add a ClipPath to the tree")]
    public void GivingClipBehaviourClipNoneWillNotAddAClipPathToTheTree()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Container(
            decoration: new BoxDecoration(BorderRadius: BorderRadius.All(Radius.Circular(1.0))),
            child: new SizedBox()));

        Finds.Nothing(Find.ByType<ClipPath>());
    }

    [Fact(DisplayName = "giving clipBehaviour not a Clip.None, will add a ClipPath to the tree")]
    public void GivingClipBehaviourNotAClipNoneWillAddAClipPathToTheTree()
    {
        using FrameworkDartTester tester = CreateTester();
        var container = new Container(
            clipBehavior: Clip.HardEdge,
            decoration: new BoxDecoration(BorderRadius: BorderRadius.All(Radius.Circular(1.0))),
            child: new SizedBox());

        tester.PumpWidget(container);

        Finds.OneWidget(Find.ByType<ClipPath>());
    }

    [Fact(DisplayName = "Container is hittable only when having decorations")]
    public void ContainerIsHittableOnlyWhenHavingDecorations()
    {
        using FrameworkDartTester tester = CreateTester();
        bool tapped = false;
        tester.PumpWidget(new GestureDetector(
            onTap: () => tapped = true,
            child: new Container(decoration: new BoxDecoration(Color: _kBlack))));

        tester.Tap(Find.ByType<Container>());
        Assert.True(tapped);
        tapped = false;

        tester.PumpWidget(new GestureDetector(
            onTap: () => tapped = true,
            child: new Container(foregroundDecoration: new BoxDecoration(Color: _kBlack))));

        tester.Tap(Find.ByType<Container>());
        Assert.True(tapped);
        tapped = false;

        tester.PumpWidget(new GestureDetector(onTap: () => tapped = true, child: new Container(color: _kBlack)));

        tester.Tap(Find.ByType<Container>());
        Assert.True(tapped);
        tapped = false;

        // Everything but color or decorations
        tester.PumpWidget(new GestureDetector(
            onTap: () => tapped = true,
            child: new Center(child: new Container(
                alignment: Alignment.BottomRight,
                padding: EdgeInsets.All(2.0),
                width: 50.0,
                height: 50.0,
                margin: EdgeInsets.All(2.0),
                transform: Matrix4.RotationZ(1.0)))));

        tester.Tap(Find.ByType<Container>());
        Assert.False(tapped);
    }

    [Fact(DisplayName = "Container discards alignment when the child parameter is null and constraints is not Tight")]
    public void ContainerDiscardsAlignmentWhenTheChildParameterIsNullAndConstraintsIsNotTight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Container(
            decoration: new BoxDecoration(BorderRadius: BorderRadius.All(Radius.Circular(1.0))),
            alignment: Alignment.CenterLeft));

        Finds.Nothing(Find.ByType<Align>());
    }

    [DebugOnlyFact(DisplayName =
        "Container with BorderRadiusDirectional and no Directionality throws a detailed error")]
    public void ContainerWithBorderRadiusDirectionalAndNoDirectionalityThrowsADetailedError()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Container(decoration: new BoxDecoration(
            Border: Border.All(),
            BorderRadius: BorderRadiusDirectional.All(Radius.Circular(1.0)))));

        FlutterError actual1 = Assert.IsAssignableFrom<FlutterError>(tester.TakeException());
        Assert.Contains("No TextDirection found.", actual1.Message);
        Assert.Contains("without a Directionality ancestor", actual1.Message);
    }

    private sealed class MockPaintingContext() : PaintingContext(new OffsetLayer(), default)
    {
        public override Canvas Canvas { get; } = new MockCanvas();
    }

    private sealed class MockCanvas() : Canvas(new PictureRecorder())
    {
        public int SaveCount { get; set; } = 0;

        public override int GetSaveCount()
        {
            return SaveCount++;
        }

        public override void DrawRect(Rect rect, Paint paint)
        {
        }
    }

    private sealed record TestDecoration : Decoration
    {
        public TestDecoration()
        {
        }

        public override BoxPainter CreateBoxPainter(Action? onChanged = null) => new TestDecorationPainter();

        public override Path GetClipPath(Rect rect, TextDirection textDirection)
        {
            const double borderSideWidth = 2.0;
            var indicator = Rect.FromLTWH(rect.Left, rect.Bottom - borderSideWidth, rect.Width, borderSideWidth);
            return DartMatchers.Also(
                new Path(),
                it =>
                {
                    it.AddRect(indicator);
                });
        }
    }

    private sealed class TestDecorationPainter : BoxPainter
    {
        public override void Paint(Canvas canvas, Offset offset, ImageConfiguration configuration)
        {
            Assert.True(configuration.Size != null);
            Rect rect = offset & configuration.Size!.Value;
            const double borderSideWidth = 2.0;
            var color = new Color(0xFFFFFFFF);
            var paint = new Paint();
            paint.Color = color;
            paint.StrokeCap = StrokeCap.Square;
            paint.StrokeWidth = borderSideWidth;
            paint.Style = PaintingStyle.Stroke;
            Rect indicator =
                Rect.FromLTWH(rect.Left, rect.Bottom - borderSideWidth, rect.Width, borderSideWidth).Deflate(
                borderSideWidth / 2.0);
            canvas.DrawLine(indicator.BottomLeft, indicator.BottomRight, paint);
        }
    }
}
