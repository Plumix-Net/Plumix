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

// Dart parity source: cupertino_ui/test/search_field_test.dart (cupertino_ui 1.1.7)

[Collection(SchedulerTestCollection.Name)]
public sealed class CupertinoSearchFieldUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "decoration overrides default background color")]
    public void DecorationOverridesDefaultBackgroundColor()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoSearchTextField(
            decoration: new BoxDecoration(Color: Color.FromARGB(
            1,
            1,
            1,
            1))))));

        var decoration = (BoxDecoration)tester.Widget<DecoratedBox>(Find.Descendant(
            of: Find.ByType<CupertinoSearchTextField>(),
            matching: Find.ByType<DecoratedBox>())).Decoration;

        Assert.Equal(Color.FromARGB(1, 1, 1, 1), decoration.Color);
    }

    [Fact(DisplayName = "can change keyboard type")]
    public void CanChangeKeyboardType()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoSearchTextField(keyboardType: TextInputType.Number))));
        tester.Tap(Find.ByType<CupertinoSearchTextField>());
        tester.ShowKeyboard(Find.ByType<CupertinoSearchTextField>());
        Assert.Equal(
            "TextInputType.number",
            ((Dictionary<string, object?>)tester.TestTextInput.SetClientArgs!["inputType"]!)["name"]);
    }

    [Fact(DisplayName = "prefix widget visibility")]
    public void PrefixWidgetVisibility()
    {
        using FrameworkDartTester tester = CreateTester();
        var prefixIcon = new ValueKey<string>("prefix");

        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoSearchTextField(
            prefixIcon: new SizedBox(
            key: prefixIcon,
            width: 50,
            height: 50)))));

        Finds.Nothing(Find.ByIcon(CupertinoIcons.Search));
        Finds.OneWidget(Find.ByKey(prefixIcon));

        tester.EnterText(Find.ByType<CupertinoSearchTextField>(), "text input");
        tester.Pump();

        Finds.OneWidget(Find.Text("text input"));
        Finds.Nothing(Find.ByIcon(CupertinoIcons.Search));
        Finds.OneWidget(Find.ByKey(prefixIcon));
    }

    [Fact(DisplayName = "textInputAction is set to TextInputAction.search by default")]
    public void TextInputActionIsSetToTextInputActionSearchByDefault()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new CupertinoApp(home: new Center(child: new CupertinoSearchTextField())));

        CupertinoTextField textField = tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>());
        Assert.Equal(TextInputAction.Search, textField.TextInputAction);
    }

    [Fact(DisplayName = "smartQuotesType is properly forwarded to the inner text field")]
    public void SmartQuotesTypeIsProperlyForwardedToTheInnerTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoSearchTextField(smartQuotesType: SmartQuotesType.Disabled))));

        CupertinoTextField textField = tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>());
        Assert.Equal(SmartQuotesType.Disabled, textField.SmartQuotesType);
    }

    [Fact(DisplayName = "smartDashesType is properly forwarded to the inner text field")]
    public void SmartDashesTypeIsProperlyForwardedToTheInnerTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoSearchTextField(smartDashesType: SmartDashesType.Disabled))));

        CupertinoTextField textField = tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>());
        Assert.Equal(SmartDashesType.Disabled, textField.SmartDashesType);
    }

    [Fact(DisplayName = "enableIMEPersonalizedLearning is properly forwarded to the inner text field")]
    public void EnableIMEPersonalizedLearningIsProperlyForwardedToTheInnerTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(
                home: new Center(child: new CupertinoSearchTextField(enableIMEPersonalizedLearning: false))));

        CupertinoTextField textField = tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>());
        Assert.False(textField.EnableIMEPersonalizedLearning);
    }

    [Fact(DisplayName = "cursorOpacityAnimates is properly forwarded to the inner text field")]
    public void CursorOpacityAnimatesIsProperlyForwardedToTheInnerTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoSearchTextField(cursorOpacityAnimates: false))));

        CupertinoTextField textField = tester.Widget<CupertinoTextField>(Find.ByType<CupertinoTextField>());
        Assert.False(textField.CursorOpacityAnimates);
    }

    [Fact(DisplayName = "CupertinoSearchTextField does not crash at zero area")]
    public void CupertinoSearchTextFieldDoesNotCrashAtZeroArea()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.View.PhysicalSize = Size.Zero;
        var controller = new TextEditingController(text: "X");
        AddTearDown(() => controller.Dispose());
        tester.PumpWidget(
            new CupertinoApp(home: new Center(child: new CupertinoSearchTextField(controller: controller))));
        Assert.Equal(Size.Zero, tester.GetSize(Find.ByType<CupertinoSearchTextField>()));
        controller.Selection = TextSelection.Collapsed(offset: 0);
        tester.Pump();
    }
}
