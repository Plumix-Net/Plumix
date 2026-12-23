using System;
using Plumix.Rendering;
using Plumix.Widgets;

// Dart parity source (reference): dart_sample/lib/demos/general/navigator_demo_page.dart (exact sample parity)

namespace Plumix;

public sealed class NavigatorDemoPage : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        return new SingleChildScrollView(child: new Column(
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            spacing: 8,
            children:
            [
                new Text("Navigator API demo", style: new TextStyle(FontSize: 20, Color: Colors.Black)),
                new Text(
                    "Uses static Navigator methods and RouteData query parsing.",
                    style: new TextStyle(FontSize: 14, Color: MaterialColors.Black54)),
                new NavigatorRouteAwareProbe(),
                new NavigatorOverlayProbe(),
                new NavigatorLifecycleProbe(),
                BuildAction(
                    "Push blurred popup (ModalRoute.filter)",
                    () => Navigator.Of(context).Push(new SampleBlurredPopupRoute()),
                    new Color(0xFFE0F2F1)),
                BuildAction(
                    "PushNamed('/navigator/details?id=42&mode=string')",
                    () => Navigator.PushNamed(
                        context,
                        $"{SampleRoutes.NavigatorDetails}?id=42&mode=string",
                        arguments: "payload:string"),
                    new Color(0xFFE8F5E9)),
                BuildAction(
                    "PushNamed(RouteData.fromLocation(...))",
                    () =>
                    {
                        RouteData routeData = RouteData.FromLocation(
                            $"{SampleRoutes.NavigatorDetails}?id=7&mode=route-data",
                            arguments: "payload:route-data");
                        Navigator.PushNamed(context, routeData.Location, arguments: routeData);
                    },
                    new Color(0xFFEAF4FF)),
                BuildAction(
                    "PushReplacementNamed(details)",
                    () => Navigator.PushReplacementNamed(
                        context,
                        $"{SampleRoutes.NavigatorDetails}?id=99&mode=replacement",
                        arguments: "payload:replacement"),
                    new Color(0xFFFFF3E0)),
                BuildAction(
                    "PushNamedAndRemoveUntil(details, menu)",
                    () => Navigator.PushNamedAndRemoveUntil(
                        context,
                        $"{SampleRoutes.NavigatorDetails}?id=5&mode=remove-until",
                        route => route.Settings.Name == SampleRoutes.Menu,
                        arguments: "payload:remove-until"),
                    new Color(0xFFF3E5F5)),
            ]));
    }

    private static Widget BuildAction(string label, Action onTap, Color background)
    {
        return new CounterTapButton(
            label: label,
            onTap: onTap,
            background: background,
            foreground: Colors.Black,
            fontSize: 12,
            padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8));
    }
}

internal sealed class NavigatorOverlayProbe : StatelessWidget
{
    public override Widget Build(BuildContext context)
    {
        var route = ModalRoute.MaybeOf(context);
        string entries = route is null ? "-" : route.OverlayEntries.Count.ToString();
        string maintainState = route is null ? "-" : route.MaintainState ? "true" : "false";
        string opaque = route is null ? "-" : route.Opaque ? "true" : "false";
        string canPop = route is null ? "-" : route.CanPop ? "true" : "false";
        return new Container(
            color: new Color(0xFFE8F0FE),
            padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8),
            child: new Text(
                $"Overlay: entries={entries} maintainState={maintainState} opaque={opaque} canPop={canPop}",
                style: new TextStyle(FontSize: 12, Color: Colors.Black)));
    }
}

/// <summary>A popup route that blurs everything below it through <see cref="ModalRoute.Filter"/>.</summary>
internal sealed class SampleBlurredPopupRoute : PopupRoute
{
    public SampleBlurredPopupRoute() : base(filter: new ImageFilter.Blur(6.0))
    {
    }

    public override bool BarrierDismissible => true;

    public override Color? BarrierColor => Color.FromARGB(0x33, 0, 0, 0);

    public override string? BarrierLabel => "Dismiss";

    public override TimeSpan TransitionDuration => TimeSpan.FromMilliseconds(150);

    public override Widget BuildPage(BuildContext context)
    {
        return new Center(
            child: new Container(
                color: Colors.White,
                padding: EdgeInsets.Symmetric(horizontal: 20, vertical: 16),
                child: new Text(
                    "Blurred popup — tap outside to dismiss",
                    style: new TextStyle(FontSize: 14, Color: Colors.Black))));
    }
}

internal sealed class NavigatorRouteAwareProbe : StatefulWidget
{
    public override State CreateState()
    {
        return new NavigatorRouteAwareProbeState();
    }
}

internal sealed class NavigatorRouteAwareProbeState : State, RouteAware
{
    private PageRoute? _route;
    private int _didPushCount;
    private int _didPopCount;
    private int _didPopNextCount;
    private int _didPushNextCount;

    public override void DidChangeDependencies()
    {
        base.DidChangeDependencies();

        var modalRoute = ModalRoute.MaybeOf(Context);
        if (modalRoute is not PageRoute pageRoute)
        {
            return;
        }

        if (ReferenceEquals(_route, pageRoute))
        {
            return;
        }

        SampleNavigationObservers.PageRoutes.Unsubscribe(this);
        _route = pageRoute;
        SampleNavigationObservers.PageRoutes.Subscribe(this, pageRoute);
    }

