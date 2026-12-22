using System.Collections;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Plumix.UI;
using Plumix.Widgets;

// C#-only host infrastructure: the platform side of `flutter/menu`.
// Reference: flutter/engine/src/flutter/shell/platform/darwin/macos/framework/Source/FlutterMenuPlugin.mm. The engine
// has this plugin on macOS only, and so does this host. Avalonia owns NSApp.mainMenu, so the menus go through its
// NativeMenu: the first top-level menu becomes the application menu, the others the menu of every window.

namespace Plumix;

/// <summary>Shows the framework's <c>PlatformMenuBar</c> as the macOS menu bar.</summary>
internal static class HostMenuPlugin
{
    private const string AppName = "APP_NAME";

    // kFlutterShortcutModifier…
    private const int ModifierMeta = 1 << 0;
    private const int ModifierShift = 1 << 1;
    private const int ModifierAlt = 1 << 2;
    private const int ModifierControl = 1 << 3;

    // kFlutterKeyIdPlaneMask, kFlutterKeyIdValueMask: keys of the Unicode plane are their character.
    private const long KeyIdPlaneMask = 0xff00000000;
    private const long KeyIdValueMask = 0x00ffffffff;

    private static readonly Lazy<Dictionary<long, Key>> s_keys = new(BuildKeyTable);

    private static IList? s_menus;

    // The application menu's items before the framework's first menu, with Avalonia's Services submenu.
    private static List<NativeMenuItemBase>? s_defaultApplicationMenu;

    /// <summary>Answers the channel where the desktop embedder does: a macOS desktop application.</summary>
    public static void Attach(Func<IEnumerable<Window>> windows)
    {
        if (OperatingSystem.IsMacOS()
            && Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime)
        {
            SystemChannels.Menu.SetPlatformMethodCallHandler(call => Handle(call, windows));
        }
    }

    public static void Detach() => SystemChannels.Menu.SetPlatformMethodCallHandler(null);

    /// <summary>Gives a window that opened later the current menus.</summary>
    public static void WindowAttached(Window window)
    {
        if (s_menus is { Count: > 1 } menus)
        {
            SetWindowMenu(window, menus);
        }
    }

    internal static Task<object?> Handle(MethodCall call, Func<IEnumerable<Window>> windows)
    {
        switch (call.Method)
        {
            case "Menu.isPluginAvailable":
                return Task.FromResult<object?>(true);
            case "Menu.setMenus":
                // There is one menu configuration, named "0", as in the engine.
                s_menus = ((IDictionary)call.Arguments!)["0"] as IList ?? Array.Empty<object?>();
                SetMenus(s_menus, windows());
                return Task.FromResult<object?>(null);
            default:
                throw new MissingPluginException(call.Method);
        }
    }

    private static void SetMenus(IList menus, IEnumerable<Window> windows)
    {
        if (Application.Current is { } application)
        {
            // Changed in place: Avalonia exports the menu it found at startup and watches its items.
            NativeMenu applicationMenu = NativeMenu.GetMenu(application) ?? new NativeMenu();
            s_defaultApplicationMenu ??= [.. applicationMenu.Items];
            applicationMenu.Items.Clear();
            IEnumerable<NativeMenuItemBase> items = menus.Count == 0
                ? s_defaultApplicationMenu
                : TakeChildren((IDictionary)menus[0]!);
            foreach (NativeMenuItemBase item in items)
            {
                applicationMenu.Add(item);
            }

            if (menus.Count > 0)
            {
                ReportOpenAndClose(applicationMenu, (IDictionary)menus[0]!);
            }

            if (NativeMenu.GetMenu(application) is null)
            {
                NativeMenu.SetMenu(application, applicationMenu);
            }
        }

        foreach (Window window in windows)
        {
            SetWindowMenu(window, menus);
        }
    }

    // Changed in place too: Avalonia's exporter takes only one menu instance per window.
    private static void SetWindowMenu(Window window, IList menus)
    {
        NativeMenu? current = NativeMenu.GetMenu(window);
        NativeMenu menu = current ?? new NativeMenu();
        menu.Items.Clear();
        foreach (IDictionary representation in menus.Cast<object?>().Skip(1).OfType<IDictionary>())
        {
            if (BuildItem(representation) is { } item)
            {
                menu.Add(item);
            }
        }

        if (current is null)
        {
            NativeMenu.SetMenu(window, menu);
        }
    }

    /// <summary>A menu with one item per serialized <c>PlatformMenuItem</c>.</summary>
    internal static NativeMenu BuildMenu(IEnumerable<object?> representations)
    {
        var menu = new NativeMenu();
        foreach (IDictionary representation in representations.OfType<IDictionary>())
        {
            if (BuildItem(representation) is { } item)
            {
                menu.Add(item);
            }
        }

        return menu;
    }

