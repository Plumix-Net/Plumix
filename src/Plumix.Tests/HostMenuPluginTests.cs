using System.Collections;
using Avalonia.Controls;
using Avalonia.Input;
using Plumix.UI;
using Plumix.Widgets;
using Xunit;

// C#-only host tests: the macOS side of `flutter/menu`. The cases follow
// flutter/engine/src/flutter/shell/platform/darwin/macos/framework/Source/FlutterMenuPluginTest.mm.

namespace Plumix.Tests;

[Collection(SchedulerTestCollection.Name)]
public sealed class HostMenuPluginTests : IDisposable
{
    public HostMenuPluginTests() => HostMenuPlugin.ResetForTests();

    public void Dispose()
    {
        SystemChannels.Menu.SetMethodCallHandler(null);
        HostMenuPlugin.ResetForTests();
    }

    [Fact]
    public void PluginIsAvailableAndRejectsUnknownMethods()
    {
        Assert.Equal(true, HostMenuPlugin.Handle(new MethodCall("Menu.isPluginAvailable"), () => []).Result);
        Assert.Throws<MissingPluginException>(() =>
        {
            _ = HostMenuPlugin.Handle(new MethodCall("Menu.unknown"), () => []);
        });
    }

    [Fact]
    public void ItemsCarryLabelsShortcutsStateAndSubmenus()
    {
        NativeMenu menu = HostMenuPlugin.BuildMenu(Serialize(
            new PlatformMenuItem(
                label: "Open",
                shortcut: new SingleActivator(LogicalKeyboardKey.KeyO, meta: true, shift: true),
                onSelected: () => { }),
            new PlatformMenuItem(
                label: "Next",
                shortcut: new SingleActivator(LogicalKeyboardKey.ArrowRight, alt: true)),
            new PlatformMenuItem(label: "Search", shortcut: new CharacterActivator("/", control: true)),
            new PlatformMenu(label: "More", menus: [new PlatformMenuItem(label: "Child")])));

        NativeMenuItem[] items = [.. menu.Items.OfType<NativeMenuItem>()];
        Assert.Equal(["Open", "Next", "Search", "More"], items.Select(item => item.Header));
        Assert.Equal(new KeyGesture(Key.O, KeyModifiers.Meta | KeyModifiers.Shift), items[0].Gesture);
        Assert.Equal(new KeyGesture(Key.Right, KeyModifiers.Alt), items[1].Gesture);
        Assert.Equal(new KeyGesture(Key.OemQuestion, KeyModifiers.Control), items[2].Gesture);
        Assert.True(items[0].IsEnabled);
        Assert.False(items[1].IsEnabled);
        Assert.Equal("Child", Assert.IsType<NativeMenuItem>(Assert.Single(items[3].Menu!.Items)).Header);
    }

    [Fact]
    public void GroupsAreSeparated()
    {
        NativeMenu menu = HostMenuPlugin.BuildMenu(Serialize(new PlatformMenu(
            label: "File",
            menus:
            [
                new PlatformMenuItemGroup(members: [new PlatformMenuItem(label: "One")]),
                new PlatformMenuItemGroup(members: [new PlatformMenuItem(label: "Two")]),
            ])));

        NativeMenu file = Assert.IsType<NativeMenuItem>(Assert.Single(menu.Items)).Menu!;
        Assert.Equal(
            ["One", null, "Two"],
            file.Items.Select(item => item is NativeMenuItemSeparator ? null : ((NativeMenuItem)item).Header));
    }

    [Fact]
    public void PlatformProvidedItemsUseTheTemplateTitles()
    {
        NativeMenu menu = HostMenuPlugin.BuildMenu(
        [
            new Dictionary<string, object?>
            {
                ["id"] = 1, ["platformProvidedMenu"] = (int)PlatformProvidedMenuItemType.MinimizeWindow,
            },
            new Dictionary<string, object?>
            {
                ["id"] = 2, ["platformProvidedMenu"] = (int)PlatformProvidedMenuItemType.HideOtherApplications,
            },
        ]);

        NativeMenuItem[] items = [.. menu.Items.OfType<NativeMenuItem>()];
        Assert.Equal(["Minimize", "Hide Others"], items.Select(item => item.Header));
        Assert.Equal(new KeyGesture(Key.M, KeyModifiers.Meta), items[0].Gesture);
        Assert.Equal(new KeyGesture(Key.H, KeyModifiers.Meta | KeyModifiers.Alt), items[1].Gesture);
    }

    private static IEnumerable<object?> Serialize(params PlatformMenuItem[] items)
    {
        IEnumerable? serialized = null;
        SystemChannels.Menu.SetPlatformMethodCallHandler(call =>
        {
            serialized = ((IDictionary)call.Arguments!)["0"] as IEnumerable;
            return Task.FromResult<object?>(null);
        });
        try
        {
            new DefaultPlatformMenuDelegate().SetMenus(items);
            EventLoopPump.SpinUntil(() => serialized is not null);
            return [.. serialized!.Cast<object?>()];
        }
        finally
        {
            SystemChannels.Menu.SetPlatformMethodCallHandler(null);
        }
    }
}
