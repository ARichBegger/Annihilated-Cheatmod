# Annihilated Item Tweaks

Unofficial, independent mods for 《勇者小队全灭了》(Annihilated), built with MelonLoader + HarmonyLib.

The originally combined mod has been split into **three standalone mods**. Install only what you need.

| Mod | Function | Install package |
| --- | --- | --- |
| **Dreak Tweaks** | 命毁 (kick): back-row restriction removed, item-slot limit `2+DEX/10` → `10+DEX/10`, base damage 11 → 20 | `mods/DreakTweaks/dist/Annihilated-DreakTweaks.zip` |
| **Steal Unlock** | Remove "cannot seize weapons / cannot crit" (`cantStealItem`) on whitelisted cards (default: none) | `mods/StealUnlock/dist/Annihilated-StealUnlock.zip` |
| **Curse Free** | Curse never decreases (all `@set curse-=N` spending blocked) | `mods/CurseFree/dist/Annihilated-CurseFree.zip` |

## Install

Each `dist/*.zip` is self-contained:

1. Extract the ZIP.
2. Double-click `Install.bat` — it finds the game folder, backs up any old DLL, and installs.
   You can also drag `Annihilated.exe` / its folder onto the .bat to specify the path.
3. Start the game. Check `MelonLoader/Latest.log` for the mod's log tag (`DreakTweaks` / `StealUnlock` / `CurseFree`).

Manual install: copy the DLL from `Mods/` into the game's `Mods/` folder.

**Prerequisite:** MelonLoader 0.7.3. **Target:** Steam Build 26845264.

**Do not install the old combined `AnnihilatedItemTweaks.dll` together with these split mods** — pick one set to avoid duplicate hooks.

## Important notes

- **Steal Unlock** defaults to an empty whitelist (no changes). See `mods/StealUnlock/README.md` before adding cards. Never add summon cards (causes combat softlock); infinite-use swords (`soldierSword`, `heroSword`, `heroSwordUbau`) are hard-excluded because their attack bars have no steal section at the engine level.
- **Curse Free** increases are unaffected — only decreases are blocked.

## Build from source

Each mod has its own `src/*.csproj`. Set `GameDir` at the top of the csproj (or pass `-p:GameDir="..."`) and run:

```bash
dotnet build mods/<Mod>/src/<Project>.csproj -c Release
```

Requires .NET SDK 6.0.

## Credits & License

See [CREDITS.md](CREDITS.md) and each mod's `NOTICE.md` for author acknowledgements and reverse-engineering notices. Source code is MIT licensed (see [LICENSE](LICENSE)).

These mods are unofficial and not affiliated with the game developers or publisher.
