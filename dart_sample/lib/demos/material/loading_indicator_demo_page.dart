import 'dart:math' as math;
import 'dart:ui';

import 'package:material_ui/material_ui.dart';

class LoadingIndicatorDemoPage extends StatefulWidget {
  const LoadingIndicatorDemoPage({super.key});

  @override
  State<LoadingIndicatorDemoPage> createState() =>
      _LoadingIndicatorDemoPageState();
}

class _LoadingIndicatorDemoPageState extends State<LoadingIndicatorDemoPage> {
  static final List<RoundedPolygon> _customPolygons = <RoundedPolygon>[
    MaterialShapes.square,
    MaterialShapes.heart,
    MaterialShapes.triangle,
  ];

  bool _determinate = false;
  bool _useThemeOverrides = false;
  bool _useWidgetOverrides = false;
  bool _useCustomPolygons = false;
  double _progress = 0.35;

  @override
  Widget build(BuildContext context) {
    final ThemeData theme = Theme.of(context).copyWith(
      loadingIndicatorTheme: _useThemeOverrides
          ? LoadingIndicatorThemeData(
              color: const Color(0xFF1565C0),
              containerColor: const Color(0xFFC5CAE9),
              containerShape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(12),
              ),
              constraints: const BoxConstraints.tightFor(width: 64, height: 64),
            )
          : const LoadingIndicatorThemeData(),
    );

    return Theme(
      data: theme,
      child: SingleChildScrollView(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: 10,
          children: <Widget>[
            const Text(
              'LoadingIndicator',
              style: TextStyle(fontSize: 20, color: Colors.black),
            ),
            const Text(
              'Morphing shapes for short waits: default and contained, determinate and indeterminate, '
              'theme/widget precedence, custom polygons and pull to refresh.',
              style: TextStyle(fontSize: 14, color: Color(0x8A000000)),
            ),
            Wrap(
              spacing: 8,
              runSpacing: 8,
              children: <Widget>[
                _buildControlButton(
                  label: _determinate ? 'Determinate' : 'Indeterminate',
                  onTap: () => setState(() => _determinate = !_determinate),
                  width: 132,
                  background: const Color(0xFFE8F5E9),
                ),
                _buildControlButton(
                  label: _useThemeOverrides ? 'Theme on' : 'Theme off',
                  onTap: () =>
                      setState(() => _useThemeOverrides = !_useThemeOverrides),
                  width: 112,
                  background: const Color(0xFFEAF6F7),
                ),
                _buildControlButton(
                  label: _useWidgetOverrides ? 'Widget on' : 'Widget off',
                  onTap: () => setState(
                    () => _useWidgetOverrides = !_useWidgetOverrides,
                  ),
                  width: 118,
                  background: const Color(0xFFF0E8FF),
                ),
                _buildControlButton(
                  label: _useCustomPolygons
                      ? 'Polygons: custom'
                      : 'Polygons: default',
                  onTap: () =>
                      setState(() => _useCustomPolygons = !_useCustomPolygons),
                  width: 150,
                  background: const Color(0xFFE9F0FF),
                ),
                _buildControlButton(
                  label: '-',
                  onTap: () =>
                      setState(() => _progress = math.max(0, _progress - 0.1)),
                  width: 42,
                  background: const Color(0xFFFFF3E0),
                ),
                _buildControlButton(
                  label: '+',
                  onTap: () =>
                      setState(() => _progress = math.min(1, _progress + 0.1)),
                  width: 42,
                  background: const Color(0xFFFFF3E0),
                ),
              ],
            ),
            Text(
              'determinate=$_determinate, '
              'theme=$_useThemeOverrides, '
              'widget=$_useWidgetOverrides, '
              'polygons=${_useCustomPolygons ? 'custom' : 'default'}, '
              'value=${_progress.toStringAsFixed(2)}',
              style: const TextStyle(fontSize: 12, color: Color(0xFF607D8B)),
            ),
            _buildPreviewCard(
              title: 'Default',
              subtitle: 'The morphing shape on its own',
              indicator: _buildIndicator(),
            ),
            _buildPreviewCard(
              title: 'Contained',
              subtitle: 'The morphing shape on top of a container',
              indicator: _buildContainedIndicator(),
            ),
            _buildPreviewCard(
              title: 'Larger parent',
              subtitle: 'The shape keeps its ratio to the shortest side',
              indicator: SizedBox(
                width: 140,
                height: 84,
                child: _buildContainedIndicator(),
              ),
            ),
            const Text(
              'Pull to refresh',
              style: TextStyle(fontSize: 14, color: Colors.black),
            ),
            const Text(
              'Pull the list down, or press the button: the determinate indicator turns indeterminate.',
              style: TextStyle(fontSize: 12, color: Color(0x8A000000)),
            ),
            const SizedBox(height: 280, child: _PullToRefreshSample()),
          ],
        ),
      ),
    );
  }

  Widget _buildIndicator() {
    return LoadingIndicator(
      value: _determinate ? _progress : null,
      color: _useWidgetOverrides ? const Color(0xFFB71C1C) : null,
      constraints: _useWidgetOverrides
          ? const BoxConstraints.tightFor(width: 80, height: 80)
          : null,
      polygons: _useCustomPolygons ? _customPolygons : null,
      semanticsLabel: 'Default loading',
    );
  }

  Widget _buildContainedIndicator() {
    return LoadingIndicator.contained(
      value: _determinate ? _progress : null,
      color: _useWidgetOverrides ? const Color(0xFFB71C1C) : null,
      containerColor: _useWidgetOverrides ? const Color(0xFFFFCDD2) : null,
      containerShape: _useWidgetOverrides
          ? BeveledRectangleBorder(borderRadius: BorderRadius.circular(16))
          : null,
      constraints: _useWidgetOverrides
          ? const BoxConstraints.tightFor(width: 80, height: 80)
          : null,
      polygons: _useCustomPolygons ? _customPolygons : null,
      semanticsLabel: 'Contained loading',
    );
  }

  Widget _buildPreviewCard({
    required String title,
    required String subtitle,
    required Widget indicator,
  }) {
    return Container(
      color: const Color(0xFFF7F9FC),
      padding: const EdgeInsets.all(12),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: <Widget>[
          Text(
            title,
            style: const TextStyle(fontSize: 14, color: Colors.black),
          ),
          const SizedBox(height: 4),
          Text(
            subtitle,
            style: const TextStyle(fontSize: 12, color: Color(0x8A000000)),
          ),
          const SizedBox(height: 8),
          SizedBox(
            height: 92,
            child: Align(alignment: Alignment.center, child: indicator),
          ),
        ],
      ),
    );
  }

  Widget _buildControlButton({
    required String label,
    required VoidCallback onTap,
    required double width,
    required Color background,
  }) {
    return SizedBox(
      width: width,
      child: TextButton(
        onPressed: onTap,
        style: TextButton.styleFrom(
          backgroundColor: background,
          foregroundColor: Colors.black,
          minimumSize: const Size(0, 36),
          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
        ),
        child: Text(label, style: const TextStyle(fontSize: 12)),
      ),
    );
  }
}

