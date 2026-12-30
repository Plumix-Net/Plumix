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

// Dart parity source: material_ui/test/dropdown_form_field_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownFormFieldUpstreamDartParityTests : UpstreamDartTestBase
{
    // Regression test for https://github.com/flutter/flutter/issues/87102
    [Fact(DisplayName = "label position test - show hint")]
    public void LabelPositionTestShowHint()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = null;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                hint: new Text("Hint"),
                onChanged: newValue =>
                {
                    value = newValue;
                },
                items: [
                    new DropdownMenuItem<int?>(value: 1, child: new Text("One")),
                    new DropdownMenuItem<int?>(value: 2, child: new Text("Two")),
                    new DropdownMenuItem<int?>(value: 3, child: new Text("Three"))
                ]))));

        Assert.Null(value);
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));

        // Select a item.
        tester.Tap(Find.Text("Hint"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("One").Last);
        tester.PumpAndSettle();

        Assert.Equal(1, value);
        Offset oneValueLabel = tester.GetTopLeft(Find.Text("labelText"));

        // The position of the label does not change.
        Assert.Equal(oneValueLabel, hintEmptyLabel);
    }

    [Fact(DisplayName = "label position test - show disabledHint: disable")]
    public void LabelPositionTestShowDisabledHintDisable()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = null;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                disabledHint: new Text("disabledHint"),
                items: [
                    new DropdownMenuItem<int?>(value: 1, child: new Text("One")),
                    new DropdownMenuItem<int?>(value: 2, child: new Text("Two")),
                    new DropdownMenuItem<int?>(value: 3, child: new Text("Three"))
                ]))));

        Assert.Null(value); // disabledHint shown.
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));
        Assert.Equal(new Offset(0.0, 8.0), hintEmptyLabel);
    }

    [Fact(DisplayName = "label position test - show disabledHint: enable + null item")]
    public void LabelPositionTestShowDisabledHintEnableNullItem()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = null;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                disabledHint: new Text("disabledHint"),
                onChanged: _ => { },
                items: null))));

        Assert.Null(value); // disabledHint shown.
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));
        Assert.Equal(new Offset(0.0, 8.0), hintEmptyLabel);
    }

    [Fact(DisplayName = "label position test - show disabledHint: enable + empty item")]
    public void LabelPositionTestShowDisabledHintEnableEmptyItem()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = null;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                disabledHint: new Text("disabledHint"),
                onChanged: _ => { },
                items: []))));

        Assert.Null(value); // disabledHint shown.
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));
        Assert.Equal(new Offset(0.0, 8.0), hintEmptyLabel);
    }

    [Fact(DisplayName = "label position test - show hint: enable + empty item")]
    public void LabelPositionTestShowHintEnableEmptyItem()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = null;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                hint: new Text("hint"),
                onChanged: _ => { },
                items: []))));

        Assert.Null(value); // hint shown.
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));
        Assert.Equal(new Offset(0.0, 8.0), hintEmptyLabel);
    }

    [Fact(DisplayName = "label position test - no hint shown: enable + no selected + disabledHint")]
    public void LabelPositionTestNoHintShownEnableNoSelectedDisabledHint()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = null;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                disabledHint: new Text("disabledHint"),
                onChanged: _ => { },
                items: [
                    new DropdownMenuItem<int?>(value: 1, child: new Text("One")),
                    new DropdownMenuItem<int?>(value: 2, child: new Text("Two")),
                    new DropdownMenuItem<int?>(value: 3, child: new Text("Three"))
                ]))));

        Assert.Null(value);
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));
        Assert.Equal(new Offset(0.0, 20.0), hintEmptyLabel);
    }

    [Fact(DisplayName = "label position test - show selected item: disabled + hint + disabledHint")]
    public void LabelPositionTestShowSelectedItemDisabledHintDisabledHint()
    {
        using FrameworkDartTester tester = CreateTester();
        int value = 1;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                hint: new Text("hint"),
                disabledHint: new Text("disabledHint"),
                items: [
                    new DropdownMenuItem<int?>(value: 1, child: new Text("One")),
                    new DropdownMenuItem<int?>(value: 2, child: new Text("Two")),
                    new DropdownMenuItem<int?>(value: 3, child: new Text("Three"))
                ]))));

        Assert.Equal(1, value);
        Offset hintEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));
        Assert.Equal(new Offset(0.0, 8.0), hintEmptyLabel);
    }

    // Regression test for https://github.com/flutter/flutter/issues/82910
    [Fact(DisplayName = "null value test")]
    public void NullValueTest()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = 1;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<int?>(
                decoration: new InputDecoration(labelText: "labelText"),
                initialValue: value,
                onChanged: newValue =>
                {
                    value = newValue;
                },
                items: [
                    new DropdownMenuItem<int?>(child: new Text("None")),
                    new DropdownMenuItem<int?>(value: 1, child: new Text("One")),
                    new DropdownMenuItem<int?>(value: 2, child: new Text("Two")),
                    new DropdownMenuItem<int?>(value: 3, child: new Text("Three"))
                ]))));

        Assert.Equal(1, value);
        Offset nonEmptyLabel = tester.GetTopLeft(Find.Text("labelText"));

        // Switch to `null` value item from value 1.
        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("None").Last);
        tester.Pump();

        Assert.Null(value);
        Offset nullValueLabel = tester.GetTopLeft(Find.Text("labelText"));
        // The position of the label does not change.
        Assert.Equal(nullValueLabel, nonEmptyLabel);
    }

    [Fact(DisplayName = "DropdownButtonFormField with autovalidation test")]
    public void DropdownButtonFormFieldWithAutovalidationTest()
    {
        using FrameworkDartTester tester = CreateTester();
        string? value = "one";
        int validateCalled = 0;

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Material.Material(child: new DropdownButtonFormField<string>(
                initialValue: value,
                hint: new Text("Select Value"),
                decoration: new InputDecoration(prefixIcon: new Icon(Icons.Fastfood)),
                items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                {
                    return new DropdownMenuItem<string>(value: value, child: new Text(value));
                }).ToList(),
                onChanged: newValue =>
                {
                    setState(() =>
                    {
                        value = newValue;
                    });
                },
                validator: currentValue =>
                {
                    validateCalled++;
                    return currentValue is null ? "Must select value" : null;
                },
                autovalidateMode: AutovalidateMode.Always)));
        }));

        Assert.Equal(1, validateCalled);
        Assert.Equal("one", value);
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("three").Last);
        tester.Pump();
        Assert.Equal(2, validateCalled);
        tester.PumpAndSettle();
        Assert.Equal("three", value);
    }

    [Fact(DisplayName = "DropdownButtonFormField arrow icon aligns with the edge of button when expanded")]
    public void DropdownButtonFormFieldArrowIconAlignsWithTheEdgeOfButtonWhenExpanded()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        // There shouldn't be overflow when expanded although list contains longer items.
        List<string> items = [
            "1234567890",
            "abcdefghijklmnopqrstuvwxyz1234567890abcdefghijklmnopqrstuvwxyz1234567890"
        ];

        tester.PumpWidget(BuildFormFrame(
            buttonKey: buttonKey,
            value: "1234567890",
            isExpanded: true,
            onChanged: OnChanged,
            items: items));
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        RenderBox arrowIcon = tester.RenderObject<RenderBox>(Find.ByIcon(Icons.ArrowDropDown));
        Assert.True(arrowIcon.Attached);

        // Arrow icon should be aligned with far right of button when expanded
        Assert.Equal(
            buttonBox.Size.CenterRight(new Offset(-arrowIcon.Size.Width, 0.0)).Dx,
            arrowIcon.LocalToGlobal(Offset.Zero).Dx);
    }

    [Fact(DisplayName = "DropdownButtonFormField with isDense:true aligns selected menu item")]
    public void DropdownButtonFormFieldWithIsDenseTrueAlignsSelectedMenuItem()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        tester.PumpWidget(BuildFormFrame(buttonKey: buttonKey, onChanged: OnChanged));
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        tester.Tap(Find.Text("two"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        // The selected dropdown item is both in menu we just popped up, and in
        // the IndexedStack contained by the dropdown button. Both of them should
        // have the same vertical center as the button.
        List<RenderBox> itemBoxes = tester.RenderObjectList<RenderBox>(
            Find.ByKey(new ValueKey<string>("two"))).ToList();
        Assert.Equal(2, itemBoxes.Count);

        // When isDense is true, the button's height is reduced. The menu items'
        // heights are not.
        List<double> itemBoxesHeight = itemBoxes.Select<RenderBox, double>(box => box.Size.Height).ToList();
        double menuItemHeight = itemBoxesHeight.Aggregate(Math.Max);
        Assert.True(menuItemHeight >= buttonBox.Size.Height);

        foreach (var itemBox in itemBoxes)
        {
            Assert.True(itemBox.Attached);
            Offset buttonBoxCenter = buttonBox.Size.Center(buttonBox.LocalToGlobal(Offset.Zero));
            Offset itemBoxCenter = itemBox.Size.Center(itemBox.LocalToGlobal(Offset.Zero));
            Assert.Equal(itemBoxCenter.Dy, buttonBoxCenter.Dy);
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/159971.
    [Fact(DisplayName = "DropdownButtonFormField does not clip large scale text")]
    public void DropdownButtonFormFieldDoesNotClipLargeScaleText()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        string value = "two";
        double scaleFactor = 3.0;

        List<DropdownMenuItem<string>> dropdownItems = MenuItems.Select<string, DropdownMenuItem<string>>(item =>
        {
            return new DropdownMenuItem<string>(
                key: new ValueKey<string>(item),
                value: item,
                child: new Text(item, key: new ValueKey<string>($"{item}Text")));
        }).ToList();

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Builder(builder: _ =>
            {
                return MediaQuery.WithClampedTextScaling(
                    minScaleFactor: scaleFactor,
                    maxScaleFactor: scaleFactor,
                    child: new Material.Material(child: new Center(child: new DropdownButtonFormField<string>(
                        key: buttonKey,
                        initialValue: value,
                        onChanged: OnChanged,
                        items: dropdownItems))));
            })));

        BuildContext context = tester.Element(Find.ByType<DropdownButton<string>>());
        TextStyle style = Theme.Of(context).TextTheme.TitleMedium!;
        double lineHeight = style.FontSize!.Value * style.Height!.Value; // 16 * 1.5 = 24
        double labelHeight = lineHeight * scaleFactor; // 24 * 3.0 = 72
        double decorationVerticalPadding = 16.0;
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<DropdownButton<string>>());
        Assert.Equal(labelHeight + decorationVerticalPadding, box.Size.Height);
    }

    // Regression test for https://github.com/flutter/flutter/issues/159971.
    [Fact(DisplayName = "DropdownButtonFormField with custom text style does not clip large scale text")]
    public void DropdownButtonFormFieldWithCustomTextStyleDoesNotClipLargeScaleText()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        string value = "two";
        double scaleFactor = 3.0;
        double fontSize = 22;
        double fontHeight = 1.5;

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Builder(builder: _ => MediaQuery.WithClampedTextScaling(
                minScaleFactor: scaleFactor,
                maxScaleFactor: scaleFactor,
                child: new Material.Material(child: new Center(child: new DropdownButtonFormField<string>(
                    key: buttonKey,
                    initialValue: value,
                    onChanged: OnChanged,
                    style: new TextStyle(FontSize: fontSize, Height: fontHeight),
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                    {
                        return new DropdownMenuItem<string>(
                            key: new ValueKey<string>(item),
                            value: item,
                            child: new Text(item, key: new ValueKey<string>($"{item}Text")));
                    }).ToList())))))));

        double lineHeight = fontSize * fontHeight; // 22 * 1.5 = 33
        double labelHeight = lineHeight * scaleFactor; // 33 * 3.0 = 99
        double decorationVerticalPadding = 16.0;
        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<DropdownButton<string>>());
        Assert.Equal(labelHeight + decorationVerticalPadding, box.Size.Height);
    }

    // Regression test for https://github.com/flutter/flutter/issues/136649.
    [Fact(DisplayName =
        "DropdownButtonFormField does not clip text when its line height is taller than estimated")]
    public void DropdownButtonFormFieldDoesNotClipTextWhenItsLineHeightIsTallerThanEstimated()
    {
        using FrameworkDartTester tester = CreateTester();
        const string value = "two";
        const double fontSize = 40.0;

        // The line height of the test font is equal to its font size, so a theme line height
        // smaller than 1.0 simulates a font whose line height is taller than estimated from the
        // theme, such as a custom font in Material 2.
        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Theme(
                data: new ThemeData(textTheme: new TextTheme(titleMedium: new TextStyle(Height: 0.75))),
                child: new Material.Material(child: new Center(child: new DropdownButtonFormField<string>(
                    initialValue: value,
                    onChanged: OnChanged,
                    style: new TextStyle(FontSize: fontSize),
                    items: MenuItems
                        .Select(item => new DropdownMenuItem<string>(value: item, child: new Text(item)))
                        .ToList()))))));

        // The selected item's text is not clipped.
        Assert.Equal(fontSize, tester.GetSize(Find.Text(value)).Height);
        const double decorationVerticalPadding = 16.0;
        Assert.Equal(
            fontSize + decorationVerticalPadding,
            tester.GetSize(Find.ByType<DropdownButton<string>>()).Height);
    }

    // Regression test for https://github.com/flutter/flutter/issues/136649.
    [Fact(DisplayName = "DropdownButtonFormField does not clip text with a nonlinear text scaler")]
    public void DropdownButtonFormFieldDoesNotClipTextWithANonlinearTextScaler()
    {
        using FrameworkDartTester tester = CreateTester();
        const string value = "two";

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new MediaQuery(
                data: new MediaQueryData(TextScaler: new NonlinearTextScaler()),
                child: new Material.Material(child: new Center(child: new DropdownButtonFormField<string>(
                    initialValue: value,
                    onChanged: OnChanged,
                    items: MenuItems
                        .Select(item => new DropdownMenuItem<string>(value: item, child: new Text(item)))
                        .ToList()))))));

        BuildContext context = tester.Element(Find.ByType<DropdownButton<string>>());
        TextStyle style = Theme.Of(context).TextTheme.TitleMedium!;
        // Only the font size is scaled, the line height is the scaled font size
        // multiplied by the style's height: 32 * 1.5 = 48.
        double lineHeight = new NonlinearTextScaler().Scale(style.FontSize!.Value) * style.Height!.Value;
        // The selected item's text is not clipped.
        Assert.Equal(lineHeight, tester.GetSize(Find.Text(value)).Height);
        const double decorationVerticalPadding = 16.0;
        Assert.Equal(
            lineHeight + decorationVerticalPadding,
            tester.GetSize(Find.ByType<DropdownButton<string>>()).Height);
    }

    [Fact(DisplayName = "DropdownButtonFormField.isDense is true by default")]
    public void DropdownButtonFormFieldIsDenseIsTrueByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/46844
        Key buttonKey = new UniqueKey();
        string value = "two";

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new Center(child: new DropdownButtonFormField<string>(
                key: buttonKey,
                initialValue: value,
                onChanged: OnChanged,
                items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                {
                    return new DropdownMenuItem<string>(
                        key: new ValueKey<string>(item),
                        value: item,
                        child: new Text(item, key: new ValueKey<string>($"{item}Text")));
                }).ToList())))));

        RenderBox box = tester.RenderObject<RenderBox>(Find.ByType<DropdownButton<string>>());
        Assert.Equal(48.0, box.Size.Height);
    }

    [Fact(DisplayName = "DropdownButtonFormField - custom text style")]
    public void DropdownButtonFormFieldCustomTextStyle()
    {
        using FrameworkDartTester tester = CreateTester();
        string value = "foo";
        var itemKey = new UniqueKey();

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButtonFormField<string>(
                initialValue: value,
                items: [new DropdownMenuItem<string>(key: itemKey, value: "foo", child: new Text(value))],
                onChanged: _ => { },
                style: new TextStyle(Color: MaterialColors.Amber, FontSize: 20.0)))));

        RichText richText = tester.Widget<RichText>(Find.Descendant(
            of: Find.ByKey(itemKey),
            matching: Find.ByType<RichText>()));

        Assert.Equal(MaterialColors.Amber, richText.Text.Style!.Color);
        Assert.Equal(20.0, richText.Text.Style!.FontSize);
    }

    [Fact(DisplayName =
        "DropdownButtonFormField - disabledHint displays when the items list is empty, when items is null")]
    public void DropdownButtonFormFieldDisabledHintDisplaysWhenTheItemsListIsEmptyWhenItemsIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build(List<string>? items = null)
        {
            return BuildFormFrame(
                items: items,
                buttonKey: buttonKey,
                value: null,
                hint: new Text("enabled"),
                disabledHint: new Text("disabled"));
        }

        // [disabledHint] should display when [items] is null
        tester.PumpWidget(Build());
        Finds.Nothing(Find.Text("enabled"));
        Finds.OneWidget(Find.Text("disabled"));

        // [disabledHint] should display when [items] is an empty list.
        tester.PumpWidget(Build(items: []));
        Finds.Nothing(Find.Text("enabled"));
        Finds.OneWidget(Find.Text("disabled"));
    }

    [Fact(DisplayName =
        "DropdownButtonFormField - hint displays when the items list is empty, items is null, and disabledHint "
        + "is null")]
    public void DropdownButtonFormFieldHintDisplaysWhenTheItemsListIsEmptyItemsIsNullAndDisabledHintIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build(List<string>? items = null)
        {
            return BuildFormFrame(
                items: items,
                buttonKey: buttonKey,
                value: null,
                hint: new Text("hint used when disabled"));
        }

        // [hint] should display when [items] is null and [disabledHint] is not defined
        tester.PumpWidget(Build());
        Finds.OneWidget(Find.Text("hint used when disabled"));

        // [hint] should display when [items] is an empty list and [disabledHint] is not defined.
        tester.PumpWidget(Build(items: []));
        Finds.OneWidget(Find.Text("hint used when disabled"));
    }

    [Fact(DisplayName = "DropdownButtonFormField - disabledHint displays when onChanged is null")]
    public void DropdownButtonFormFieldDisabledHintDisplaysWhenOnChangedIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build(List<string>? items = null, Action<string?>? onChanged = null)
        {
            return BuildFormFrame(
                items: items,
                buttonKey: buttonKey,
                value: null,
                onChanged: onChanged,
                hint: new Text("enabled"),
                disabledHint: new Text("disabled"));
        }

        tester.PumpWidget(Build(items: MenuItems));
        Finds.Nothing(Find.Text("enabled"));
        Finds.OneWidget(Find.Text("disabled"));
    }

    [Fact(DisplayName = "DropdownButtonFormField - disabled hint should be of same size as enabled hint")]
    public void DropdownButtonFormFieldDisabledHintShouldBeOfSameSizeAsEnabledHint()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build(List<string>? items = null)
        {
            return BuildFormFrame(
                items: items,
                buttonKey: buttonKey,
                value: null,
                hint: new Text("enabled"),
                disabledHint: new Text("disabled"));
        }

        tester.PumpWidget(Build());
        RenderBox disabledHintBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));

        tester.PumpWidget(Build(items: MenuItems));
        RenderBox enabledHintBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.Equal(disabledHintBox.LocalToGlobal(Offset.Zero), enabledHintBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(disabledHintBox.Size, enabledHintBox.Size);
    }

    [Fact(DisplayName = "DropdownButtonFormField - Custom icon size and colors")]
    public void DropdownButtonFormFieldCustomIconSizeAndColors()
    {
        using FrameworkDartTester tester = CreateTester();
        Key iconKey = new UniqueKey();
        var customIcon = new Icon(Icons.Assessment, key: iconKey);

        tester.PumpWidget(BuildFormFrame(
            icon: customIcon,
            iconSize: 30.0,
            iconEnabledColor: MaterialColors.Pink,
            iconDisabledColor: MaterialColors.Orange,
            onChanged: OnChanged));

        // test for size
        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByKey(iconKey));
        Assert.Equal(new Size(30.0, 30.0), icon.Size);

        // test for enabled color
        RichText enabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Pink, enabledRichText.Text.Style!.Color);

        // test for disabled color
        tester.PumpWidget(BuildFormFrame(
            icon: customIcon,
            iconSize: 30.0,
            iconEnabledColor: MaterialColors.Pink,
            iconDisabledColor: MaterialColors.Orange,
            items: null));

        RichText disabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Orange, disabledRichText.Text.Style!.Color);
    }

    [Fact(DisplayName = "DropdownButtonFormField - default elevation")]
    public void DropdownButtonFormFieldDefaultElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        RenderingDebug.DisableShadows = false;
        tester.PumpWidget(BuildFormFrame(buttonKey: buttonKey, onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();

        Finder customPaint = Find.Ancestor(of: Find.Text("one").Last, matching: Find.ByType<CustomPaint>()).Last;

        // Verifying whether or not default elevation(i.e. 8) paints desired shadow
        VerifyPaintedShadow(customPaint, 8);
        RenderingDebug.DisableShadows = true;
    }

    [Fact(DisplayName = "DropdownButtonFormField - custom elevation")]
    public void DropdownButtonFormFieldCustomElevation()
    {
        using FrameworkDartTester tester = CreateTester();
        RenderingDebug.DisableShadows = false;
        Key buttonKeyOne = new UniqueKey();
        Key buttonKeyTwo = new UniqueKey();

        tester.PumpWidget(BuildFormFrame(buttonKey: buttonKeyOne, elevation: 16, onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKeyOne));
        tester.PumpAndSettle();

        Finder customPaintOne = Find.Ancestor(of: Find.Text("one").Last, matching: Find.ByType<CustomPaint>()).Last;

        VerifyPaintedShadow(customPaintOne, 16);
        tester.Tap(Find.Text("one").Last);
        tester.PumpWidget(BuildFormFrame(buttonKey: buttonKeyTwo, elevation: 24, onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKeyTwo));
        tester.PumpAndSettle();

        Finder customPaintTwo = Find.Ancestor(of: Find.Text("one").Last, matching: Find.ByType<CustomPaint>()).Last;

        VerifyPaintedShadow(customPaintTwo, 24);
        RenderingDebug.DisableShadows = true;
    }

    [DebugOnlyFact(DisplayName = "DropdownButtonFormField does not allow duplicate item values")]
    public void DropdownButtonFormFieldDoesNotAllowDuplicateItemValues()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DropdownMenuItem<string>> itemsWithDuplicateValues = ((string[])[
            "a",
            "b",
            "c",
            "c"
        ]).Select<string, DropdownMenuItem<string>>(value =>
        {
            return new DropdownMenuItem<string>(value: value, child: new Text(value));
        }).ToList();

        AssertionError error1 = Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new DropdownButtonFormField<string>(
            initialValue: "c",
            onChanged: _ => { },
            items: itemsWithDuplicateValues)))));
        Assert.Contains("There should be exactly one item with [DropdownButton]'s value", error1.ToString());
    }

    [DebugOnlyFact(DisplayName = "DropdownButtonFormField value should only appear in one menu item")]
    public void DropdownButtonFormFieldValueShouldOnlyAppearInOneMenuItem()
    {
        using FrameworkDartTester tester = CreateTester();
        List<DropdownMenuItem<string>> itemsWithDuplicateValues = ((string[])[
            "a",
            "b",
            "c",
            "d"
        ]).Select<string, DropdownMenuItem<string>>(value =>
        {
            return new DropdownMenuItem<string>(value: value, child: new Text(value));
        }).ToList();

        AssertionError error2 = Assert.ThrowsAny<AssertionError>(() => tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new DropdownButton<string>(
            value: "e",
            onChanged: _ => { },
            items: itemsWithDuplicateValues)))));
        Assert.Contains("There should be exactly one item with [DropdownButton]'s value", error2.ToString());
    }

    [Fact(DisplayName = "DropdownButtonFormField - selectedItemBuilder builds custom buttons")]
    public void DropdownButtonFormFieldSelectedItemBuilderBuildsCustomButtons()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["One", "Two", "Three"];
        string? selectedItem = items[0];

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(body: new DropdownButtonFormField<string>(
                initialValue: selectedItem,
                onChanged: @string => setState(() => selectedItem = @string),
                selectedItemBuilder: _ =>
                {
                    int index = 0;
                    return items.Select<string, Text>(@string =>
                    {
                        index += 1;
                        return new Text($"{@string} as an Arabic numeral: {index}");
                    }).ToList();
                },
                items: items.Select<string, DropdownMenuItem<string>>(@string =>
                {
                    return new DropdownMenuItem<string>(value: @string, child: new Text(@string));
                }).ToList())));
        }));

        Finds.OneWidget(Find.Text("One as an Arabic numeral: 1"));
        tester.Tap(Find.Text("One as an Arabic numeral: 1"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Two"));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("Two as an Arabic numeral: 2"));
    }

    [Fact(DisplayName = "DropdownButton onTap callback is called when defined")]
    public void DropdownButtonOnTapCallbackIsCalledWhenDefined()
    {
        using FrameworkDartTester tester = CreateTester();
        int dropdownButtonTapCounter = 0;
        string? value = "one";
        void OnChanged(string? newValue)
        {
            value = newValue;
        }

        void OnTap()
        {
            dropdownButtonTapCounter += 1;
        }

        Widget Build() => BuildFormFrame(value: value, onChanged: OnChanged, onTap: OnTap);
        tester.PumpWidget(Build());

        Assert.Equal(0, dropdownButtonTapCounter);

        // Tap dropdown button.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();

        Assert.Equal("one", value);
        Assert.Equal(1, dropdownButtonTapCounter); // Should update counter.

        // Tap dropdown menu item.
        tester.Tap(Find.Text("three").Last);
        tester.PumpAndSettle();

        Assert.Equal("three", value);
        Assert.Equal(1, dropdownButtonTapCounter); // Should not change.

        // Tap dropdown button again.
        tester.Tap(Find.Text("three"));
        tester.PumpAndSettle();

        Assert.Equal("three", value);
        Assert.Equal(2, dropdownButtonTapCounter); // Should update counter.

        // Tap dropdown menu item.
        tester.Tap(Find.Text("two").Last);
        tester.PumpAndSettle();

        Assert.Equal("two", value);
        Assert.Equal(2, dropdownButtonTapCounter); // Should not change.
    }

    [Fact(DisplayName = "DropdownButtonFormField should re-render if initialValue parameter changes")]
    public void DropdownButtonFormFieldShouldReRenderIfInitialValueParameterChanges()
    {
        using FrameworkDartTester tester = CreateTester();
        string currentValue = "two";

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Material.Material(child: new DropdownButtonFormField<string>(
                initialValue: currentValue,
                onChanged: OnChanged,
                items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                {
                    return new DropdownMenuItem<string>(
                        value: value,
                        child: new Text(value),
                        onTap: () =>
                        {
                            setState(() =>
                            {
                                currentValue = value;
                            });
                        });
                }).ToList())));
        }));

        // Make sure the rendered text value matches the initial state value.
        Assert.Equal("two", currentValue);
        Finds.OneWidget(Find.Text(currentValue));

        // Tap the DropdownButtonFormField widget
        tester.Tap(Find.Text(currentValue));
        tester.PumpAndSettle();

        // Tap the first dropdown menu item.
        tester.Tap(Find.Text("one").Last);
        tester.PumpAndSettle();

        // Make sure the rendered text value matches the updated state value.
        Assert.Equal("one", currentValue);
        Finds.OneWidget(Find.Text(currentValue));
    }

    [Fact(DisplayName = "autovalidateMode is passed to super")]
    public void AutovalidateModeIsPassedToSuper()
    {
        using FrameworkDartTester tester = CreateTester();
        int validateCalled = 0;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Center(
            child: new DropdownButtonFormField<string>(
            autovalidateMode: AutovalidateMode.Always,
            items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: OnChanged,
            validator: _ =>
            {
                validateCalled++;
                return null;
            })))));

        Assert.Equal(1, validateCalled);
    }

    [Fact(DisplayName = "DropdownButtonFormField - Custom button alignment")]
    public void DropdownButtonFormFieldCustomButtonAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFormFrame(buttonAlignment: AlignmentDirectional.Center, items: ["one"], value: "one"));

        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByType<IndexedStack>());
        RenderBox selectedItemBox = tester.RenderObject<RenderBox>(Find.Text("one"));

        // Should be center-center aligned.
        Assert.Equal(
            selectedItemBox.LocalToGlobal(new Offset(
                selectedItemBox.Size.Width / 2.0,
                selectedItemBox.Size.Height / 2.0)),
            buttonBox.LocalToGlobal(new Offset(buttonBox.Size.Width / 2.0, buttonBox.Size.Height / 2.0)));
    }

    [Fact(DisplayName = "DropdownButtonFormField onChanged is called when the form is reset")]
    public void DropdownButtonFormFieldOnChangedIsCalledWhenTheFormIsReset()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/123009.
        var stateKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? value = null;

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Form(
            key: formKey,
            child: new DropdownButtonFormField<string>(
                key: stateKey,
                initialValue: "One",
                items: ((string[])["One", "Two", "Free", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
                {
                    return new DropdownMenuItem<string>(value: value, child: new Text(value));
                }).ToList(),
                onChanged: newValue =>
                {
                    value = newValue;
                })))));

        // Initial value is 'One'.
        Assert.Null(value);
        Assert.Equal("One", stateKey.CurrentState!.Value);

        // Select 'Two'.
        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("Two").Last);
        tester.PumpAndSettle();
        Assert.Equal("Two", value);
        Assert.Equal("Two", stateKey.CurrentState!.Value);

        // Should be back to 'One' when the form is reset.
        formKey.CurrentState!.Reset();
        Assert.Equal("One", value);
        Assert.Equal("One", stateKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "DropdownButtonFormField with onChanged set to null does not throw on form reset")]
    public void DropdownButtonFormFieldWithOnChangedSetToNullDoesNotThrowOnFormReset()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/146335.
        var stateKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        var formKey = new LabeledGlobalKey<FormState>(null);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Form(
            key: formKey,
            child: new DropdownButtonFormField<string>(
                key: stateKey,
                initialValue: "One",
                items: ((string[])["One", "Two", "Free", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
                {
                    return new DropdownMenuItem<string>(value: value, child: new Text(value));
                }).ToList())))));

        // Reset the form.
        formKey.CurrentState!.Reset();

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/106659.
    [Fact(DisplayName = "Error visual logic is delegated to InputDecorator")]
    public void ErrorVisualLogicIsDelegatedToInputDecorator()
    {
        using FrameworkDartTester tester = CreateTester();
        var formKey = new LabeledGlobalKey<FormState>(null);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Form(
            key: formKey,
            child: new DropdownButtonFormField<string>(
                items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                {
                    return new DropdownMenuItem<string>(value: value, child: new Text(value));
                }).ToList(),
                onChanged: OnChanged,
                validator: _ => "Required",
                onTap: () =>
                {
                    formKey.CurrentState!.Validate();
                })))));

        tester.Tap(Find.ByType<InputDecorator>());
        tester.Pump();

        // Check InputDecorator state because DropdownButtonFormField delegates
        // visual logic to the InputDecorator.
        InputDecorator inputDecorator = tester.Widget<InputDecorator>(Find.ByType<InputDecorator>());
        Assert.True(inputDecorator.IsFocused);
        Assert.Equal("Required", inputDecorator.Decoration.ErrorText);
    }

    // Regression test for https://github.com/flutter/flutter/issues/135292.
    [Fact(DisplayName = "Widget returned by errorBuilder is shown")]
    public void WidgetReturnedByErrorBuilderIsShown()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DropdownButtonFormField<string>(
            items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: OnChanged,
            autovalidateMode: AutovalidateMode.Always,
            validator: _ => "Required",
            errorBuilder: (_, errorText) => new Text($"**{errorText}**")))));

        tester.Pump();

        Finds.OneWidget(Find.Text("**Required**"));
    }

    [Fact(DisplayName = "ButtonTheme.alignedDropdown does not affect the field content position")]
    public void ButtonThemeAlignedDropdownDoesNotAffectTheFieldContentPosition()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget BuildFrame(bool alignedDropdown, TextDirection textDirection)
        {
            return new MaterialApp(home: new Directionality(
                textDirection: textDirection,
                child: new ButtonTheme(
                    alignedDropdown: alignedDropdown,
                    child: new Material.Material(child: new DropdownButtonFormField<string>(
                        initialValue: MenuItems.First(),
                        items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                        {
                            return new DropdownMenuItem<string>(value: value, child: new Text(value));
                        }).ToList(),
                        onChanged: OnChanged)))));
        }

        Finder findSelectedValue = Find.Text(MenuItems.First()).First;

        tester.PumpWidget(BuildFrame(alignedDropdown: false, textDirection: TextDirection.Ltr));
        Rect contentRectForUnalignedDropdown = tester.GetRect(findSelectedValue);

        // When alignedDropdown is true, the content should be at the same position.
        tester.PumpWidget(BuildFrame(alignedDropdown: true, textDirection: TextDirection.Ltr));
        Assert.Equal(contentRectForUnalignedDropdown, tester.GetRect(findSelectedValue));

        tester.PumpWidget(BuildFrame(alignedDropdown: false, textDirection: TextDirection.Rtl));
        contentRectForUnalignedDropdown = tester.GetRect(findSelectedValue);

        // When alignedDropdown is true, the content should be at the same position.
        tester.PumpWidget(BuildFrame(alignedDropdown: true, textDirection: TextDirection.Rtl));
        Assert.Equal(contentRectForUnalignedDropdown, tester.GetRect(findSelectedValue));
    }

    [Fact(DisplayName = "isValid returns false when forceErrorText is set and changes error display")]
    public void IsValidReturnsFalseWhenForceErrorTextIsSetAndChangesErrorDisplay()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey1 = new LabeledGlobalKey<FormFieldState<string>>(null);
        var fieldKey2 = new LabeledGlobalKey<FormFieldState<string>>(null);
        string forceErrorText = "Forcing error.";
        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Material.Material(child: new Form(child: new ListView(children: [
                    new DropdownButtonFormField<string>(
                        key: fieldKey1,
                        items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                        {
                            return new DropdownMenuItem<string>(value: value, child: new Text(value));
                        }).ToList(),
                        autovalidateMode: AutovalidateMode.Disabled),
                    new DropdownButtonFormField<string>(
                        key: fieldKey2,
                        items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                        {
                            return new DropdownMenuItem<string>(value: value, child: new Text(value));
                        }).ToList(),
                        forceErrorText: forceErrorText,
                        onChanged: OnChanged,
                        autovalidateMode: AutovalidateMode.Disabled)
                ]))))))));

        Assert.True(fieldKey1.CurrentState!.IsValid);
        Assert.False(fieldKey1.CurrentState!.HasError);
        Assert.False(fieldKey2.CurrentState!.IsValid);
        Assert.True(fieldKey2.CurrentState!.HasError);
    }

    [Fact(DisplayName = "forceErrorText overrides InputDecoration.error when both are provided")]
    public void ForceErrorTextOverridesInputDecorationErrorWhenBothAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        string forceErrorText = "Forcing error";
        string decorationErrorText = "Decoration";

        tester.PumpWidget(new MaterialApp(home: new MediaQuery(
            data: new MediaQueryData(),
            child: new Directionality(
                textDirection: TextDirection.Ltr,
                child: new Center(child: new Material.Material(child: new Form(
                    child: new DropdownButtonFormField<string>(
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(value =>
                    {
                        return new DropdownMenuItem<string>(value: value, child: new Text(value));
                    }).ToList(),
                    decoration: new InputDecoration(errorText: decorationErrorText),
                    forceErrorText: forceErrorText))))))));

        Finds.OneWidget(Find.Text(forceErrorText));
        Finds.Nothing(Find.Text(decorationErrorText));
    }

    [Fact(DisplayName = "dropdown closes when barrier is tapped by default")]
    public void DropdownClosesWhenBarrierIsTappedByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownButtonFormField<string>(
            initialValue: "first",
            items: [
                new DropdownMenuItem<string>(enabled: false, child: new Text("disabled")),
                new DropdownMenuItem<string>(value: "first", child: new Text("first")),
                new DropdownMenuItem<string>(value: "second", child: new Text("second"))
            ],
            onChanged: _ => { }))));

        // Open dropdown.
        tester.Tap(Find.Text("first").HitTestable());
        tester.PumpAndSettle();

        // Tap on the barrier.
        tester.TapAt(new Offset(400, 400));
        tester.PumpAndSettle();

        // The dropdown should be closed, i.e., there should be no widget with 'second' text.
        Finds.Nothing(Find.Text("second"));
    }

    [Fact(DisplayName = "dropdown does not close when barrier dismissible set to false")]
    public void DropdownDoesNotCloseWhenBarrierDismissibleSetToFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownButtonFormField<string>(
            initialValue: "first",
            barrierDismissible: false,
            items: [
                new DropdownMenuItem<string>(enabled: false, child: new Text("disabled")),
                new DropdownMenuItem<string>(value: "first", child: new Text("first")),
                new DropdownMenuItem<string>(value: "second", child: new Text("second"))
            ],
            onChanged: _ => { }))));

        // Open dropdown.
        tester.Tap(Find.Text("first").HitTestable());
        tester.PumpAndSettle();

        // Tap on the barrier.
        tester.TapAt(new Offset(400, 400));
        tester.PumpAndSettle();

        // The dropdown should still be open, i.e., there should be one widget with 'second' text.
        Finds.OneWidget(Find.Text("second"));
    }

    // Regression test for https://github.com/flutter/flutter/issues/157074.
    [Fact(DisplayName = "DropdownButtonFormField icon is aligned with label text")]
    public void DropdownButtonFormFieldIconIsAlignedWithLabelText()
    {
        using FrameworkDartTester tester = CreateTester();
        string labelText = "Label Text";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(
            child: new DropdownButtonFormField<string>(
            decoration: new InputDecoration(labelText: labelText),
            items: ((string[])["One", "Two"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: _ => { })))));

        Assert.Equal(tester.GetCenter(Find.ByType<Icon>().Last).Dy, tester.GetCenter(Find.Text(labelText)).Dy);
    }

    [DebugOnlyFact(DisplayName = "DropdownFormField has expected default mouse cursor on hover")]
    public void DropdownFormFieldHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(
            child: new DropdownButtonFormField<string>(
            items: ((string[])["One", "Two"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: _ => { })))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer();

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(tester.GetCenter(Find.ByType<DropdownButtonFormField<string>>()));
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [DebugOnlyFact(DisplayName = "DropdownButtonFormField has expected mouse cursor when explicitly configured")]
    public void DropdownButtonFormFieldHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(
            child: new DropdownButtonFormField<string>(
            mouseCursor: SystemMouseCursors.Cell,
            items: ((string[])["One", "Two"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: _ => { })))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.AddPointer(location: tester.GetCenter(Find.ByType<DropdownButtonFormField<string>>()));

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    private static readonly List<string> MenuItems = ["one", "two", "three", "four"];

    private static void OnChanged<T>(T _)
    {
    }

    private static Finder IconRichText(Key iconKey)
    {
        return Find.Descendant(of: Find.ByKey(iconKey), matching: Find.ByType<RichText>());
    }

    private static Widget BuildFormFrame(
        Key? buttonKey = null,
        AutovalidateMode autovalidateMode = AutovalidateMode.Disabled,
        int elevation = 8,
        string? value = "two",
        Action<string?>? onChanged = null,
        Action? onTap = null,
        Widget? icon = null,
        Color? iconDisabledColor = null,
        Color? iconEnabledColor = null,
        double iconSize = 24.0,
        bool isDense = true,
        bool isExpanded = false,
        Widget? hint = null,
        Widget? disabledHint = null,
        Widget? underline = null,
        List<string>? items = null,
        Alignment? alignment = null,
        TextDirection textDirection = TextDirection.Ltr,
        AlignmentGeometry? buttonAlignment = null)
    {
        List<string>? itemsValue = items ?? MenuItems;
        Alignment alignmentValue = alignment ?? Alignment.Center;
        AlignmentGeometry buttonAlignmentValue = buttonAlignment ?? AlignmentDirectional.CenterStart;
        return new TestApp(
            textDirection: textDirection,
            child: new Material.Material(child: new Align(
                alignment: alignmentValue,
                child: new RepaintBoundary(child: new DropdownButtonFormField<string>(
                    key: buttonKey,
                    autovalidateMode: autovalidateMode,
                    elevation: elevation,
                    initialValue: value,
                    hint: hint,
                    disabledHint: disabledHint,
                    onChanged: onChanged,
                    onTap: onTap,
                    icon: icon,
                    iconSize: iconSize,
                    iconDisabledColor: iconDisabledColor,
                    iconEnabledColor: iconEnabledColor,
                    isDense: isDense,
                    isExpanded: isExpanded,
                    items: itemsValue?.Select<string, DropdownMenuItem<string>>(item =>
                    {
                        return new DropdownMenuItem<string>(
                            key: new ValueKey<string>(item),
                            value: item,
                            child: new Text(item, key: new ValueKey<string>($"{item}Text")));
                    }).ToList(),
                    alignment: buttonAlignmentValue)))));
    }

    private sealed class TestAppState : State<TestApp>
    {
        public override Widget Build(BuildContext context)
        {
            return new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
                child: new MediaQuery(
                    data: new MediaQueryData().CopyWith(size: Widget.MediaSize),
                    child: new Directionality(
                        textDirection: Widget.TextDirection,
                        child: new Navigator(onGenerateRoute: settings =>
                        {
                            Assert.True(settings.Name == "/");
                            return new MaterialPageRoute<object?>(settings: settings, builder: _ => Widget.Child);
                        }))));
        }
    }

    private sealed class TestApp : StatefulWidget
    {
        public TestApp(
            TextDirection textDirection,
            Widget child,
            Key? key = null,
            Size? mediaSize = null) : base(key: key)
        {
            TextDirection = textDirection;
            Child = child;
            MediaSize = mediaSize;
        }

        public TextDirection TextDirection { get; }

        public Widget Child { get; }

        public Size? MediaSize { get; }

        public override State<TestApp> CreateState() => new TestAppState();
    }

    private static void VerifyPaintedShadow(Finder customPaint, int elevation)
    {
        var originalRectangle = Rect.FromLTRB(0.0, 0.0, 800, 208.0);

        var boxShadows = Enumerable.Range(0, 3)
            .Select<int, BoxShadow>(index => MaterialShadows.ElevationToShadow[elevation][index])
            .ToList();
        var rrects = Enumerable.Range(0, 3)
            .Select<int, RRect>(index =>
            {
                return RRect.FromRectAndRadius(
                    originalRectangle.Shift(boxShadows[index].Offset).Inflate(boxShadows[index].SpreadRadius),
                    Radius.Circular(2.0));
            })
            .ToList();

        PaintAssert.Paints(
            customPaint,
            PaintPattern.Paints
                .Save()
                .RRect(rrect: rrects[0], color: boxShadows[0].Color, hasMaskFilter: true)
                .RRect(rrect: rrects[1], color: boxShadows[1].Color, hasMaskFilter: true)
                .RRect(rrect: rrects[2], color: boxShadows[2].Color, hasMaskFilter: true));
    }

    /// <summary>
    /// Scales small font sizes more than large ones, like the nonlinear font scaling on Android 14 and above.
    /// </summary>
    private sealed record NonlinearTextScaler : TextScaler
    {
        public override double TextScaleFactor => 2.0;

        public override double Scale(double fontSize) =>
            fontSize <= 16.0 ? fontSize * 2.0 : 32.0 + (fontSize - 16.0) * 0.5;
    }
}
