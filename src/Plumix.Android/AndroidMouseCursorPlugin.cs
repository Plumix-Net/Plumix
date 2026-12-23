using System.Collections;
using Android.Views;
using Plumix.UI;

namespace Plumix.Android;

// C#-only host infrastructure parity source:
// flutter/engine/src/flutter/shell/platform/android/io/flutter/plugin/mouse/MouseCursorPlugin.java and
// .../embedding/engine/systemchannels/MouseCursorChannel.java.

/// <summary>Answers the framework's <c>flutter/mousecursor</c> calls with the view's pointer icon.</summary>
internal sealed class AndroidMouseCursorPlugin : IDisposable
{
    private readonly View _view;

    public AndroidMouseCursorPlugin(View view)
    {
        _view = view;
        SystemChannels.MouseCursor.SetPlatformMethodCallHandler(Handle);
    }

    public void Dispose() => SystemChannels.MouseCursor.SetPlatformMethodCallHandler(null);

    private Task<object?> Handle(MethodCall call)
    {
        if (call.Method != "activateSystemCursor")
        {
            throw new MissingPluginException();
        }

        string? kind = ((IDictionary)call.Arguments!)["kind"] as string;
        _view.PointerIcon = PointerIcon.GetSystemIcon(_view.Context!, ResolveSystemCursor(kind));
        return Task.FromResult<object?>(true);
    }

    private static PointerIconType ResolveSystemCursor(string? kind) => kind switch
    {
        "alias" => PointerIconType.Alias,
        "allScroll" or "move" => PointerIconType.AllScroll,
        "cell" => PointerIconType.Cell,
        "click" => PointerIconType.Hand,
        "contextMenu" => PointerIconType.ContextMenu,
        "copy" => PointerIconType.Copy,
        "forbidden" or "noDrop" => PointerIconType.NoDrop,
        "grab" => PointerIconType.Grab,
        "grabbing" => PointerIconType.Grabbing,
        "help" => PointerIconType.Help,
        "none" => PointerIconType.Null,
        "precise" => PointerIconType.Crosshair,
        "text" => PointerIconType.Text,
        "resizeColumn" or "resizeLeft" or "resizeLeftRight" or "resizeRight" =>
            PointerIconType.HorizontalDoubleArrow,
        "resizeDown" or "resizeRow" or "resizeUp" or "resizeUpDown" => PointerIconType.VerticalDoubleArrow,
        "resizeUpLeft" or "resizeDownRight" or "resizeUpLeftDownRight" =>
            PointerIconType.TopLeftDiagonalDoubleArrow,
        "resizeUpRight" or "resizeUpRightDownLeft" => PointerIconType.TopRightDiagonalDoubleArrow,
        "verticalText" => PointerIconType.VerticalText,
        "wait" => PointerIconType.Wait,
        "zoomIn" => PointerIconType.ZoomIn,
        "zoomOut" => PointerIconType.ZoomOut,
        _ => PointerIconType.Arrow,
    };
}
