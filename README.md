# Sniper Elite 4: 3 Allies

A small Windows setup for playing the Sniper Elite 4 campaign with three players on the same team.

The three-player part is [SE4AIM 0.7.0](https://github.com/adiwrites-stack/SE4AIM) by adiwrites-stack, included unchanged under its MIT license. This repo adds the installer, the remover and the instructions.

## Install

Every player does this:

1. Own Sniper Elite 4 on Steam and have it installed.
2. Choose **Code > Download ZIP** and unzip the whole folder.
3. Double-click `INSTALL.bat`.
4. Start the game with the desktop icon **Sniper Elite 4 - 3 Allies**.

## Play

- **Host:** create a co-op campaign lobby, open **SET MISSION PARAMETERS** and set **INVADERS** to **OFF** before anyone joins.
- **Both friends:** join with **BROWSE GAMES**, not **BROWSE INVASIONS**.

## What the installer does

- Finds the game in your Steam libraries.
- Backs up your saves to `Documents\SE4 3 Allies save backups`, if you have any.
- Checks that `SE4AIM.exe` is the expected file, then copies it and its mission files into the game's `bin` folder.
- Adds a desktop icon. It does not replace any game files.

`REMOVE.bat` removes the mod and the icon. It leaves the mod's settings and logs, your saves and your backups.

## Status

- Tested: installing, reinstalling, removing, a missing game and a changed mod file.
- Not tested yet: a real mission with three allies.
- Known SE4AIM issue: with invaders off, the third player may start a mission away from the other two.
- SE4AIM is unsigned, and its source is not published. If your antivirus blocks it, stop and don't force it.

Unofficial fan project, not connected to Rebellion. No game files are included.
