using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Plumix.Foundation;
using Plumix.Material;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;

// Dart parity source (reference): dart_sample/lib/demos/material/loading_indicator_demo_page.dart
// (exact sample parity)

namespace Plumix;

public sealed class LoadingIndicatorDemoPage : StatefulWidget
{
    public override State CreateState()
    {
        return new LoadingIndicatorDemoPageState();
    }
}

internal sealed class LoadingIndicatorDemoPageState : State
{
    private bool _determinate;
    private bool _useThemeOverrides;
    private bool _useWidgetOverrides;
    private bool _useCustomPolygons;
    private double _progress = 0.35;

    private static readonly IReadOnlyList<RoundedPolygon> CustomPolygons =
    [
        MaterialShapes.Square,
        MaterialShapes.Heart,
        MaterialShapes.Triangle,
    ];

    public override Widget Build(BuildContext context)
    {
        ThemeData theme = Theme.Of(context) with
        {
            LoadingIndicatorTheme = _useThemeOverrides
                ? new LoadingIndicatorThemeData(
                    Color: new Color(0xFF1565C0),
                    ContainerColor: new Color(0xFFC5CAE9),
                    ContainerShape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(12)),
                    Constraints: BoxConstraints.TightFor(width: 64, height: 64))
                : new LoadingIndicatorThemeData(),
        };

