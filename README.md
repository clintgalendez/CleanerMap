# CleanerMap (Dalamud)

CleanerMap hides **sidequest** icons on both the world map and minimap while keeping:

- Main Scenario Quest icons (MSQ)
- Feature Quest icons (blue `+` quests)

visible.

## Behavior

- Hooks `AgentMap.CreateMapMarkers` and `AgentMap.CreateMiniMapMarkers`
- Applies filtering only during marker rebuilds (not per-frame)
- Uses icon category sets to hide only sidequest markers

This keeps runtime overhead low and avoids expensive UI tree scanning each frame.

## Command

- `/cleanermap` or `/cleanermap toggle` — toggle hide mode
- `/cleanermap on` — enable sidequest icon hiding
- `/cleanermap off` — disable sidequest icon hiding
- `/cleanermap status` — logs current state

## Build Prerequisites

You need local Dalamud development binaries:

- `Dalamud.dll`
- `FFXIVClientStructs.dll`

By default, `CleanerMap.csproj` expects them at:

`%AppData%\XIVLauncher\addon\Hooks\dev\Dalamud`

If your location is different, set `DalamudLibPath` when building:

```powershell
dotnet build -p:DalamudLibPath="C:\path\to\Dalamud\dev\folder"
```

## Notes

Icon categories are intentionally explicit to avoid hiding MSQ and blue-plus feature quests.
