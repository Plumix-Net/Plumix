using Plumix.Foundation;
using Plumix.Painting;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/services/binding_test.dart (Flutter 3.47.0)
// Dart parity source: flutter/packages/flutter/test/services/binding_lifecycle_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class ServicesBindingUpstreamDartParityTests : UpstreamDartTestBase
{
    private static BinaryMessenger Messenger => ServicesBinding.Instance.DefaultBinaryMessenger;

    [Fact(DisplayName = "initInstances sets a default method call handler for SystemChannels.textInput")]
    public void InitInstancesSetsADefaultMethodCallHandlerForSystemChannelsTextInput()
    {
        ServicesBinding previous = ServicesBinding.Instance;
        AddTearDown(() => ServicesBinding.Instance = previous);
        ServicesBinding.Instance = new ServicesBinding();
        ByteData message = new JsonMessageCodec().EncodeMessage(new Dictionary<string, object?>
        {
            ["method"] = "TextInput.requestElementsInRect",
            ["args"] = null,
        })!;
        FlutterExceptionHandler? oldHandler = FlutterError.OnError;
        AddTearDown(() => FlutterError.OnError = oldHandler);
        FlutterError.OnError = _ => { };
        bool replied = false;
        Await(Messenger.HandlePlatformMessage("flutter/textinput", message, data =>
        {
            replied = true;
            Assert.NotNull(data);
        }));
        Assert.True(replied);
    }

    [Fact(DisplayName = "Calling exitApplication sends a method call to the engine")]
    public void CallingExitApplicationSendsAMethodCallToTheEngine()
    {
        MethodCall? methodCall = null;
        SystemChannels.Platform.SetPlatformMethodCallHandler(call =>
        {
            methodCall = call;
            return Task.FromResult<object?>(new Dictionary<string, object?> { ["response"] = "cancel" });
        });
        AddTearDown(() => SystemChannels.Platform.SetPlatformMethodCallHandler(null));

        AppExitResponse response = Await(ServicesBinding.Instance.ExitApplication(AppExitType.Required));

        Assert.NotNull(methodCall);
        Assert.Equal("System.exitApplication", methodCall.Method);
        Assert.Equal("required", ((System.Collections.IDictionary)methodCall.Arguments!)["type"]);
        Assert.Equal(AppExitResponse.Cancel, response);
    }

    [Fact(DisplayName = "Default handleRequestAppExit returns exit")]
    public void DefaultHandleRequestAppExitReturnsExit()
    {
        var incomingCall = new MethodCall(
            "System.requestAppExit",
            new List<object?> { new Dictionary<string, object?> { ["type"] = "cancelable" } });
        bool receivedReply = false;
        System.Collections.IDictionary? result = null;
        Await(Messenger.HandlePlatformMessage(
            "flutter/platform",
            new JsonMethodCodec().EncodeMethodCall(incomingCall),
            message =>
            {
                var envelope = (System.Collections.IList)new JsonMessageCodec().DecodeMessage(message)!;
                result = (System.Collections.IDictionary)envelope[0]!;
                receivedReply = true;
            }));

        Assert.True(receivedReply);
        Assert.NotNull(result);
        Assert.Equal("exit", result["response"]);
    }

    [Fact(DisplayName = "initInstances synchronizes keyboard state")]
    public void InitInstancesSynchronizesKeyboardState()
    {
        HardwareKeyboard.Instance.ClearState();
        AddTearDown(HardwareKeyboard.Instance.ClearState);
        _ = new TestBinding();
        EventLoop.FlushMicrotasks();

        Assert.Equal(new PhysicalKeyboardKey(1), Assert.Single(HardwareKeyboard.Instance.PhysicalKeysPressed));
        Assert.Equal(new LogicalKeyboardKey(1), Assert.Single(HardwareKeyboard.Instance.LogicalKeysPressed));
    }

    [Fact(DisplayName = "can send message on completion of binding initialization")]
    public void CanSendMessageOnCompletionOfBindingInitialization()
    {
        var binding = new TestBinding();
        EventLoop.FlushMicrotasks();

        // initInstances calls initializationComplete itself.
        Assert.True(binding.InitializationCompleteSent);
    }

    // A binding whose engine side answers the keyboard query and records the platform messages.
    private sealed class TestBinding : ServicesBinding
    {
        public bool InitializationCompleteSent { get; private set; }

        protected override BinaryMessenger CreateBinaryMessenger()
        {
            BinaryMessenger messenger = base.CreateBinaryMessenger();
            messenger.SetPlatformMessageHandler(
                "flutter/keyboard",
                _ => Task.FromResult<ByteData?>(new StandardMethodCodec().EncodeSuccessEnvelope(
                    new Dictionary<object, object?> { [1] = 1 })));
            messenger.SetPlatformMessageHandler("flutter/platform", message =>
            {
                InitializationCompleteSent |=
                    new JsonMethodCodec().DecodeMethodCall(message).Method == "System.initializationComplete";
                return Task.FromResult<ByteData?>(null);
            });
            return messenger;
        }
    }
}
