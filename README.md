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

The patch intercepts the normal music flow and injects a synchronized result for meltdown-related playback.

## Features

- Sync-focused custom meltdown music behavior
- Harmony-based patching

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