enum _RefreshStatus {
  /// The list is at rest, or being pulled.
  idle,

  /// The list was released or refreshed with the button, and is refreshing.
  refreshing,

  /// The list has refreshed, and the indicator is fading out.
  finishing,
}

/// The pull to refresh sample of [LoadingIndicator]
/// (material_ui/example/lib/loading_indicator/loading_indicator.1.dart),
/// without its app bar.
class _PullToRefreshSample extends StatefulWidget {
  const _PullToRefreshSample();

  @override
  State<_PullToRefreshSample> createState() => _PullToRefreshSampleState();
}

class _PullToRefreshSampleState extends State<_PullToRefreshSample> {
  /// How far the list is pulled down past its top. It changes on every frame
  /// of a pull, so only the indicator listens to it, instead of the whole
  /// sample rebuilding.
  final ValueNotifier<double> _pullDistance = ValueNotifier<double>(0.0);

  _RefreshStatus _status = _RefreshStatus.idle;

  /// How far the list was pulled at the last drag update, or null while it is
  /// not being dragged.
  double? _draggedPullDistance;

  /// How far the list was pulled when it was released, which the indicator
  /// keeps showing while refreshing.
  double _releasedPullDistance = 0.0;

  int _itemCount = 15;

  @override
  void dispose() {
    _pullDistance.dispose();
    super.dispose();
  }

  Future<void> _refresh({double pullDistance = 0.0}) async {
    if (_status != _RefreshStatus.idle) {
      return;
    }

    setState(() {
      _status = _RefreshStatus.refreshing;
      _releasedPullDistance = pullDistance;
    });

    await Future<void>.delayed(const Duration(seconds: 3));
    if (!mounted) {
      return;
    }

    setState(() {
      _itemCount += 5;
      _status = _RefreshStatus.finishing;
    });
  }

  void _handleIndicatorFadedOut() {
    if (_status == _RefreshStatus.finishing) {
      setState(() => _status = _RefreshStatus.idle);
    }
  }

