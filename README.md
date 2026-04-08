# MeltdownSyncMusic

A small **BepInEx + Harmony** mod for **Lethal Company** that adds music synchronization between clients for **FacilityMeltdown** when using **PizzaTowerEscapeMusic**.

## What this project is

This mod patches the meltdown music flow so custom music behavior is handled more consistently across players.

The goal is simple: when a meltdown track is triggered, players should hear the same result instead of getting different music due to local randomness or async selection.

## Why this exists

When using custom meltdown music setups, music selection can become inconsistent in multiplayer.

This project was made to experiment with a cleaner synchronized approach for meltdown music playback.

## Current approach

The current implementation uses a Harmony patch around:

`MusicManager.PlayMusic`

The patch intercepts the normal music flow and injects a synchronized result for meltdown-related playback using moon seed to ensure that same track is selected.

## Important note

I've made thus mod with my custom music pack in mind, which has exactly 5 tracks. So, for this sync plugin to work correctly, every player must use the exact same Facility Meltdown music setup.

That means:
- same 5 tracks
- same track order

If another player has a different number of tracks or a different order, the selected music can desync between players. I will fix this issue in the future.

## Project structure

```text
MeltdownSyncMusic/
├─ Plugin.cs.slnx
├─ Plugin.cs/
│  ├─ FacilityMeltdownMusicSync.csproj
│  ├─ Plugin.cs
│  └─ MusicManagerPatch.cs
├─ README.md
├─ LICENSE
└─ .gitignore
