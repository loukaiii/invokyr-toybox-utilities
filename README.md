# Invokyr Toybox Utilities

Shared C# source for Invokyr mods built with BepInEx 6 IL2CPP. [Gamemaster's Toybox](https://github.com/loukaiii/invokyr-gamemasters-toybox) and [Henry's Toybox](https://github.com/loukaiii/invokyr-henrys-toybox) each compile a copy into their own DLL. **Players only install the mods they want.** There is no utilities plugin to install.

## Add a pause-menu reminder

Compile the files in `Source/` alongside your plugin. Register once from `Load` and call the returned delegate from `Unload`. Use a stable plugin ID and the name players know. Two modules with the same display name share a heading.

```csharp
using System;
using Invokyr;

private Action _removeReminders;

// In Load, after reading the config
_removeReminders = PauseText.Register(Id, "My Invokyr Mod", rows =>
{
    if (featureEnabled)
        rows.Shortcut(configuredKey, GameLanguage.Code == "fr" ? "Carte" : "Map");
    if (practiceMode)
        rows.Text("Practice mode");
}, message => Log.LogWarning(message));

// In Unload
_removeReminders?.Invoke();
_removeReminders = null;
```

- Supply the binding the mod actually uses. `Shortcut` skips blank keys and `None`. `Text` accepts a short line of plain text. Both escape rich-text markup.
- The panel sits below the lobby controls. It ignores mouse clicks and stays out of controller navigation. Keep labels short. All mods share the space, which fits a heading and six typical shortcuts at normal size. Longer lists shrink and can be truncated.
- Providers run on the game thread when the pause menu opens or registrations change. Only register once your feature is ready. Read the current player, role and settings inside the callback. Avoid I/O there.
- The first registration hooks the pause menu. Other copies of the utility share the same registry through framework types. Removing the last registration releases the hooks. A mod with no reminders can use the other helpers without touching the menu.

## Read an INI

Both mods use `IniFile` for their editable defaults. Keep short `#` comments directly above a setting or a related group. Use one `[Section]` header per group and write assignments as `Key = Value`.

```csharp
string text = IniFile.ReadText(path, "example.ini");
var lines = new List<IniFile.Line>(IniFile.Parse(text));
var camera = IniFile.Section(lines, "Camera");
if (camera.TryGetValue("Distance", out var raw) && IniFile.TryNumber(raw, out float distance))
    ApplyDistance(distance);
```

Embed the default INI in your plugin with the matching resource name. At startup, `ReadText` creates a missing file. Henry's Toybox also passes `fillEmpty: true` to populate an empty file. To reload, parse the edited text directly so a save in progress cannot trigger a write.

`Parse` preserves line numbers, order, duplicate assignments and blank bindings. It skips blank lines and whole-line comments starting with `#`, `;` or `//`. Only the first equals sign splits a setting, so values such as `#FFD700` and filenames containing `=` stay intact. A header has a non-null `Header`. A malformed header has an empty name. A non-header without an equals sign has a null `Key`.

`Section` looks up names without regard to case and keeps the last value for each nonempty key. Iterate the parsed lines directly when duplicates or blank keys have special meaning. Each mod owns its validation and reload behavior.

## Read language and key settings

`GameLanguage.Code` reads the current game language. It falls back to `en` if localization is unavailable. Each mod supplies its own translated labels.

`ShortcutMap.TryRead(lines, actions, warn, out keys)` reads the lines from `IniFile.Parse` and returns keys in the order of the supplied action names. It returns false when `[Shortcuts]` is absent. Accepts `debug1` through `debug12` and `F1` through `F24`. A blank binding disables the action. The last valid assignment to a key or action wins.

## Update the shared code

Edit `Source/` here. With both mod repositories checked out next to this one, run the following in PowerShell.

```powershell
.\Sync.ps1
```

Or use `.\Sync.ps1 -Destination C:\Mods\my-mod` to update a single repository with a `build.ps1`. The script copies C# files into `ToyboxUtilities/`. Review any renamed or removed files manually. Commit the snapshots with the consuming mods so a source ZIP builds offline with the local prerequisites.

Use the mod build scripts with `-GameFolder` and `-Test` to compile and check the snapshots against your own Steam installation. Gamemaster's Toybox also provides an isolated player probe for cross-assembly registration, menu layout, visibility and cleanup. See its [test instructions](https://github.com/loukaiii/invokyr-gamemasters-toybox/blob/main/docs/avatars-camera.md#build-and-tests).

For chat integration, [Twitch Tools](https://github.com/loukaiii/invokyr-twitch-tools) provides a read-only Twitch client. Gamemaster's Toybox uses both libraries to display poll shortcuts when voting is available.

## License

[BSD Zero Clause](LICENSE)