        return new Theme(
            data: theme,
            child: new SingleChildScrollView(
                child: new Column(
                    mainAxisSize: MainAxisSize.Min,
                    crossAxisAlignment: CrossAxisAlignment.Stretch,
                    spacing: 10,
                    children:
                    [
                        new Text("LoadingIndicator", style: new TextStyle(FontSize: 20, Color: Colors.Black)),
                        new Text(
                            "Morphing shapes for short waits: default and contained, determinate and indeterminate, "
                            + "theme/widget precedence, custom polygons and pull to refresh.",
                            style: new TextStyle(FontSize: 14, Color: new Color(0x8A000000))),
                        new Wrap(
                            spacing: 8,
                            runSpacing: 8,
                            children:
                            [
                                BuildControlButton(
                                    label: _determinate ? "Determinate" : "Indeterminate",
                                    onTap: () => SetState(() => _determinate = !_determinate),
                                    width: 132,
                                    background: new Color(0xFFE8F5E9)),
                                BuildControlButton(
                                    label: _useThemeOverrides ? "Theme on" : "Theme off",
                                    onTap: () => SetState(() => _useThemeOverrides = !_useThemeOverrides),
                                    width: 112,
                                    background: new Color(0xFFEAF6F7)),
                                BuildControlButton(
                                    label: _useWidgetOverrides ? "Widget on" : "Widget off",
                                    onTap: () => SetState(() => _useWidgetOverrides = !_useWidgetOverrides),
                                    width: 118,
                                    background: new Color(0xFFF0E8FF)),
                                BuildControlButton(
                                    label: _useCustomPolygons ? "Polygons: custom" : "Polygons: default",
                                    onTap: () => SetState(() => _useCustomPolygons = !_useCustomPolygons),
                                    width: 150,
                                    background: new Color(0xFFE9F0FF)),
                                BuildControlButton(
                                    label: "-",
                                    onTap: () => SetState(() => _progress = Math.Max(0, _progress - 0.1)),
                                    width: 42,
                                    background: new Color(0xFFFFF3E0)),
                                BuildControlButton(
                                    label: "+",
                                    onTap: () => SetState(() => _progress = Math.Min(1, _progress + 0.1)),
                                    width: 42,
                                    background: new Color(0xFFFFF3E0)),
                            ]),
                        new Text(
                            $"determinate={(_determinate ? "true" : "false")}, "
                            + $"theme={(_useThemeOverrides ? "true" : "false")}, "
                            + $"widget={(_useWidgetOverrides ? "true" : "false")}, "
                            + $"polygons={(_useCustomPolygons ? "custom" : "default")}, "
                            + $"value={_progress.ToString("0.00", CultureInfo.InvariantCulture)}",
                            style: new TextStyle(FontSize: 12, Color: new Color(0xFF607D8B))),
                        BuildPreviewCard(
                            title: "Default",
                            subtitle: "The morphing shape on its own",
                            indicator: BuildIndicator()),
                        BuildPreviewCard(
                            title: "Contained",
                            subtitle: "The morphing shape on top of a container",
                            indicator: BuildContainedIndicator()),
                        BuildPreviewCard(
                            title: "Larger parent",
                            subtitle: "The shape keeps its ratio to the shortest side",
                            indicator: new SizedBox(width: 140, height: 84, child: BuildContainedIndicator())),
                        new Text(
                            "Pull to refresh",
                            style: new TextStyle(FontSize: 14, Color: Colors.Black)),
                        new Text(
                            "Pull the list down, or press the button: the determinate indicator turns indeterminate.",
                            style: new TextStyle(FontSize: 12, Color: new Color(0x8A000000))),
                        new SizedBox(height: 280, child: new LoadingIndicatorPullToRefreshSample()),
                    ])));
    }

    private LoadingIndicator BuildIndicator()
    {
        return new LoadingIndicator(
            value: _determinate ? _progress : null,
            color: _useWidgetOverrides ? new Color(0xFFB71C1C) : null,
            constraints: _useWidgetOverrides ? BoxConstraints.TightFor(width: 80, height: 80) : null,
            polygons: _useCustomPolygons ? CustomPolygons : null,
            semanticsLabel: "Default loading");
    }

    private LoadingIndicator BuildContainedIndicator()
    {
        return LoadingIndicator.Contained(
            value: _determinate ? _progress : null,
            color: _useWidgetOverrides ? new Color(0xFFB71C1C) : null,
            containerColor: _useWidgetOverrides ? new Color(0xFFFFCDD2) : null,
            containerShape: _useWidgetOverrides
                ? new BeveledRectangleBorder(borderRadius: BorderRadius.Circular(16))
                : null,
            constraints: _useWidgetOverrides ? BoxConstraints.TightFor(width: 80, height: 80) : null,
            polygons: _useCustomPolygons ? CustomPolygons : null,
            semanticsLabel: "Contained loading");
    }

    private static Widget BuildPreviewCard(string title, string subtitle, Widget indicator)
    {
        return new Container(
            color: new Color(0xFFF7F9FC),
            padding: EdgeInsets.All(12),
            child: new Column(
                crossAxisAlignment: CrossAxisAlignment.Stretch,
                children:
                [
                    new Text(title, style: new TextStyle(FontSize: 14, Color: Colors.Black)),
                    new SizedBox(height: 4),
                    new Text(subtitle, style: new TextStyle(FontSize: 12, Color: new Color(0x8A000000))),
                    new SizedBox(height: 8),
                    new SizedBox(
                        height: 92,
                        child: new Align(alignment: Alignment.Center, child: indicator)),
                ]));
    }

    private static Widget BuildControlButton(string label, Action onTap, double width, Color background)
    {
        return new SizedBox(
            width: width,
            child: new TextButton(
                onPressed: onTap,
                child: new Text(label, style: new TextStyle(FontSize: 12)),
                style: TextButton.StyleFrom(
                    foregroundColor: Colors.Black,
                    backgroundColor: background,
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8),
                    minimumSize: new Size(0, 36),
                    shape: new RoundedRectangleBorder(borderRadius: BorderRadius.Circular(8)))));
    }
}

internal enum LoadingIndicatorRefreshStatus
{
    /// <summary>The list is at rest, or being pulled.</summary>
    Idle,

    /// <summary>The list was released or refreshed with the button, and is refreshing.</summary>
    Refreshing,

    /// <summary>The list has refreshed, and the indicator is fading out.</summary>
    Finishing,
}

