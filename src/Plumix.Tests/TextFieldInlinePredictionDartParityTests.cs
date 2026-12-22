using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using MaterialWidget = Plumix.Material.Material;

namespace Plumix.Tests;

// Dart parity source: material_ui/lib/src/text_field.dart, text_form_field.dart
// Mirrors material-ui-src/test/text_field_test.dart and text_form_field_test.dart
[Collection(SchedulerTestCollection.Name)]
public sealed class TextFieldInlinePredictionDartParityTests : IDisposable
{
    public TextFieldInlinePredictionDartParityTests()
    {
        FocusManager.Instance.ResetForTests();
        // flutter_test: defaultTargetPlatform == android.
        PlatformDefaults.DebugTargetPlatformOverride = TargetPlatform.Android;
    }

    public void Dispose()
    {
        PlatformDefaults.DebugTargetPlatformOverride = null;
        FocusManager.Instance.ResetForTests();
    }

    private static FrameworkDartTester CreateTester() =>
        new(fakeGestureTimers: true, semanticsEnabled: true, registerTestTextInput: true);

    // Flutter: 'TextField passes enableInlinePrediction to EditableText'
    [Fact]
    public void TextFieldPassesEnableInlinePredictionToEditableText()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new Scaffold(body: new TextField(enableInlinePrediction: true))));

        Assert.True(tester.Widget<EditableText>(Find.ByType<EditableText>()).EnableInlinePrediction);
    }

    // Flutter: 'TextField enableInlinePrediction defaults to null'
    [Fact]
    public void TextFieldEnableInlinePredictionDefaultsToNull()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(home: new Scaffold(body: new TextField())));

        Assert.Null(tester.Widget<EditableText>(Find.ByType<EditableText>()).EnableInlinePrediction);
    }

    // Flutter: 'Passes through enableInlinePrediction to TextField'
    [Fact]
    public void TextFormFieldPassesThroughEnableInlinePredictionToTextField()
    {
        using FrameworkDartTester tester = CreateTester();
        tester.PumpWidget(new MaterialApp(
            home: new MaterialWidget(
                child: new Center(child: new TextFormField(enableInlinePrediction: false)))));

        Assert.False(tester.Widget<TextField>(Find.ByType<TextField>()).EnableInlinePrediction);
    }
}
