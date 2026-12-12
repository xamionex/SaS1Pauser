# SaS1Pauser

Note: AI was used for writing some of the code in this mod

Pauses Salt and Sanctuary gameplay while an in-game menu or dialog is open. Settings live in Mod
Options under the Pauser tab, or in the BepInEx config file.

Salt and Sanctuary normally keeps the world running while the inventory, pause menu and dialogs
are open. This mod stops world updates while a menu or dialog is active. Menu input, camera,
audio and rendering keep running.

This mod is part of the Salt and Sacrifice mod port for Salt and Sanctuary. It requires
[SaltedBepInEx](https://github.com/xamionex/SaltedBepInEx).

## Settings

- Pause In Menu: pause while the pause menu is open.
- Pause In Settings: pause in settings screens opened from the pause menu.
- Pause In Menu Submenus: pause in inventory tabs and other pause submenus. On by default in both games.
- Pause In All Menus: pause in any inventory-hosted menu. NPC dialogs are controlled separately.
- Pause In Dialogs: pause in NPC dialogs and modal prompts.
- Unpause When Equipping: resume the world for one real-time second after equipping, so the
  animation can play.

## Install

1. Install SaltedBepInEx and check that the game starts through `run_bepinex.sh`.
2. Copy `amione.SaS1Pauser.dll` into `BepInEx/plugins/SaS1Pauser/`.
3. Start the game and edit the Pauser rows in Mods, or edit
   `BepInEx/config/amione.SaS1Pauser.cfg`.

## Notes

- The game state and frame clock are not changed. Only world update functions are skipped.
- The equip window resumes the whole simulation, not only the player animation.
- Pause In All Menus does not pause NPC dialogs. Use Pause In Dialogs.
- The mod does not pause on the title screen, character select or loading screens.

## Build

The `lib/` folder must contain the game and BepInEx assemblies and is ignored by git.

    mkdir -p lib
    GAME="/path/to/Salt and Sanctuary"
    cp "$GAME/Salt.exe" "$GAME/FNA.dll" "$GAME/Steamworks.NET.dll" lib/
    cp "$GAME/BepInEx/core/"*.dll lib/
    cp ../SaS1ModOptions/SaS1ModOptions/plugins/amione.SaS1ModOptions.dll lib/
    dotnet build -c Release

The release is written to `SaS1Pauser.zip`.