/// <summary>
/// The pull to refresh sample of <see cref="LoadingIndicator"/>
/// (material_ui/example/lib/loading_indicator/loading_indicator.1.dart), without its app bar.
/// </summary>
internal sealed class LoadingIndicatorPullToRefreshSample : StatefulWidget
{
    public override State CreateState()
    {
        return new LoadingIndicatorPullToRefreshSampleState();
    }
}

internal sealed class LoadingIndicatorPullToRefreshSampleState : State
{
    /// <summary>
    /// How far the list is pulled down past its top. It changes on every frame of a pull, so only the indicator listens
    /// to it, instead of the whole sample rebuilding.
    /// </summary>
    private readonly ValueNotifier<double> _pullDistance = new(0.0);

    private LoadingIndicatorRefreshStatus _status = LoadingIndicatorRefreshStatus.Idle;

    /// <summary>How far the list was pulled at the last drag update, or null while it is not being dragged.</summary>
    private double? _draggedPullDistance;

    /// <summary>
    /// How far the list was pulled when it was released, which the indicator keeps showing while refreshing.
    /// </summary>
    private double _releasedPullDistance;

    private int _itemCount = 15;

    public override void Dispose()
    {
        _pullDistance.Dispose();
        base.Dispose();
    }

    private async Task Refresh(double pullDistance = 0.0)
    {
        if (_status != LoadingIndicatorRefreshStatus.Idle)
        {
            return;
        }

        SetState(() =>
        {
            _status = LoadingIndicatorRefreshStatus.Refreshing;
            _releasedPullDistance = pullDistance;
        });

        await Task.Delay(TimeSpan.FromSeconds(3));
        if (!Mounted)
        {
            return;
        }

        SetState(() =>
        {
            _itemCount += 5;
            _status = LoadingIndicatorRefreshStatus.Finishing;
        });
    }

    private void HandleIndicatorFadedOut()
    {
        if (_status == LoadingIndicatorRefreshStatus.Finishing)
        {
            SetState(() => _status = LoadingIndicatorRefreshStatus.Idle);
        }
    }

    private bool HandleScrollNotification(ScrollNotification notification)
    {
        if (notification.Depth != 0)
        {
            return false;
        }

        IScrollMetrics metrics = notification.Metrics;
        _pullDistance.Value = metrics.MinScrollExtent - metrics.Pixels;

        // Scroll updates caused by a drag carry its details. Other notifications, such as overscrolls, keep the list's
        // dragging state as it was.
        bool isDragging = notification switch
        {
            ScrollUpdateNotification update => update.DragDetails is not null,
            ScrollEndNotification => false,
            _ => _draggedPullDistance is not null,
        };

        if (_status != LoadingIndicatorRefreshStatus.Idle)
        {
            return false;
        }

        if (isDragging)
        {
            _draggedPullDistance = _pullDistance.Value;
        }
        else if (_draggedPullDistance is double releasedPullDistance)
        {
            // The list was let go of. Pushing it back up above the refresh distance before letting go cancels the
            // refresh.
            _draggedPullDistance = null;
            if (releasedPullDistance >= LoadingIndicatorPullToRefreshIndicator.RefreshDistance)
            {
                _ = Refresh(releasedPullDistance);
            }
        }

        return false;
    }

    public override Widget Build(BuildContext context)
    {
        return new Column(
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            children:
            [
                new Row(children:
                [
                    // Provides an accessible alternative to pulling the list.
                    new IconButton(
                        onPressed: () => _ = Refresh(),
                        tooltip: "Refresh",
                        icon: new Icon(Icons.Refresh)),
                    new Text($"items={_itemCount}", style: new TextStyle(FontSize: 12, Color: new Color(0xFF607D8B))),
                ]),
                new Expanded(child: new Stack(
                    alignment: Alignment.TopCenter,
                    children:
                    [
                        new NotificationListener<ScrollNotification>(
                            onNotification: HandleScrollNotification,
                            child: ListView.Builder(
                                physics: new LoadingIndicatorPullToRefreshScrollPhysics(
                                    parent: new AlwaysScrollableScrollPhysics()),
                                itemCount: _itemCount,
                                itemExtent: 44,
                                itemBuilder: (_, index) => new Container(
                                    color: index % 2 == 0 ? Colors.White : new Color(0xFFF5F7FA),
                                    padding: EdgeInsets.Symmetric(horizontal: 12, vertical: 10),
                                    child: new Text(
                                        $"Item {_itemCount - index}",
                                        style: new TextStyle(FontSize: 13, Color: Colors.Black))))),
                        new ValueListenableBuilder<double>(
                            valueListenable: _pullDistance,
                            builder: (_, pullDistance, _) => new LoadingIndicatorPullToRefreshIndicator(
                                status: _status,
                                pullDistance: pullDistance,
                                releasedPullDistance: _releasedPullDistance,
                                onFadedOut: HandleIndicatorFadedOut)),
                    ])),
            ]);
    }
}

