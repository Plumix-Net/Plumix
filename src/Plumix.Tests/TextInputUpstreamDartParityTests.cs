using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/services/text_input_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class TextInputUpstreamDartParityTests : UpstreamDartTestBase
{
    [Fact(DisplayName = "TextInputConfiguration enableInlinePrediction serializes to JSON")]
    public void EnableInlinePredictionSerializesToJson()
    {
        IDictionary<string, object?> json = new TextInputConfiguration(enableInlinePrediction: true).ToJson();
        Assert.Equal(true, json["enableInlinePrediction"]);

        IDictionary<string, object?> json2 = new TextInputConfiguration(enableInlinePrediction: false).ToJson();
        Assert.Equal(false, json2["enableInlinePrediction"]);

        IDictionary<string, object?> json3 = new TextInputConfiguration().ToJson();
        Assert.Null(json3["enableInlinePrediction"]);
    }
}
