using Plumix.Foundation;
using Plumix.Gestures;
using Plumix.Material;
using Plumix.Painting;
using Plumix.Physics;
using Plumix.Rendering;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;
using static Plumix.Tests.DartTestKit;
using static Plumix.Tests.UpstreamDartTestExtensions;

// Dart parity source: flutter/packages/flutter/test/widgets/platform_menu_bar_test.dart (Flutter 3.47.0)

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class PlatformMenuBarUpstreamDartParityTests : UpstreamDartTestBase
{
    private FakeMenuChannel _fakeMenuChannel = null!;

    private PlatformMenuDelegate _originalDelegate = null!;

    private DefaultPlatformMenuDelegate _delegate = null!;

    private readonly List<string> _selected = [];

    private readonly List<string> _opened = [];

    private readonly List<string> _closed = [];

    private void OnSelected(string item)
    {
        _selected.Add(item);
    }

    private void OnOpen(string item)
    {
        _opened.Add(item);
    }

    private void OnClose(string item)
    {
        _closed.Add(item);
    }

    private void SetUp()
    {
        _fakeMenuChannel = new FakeMenuChannel(_ => Task.CompletedTask);
        _delegate = new DefaultPlatformMenuDelegate(channel: _fakeMenuChannel);
        _originalDelegate = WidgetsBinding.Instance.PlatformMenuDelegate;
        WidgetsBinding.Instance.PlatformMenuDelegate = _delegate;
        _selected.Clear();
        _opened.Clear();
        _closed.Clear();
    }

    private void TearDown()
    {
        WidgetsBinding.Instance.PlatformMenuDelegate = _originalDelegate;
    }

    [Fact(DisplayName = "PlatformMenuBar basic menu structure is transmitted to platform using onSelected")]
    public void UsingOnSelected()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new PlatformMenuBar(
            menus: CreateTestMenus(
                onSelected: OnSelected,
                onOpen: OnOpen,
                onClose: OnClose,
                shortcuts: new Dictionary<string, IMenuSerializableShortcut>
                {
                    [SubSubMenu10[0].label] = new SingleActivator(LogicalKeyboardKey.KeyA, control: true),
                    [SubSubMenu10[1].label] = new SingleActivator(LogicalKeyboardKey.KeyB, shift: true),
                    [SubSubMenu10[2].label] = new SingleActivator(LogicalKeyboardKey.KeyC, alt: true),
                    [SubSubMenu10[3].label] = new SingleActivator(LogicalKeyboardKey.KeyD, meta: true),
                }),
            child: new Center(child: new Text("Body")))));

        Assert.Equal("Menu.setMenus", _fakeMenuChannel.OutgoingCalls[^1].Method);
        DartMatchers.DeepEquals(ExpectedStructure, _fakeMenuChannel.OutgoingCalls[^1].Arguments);
    }

    [Fact(DisplayName = "PlatformMenuBar basic menu structure is transmitted to platform using onSelectedIntent")]
    public void UsingOnSelectedIntent()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new PlatformMenuBar(
            menus: CreateTestMenus(
                onSelectedIntent: new DoNothingIntent(),
                onOpen: OnOpen,
                onClose: OnClose,
                shortcuts: new Dictionary<string, IMenuSerializableShortcut>
                {
                    [SubSubMenu10[0].label] = new SingleActivator(LogicalKeyboardKey.KeyA, control: true),
                    [SubSubMenu10[1].label] = new SingleActivator(LogicalKeyboardKey.KeyB, shift: true),
                    [SubSubMenu10[2].label] = new SingleActivator(LogicalKeyboardKey.KeyC, alt: true),
                    [SubSubMenu10[3].label] = new SingleActivator(LogicalKeyboardKey.KeyD, meta: true),
                }),
            child: new Center(child: new Text("Body")))));

        Assert.Equal("Menu.setMenus", _fakeMenuChannel.OutgoingCalls[^1].Method);
        DartMatchers.DeepEquals(ExpectedStructure, _fakeMenuChannel.OutgoingCalls[^1].Arguments);
    }

    [DebugOnlyFact(DisplayName = "PlatformMenuBar asserts when more than one has locked the delegate")]
    public void AssertsWhenMoreThanOneHasLockedTheDelegate()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        tester.PumpWidget(new TestWidgetsApp(home: new PlatformMenuBar(
            menus: [],
            child: new PlatformMenuBar(menus: [], child: new SizedBox()))));
        Assert.IsAssignableFrom<AssertionError>(tester.TakeException());
    }

    [DebugOnlyFact(DisplayName = "PlatformMenuBar reports error when DefaultPlatformMenuDelegate.setMenus fails")]
    public void ReportsErrorWhenDefaultPlatformMenuDelegateSetMenusFails()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        List<FlutterErrorDetails> errors = [];
        FlutterExceptionHandler? originalOnError = FlutterError.OnError;
        FlutterError.OnError = details => errors.Add(details);

        try
        {
            _fakeMenuChannel.Outgoing = call =>
            {
                if (call.Method == "Menu.setMenus")
                {
                    throw new Exception("Failed to set menu");
                }

                return Task.CompletedTask;
            };

            tester.PumpWidget(new TestWidgetsApp(home: new PlatformMenuBar(menus: [], child: new SizedBox())));
            tester.Pump();
            // Allow future to complete
            // setMenus is called twice: once for clearMenus (in initState), and once for _updateMenu.
            Assert.Equal(2, errors.Count);
            Assert.Equal("Failed to set menu", ((Exception)errors[0].Exception).Message);
            Assert.Contains("while setting the platform menu", errors[0].Context!.ToString());
            Assert.Equal("Failed to set menu", ((Exception)errors[1].Exception).Message);
            Assert.Contains("while setting the platform menu", errors[1].Context!.ToString());

            // Trigger dispose, which calls clearMenus again.
            tester.PumpWidget(new Placeholder());
            tester.Pump();

            Assert.Equal(3, errors.Count);
            Assert.Equal("Failed to set menu", ((Exception)errors[2].Exception).Message);
            Assert.Contains("while setting the platform menu", errors[2].Context!.ToString());
        }
        finally
        {
            FlutterError.OnError = originalOnError;
        }
    }

    [Fact(DisplayName = "ShortcutSerialization character constructor")]
    public void CharacterConstructor()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var serialization = ShortcutSerialization.ForCharacter("?");
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["shortcutCharacter"] = "?",
                ["shortcutModifiers"] = 0,
            },
            serialization.ToChannelRepresentation());
        var serializationWithModifiers = ShortcutSerialization.ForCharacter("?", alt: true, control: true, meta: true);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["shortcutCharacter"] = "?",
                ["shortcutModifiers"] = 13,
            },
            serializationWithModifiers.ToChannelRepresentation());
    }

    [Fact(DisplayName = "ShortcutSerialization modifier constructor")]
    public void ModifierConstructor()
    {
        using FrameworkDartTester tester = CreateTester();
        SetUp();
        AddTearDown(TearDown);
        var serialization = ShortcutSerialization.Modifier(LogicalKeyboardKey.Home);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["shortcutTrigger"] = LogicalKeyboardKey.Home.KeyId,
                ["shortcutModifiers"] = 0,
            },
            serialization.ToChannelRepresentation());
        var serializationWithModifiers = ShortcutSerialization.Modifier(
            LogicalKeyboardKey.Home,
            alt: true,
            control: true,
            meta: true,
            shift: true);
        Assert.Equal(
            new Dictionary<string, object?>
            {
                ["shortcutTrigger"] = LogicalKeyboardKey.Home.KeyId,
                ["shortcutModifiers"] = 15,
            },
            serializationWithModifiers.ToChannelRepresentation());
    }

    private static readonly List<(string label, string? tooltip)> MainMenu =
    [
        (label: "Menu 0", tooltip: "Menu 0 Tooltip"),
        (label: "Menu 1", tooltip: null),
        (label: "Menu 2", tooltip: "Menu 2 Tooltip"),
        (label: "Menu 3", tooltip: null),
    ];

    private static readonly List<(string label, string? tooltip)> SubMenu0 =
    [
        (label: "Sub Menu 00", tooltip: "Sub Menu 00 Tooltip"),
    ];

    private static readonly List<(string label, string? tooltip)> SubMenu1 =
    [
        (label: "Sub Menu 10", tooltip: "Sub Menu 10 Tooltip"),
        (label: "Sub Menu 11", tooltip: null),
        (label: "Sub Menu 12", tooltip: "Sub Menu 12 Tooltip"),
    ];

    private static readonly List<(string label, string? tooltip)> SubSubMenu10 =
    [
        (label: "Sub Sub Menu 110", tooltip: null),
        (label: "Sub Sub Menu 111", tooltip: "Sub Sub Menu 111 Tooltip"),
        (label: "Sub Sub Menu 112", tooltip: null),
        (label: "Sub Sub Menu 113", tooltip: "Sub Sub Menu 113 Tooltip"),
    ];

    private static readonly List<(string label, string? tooltip)> SubMenu2 = [(label: "Sub Menu 20", tooltip: null)];

    private static readonly Dictionary<string, object?> ExpectedStructure = new Dictionary<string, object?>
    {
        ["0"] = (List<Dictionary<string, object?>>)
        [
            new Dictionary<string, object?>
            {
                ["id"] = 2,
                ["label"] = "Menu 0",
                ["tooltip"] = "Menu 0 Tooltip",
                ["enabled"] = true,
                ["children"] = (List<Dictionary<string, object?>>)
                [
                    new Dictionary<string, object?>
                    {
                        ["id"] = 1,
                        ["label"] = "Sub Menu 00",
                        ["tooltip"] = "Sub Menu 00 Tooltip",
                        ["enabled"] = true,
                    },
                ],
            },
            new Dictionary<string, object?>
            {
                ["id"] = 18,
                ["label"] = "Menu 1",
                ["enabled"] = true,
                ["children"] = (List<Dictionary<string, object?>>)
                [
                    new Dictionary<string, object?>
                    {
                        ["id"] = 4,
                        ["label"] = "Sub Menu 10",
                        ["tooltip"] = "Sub Menu 10 Tooltip",
                        ["enabled"] = true,
                    },
                    new Dictionary<string, object?>
                    {
                        ["id"] = 5,
                        ["isDivider"] = true,
                    },
                    new Dictionary<string, object?>
                    {
                        ["id"] = 16,
                        ["label"] = "Sub Menu 11",
                        ["enabled"] = true,
                        ["children"] = (List<Dictionary<string, object?>>)
                        [
                            new Dictionary<string, object?>
                            {
                                ["id"] = 7,
                                ["label"] = "Sub Sub Menu 110",
                                ["enabled"] = true,
                                ["shortcutTrigger"] = 97,
                                ["shortcutModifiers"] = 8,
                            },
                            new Dictionary<string, object?>
                            {
                                ["id"] = 8,
                                ["isDivider"] = true,
                            },
                            new Dictionary<string, object?>
                            {
                                ["id"] = 10,
                                ["label"] = "Sub Sub Menu 111",
                                ["tooltip"] = "Sub Sub Menu 111 Tooltip",
                                ["enabled"] = true,
                                ["shortcutTrigger"] = 98,
                                ["shortcutModifiers"] = 2,
                            },
                            new Dictionary<string, object?>
                            {
                                ["id"] = 11,
                                ["isDivider"] = true,
                            },
                            new Dictionary<string, object?>
                            {
                                ["id"] = 12,
                                ["label"] = "Sub Sub Menu 112",
                                ["enabled"] = true,
                                ["shortcutTrigger"] = 99,
                                ["shortcutModifiers"] = 4,
                            },
                            new Dictionary<string, object?>
                            {
                                ["id"] = 13,
                                ["isDivider"] = true,
                            },
                            new Dictionary<string, object?>
                            {
                                ["id"] = 14,
                                ["label"] = "Sub Sub Menu 113",
                                ["tooltip"] = "Sub Sub Menu 113 Tooltip",
                                ["enabled"] = true,
                                ["shortcutTrigger"] = 100,
                                ["shortcutModifiers"] = 1,
                            },
                        ],
                    },
                    new Dictionary<string, object?>
                    {
                        ["id"] = 17,
                        ["label"] = "Sub Menu 12",
                        ["tooltip"] = "Sub Menu 12 Tooltip",
                        ["enabled"] = true,
                    },
                ],
            },
            new Dictionary<string, object?>
            {
                ["id"] = 20,
                ["label"] = "Menu 2",
                ["tooltip"] = "Menu 2 Tooltip",
                ["enabled"] = true,
                ["children"] = (List<Dictionary<string, object?>>)
                [
                    new Dictionary<string, object?>
                    {
                        ["id"] = 19,
                        ["label"] = "Sub Menu 20",
                        ["enabled"] = false,
                    },
                ],
            },
            new Dictionary<string, object?>
            {
                ["id"] = 21,
                ["label"] = "Menu 3",
                ["enabled"] = false,
                ["children"] = (List<Dictionary<string, object?>>)[],
            },
        ],
    };

    private static List<PlatformMenuItem> CreateTestMenus(
        Action<string>? onSelected = null,
        Intent? onSelectedIntent = null,
        Action<string>? onOpen = null,
        Action<string>? onClose = null,
        Dictionary<string, IMenuSerializableShortcut>? shortcuts = null)
    {
        shortcuts ??= new Dictionary<string, IMenuSerializableShortcut>();
        List<PlatformMenuItem> result =
        [
            new PlatformMenu(
                label: MainMenu[0].label,
                tooltip: MainMenu[0].tooltip,
                onOpen: onOpen != null ? () => onOpen(MainMenu[0].label) : null,
                onClose: onClose != null ? () => onClose(MainMenu[0].label) : null,
                menus:
                [
                    new PlatformMenuItem(
                        label: SubMenu0[0].label,
                        tooltip: SubMenu0[0].tooltip,
                        onSelected: onSelected != null ? () => onSelected(SubMenu0[0].label) : null,
                        onSelectedIntent: onSelectedIntent,
                        shortcut: shortcuts.GetValueOrDefault(SubMenu0[0].label)),
                ]),
            new PlatformMenu(
                label: MainMenu[1].label,
                tooltip: MainMenu[1].tooltip,
                onOpen: onOpen != null ? () => onOpen(MainMenu[1].label) : null,
                onClose: onClose != null ? () => onClose(MainMenu[1].label) : null,
                menus:
                [
                    new PlatformMenuItemGroup(
                        members:
                        [
                            new PlatformMenuItem(
                                label: SubMenu1[0].label,
                                tooltip: SubMenu1[0].tooltip,
                                onSelected: onSelected != null ? () => onSelected(SubMenu1[0].label) : null,
                                onSelectedIntent: onSelectedIntent,
                                shortcut: shortcuts.GetValueOrDefault(SubMenu1[0].label)),
                        ]),
                    new PlatformMenu(
                        label: SubMenu1[1].label,
                        tooltip: SubMenu1[1].tooltip,
                        onOpen: onOpen != null ? () => onOpen(SubMenu1[1].label) : null,
                        onClose: onClose != null ? () => onClose(SubMenu1[1].label) : null,
                        menus:
                        [
                            new PlatformMenuItemGroup(
                                members:
                                [
                                    new PlatformMenuItem(
                                        label: SubSubMenu10[0].label,
                                        tooltip: SubSubMenu10[0].tooltip,
                                        onSelected: onSelected != null ? () => onSelected(SubSubMenu10[0].label) : null,
                                        onSelectedIntent: onSelectedIntent,
                                        shortcut: shortcuts.GetValueOrDefault(SubSubMenu10[0].label)),
                                ]),
                            new PlatformMenuItemGroup(
                                members:
                                [
                                    new PlatformMenuItem(
                                        label: SubSubMenu10[1].label,
                                        tooltip: SubSubMenu10[1].tooltip,
                                        onSelected: onSelected != null ? () => onSelected(SubSubMenu10[1].label) : null,
                                        onSelectedIntent: onSelectedIntent,
                                        shortcut: shortcuts.GetValueOrDefault(SubSubMenu10[1].label)),
                                ]),
                            new PlatformMenuItem(
                                label: SubSubMenu10[2].label,
                                tooltip: SubSubMenu10[2].tooltip,
                                onSelected: onSelected != null ? () => onSelected(SubSubMenu10[2].label) : null,
                                onSelectedIntent: onSelectedIntent,
                                shortcut: shortcuts.GetValueOrDefault(SubSubMenu10[2].label)),
                            new PlatformMenuItemGroup(
                                members:
                                [
                                    new PlatformMenuItem(
                                        label: SubSubMenu10[3].label,
                                        tooltip: SubSubMenu10[3].tooltip,
                                        onSelected: onSelected != null ? () => onSelected(SubSubMenu10[3].label) : null,
                                        onSelectedIntent: onSelectedIntent,
                                        shortcut: shortcuts.GetValueOrDefault(SubSubMenu10[3].label)),
                                ]),
                        ]),
                    new PlatformMenuItem(
                        label: SubMenu1[2].label,
                        tooltip: SubMenu1[2].tooltip,
                        onSelected: onSelected != null ? () => onSelected(SubMenu1[2].label) : null,
                        onSelectedIntent: onSelectedIntent,
                        shortcut: shortcuts.GetValueOrDefault(SubMenu1[2].label)),
                ]),
            new PlatformMenu(
                label: MainMenu[2].label,
                tooltip: MainMenu[2].tooltip,
                onOpen: onOpen != null ? () => onOpen(MainMenu[2].label) : null,
                onClose: onClose != null ? () => onClose(MainMenu[2].label) : null,
                menus:
                [
                    new PlatformMenuItem(
                        label: SubMenu2[0].label,
                        tooltip: SubMenu2[0].tooltip,
                        shortcut: shortcuts.GetValueOrDefault(SubMenu2[0].label)),
                ]),
            new PlatformMenu(
                label: MainMenu[3].label,
                tooltip: MainMenu[3].tooltip,
                onOpen: onOpen != null ? () => onOpen(MainMenu[3].label) : null,
                onClose: onClose != null ? () => onClose(MainMenu[3].label) : null,
                menus: []),
        ];
        return result;
    }

    private sealed class FakeMenuChannel : MethodChannel
    {
        public Func<MethodCall, Task> Outgoing { get; set; }

        public Func<MethodCall, Task<object?>>? Incoming { get; set; }

        public List<MethodCall> OutgoingCalls { get; set; } = [];

        public FakeMenuChannel(Func<MethodCall, Task> outgoing) : base("flutter/menu")
        {
            Outgoing = outgoing;
        }

        public override BinaryMessenger BinaryMessenger => throw new NotImplementedException();

        public override MethodCodec Codec => new StandardMethodCodec();

        public override Task<List<T>?> InvokeListMethod<T>(string method, object? arguments = null) =>
            throw new NotImplementedException();

        public override Task<Dictionary<K, V>?> InvokeMapMethod<K, V>(string method, object? arguments = null) =>
            throw new NotImplementedException();

        public override async Task<T?> InvokeMethod<T>(string method, object? arguments = null)
            where T : default
        {
            var call = new MethodCall(method, arguments);
            OutgoingCalls.Add(call);
            await Outgoing(call);
            return default;
        }

        public override string Name => "flutter/menu";

        public override void SetMethodCallHandler(Func<MethodCall, Task<object?>>? handler) => Incoming = handler;
    }
}
