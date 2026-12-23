using Plumix.Foundation;
using Plumix.UI;

namespace Plumix.Tests;

// Dart parity source: flutter/packages/flutter/test/widgets/process_text_utils.dart

/// <summary>Dart's <c>MockProcessTextHandler</c> (process_text_utils.dart).</summary>
internal sealed class MockProcessTextHandler : IDisposable
{
    internal const string FakeAction1Id = "fakeActivity.fakeAction1";
    internal const string FakeAction2Id = "fakeActivity.fakeAction2";
    internal const string FakeAction1Label = "Action1";
    internal const string FakeAction2Label = "Action2";

    private readonly MockMethodCallHandler _handler;

    public MockProcessTextHandler()
    {
        _handler = new MockMethodCallHandler(SystemChannels.ProcessText, HandleMethodCall);
    }

    public string? LastCalledActionId { get; private set; }

    public string? LastTextToProcess { get; private set; }

    private object? HandleMethodCall(MethodCall call)
    {
        if (call.Method == "ProcessText.queryTextActions")
        {
            if (PlatformDefaults.TargetPlatform == TargetPlatform.Android)
            {
                return new Dictionary<string, string>
                {
                    [FakeAction1Id] = FakeAction1Label,
                    [FakeAction2Id] = FakeAction2Label,
                };
            }

            return null;
        }

        if (call.Method == "ProcessText.processTextAction")
        {
            var args = (System.Collections.IList)call.Arguments!;
            string actionId = (string)args[0]!;
            string textToProcess = (string)args[1]!;
            LastCalledActionId = actionId;
            LastTextToProcess = textToProcess;

            if (actionId == FakeAction1Id)
            {
                // Simulates an action that returns a transformed text.
                return textToProcess + "!!!";
            }

            // Simulates an action that failed or does not transform text.
            return null;
        }

        return null;
    }

    public void Dispose() => _handler.Dispose();
}
