# NINAH-GuestMultiplier

GUEST MULTIPLIER v0.1.2 — public source release
For No, I'm not a Human 1.4.11 (Windows x64 / IL2CPP)

PURPOSE
Increase the number of random guests scheduled on eligible nights.
The mod modifies the game's loaded random guest schedule in memory,
using typed IL2CPP wrappers. No Harmony patches, no copied game assets,
and no requirement for Custom Days.

REQUIREMENTS
- No, I'm not a Human 1.4.11 (other game versions not tested)
- MelonLoader v0.7.5 Open-Beta (tested loader version)
  https://github.com/LavaGang/MelonLoader
- Microsoft .NET 10 SDK (x64), required to build this source package.
  https://dotnet.microsoft.com/download/dotnet/10.0
  Projects target net6.0 for this MelonLoader runtime. A .NET runtime
  by itself is NOT the SDK. Internet may be needed for package restore.
- MelonLoader's generated IL2CPP assemblies: start the game at least once
  with MelonLoader installed before running BUILD.bat.

INSTALL
1. Back up your saves and close the game.
2. Extract this archive anywhere outside the game directory.
3. Run BUILD.bat and enter the full game folder (no surrounding quotes).
   Find it in Steam > Library > Manage > Browse local files.
4. After a successful build, put ONLY Compiled/GuestMultiplier.dll
   into the game's Mods folder. Replace older copies of this DLL.
5. Launch once, then quit to generate Mods/GuestMultiplier-v011.cfg.
6. Edit the config (the filename is retained for upgrade compatibility).
   Example:

   Apply=true
   Target=12
   FirstIndex=8
   LastIndex=12

7. Save and restart the game, preferably with a new test run.
   Verify the schedule update in MelonLoader/Latest.log.

CONFIGURATION
Apply defaults to false (read-only). Set true to enable the modification.
Target: minimum desired random guest count per eligible schedule entry,
clamped to 1–20 in this release. Entries already above target are retained.
FirstIndex, LastIndex: inclusive zero-based indices into the native night
schedule; they are not guaranteed to match calendar day numbers.
Zero-guest nights remain untouched. Story guests are not counted by this
setting. Guest pool limits, rooms, scripted events and duplicate prevention
may reduce actual arrivals. Counts 13–20 are experimental.

COMPATIBILITY / TEST STATUS
GuestMultiplier v0.1.1 was observed updating the schedule to 12 with
Load/Save Slots v0.1.0 installed; both mods loaded and the save/load UI
appeared. Increased arrivals were reported during gameplay. This does not
guarantee flawless operation with every save or night.
v0.1.2 adds an upper config limit of 20 and portable SDK 10 build packaging;
this exact build is not yet runtime-verified. Custom Days compatibility
has not been verified; avoid combining them if both modify the schedule.
The earlier v0.1.0 build was unstable: do not use it.

UNINSTALL
Close the game and remove Mods/GuestMultiplier.dll. Optionally remove its
config file. Restore a backup save if needed.

CREDITS
Inspired by Custom Days by ThePilgrimPioneer:
https://www.nexusmods.com/noimnotahuman/mods/22
Independent implementation with AI-assisted development; no Custom Days
DLLs, source files or game assets are distributed in this archive.
Thanks to the MelonLoader and Load/Save Slots developers.
No affiliation or endorsement is implied.