/// <summary>The loading indicator above the list, which follows the pull and shows the refresh.</summary>
internal sealed class LoadingIndicatorPullToRefreshIndicator(
    LoadingIndicatorRefreshStatus status,
    double pullDistance,
    double releasedPullDistance,
    Action onFadedOut) : StatelessWidget
{
    /// <summary>How far the list has to be pulled down for a release to refresh it.</summary>
    public const double RefreshDistance = 80.0;

    public override Widget Build(BuildContext context)
    {
        bool isPulling = status == LoadingIndicatorRefreshStatus.Idle;
        // Goes from 0.0 to 1.0 as the list is pulled down to the refresh distance, and keeps growing if it is pulled
        // further.
        double pullProgress = Math.Max(pullDistance, 0.0) / RefreshDistance;
        double releasedPullProgress = releasedPullDistance / RefreshDistance;

        // The indicator rests 8 pixels below the top of the list, and moves a third as far as the list does.
        double offset = 8.0 + Math.Max(pullDistance, -8.0) / 3;

        double opacity = status switch
        {
            // Fades in over the first tenth of the pull.
            LoadingIndicatorRefreshStatus.Idle => Math.Min(pullProgress * 10, 1.0),
            LoadingIndicatorRefreshStatus.Refreshing => 1.0,
            _ => 0.0,
        };

        // Grows from half its size over the first half of the pull, and keeps its full size once refreshing.
        double scale = isPulling
            ? 0.5 + 0.5 * Curves.LinearToEaseOut.Transform(Math.Min(pullProgress * 2, 1.0))
            : 1.0;

        // A determinate indicator stops at a value of 1.0, so pulling further keeps it rotating to show that the pull
        // is still being tracked.
        double overPull = Math.Max((isPulling ? pullProgress : releasedPullProgress) - 1.0, 0.0);

        return Transform.Translate(
            offset: new Offset(0.0, offset),
            child: new AnimatedOpacity(
                opacity: opacity,
                // Follows the pull right away, but fades in and out when refreshing with the button and when the
                // refresh is done.
                duration: isPulling ? TimeSpan.Zero : Durations.Short2,
                onEnd: onFadedOut,
                child: Transform.Scale(
                    scale: scale,
                    child: Transform.Rotate(
                        angle: -overPull * Math.PI,
                        // When released, the indicator turns indeterminate. Its last determinate shape is the first
                        // indeterminate one, and it keeps its rotation, so it carries on without a seam.
                        child: LoadingIndicator.Contained(
                            value: isPulling ? pullProgress : null,
                            semanticsLabel: isPulling ? "Pull to refresh" : "Refreshing")))));
    }
}

/// <summary>
/// Lets the list be pulled down past its top on every platform, and springs it back with a little bounce when it is
/// released.
/// </summary>
internal sealed class LoadingIndicatorPullToRefreshScrollPhysics(ScrollPhysics? parent = null)
    : BouncingScrollPhysics(parent: parent)
{
    public override ScrollPhysics ApplyTo(ScrollPhysics? ancestor)
    {
        return new LoadingIndicatorPullToRefreshScrollPhysics(parent: BuildParent(ancestor));
    }

    public override SpringDescription Spring => Springs.ExpressiveFastSpatial;
}