    private static List<NativeMenuItemBase> TakeChildren(IDictionary representation)
    {
        var items = new List<NativeMenuItemBase>();
        foreach (object? child in representation["children"] as IList ?? Array.Empty<object?>())
        {
            if (BuildItem((IDictionary)child!) is { } item)
            {
                items.Add(item);
            }
        }

        return items;
    }

    // menuItemFromFlutterRepresentation.
    private static NativeMenuItemBase? BuildItem(IDictionary representation)
    {
        if (representation["isDivider"] is true)
        {
            return new NativeMenuItemSeparator();
        }

        if (ToInt64(representation["platformProvidedMenu"]) is { } providedMenu)
        {
            return BuildPlatformProvidedItem((PlatformProvidedMenuItemType)providedMenu);
        }

        var item = new NativeMenuItem(ReplaceAppName(representation["label"] as string))
        {
            Gesture = BuildGesture(representation),
            IsEnabled = representation["enabled"] is not false,
        };
        if (representation["tooltip"] is string tooltip)
        {
            item.ToolTip = ReplaceAppName(tooltip);
        }

        if (representation["children"] is IList { Count: > 0 } children)
        {
            item.Menu = BuildMenu(children.Cast<object?>());
            ReportOpenAndClose(item.Menu, representation);
        }
        else if (ToInt64(representation["id"]) is { } id)
        {
            item.Click += (_, _) => InvokeFramework("Menu.selectedCallback", id);
        }

        return item;
    }

    // FlutterMenuDelegate.
    private static void ReportOpenAndClose(NativeMenu menu, IDictionary representation)
    {
        if (ToInt64(representation["id"]) is { } id)
        {
            menu.Opening += (_, _) => InvokeFramework("Menu.opened", id);
            menu.Closed += (_, _) => InvokeFramework("Menu.closed", id);
        }
    }

    // GetMacOSProvidedMenus, with the titles and shortcuts of the application template's MainMenu.xib.
    private static NativeMenuItemBase? BuildPlatformProvidedItem(PlatformProvidedMenuItemType type)
    {
        const KeyModifiers command = KeyModifiers.Meta;
        return type switch
        {
            PlatformProvidedMenuItemType.About => Provided("About APP_NAME", "orderFrontStandardAboutPanel:"),
            PlatformProvidedMenuItemType.Quit => BuildQuitItem(),
            PlatformProvidedMenuItemType.ServicesSubmenu => FindServicesItem(),
            PlatformProvidedMenuItemType.Hide => Provided("Hide APP_NAME", "hide:", new KeyGesture(Key.H, command)),
            PlatformProvidedMenuItemType.HideOtherApplications => Provided(
                "Hide Others", "hideOtherApplications:", new KeyGesture(Key.H, command | KeyModifiers.Alt)),
            PlatformProvidedMenuItemType.ShowAllApplications => Provided("Show All", "unhideAllApplications:"),
            PlatformProvidedMenuItemType.StartSpeaking => Provided("Start Speaking", "startSpeaking:"),
            PlatformProvidedMenuItemType.StopSpeaking => Provided("Stop Speaking", "stopSpeaking:"),
            PlatformProvidedMenuItemType.ToggleFullScreen => Provided(
                "Enter Full Screen", "toggleFullScreen:", new KeyGesture(Key.F, command | KeyModifiers.Control)),
            PlatformProvidedMenuItemType.MinimizeWindow => Provided(
                "Minimize", "performMiniaturize:", new KeyGesture(Key.M, command)),
            PlatformProvidedMenuItemType.ZoomWindow => Provided("Zoom", "performZoom:"),
            PlatformProvidedMenuItemType.ArrangeWindowsInFront => Provided("Bring All to Front", "arrangeInFront:"),
            _ => null,
        };
    }

    private static NativeMenuItem Provided(string title, string selector, KeyGesture? gesture = null)
    {
        var item = new NativeMenuItem(ReplaceAppName(title)) { Gesture = gesture };
        item.Click += (_, _) => AppKitActions.Send(selector);
        return item;
    }

    // terminate: asks the application first, as Avalonia's TryShutdown does.
    private static NativeMenuItem BuildQuitItem()
    {
        var item = new NativeMenuItem(ReplaceAppName("Quit APP_NAME"))
        {
            Gesture = new KeyGesture(Key.Q, KeyModifiers.Meta),
        };
        item.Click += (_, _) => DesktopPlatformPlugin.PopSystemNavigator();
        return item;
    }

    // The Services submenu has no selector of its own: it is the first submenu of the default application menu.
    private static NativeMenuItem? FindServicesItem()
    {
        NativeMenuItem? item =
            s_defaultApplicationMenu?.OfType<NativeMenuItem>().FirstOrDefault(item => item.Menu is not null);
        item?.Parent?.Items.Remove(item);
        return item;
    }

