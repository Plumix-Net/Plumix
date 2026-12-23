using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/semantics/semantics_node_send_event_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class SemanticsNodeSendEventUpstreamDartParityTests : UpstreamDartTestBase
{
    [DebugOnlyFact(DisplayName = "SemanticsNode.sendEvent reports error to FlutterError")]
    public void SemanticsNodeSendEventReportsErrorToFlutterError()
    {
        using FrameworkDartTester tester = CreateTester();
        List<FlutterErrorDetails> errorDetails = [];
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        FlutterError.OnError = details => errorDetails.Add(details);

        try
        {
            var node = new SemanticsNode();
            var semanticsOwner = new SemanticsOwner(onSemanticsUpdate: _ => { });
            node.Attach(semanticsOwner);

            Assert.True(node.Attached);

            // Mock accessibility channel to throw error.
            tester.Binding.SetMockDecodedMessageHandler(
                SystemChannels.Accessibility,
                message => throw new Exception("Test exception"));

            node.SendEvent(new AnnounceSemanticsEvent("hello", TextDirection.Ltr, 0));

            // Wait for the async error handler to run.
            tester.Idle();

            Assert.Equal(1, errorDetails.Count);
            Assert.IsAssignableFrom<Exception>(errorDetails[0].Exception);
            Assert.Contains("Test exception", errorDetails[0].Exception.ToString());
            Assert.Equal("semantics library", errorDetails[0].Library);
            Assert.Contains("while sending accessibility event", errorDetails[0].Context!.ToString());
        }
        finally
        {
            FlutterError.OnError = oldHandler;
            tester.Binding.SetMockDecodedMessageHandler(
                SystemChannels.Accessibility,
                null);
        }
    }
}
