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

// Dart parity source: material_ui/test/button_theme_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class ButtonThemeUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "ButtonThemeData equality and hashCode include layoutBehavior")]
    public void ButtonThemeDataEqualityAndHashCodeIncludeLayoutBehavior()
    {
        var padded = new ButtonThemeData();
        var constrained = new ButtonThemeData(LayoutBehavior: ButtonBarLayoutBehavior.Constrained);
        Assert.NotEqual(padded, constrained);
        Assert.NotEqual(padded.GetHashCode(), constrained.GetHashCode());
        Assert.Equal(new ButtonThemeData(LayoutBehavior: ButtonBarLayoutBehavior.Constrained), constrained);
    }

    [DebugOnlyFact(DisplayName = "ButtonThemeData debugFillProperties includes layoutBehavior")]
    public void ButtonThemeDataDebugFillPropertiesIncludesLayoutBehavior()
    {
        var theme = new ButtonThemeData(LayoutBehavior: ButtonBarLayoutBehavior.Constrained);
        var builder = new DiagnosticPropertiesBuilder();
        theme.DebugFillProperties(builder);
        Assert.Contains("layoutBehavior: constrained", DescriptionOf(builder));
    }

    [Fact(DisplayName = "ButtonTheme alignedDropdown")]
    public void ButtonThemeAlignedDropdown()
    {
        using FrameworkDartTester tester = CreateTester();
        Key dropdownKey = new UniqueKey();

        Widget BuildFrame(bool alignedDropdown, TextDirection textDirection)
        {
            return new MaterialApp(
                builder: (_, child) =>
                {
                    return new Directionality(textDirection: textDirection, child: child!);
                },
                home: new ButtonTheme(
                    alignedDropdown: alignedDropdown,
                    child: new Material.Material(child: new Builder(builder: _ =>
                    {
                        return new Container(
                            alignment: Alignment.Center,
                            child: new DropdownButtonHideUnderline(child: new SizedBox(
                                width: 200.0,
                                child: new DropdownButton<string>(
                                    key: dropdownKey,
                                    onChanged: _ => { },
                                    value: "foo",
                                    items: [
                                        new DropdownMenuItem<string>(value: "foo", child: new Text("foo")),
                                        new DropdownMenuItem<string>(value: "bar", child: new Text("bar"))
                                    ]))));
                    }))));
        }

        Finder button = Find.ByKey(dropdownKey);
        Finder menu = Find.ByWidgetPredicate(w => w is DropdownMenuPanel<string>);

        tester.PumpWidget(BuildFrame(alignedDropdown: false, textDirection: TextDirection.Ltr));
        tester.Tap(button);
        tester.PumpAndSettle();

        // 240 = 200.0 (button width) + _kUnalignedMenuMargin (20.0 left and right)
        Assert.Equal(200.0, tester.GetSize(button).Width);
        Assert.Equal(240.0, tester.GetSize(menu).Width);

        // Dismiss the menu.
        tester.TapAt(Offset.Zero);
        tester.PumpAndSettle();
        Finds.Nothing(menu);

        tester.PumpWidget(BuildFrame(alignedDropdown: true, textDirection: TextDirection.Ltr));
        tester.Tap(button);
        tester.PumpAndSettle();

        // Aligneddropdown: true means the button and menu widths match
        Assert.Equal(200.0, tester.GetSize(button).Width);
        Assert.Equal(200.0, tester.GetSize(menu).Width);

        // There are two 'foo' widgets: the selected menu item's label and the drop
        // down button's label. The should both appear at the same location.
        Finder fooText = Find.Text("foo");
        Finds.NWidgets(fooText, 2);
        Assert.Equal(tester.GetRect(fooText.At(1)), tester.GetRect(fooText.At(0)));

        // Dismiss the menu.
        tester.TapAt(Offset.Zero);
        tester.PumpAndSettle();
        Finds.Nothing(menu);

        // Same test as above except RTL
        tester.PumpWidget(BuildFrame(alignedDropdown: true, textDirection: TextDirection.Rtl));
        tester.Tap(button);
        tester.PumpAndSettle();

        Finds.NWidgets(fooText, 2);
        Assert.Equal(tester.GetRect(fooText.At(1)), tester.GetRect(fooText.At(0)));
    }
}