    public override void Dispose()
    {
        SampleNavigationObservers.PageRoutes.Unsubscribe(this);
        base.Dispose();
    }

    public override Widget Build(BuildContext context)
    {
        string routeName = ModalRoute.MaybeOf(context)?.Settings.Name ?? "(null)";
        return new Container(
            color: new Color(0xFFF1F8FF),
            padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8),
            child: new Text(
                $"RouteAware: name={routeName} didPush={_didPushCount} didPushNext={_didPushNextCount} didPopNext={_didPopNextCount} didPop={_didPopCount}",
                style: new TextStyle(FontSize: 12, Color: Colors.Black)));
    }

    public void DidPush()
    {
        _didPushCount += 1;
    }

    public void DidPop()
    {
        _didPopCount += 1;
    }

    public void DidPopNext()
    {
        SetState(() => _didPopNextCount += 1);
    }

    public void DidPushNext()
    {
        _didPushNextCount += 1;
    }
}

internal sealed class NavigatorDetailsPage : StatefulWidget
{
    public NavigatorDetailsPage(RouteData routeData)
    {
        RouteData = routeData;
    }

    public RouteData RouteData { get; }

    public override State CreateState() => new NavigatorDetailsPageState();
}

internal sealed class NavigatorDetailsPageState : State<NavigatorDetailsPage>
{
    private bool _userGestureInProgress;

    private RouteData Data => ((NavigatorDetailsPage)StateWidget).RouteData;

    public override Widget Build(BuildContext context)
    {
        string id = GetQuery("id");
        string mode = GetQuery("mode");
        string payload = Data.Arguments?.ToString() ?? "null";

        int nextId = 1;
        if (int.TryParse(id, out int parsedId))
        {
            nextId = parsedId + 1;
        }

        return new Column(
            crossAxisAlignment: CrossAxisAlignment.Stretch,
            spacing: 8,
            children:
            [
                new Text($"route: {Data.Name}", style: new TextStyle(FontSize: 14, Color: Colors.Black)),
                new Text($"query.id: {id}", style: new TextStyle(FontSize: 14, Color: Colors.Black)),
                new Text($"query.mode: {mode}", style: new TextStyle(FontSize: 14, Color: Colors.Black)),
                new Text($"arguments: {payload}", style: new TextStyle(FontSize: 14, Color: Colors.Black)),
                new SizedBox(height: 6),
                new CounterTapButton(
                    label: $"Push next details (id={nextId})",
                    onTap: () =>
                    {
                        RouteData routeData = RouteData.FromLocation(
                            $"{SampleRoutes.NavigatorDetails}?id={nextId}&mode=chain",
                            arguments: $"payload:chain:{nextId}");
                        Navigator.PushNamed(context, routeData.Location, arguments: routeData);
                    },
                    background: new Color(0xFFEAF4FF),
                    foreground: Colors.Black,
                    fontSize: 12,
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8)),
                new CounterTapButton(
                    label: "PopUntil(menu)",
                    onTap: () => Navigator.PopUntil(
                        context,
                        route => route.Settings.Name == SampleRoutes.Menu),
                    background: new Color(0xFFFFF3E0),
                    foreground: Colors.Black,
                    fontSize: 12,
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8)),
                new CounterTapButton(
                    label: "RemoveRouteBelow(current)",
                    onTap: () =>
                    {
                        if (Navigator.CanPop(context) && ModalRoute.MaybeOf(context) is { } currentRoute)
                        {
                            Navigator.RemoveRouteBelow(context, currentRoute);
                        }
                    },
                    background: new Color(0xFFF3E5F5),
                    foreground: Colors.Black,
                    fontSize: 12,
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8)),
                new Row(
                    spacing: 8,
                    children:
                    [
                        new Expanded(
                            child: new CounterTapButton(
                                label: "Start gesture",
                                onTap: () => SetState(() => _userGestureInProgress = true),
                                background: new Color(0xFFE0F7FA),
                                foreground: Colors.Black,
                                fontSize: 12,
                                padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8))),
                        new Expanded(
                            child: new CounterTapButton(
                                label: "Stop gesture",
                                onTap: () => SetState(() => _userGestureInProgress = false),
                                background: new Color(0xFFFFF9C4),
                                foreground: Colors.Black,
                                fontSize: 12,
                                padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8))),
                    ]),
                new CounterTapButton(
                    label: _userGestureInProgress
                        ? "MaybePopFromUserGesture"
                        : "MaybePopFromUserGesture (disabled)",
                    onTap: _userGestureInProgress ? () => _ = Navigator.MaybePop(context) : null,
                    background: new Color(0xFFD7CCC8),
                    foreground: Colors.Black,
                    fontSize: 12,
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8)),
                new CounterTapButton(
                    label: "Back (MaybePop)",
                    onTap: () => Navigator.MaybePop(context),
                    background: MaterialColors.Blue,
                    foreground: Colors.White,
                    fontSize: 12,
                    padding: EdgeInsets.Symmetric(horizontal: 10, vertical: 8)),
            ]);
    }

    private string GetQuery(string key)
    {
        return Data.QueryParameters.TryGetValue(key, out string? value)
            ? value
            : "-";
    }
}
