using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace FacilityMeltdownMusicSync
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("bgn.pizzatowerescapemusic")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "potatoh.facilitymeltdownmusicsync";
        public const string PluginName = "FacilityMeltdownMusicSync";
        public const string PluginVersion = "0.0.2";

        internal static ManualLogSource Log = null!;

        private void Awake()
        {
            Log = Logger;
            new Harmony(PluginGuid).PatchAll();
            Logger.LogInfo("FacilityMeltdownMusicSync loaded.");
        }
    }
}