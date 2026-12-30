import 'package:material_ui/material_ui.dart';

class FloatingActionButtonDemoPage extends StatefulWidget {
  const FloatingActionButtonDemoPage({super.key});

  @override
  State<FloatingActionButtonDemoPage> createState() =>
      _FloatingActionButtonDemoPageState();
}

class _FloatingActionButtonDemoPageState
    extends State<FloatingActionButtonDemoPage> {
  bool _enabled = true;
  bool _extendedOpen = true;
  bool _useMaterial3 = true;
  bool _useExpressive = false;
  bool _dockedLocation = false;
  int _regularTaps = 0;
  int _smallTaps = 0;
  int _largeTaps = 0;
  int _extendedTaps = 0;
  int _themedTaps = 0;

  @override
  Widget build(BuildContext context) {
    final ThemeData ambientTheme = Theme.of(context);
    final ThemeData modeData =
        ThemeData.from(
          colorScheme: ambientTheme.colorScheme,
          textTheme: ambientTheme.textTheme,
          useMaterial3: _useMaterial3,
        ).copyWith(
          floatingActionButtonTheme: FloatingActionButtonThemeData(
            variant: _useExpressive ? StyleVariant.material3Expressive : null,
          ),
        );
    final ThemeData themedData = modeData.copyWith(
      floatingActionButtonTheme: modeData.floatingActionButtonTheme.copyWith(
        foregroundColor: Colors.white,
        backgroundColor: const Color(0xFF00639B),
        sizeConstraints: const BoxConstraints.tightFor(width: 64, height: 64),
        extendedSizeConstraints: const BoxConstraints.tightFor(height: 60),
      ),
    );

    return Theme(
      data: modeData,
      child: SingleChildScrollView(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: 10,
          children: <Widget>[
            const Text(
              'FloatingActionButton baseline',
              style: TextStyle(fontSize: 20, color: Colors.black),
            ),
            const Text(
              'Regular/small/large/extended FAB defaults, elevation states, and theme overrides.',
              style: TextStyle(fontSize: 14, color: Colors.black54),
            ),
            Wrap(
              spacing: 8,
              runSpacing: 8,
              children: <Widget>[
                _buildControlButton(
                  label: _enabled ? 'Enabled' : 'Disabled',
                  onTap: _toggleEnabled,
                  width: 108,
                  background: const Color(0xFFE9F0FF),
                ),
                _buildControlButton(
                  label: _extendedOpen ? 'Extended: open' : 'Extended: icon',
                  onTap: _toggleExtended,
                  width: 146,
                  background: const Color(0xFFEAE4FF),
                ),
                _buildControlButton(
                  label: _useMaterial3 ? 'Material 3' : 'Material 2',
                  onTap: _toggleMaterialMode,
                  width: 104,
                  background: const Color(0xFFE4F3E8),
                ),
                _buildControlButton(
                  label: _useExpressive
                      ? 'Variant: expressive'
                      : 'Variant: default',
                  onTap: _toggleVariant,
                  width: 152,
                  background: const Color(0xFFFFE4F0),
                ),
                _buildControlButton(
                  label: _dockedLocation
                      ? 'Location: centerDocked'
                      : 'Location: centerFloat',
                  onTap: _toggleLocation,
                  width: 190,
                  background: const Color(0xFFFFE7D6),
                ),
                _buildControlButton(
                  label: 'Reset',
                  onTap: _resetCounters,
                  width: 88,
                  background: const Color(0xFFF3E8D8),
                ),
              ],
            ),
            Text(
              'mode=${_useMaterial3 ? 'M3' : 'M2'}, '
              'variant=${_useExpressive ? 'expressive' : 'default'}, enabled=$_enabled, '
              'extended=${_extendedOpen ? 'open' : 'icon'}, regular=$_regularTaps, '
              'small=$_smallTaps, large=$_largeTaps, extendedTaps=$_extendedTaps, '
              'themed=$_themedTaps, '
              'location=${_dockedLocation ? 'centerDocked' : 'centerFloat'}',
              style: const TextStyle(fontSize: 12, color: Colors.blueGrey),
            ),
            SizedBox(
              height: 160,
              child: Scaffold(
                body: const Center(
                  child: Text('Scaffold: animated FAB location'),
                ),
                bottomNavigationBar: const BottomAppBar(
                  shape: CircularNotchedRectangle(),
                  notchMargin: 6,
                ),
                floatingActionButtonLocation: _dockedLocation
                    ? FloatingActionButtonLocation.centerDocked
                    : FloatingActionButtonLocation.centerFloat,
                floatingActionButton: FloatingActionButton(
                  onPressed: _enabled ? _onRegularTap : null,
                  tooltip: 'Center float action',
                  child: const Icon(Icons.add),
                ),
              ),
            ),
            Column(
              mainAxisSize: MainAxisSize.min,
              spacing: 8,
              children: <Widget>[
                _buildProbeCard(
                  title: 'Regular',
                  subtitle: '56x56',
                  fab: FloatingActionButton(
                    onPressed: _enabled ? _onRegularTap : null,
                    heroTag: null,
                    child: const Icon(Icons.add),
                  ),
                ),
                _buildProbeCard(
                  title: 'Small',
                  subtitle: '40x40',
                  fab: FloatingActionButton.small(
                    onPressed: _enabled ? _onSmallTap : null,
                    heroTag: null,
                    child: const Icon(Icons.menu),
                  ),
                ),
                _buildProbeCard(
                  title: 'Large',
                  subtitle: '96x96',
                  fab: FloatingActionButton.large(
                    onPressed: _enabled ? _onLargeTap : null,
                    heroTag: null,
                    child: const Icon(Icons.star),
                  ),
                ),
              ],
            ),
            _buildProbeCard(
              title: 'Extended',
              subtitle: 'label + icon / collapsed icon',
              fab: FloatingActionButton.extended(
                onPressed: _enabled ? _onExtendedTap : null,
                heroTag: null,
                isExtended: _extendedOpen,
                icon: const Icon(Icons.add),
                label: const Text('Create'),
              ),
            ),
            Theme(
              data: themedData,
              child: _buildProbeCard(
                title: 'Theme override',
                subtitle: 'FloatingActionButtonTheme colors + size',
                fab: FloatingActionButton(
                  onPressed: _enabled ? _onThemedTap : null,
                  heroTag: null,
                  child: const Icon(Icons.info_outline),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildProbeCard({
    required String title,
    required String subtitle,
    required Widget fab,
  }) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
      decoration: BoxDecoration(
        color: const Color(0xFFF1F4F9),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: const Color(0xFFD6DEEA), width: 1),
      ),
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: 8,
        children: <Widget>[
          Text(
            title,
            style: const TextStyle(fontSize: 13, color: Colors.black),
          ),
          Text(
            subtitle,
            style: const TextStyle(fontSize: 12, color: Colors.black54),
          ),
          SizedBox(height: 112, child: Center(child: fab)),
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

  void _toggleEnabled() {
    setState(() {
      _enabled = !_enabled;
    });
  }

  void _toggleExtended() {
    setState(() {
      _extendedOpen = !_extendedOpen;
    });
  }

  void _toggleMaterialMode() {
    setState(() {
      _useMaterial3 = !_useMaterial3;
    });
  }

  void _toggleVariant() {
    setState(() {
      _useExpressive = !_useExpressive;
    });
  }

  void _toggleLocation() {
    setState(() {
      _dockedLocation = !_dockedLocation;
    });
  }

  void _resetCounters() {
    setState(() {
      _enabled = true;
      _extendedOpen = true;
      _useMaterial3 = true;
      _useExpressive = false;
      _dockedLocation = false;
      _regularTaps = 0;
      _smallTaps = 0;
      _largeTaps = 0;
      _extendedTaps = 0;
      _themedTaps = 0;
    });
  }

  void _onRegularTap() {
    setState(() {
      _regularTaps += 1;
    });
  }

  void _onSmallTap() {
    setState(() {
      _smallTaps += 1;
    });
  }

  void _onLargeTap() {
    setState(() {
      _largeTaps += 1;
    });
  }

  void _onExtendedTap() {
    setState(() {
      _extendedTaps += 1;
    });
  }

  void _onThemedTap() {
    setState(() {
      _themedTaps += 1;
    });
  }
}
