using System;
using System.Reflection;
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
		Assets.Register();
	}

	[HarmonyPatch(typeof(Loading.AssetLoading), "LoadAllAssets")]
	[HarmonyPrefix]
	private static void HookLoadAssets(ref Action onLoadComplete) {
		// Something is causing this helper object to get destroyed during Peglin's startup process
		// NFI what it is, but we need to re-create it, before we do anything else
		if (BepInEx.ThreadingHelper.Instance == null) {
			// I cba to figure out loading BepInEx itself through its own assembly publiciser thing
			// so gonna do this the old-fashioned way I guess
			var init = typeof(BepInEx.ThreadingHelper).GetMethod("Initialize", BindingFlags.NonPublic | BindingFlags.Static);
			init.Invoke(null, []);
		}

		// When loading completes, show our AP login UI
		// and only when that is done, then chain back to the game's post-loading code
		// which switches to the main menu
		var ui = new LoginUI(onLoadComplete);
		onLoadComplete = ui.Start;
	}
}
