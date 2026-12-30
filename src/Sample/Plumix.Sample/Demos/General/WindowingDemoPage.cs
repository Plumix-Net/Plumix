using System;
using System.Collections.Generic;
using System.Linq;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Rendering;
using Plumix.Widgets;

namespace Plumix;

// Dart parity source: dart_sample/lib/demos/general/windowing_demo_page.dart (exact sample parity)
public sealed class WindowingDemoPage : StatefulWidget
{
    public override State CreateState() => new WindowingDemoPageState();
}

internal sealed class WindowingDemoPageState : State<WindowingDemoPage>
{
    private readonly List<WindowController> _windows = [];
    private int _nextWindow = 1;
    private string _lastEvent = "none";

    private void Record(string message) => SetState(() => _lastEvent = message);

    public override void Dispose()
    {
        foreach (WindowController controller in _windows)
        {
            controller.Destroy();
        }

        base.Dispose();
    }

    private void OpenWindow()
    {
        int number = _nextWindow++;
        WindowController? controller = null;
        controller = WindowController.Create(
            size: new Size(360, 220),
            title: $"Plumix window {number}",
            @delegate: new DemoWindowDelegate(onDestroyed: () =>
            {
                if (!Mounted)
                {
                    return;
                }

                SetState(() => _windows.Remove(controller!));
                Record($"window {number} destroyed");
            }));
        SetState(() => _windows.Add(controller));
        Record($"window {number} opened");
    }

    private async void ShowDemoDialog(BuildContext context)
    {
        string? result = await MaterialDialogs.ShowDialog<string>(
            context,
            dialogContext => new AlertDialog(
                title: new Text("Dialog window"),
                content: new Text("Dialogs stay in the window that shows them."),
                actions:
                [
                    new TextButton(
                        onPressed: () => Navigator.Of(dialogContext).Pop("cancel"),
                        child: new Text("Cancel")),
                    new TextButton(
                        onPressed: () => Navigator.Of(dialogContext).Pop("ok"),
                        child: new Text("OK")),
                ]));
        Record($"dialog closed: {result ?? "dismissed"}");
    }

    public override Widget Build(BuildContext context)
    {
        bool enabled = Features.IsWindowingEnabled;
        var content = new Column(
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            spacing: 16,
            children:
            [
                new Text("Windowing", style: new TextStyle(FontSize: 20, Color: Colors.Black)),
                new Text(
                    "Native windows through WindowController and the Window widget, "
                    + "anchored to the page with a ViewAnchor. "
                    + "Run with FLUTTER_ENABLED_FEATURE_FLAGS=windowing on a desktop host.",
                    style: new TextStyle(Color: Colors.DimGray)),
                new Text($"Windowing: {(enabled ? "enabled" : "disabled")}", style: new TextStyle(Color: Colors.Black)),
                new TextButton(
                    onPressed: enabled ? OpenWindow : null,
                    child: new Text("Open window")),
                new TextButton(
                    onPressed: () => ShowDemoDialog(context),
                    child: new Text("Show dialog")),
                new Text($"Open windows: {_windows.Count}", style: new TextStyle(Color: Colors.Black)),
                new Text($"Last event: {_lastEvent}", style: new TextStyle(Color: new Color(0xFF31506F))),
            ]);
        return new ViewAnchor(
            view: _windows.Count == 0
                ? null
                : new ViewCollection(
                    _windows
                        .Select(controller => (Widget)new Window(
                            controller: controller,
                            child: new DemoWindowContent(controller),
                            key: new ObjectKey(controller)))
                        .ToList()),
            child: content);
    }
}

internal sealed class DemoWindowDelegate(Action onDestroyed) : WindowControllerDelegate
{
    public override void OnWindowDestroyed()
    {
        base.OnWindowDestroyed();
        onDestroyed();
    }
}

internal sealed class DemoWindowContent(WindowController controller) : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        Size size = WindowScope.ContentSizeOf(context);
        return new Container(
            color: new Color(0xFFF4F7FA),
            padding: EdgeInsets.All(16),
            child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Start,
                spacing: 8,
                children:
                [
                    new Text(WindowScope.TitleOf(context), style: new TextStyle(FontSize: 18, Color: Colors.Black)),
                    new Text(
                        $"Content size: {size.Width:0} x {size.Height:0}",
                        style: new TextStyle(
                            Color: Colors.Black)),
                    new Text(
                        $"Activated: {(WindowScope.IsActivatedOf(context) ? "true" : "false")}",
                        style: new TextStyle(Color: Colors.Black)),
                    new Row(
                        spacing: 8,
                        children:
                        [
                            new TextButton(
                                onPressed: () => controller.SetMaximized(!WindowScope.IsMaximizedOf(context)),
                                child: new Text("Toggle maximize")),
                            new TextButton(
                                onPressed: controller.Destroy,
                                child: new Text("Close")),
                        ]),
                ]));
    }
}
