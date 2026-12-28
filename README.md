# Sea Power: R.A.T.S. Hold Course

Ships keep your course while they fire missiles, and turn only when they have to.

| | |
| --- | --- |
| Questions | [R.A.T.S. Discord](https://discord.gg/CzuHd4f8Yf): help, ideas, talk; the first place to ask |
| Version | `0.1.1` (2026-12-28) |
| Game | Sea Power 0.9.3 (build 261116), the current main version |
| Needs | [Keel](https://steamcommunity.com/sharedfiles/filedetails/?id=3835527459), the mod loader, and [R.A.T.S. Rigging](https://steamcommunity.com/sharedfiles/filedetails/?id=3843688859), the part the R.A.T.S. mods share (a copy comes with this mod for now) |
| Get it | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3864880911) |
| Settings | `Options > Hold Course`, or `BepInEx\config\dev.sewerlabs.seapowerholdcourse.cfg` |
| Bug reports | [R.A.T.S. Discord](https://discord.gg/CzuHd4f8Yf) |
| Source | R.A.T.S. Source License, see `LICENSE` |

## Features

- A launcher that has the order and reaches the target fires while the ship keeps your course.
- Target in its blind side: the ship turns just far enough.
- Several launchers with orders: the ship turns so that all of them can fire.
- Every ship does it, also the ones you do not command; a switch keeps it to your own.
- Changes how ships steer in a missile attack; it does not change weapons, ranges or damage.

How it decides: [docs/features.md](docs/features.md).

## Settings

| Setting | Default | What |
|---|---|---|
| Turn only as far as needed | on | off: the game's own turning; applies at once |
| Only for your own ships | off | on: ships you do not command turn the game's own way |

- The game's *Allow Alignment* (Standing Orders) stays in charge: with it off, ships do not turn for an attack at all.

## Building

- Needs the .NET SDK, a Sea Power install and the SeaPowerRigging repo (R.A.T.S. Rigging) next to this one.

```powershell
powershell -File tools\package.ps1 -Install
```

- Linux: `dotnet build src/SeaPowerHoldCourse/SeaPowerHoldCourse.csproj -c Release -p:Deploy=false` with `ManagedDir` set to the
  game's `Sea Power_Data/Managed`.

## Credits and license

- [R.A.T.S. Source License](LICENSE): read it, fork it, send fixes; no re-uploads, no reuse in other projects.
- Built on [BepInEx](https://github.com/BepInEx/BepInEx), [HarmonyX](https://github.com/BepInEx/HarmonyX) and
  [Anchor Chain](https://github.com/SeaPower-Modders/AnchorChain).

*R.A.T.S. - Ratte's Assorted Tactical Systems*
