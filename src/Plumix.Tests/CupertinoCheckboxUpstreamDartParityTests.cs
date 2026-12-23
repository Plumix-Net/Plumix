using Plumix.Cupertino;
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

// Dart parity source: cupertino_ui/test/checkbox_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoCheckboxUpstreamDartParityTests : UpstreamDartTestBase
{

    private void SetUp1()
    {
        SemanticsNode.DebugResetSemanticsIdCounter();
    }

    [Fact(DisplayName = "Checkbox fill color take precedence over active/inactive colors")]
    public void CheckboxFillColorTakePrecedenceOverActiveInactiveColors()
    {
        SetUp1();
        using FrameworkDartTester tester = CreateTester();
        var activeEnabledFillColor = new Color(0xFF000001);
        var activeDisabledFillColor = new Color(0xFF000002);
        var activeColor = new Color(0xFF000003);
        var inactiveColor = new Color(0xFF000004);

        Color GetFillColor(IReadOnlySet<WidgetState> states)
        {
            if (states.Contains(WidgetState.Disabled))
            {
                return activeDisabledFillColor;
            }
            return activeEnabledFillColor;
        }

        WidgetStateColor fillColor = WidgetStateColor.ResolveWith(GetFillColor);

        Widget BuildApp(bool enabled)
        {
            return new CupertinoApp(home: new CupertinoCheckbox(
                value: true,
                fillColor: fillColor,
                activeColor: activeColor,
                inactiveColor: inactiveColor,
                onChanged: enabled ? _ => { } : null));
        }

        RenderBox GetCheckboxRenderer()
        {
            return tester.RenderObject<RenderBox>(Find.ByType<CupertinoCheckbox>());
        }

        tester.PumpWidget(BuildApp(enabled: true));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeEnabledFillColor));

        tester.PumpWidget(BuildApp(enabled: false));
        tester.PumpAndSettle();
        PaintAssert.Paints(GetCheckboxRenderer(), PaintPattern.Paints.RRect(color: activeDisabledFillColor));
    }
}