  bool _handleScrollNotification(ScrollNotification notification) {
    if (notification.depth != 0) {
      return false;
    }

    final ScrollMetrics metrics = notification.metrics;
    _pullDistance.value = metrics.minScrollExtent - metrics.pixels;

    // Scroll updates caused by a drag carry its details. Other notifications,
    // such as overscrolls, keep the list's dragging state as it was.
    final bool isDragging = switch (notification) {
      ScrollUpdateNotification(:final DragUpdateDetails? dragDetails) =>
        dragDetails != null,
      ScrollEndNotification() => false,
      _ => _draggedPullDistance != null,
    };

    if (_status != _RefreshStatus.idle) {
      return false;
    }

    if (isDragging) {
      _draggedPullDistance = _pullDistance.value;
    } else if (_draggedPullDistance case final double releasedPullDistance) {
      // The list was let go of. Pushing it back up above the refresh distance
      // before letting go cancels the refresh.
      _draggedPullDistance = null;
      if (releasedPullDistance >= _PullToRefreshIndicator.refreshDistance) {
        _refresh(pullDistance: releasedPullDistance);
      }
    }

    return false;
  }

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: <Widget>[
        Row(
          children: <Widget>[
            // Provides an accessible alternative to pulling the list.
            IconButton(
              onPressed: _refresh,
              tooltip: 'Refresh',
              icon: const Icon(Icons.refresh),
            ),
            Text(
              'items=$_itemCount',
              style: const TextStyle(fontSize: 12, color: Color(0xFF607D8B)),
            ),
          ],
        ),
        Expanded(
          child: Stack(
            alignment: Alignment.topCenter,
            children: <Widget>[
              NotificationListener<ScrollNotification>(
                onNotification: _handleScrollNotification,
                child: ListView.builder(
                  physics: const _PullToRefreshScrollPhysics(
                    parent: AlwaysScrollableScrollPhysics(),
                  ),
                  itemCount: _itemCount,
                  itemExtent: 44,
                  itemBuilder: (BuildContext context, int index) => Container(
                    color: index.isEven
                        ? Colors.white
                        : const Color(0xFFF5F7FA),
                    padding: const EdgeInsets.symmetric(
                      horizontal: 12,
                      vertical: 10,
                    ),
                    child: Text(
                      'Item ${_itemCount - index}',
                      style: const TextStyle(fontSize: 13, color: Colors.black),
                    ),
                  ),
                ),
              ),
              ValueListenableBuilder<double>(
                valueListenable: _pullDistance,
                builder:
                    (BuildContext context, double pullDistance, Widget? child) {
                      return _PullToRefreshIndicator(
                        status: _status,
                        pullDistance: pullDistance,
                        releasedPullDistance: _releasedPullDistance,
                        onFadedOut: _handleIndicatorFadedOut,
                      );
                    },
              ),
            ],
          ),
        ),
      ],
    );
  }
}

/// The loading indicator above the list, which follows the pull and shows the
/// refresh.
class _PullToRefreshIndicator extends StatelessWidget {
  const _PullToRefreshIndicator({
    required this.status,
    required this.pullDistance,
    required this.releasedPullDistance,
    required this.onFadedOut,
  });

  /// How far the list has to be pulled down for a release to refresh it.
  static const double refreshDistance = 80.0;

  final _RefreshStatus status;
  final double pullDistance;
  final double releasedPullDistance;
  final VoidCallback onFadedOut;

  @override
  Widget build(BuildContext context) {
    final bool isPulling = status == _RefreshStatus.idle;
    // Goes from 0.0 to 1.0 as the list is pulled down to the refresh distance,
    // and keeps growing if it is pulled further.
    final double pullProgress = math.max(pullDistance, 0.0) / refreshDistance;
    final double releasedPullProgress = releasedPullDistance / refreshDistance;

    // The indicator rests 8 pixels below the top of the list, and moves a
    // third as far as the list does.
    final double offset = 8.0 + math.max(pullDistance, -8.0) / 3;

    final double opacity = switch (status) {
      // Fades in over the first tenth of the pull.
      _RefreshStatus.idle => math.min(pullProgress * 10, 1.0),
      _RefreshStatus.refreshing => 1.0,
      _RefreshStatus.finishing => 0.0,
    };

    // Grows from half its size over the first half of the pull, and keeps its
    // full size once refreshing.
    final double scale = isPulling
        ? lerpDouble(
            0.5,
            1.0,
            Curves.linearToEaseOut.transform(math.min(pullProgress * 2, 1.0)),
          )!
        : 1.0;

    // A determinate indicator stops at a value of 1.0, so pulling further
    // keeps it rotating to show that the pull is still being tracked.
    final double overPull = math.max(
      (isPulling ? pullProgress : releasedPullProgress) - 1.0,
      0.0,
    );

    return Transform.translate(
      offset: Offset(0.0, offset),
      child: AnimatedOpacity(
        opacity: opacity,
        // Follows the pull right away, but fades in and out when refreshing
        // with the button and when the refresh is done.
        duration: isPulling ? Duration.zero : Durations.short2,
        onEnd: onFadedOut,
        child: Transform.scale(
          scale: scale,
          child: Transform.rotate(
            angle: -overPull * math.pi,
            // When released, the indicator turns indeterminate. Its last
            // determinate shape is the first indeterminate one, and it keeps
            // its rotation, so it carries on without a seam.
            child: LoadingIndicator.contained(
              value: isPulling ? pullProgress : null,
              semanticsLabel: isPulling ? 'Pull to refresh' : 'Refreshing',
            ),
          ),
        ),
      ),
    );
  }
}

/// Lets the list be pulled down past its top on every platform, and springs it
/// back with a little bounce when it is released.
class _PullToRefreshScrollPhysics extends BouncingScrollPhysics {
  const _PullToRefreshScrollPhysics({super.parent});

  @override
  _PullToRefreshScrollPhysics applyTo(ScrollPhysics? ancestor) {
    return _PullToRefreshScrollPhysics(parent: buildParent(ancestor));
  }

  @override
  SpringDescription get spring => Springs.expressiveFastSpatial;
}
