using System.Collections;
using Foundation;
using Plumix.UI;
using UIKit;

namespace Plumix.iOS;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/darwin/ios/framework/Source/FlutterUndoManagerPlugin.mm and its delegate
// in FlutterEngine.mm.

/// <summary>
/// Answers the framework's <c>flutter/undomanager</c> calls: mirrors its undo state in the view controller's
/// <see cref="NSUndoManager"/>, so the system's undo gestures and buttons reach the focused field.
/// </summary>
internal sealed class IosUndoManagerPlugin : NSObject
{
    private readonly UIViewController _viewController;
    private readonly Func<UIView?> _activeTextInputView;
    private NSUndoManager? _undoManager;

    public IosUndoManagerPlugin(UIViewController viewController, Func<UIView?> activeTextInputView)
    {
        _viewController = viewController;
        _activeTextInputView = activeTextInputView;
        SystemChannels.UndoManager.SetPlatformMethodCallHandler(Handle);
    }

    public void Destroy()
    {
        SystemChannels.UndoManager.SetPlatformMethodCallHandler(null);
        ResetUndoManager();
        _undoManager = null;
    }

    private Task<object?> Handle(MethodCall call)
    {
        if (call.Method != "UndoManager.setUndoState")
        {
            throw new MissingPluginException();
        }

        _undoManager = _viewController.UndoManager;
        var state = (IDictionary)call.Arguments!;
        SetUndoState(canUndo: state["canUndo"] is true, canRedo: state["canRedo"] is true);
        return Task.FromResult<object?>(null);
    }

    private void ResetUndoManager() => _undoManager?.RemoveAllActions(this);

    private void RegisterUndo(UndoDirection direction)
    {
        if (_undoManager is not { } undoManager)
        {
            return;
        }

        undoManager.BeginUndoGrouping();
        undoManager.RegisterUndo(this, _ =>
        {
            RegisterUndo(direction == UndoDirection.Redo ? UndoDirection.Undo : UndoDirection.Redo);
            string action = direction == UndoDirection.Undo ? "undo" : "redo";
            MethodChannel channel = SystemChannels.UndoManager;
            channel.BinaryMessenger.HandlePlatformMessage(
                channel.Name,
                channel.Codec.EncodeMethodCall(
                    new MethodCall("UndoManagerClient.handleUndo", new List<object?> { action })),
                null);
        });
        undoManager.EndUndoGrouping();
    }

    private void RegisterRedo()
    {
        if (_undoManager is not { } undoManager)
        {
            return;
        }

        undoManager.BeginUndoGrouping();
        undoManager.RegisterUndo(this, _ => RegisterUndo(UndoDirection.Redo));
        undoManager.EndUndoGrouping();
        undoManager.Undo();
    }

    private void SetUndoState(bool canUndo, bool canRedo)
    {
        if (_undoManager is not { } undoManager)
        {
            return;
        }

        bool groupsByEvent = undoManager.GroupsByEvent;
        undoManager.GroupsByEvent = false;
        ResetUndoManager();
        if (canUndo)
        {
            RegisterUndo(UndoDirection.Undo);
        }

        if (canRedo)
        {
            RegisterRedo();
        }

        if (_activeTextInputView()?.InputAssistantItem is { } assistantItem)
        {
            // Setting the groups again makes iPadOS refresh its undo and redo buttons.
            assistantItem.LeadingBarButtonGroups = assistantItem.LeadingBarButtonGroups;
        }

        undoManager.GroupsByEvent = groupsByEvent;
    }
}
