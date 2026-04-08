using System;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using HarmonyLib;
using PizzaTowerEscapeMusic;
using PizzaTowerEscapeMusic.Scripting;
using PizzaTowerEscapeMusic.Scripting.ScriptEvents;

namespace FacilityMeltdownMusicSync.Patches
{
    [HarmonyPatch(typeof(MusicManager), nameof(MusicManager.PlayMusic))]
    internal static class MusicManagerPatch
    {
        private sealed class OriginalMusicNamesHolder
        {
            public string[] Value;

            public OriginalMusicNamesHolder(string[] value)
            {
                Value = value;
            }
        }

        private static readonly ConditionalWeakTable<ScriptEvent_PlayMusic, OriginalMusicNamesHolder> OriginalMusicNames = new();

        private static ManualLogSource Log => Plugin.Log;

        private static void Prefix(Script script, ScriptEvent_PlayMusic musicEvent)
        {
            try
            {
                if (!ShouldHandle(musicEvent))
                    return;

                string[] originalNames = musicEvent.musicNames;
                if (originalNames == null || originalNames.Length <= 1)
                    return;

                // На всякий случай очищаем прошлую запись, если объект внезапно переиспользовался
                OriginalMusicNames.Remove(musicEvent);
                OriginalMusicNames.Add(musicEvent, new OriginalMusicNamesHolder(originalNames));

                int index = GetSyncedIndex(originalNames.Length);
                string chosenTrack = originalNames[index];

                musicEvent.musicNames = new[] { chosenTrack };

                Log.LogInfo($"[MeltdownSync] Chose synced track index {index}: {chosenTrack}");
            }
            catch (Exception ex)
            {
                Log.LogError($"[MeltdownSync] Prefix failed: {ex}");
            }
        }

        private static void Postfix(Script script, ScriptEvent_PlayMusic musicEvent)
        {
            try
            {
                if (musicEvent == null)
                    return;

                if (OriginalMusicNames.TryGetValue(musicEvent, out OriginalMusicNamesHolder holder))
                {
                    musicEvent.musicNames = holder.Value;
                    OriginalMusicNames.Remove(musicEvent);
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"[MeltdownSync] Postfix failed: {ex}");
            }
        }

        private static bool ShouldHandle(ScriptEvent_PlayMusic musicEvent)
        {
            if (musicEvent == null)
                return false;

            if (musicEvent.musicNames == null || musicEvent.musicNames.Length == 0)
                return false;

            // Тег из json
            if (!string.Equals(musicEvent.tag, "EscapeMusic", StringComparison.Ordinal))
                return false;

            return true;
        }

        private static int GetSyncedIndex(int trackCount)
        {
            if (trackCount <= 0)
                return 0;

            int seed = StartOfRound.Instance != null
                ? StartOfRound.Instance.randomMapSeed
                : 0;

            if (seed == int.MinValue)
                seed = 0;

            seed = Math.Abs(seed);

            return seed % trackCount;
        }
    }
}