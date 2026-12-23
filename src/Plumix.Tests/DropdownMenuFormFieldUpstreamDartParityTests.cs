using System.Text.RegularExpressions;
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

// Dart parity source: material_ui/test/dropdown_menu_form_field_test.dart (material_ui 1.11.1)

[Collection(SchedulerTestCollection.Name)]
public sealed class DropdownMenuFormFieldUpstreamDartParityTests : UpstreamDartTestBase
{
    private static readonly List<DropdownMenuEntry<MenuItem>> MenuEntries =
    [
        .. MenuItem.Values.Select(value => new DropdownMenuEntry<MenuItem>(value: value, label: value.Label)),
    ];

    private static Finder FindMenuItemButton(string label)
    {
        // For each menu items there are two MenuItemButton widgets.
        // The last one is the real button item in the menu.
        // The first one is not visible, it is part of _DropdownMenuBody
        // which is used to compute the dropdown width.
        return Find.WidgetWithText<MenuItemButton>(label).Last;
    }

    private static Finder FindMenuItem(MenuItem menuItem)
    {
        return FindMenuItemButton(menuItem.Label);
    }

    [Fact(DisplayName = "Creates an underlying DropdownMenu")]
    public void CreatesAnUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        Finds.OneWidget(Find.ByType<DropdownMenu<MenuItem>>());
    }

    [Fact(DisplayName = "Passes dropdownMenuEntries to underlying DropdownMenu")]
    public void PassesDropdownMenuEntriesToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(MenuEntries, dropdownMenu.DropdownMenuEntries);
    }

    [Fact(DisplayName = "Dropdown menu can be opened and contains all the items")]
    public void DropdownMenuCanBeOpenedAndContainsAllTheItems()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        foreach (MenuItem item in MenuItem.Values)
        {
            Finds.OneWidget(FindMenuItem(item));
        }
    }

    [Fact(DisplayName = "Passes enabled to underlying DropdownMenu")]
    public void PassesEnabledToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.True(dropdownMenu.Enabled);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            enabled: false,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.False(dropdownMenu.Enabled);
    }

    [Fact(DisplayName = "Passes width to underlying DropdownMenu")]
    public void PassesWidthToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.Width);

        double width = 100.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            width: width,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(width, dropdownMenu.Width);
    }

    [Fact(DisplayName = "Passes menuHeight to underlying DropdownMenu")]
    public void PassesMenuHeightToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.MenuHeight);

        double menuHeight = 100.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            menuHeight: menuHeight,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(menuHeight, dropdownMenu.MenuHeight);
    }

    [Fact(DisplayName = "Passes leadingIcon to underlying DropdownMenu")]
    public void PassesLeadingIconToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.LeadingIcon);

        var leadingIcon = new Icon(Icons.Abc);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            leadingIcon: leadingIcon,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(leadingIcon, dropdownMenu.LeadingIcon);
    }

    [Fact(DisplayName = "Passes trailingIcon to underlying DropdownMenu")]
    public void PassesTrailingIconToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.TrailingIcon);

        var trailingIcon = new Icon(Icons.Abc);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            trailingIcon: trailingIcon,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(trailingIcon, dropdownMenu.TrailingIcon);
    }

    [Fact(DisplayName = "Passes showTrailingIcon to underlying DropdownMenu")]
    public void PassesShowTrailingIconToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.True(dropdownMenu.ShowTrailingIcon);

        bool showTrailingIcon = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            showTrailingIcon: showTrailingIcon,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(showTrailingIcon, dropdownMenu.ShowTrailingIcon);
    }

    [Fact(DisplayName = "Passes trailingIconFocusNode to underlying DropdownMenu")]
    public void PassesTrailingIconFocusNodeToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.TrailingIconFocusNode);

        var trailingIconFocusNode = new FocusNode();
        AddTearDown(() => trailingIconFocusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            trailingIconFocusNode: trailingIconFocusNode,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(trailingIconFocusNode, dropdownMenu.TrailingIconFocusNode);
    }

    [Fact(DisplayName = "Passes label to underlying InputDecoration")]
    public void PassesLabelToUnderlyingInputDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Null(textField.Decoration?.Label);

        Widget label = new Text("Label");
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            label: label,
            dropdownMenuEntries: MenuEntries))));

        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(label, textField.Decoration?.Label);
    }

    [Fact(DisplayName = "Passes hintText to underlying InputDecoration")]
    public void PassesHintTextToUnderlyingInputDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Null(textField.Decoration?.HintText);

        string hintText = "Hint";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            hintText: hintText,
            dropdownMenuEntries: MenuEntries))));

        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(hintText, textField.Decoration?.HintText);
    }

    [Fact(DisplayName = "Passes helperText to underlying InputDecoration")]
    public void PassesHelperTextToUnderlyingInputDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Null(textField.Decoration?.HelperText);

        string helperText = "Hint";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            helperText: helperText,
            dropdownMenuEntries: MenuEntries))));

        textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(helperText, textField.Decoration?.HelperText);
    }

    [Fact(DisplayName = "Passes selectedTrailingIcon to underlying DropdownMenu")]
    public void PassesSelectedTrailingIconToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.SelectedTrailingIcon);

        var selectedTrailingIcon = new Icon(Icons.Abc);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            selectedTrailingIcon: selectedTrailingIcon,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(selectedTrailingIcon, dropdownMenu.SelectedTrailingIcon);
    }

    [Fact(DisplayName = "Passes enableFilter to underlying DropdownMenu")]
    public void PassesEnableFilterToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.False(dropdownMenu.EnableFilter);

        bool enableFilter = true;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            enableFilter: enableFilter,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(enableFilter, dropdownMenu.EnableFilter);
    }

    [Fact(DisplayName = "Passes enableSearch to underlying DropdownMenu")]
    public void PassesEnableSearchToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.True(dropdownMenu.EnableSearch);

        bool enableSearch = false;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            enableSearch: enableSearch,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(enableSearch, dropdownMenu.EnableSearch);
    }

    [Fact(DisplayName = "Passes keyboardType to underlying DropdownMenu")]
    public void PassesKeyboardTypeToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.KeyboardType);

        TextInputType keyboardType = TextInputType.Datetime;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            keyboardType: keyboardType,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(keyboardType, dropdownMenu.KeyboardType);
    }

    [Fact(DisplayName = "Passes textStyle to underlying DropdownMenu")]
    public void PassesTextStyleToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.TextStyle);

        var textStyle = new TextStyle(FontWeight: FontWeight.Bold);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            textStyle: textStyle,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(textStyle, dropdownMenu.TextStyle);
    }

    [Fact(DisplayName = "Passes textAlign to underlying DropdownMenu")]
    public void PassesTextAlignToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(TextAlign.Start, dropdownMenu.TextAlign);

        TextAlign textAlign = TextAlign.Center;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            textAlign: textAlign,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(textAlign, dropdownMenu.TextAlign);
    }

    [Fact(DisplayName = "Passes inputDecorationTheme to underlying DropdownMenu")]
    public void PassesInputDecorationThemeToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.InputDecorationTheme);

        var inputDecorationTheme = new InputDecorationThemeData();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            inputDecorationTheme: inputDecorationTheme,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(inputDecorationTheme, dropdownMenu.InputDecorationTheme);
    }

    [Fact(DisplayName = "Calls the decoration builder to create the InputDecoration")]
    public void CallsTheDecorationBuilderToCreateTheInputDecoration()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        bool decorationBuilderCalled = false;
        InputDecoration BuildDecoration(BuildContext context, MenuController controller)
        {
            decorationBuilderCalled = true;
            return new InputDecoration(labelText: "labelText");
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            decorationBuilder: BuildDecoration,
            dropdownMenuEntries: MenuEntries))));

        // The decoration builder should have been called.
        Assert.True(decorationBuilderCalled);

        // The decoration label is the one provided by the decoration builder.
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal("labelText", textField.Decoration?.LabelText);
    }

    [Fact(DisplayName = "Passes menuStyle to underlying DropdownMenu")]
    public void PassesMenuStyleToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.MenuStyle);

        var menuStyle = new MenuStyle();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            menuStyle: menuStyle,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(menuStyle, dropdownMenu.MenuStyle);
    }

    [Fact(DisplayName = "Passes controller to underlying DropdownMenu")]
    public void PassesControllerToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.NotNull(dropdownMenu.Controller); // A default controller is created.
        Assert.NotEqual(controller, dropdownMenu.Controller);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            controller: controller,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(controller, dropdownMenu.Controller);
    }

    [Fact(DisplayName = "Passes focusNode to underlying DropdownMenu")]
    public void PassesFocusNodeToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.FocusNode);

        var focusNode = new FocusNode();
        AddTearDown(() => focusNode.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            focusNode: focusNode,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(focusNode, dropdownMenu.FocusNode);
    }

    [Fact(DisplayName = "Passes requestFocusOnTap to underlying DropdownMenu")]
    public void PassesRequestFocusOnTapToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.RequestFocusOnTap);

        bool requestFocusOnTap = true;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            requestFocusOnTap: requestFocusOnTap,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(requestFocusOnTap, dropdownMenu.RequestFocusOnTap);
    }

    [Fact(DisplayName = "Passes selectOnly to underlying DropdownMenu")]
    public void PassesSelectOnlyToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.False(dropdownMenu.SelectOnly);

        bool selectOnly = true;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            selectOnly: selectOnly,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(selectOnly, dropdownMenu.SelectOnly);
    }

    [Fact(DisplayName = "Passes expandedInsets to underlying DropdownMenu")]
    public void PassesExpandedInsetsToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.ExpandedInsets);

        EdgeInsetsGeometry expandedInsets = EdgeInsets.Zero;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            expandedInsets: expandedInsets,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(expandedInsets, dropdownMenu.ExpandedInsets);
    }

    [Fact(DisplayName = "Passes alignmentOffset to underlying DropdownMenu")]
    public void PassesAlignmentOffsetToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.AlignmentOffset);

        Offset alignmentOffset = Offset.Zero;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            alignmentOffset: alignmentOffset,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(alignmentOffset, dropdownMenu.AlignmentOffset);
    }

    [Fact(DisplayName = "Passes filterCallback to underlying DropdownMenu")]
    public void PassesFilterCallbackToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            enableFilter: true,
            dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.FilterCallback);

        IReadOnlyList<DropdownMenuEntry<MenuItem>> FilterCallback(
            IReadOnlyList<DropdownMenuEntry<MenuItem>> entries, string filter)
        {
            return entries;
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            enableFilter: true,
            filterCallback: FilterCallback,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(FilterCallback, dropdownMenu.FilterCallback);
    }

    [Fact(DisplayName = "Passes searchCallback to underlying DropdownMenu")]
    public void PassesSearchCallbackToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.SearchCallback);

        int? SearchCallback(IReadOnlyList<DropdownMenuEntry<MenuItem>> entries, string filter)
        {
            return 0;
        }

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            searchCallback: SearchCallback,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(SearchCallback, dropdownMenu.SearchCallback);
    }

    [Fact(DisplayName = "Passes inputFormatters to underlying DropdownMenu")]
    public void PassesInputFormattersToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.InputFormatters);

        List<TextInputFormatter> inputFormatters = [];
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            inputFormatters: inputFormatters,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(inputFormatters, dropdownMenu.InputFormatters);
    }

    [Fact(DisplayName = "Passes closeBehavior to underlying DropdownMenu")]
    public void PassesCloseBehaviorToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(DropdownMenuCloseBehavior.All, dropdownMenu.CloseBehavior);

        DropdownMenuCloseBehavior closeBehavior = DropdownMenuCloseBehavior.Self;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            closeBehavior: closeBehavior,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(closeBehavior, dropdownMenu.CloseBehavior);
    }

    [Fact(DisplayName = "Passes maxLines to underlying DropdownMenu")]
    public void PassesMaxLinesToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(1, dropdownMenu.MaxLines);

        int maxLines = 3;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            maxLines: maxLines,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(maxLines, dropdownMenu.MaxLines);
    }

    [Fact(DisplayName = "Passes textInputAction to underlying DropdownMenu")]
    public void PassesTextInputActionToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.TextInputAction);

        TextInputAction textInputAction = TextInputAction.EmergencyCall;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            textInputAction: textInputAction,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(textInputAction, dropdownMenu.TextInputAction);
    }

    [Fact(DisplayName = "Passes cursorHeight to underlying DropdownMenu")]
    public void PassesCursorHeightToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.CursorHeight);

        double cursorHeight = 4.0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            cursorHeight: cursorHeight,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(cursorHeight, dropdownMenu.CursorHeight);
    }

    [Fact(DisplayName = "Passes menuController to underlying DropdownMenu")]
    public void PassesMenuControllerToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.MenuController);

        var menuController = new MenuController();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            menuController: menuController,
            dropdownMenuEntries: MenuEntries))));

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(menuController, dropdownMenu.MenuController);
    }

    [Fact(DisplayName = "Passes restorationId to underlying DropdownMenu")]
    public void PassesRestorationIdToUnderlyingDropdownMenu()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))));

        // Check default value.
        DropdownMenu<MenuItem> dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(
            Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Null(dropdownMenu.RestorationId);

        string restorationId = "dropdown_menu";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            restorationId: restorationId,
            dropdownMenuEntries: MenuEntries))));

        Finds.OneWidget(Find.ByType<TextField>());

        dropdownMenu = tester.Widget<DropdownMenu<MenuItem>>(Find.ByType<DropdownMenu<MenuItem>>());
        Assert.Equal(restorationId, dropdownMenu.RestorationId);
    }

    [Fact(DisplayName = "Field state is correctly updated")]
    public void FieldStateIsCorrectlyUpdated()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem0))));

        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        tester.Tap(FindMenuItem(MenuItem.MenuItem1));
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem1, fieldKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "onSaved callback is called when the field is outside a Form")]
    public void OnSavedCallbackIsCalledWhenTheFieldIsOutsideAForm()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        MenuItem? savedValue = MenuItem.MenuItem0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: savedValue,
            onSaved: newValue => savedValue = newValue))));

        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        tester.Tap(FindMenuItem(MenuItem.MenuItem1));
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem0, savedValue);

        fieldKey.CurrentState!.Save();
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem1, savedValue);
    }

    [Fact(DisplayName = "onSaved callback is called when the field is inside a Form")]
    public void OnSavedCallbackIsCalledWhenTheFieldIsInsideAForm()
    {
        using FrameworkDartTester tester = CreateTester();
        var formKey = new LabeledGlobalKey<FormState>(null);

        MenuItem? savedValue = MenuItem.MenuItem0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new Form(
            key: formKey,
            child: new DropdownMenuFormField<MenuItem>(
                dropdownMenuEntries: MenuEntries,
                initialSelection: savedValue,
                onSaved: newValue => savedValue = newValue)))));

        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        tester.Tap(FindMenuItem(MenuItem.MenuItem1));
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem0, savedValue);

        formKey.CurrentState!.Save();
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem1, savedValue);
    }

    [Fact(DisplayName = "Field can be reset")]
    public void FieldCanBeReset()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        MenuItem? savedValue = MenuItem.MenuItem0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: savedValue,
            onSaved: newValue => savedValue = newValue))));

        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        tester.Tap(FindMenuItem(MenuItem.MenuItem1));
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem1, fieldKey.CurrentState!.Value);

        fieldKey.CurrentState!.Reset();
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem0, fieldKey.CurrentState!.Value);
    }

    // Regression test for https://github.com/flutter/flutter/issues/174578.
    [Fact(DisplayName = "Inner text field is cleared on reset when initialSelection is null - Default controller")]
    public void InnerTextFieldIsClearedOnResetWhenInitialSelectionIsNullDefaultController()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries))));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());

        // Select menuItem1.
        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();
        tester.Tap(FindMenuItem(MenuItem.MenuItem1));
        tester.Pump();
        Assert.Equal(MenuItem.MenuItem1, fieldKey.CurrentState!.Value);
        Assert.Equal(
            new TextEditingValue(text: "Item 1", selection: TextSelection.Collapsed(offset: 6)),
            textField.Controller?.Value);

        // After reset the text field content is cleared.
        fieldKey.CurrentState!.Reset();
        tester.Pump();

        Assert.Null(fieldKey.CurrentState!.Value);
        Assert.Equal(
            new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)),
            textField.Controller?.Value);
    }

    // Regression test for https://github.com/flutter/flutter/issues/174578.
    [Fact(DisplayName = "Inner text field is cleared on reset when initialSelection is null - Custom controller")]
    public void InnerTextFieldIsClearedOnResetWhenInitialSelectionIsNullCustomController()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            controller: controller,
            dropdownMenuEntries: MenuEntries))));

        // Custom controller is correctly passed to the inner TextField.
        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(controller, textField.Controller);

        // Select menuItem1.
        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();
        tester.Tap(FindMenuItem(MenuItem.MenuItem1));
        tester.Pump();
        Assert.Equal(MenuItem.MenuItem1, fieldKey.CurrentState!.Value);
        Assert.Equal(
            new TextEditingValue(text: "Item 1", selection: TextSelection.Collapsed(offset: 6)),
            textField.Controller?.Value);

        // After reset the text field content is cleared.
        fieldKey.CurrentState!.Reset();
        tester.Pump();

        Assert.Null(fieldKey.CurrentState!.Value);
        Assert.Equal(new TextEditingValue(selection: TextSelection.Collapsed(offset: 0)), controller.Value);
    }

    [Fact(DisplayName = "isValid and hasError results are correct")]
    public void IsValidAndHasErrorResultsAreCorrect()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            autovalidateMode: AutovalidateMode.Always))));

        // No validation error.
        Assert.True(fieldKey.CurrentState!.IsValid);
        Assert.False(fieldKey.CurrentState!.HasError);

        string validationError = "Required";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            autovalidateMode: AutovalidateMode.Always,
            validator: _ => validationError))));

        // Validation error.
        Assert.False(fieldKey.CurrentState!.IsValid);
        Assert.True(fieldKey.CurrentState!.HasError);
    }

    [Fact(DisplayName = "Validation result is shown as error text")]
    public void ValidationResultIsShownAsErrorText()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        string validationError = "Required";
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            autovalidateMode: AutovalidateMode.Always,
            validator: _ => validationError))));

        fieldKey.CurrentState!.Validate();
        tester.Pump();

        Finds.OneWidget(Find.Text(validationError));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(validationError, textField.Decoration?.ErrorText);
    }

    [Fact(DisplayName = "Validation result is shown as error widget created by errorBuilder")]
    public void ValidationResultIsShownAsErrorWidgetCreatedByErrorBuilder()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        string validationError = "Required";
        var errorKey = new UniqueKey();
        bool errorBuilderCalled = false;

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            validator: _ => validationError,
            errorBuilder: (_, errorText) =>
            {
                errorBuilderCalled = true;
                return new Text(errorText, key: errorKey);
            }))));

        Assert.False(errorBuilderCalled);
        Finds.Nothing(Find.ByKey(errorKey));

        fieldKey.CurrentState!.Validate();
        tester.Pump();

        Assert.True(errorBuilderCalled);
        Finds.OneWidget(Find.ByKey(errorKey));

        TextField textField = tester.Widget<TextField>(Find.ByType<TextField>());
        Assert.Equal(errorKey, textField.Decoration?.Error?.Key);
    }

    [Fact(DisplayName = "Initial selection is applied")]
    public void InitialSelectionIsApplied()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem0))));

        Assert.Equal(MenuItem.MenuItem0, fieldKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "Initial selection is applied when updated and the field has not been updated in-between")]
    public void InitialSelectionIsAppliedWhenUpdatedAndTheFieldHasNotBeenUpdatedInBetween()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem0))));

        Assert.Equal(MenuItem.MenuItem0, fieldKey.CurrentState!.Value);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem1))));

        Assert.Equal(MenuItem.MenuItem1, fieldKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "Initial selection is not applied when updated and the field has been updated in-between")]
    public void InitialSelectionIsNotAppliedWhenUpdatedAndTheFieldHasBeenUpdatedInBetween()
    {
        using FrameworkDartTester tester = CreateTester();
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem0))));

        Assert.Equal(MenuItem.MenuItem0, fieldKey.CurrentState!.Value);

        // Select a different item than the initial one.
        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        tester.Tap(FindMenuItem(MenuItem.MenuItem2));
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem2, fieldKey.CurrentState!.Value);

        // Update initial selection.
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem1))));

        // The value selected by the user is preserved.
        Assert.Equal(MenuItem.MenuItem2, fieldKey.CurrentState!.Value);
    }

    [Fact(DisplayName = "Selected value is restorable")]
    public void SelectedValueIsRestorable()
    {
        using FrameworkDartTester tester = CreateTester();
        var formFieldState = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);
        string restorationId = "dropdown_menu_form_field";

        tester.PumpWidget(new MaterialApp(
            restorationScopeId: "app",
            home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
                key: formFieldState,
                dropdownMenuEntries: MenuEntries,
                initialSelection: MenuItem.MenuItem0,
                restorationId: restorationId))));

        Assert.Equal(MenuItem.MenuItem0, formFieldState.CurrentState!.Value);

        // Select a different item than the initial one.
        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();

        tester.Tap(FindMenuItem(MenuItem.MenuItem2));
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem2, formFieldState.CurrentState!.Value);

        // Needed for restoration data to be updated.
        tester.Pump();

        TestRestorationData data = tester.GetRestorationData();
        tester.RestartAndRestore();

        Assert.Equal(MenuItem.MenuItem2, formFieldState.CurrentState!.Value);

        formFieldState.CurrentState!.Reset();
        Assert.Equal(MenuItem.MenuItem0, formFieldState.CurrentState!.Value);

        tester.RestoreFrom(data);
        tester.Pump();

        Assert.Equal(MenuItem.MenuItem2, formFieldState.CurrentState!.Value);
    }

    [Fact(DisplayName = "onSelect is called exactly once when a selection is made.")]
    public void OnSelectIsCalledExactlyOnceWhenASelectionIsMade()
    {
        using FrameworkDartTester tester = CreateTester();
        int onSelectedCallCount = 0;
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            dropdownMenuEntries: MenuEntries,
            initialSelection: MenuItem.MenuItem0,
            onSelected: _ =>
            {
                onSelectedCallCount++;
            }))));
        // Select a different item than the initial one.
        tester.Tap(Find.ByType<DropdownMenu<MenuItem>>());
        tester.Pump();
        tester.Tap(FindMenuItem(MenuItem.MenuItem2));
        tester.Pump();

        Assert.Equal(1, onSelectedCallCount);
    }

    [Fact(DisplayName = "onSelect is called exactly once when reset")]
    public void OnSelectIsCalledExactlyOnceWhenReset()
    {
        using FrameworkDartTester tester = CreateTester();
        int onSelectedCallCount = 0;
        var fieldKey = new LabeledGlobalKey<FormFieldState<MenuItem>>(null);
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new DropdownMenuFormField<MenuItem>(
            key: fieldKey,
            dropdownMenuEntries: MenuEntries,
            onSelected: _ =>
            {
                onSelectedCallCount++;
            }))));

        fieldKey.CurrentState!.Reset();
        tester.Pump();
        Assert.Equal(1, onSelectedCallCount);
    }

    [Fact(DisplayName = "DropdownMenuFormField does not crash at zero area")]
    public void DropdownMenuFormFieldDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new MaterialApp(
                home: new Scaffold(
                    body: new Center(
                        child: SizedBox.Shrink(
                            child: new DropdownMenuFormField<MenuItem>(dropdownMenuEntries: MenuEntries))))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<DropdownMenuFormField<MenuItem>>()));
    }

    // Regression test for https://github.com/flutter/flutter/issues/180121.
    [Fact(DisplayName = "Allow null entry to clear selection")]
    public void AllowNullEntryToClearSelection()
    {
        using FrameworkDartTester tester = CreateTester();
        var controller = new TextEditingController();
        AddTearDown(() => controller.Dispose());

        string selectNoneLabel = "Select none";
        List<DropdownMenuEntry<string?>> nullableMenuItems = [
            new DropdownMenuEntry<string?>(value: null, label: selectNoneLabel),
            new DropdownMenuEntry<string?>(value: "a", label: "A"),
            new DropdownMenuEntry<string?>(value: "b", label: "B")
        ];

        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new StatefulBuilder(builder: (_, setState) =>
        {
            return new DropdownMenuFormField<string?>(
                controller: controller,
                requestFocusOnTap: true,
                enableFilter: true,
                dropdownMenuEntries: nullableMenuItems,
                onSelected: _ =>
                {
                    setState(() => { });
                });
        }))));

        // Open the menu.
        tester.Tap(Find.ByType<DropdownMenuFormField<string?>>());
        tester.Pump();

        // Select the 'None' item.
        tester.Tap(FindMenuItemButton(selectNoneLabel));
        tester.PumpAndSettle();

        Assert.Equal(selectNoneLabel, controller.Text);
    }

    private sealed class MenuItem(string name, string label)
    {
        public static readonly MenuItem MenuItem0 = new("menuItem0", "Item 0");
        public static readonly MenuItem MenuItem1 = new("menuItem1", "Item 1");
        public static readonly MenuItem MenuItem2 = new("menuItem2", "Item 2");
        public static readonly MenuItem MenuItem3 = new("menuItem3", "Item 3");
        public static readonly MenuItem[] Values =
        [
            MenuItem0,
            MenuItem1,
            MenuItem2,
            MenuItem3,
        ];
        public string Label { get; } = label;
        public int Index => Array.IndexOf(Values, this);
        public override string ToString() => $"MenuItem.{name}";
    }
}
