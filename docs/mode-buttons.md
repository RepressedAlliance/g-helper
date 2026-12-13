# Performance shortcuts in this fork

In **Fans + Power**, select any profile, click Rename, type a short name and press Enter. Clear the name to restore its default label. The three built-in profiles keep their firmware IDs and cannot be deleted.

To change the main window, tray menu and hardware mode key, exit G-Helper and merge this field into the existing `config.json` object before restarting the fork.

```json
{
  "mode_buttons": "2,7,6,4"
}
```

This example assumes Silent (2), Work (7), Game (6) and Game Safe (4) already exist. Check the custom IDs against the `mode_name_N` and `mode_base_N` fields on your machine. The setting accepts three or four distinct existing profile IDs in display order. It does not create profiles, change their limits or select a startup mode.

- **Fans + Power** keeps the full list available for editing. Its button highlights when the current profile has no shortcut.
- Global profile hotkeys, including Ctrl+Shift+F5 and Ctrl+Alt+Shift+F5 by default, keep cycling through all profiles for compatibility with automation. The hardware mode key cycles through the displayed list.
- Removing the field, providing an invalid list or deleting a pinned profile restores the standard layout. Renaming a profile keeps its ID. Check any external tools that validate profile names before renaming a custom profile.
