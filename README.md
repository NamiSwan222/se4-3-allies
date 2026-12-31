# Sniper Elite 4: 3 Allies

Play the Sniper Elite 4 campaign with three players on the same team.

The three-player part is [SE4AIM 0.7.1](https://github.com/adiwrites-stack/SE4AIM) by adiwrites-stack, included under its MIT license. This repo adds a one-file installer, turns on kill cams for every player and fixes the third player being left behind.

## Install

Every player does this:

1. Own Sniper Elite 4 on Steam and have it installed.
2. Download [**SE4 3 Allies Setup.exe**](https://github.com/NamiSwan222/se4-3-allies/raw/main/SE4%203%20Allies%20Setup.exe).
3. Close the game, open the file and press **Install**.
4. Start the game with the desktop icon **Sniper Elite 4 - 3 Allies**, not with Play in Steam.

The mod is running if the main menu shows **AXIS INVASION MODE (AIM) 0.7.1** at the bottom right.

The setup file is not signed, so Windows may warn you that it doesn't know the publisher. If your antivirus blocks it or `SE4AIM.exe`, stop and don't force it.

To update, download the setup again and press **Install again / update**. To take the mod out, open it and press **Remove**.

## Play

- **Host:** create a co-op campaign lobby, open **SET MISSION PARAMETERS** and set **INVADERS** to **OFF** before anyone joins.
- **Both friends:** join with **BROWSE GAMES**, not **BROWSE INVASIONS**.

## Kill cams for everyone

SE4AIM keeps the bullet kill cam on the shooter's screen. This setup turns that filter off, so the game decides who sees it, as it does without the mod. Each player's own copy decides what that player sees, so everyone needs this version. While a shared kill cam plays, you may lose control for a moment.

## Third player left behind

With three allies, SE4AIM only moved the first friend in its list next to the host. The other friend could be left behind, for example when mission 2 goes from the first area to the main map. In this version each friend's own copy moves that friend, also after a quick area change. A friend who walks away during play is not moved. Everyone needs this version.

## What the setup does

- Finds the game in your Steam libraries.
- Backs up your saves to `Documents\SE4 3 Allies save backups`, if you have any.
- Copies `SE4AIM.exe` and its mission files into the game's `bin` folder. It does not replace any game files.
- Installs the changed `SE4AIM.exe` from `changed` and checks it. The file in `mod` is the original, and `src\patch.ps1` makes every change.
- Adds a desktop icon.

**Remove** takes out the mod and the icon. It leaves the mod's settings and logs, your saves and your backups.

## Build it yourself

Run `src\build.ps1`. It uses the C# compiler that comes with Windows. To make `changed\SE4AIM.exe` again, run `src\patch.ps1 -Cecil <path to Mono.Cecil.dll>`.

## Status

- Tested: installing, updating and removing on a test folder, SE4AIM's own self-test after the changes, and the third-player fix with three simulated players.
- Not tested yet in a real mission: kill cams for everyone and the third-player fix.
- SE4AIM has an optional online leaderboard, **AIM REWARDS**, on its COSMETICS page. It is off by default and not needed here. If you turn it on, your Steam ID, Steam name and results are sent to its author.
- SE4AIM's source is not published.

Unofficial fan project, not connected to Rebellion. No game files are included.