    private static KeyGesture? BuildGesture(IDictionary representation)
    {
        Key key;
        KeyModifiers modifiers = KeyModifiers.None;
        if (representation["shortcutCharacter"] is string { Length: > 0 } character)
        {
            // AppKit adds Shift to an upper-case key equivalent.
            modifiers = char.IsUpper(character[0]) ? KeyModifiers.Shift : KeyModifiers.None;
            key = KeyForCharacter(character[0]);
        }
        else if (ToInt64(representation["shortcutTrigger"]) is { } trigger)
        {
            key = s_keys.Value.TryGetValue(trigger, out Key named) ? named
                : (trigger & KeyIdPlaneMask) == 0 ? KeyForCharacter((char)(trigger & KeyIdValueMask))
                : Key.None;
        }
        else
        {
            return null;
        }

        if (key == Key.None)
        {
            return null;
        }

        long flags = ToInt64(representation["shortcutModifiers"]) ?? 0;
        modifiers |= (flags & ModifierMeta) != 0 ? KeyModifiers.Meta : KeyModifiers.None;
        modifiers |= (flags & ModifierShift) != 0 ? KeyModifiers.Shift : KeyModifiers.None;
        modifiers |= (flags & ModifierAlt) != 0 ? KeyModifiers.Alt : KeyModifiers.None;
        modifiers |= (flags & ModifierControl) != 0 ? KeyModifiers.Control : KeyModifiers.None;
        return new KeyGesture(key, modifiers);
    }

    private static Key KeyForCharacter(char character) => char.ToLowerInvariant(character) switch
    {
        >= 'a' and <= 'z' and var letter => Key.A + (letter - 'a'),
        >= '0' and <= '9' and var digit => Key.D0 + (digit - '0'),
        ' ' => Key.Space,
        ',' => Key.OemComma,
        '.' => Key.OemPeriod,
        '-' => Key.OemMinus,
        '=' or '+' => Key.OemPlus,
        ';' => Key.OemSemicolon,
        '/' or '?' => Key.OemQuestion,
        '`' => Key.OemTilde,
        '[' => Key.OemOpenBrackets,
        ']' => Key.OemCloseBrackets,
        '\\' => Key.OemPipe,
        '\'' => Key.OemQuotes,
        _ => Key.None,
    };

    private static Dictionary<long, Key> BuildKeyTable()
    {
        var keys = new Dictionary<long, Key>();
        foreach (Key key in Enum.GetValues<Key>())
        {
            if (HostKeyboardMap.MapLogicalKey(key) is { } logicalKey)
            {
                keys.TryAdd(logicalKey.KeyId, key);
            }
        }

        return keys;
    }

    private static string ReplaceAppName(string? text) =>
        (text ?? string.Empty).Replace(AppName, Application.Current?.Name ?? "Application", StringComparison.Ordinal);

    private static long? ToInt64(object? value) => value switch
    {
        int number => number,
        long number => number,
        _ => null,
    };

    private static void InvokeFramework(string method, long id) =>
        _ = SystemChannels.Menu.BinaryMessenger.HandlePlatformMessage(
            SystemChannels.Menu.Name,
            SystemChannels.Menu.Codec.EncodeMethodCall(new MethodCall(method, id)),
            callback: null);

    /// <summary>Forgets the menus. Test-only.</summary>
    internal static void ResetForTests()
    {
        s_menus = null;
        s_defaultApplicationMenu = null;
    }

    /// <summary><c>[NSApp sendAction:to:from:]</c>: the action goes along AppKit's responder chain.</summary>
    private static unsafe class AppKitActions
    {
        private const string Library = "/usr/lib/libobjc.A.dylib";

        internal static void Send(string selector)
        {
            // Resolved at run time, as DesktopPlatformPlugin's NSBeep: other platforms link this assembly too.
            if (!NativeLibrary.TryLoad(Library, out IntPtr library)
                || !NativeLibrary.TryGetExport(library, "objc_getClass", out IntPtr getClass)
                || !NativeLibrary.TryGetExport(library, "sel_registerName", out IntPtr registerName)
                || !NativeLibrary.TryGetExport(library, "objc_msgSend", out IntPtr send))
            {
                return;
            }

            IntPtr applicationClass = Call(getClass, "NSApplication");
            IntPtr application = ((delegate* unmanaged<IntPtr, IntPtr, IntPtr>)send)(
                applicationClass, Call(registerName, "sharedApplication"));
            _ = ((delegate* unmanaged<IntPtr, IntPtr, IntPtr, IntPtr, IntPtr, byte>)send)(
                application, Call(registerName, "sendAction:to:from:"), Call(registerName, selector), 0, application);
        }

        private static IntPtr Call(IntPtr function, string name)
        {
            IntPtr text = Marshal.StringToCoTaskMemUTF8(name);
            try
            {
                return ((delegate* unmanaged<IntPtr, IntPtr>)function)(text);
            }
            finally
            {
                Marshal.FreeCoTaskMem(text);
            }
        }
    }
}
