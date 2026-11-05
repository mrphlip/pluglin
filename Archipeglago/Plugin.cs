using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace Archipeglago;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[HarmonyPatch]
public class Plugin : BaseUnityPlugin {
    private readonly Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
    internal static new ManualLogSource Logger;

    private void Awake() {
        Logger = base.Logger;

        harmony.PatchAll();
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    [HarmonyPatch(typeof(Loading.AssetLoading), "LoadAllAssets")]
    [HarmonyPrefix]
    private static void HookLoadAssets(ref Action onLoadComplete) {
        // When loading completes, show our AP login UI
        // and only when that is done, then chain back to the game's post-loading code
        // which switches to the main menu
        var ui = new LoginUI(onLoadComplete);
        onLoadComplete = ui.Start;
    }
}
