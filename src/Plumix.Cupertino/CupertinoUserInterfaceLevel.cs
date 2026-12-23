using Plumix.Foundation;
using Plumix.Widgets;

namespace Plumix.Cupertino;

// Dart parity source: cupertino_ui/lib/src/interface_level.dart

/// <summary>The interface elevations a <see cref="CupertinoDynamicColor"/> can resolve against.</summary>
public enum CupertinoUserInterfaceLevelData
{
    /// <summary>The level of the window's base content.</summary>
    Base,

    /// <summary>The level of content visually above <see cref="Base"/>.</summary>
    Elevated,
}

/// <summary>Establishes the visual elevation used by descendant dynamic-color resolution.</summary>
public sealed class CupertinoUserInterfaceLevel : InheritedWidget
{
    public CupertinoUserInterfaceLevel(
        CupertinoUserInterfaceLevelData data,
        Widget child,
        Key? key = null) : base(child, key)
    {
        Data = data;
    }

    public CupertinoUserInterfaceLevelData Data { get; }

    public override bool UpdateShouldNotify(InheritedWidget oldWidget)
    {
        return ((CupertinoUserInterfaceLevel)oldWidget).Data != Data;
    }

    public static CupertinoUserInterfaceLevelData Of(BuildContext context)
    {
        return MaybeOf(context)
               ?? throw new FlutterError(
                   "CupertinoUserInterfaceLevel.of() called with a context that does not contain a "
                   + "CupertinoUserInterfaceLevel.\n"
                   + "No CupertinoUserInterfaceLevel ancestor could be found starting from the context that was "
                   + "passed to CupertinoUserInterfaceLevel.of(). This can happen because you do not have a "
                   + "WidgetsApp or MaterialApp widget (those widgets introduce a CupertinoUserInterfaceLevel), or "
                   + "it can happen if the context you use comes from a widget above those widgets.\n"
                   + "The context used was:\n"
                   + $"  {context}");
    }

    public static CupertinoUserInterfaceLevelData? MaybeOf(BuildContext context)
    {
        return context.DependOnInheritedWidgetOfExactType<CupertinoUserInterfaceLevel>()?.Data;
    }

    public override void DebugFillProperties(DiagnosticPropertiesBuilder properties)
    {
        base.DebugFillProperties(properties);
        properties.Add(new EnumProperty<CupertinoUserInterfaceLevelData>("user interface level", Data));
    }
}
