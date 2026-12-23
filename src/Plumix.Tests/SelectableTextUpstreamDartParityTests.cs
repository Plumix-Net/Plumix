using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/selectable_text_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class SelectableTextUpstreamDartParityTests : UpstreamDartTestBase
{
    private static RenderEditable FindRenderEditable(FrameworkDartTester tester)
    {
        RenderObject root = tester.RenderObject<RenderObject>(Find.ByType<EditableText>());
        Assert.NotNull(root);

        RenderEditable renderEditable = null!;
        void RecursiveFinder(RenderObject child)
        {
            if (child is RenderEditable editable)
            {
                renderEditable = editable;
                return;
            }
            child.VisitChildren(RecursiveFinder);
        }

        root.VisitChildren(RecursiveFinder);
        Assert.NotNull(renderEditable);
        return renderEditable;
    }

    [Fact(DisplayName =
        "SelectableText respects MediaQueryData.lineHeightScaleFactorOverride, "
        + "MediaQueryData.letterSpacingOverride, and MediaQueryData.wordSpacingOverride")]
    public void SelectableTextRespectsMediaQueryDataLineHeightScaleFactorOverrideMediaQueryDataLetterSpaci()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new Directionality(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(
                    LineHeightScaleFactorOverride: 2.0,
                    LetterSpacingOverride: 2.0,
                    WordSpacingOverride: 2.0),
                child: new SelectableText("hello world", strutStyle: new StrutStyle(Height: 0.9)))));

        RenderEditable renderEditable = FindRenderEditable(tester);
        TextStyle? resultTextStyle = renderEditable.Text?.Style;
        Assert.Equal(2.0, resultTextStyle?.Height);
        Assert.Equal(2.0, resultTextStyle?.LetterSpacing);
        Assert.Equal(2.0, resultTextStyle?.WordSpacing);
        Assert.Equal(2.0, renderEditable.StrutStyle?.Height);
    }
}
