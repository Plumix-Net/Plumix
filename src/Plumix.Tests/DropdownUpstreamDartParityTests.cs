using Plumix.Cupertino;
using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.SemanticsMatchers;
using static Plumix.Tests.UpstreamDartTestExtensions;

namespace Plumix.Tests;

// Dart parity source: material_ui/test/dropdown_test.dart (material_ui 1.14.0)

[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "Dropdown button control test")]
    public void DropdownButtonControlTest()
    {
        using FrameworkDartTester tester = CreateTester();
        string? value = "one";
        void DidChangeValue(string? newValue)
        {
            value = newValue;
        }

        Widget Build() => BuildFrame(initialValue: value, onChanged: DidChangeValue);

        tester.PumpWidget(Build());

        tester.Tap(Find.Text("one"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("one", value);

        tester.Tap(Find.Text("three").Last);

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("three", value);

        tester.Tap(Find.Text("three", skipOffstage: false));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("three", value);

        tester.PumpWidget(Build());

        tester.Tap(Find.Text("two").Last);

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("two", value);
    }

    [Fact(DisplayName = "Dropdown button with no app")]
    public void DropdownButtonWithNoApp()
    {
        using FrameworkDartTester tester = CreateTester();
        string? value = "one";
        void DidChangeValue(string? newValue)
        {
            value = newValue;
        }

        Widget Build()
        {
            return new Directionality(
                textDirection: TextDirection.Ltr,
                child: new MediaQuery(
                    data: MediaQueryData.FromView(tester.View),
                    child: new Navigator(
                        initialRoute: "/",
                        onGenerateRoute: settings =>
                        {
                            return new MaterialPageRoute<object?>(
                                settings: settings,
                                builder: _ =>
                                {
                                    return new Material.Material(child: BuildFrame(
                                        initialValue: "one",
                                        onChanged: DidChangeValue));
                                });
                        })));
        }

        tester.PumpWidget(Build());

        tester.Tap(Find.Text("one"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("one", value);

        tester.Tap(Find.Text("three").Last);

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("three", value);

        tester.Tap(Find.Text("three", skipOffstage: false));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("three", value);

        tester.PumpWidget(Build());

        tester.Tap(Find.Text("two").Last);

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("two", value);
    }

    [DebugOnlyFact(DisplayName = "DropdownButton does not allow duplicate item values")]
    public void DropdownButtonDoesNotAllowDuplicateItemValues()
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
            home: new Scaffold(body: new DropdownButton<string>(
            value: "c",
            onChanged: _ => { },
            items: itemsWithDuplicateValues)))));
        Assert.Contains("There should be exactly one item with [DropdownButton]'s value", error1.ToString());
    }

    [DebugOnlyFact(DisplayName = "DropdownButton value should only appear in one menu item")]
    public void DropdownButtonValueShouldOnlyAppearInOneMenuItem()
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

    [Fact(DisplayName = "Dropdown form field uses form field state")]
    public void DropdownFormFieldUsesFormFieldState()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        var formKey = new LabeledGlobalKey<FormState>(null);
        string? value = null;
        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Material.Material(child: new Form(
                key: formKey,
                child: new DropdownButtonFormField<string>(
                    key: buttonKey,
                    initialValue: value,
                    hint: new Text("Select Value"),
                    decoration: new InputDecoration(prefixIcon: new Icon(Icons.Fastfood)),
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(val =>
                    {
                        return new DropdownMenuItem<string>(value: val, child: new Text(val));
                    }).ToList(),
                    validator: v => v is null ? "Must select value" : null,
                    onChanged: _ => { },
                    onSaved: v =>
                    {
                        setState(() =>
                        {
                            value = v;
                        });
                    }))));
        }));
        int GetIndex()
        {
            var stack = ((IndexedStack)tester.Element(Find.ByType<IndexedStack>()).Widget);
            return stack.Index!.Value;
        }

        // Initial value of null displays hint
        Assert.Null(value);
        Assert.Equal(4, GetIndex());
        tester.Tap(Find.Text("Select Value", skipOffstage: false));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("three").Last);
        tester.PumpAndSettle();
        Assert.Equal(2, GetIndex());
        // Changes only made to FormField state until form saved
        Assert.Null(value);
        FormState form = formKey.CurrentState!;
        form.Save();
        Assert.Equal("three", value);
    }

    [Fact(DisplayName = "Dropdown form field only uses initialValue parameter when first built and when reset")]
    public void DropdownFormFieldOnlyUsesInitialValueParameterWhenFirstBuiltAndWhenReset()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Material.Material(child: new DropdownButtonFormField<string>(
                key: fieldKey,
                initialValue: "one",
                hint: new Text("Select Value"),
                items: MenuItems.Select<string, DropdownMenuItem<string>>(val =>
                {
                    return new DropdownMenuItem<string>(value: val, child: new Text(val));
                }).ToList(),
                onChanged: _ =>
                {
                    setState(() => { });
                })));
        }));
        Assert.Equal("one", fieldKey.CurrentState!.Value);

        // Open the dropdown menu.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();

        tester.Tap(Find.Text("three").Last);
        tester.PumpAndSettle();

        // The value should update to selected, not the initial value.
        Finds.OneWidget(Find.Text("three"));
        Assert.Equal("three", fieldKey.CurrentState!.Value);

        fieldKey.CurrentState!.Reset();
        tester.Pump();

        // Reset to the initial value.
        Finds.OneWidget(Find.Text("one"));
        Assert.Equal("one", fieldKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "Dropdown in ListView")]
    public void DropdownInListView()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/12053
        // Positions a DropdownButton at the left and right edges of the screen,
        // forcing it to be sized down to the viewport width
        string value = "foo";
        var itemKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new ListView(children: [
            new DropdownButton<string>(
                value: value,
                items: [new DropdownMenuItem<string>(key: itemKey, value: value, child: new Text(value))],
                onChanged: _ => { })
        ]))));
        tester.Tap(Find.Text(value));
        tester.Pump();
        List<RenderBox> itemBoxes = tester.RenderObjectList<RenderBox>(Find.ByKey(itemKey)).ToList();
        Assert.Equal(0.0, itemBoxes[0].LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(16.0, itemBoxes[1].LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(800.0 - 16.0 * 2, itemBoxes[1].Size.Width);
    }

    [Fact(DisplayName = "Dropdown menu can position correctly inside a nested navigator")]
    public void DropdownMenuCanPositionCorrectlyInsideANestedNavigator()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/66870
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(
                appBar: new AppBar(),
                body: new Column(children: [
                    new ConstrainedBox(
                        constraints: new BoxConstraints(MaxWidth: 500, MaxHeight: 200),
                        child: new Navigator(onGenerateRoute: _ =>
                        {
                            return new MaterialPageRoute<object?>(builder: _ =>
                            {
                                return new Center(child: new DropdownButton<int>(
                                    value: 1,
                                    items: [
                                        new DropdownMenuItem<int>(value: 1, child: new Text("First Item")),
                                        new DropdownMenuItem<int>(value: 2, child: new Text("Second Item"))
                                    ],
                                    onChanged: _ => { }));
                            });
                        }))
                ]))));
        tester.Tap(Find.Text("First Item"));
        tester.Pump();
        RenderBox secondItem = tester.RenderObjectList<RenderBox>(Find.Text(
            "Second Item",
            skipOffstage: false)).ToList()[1];
        Assert.Equal(150.0, secondItem.LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(176.0, secondItem.LocalToGlobal(Offset.Zero).Dy);
    }

    [Fact(DisplayName = "Dropdown screen edges")]
    public void DropdownScreenEdges()
    {
        using FrameworkDartTester tester = CreateTester();
        int? value = 4;
        List<DropdownMenuItem<int?>> items = [
            ..Enumerable.Range(0, 20).Select(i => new DropdownMenuItem<int?>(value: i, child: new Text($"{i}")))
        ];

        void HandleChanged(int? newValue)
        {
            value = newValue;
        }

        var button = new DropdownButton<int?>(value: value, onChanged: HandleChanged, items: items);

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Align(
            alignment: Alignment.TopCenter,
            child: button))));

        tester.Tap(Find.Text("4"));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        // We should have two copies of item 5, one in the menu and one in the
        // button itself.
        Assert.Equal(2, tester.ElementList(Find.Text("5", skipOffstage: false)).Count);

        Assert.Equal(4, value);
        tester.Tap(Find.ByWidget(button, skipOffstage: false));
        Assert.Equal(4, value);
        // this waits for the route's completer to complete, which calls handleChanged
        tester.Idle();
        Assert.Equal(4, value);
    }

    [Fact(DisplayName = "Dropdown button aligns selected menu item ($textDirection)")]
    public void DropdownButtonAlignsSelectedMenuItemTextDirection()
    {
        foreach (TextDirection textDirection in Enum.GetValues<TextDirection>())
        {
            using FrameworkDartTester tester = CreateTester();
            Key buttonKey = new UniqueKey();

            Widget Build() =>
                BuildFrame(
                    buttonKey: buttonKey,
                    textDirection: textDirection,
                    onChanged: OnChanged,
                    useMaterial3: false);

            tester.PumpWidget(Build());
            RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
            Assert.True(buttonBox.Attached);
            Offset buttonOriginBeforeTap = buttonBox.LocalToGlobal(Offset.Zero);

            tester.Tap(Find.Text("two"));
            tester.Pump();
            tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

            // Tapping the dropdown button should not cause it to move.
            Assert.Equal(buttonOriginBeforeTap, buttonBox.LocalToGlobal(Offset.Zero));

            // The selected dropdown item is both in menu we just popped up, and in
            // the IndexedStack contained by the dropdown button. Both of them should
            // have the same origin and height as the dropdown button.
            List<RenderBox> itemBoxes = tester.RenderObjectList<RenderBox>(
                Find.ByKey(new ValueKey<string>("two"))).ToList();
            Assert.Equal(2, itemBoxes.Count);
            foreach (var itemBox in itemBoxes)
            {
                Assert.True(itemBox.Attached);
                switch (textDirection)
                {
                    case TextDirection.Rtl:
                        Assert.Equal(
                            itemBox.LocalToGlobal(itemBox.Size.BottomRight(Offset.Zero)),
                            buttonBox.LocalToGlobal(buttonBox.Size.BottomRight(Offset.Zero)));
                        break;
                    case TextDirection.Ltr:
                        Assert.Equal(itemBox.LocalToGlobal(Offset.Zero), buttonBox.LocalToGlobal(Offset.Zero));
                        break;
                }
                Assert.Equal(itemBox.Size.Height, buttonBox.Size.Height);
            }

            // The two RenderParagraph objects, for the 'two' items' Text children,
            // should have the same size and location.
            CheckSelectedItemTextGeometry(tester, "two");

            tester.PumpWidget(new Container()); // reset test
        }
    }

    [Fact(DisplayName = "Arrow icon aligns with the edge of button when expanded")]
    public void ArrowIconAlignsWithTheEdgeOfButtonWhenExpanded()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build() => BuildFrame(buttonKey: buttonKey, isExpanded: true, onChanged: OnChanged);

        tester.PumpWidget(Build());
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        RenderBox arrowIcon = tester.RenderObject<RenderBox>(Find.ByIcon(Icons.ArrowDropDown));
        Assert.True(arrowIcon.Attached);

        // Arrow icon should be aligned with far right of button when expanded
        Assert.Equal(
            buttonBox.Size.CenterRight(new Offset(-arrowIcon.Size.Width, 0.0)).Dx,
            arrowIcon.LocalToGlobal(Offset.Zero).Dx);
    }

    [Fact(DisplayName = "Dropdown button icon will accept widgets as icons")]
    public void DropdownButtonIconWillAcceptWidgetsAsIcons()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget customWidget = new Container(decoration: new ShapeDecoration(Shape: new CircleBorder(
            side: new BorderSide(
            width: 5.0,
            color: MaterialColors.Grey.Shade700))));

        tester.PumpWidget(BuildFrame(icon: customWidget, onChanged: OnChanged));

        Finds.OneWidget(Find.ByWidget(customWidget));
        Finds.Nothing(Find.ByIcon(Icons.ArrowDropDown));

        tester.PumpWidget(BuildFrame(icon: new Icon(Icons.Assessment), onChanged: OnChanged));

        Finds.OneWidget(Find.ByIcon(Icons.Assessment));
        Finds.Nothing(Find.ByIcon(Icons.ArrowDropDown));
    }

    [Fact(DisplayName = "Dropdown button icon should have default size and colors when not defined")]
    public void DropdownButtonIconShouldHaveDefaultSizeAndColorsWhenNotDefined()
    {
        using FrameworkDartTester tester = CreateTester();
        Key iconKey = new UniqueKey();
        var customIcon = new Icon(Icons.Assessment, key: iconKey);

        tester.PumpWidget(BuildFrame(icon: customIcon, onChanged: OnChanged));

        // test for size
        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByKey(iconKey));
        Assert.Equal(new Size(24.0, 24.0), icon.Size);

        // test for enabled color
        RichText enabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Grey.Shade700, enabledRichText.Text.Style!.Color);

        // test for disabled color
        tester.PumpWidget(BuildFrame(icon: customIcon));

        RichText disabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Grey.Shade400, disabledRichText.Text.Style!.Color);
    }

    [Fact(DisplayName = "Dropdown button icon should have the passed in size and color instead of defaults")]
    public void DropdownButtonIconShouldHaveThePassedInSizeAndColorInsteadOfDefaults()
    {
        using FrameworkDartTester tester = CreateTester();
        Key iconKey = new UniqueKey();
        var customIcon = new Icon(Icons.Assessment, key: iconKey);

        tester.PumpWidget(BuildFrame(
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
        tester.PumpWidget(BuildFrame(
            icon: customIcon,
            iconSize: 30.0,
            iconEnabledColor: MaterialColors.Pink,
            iconDisabledColor: MaterialColors.Orange));

        RichText disabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Orange, disabledRichText.Text.Style!.Color);
    }

    [Fact(DisplayName = "Dropdown button should use its own size and color properties over those defined by the theme")]
    public void DropdownButtonShouldUseItsOwnSizeAndColorPropertiesOverThoseDefinedByTheTheme()
    {
        using FrameworkDartTester tester = CreateTester();
        Key iconKey = new UniqueKey();

        var customIcon = new Icon(Icons.Assessment, key: iconKey, size: 40.0, color: MaterialColors.Yellow);

        tester.PumpWidget(BuildFrame(
            icon: customIcon,
            iconSize: 30.0,
            iconEnabledColor: MaterialColors.Pink,
            iconDisabledColor: MaterialColors.Orange,
            onChanged: OnChanged));

        // test for size
        RenderBox icon = tester.RenderObject<RenderBox>(Find.ByKey(iconKey));
        Assert.Equal(new Size(40.0, 40.0), icon.Size);

        // test for enabled color
        RichText enabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Yellow, enabledRichText.Text.Style!.Color);

        // test for disabled color
        tester.PumpWidget(BuildFrame(
            icon: customIcon,
            iconSize: 30.0,
            iconEnabledColor: MaterialColors.Pink,
            iconDisabledColor: MaterialColors.Orange));

        RichText disabledRichText = tester.Widget<RichText>(IconRichText(iconKey));
        Assert.Equal(MaterialColors.Yellow, disabledRichText.Text.Style!.Color);
    }

    [Fact(DisplayName = "Dropdown button with isDense:true aligns selected menu item")]
    public void DropdownButtonWithIsDenseTrueAlignsSelectedMenuItem()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build() => BuildFrame(buttonKey: buttonKey, isDense: true, onChanged: OnChanged);

        tester.PumpWidget(Build());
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
        double menuItemHeight = itemBoxes.Select<RenderBox, double>(box => box.Size.Height).Aggregate(Math.Max);
        Assert.True(menuItemHeight > buttonBox.Size.Height);

        foreach (var itemBox in itemBoxes)
        {
            Assert.True(itemBox.Attached);
            Offset buttonBoxCenter = buttonBox.Size.Center(buttonBox.LocalToGlobal(Offset.Zero));
            Offset itemBoxCenter = itemBox.Size.Center(itemBox.LocalToGlobal(Offset.Zero));
            Assert.Equal(itemBoxCenter.Dy, buttonBoxCenter.Dy);
        }

        // The two RenderParagraph objects, for the 'two' items' Text children,
        // should have the same size and location.
        CheckSelectedItemTextGeometry(tester, "two");
    }

    [Fact(DisplayName = "Dropdown button can have a text style with no fontSize specified")]
    public void DropdownButtonCanHaveATextStyleWithNoFontSizeSpecified()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/33425
        string value = "foo";
        var itemKey = new UniqueKey();

        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new DropdownButton<string>(
                value: value,
                items: [new DropdownMenuItem<string>(key: itemKey, value: "foo", child: new Text(value))],
                isDense: true,
                onChanged: _ => { },
                style: new TextStyle(Color: MaterialColors.Blue)))));

        Assert.Null(tester.TakeException());
    }

    // Regression test for https://github.com/flutter/flutter/issues/136649.
    [Fact(DisplayName =
        "Dropdown button with isDense:true does not clip text when its line height is taller than estimated")]
    public void DropdownButtonWithIsDenseTrueDoesNotClipTextWhenItsLineHeightIsTallerThanEstimated()
    {
        using FrameworkDartTester tester = CreateTester();
        const string value = "two";
        const double fontSize = 40.0;

        // When the style does not define a height, the line height of the text is defined by the
        // font. The line height of the test font is equal to its font size, so a theme line height
        // smaller than 1.0 simulates a font whose line height is taller than estimated from the
        // theme, such as a custom font in Material 2.
        tester.PumpWidget(new Theme(
            data: new ThemeData(textTheme: new TextTheme(titleMedium: new TextStyle(Height: 0.75))),
            child: new TestApp(
                textDirection: TextDirection.Ltr,
                child: new Material.Material(child: new Center(child: new DropdownButton<string>(
                    value: value,
                    isDense: true,
                    onChanged: OnChanged,
                    style: new TextStyle(FontSize: fontSize),
                    items: MenuItems
                        .Select(item => new DropdownMenuItem<string>(value: item, child: new Text(item)))
                        .ToList()))))));

        // The selected item's text is not clipped.
        Assert.Equal(fontSize, tester.GetSize(Find.Text(value)).Height);
        Assert.Equal(fontSize, tester.GetSize(Find.ByType<DropdownButton<string>>()).Height);
    }

    [Fact(DisplayName = "Dropdown menu scrolls to first item in long lists")]
    public void DropdownMenuScrollsToFirstItemInLongLists()
    {
        using FrameworkDartTester tester = CreateTester();
        // Open the dropdown menu
        Key buttonKey = new UniqueKey();
        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            initialValue: null,
            items: Enumerable.Range(0, 100)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKey));
        tester.Pump();
        tester.PumpAndSettle(); // finish the menu animation

        // Find the first item in the scrollable dropdown list
        Finder menuItemFinder = Find.ByType<Scrollable>();
        RenderBox menuItemContainer = tester.RenderObject<RenderBox>(menuItemFinder);
        RenderBox firstItem = tester.RenderObject<RenderBox>(Find.Descendant(
            of: menuItemFinder,
            matching: Find.ByKey(new ValueKey<string>("0"))));

        // List should be scrolled so that the first item is at the top. Menu items
        // are offset 8.0 from the top edge of the scrollable menu.
        var selectedItemOffset = new Offset(0.0, -8.0);
        Assert.Equal(
            menuItemContainer.Size.TopCenter(menuItemContainer.LocalToGlobal(Offset.Zero)).Dy,
            firstItem.Size.TopCenter(firstItem.LocalToGlobal(selectedItemOffset)).Dy);
    }

    [Fact(DisplayName = "Dropdown menu aligns selected item with button in long lists")]
    public void DropdownMenuAlignsSelectedItemWithButtonInLongLists()
    {
        using FrameworkDartTester tester = CreateTester();
        // Open the dropdown menu
        Key buttonKey = new UniqueKey();
        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            initialValue: "50",
            items: Enumerable.Range(0, 100)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle(); // finish the menu animation

        // Find the selected item in the scrollable dropdown list
        RenderBox selectedItem = tester.RenderObject<RenderBox>(Find.Descendant(
            of: Find.ByType<Scrollable>(),
            matching: Find.ByKey(new ValueKey<string>("50"))));

        // List should be scrolled so that the selected item is in line with the button
        Assert.Equal(
            buttonBox.Size.Center(buttonBox.LocalToGlobal(Offset.Zero)).Dy,
            selectedItem.Size.Center(selectedItem.LocalToGlobal(Offset.Zero)).Dy);
    }

    [Fact(DisplayName = "Dropdown menu scrolls to last item in long lists")]
    public void DropdownMenuScrollsToLastItemInLongLists()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            initialValue: "99",
            items: Enumerable.Range(0, 100)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKey));
        tester.Pump();

        ScrollController scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
        // Make sure there is no overscroll
        Assert.Equal(scrollController.Position.MaxScrollExtent, scrollController.Offset);

        // Find the selected item in the scrollable dropdown list
        Finder menuItemFinder = Find.ByType<Scrollable>();
        RenderBox menuItemContainer = tester.RenderObject<RenderBox>(menuItemFinder);
        RenderBox selectedItem = tester.RenderObject<RenderBox>(Find.Descendant(
            of: menuItemFinder,
            matching: Find.ByKey(new ValueKey<string>("99"))));

        // kMaterialListPadding.vertical is 8.
        var menuPaddingOffset = new Offset(0.0, -8.0);
        Offset selectedItemOffset = selectedItem.LocalToGlobal(Offset.Zero);
        Offset menuItemContainerOffset = menuItemContainer.LocalToGlobal(menuPaddingOffset);
        // Selected item should be aligned to the bottom of the dropdown menu.
        Assert.Equal(
            menuItemContainer.Size.BottomCenter(menuItemContainerOffset).Dy,
            selectedItem.Size.BottomCenter(selectedItemOffset).Dy);
    }

    [Fact(DisplayName = "Size of DropdownButton with null value")]
    public void SizeOfDropdownButtonWithNullValue()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        string? value = null;

        Widget Build() => BuildFrame(buttonKey: buttonKey, initialValue: value, onChanged: OnChanged);

        tester.PumpWidget(Build());
        RenderBox buttonBoxNullValue = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBoxNullValue.Attached);

        value = "three";
        tester.PumpWidget(Build());
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        // A Dropdown button with a null value should be the same size as a
        // one with a non-null value.
        Assert.Equal(buttonBoxNullValue.LocalToGlobal(Offset.Zero), buttonBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(buttonBoxNullValue.Size, buttonBox.Size);
    }

    [Fact(DisplayName = "Size of DropdownButton with no items")]
    public void SizeOfDropdownButtonWithNoItems()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/26419
        Key buttonKey = new UniqueKey();
        List<string>? items = null;

        Widget Build() => BuildFrame(buttonKey: buttonKey, items: items, onChanged: OnChanged);

        tester.PumpWidget(Build());
        RenderBox buttonBoxNullItems = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBoxNullItems.Attached);

        items = [];
        tester.PumpWidget(Build());
        RenderBox buttonBoxEmptyItems = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBoxEmptyItems.Attached);

        items = ["one", "two", "three", "four"];
        tester.PumpWidget(Build());
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        // A Dropdown button with a null value should be the same size as a
        // one with a non-null value.
        Assert.Equal(buttonBoxNullItems.LocalToGlobal(Offset.Zero), buttonBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(buttonBoxNullItems.Size, buttonBox.Size);
    }

    [Fact(DisplayName = "Layout of a DropdownButton with null value")]
    public void LayoutOfADropdownButtonWithNullValue()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        string? value = null;

        void OnChanged(string? newValue)
        {
            value = newValue;
        }

        Widget Build() => BuildFrame(buttonKey: buttonKey, initialValue: value, onChanged: OnChanged);

        tester.PumpWidget(Build());
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        // Show the menu.
        tester.Tap(Find.ByKey(buttonKey));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        // Tap on item 'one', which must appear over the button.
        tester.Tap(Find.ByKey(buttonKey, skipOffstage: false));
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        tester.PumpWidget(Build());
        Assert.Equal("one", value);
    }

    [Fact(DisplayName = "Size of DropdownButton with null value and a hint")]
    public void SizeOfDropdownButtonWithNullValueAndAHint()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        string? value = null;

        // The hint will define the dropdown's width
        Widget Build() => BuildFrame(buttonKey: buttonKey, initialValue: value, hint: new Text("onetwothree"));

        tester.PumpWidget(Build());
        Finds.OneWidget(Find.Text("onetwothree"));
        RenderBox buttonBoxHintValue = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBoxHintValue.Attached);

        value = "three";
        tester.PumpWidget(Build());
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBox.Attached);

        // A Dropdown button with a null value and a hint should be the same size as a
        // one with a non-null value.
        Assert.Equal(buttonBoxHintValue.LocalToGlobal(Offset.Zero), buttonBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(buttonBoxHintValue.Size, buttonBox.Size);
    }

    [Fact(DisplayName = "Dropdown menus must fit within the screen")]
    public void DropdownMenusMustFitWithinTheScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        // In all of the tests that follow we're assuming that the dropdown menu
        // is horizontally aligned with the center of the dropdown button and padded
        // on the top, left, and right.
        var buttonPadding = EdgeInsets.Only(top: 8.0, left: 16.0, right: 24.0);

        Rect GetExpandedButtonRect()
        {
            RenderBox box = tester.RenderObject<RenderBox>(Find.ByType(DropdownButtonType));
            Rect buttonRect = box.LocalToGlobal(Offset.Zero) & box.Size;
            return buttonPadding.InflateRect(buttonRect);
        }

        Rect buttonRect = default;
        Rect menuRect = default;

        void PopUpAndDown(Widget frame)
        {
            tester.PumpWidget(frame);
            tester.Tap(Find.ByType(DropdownButtonType));
            tester.PumpAndSettle();
            menuRect = GetMenuRect(tester);
            buttonRect = GetExpandedButtonRect();
            tester.Tap(Find.ByType(DropdownButtonType));
        }

        // Dropdown button is along the top of the app. The top of the menu is
        // aligned with the top of the expanded button and shifted horizontally
        // so that it fits within the frame.
        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.TopLeft,
            initialValue: MenuItems.Last(),
            onChanged: OnChanged));
        Assert.Equal(Offset.Zero, menuRect.TopLeft);
        Assert.Equal(new Offset(menuRect.Width, 0.0), menuRect.TopRight);

        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.TopCenter,
            initialValue: MenuItems.Last(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(buttonRect.Left, 0.0), menuRect.TopLeft);
        Assert.Equal(new Offset(buttonRect.Right, 0.0), menuRect.TopRight);

        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.TopRight,
            initialValue: MenuItems.Last(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(800.0 - menuRect.Width, 0.0), menuRect.TopLeft);
        Assert.Equal(new Offset(800.0, 0.0), menuRect.TopRight);

        // Dropdown button is along the middle of the app. The top of the menu is
        // aligned with the top of the expanded button (because the 1st item
        // is selected) and shifted horizontally so that it fits within the frame.
        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.CenterLeft,
            initialValue: MenuItems.First(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(0.0, buttonRect.Top), menuRect.TopLeft);
        Assert.Equal(new Offset(menuRect.Width, buttonRect.Top), menuRect.TopRight);

        PopUpAndDown(BuildFrame(initialValue: MenuItems.First(), onChanged: OnChanged));
        Assert.Equal(buttonRect.TopLeft, menuRect.TopLeft);
        Assert.Equal(buttonRect.TopRight, menuRect.TopRight);

        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.CenterRight,
            initialValue: MenuItems.First(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(800.0 - menuRect.Width, buttonRect.Top), menuRect.TopLeft);
        Assert.Equal(new Offset(800.0, buttonRect.Top), menuRect.TopRight);

        // Dropdown button is along the bottom of the app. The bottom of the menu is
        // aligned with the bottom of the expanded button and shifted horizontally
        // so that it fits within the frame.
        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.BottomLeft,
            initialValue: MenuItems.First(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(0.0, 600.0), menuRect.BottomLeft);
        Assert.Equal(new Offset(menuRect.Width, 600.0), menuRect.BottomRight);

        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.BottomCenter,
            initialValue: MenuItems.First(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(buttonRect.Left, 600.0), menuRect.BottomLeft);
        Assert.Equal(new Offset(buttonRect.Right, 600.0), menuRect.BottomRight);

        PopUpAndDown(BuildFrame(
            dropdownAlignment: Alignment.BottomRight,
            initialValue: MenuItems.First(),
            onChanged: OnChanged));
        Assert.Equal(new Offset(800.0 - menuRect.Width, 600.0), menuRect.BottomLeft);
        Assert.Equal(new Offset(800.0, 600.0), menuRect.BottomRight);
    }

    [Fact(DisplayName = "Dropdown menus are dismissed on screen orientation changes, but not on keyboard hide")]
    public void DropdownMenusAreDismissedOnScreenOrientationChangesButNotOnKeyboardHide()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(onChanged: OnChanged, mediaSize: new Size(800, 600)));
        tester.Tap(Find.ByType(DropdownButtonType));
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<ListView>());

        // Show a keyboard (simulate by shortening the height).
        tester.PumpWidget(BuildFrame(onChanged: OnChanged, mediaSize: new Size(800, 300)));
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>(skipOffstage: false));

        // Hide a keyboard again (simulate by increasing the height).
        tester.PumpWidget(BuildFrame(onChanged: OnChanged, mediaSize: new Size(800, 600)));
        tester.Pump();
        Finds.OneWidget(Find.ByType<ListView>(skipOffstage: false));

        // Rotate the device (simulate by changing the aspect ratio).
        tester.PumpWidget(BuildFrame(onChanged: OnChanged, mediaSize: new Size(600, 800)));
        tester.Pump();
        Finds.Nothing(Find.ByType<ListView>(skipOffstage: false));
    }

    // Regression test for https://github.com/flutter/flutter/issues/156980.
    [Fact(DisplayName = "Dropdown menu follows the button when the window is resized")]
    public void DropdownMenuFollowsTheButtonWhenTheWindowIsResized()
    {
        using FrameworkDartTester tester = CreateTester();
        AddTearDown(tester.View.Reset);
        tester.View.DevicePixelRatio = 1.0;
        tester.View.PhysicalSize = new Size(800, 600);

        Key buttonKey = new UniqueKey();
        tester.PumpWidget(BuildFrame(buttonKey: buttonKey, onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKey));
        tester.PumpAndSettle();

        Rect initialButtonRect = tester.GetRect(Find.ByKey(buttonKey));
        Rect initialMenuRect = GetMenuRect(tester);

        // Resize the window without changing its orientation. The button is
        // centered, so it moves.
        tester.View.PhysicalSize = new Size(1000, 700);
        tester.PumpAndSettle();

        Rect newButtonRect = tester.GetRect(Find.ByKey(buttonKey));
        Assert.NotEqual(initialButtonRect.Center, newButtonRect.Center);

        // The menu is still showing, and it moved along with the button.
        Finds.OneWidget(Find.ByType<ListView>());
        Rect newMenuRect = GetMenuRect(tester);
        Assert.Equal(
            initialMenuRect.TopLeft - initialButtonRect.TopLeft,
            newMenuRect.TopLeft - newButtonRect.TopLeft);
        Assert.Equal(initialMenuRect.Size, newMenuRect.Size);
    }

    [Fact(DisplayName = "Dropdown menu does not throw when a window resize removes the button")]
    public void DropdownMenuDoesNotThrowWhenAWindowResizeRemovesTheButton()
    {
        using FrameworkDartTester tester = CreateTester();
        AddTearDown(tester.View.Reset);
        tester.View.DevicePixelRatio = 1.0;
        tester.View.PhysicalSize = new Size(800, 600);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new LayoutBuilder(builder: (_, constraints) =>
        {
            // The button is only part of the layout when the window is wide enough.
            if (constraints.MaxWidth < 600)
            {
                return SizedBox.Shrink();
            }

            return new Center(child: new DropdownButton<string>(
                value: "one",
                onChanged: OnChanged,
                items: MenuItems
                    .Select(item => new DropdownMenuItem<string>(value: item, child: new Text(item)))
                    .ToList()));
        }))));
        tester.Tap(Find.ByType<DropdownButton<string>>());
        tester.PumpAndSettle();
        Finds.OneWidget(Find.ByType<ListView>());

        // Shrink the window without changing its orientation, so that the button
        // is removed while the menu is showing.
        tester.View.PhysicalSize = new Size(500, 400);
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
        Finds.Nothing(Find.ByType<DropdownButton<string>>());
        Finds.Nothing(Find.ByType<ListView>());
    }

    [Fact(DisplayName = "Semantics Tree contains only selected element")]
    public void SemanticsTreeContainsOnlySelectedElement()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        tester.PumpWidget(BuildFrame(onChanged: OnChanged));

        Assert.False(semantics.IncludesNodeWith(label: MenuItems[0]));
        semantics.ExpectIncludesNodeWith(label: MenuItems[1]);
        Assert.False(semantics.IncludesNodeWith(label: MenuItems[2]));
        Assert.False(semantics.IncludesNodeWith(label: MenuItems[3]));

        semantics.Dispose();
    }

    [Fact(DisplayName = "Dropdown button includes semantics")]
    public void DropdownButtonIncludesSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        SemanticsHandle handle = tester.EnsureSemantics();
        var key = new ValueKey<string>("test");
        tester.PumpWidget(BuildFrame(
            buttonKey: key,
            initialValue: null,
            onChanged: _ => { },
            hint: new Text("test")));

        // By default the hint contributes the label.
        ExpectSemantics(
            tester.GetSemantics(Find.Text("test")),
            MatchesSemantics(
                isButton: true,
                hasExpandedState: true,
                label: "test",
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));

        tester.PumpWidget(BuildFrame(
            buttonKey: key,
            initialValue: "three",
            onChanged: OnChanged,
            hint: new Text("test")));

        // Displays label of select item.
        ExpectSemantics(
            tester.GetSemantics(Find.Text("three")),
            MatchesSemantics(
                isButton: true,
                hasExpandedState: true,
                label: "three",
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));
        handle.Dispose();
    }

    [Fact(DisplayName = "Dropdown button Semantics expanded state should update when menu opens and closes")]
    public void DropdownButtonSemanticsExpandedStateShouldUpdateWhenMenuOpensAndCloses()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/183432
        var key = new ValueKey<string>("test");
        tester.PumpWidget(BuildFrame(buttonKey: key, onChanged: OnChanged));

        // Before opening: should have expanded state but not be expanded.
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<DropdownButton<string>>()),
            MatchesSemantics(
                isButton: true,
                hasExpandedState: true,
                label: "two",
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true));

        // Open the menu.
        tester.Tap(Find.Text("two"));
        tester.PumpAndSettle();

        // While the menu is open, BlockSemantics in ModalBarrier blocks the
        // button's semantics node (making tester.getSemantics return a stale node).
        // Verify the Semantics widget's expanded property directly instead.
        Semantics expandedSemantics = tester.Widget<Semantics>(Find.Descendant(
            of: Find.ByKey(key),
            matching: Find.ByWidgetPredicate(widget => widget is Semantics { Properties.Expanded: not null })));
        Assert.True(expandedSemantics.Properties.Expanded);

        // Close the menu by selecting an item.
        tester.Tap(Find.Text("one").Last);
        tester.PumpAndSettle();

        // After closing: should have expanded state but not be expanded.
        ExpectSemantics(
            tester.GetSemantics(Find.ByType<DropdownButton<string>>()),
            MatchesSemantics(
                isButton: true,
                hasExpandedState: true,
                label: "two",
                hasTapAction: true,
                hasFocusAction: true,
                isFocusable: true,
                isFocused: true));
    }

    [Fact(DisplayName = "Dropdown menu includes semantics")]
    public void DropdownMenuIncludesSemantics()
    {
        using FrameworkDartTester tester = CreateTester();
        var semantics = new SemanticsTester(tester);
        var key = new ValueKey<string>("test");
        tester.PumpWidget(BuildFrame(buttonKey: key, initialValue: null, onChanged: OnChanged));
        tester.Tap(Find.ByKey(key));
        tester.PumpAndSettle();

        semantics.ExpectHasSemantics(
            TestSemantics.Root(children: [
                TestSemantics.RootChild(children: [
                    new TestSemantics(children: [
                        new TestSemantics(
                            role: SemanticsRole.Menu,
                            flags: SemanticsFlags.ScopesRoute | SemanticsFlags.NamesRoute,
                            label: "Popup menu",
                            textDirection: TextDirection.Ltr,
                            children: [
                                new TestSemantics(children: [
                                    new TestSemantics(
                                        flags: SemanticsFlags.HasImplicitScrolling,
                                        children: [
                                            new TestSemantics(
                                                role: SemanticsRole.MenuItem,
                                                label: "one",
                                                textDirection: TextDirection.Ltr,
                                                flags: SemanticsFlags.IsButton
                                                | SemanticsFlags.IsFocused
                                                | SemanticsFlags.IsFocusable,
                                                actions: SemanticsActions.Tap | SemanticsActions.Focus),
                                            new TestSemantics(
                                                role: SemanticsRole.MenuItem,
                                                label: "two",
                                                textDirection: TextDirection.Ltr,
                                                flags: SemanticsFlags.IsButton | SemanticsFlags.IsFocusable,
                                                actions: SemanticsActions.Tap | SemanticsActions.Focus),
                                            new TestSemantics(
                                                role: SemanticsRole.MenuItem,
                                                label: "three",
                                                textDirection: TextDirection.Ltr,
                                                flags: SemanticsFlags.IsButton | SemanticsFlags.IsFocusable,
                                                actions: SemanticsActions.Tap | SemanticsActions.Focus),
                                            new TestSemantics(
                                                role: SemanticsRole.MenuItem,
                                                label: "four",
                                                textDirection: TextDirection.Ltr,
                                                flags: SemanticsFlags.IsButton | SemanticsFlags.IsFocusable,
                                                actions: SemanticsActions.Tap | SemanticsActions.Focus)
                                        ])
                                ])
                            ])
                    ]),
                    new TestSemantics(
                        actions: SemanticsActions.Tap | SemanticsActions.Dismiss,
                        label: "Dismiss",
                        textDirection: TextDirection.Ltr)
                ])
            ]),
            ignoreId: true,
            ignoreRect: true,
            ignoreTransform: true);
        semantics.Dispose();
    }

    [Fact(DisplayName = "disabledHint displays on empty items or onChanged")]
    public void DisabledHintDisplaysOnEmptyItemsOrOnChanged()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build(List<string>? items = null, Action<string?>? onChanged = null) =>
            BuildFrame(
                items: items,
                nullItems: items is null,
                onChanged: onChanged,
                buttonKey: buttonKey,
                initialValue: null,
                hint: new Text("enabled"),
                disabledHint: new Text("disabled"));

        // [disabledHint] should display when [items] is null
        tester.PumpWidget(Build(onChanged: OnChanged));
        Finds.Nothing(Find.Text("enabled"));
        Finds.OneWidget(Find.Text("disabled"));

        // [disabledHint] should display when [items] is an empty list.
        tester.PumpWidget(Build(items: [], onChanged: OnChanged));
        Finds.Nothing(Find.Text("enabled"));
        Finds.OneWidget(Find.Text("disabled"));

        // [disabledHint] should display when [onChanged] is null
        tester.PumpWidget(Build(items: MenuItems));
        Finds.Nothing(Find.Text("enabled"));
        Finds.OneWidget(Find.Text("disabled"));
        RenderBox disabledHintBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));

        // A Dropdown button with a disabled hint should be the same size as a
        // one with a regular enabled hint.
        tester.PumpWidget(Build(items: MenuItems, onChanged: OnChanged));
        Finds.Nothing(Find.Text("disabled"));
        Finds.OneWidget(Find.Text("enabled"));
        RenderBox enabledHintBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.Equal(disabledHintBox.LocalToGlobal(Offset.Zero), enabledHintBox.LocalToGlobal(Offset.Zero));
        Assert.Equal(disabledHintBox.Size, enabledHintBox.Size);
    }

    // Regression test for https://github.com/flutter/flutter/issues/70177
    [Fact(DisplayName = "disabledHint behavior test")]
    public void DisabledHintBehaviorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Build(
            List<string>? items = null,
            Action<string?>? onChanged = null,
            string? value = null,
            Widget? hint = null,
            Widget? disabledHint = null) =>
            BuildFrame(
                items: items,
                nullItems: items is null,
                onChanged: onChanged,
                initialValue: value,
                hint: hint,
                disabledHint: disabledHint);

        // The selected value should be displayed when the button is disabled.
        tester.PumpWidget(Build(items: MenuItems, value: "two"));
        // The dropdown icon and the selected menu item are vertically aligned.
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("two")).Dy);

        // If [value] is null, the button is enabled, hint is displayed.
        tester.PumpWidget(Build(
            items: MenuItems,
            onChanged: OnChanged,
            hint: new Text("hint"),
            disabledHint: new Text("disabledHint")));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("hint")).Dy);

        // If [value] is null, the button is disabled, [disabledHint] is displayed when [disabledHint]
        // is non-null.
        tester.PumpWidget(Build(items: MenuItems, hint: new Text("hint"), disabledHint: new Text("disabledHint")));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("disabledHint")).Dy);

        // If [value] is null, the button is disabled, [hint] is displayed when [disabledHint] is null.
        tester.PumpWidget(Build(items: MenuItems, hint: new Text("hint")));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("hint")).Dy);

        int? GetIndex()
        {
            var stack = ((IndexedStack)tester.Element(Find.ByType<IndexedStack>()).Widget);
            return stack.Index;
        }

        // If [value], [hint] and [disabledHint] are null, the button is disabled, nothing displayed.
        tester.PumpWidget(Build(items: MenuItems));
        Assert.Null(GetIndex());

        // If [value], [hint] and [disabledHint] are null, the button is enabled, nothing displayed.
        tester.PumpWidget(Build(items: MenuItems, onChanged: OnChanged));
        Assert.Null(GetIndex());
    }

    [Fact(DisplayName = "DropdownButton selected item color test")]
    public void DropdownButtonSelectedItemColorTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Widget Build(
            Action<string?>? onChanged = null,
            string? value = null,
            Widget? hint = null,
            Widget? disabledHint = null)
        {
            return new MaterialApp(
                theme: new ThemeData(disabledColor: MaterialColors.Pink),
                home: new Scaffold(body: new Center(child: new Column(children: [
                    new DropdownButtonFormField<string>(
                        style: new TextStyle(Color: MaterialColors.Yellow),
                        disabledHint: disabledHint,
                        hint: hint,
                        items: [
                            new DropdownMenuItem<string>(value: "one", child: new Text("one")),
                            new DropdownMenuItem<string>(value: "two", child: new Text("two"))
                        ],
                        initialValue: value,
                        onChanged: onChanged)
                ]))));
        }

        Color TextColor(string text)
        {
            return tester.RenderObject<RenderParagraph>(Find.Text(text)).Text.Style!.Color!;
        }

        // The selected value should be displayed when the button is enabled.
        tester.PumpWidget(Build(onChanged: OnChanged, value: "two"));
        // The dropdown icon and the selected menu item are vertically aligned.
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("two")).Dy);
        // Selected item has a normal color from [DropdownButtonFormField.style]
        // when the button is enabled.
        Assert.Equal(MaterialColors.Yellow, TextColor("two"));

        // The selected value should be displayed when the button is disabled.
        tester.PumpWidget(Build(value: "two"));
        Assert.Equal(tester.GetCenter(Find.ByType<Icon>()).Dy, tester.GetCenter(Find.Text("two")).Dy);
        // Selected item has a disabled color from [theme.disabledColor]
        // when the button is disable.
        Assert.Equal(MaterialColors.Pink, TextColor("two"));
    }

    [Fact(DisplayName =
        "DropdownButton hint displays when the items list is empty, items is null, and disabledHint is null")]
    public void DropdownButtonHintDisplaysWhenTheItemsListIsEmptyItemsIsNullAndDisabledHintIsNull()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();

        Widget Build(List<string>? items = null)
        {
            return BuildFrame(
                items: items,
                nullItems: items is null,
                buttonKey: buttonKey,
                initialValue: null,
                hint: new Text("hint used when disabled"));
        }

        // [hint] should display when [items] is null and [disabledHint] is not defined
        tester.PumpWidget(Build());
        Finds.OneWidget(Find.Text("hint used when disabled"));

        // [hint] should display when [items] is an empty list and [disabledHint] is not defined.
        tester.PumpWidget(Build(items: []));
        Finds.OneWidget(Find.Text("hint used when disabled"));
    }

    [Fact(DisplayName = "Size of largest widget is used DropdownButton when selectedItemBuilder is non-null")]
    public void SizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNull()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];
        string selectedItem = "25";

        tester.PumpWidget(BuildFrame(
            initialValue: selectedItem,
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ],
            onChanged: _ => { }));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>("25"));
        // DropdownButton should be the height of the largest item
        Assert.Equal(100.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item added to the icon size
        Assert.Equal(100 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName =
        "Enabled button - Size of largest widget is used DropdownButton when selectedItemBuilder is non-null "
        + "and hint is defined, but smaller than largest selected item widget")]
    public void EnabledButtonSizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNullAndHin()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];

        tester.PumpWidget(BuildFrame(
            initialValue: null,
            hint: new SizedBox(height: 50, width: 50, child: new Text("hint")),
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ],
            onChanged: _ => { }));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>("hint"));
        // DropdownButton should be the height of the largest item
        Assert.Equal(100.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item added to the icon size
        Assert.Equal(100 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName =
        "Enabled button - Size of largest widget is used DropdownButton when selectedItemBuilder is non-null "
        + "and hint is defined, but larger than largest selected item widget")]
    public void EnabledButtonSizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNullAndHin2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];
        string selectedItem = "25";

        tester.PumpWidget(BuildFrame(
            initialValue: selectedItem,
            hint: new SizedBox(height: 125, width: 125, child: new Text("hint")),
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ],
            onChanged: _ => { }));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>("25"));
        // DropdownButton should be the height of the largest item (hint inclusive)
        Assert.Equal(125.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item (hint inclusive) added to the icon size
        Assert.Equal(125 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName =
        "Disabled button - Size of largest widget is used DropdownButton when selectedItemBuilder is non-null, "
        + "and hint is defined, but smaller than largest selected item widget")]
    public void DisabledButtonSizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNullAndHi()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];

        tester.PumpWidget(BuildFrame(
            initialValue: null,
            hint: new SizedBox(height: 50, width: 50, child: new Text("hint")),
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ]));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>("hint"));
        // DropdownButton should be the height of the largest item
        Assert.Equal(100.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item added to the icon size
        Assert.Equal(100 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName =
        "Disabled button - Size of largest widget is used DropdownButton when selectedItemBuilder is non-null "
        + "and hint is defined, but larger than largest selected item widget")]
    public void DisabledButtonSizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNullAndHi2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];

        tester.PumpWidget(BuildFrame(
            initialValue: null,
            hint: new SizedBox(height: 125, width: 125, child: new Text("hint")),
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ]));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>(
            "25",
            skipOffstage: false));
        // DropdownButton should be the height of the largest item (hint inclusive)
        Assert.Equal(125.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item (hint inclusive) added to the icon size
        Assert.Equal(125 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName =
        "Disabled button - Size of largest widget is used DropdownButton when selectedItemBuilder is non-null, "
        + "and disabledHint is defined, but smaller than largest selected item widget")]
    public void DisabledButtonSizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNullAndDi()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];

        tester.PumpWidget(BuildFrame(
            initialValue: null,
            disabledHint: new SizedBox(height: 50, width: 50, child: new Text("hint")),
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ]));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>("hint"));
        // DropdownButton should be the height of the largest item
        Assert.Equal(100.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item added to the icon size
        Assert.Equal(100 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName =
        "Disabled button - Size of largest widget is used DropdownButton when selectedItemBuilder is non-null "
        + "and disabledHint is defined, but larger than largest selected item widget")]
    public void DisabledButtonSizeOfLargestWidgetIsUsedDropdownButtonWhenSelectedItemBuilderIsNonNullAndDi2()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["25", "50", "100"];

        tester.PumpWidget(BuildFrame(
            initialValue: null,
            disabledHint: new SizedBox(height: 125, width: 125, child: new Text("hint")),
            items: items,
            itemHeight: null,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ]));

        RenderBox dropdownButtonRenderBox = tester.RenderObject<RenderBox>(Find.WidgetWithText<Row>(
            "25",
            skipOffstage: false));
        // DropdownButton should be the height of the largest item (hint inclusive)
        Assert.Equal(125.0, dropdownButtonRenderBox.Size.Height);
        // DropdownButton should be width of largest item (hint inclusive) added to the icon size
        Assert.Equal(125 + 24.0, dropdownButtonRenderBox.Size.Width);
    }

    [Fact(DisplayName = "Menu width is correct when set")]
    public void MenuWidthIsCorrectWhenSet()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/133267.
        List<string> items = ["25", "50", "100"];
        string selectedItem = "25";

        tester.PumpWidget(BuildFrame(
            initialValue: selectedItem,
            items: items,
            menuWidth: 200,
            selectedItemBuilder: _ => [
                ..items.Select(item => SizedBox.Square(
                    dimension: double.Parse(item),
                    child: new Center(child: new Text(item))))
            ],
            onChanged: _ => { }));

        tester.Tap(Find.Text("25"));
        tester.PumpAndSettle();

        Assert.Equal(200.0, GetMenuRect(tester).Width);
    }

    [Fact(DisplayName = "Dropdown in middle showing middle item")]
    public void DropdownInMiddleShowingMiddleItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var items = Enumerable.Range(0, 100)
            .Select<int, DropdownMenuItem<int>>(i => new DropdownMenuItem<int>(value: i, child: new Text($"{i}")))
            .ToList();

        var button = new DropdownButton<int>(value: 50, onChanged: _ => { }, items: items);

        double GetMenuScroll()
        {
            double scrollPosition = default;
            ScrollController scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
            scrollPosition = scrollController.Position.Pixels;
            return scrollPosition;
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Align(child: button))));

        tester.Tap(Find.Text("50"));
        tester.PumpAndSettle();
        Assert.Equal(2180.0, GetMenuScroll());
    }

    [Fact(DisplayName = "Dropdown in top showing bottom item")]
    public void DropdownInTopShowingBottomItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var items = Enumerable.Range(0, 100)
            .Select<int, DropdownMenuItem<int>>(i => new DropdownMenuItem<int>(value: i, child: new Text($"{i}")))
            .ToList();

        var button = new DropdownButton<int>(value: 99, onChanged: _ => { }, items: items);

        double GetMenuScroll()
        {
            double scrollPosition = default;
            ScrollController scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
            scrollPosition = scrollController.Position.Pixels;
            return scrollPosition;
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Align(
            alignment: Alignment.TopCenter,
            child: button))));

        tester.Tap(Find.Text("99"));
        tester.PumpAndSettle();
        Assert.Equal(4312.0, GetMenuScroll());
    }

    [Fact(DisplayName = "Dropdown in bottom showing top item")]
    public void DropdownInBottomShowingTopItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var items = Enumerable.Range(0, 100)
            .Select<int, DropdownMenuItem<int>>(i => new DropdownMenuItem<int>(value: i, child: new Text($"{i}")))
            .ToList();

        var button = new DropdownButton<int>(value: 0, onChanged: _ => { }, items: items);

        double GetMenuScroll()
        {
            double scrollPosition = default;
            ScrollController scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
            scrollPosition = scrollController.Position.Pixels;
            return scrollPosition;
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Align(
            alignment: Alignment.BottomCenter,
            child: button))));

        tester.Tap(Find.Text("0"));
        tester.PumpAndSettle();
        Assert.Equal(0.0, GetMenuScroll());
    }

    [Fact(DisplayName = "Dropdown in center showing bottom item")]
    public void DropdownInCenterShowingBottomItem()
    {
        using FrameworkDartTester tester = CreateTester();
        var items = Enumerable.Range(0, 100)
            .Select<int, DropdownMenuItem<int>>(i => new DropdownMenuItem<int>(value: i, child: new Text($"{i}")))
            .ToList();

        var button = new DropdownButton<int>(value: 99, onChanged: _ => { }, items: items);

        double GetMenuScroll()
        {
            double scrollPosition = default;
            ScrollController scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
            scrollPosition = scrollController.Position.Pixels;
            return scrollPosition;
        }

        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new Align(child: button))));

        tester.Tap(Find.Text("99"));
        tester.PumpAndSettle();
        Assert.Equal(4312.0, GetMenuScroll());
    }

    [Fact(DisplayName = "Dropdown menu respects parent size limits")]
    public void DropdownMenuRespectsParentSizeLimits()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/24417
        int? selectedIndex = null;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(
            bottomNavigationBar: new SizedBox(height: 200),
            body: new Navigator(onGenerateRoute: _ =>
            {
                return new MaterialPageRoute<object?>(builder: _ =>
                {
                    return new SafeArea(child: new Container(
                        alignment: Alignment.TopLeft,
                        padding: EdgeInsetsDirectional.Only(start: 16.0, end: 24.0),
                        child: new DropdownButton<int>(
                            value: 12,
                            onChanged: i =>
                            {
                                selectedIndex = i;
                            },
                            items: Enumerable.Range(0, 100)
                                .Select<int, DropdownMenuItem<int>>(i =>
                                {
                                    return new DropdownMenuItem<int>(value: i, child: new Text($"{i}"));
                                })
                                .ToList())));
                });
            }))));

        tester.Tap(Find.Text("12"));
        tester.PumpAndSettle();
        Assert.Null(selectedIndex);

        tester.Tap(Find.Text("13").Last);
        tester.PumpAndSettle();
        Assert.Equal(13, selectedIndex);
    }

    [Fact(DisplayName = "Dropdown button will accept widgets as its underline")]
    public void DropdownButtonWillAcceptWidgetsAsItsUnderline()
    {
        using FrameworkDartTester tester = CreateTester();
        var decoration = new BoxDecoration(Border: new Border(bottom: new BorderSide(
            color: new Color(0xFFCCBB00),
            width: 4.0)));
        var defaultDecoration = new BoxDecoration(Border: new Border(bottom: new BorderSide(
            color: new Color(0xFFBDBDBD),
            width: 0.0)));

        Widget customUnderline = new Container(height: 4.0, decoration: decoration);
        Key buttonKey = new UniqueKey();

        Finder decoratedBox = Find.Descendant(of: Find.ByKey(buttonKey), matching: Find.ByType<DecoratedBox>());

        tester.PumpWidget(BuildFrame(buttonKey: buttonKey, underline: customUnderline, onChanged: OnChanged));
        Assert.Equal(decoration, tester.WidgetList<DecoratedBox>(decoratedBox).Last().Decoration);

        tester.PumpWidget(BuildFrame(buttonKey: buttonKey, onChanged: OnChanged));
        Assert.Equal(defaultDecoration, tester.WidgetList<DecoratedBox>(decoratedBox).Last().Decoration);
    }

    [Fact(DisplayName = "DropdownButton selectedItemBuilder builds custom buttons")]
    public void DropdownButtonSelectedItemBuilderBuildsCustomButtons()
    {
        using FrameworkDartTester tester = CreateTester();
        List<string> items = ["One", "Two", "Three"];
        string? selectedItem = items[0];

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(body: new DropdownButton<string>(
                value: selectedItem,
                onChanged: @string =>
                {
                    setState(() => selectedItem = @string);
                },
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

    [Fact(DisplayName = "DropdownButton uses default color when expanded")]
    public void DropdownButtonUsesDefaultColorWhenExpanded()
    {
        using FrameworkDartTester tester = CreateTester();
        CheckDropdownColor(tester);
    }

    [Fact(DisplayName = "DropdownButton uses dropdownColor when expanded")]
    public void DropdownButtonUsesDropdownColorWhenExpanded()
    {
        using FrameworkDartTester tester = CreateTester();
        CheckDropdownColor(tester, color: Color.FromRGBO(120, 220, 70, 0.8));
    }

    [Fact(DisplayName = "DropdownButtonFormField uses dropdownColor when expanded")]
    public void DropdownButtonFormFieldUsesDropdownColorWhenExpanded()
    {
        using FrameworkDartTester tester = CreateTester();
        CheckDropdownColor(tester, color: Color.FromRGBO(120, 220, 70, 0.8), isFormField: true);
    }

    [Fact(DisplayName = "DropdownButton hint displays properly when selectedItemBuilder is defined")]
    public void DropdownButtonHintDisplaysProperlyWhenSelectedItemBuilderIsDefined()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/42340
        List<string> items = ["1", "2", "3"];
        string? selectedItem = null;

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(body: new DropdownButton<string>(
                hint: new Text("Please select an item"),
                value: selectedItem,
                onChanged: @string =>
                {
                    setState(() =>
                    {
                        selectedItem = @string;
                    });
                },
                selectedItemBuilder: _ =>
                {
                    return items.Select<string, Text>(item =>
                    {
                        return new Text($"You have selected: {item}");
                    }).ToList();
                },
                items: items.Select<string, DropdownMenuItem<string>>(item =>
                {
                    return new DropdownMenuItem<string>(value: item, child: new Text(item));
                }).ToList())));
        }));

        // Initially shows the hint text
        Finds.OneWidget(Find.Text("Please select an item"));
        tester.Tap(Find.Text("Please select an item", skipOffstage: false));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("1"));
        tester.PumpAndSettle();
        // Selecting an item should display its corresponding item builder
        Finds.OneWidget(Find.Text("You have selected: 1"));
    }

    [Fact(DisplayName = "Variable size and oversized menu items")]
    public void VariableSizeAndOversizedMenuItems()
    {
        using FrameworkDartTester tester = CreateTester();
        List<double> itemHeights = [30.0, 40.0, 50.0, 60.0];
        double? dropdownValue = itemHeights[0];

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new DropdownButton<double?>(
                    onChanged: value =>
                    {
                        setState(() =>
                        {
                            dropdownValue = value;
                        });
                    },
                    value: dropdownValue,
                    itemHeight: null,
                    items: itemHeights.Select<double, DropdownMenuItem<double?>>(value =>
                    {
                        return new DropdownMenuItem<double?>(
                            key: new ValueKey<double>(value),
                            value: value,
                            child: new Center(child: new Container(
                                width: 100,
                                height: value,
                                color: MaterialColors.Blue)));
                    }).ToList());
            }))));
        }

        Finder dropdownIcon = Find.ByType<Icon>();
        Finder item30 = Find.ByKey(new ValueKey<double>(30), skipOffstage: false);
        Finder item40 = Find.ByKey(new ValueKey<double>(40), skipOffstage: false);
        Finder item50 = Find.ByKey(new ValueKey<double>(50), skipOffstage: false);
        Finder item60 = Find.ByKey(new ValueKey<double>(60), skipOffstage: false);

        // Only the DropdownButton is visible. It contains the selected item
        // and a dropdown arrow icon.
        tester.PumpWidget(BuildFrame());
        Finds.OneWidget(dropdownIcon);
        Finds.OneWidget(item30);

        // All menu items have a minimum height of 48. The centers of the
        // dropdown icon and the selected menu item are vertically aligned
        // and horizontally adjacent.
        Assert.Equal(new Size(100, 48), tester.GetSize(item30));
        Assert.Equal(tester.GetCenter(dropdownIcon).Dy, tester.GetCenter(item30).Dy);
        Assert.Equal(tester.GetTopLeft(dropdownIcon).Dx, tester.GetTopRight(item30).Dx);

        // Show the popup menu.
        tester.Tap(item30);
        tester.PumpAndSettle();

        // Each item appears twice, once in the menu and once
        // in the dropdown button's IndexedStack.
        Assert.Equal(2, item30.Evaluate().Count);
        Assert.Equal(2, item40.Evaluate().Count);
        Assert.Equal(2, item50.Evaluate().Count);
        Assert.Equal(2, item60.Evaluate().Count);

        // Verify that the items have the expected sizes. The width of the items
        // that appear in the menu is padded by 16 on the left and right.
        Assert.Equal(new Size(100, 48), tester.GetSize(item30.First));
        Assert.Equal(new Size(100, 48), tester.GetSize(item40.First));
        Assert.Equal(new Size(100, 50), tester.GetSize(item50.First));
        Assert.Equal(new Size(100, 60), tester.GetSize(item60.First));
        Assert.Equal(new Size(132, 48), tester.GetSize(item30.Last));
        Assert.Equal(new Size(132, 48), tester.GetSize(item40.Last));
        Assert.Equal(new Size(132, 50), tester.GetSize(item50.Last));
        Assert.Equal(new Size(132, 60), tester.GetSize(item60.Last));

        // The vertical center of the selectedItem (item30) should
        // line up with its button counterpart.
        Assert.Equal(tester.GetCenter(item30.Last).Dy, tester.GetCenter(item30.First).Dy);

        // The menu items should be arranged in a column.
        Assert.Equal(tester.GetTopLeft(item40.Last), tester.GetBottomLeft(item30.Last));
        Assert.Equal(tester.GetTopLeft(item50.Last), tester.GetBottomLeft(item40.Last));
        Assert.Equal(tester.GetTopLeft(item60.Last), tester.GetBottomLeft(item50.Last));

        // Dismiss the menu by selecting item40 and then show the menu again.
        tester.Tap(item40.Last);
        tester.PumpAndSettle();
        Assert.Equal(40.0, dropdownValue);
        tester.Tap(item40.First);
        tester.PumpAndSettle();

        // The vertical center of the selectedItem (item40) should
        // line up with its button counterpart.
        Assert.Equal(tester.GetCenter(item40.Last).Dy, tester.GetCenter(item40.First).Dy);
    }

    [Fact(DisplayName = "DropdownButton menu items do not resize when its route is popped")]
    public void DropdownButtonMenuItemsDoNotResizeWhenItsRouteIsPopped()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/44877.
        List<string> items = ["one", "two", "three"];
        string? item = items[0];
        double textScale = default;

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(
                builder: (context, child) =>
                {
                    textScale = MediaQuery.Of(context).TextScaler.Scale(14) / 14;
                    return new MediaQuery(
                        data: new MediaQueryData(TextScaler: TextScaler.Linear(textScale)),
                        child: child!);
                },
                home: new Scaffold(body: new DropdownButton<string>(
                    value: item,
                    items: items.Select<string, DropdownMenuItem<string>>(item => new DropdownMenuItem<string>(
                        value: item,
                        child: new Text(item))).ToList(),
                    onChanged: newItem =>
                    {
                        setState(() =>
                        {
                            item = newItem;
                            textScale += 0.1;
                        });
                    })));
        }));

        // Verify that the first item is showing.
        Finds.OneWidget(Find.Text("one"));

        // Select a different item to trigger setState, which updates mediaQuery
        // and forces a performLayout on the popped _DropdownRoute. This operation
        // should not cause an exception.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("two").Last);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("two"));
    }

    [Fact(DisplayName = "DropdownButton hint is selected item")]
    public void DropdownButtonHintIsSelectedItem()
    {
        using FrameworkDartTester tester = CreateTester();
        double hintPaddingOffset = 8;
        List<string> itemValues = ["item0", "item1", "item2", "item3"];
        string? selectedItem = "item0";

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(body: new ButtonTheme(
                alignedDropdown: true,
                child: new DropdownButtonHideUnderline(
                    child: new Center(child: new StatefulBuilder(builder: (_, setState) =>
                {
                    // The pretzel below is from an actual app. The price
                    // of limited configurability is keeping this working.
                    return new DropdownButton<string>(
                        isExpanded: true,
                        elevation: 2,
                        hint: new LayoutBuilder(builder: (_, constraints) =>
                        {
                            // Stack with a positioned widget is used to override the
                            // hard coded 16px margin in the dropdown code, so that
                            // this hint aligns "properly" with the menu.
                            return new Stack(
                                clipBehavior: Clip.None,
                                alignment: Alignment.TopCenter,
                                children: [
                                    new PositionedDirectional(
                                        width: constraints.MaxWidth + hintPaddingOffset,
                                        start: -hintPaddingOffset,
                                        top: 4.0,
                                        child: new Text($"-{selectedItem}-"))
                                ]);
                        }),
                        onChanged: value =>
                        {
                            setState(() =>
                            {
                                selectedItem = value;
                            });
                        },
                        icon: new Container(),
                        items: itemValues.Select<string, DropdownMenuItem<string>>(value =>
                        {
                            return new DropdownMenuItem<string>(value: value, child: new Text(value));
                        }).ToList());
                }))))));
        }

        tester.PumpWidget(BuildFrame());
        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("-item0-")).Dx);

        // Show the popup menu.
        tester.Tap(Find.Text("-item0-", skipOffstage: false));
        tester.PumpAndSettle();

        Assert.Equal(8.0, tester.GetTopLeft(Find.Text("-item0-")).Dx);
    }

    private static Finder FindInputDecoratorBorderPainter()
    {
        return Find.Descendant(
            of: Find.ByWidgetPredicate(w => w is BorderContainer),
            matching: Find.ByWidgetPredicate(w => w is CustomPaint));
    }

    [Fact(DisplayName = "DropdownButton can be focused, and has focusColor")]
    public void DropdownButtonCanBeFocusedAndHasFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var buttonKey = new UniqueKey();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            onChanged: OnChanged,
            focusNode: focusNode,
            autofocus: true,
            useMaterial3: false));
        tester.PumpAndSettle(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(348.0, 276.0, 452.0, 324.0), color: new Color(0x1f000000)));

        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            onChanged: OnChanged,
            focusNode: focusNode,
            focusColor: new Color(0xff00ff00),
            useMaterial3: false));
        tester.PumpAndSettle(); // Pump a frame for autofocus to take effect.
        PaintAssert.Paints(
            Find.ByType<Material.Material>(),
            PaintPattern.Paints
                .Rect(rect: Rect.FromLTRB(348.0, 276.0, 452.0, 324.0), color: new Color(0x1f00ff00)));
    }

    [Fact(DisplayName = "DropdownButtonFormField can be focused, and has focusColor")]
    public void DropdownButtonFormFieldCanBeFocusedAndHasFocusColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var buttonKey = new UniqueKey();
        var focusNode = new FocusNode(debugLabel: "DropdownButtonFormField");
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(BuildFrame(
            isFormField: true,
            buttonKey: buttonKey,
            onChanged: OnChanged,
            focusNode: focusNode,
            autofocus: true,
            decoration: new InputDecoration(filled: true)));

        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        // Default focus Color from InputDecorator defaults.
        ThemeData theme = Theme.Of(tester.Element(Find.ByType<InputDecorator>()));
        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: theme.ColorScheme.SurfaceContainerHighest));

        // Focus color from Decoration.
        tester.PumpWidget(BuildFrame(
            isFormField: true,
            buttonKey: buttonKey,
            onChanged: OnChanged,
            focusNode: focusNode,
            decoration: new InputDecoration(filled: true, focusColor: new Color(0xff00ffff))));

        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: new Color(0xff00ffff)));

        // Focus color from focusColor property.
        tester.PumpWidget(BuildFrame(
            isFormField: true,
            buttonKey: buttonKey,
            onChanged: OnChanged,
            focusNode: focusNode,
            decoration: new InputDecoration(filled: true, focusColor: new Color(0xff00ffff)),
            focusColor: new Color(0xff00ff00)));

        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: new Color(0xff00ff00)));
    }

    // Regression test for https://github.com/flutter/flutter/issues/166642.
    [Fact(DisplayName = "DropdownButtonFormField can replace focusNode properly")]
    public void DropdownButtonFormFieldCanReplaceFocusNodeProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var buttonKey = new UniqueKey();
        var focusNode = new FocusNode(debugLabel: "DropdownButtonFormField");
        AddTearDown(() => focusNode.Dispose());

        Widget BuildFormField() =>
            BuildFrame(
                isFormField: true,
                buttonKey: buttonKey,
                onChanged: OnChanged,
                focusNode: focusNode,
                decoration: new InputDecoration(filled: true),
                focusColor: new Color(0xff00ff00));

        tester.PumpWidget(BuildFormField());
        Color defaultBorderColor = Theme.Of(
            tester.Element(Find.ByType<InputDecorator>())).ColorScheme.SurfaceContainerHighest;
        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: defaultBorderColor));

        // Replace focusNode and request focus.
        focusNode.Dispose();
        focusNode = new FocusNode(debugLabel: "DropdownButtonFormField");
        focusNode.RequestFocus();

        tester.PumpWidget(BuildFormField());
        tester.Pump(); // Wait for requestFocus to take effect.
        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: new Color(0xff00ff00)));

        // Replace focusNode and request focus.
        focusNode.Dispose();
        focusNode = new FocusNode(debugLabel: "DropdownButtonFormField");
        focusNode.RequestFocus();

        tester.PumpWidget(BuildFormField());
        FocusManager.Instance.PrimaryFocus?.Unfocus();
        tester.Pump(); // Wait for unfocus to take effect.
        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(style: PaintingStyle.Fill, color: defaultBorderColor));
    }

    [DebugOnlyFact(DisplayName =
        "DropdownButtonFormField should properly dispose its internal FocusNode when replaced by an external "
        + "FocusNode")]
    public void DropdownButtonFormFieldShouldProperlyDisposeItsInternalFocusNodeWhenReplacedByAnExternalFo()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonKey = new UniqueKey();
        FocusNode? focusNode = null;
        AddTearDown(() => focusNode?.Dispose());

        Widget BuildFormField() =>
            BuildFrame(isFormField: true, buttonKey: buttonKey, onChanged: OnChanged, focusNode: focusNode);

        tester.PumpWidget(BuildFormField());
        FocusNode internalNode = tester.Widget<Focus>(Find.Descendant(
            of: Find.ByType<DropdownButton<string>>(),
            matching: Find.ByType<Focus>()).First).FocusNode!;

        // Replace internal FocusNode with external FocusNode.
        focusNode = new FocusNode(debugLabel: "DropdownButtonFormField");
        tester.PumpWidget(BuildFormField());

        FlutterError error3 = Assert.ThrowsAny<FlutterError>(internalNode.Dispose);
        Assert.StartsWith("A FocusNode was used after being disposed.", error3.Message);
    }

    // Regression test for https://github.com/flutter/flutter/issues/147069.
    [Fact(DisplayName = "DropdownButtonFormField can be hovered")]
    public void DropdownButtonFormFieldCanBeHovered()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var buttonKey = new UniqueKey();

        tester.PumpWidget(BuildFrame(isFormField: true, buttonKey: buttonKey, onChanged: OnChanged));
        tester.Pump();

        // Check inputDecorator.isHovering value because DropdownButtonFormField
        // delegates to the InputDecorator which manages hover overlay.
        InputDecorator inputDecorator = tester.Widget<InputDecorator>(Find.ByType<InputDecorator>());
        Assert.False(inputDecorator.IsHovering);

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(buttonKey)));
        tester.Pump();

        inputDecorator = tester.Widget<InputDecorator>(Find.ByType<InputDecorator>());
        Assert.True(inputDecorator.IsHovering);
    }

    // Regression test for https://github.com/flutter/flutter/issues/151460.
    [Fact(DisplayName = "DropdownButtonFormField has hover color")]
    public void DropdownButtonFormFieldHasHoverColor()
    {
        using FrameworkDartTester tester = CreateTester();
        FocusManager.Instance.HighlightStrategy = FocusHighlightStrategy.AlwaysTraditional;
        var buttonKey = new UniqueKey();

        tester.PumpWidget(BuildFrame(
            isFormField: true,
            buttonKey: buttonKey,
            onChanged: OnChanged,
            decoration: new InputDecoration(filled: true)));
        tester.Pump();

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);
        gesture.MoveTo(tester.GetCenter(Find.ByKey(buttonKey)));
        tester.Pump();
        tester.Pump(Ms(15)); // Hover animation.

        // Default hover color.
        ThemeData theme = Theme.Of(tester.Element(Find.ByType<InputDecorator>()));
        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: Color.AlphaBlend(theme.HoverColor, theme.ColorScheme.SurfaceContainerHighest)));

        // Custom hover color.
        var hoverColor = new Color(0xaa00ff00);
        tester.PumpWidget(BuildFrame(
            isFormField: true,
            buttonKey: buttonKey,
            onChanged: OnChanged,
            decoration: new InputDecoration(filled: true, hoverColor: hoverColor)));
        PaintAssert.Paints(
            FindInputDecoratorBorderPainter(),
            PaintPattern.Paints
                .RRect(
                    style: PaintingStyle.Fill,
                    color: Color.AlphaBlend(hoverColor, theme.ColorScheme.SurfaceContainerHighest)));
    }

    [Fact(DisplayName = "DropdownButton won't be focused if not enabled")]
    public void DropdownButtonWonTBeFocusedIfNotEnabled()
    {
        using FrameworkDartTester tester = CreateTester();
        var buttonKey = new UniqueKey();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);

        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            focusNode: focusNode,
            autofocus: true,
            focusColor: new Color(0xff00ff00)));
        // Pump a frame for autofocus to take effect (although it shouldn't).
        tester.Pump();
        Assert.False(focusNode.HasPrimaryFocus);
        PaintAssert.DoesNotPaint(
            Find.ByKey(buttonKey),
            PaintPattern.Paints
                .RRect(rrect: RRect.FromLTRBXY(0.0, 0.0, 104.0, 48.0, 4.0, 4.0), color: new Color(0xff00ff00)));
    }

    [Fact(DisplayName = "DropdownButton is activated with the enter key")]
    public void DropdownButtonIsActivatedWithTheEnterKey()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);
        string? value = "one";

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new DropdownButton<string>(
                    focusNode: focusNode,
                    autofocus: true,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    },
                    value: value,
                    itemHeight: null,
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                    {
                        return new DropdownMenuItem<string>(
                            key: new ValueKey<string>(item),
                            value: item,
                            child: new Text(item, key: new ValueKey<string>($"{item}Text")));
                    }).ToList());
            }))));
        }

        tester.PumpWidget(BuildFrame());
        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation
        Assert.Equal("one", value);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab); // Focus 'two'
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter); // Select 'two'.
        tester.Pump();

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("two", value);
    }

    // Regression test for https://github.com/flutter/flutter/issues/77655.
    [Fact(DisplayName = "DropdownButton selecting a null valued item should be selected")]
    public void DropdownButtonSelectingANullValuedItemShouldBeSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        List<KeyValuePair<string?, string>> items = [
            new KeyValuePair<string?, string>(null, "None"),
            new KeyValuePair<string?, string>("one", "One"),
            new KeyValuePair<string?, string>("two", "Two")
        ];
        string? selectedItem = "one";

        tester.PumpWidget(new StatefulBuilder(builder: (_, setState) =>
        {
            return new MaterialApp(home: new Scaffold(body: new DropdownButton<string>(
                value: selectedItem,
                onChanged: @string =>
                {
                    setState(() =>
                    {
                        selectedItem = @string;
                    });
                },
                items: items.Select<KeyValuePair<string?, string>, DropdownMenuItem<string>>(item =>
                {
                    return new DropdownMenuItem<string>(value: item.Key, child: new Text(item.Value));
                }).ToList())));
        }));

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();
        tester.Tap(Find.Text("None").Last);
        tester.PumpAndSettle();
        Finds.OneWidget(Find.Text("None"));
    }

    [Fact(DisplayName = "DropdownButton is activated with the space key")]
    public void DropdownButtonIsActivatedWithTheSpaceKey()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);
        string? value = "one";

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new DropdownButton<string>(
                    focusNode: focusNode,
                    autofocus: true,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    },
                    value: value,
                    itemHeight: null,
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                    {
                        return new DropdownMenuItem<string>(
                            key: new ValueKey<string>(item),
                            value: item,
                            child: new Text(item, key: new ValueKey<string>($"{item}Text")));
                    }).ToList());
            }))));
        }

        tester.PumpWidget(BuildFrame());
        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Space);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation
        Assert.Equal("one", value);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab); // Focus 'two'
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Space); // Select 'two'.
        tester.Pump();

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("two", value);
    }

    [Fact(DisplayName = "Selected element is focused when dropdown is opened")]
    public void SelectedElementIsFocusedWhenDropdownIsOpened()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);
        string? value = "one";
        tester
            .PumpWidget(new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DropdownButton<string>(
                focusNode: focusNode,
                autofocus: true,
                onChanged: newValue =>
                {
                    setState(() =>
                    {
                        value = newValue;
                    });
                },
                value: value,
                itemHeight: null,
                items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                {
                    return new DropdownMenuItem<string>(
                        key: new ValueKey<string>(item),
                        value: item,
                        child: new Text(item, key: new ValueKey<string>($"Text {item}")));
                }).ToList());
        })))));

        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu open animation
        Assert.Equal("one", value);
        Assert.True(Focus.Of(tester.Element(Find.ByKey(new ValueKey<string>("one")).Last)).HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Tab); // Focus 'two'
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter); // Select 'two' and close the dropdown.

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu close animation

        Assert.Equal("two", value);

        // Now make sure that "two" is focused when we re-open the dropdown.
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu open animation
        Assert.Equal("two", value);
        Element element = tester.Element(Find.ByKey(new ValueKey<string>("two")).Last);
        FocusNode node = Focus.Of(element);
        Assert.True(node.HasFocus);
    }

    [Fact(DisplayName = "Selected element is correctly focused with dropdown that more items than fit on the screen")]
    public void SelectedElementIsCorrectlyFocusedWithDropdownThatMoreItemsThanFitOnTheScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);
        int? value = 1;
        var hugeMenuItems = Enumerable.Range(0, 50)
            .Select<int, int>(index => index)
            .ToList();

        tester
            .PumpWidget(new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DropdownButton<int?>(
                focusNode: focusNode,
                autofocus: true,
                onChanged: newValue =>
                {
                    setState(() =>
                    {
                        value = newValue;
                    });
                },
                value: value,
                itemHeight: null,
                items: hugeMenuItems.Select<int, DropdownMenuItem<int?>>(item =>
                {
                    return new DropdownMenuItem<int?>(
                        key: new ValueKey<int>(item),
                        value: item,
                        child: new Text(item.ToString(), key: new ValueKey<string>($"Text {item}")));
                }).ToList());
        })))));

        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu open animation
        Assert.Equal(1, value);
        Assert.True(Focus.Of(tester.Element(Find.ByKey(new ValueKey<int>(1)).Last)).HasPrimaryFocus);

        for (int i = 0; i < 41; ++i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.Tab); // Move to the next one.
            tester.PumpAndSettle(Ms(200)); // Wait for it to animate the menu.
        }
        tester.SendKeyEvent(LogicalKeyboardKey.Enter); // Select '42' and close the dropdown.
        tester.PumpAndSettle(TimeSpan.FromSeconds(1)); // Finish the menu close animation
        Assert.Equal(42, value);

        // Now make sure that "42" is focused when we re-open the dropdown.
        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu open animation
        Assert.Equal(42, value);
        Element element = tester.Element(Find.ByKey(new ValueKey<int>(42)).Last);
        FocusNode node = Focus.Of(element);
        Assert.True(node.HasFocus);
    }

    [Fact(DisplayName = "Having a focused element doesn't interrupt scroll when flung by touch")]
    public void HavingAFocusedElementDoesnTInterruptScrollWhenFlungByTouch()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);
        int? value = 1;
        var hugeMenuItems = Enumerable.Range(0, 100)
            .Select<int, int>(index => index)
            .ToList();

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new DropdownButton<int?>(
                    focusNode: focusNode,
                    autofocus: true,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    },
                    value: value,
                    itemHeight: null,
                    items: hugeMenuItems.Select<int, DropdownMenuItem<int?>>(item =>
                    {
                        return new DropdownMenuItem<int?>(
                            key: new ValueKey<int>(item),
                            value: item,
                            child: new Text(item.ToString(), key: new ValueKey<string>($"Text {item}")));
                    }).ToList());
            })))));

        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.PumpAndSettle();
        Assert.Equal(1, value);
        Assert.True(Focus.Of(tester.Element(Find.ByKey(new ValueKey<int>(1)).Last)).HasPrimaryFocus);

        // Move to an item very far down the menu.
        for (int i = 0; i < 90; ++i)
        {
            tester.SendKeyEvent(LogicalKeyboardKey.Tab); // Move to the next one.
            tester.PumpAndSettle(); // Wait for it to animate the menu.
        }
        Assert.True(Focus.Of(tester.Element(Find.ByKey(new ValueKey<int>(91)).Last)).HasPrimaryFocus);

        // Scroll back to the top using touch, and make sure we end up there.
        Finder menu = Find.ByWidgetPredicate(widget =>
        {
            return widget.GetType().Name.StartsWith("DropdownMenuPanel");
        });
        Rect menuRect = tester.GetRect(menu).Shift(tester.GetTopLeft(menu));
        for (int i = 0; i < 10; ++i)
        {
            tester.Fling(menu, new Offset(0.0, menuRect.Height), 10.0);
        }
        tester.PumpAndSettle();

        // Make sure that we made it to the top and something didn't stop the
        // scroll.
        Finds.NWidgets(Find.ByKey(new ValueKey<int>(1)), 2);
        Assert.Equal(
            Rect.FromLTRB(372.0, 104.0, 436.0, 152.0),
            tester.GetRect(Find.ByKey(new ValueKey<int>(1)).Last));

        // Scrolling to the top again has removed the one the focus was on from the
        // tree, causing it to lose focus.
        Assert.False(Focus.Of(tester.Element(Find.ByKey(
            new ValueKey<int>(91),
            skipOffstage: false).Last)).HasPrimaryFocus);
    }

    [Fact(DisplayName = "DropdownButton onTap callback can request focus")]
    public void DropdownButtonOnTapCallbackCanRequestFocus()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        focusNode.AddListener(() => { });
        AddTearDown(focusNode.Dispose);
        int? value = 1;
        var hugeMenuItems = Enumerable.Range(0, 100)
            .Select<int, int>(index => index)
            .ToList();

        tester
            .PumpWidget(new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DropdownButton<int?>(
                focusNode: focusNode,
                onChanged: newValue =>
                {
                    setState(() =>
                    {
                        value = newValue;
                    });
                },
                value: value,
                itemHeight: null,
                items: hugeMenuItems.Select<int, DropdownMenuItem<int?>>(item =>
                {
                    return new DropdownMenuItem<int?>(
                        key: new ValueKey<int>(item),
                        value: item,
                        child: new Text(item.ToString()));
                }).ToList());
        })))));

        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.False(focusNode.HasPrimaryFocus);

        tester.Tap(Find.Text("1"));
        tester.PumpAndSettle();

        // Close the dropdown menu.
        tester.TapAt(new Offset(1.0, 1.0));
        tester.PumpAndSettle();

        Assert.True(focusNode.HasPrimaryFocus);
    }

    [Fact(DisplayName = "DropdownButton changes selected item with arrow keys")]
    public void DropdownButtonChangesSelectedItemWithArrowKeys()
    {
        using FrameworkDartTester tester = CreateTester();
        var focusNode = new FocusNode(debugLabel: "DropdownButton");
        AddTearDown(focusNode.Dispose);
        string? value = "one";

        Widget BuildFrame()
        {
            return new MaterialApp(home: new Scaffold(
                body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new DropdownButton<string>(
                    focusNode: focusNode,
                    autofocus: true,
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            value = newValue;
                        });
                    },
                    value: value,
                    itemHeight: null,
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                    {
                        return new DropdownMenuItem<string>(
                            key: new ValueKey<string>(item),
                            value: item,
                            child: new Text(item, key: new ValueKey<string>($"{item}Text")));
                    }).ToList());
            }))));
        }

        tester.PumpWidget(BuildFrame());
        tester.Pump(); // Pump a frame for autofocus to take effect.
        Assert.True(focusNode.HasPrimaryFocus);

        tester.SendKeyEvent(LogicalKeyboardKey.Enter);
        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation
        Assert.Equal("one", value);

        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown); // Focus 'two'.
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowDown); // Focus 'three'.
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.ArrowUp); // Back to 'two'.
        tester.Pump();
        tester.SendKeyEvent(LogicalKeyboardKey.Enter); // Select 'two'.
        tester.Pump();

        tester.Pump();
        tester.Pump(TimeSpan.FromSeconds(1)); // finish the menu animation

        Assert.Equal("two", value);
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

        Widget Build() => BuildFrame(initialValue: value, onChanged: OnChanged, onTap: OnTap);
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
        tester.Tap(Find.Text("three", skipOffstage: false));
        tester.PumpAndSettle();

        Assert.Equal("three", value);
        Assert.Equal(2, dropdownButtonTapCounter); // Should update counter.

        // Tap dropdown menu item.
        tester.Tap(Find.Text("two").Last);
        tester.PumpAndSettle();

        Assert.Equal("two", value);
        Assert.Equal(2, dropdownButtonTapCounter); // Should not change.
    }

    [Fact(DisplayName = "DropdownMenuItem onTap callback is called when defined")]
    public void DropdownMenuItemOnTapCallbackIsCalledWhenDefined()
    {
        using FrameworkDartTester tester = CreateTester();
        string? value = "one";
        List<int> menuItemTapCounters = [0, 0, 0, 0];
        void OnChanged(string? newValue)
        {
            value = newValue;
        }

        List<Action> onTapCallbacks = [
            () =>
            {
                menuItemTapCounters[0] += 1;
            },
            () =>
            {
                menuItemTapCounters[1] += 1;
            },
            () =>
            {
                menuItemTapCounters[2] += 1;
            },
            () =>
            {
                menuItemTapCounters[3] += 1;
            }
        ];

        int currentIndex = -1;
        tester.PumpWidget(new TestApp(
            textDirection: TextDirection.Ltr,
            child: new Material.Material(child: new RepaintBoundary(child: new DropdownButton<string>(
                value: value,
                onChanged: OnChanged,
                items: MenuItems.Select<string, DropdownMenuItem<string>>(item =>
                {
                    currentIndex += 1;
                    return new DropdownMenuItem<string>(
                        value: item,
                        onTap: onTapCallbacks[currentIndex],
                        child: new Text(item));
                }).ToList())))));

        // Tap dropdown button.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();

        Assert.Equal("one", value);
        // Counters should still be zero.
        Assert.Equal(new List<int> { 0, 0, 0, 0 }, menuItemTapCounters);

        // Tap dropdown menu item.
        tester.Tap(Find.Text("three").Last);
        tester.PumpAndSettle();

        // Should update the counter for the third item (second index).
        Assert.Equal("three", value);
        Assert.Equal(new List<int> { 0, 0, 1, 0 }, menuItemTapCounters);

        // Tap dropdown button again.
        tester.Tap(Find.Text("three", skipOffstage: false));
        tester.PumpAndSettle();

        // Should not change.
        Assert.Equal("three", value);
        Assert.Equal(new List<int> { 0, 0, 1, 0 }, menuItemTapCounters);

        // Tap dropdown menu item.
        tester.Tap(Find.Text("two").Last);
        tester.PumpAndSettle();

        // Should update the counter for the second item (first index).
        Assert.Equal("two", value);
        Assert.Equal(new List<int> { 0, 1, 1, 0 }, menuItemTapCounters);

        // Tap dropdown button again.
        tester.Tap(Find.Text("two", skipOffstage: false));
        tester.PumpAndSettle();

        // Should not change.
        Assert.Equal("two", value);
        Assert.Equal(new List<int> { 0, 1, 1, 0 }, menuItemTapCounters);

        // Tap the already selected menu item
        tester.Tap(Find.Text("two").Last);
        tester.PumpAndSettle();

        // Should update the counter for the second item (first index), even
        // though it was already selected.
        Assert.Equal("two", value);
        Assert.Equal(new List<int> { 0, 2, 1, 0 }, menuItemTapCounters);
    }

    [Fact(DisplayName = "Does not crash when option is selected without waiting for opening animation to complete")]
    public void DoesNotCrashWhenOptionIsSelectedWithoutWaitingForOpeningAnimationToComplete()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for b/171846624.
        List<string> options = ["first", "second", "third"];
        string? value = options.First();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (
            _, setState) => new DropdownButton<string>(
            value: value,
            items: options.Select<string, DropdownMenuItem<string>>(s => new DropdownMenuItem<string>(
                value: s,
                child: new Text(s))).ToList(),
            onChanged: v =>
            {
                setState(() =>
                {
                    value = v;
                });
            })))));
        Finds.OneWidget(Find.Text("first").HitTestable());
        Finds.Nothing(Find.Text("second").HitTestable());
        Finds.Nothing(Find.Text("third").HitTestable());

        // Open dropdown.
        tester.Tap(Find.Text("first").HitTestable());
        tester.Pump();

        Finds.OneWidget(Find.Text("third").HitTestable());
        Finds.OneWidget(Find.Text("first").HitTestable());
        Finds.OneWidget(Find.Text("second").HitTestable());

        // Deliberately not waiting for opening animation to complete!
        // Select an option in dropdown.
        tester.Tap(Find.Text("third").HitTestable());
        tester.Pump();
        Finds.OneWidget(Find.Text("third").HitTestable());
        Finds.Nothing(Find.Text("first").HitTestable());
        Finds.Nothing(Find.Text("second").HitTestable());
    }

    [Fact(DisplayName = "Dropdown menu should persistently show a scrollbar if it is scrollable")]
    public void DropdownMenuShouldPersistentlyShowAScrollbarIfItIsScrollable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            initialValue: "0",
            items: Enumerable.Range(0, 10)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        tester.Tap(Find.Text("0"));
        tester.PumpAndSettle();

        ScrollController scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
        // The scrollbar shouldn't show if the list fits into the screen.
        Assert.Equal(0.0, scrollController.Position.MaxScrollExtent);
        PaintAssert.DoesNotPaint(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());

        tester.Tap(Find.Text("0").Last);
        tester.PumpAndSettle();
        tester.PumpWidget(BuildFrame(
            initialValue: "0",
            items: Enumerable.Range(0, 100)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        tester.Tap(Find.Text("0"));
        tester.PumpAndSettle();

        scrollController = PrimaryScrollController.Of(tester.Element(Find.ByType<ListView>()));
        // The scrollbar is shown when the list is longer than the height of the screen.
        Assert.True(scrollController.Position.MaxScrollExtent > 0);
        PaintAssert.Paints(Find.ByType<Scrollbar>(), PaintPattern.Paints.Rect());
    }

    [Fact(DisplayName = "Dropdown menu's maximum height should be influenced by DropdownButton.menuMaxHeight.")]
    public void DropdownMenuSMaximumHeightShouldBeInfluencedByDropdownButtonMenuMaxHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            initialValue: "0",
            items: Enumerable.Range(0, 64)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        tester.Tap(Find.Text("0"));
        tester.PumpAndSettle();

        Element element = tester.Element(Find.ByType<ListView>());
        double menuHeight = element.Size!.Value.Height;
        // The default maximum height should be one item height from the edge.
        // https://material.io/design/components/menus.html#usage
        double mediaHeight = MediaQuery.Of(element).Size.Height;
        double defaultMenuHeight = mediaHeight - (2 * WidgetConstants.MinInteractiveDimension);
        Assert.Equal(defaultMenuHeight, menuHeight);

        tester.Tap(Find.Text("0").Last);
        tester.PumpAndSettle();

        // Set menuMaxHeight which is less than defaultMenuHeight
        tester.PumpWidget(BuildFrame(
            initialValue: "0",
            items: Enumerable.Range(0, 64)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged,
            menuMaxHeight: 7 * WidgetConstants.MinInteractiveDimension));
        tester.Tap(Find.Text("0"));
        tester.PumpAndSettle();

        menuHeight = tester.Element(Find.ByType<ListView>()).Size!.Value.Height;

        Assert.False(menuHeight == defaultMenuHeight);
        Assert.Equal(WidgetConstants.MinInteractiveDimension * 7, menuHeight);

        tester.Tap(Find.Text("0").Last);
        tester.PumpAndSettle();

        // Set menuMaxHeight which is greater than defaultMenuHeight
        tester.PumpWidget(BuildFrame(
            initialValue: "0",
            items: Enumerable.Range(0, 64)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged,
            menuMaxHeight: mediaHeight));

        tester.Tap(Find.Text("0"));
        tester.PumpAndSettle();

        menuHeight = tester.Element(Find.ByType<ListView>()).Size!.Value.Height;
        Assert.Equal(defaultMenuHeight, menuHeight);
    }

    // Regression test for https://github.com/flutter/flutter/issues/89029
    [Fact(DisplayName = "menu position test with `menuMaxHeight`")]
    public void MenuPositionTestWithMenuMaxHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            initialValue: "6",
            items: Enumerable.Range(0, 64)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged,
            menuMaxHeight: 2 * WidgetConstants.MinInteractiveDimension));

        tester.Tap(Find.Text("6"));
        tester.PumpAndSettle();

        RenderBox menuBox = tester.RenderObject<RenderBox>(Find.ByType<ListView>());
        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        // The menu's bottom should align with the drop-button's bottom.
        Assert.Equal(
            buttonBox.LocalToGlobal(buttonBox.PaintBounds.BottomCenter).Dy,
            menuBox.LocalToGlobal(menuBox.PaintBounds.BottomCenter).Dy);
    }

    // Regression test for https://github.com/flutter/flutter/issues/76614
    [Fact(DisplayName = "Do not crash if used in very short screen")]
    public void DoNotCrashIfUsedInVeryShortScreen()
    {
        using FrameworkDartTester tester = CreateTester();
        // The default item height is 48.0 pixels and needs two items padding since
        // the menu requires empty space surrounding the menu. Finally, the constraint height
        // is 47.0 pixels for the menu rendering.
        tester.View.PhysicalSize = new Size(800.0, 48.0 * 3 - 1.0);
        tester.View.DevicePixelRatio = 1;

        string value = "foo";
        var itemKey = new UniqueKey();
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Center(child: new DropdownButton<string>(
                value: value,
                items: [new DropdownMenuItem<string>(key: itemKey, value: value, child: new Text(value))],
                onChanged: _ => { })))));

        tester.Tap(Find.Text(value));
        tester.PumpAndSettle();

        List<RenderBox> itemBoxes = tester.RenderObjectList<RenderBox>(Find.ByKey(itemKey)).ToList();
        Assert.Equal(364.0, itemBoxes[0].LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(47.5, itemBoxes[0].LocalToGlobal(Offset.Zero).Dy);

        Assert.Equal(364.0, itemBoxes[1].LocalToGlobal(Offset.Zero).Dx);
        Assert.Equal(47.5, itemBoxes[1].LocalToGlobal(Offset.Zero).Dy);

        PaintAssert.Paints(
            Find.Ancestor(of: Find.Text(value).Last, matching: Find.ByType<CustomPaint>()).At(2),
            PaintPattern.Paints
                .Save()
                .RRect()
                .RRect()
                .RRect()
                .RRect(
                    rrect: RRect.FromLTRBXY(0.0, 0.0, 112.0, 47.0, 2.0, 2.0),
                    color: MaterialColors.Grey[50],
                    hasMaskFilter: false));
    }

    [Fact(DisplayName = "Tapping a disabled item should not close DropdownButton")]
    public void TappingADisabledItemShouldNotCloseDropdownButton()
    {
        using FrameworkDartTester tester = CreateTester();
        string? value = "first";

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (
            _, setState) => new DropdownButton<string>(
            value: value,
            items: [
                new DropdownMenuItem<string>(enabled: false, child: new Text("disabled")),
                new DropdownMenuItem<string>(value: "first", child: new Text("first")),
                new DropdownMenuItem<string>(value: "second", child: new Text("second"))
            ],
            onChanged: newValue =>
            {
                setState(() =>
                {
                    value = newValue;
                });
            })))));

        // Open dropdown.
        tester.Tap(Find.Text("first").HitTestable());
        tester.PumpAndSettle();

        // Tap on a disabled item.
        tester.Tap(Find.Text("disabled").HitTestable());
        tester.PumpAndSettle();

        // The dropdown should still be open, i.e., there should be one widget with 'second' text.
        Finds.OneWidget(Find.Text("second").HitTestable());
    }

    [Fact(DisplayName = "Disabled item should not be focusable")]
    public void DisabledItemShouldNotBeFocusable()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownButton<string>(
            value: "enabled",
            onChanged: OnChanged,
            items: [
                new DropdownMenuItem<string>(enabled: false, child: new Text("disabled")),
                new DropdownMenuItem<string>(value: "enabled", child: new Text("enabled"))
            ]))));

        // Open dropdown.
        tester.Tap(Find.Text("enabled").HitTestable());
        tester.PumpAndSettle();

        // The `FocusNode` of [disabledItem] should be `null` as enabled is false.
        Element disabledItem = tester.Element(Find.Text("disabled").HitTestable());
        Assert.Null(Focus.MaybeOf(disabledItem));
    }

    [Fact(DisplayName = "alignment test")]
    public void AlignmentTest()
    {
        using FrameworkDartTester tester = CreateTester();
        Key buttonKey = new UniqueKey();
        Widget BuildFrame(AlignmentGeometry? buttonAlignment = null, AlignmentGeometry? menuAlignment = null)
        {
            return new MaterialApp(home: new Scaffold(body: new Center(child: new DropdownButton<string>(
                key: buttonKey,
                alignment: buttonAlignment ?? AlignmentDirectional.CenterStart,
                value: "enabled",
                onChanged: OnChanged,
                items: [
                    new DropdownMenuItem<string>(
                        alignment: buttonAlignment ?? AlignmentDirectional.CenterStart,
                        enabled: false,
                        child: new Text("disabled")),
                    new DropdownMenuItem<string>(
                        alignment: buttonAlignment ?? AlignmentDirectional.CenterStart,
                        value: "enabled",
                        child: new Text("enabled"))
                ]))));
        }

        tester.PumpWidget(BuildFrame());

        RenderBox buttonBox = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        RenderBox selectedItemBox = tester.RenderObject<RenderBox>(Find.Text("enabled"));
        // Default to center-start aligned.
        Assert.Equal(
            selectedItemBox.LocalToGlobal(new Offset(0.0, selectedItemBox.Size.Height / 2.0)),
            buttonBox.LocalToGlobal(new Offset(0.0, buttonBox.Size.Height / 2.0)));

        tester.PumpWidget(BuildFrame(
            buttonAlignment: AlignmentDirectional.Center,
            menuAlignment: AlignmentDirectional.Center));

        selectedItemBox = tester.RenderObject<RenderBox>(Find.Text("enabled"));
        // Should be center-center aligned, the icon size is 24.0 pixels.
        Near(
            selectedItemBox.LocalToGlobal(new Offset(
                selectedItemBox.Size.Width / 2.0,
                selectedItemBox.Size.Height / 2.0)),
            buttonBox.LocalToGlobal(new Offset((buttonBox.Size.Width - 24.0) / 2.0, buttonBox.Size.Height / 2.0)));

        // Open dropdown.
        tester.Tap(Find.Text("enabled").HitTestable());
        tester.PumpAndSettle();

        RenderBox selectedItemBoxInMenu = tester.RenderObjectList<RenderBox>(Find.Text("enabled")).ToList()[1];
        Finder menu = Find.ByWidgetPredicate(widget =>
        {
            return widget.GetType().Name.StartsWith("DropdownMenuPanel");
        });
        Rect menuRect = tester.GetRect(menu);
        Offset center = selectedItemBoxInMenu.LocalToGlobal(new Offset(
            selectedItemBoxInMenu.Size.Width / 2.0,
            selectedItemBoxInMenu.Size.Height / 2.0));

        Near(menuRect.TopCenter.Dx, center.Dx);
        Near(
            selectedItemBox.LocalToGlobal(new Offset(
                selectedItemBox.Size.Width / 2.0,
                selectedItemBox.Size.Height / 2.0)).Dy,
            center.Dy);
    }

    private FeedbackTester _feedback = null!;

    private void SetUp1()
    {
        _feedback = new FeedbackTester();
    }

    private void TearDown2()
    {
        _feedback.Dispose();
    }

    private static Widget FeedbackBoilerplate(bool? enableFeedback = null)
    {
        return new MaterialApp(home: new Material.Material(child: new DropdownButton<string>(
            value: "One",
            enableFeedback: enableFeedback,
            underline: new Container(height: 2, color: MaterialColors.DeepPurpleAccent),
            onChanged: _ => { },
            items: ((string[])["One", "Two"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList())));
    }

    [Fact(DisplayName = "Dropdown with enabled feedback")]
    public void DropdownWithEnabledFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedback = true;

        tester.PumpWidget(FeedbackBoilerplate(enableFeedback: enableFeedback));

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();
        tester.Tap(Find.WidgetWithText<InkWell>("One").Last);
        tester.PumpAndSettle();
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "Dropdown with disabled feedback")]
    public void DropdownWithDisabledFeedback()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        bool enableFeedback = false;

        tester.PumpWidget(FeedbackBoilerplate(enableFeedback: enableFeedback));

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();
        tester.Tap(Find.WidgetWithText<InkWell>("One").Last);
        tester.PumpAndSettle();
        Assert.Equal(0, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [Fact(DisplayName = "Dropdown with enabled feedback by default")]
    public void DropdownWithEnabledFeedbackByDefault()
    {
        SetUp1();
        AddTearDown(TearDown2);
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(FeedbackBoilerplate());

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();
        tester.Tap(Find.WidgetWithText<InkWell>("Two").Last);
        tester.PumpAndSettle();
        Assert.Equal(1, _feedback.ClickSoundCount);
        Assert.Equal(0, _feedback.HapticCount);
    }

    [DebugOnlyFact(DisplayName = "DropdownMenuItem has expected default mouse cursor on hover")]
    public void DropdownMenuItemHasExpectedDefaultMouseCursorOnHover()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuKey = new ValueKey<string>("testDropdownMenuButton");
        var itemKey = new ValueKey<string>("testDropdownMenuItem");
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DropdownButton<string>(
            key: menuKey,
            onChanged: _ => { },
            items: [
                new DropdownMenuItem<string>(
                    key: itemKey,
                    value: "testDropdownMenuItem",
                    child: new Text("TestDropdownMenuItem"))
            ]))));

        // Open DropdownButton.
        tester.Tap(Find.ByKey(menuKey));
        tester.Pump();

        // Find DropdownMenuItem.
        Finder menuItemFinder = Find.ByKey(itemKey);
        Offset onMenuItem = tester.GetCenter(menuItemFinder);
        Offset offMenuItem = tester.GetBottomRight(menuItemFinder) + new Offset(1, 1);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);

        gesture.AddPointer(location: onMenuItem);
        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(offMenuItem);

        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [DebugOnlyFact(DisplayName = "DropdownButton changes mouse cursor when hovered as expected")]
    public void DropdownButtonChangesMouseCursorWhenHoveredAsExpected()
    {
        using FrameworkDartTester tester = CreateTester();
        var key = new ValueKey<string>("testDropdownButton");
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DropdownButton<string>(
            key: key,
            onChanged: _ => { },
            items: ((string[])["One", "Two", "Three", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList()))));

        Finder dropdownButtonFinder = Find.ByKey(key);
        Offset onDropdownButton = tester.GetCenter(dropdownButtonFinder);
        Offset offDropdownButton = tester.GetBottomRight(dropdownButtonFinder) + new Offset(1, 1);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);

        gesture.AddPointer(location: onDropdownButton);

        tester.Pump();

        Assert.Equal(
            false ? SystemMouseCursors.Click : SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        gesture.MoveTo(offDropdownButton);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));

        // Test that mouse cursor doesn't change when button is disabled
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DropdownButton<string>(
            key: key,
            onChanged: null,
            items: ((string[])["One", "Two", "Three", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList()))));

        gesture.MoveTo(onDropdownButton);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
        gesture.MoveTo(offDropdownButton);
        Assert.Equal(
            SystemMouseCursors.Basic,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [DebugOnlyFact(DisplayName = "DropdownButton has expected mouse cursor when explicitly configured")]
    public void DropdownButtonHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuKey = new ValueKey<string>("testDropdownButton");
        var itemKey = new ValueKey<string>("testDropdownMenuItem");
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DropdownButton<string>(
            key: menuKey,
            mouseCursor: SystemMouseCursors.Cell,
            dropdownMenuItemMouseCursor: SystemMouseCursors.Grab,
            onChanged: _ => { },
            items: [new DropdownMenuItem<string>(key: itemKey, value: "One", child: new Text("One"))]))));

        Finder dropdownButtonFinder = Find.ByKey(menuKey);
        Offset onDropdownButton = tester.GetCenter(dropdownButtonFinder);
        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);

        gesture.AddPointer(location: onDropdownButton);
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Cell,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [DebugOnlyFact(DisplayName = "DropdownMenuItem has expected mouse cursor when explicitly configured")]
    public void DropdownMenuItemHasExpectedMouseCursorWhenExplicitlyConfigured()
    {
        using FrameworkDartTester tester = CreateTester();
        var menuKey = new ValueKey<string>("testDropdownButton");
        var itemKey = new ValueKey<string>("testDropdownMenuItem");
        tester.PumpWidget(new MaterialApp(home: new Material.Material(child: new DropdownButton<string>(
            key: menuKey,
            dropdownMenuItemMouseCursor: SystemMouseCursors.Grab,
            onChanged: _ => { },
            items: [new DropdownMenuItem<string>(key: itemKey, value: "One", child: new Text("One"))]))));

        TestGesture gesture = tester.CreateGesture(kind: PointerDeviceKind.Mouse);

        // Open DropdownButton.
        tester.Tap(Find.ByKey(menuKey));
        tester.PumpAndSettle();

        // Find DropdownMenuItem.
        Finder menuItemFinder = Find.ByKey(itemKey);
        Offset onMenuItem = tester.GetCenter(menuItemFinder);

        gesture.AddPointer(location: onMenuItem);
        tester.Pump();

        Assert.Equal(
            SystemMouseCursors.Grab,
            RendererBinding.Instance.MouseTracker.DebugDeviceActiveCursor(1));
    }

    [Theory(DisplayName = "Conflicting scrollbars are not applied by ScrollBehavior to Dropdown")]
    [MemberData(nameof(TargetPlatformVariant.AllData), MemberType = typeof(TargetPlatformVariant))]
    public void ConflictingScrollbarsAreNotAppliedByScrollBehaviorToDropdown(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/83819
        // Open the dropdown menu
        Key buttonKey = new UniqueKey();
        tester.PumpWidget(BuildFrame(
            buttonKey: buttonKey,
            initialValue: null,
            items: Enumerable.Range(0, 100)
                .Select<int, string>(index => index.ToString())
                .ToList(),
            onChanged: OnChanged));
        tester.Tap(Find.ByKey(buttonKey));
        tester.Pump();
        tester.PumpAndSettle(); // finish the menu animation

        // The inherited ScrollBehavior should not apply Scrollbars since they are
        // already built in to the widget. For iOS platform, ScrollBar directly returns
        // CupertinoScrollbar
        if (PlatformDefaults.DebugTargetPlatformOverride == TargetPlatform.IOS)
        {
            Finds.OneWidget(Find.ByType<CupertinoScrollbar>());
        }
        else
        {
            Finds.Nothing(Find.ByType<CupertinoScrollbar>());
        }
        Finds.OneWidget(Find.ByType<Scrollbar>());
        Finds.Nothing(Find.ByType<RawScrollbar>());
    }

    [Fact(DisplayName = "borderRadius property works properly")]
    public void BorderRadiusPropertyWorksProperly()
    {
        using FrameworkDartTester tester = CreateTester();
        double radius = 20.0;

        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Scaffold(body: new Center(child: new DropdownButton<string>(
                borderRadius: BorderRadius.All(Radius.Circular(radius)),
                value: "One",
                items: ((string[])["One", "Two", "Three", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
                {
                    return new DropdownMenuItem<string>(value: value, child: new Text(value));
                }).ToList(),
                onChanged: _ => { })))));

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.Ancestor(of: Find.Text("One").Last, matching: Find.ByType<CustomPaint>()).At(2),
            PaintPattern.Paints
                .Save()
                .RRect()
                .RRect()
                .RRect()
                .RRect(rrect: RRect.FromLTRBXY(0.0, 0.0, 144.0, 208.0, radius, radius)));
    }

    // Regression test for https://github.com/flutter/flutter/issues/88574
    [Fact(DisplayName = "specifying itemHeight affects popup menu items' height")]
    public void SpecifyingItemHeightAffectsPopupMenuItemsHeight()
    {
        using FrameworkDartTester tester = CreateTester();
        string value = "One";
        double itemHeight = 80;
        List<DropdownMenuItem<string>> menuItems = ((string[])[
            value,
            "Two",
            "Free",
            "Four"
        ]).Select<string, DropdownMenuItem<string>>(value =>
        {
            return new DropdownMenuItem<string>(value: value, child: new Text(value));
        }).ToList();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new DropdownButton<string>(
            value: value,
            itemHeight: itemHeight,
            onChanged: _ => { },
            items: menuItems)))));

        tester.Tap(Find.Text(value));
        tester.PumpAndSettle();

        foreach (var item in menuItems)
        {
            IEnumerable<Element> elements = tester.ElementList(Find.ByWidget(item));
            foreach (var element in elements)
            {
                Assert.Equal(itemHeight, element.Size!.Value.Height);
            }
        }
    }

    // Regression test for https://github.com/flutter/flutter/issues/92438
    [Fact(DisplayName = "Do not throw due to the double precision")]
    public void DoNotThrowDueToTheDoublePrecision()
    {
        using FrameworkDartTester tester = CreateTester();
        string value = "One";
        double itemHeight = 77.701;
        List<DropdownMenuItem<string>> menuItems = ((string[])[
            value,
            "Two",
            "Free"
        ]).Select<string, DropdownMenuItem<string>>(value =>
        {
            return new DropdownMenuItem<string>(value: value, child: new Text(value));
        }).ToList();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: new DropdownButton<string>(
            value: value,
            itemHeight: itemHeight,
            onChanged: _ => { },
            items: menuItems)))));

        tester.Tap(Find.Text(value));
        tester.PumpAndSettle();

        Assert.Null(tester.TakeException());
    }

    [Fact(DisplayName = "BorderRadius property works properly for DropdownButtonFormField")]
    public void BorderRadiusPropertyWorksProperlyForDropdownButtonFormField()
    {
        using FrameworkDartTester tester = CreateTester();
        double radius = 20.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(
            child: new DropdownButtonFormField<string>(
            borderRadius: BorderRadius.All(Radius.Circular(radius)),
            initialValue: "One",
            items: ((string[])["One", "Two", "Three", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: _ => { })))));

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();

        PaintAssert.Paints(
            Find.Ancestor(of: Find.Text("One").Last, matching: Find.ByType<CustomPaint>()).At(2),
            PaintPattern.Paints
                .Save()
                .RRect()
                .RRect()
                .RRect()
                .RRect(rrect: RRect.FromLTRBXY(0.0, 0.0, 800.0, 208.0, radius, radius)));
    }

    [Fact(DisplayName = "DropdownButton hint alignment")]
    public void DropdownButtonHintAlignment()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = "hint";

        // AlignmentDirectional.centerStart (default)
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.CenterStart, isExpanded: false));
        Assert.Equal(348.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topStart
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.TopStart, isExpanded: false));
        Assert.Equal(348.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomStart
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.BottomStart, isExpanded: false));
        Assert.Equal(348.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(350.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.center
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.Center, isExpanded: false));
        Assert.Equal(388.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(300.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topEnd
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.TopEnd, isExpanded: false));
        Assert.Equal(428.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.centerEnd
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.CenterEnd, isExpanded: false));
        Assert.Equal(428.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomEnd
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.BottomEnd, isExpanded: false));
        Assert.Equal(428.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(334.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);

        // DropdownButton with `isExpanded: true`
        // AlignmentDirectional.centerStart (default)
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.CenterStart, isExpanded: true));
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topStart
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.TopStart, isExpanded: true));
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomStart
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.BottomStart, isExpanded: true));
        Assert.Equal(0.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(350.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.center
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.Center, isExpanded: true));
        Assert.Equal(388.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(300.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topEnd
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.TopEnd, isExpanded: true));
        Assert.Equal(776.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.centerEnd
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.CenterEnd, isExpanded: true));
        Assert.Equal(776.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomEnd
        tester.PumpWidget(BuildDropdownWithHint(alignment: AlignmentDirectional.BottomEnd, isExpanded: true));
        Assert.Equal(776.0, tester.GetBottomRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(350.0, tester.GetBottomRight(Find.Text(hintText, skipOffstage: false)).Dy);
    }

    [Fact(DisplayName = "DropdownButton hint alignment with selectedItemBuilder")]
    public void DropdownButtonHintAlignmentWithSelectedItemBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        string hintText = "hint";

        // AlignmentDirectional.centerStart (default)
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.CenterStart,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(348.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topStart
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.TopStart,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(348.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomStart
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.BottomStart,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(348.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(350.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.center
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.Center,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(388.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(300.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topEnd
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.TopEnd,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(428.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.centerEnd
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.CenterEnd,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(428.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomEnd
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.BottomEnd,
            isExpanded: false,
            enableSelectedItemBuilder: true));
        Assert.Equal(428.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(334.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);

        // DropdownButton with `isExpanded: true`
        // AlignmentDirectional.centerStart (default)
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.CenterStart,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topStart
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.TopStart,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(0.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomStart
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.BottomStart,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(0.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(350.0, tester.GetBottomLeft(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.center
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.Center,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(388.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(300.0, tester.GetCenter(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.topEnd
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.TopEnd,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(776.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(250.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.centerEnd
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.CenterEnd,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(776.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(292.0, tester.GetTopRight(Find.Text(hintText, skipOffstage: false)).Dy);
        // AlignmentDirectional.bottomEnd
        tester.PumpWidget(BuildDropdownWithHint(
            alignment: AlignmentDirectional.BottomEnd,
            isExpanded: true,
            enableSelectedItemBuilder: true));
        Assert.Equal(776.0, tester.GetBottomRight(Find.Text(hintText, skipOffstage: false)).Dx);
        Assert.Equal(350.0, tester.GetBottomRight(Find.Text(hintText, skipOffstage: false)).Dy);
    }

    private static readonly string DecorationHintText = "Decoration Hint text";

    private static readonly string HintText = "Hint text";

    private static readonly string DisabledHintText = "Disabled Hint text";

    [Fact(DisplayName = "is the fallback value for DropdownButtonFormField.hint")]
    public void IsTheFallbackValueForDropdownButtonFormFieldHint()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            isFormField: true,
            onChanged: _ => { },
            decoration: new InputDecoration(hintText: DecorationHintText)));

        Finds.OneWidget(Find.Text(DecorationHintText, skipOffstage: false));
    }

    [Fact(DisplayName = "does not override DropdownButtonFormField.hint")]
    public void DoesNotOverrideDropdownButtonFormFieldHint()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(BuildFrame(
            hint: new Text(HintText),
            isFormField: true,
            onChanged: _ => { },
            decoration: new InputDecoration(hintText: DecorationHintText)));

        Finds.OneWidget(Find.Text(HintText, skipOffstage: false));
        Finds.Nothing(Find.Text(DecorationHintText, skipOffstage: false));
    }

    [Fact(DisplayName = "is the fallback value for DropdownButtonFormField.disabledHint")]
    public void IsTheFallbackValueForDropdownButtonFormFieldDisabledHint()
    {
        using FrameworkDartTester tester = CreateTester();
        // The Dropdown is disabled because onChanged is not defined.
        tester.PumpWidget(BuildFrame(
            isFormField: true,
            decoration: new InputDecoration(hintText: DecorationHintText)));

        Finds.OneWidget(Find.Text(DecorationHintText, skipOffstage: false));
    }

    [Fact(DisplayName = "does not override DropdownButtonFormField.disabledHint")]
    public void DoesNotOverrideDropdownButtonFormFieldDisabledHint()
    {
        using FrameworkDartTester tester = CreateTester();
        // The Dropdown is disabled because onChanged is not defined.
        tester.PumpWidget(BuildFrame(
            disabledHint: new Text(DisabledHintText),
            isFormField: true,
            decoration: new InputDecoration(hintText: DecorationHintText)));

        Finds.OneWidget(Find.Text(DisabledHintText, skipOffstage: false));
        Finds.Nothing(Find.Text(DecorationHintText, skipOffstage: false));
    }

    [Fact(DisplayName = "is not used for disabledHint if DropdownButtonFormField.hint is provided")]
    public void IsNotUsedForDisabledHintIfDropdownButtonFormFieldHintIsProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        // The Dropdown is disabled because onChanged is not defined.
        tester.PumpWidget(BuildFrame(
            hint: new Text(HintText),
            isFormField: true,
            decoration: new InputDecoration(hintText: DecorationHintText)));

        Finds.OneWidget(Find.Text(HintText, skipOffstage: false));
        Finds.Nothing(Find.Text(DecorationHintText, skipOffstage: false));
    }

    [Fact(DisplayName = "BorderRadius property clips dropdown menu")]
    public void BorderRadiusPropertyClipsDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        double radius = 20.0;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(
            child: new DropdownButtonFormField<string>(
            borderRadius: BorderRadius.All(Radius.Circular(radius)),
            initialValue: "One",
            items: ((string[])["One", "Two", "Three", "Four"]).Select<string, DropdownMenuItem<string>>(value =>
            {
                return new DropdownMenuItem<string>(value: value, child: new Text(value));
            }).ToList(),
            onChanged: _ => { })))));

        tester.Tap(Find.Text("One"));
        tester.PumpAndSettle();

        RenderClipRRect renderClip = tester.AllRenderObjects.OfType<RenderClipRRect>().First();
        Assert.Equal(BorderRadius.All(Radius.Circular(radius)), renderClip.BorderRadius);
    }

    [Fact(DisplayName = "Size of DropdownButton with padding")]
    public void SizeOfDropdownButtonWithPadding()
    {
        using FrameworkDartTester tester = CreateTester();
        double padVertical = 5;
        double padHorizontal = 10;
        Key buttonKey = new UniqueKey();
        EdgeInsets? padding = null;

        Widget Build() => BuildFrame(buttonKey: buttonKey, onChanged: OnChanged, padding: padding);

        tester.PumpWidget(Build());
        RenderBox buttonBoxNoPadding = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBoxNoPadding.Attached);
        var noPaddingSize = Size.Copy(buttonBoxNoPadding.Size);

        padding = EdgeInsets.Symmetric(vertical: padVertical, horizontal: padHorizontal);
        tester.PumpWidget(Build());
        RenderBox buttonBoxPadded = tester.RenderObject<RenderBox>(Find.ByKey(buttonKey));
        Assert.True(buttonBoxPadded.Attached);
        var paddedSize = Size.Copy(buttonBoxPadded.Size);

        // dropdowns with padding should be that much larger than with no padding
        Assert.Equal(paddedSize.Height - padVertical * 2, noPaddingSize.Height);
        Assert.Equal(paddedSize.Width - padHorizontal * 2, noPaddingSize.Width);
    }

    [Fact(DisplayName = "Dropdown closes when barrier is tapped by default")]
    public void DropdownClosesWhenBarrierIsTappedByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownButton<string>(
            value: "first",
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

    [Fact(DisplayName = "Dropdown does not close when barrier dismissible set to false")]
    public void DropdownDoesNotCloseWhenBarrierDismissibleSetToFalse()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownButton<string>(
            value: "first",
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

    // This is a regression test for https://github.com/flutter/flutter/issues/70294.
    [Theory(DisplayName = "The previous selected item should be highlighted when reopening dropdown on mobile")]
    [MemberData(nameof(TargetPlatformVariant.MobileData), MemberType = typeof(TargetPlatformVariant))]
    public void ThePreviousSelectedItemShouldBeHighlightedWhenReopeningDropdownOnMobile(TargetPlatform platform)
    {
        using IDisposable platformScope = TargetPlatformVariant.Override(platform);
        using FrameworkDartTester tester = CreateTester();
        Color selectedColor = MaterialColors.Black.WithValues(alpha: 0.12);
        string currentValue = "one";
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(focusColor: selectedColor),
            home: new Scaffold(body: new Center(child: new StatefulBuilder(builder: (_, setState) =>
            {
                return new DropdownButton<string>(
                    value: currentValue,
                    items: MenuItems.Select<string, DropdownMenuItem<string>>(item => new DropdownMenuItem<string>(
                        value: item,
                        child: new Text(item))).ToList(),
                    onChanged: newValue =>
                    {
                        setState(() =>
                        {
                            currentValue = newValue!;
                        });
                    });
            })))));

        // Make sure the current value of dropdown is the first one of items list menuItems.
        Finds.OneWidget(Find.Text("one"));

        // Tap to open the dropdown.
        tester.Tap(Find.Text("one"));
        tester.PumpAndSettle();

        // Select the second item from the dropdown list.
        tester.Tap(Find.Text("two"));
        tester.PumpAndSettle();

        // Make sure the current item of dropdown is the second item of items list menuItems.
        Finds.OneWidget(Find.Text("two"));

        // Tap to reopen the dropdown.
        tester.Tap(Find.Text("two"));
        tester.PumpAndSettle();

        // Make sure the current selected item is highlighted with selectedColor.
        Ink selectedItemInk = tester.Widget<Ink>(Find.Ancestor(
            of: Find.Text("two"),
            matching: Find.ByType<Ink>()).First);
        var decoration = ((BoxDecoration)selectedItemInk.Decoration!);
        Assert.Equal(selectedColor, decoration.Color);
    }

    [Fact(DisplayName =
        "DropdownButtonFormField deprecated \"value\" parameter can still be used to set the initial value")]
    public void DropdownButtonFormFieldDeprecatedValueParameterCanStillBeUsedToSetTheInitialValue()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<string>>(null);
        tester.PumpWidget(new StatefulBuilder(builder: (_, _) =>
        {
            return new MaterialApp(home: new Material.Material(child: new DropdownButtonFormField<string>(
                key: fieldKey,
                value: "one",
                hint: new Text("Select Value"),
                items: MenuItems.Select<string, DropdownMenuItem<string>>(val =>
                {
                    return new DropdownMenuItem<string>(value: val, child: new Text(val));
                }).ToList(),
                onChanged: _ => { })));
        }));
        Assert.Equal("one", fieldKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "DropdownButton does not crash at zero area")]
    public void DropdownButtonDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new DropdownButton<string>(
            value: "a",
            onChanged: _ => { },
            items: [new DropdownMenuItem<string>(value: "a", child: new Text("a"))]))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DropdownButton<string>>()));
    }

    [Fact(DisplayName = "DropdownButtonFormField does not crash at zero area")]
    public void DropdownButtonFormFieldDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new DropdownButtonFormField<string>(
            onChanged: _ => { },
            items: [new DropdownMenuItem<string>(value: "a", child: new Text("a"))]))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DropdownButtonFormField<string>>()));
    }

    [Fact(DisplayName = "DropdownMenuItem does not crash at zero area")]
    public void DropdownMenuItemDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new DropdownMenuItem<string>(
            value: "a",
            child: new Text("a")))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DropdownMenuItem<string>>()));
    }

    [Fact(DisplayName = "DropdownButtonFormField can inherit from local InputDecorationThemeData")]
    public void DropdownButtonFormFieldCanInheritFromLocalInputDecorationThemeData()
    {
        using FrameworkDartTester tester = CreateTester();
        string labelText = "Label";
        Color labelColor = MaterialColors.Green;
        var decoration = new InputDecoration(labelText: labelText);
        var decorationTheme = new InputDecorationThemeData(labelStyle: new TextStyle(Color: labelColor));

        tester.PumpWidget(BuildFrame(
            isFormField: true,
            decoration: decoration,
            onChanged: _ => { },
            localInputDecorationTheme: decorationTheme));

        TextStyle labelStyle = DefaultTextStyle.Of(tester.FirstElement(Find.Text(labelText))).Style;
        Assert.Equal(labelColor, labelStyle.Color);
    }

    [DebugOnlyFact(DisplayName = "DropdownButton selectedItemBuilder length must match items length")]
    public void DropdownButtonSelectedItemBuilderLengthMustMatchItemsLength()
    {
        using FrameworkDartTester tester = CreateTester();
        // Regression test for https://github.com/flutter/flutter/issues/92773
        List<DropdownMenuItem<string>> items = ((string[])[
            "a",
            "b"
        ]).Select<string, DropdownMenuItem<string>>(value => new DropdownMenuItem<string>(
            value: value,
            child: new Text(value))).ToList();

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Center(child: SizedBox.Shrink(
            child: new DropdownButtonFormField<string>(
            onChanged: _ => { },
            items: items,
            selectedItemBuilder: _ =>
            {
                return [new Text("a")];
            }))))));

        Assert.Equal(
            "The selectedItemBuilder must return a list of widgets with the same length as the items list.\n"
                + "Currently, selectedItemBuilder returns a list of length 1, but items has length 2.",
            (((AssertionError)tester.TakeException()!)).Message);
    }

    [DebugOnlyFact(DisplayName =
        "DropdownButtonFormField asserts when both errorBuilder and decoration.errorText are provided")]
    public void DropdownButtonFormFieldAssertsWhenBothErrorBuilderAndDecorationErrorTextAreProvided()
    {
        using FrameworkDartTester tester = CreateTester();
        Assert.Throws<AssertionError>(() => new DropdownButtonFormField<string>(
            items: [],
            onChanged: _ => { },
            decoration: new InputDecoration(errorText: "Decoration error"),
            errorBuilder: (_, errorText) =>
            {
                return new Text(errorText);
            }));
    }

    private static readonly List<string> MenuItems = ["one", "two", "three", "four"];

    private static void OnChanged<T>(T _)
    {
    }

    private static readonly Type DropdownButtonType = new DropdownButton<string>(
        onChanged: _ => { },
        items: []).GetType();

    private static Finder IconRichText(Key iconKey)
    {
        return Find.Descendant(of: Find.ByKey(iconKey), matching: Find.ByType<RichText>());
    }

    private static Widget BuildDropdown(
        bool isFormField,
        Key? buttonKey = null,
        string? initialValue = "two",
        Action<string?>? onChanged = null,
        Action? onTap = null,
        Widget? icon = null,
        Color? iconDisabledColor = null,
        Color? iconEnabledColor = null,
        double iconSize = 24.0,
        bool isDense = false,
        bool isExpanded = false,
        Widget? hint = null,
        Widget? disabledHint = null,
        Widget? underline = null,
        List<string>? items = null,
        DropdownButtonBuilder? selectedItemBuilder = null,
        double? itemHeight = WidgetConstants.MinInteractiveDimension,
        double? menuWidth = null,
        AlignmentDirectional? alignment = null,
        TextDirection textDirection = TextDirection.Ltr,
        Size? mediaSize = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Color? focusColor = null,
        Color? dropdownColor = null,
        double? menuMaxHeight = null,
        EdgeInsetsGeometry? padding = null,
        InputDecoration? decoration = null)
    {
        AlignmentDirectional alignmentValue = alignment ?? AlignmentDirectional.CenterStart;
        List<DropdownMenuItem<string>>? listItems = items?.Select<string, DropdownMenuItem<string>>(item =>
        {
            return new DropdownMenuItem<string>(
                key: new ValueKey<string>(item),
                value: item,
                child: new Text(item, key: new ValueKey<string>($"{item}Text")));
        }).ToList();

        if (isFormField)
        {
            return new Form(child: new DropdownButtonFormField<string>(
                key: buttonKey,
                initialValue: initialValue,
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
                focusNode: focusNode,
                autofocus: autofocus,
                focusColor: focusColor,
                dropdownColor: dropdownColor,
                items: listItems,
                selectedItemBuilder: selectedItemBuilder,
                itemHeight: itemHeight,
                alignment: alignmentValue,
                menuMaxHeight: menuMaxHeight,
                padding: padding,
                decoration: decoration));
        }
        return new DropdownButton<string>(
            key: buttonKey,
            value: initialValue,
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
            underline: underline,
            focusNode: focusNode,
            autofocus: autofocus,
            focusColor: focusColor,
            dropdownColor: dropdownColor,
            items: listItems,
            selectedItemBuilder: selectedItemBuilder,
            itemHeight: itemHeight,
            menuWidth: menuWidth,
            alignment: alignmentValue,
            menuMaxHeight: menuMaxHeight,
            padding: padding);
    }

    private static Widget BuildFrame(
        Key? buttonKey = null,
        string? initialValue = "two",
        Action<string?>? onChanged = null,
        Action? onTap = null,
        Widget? icon = null,
        Color? iconDisabledColor = null,
        Color? iconEnabledColor = null,
        double iconSize = 24.0,
        bool isDense = false,
        bool isExpanded = false,
        Widget? hint = null,
        Widget? disabledHint = null,
        Widget? underline = null,
        List<string>? items = null,
        bool nullItems = false,
        DropdownButtonBuilder? selectedItemBuilder = null,
        double? itemHeight = WidgetConstants.MinInteractiveDimension,
        double? menuWidth = null,
        AlignmentDirectional? alignment = null,
        TextDirection textDirection = TextDirection.Ltr,
        Size? mediaSize = null,
        FocusNode? focusNode = null,
        bool autofocus = false,
        Color? focusColor = null,
        Color? dropdownColor = null,
        bool isFormField = false,
        double? menuMaxHeight = null,
        EdgeInsetsGeometry? padding = null,
        Alignment? dropdownAlignment = null,
        bool? useMaterial3 = null,
        InputDecoration? decoration = null,
        InputDecorationThemeData? localInputDecorationTheme = null)
    {
        List<string>? itemsValue = nullItems ? null : items ?? MenuItems;
        AlignmentDirectional alignmentValue = alignment ?? AlignmentDirectional.CenterStart;
        Alignment dropdownAlignmentValue = dropdownAlignment ?? Alignment.Center;
        return new Theme(
            data: new ThemeData(useMaterial3: useMaterial3),
            child: new TestApp(
                textDirection: textDirection,
                mediaSize: mediaSize,
                child: new Material.Material(child: new Align(
                    alignment: dropdownAlignmentValue,
                    child: new RepaintBoundary(child: new InputDecorationTheme(
                        data: localInputDecorationTheme,
                        child: BuildDropdown(
                            isFormField: isFormField,
                            buttonKey: buttonKey,
                            initialValue: initialValue,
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
                            underline: underline,
                            focusNode: focusNode,
                            autofocus: autofocus,
                            focusColor: focusColor,
                            dropdownColor: dropdownColor,
                            items: itemsValue,
                            selectedItemBuilder: selectedItemBuilder,
                            itemHeight: itemHeight,
                            menuWidth: menuWidth,
                            alignment: alignmentValue,
                            menuMaxHeight: menuMaxHeight,
                            padding: padding,
                            decoration: decoration)))))));
    }

    private static Widget BuildDropdownWithHint(
        AlignmentDirectional alignment,
        bool isExpanded,
        bool enableSelectedItemBuilder = false)
    {
        return BuildFrame(
            useMaterial3: false,
            mediaSize: new Size(800, 600),
            itemHeight: 100.0,
            alignment: alignment,
            isExpanded: isExpanded,
            selectedItemBuilder: enableSelectedItemBuilder
                ? _ =>
                {
                    return MenuItems.Select<string, Widget>(item =>
                    {
                        return new ColoredBox(color: new Color(0xff00ff00), child: new Text(item));
                    }).ToList();
                }
                : null,
            hint: new Text("hint"));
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

    private sealed class TestAppState : State<TestApp>
    {
        public override Widget Build(BuildContext context)
        {
            return new Localizations(
                locale: new Locale("en", "US"),
                delegates: [DefaultWidgetsLocalizations.Delegate, DefaultMaterialLocalizations.Delegate],
                child: new MediaQuery(
                    data: MediaQueryData.FromView(View.Of(context)).CopyWith(size: Widget.MediaSize),
                    child: new Directionality(
                        textDirection: Widget.TextDirection,
                        child: new Navigator(onGenerateRoute: settings =>
                        {
                            Assert.True(settings.Name == "/");
                            return new MaterialPageRoute<object?>(settings: settings, builder: _ => Widget.Child);
                        }))));
        }
    }

    private static void CheckSelectedItemTextGeometry(FrameworkDartTester tester, string value)
    {
        List<RenderBox> boxes = tester.RenderObjectList<RenderBox>(
            Find.ByKey(new ValueKey<string>($"{value}Text"))).ToList();
        Assert.Equal(2, boxes.Count);
        RenderBox box0 = boxes[0];
        RenderBox box1 = boxes[1];
        Assert.Equal(box1.LocalToGlobal(Offset.Zero), box0.LocalToGlobal(Offset.Zero));
        Assert.Equal(box1.Size, box0.Size);
    }

    private static Rect GetMenuRect(FrameworkDartTester tester)
    {
        Rect menuRect = default;
        tester.Element(Find.ByType<ListView>()).VisitAncestorElements(element =>
        {
            if (element.Widget.GetType().Name.StartsWith("DropdownMenuPanel"))
            {
                var box = ((RenderBox)element.FindRenderObject()!);
                menuRect = box.LocalToGlobal(Offset.Zero) & box.Size;
                return false;
            }
            return true;
        });
        return menuRect;
    }

    private static void CheckDropdownColor(FrameworkDartTester tester, Color? color = null, bool isFormField = false)
    {
        string text = "foo";
        tester.PumpWidget(new MaterialApp(
            theme: new ThemeData(useMaterial3: false),
            home: new Material.Material(child: isFormField
                ? new Form(child: new DropdownButtonFormField<string>(
                    dropdownColor: color,
                    initialValue: text,
                    items: [new DropdownMenuItem<string>(value: text, child: new Text(text))],
                    onChanged: _ => { }))
                : new DropdownButton<string>(
                    dropdownColor: color,
                    value: text,
                    items: [new DropdownMenuItem<string>(value: text, child: new Text(text))],
                    onChanged: _ => { }))));
        tester.Tap(Find.Text(text));
        tester.Pump();

        PaintAssert.Paints(
            Find.Ancestor(of: Find.Text(text).Last, matching: Find.ByType<CustomPaint>()).At(2),
            PaintPattern.Paints
                .Save()
                .RRect()
                .RRect()
                .RRect()
                .RRect(color: color ?? MaterialColors.Grey[50], hasMaskFilter: false));
    }
}
