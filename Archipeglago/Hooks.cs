using System;
using System.Reflection;
using HarmonyLib;

namespace Archipeglago;

[HarmonyPatch]
public class Hooks {
	// Miscellaneous dumping ground for assorted patches that don't belong elsewhere
	// (eg check-specific patches in Checks.cs or item-specific patches in Items.cs)

	[HarmonyPatch(typeof(Loading.AssetLoading), "LoadAllAssets")]
	[HarmonyPrefix]
	private static void HookLoadAssets() {
		// Something is causing this helper object to get destroyed during Peglin's startup process
		// NFI what it is, but we need to re-create it, before we do anything else
		if (BepInEx.ThreadingHelper.Instance == null) {
			// I cba to figure out loading BepInEx itself through its own assembly publiciser thing
			// so gonna do this the old-fashioned way I guess
			var init = typeof(BepInEx.ThreadingHelper).GetMethod("Initialize", BindingFlags.NonPublic | BindingFlags.Static);
			init.Invoke(null, []);
		}
	}

	[HarmonyPatch(typeof(GameInit), "Start")]
	[HarmonyPrefix]
	private static void StartGame(GameInit __instance) {
		if (__instance.LoadData.NewGame)
			Archipelago.Instance.NewRun();
	}

	// UnityExplorer's custom event system causes TMP_InputField to break
	// and I couldn't figure out any way to work around it
	// so instead let's force set the setting to disable this.
	//
	// Finding the class with reflection and patching it manually so that this
	// works whether or not UnityExplorer is actually present. If it is present
	// then the [BepInDependency] on Archipeglago.Plugin will force it to be
	// loaded before us, so we can find it.
	//
	// cf https://github.com/sinai-dev/UniverseLib/blob/f6a9ed9a4d58bfe13eaae570c53f59a00b575ca0/src/Input/EventSystemHelper.cs#L282-L290
	internal static void PatchUnityExplorer() {
		// Try to find UnityExplorer if it is loaded
		Type ue_config = null;
		foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
			ue_config = assembly.GetType("UniverseLib.Config.ConfigManager", throwOnError: false);
			if (ue_config != null)
				break;
		}
		if (ue_config == null)
			return;

		// We've found the class, so let's patch it
		MethodInfo patchfunc = typeof(Hooks).GetMethod("AlwaysTrue");
		MethodInfo target = ue_config.GetProperty(
			"Disable_EventSystem_Override", BindingFlags.Static | BindingFlags.Public
		)?.GetMethod;
		if (target != null)
			Plugin.instance.harmony.Patch(target, prefix: new HarmonyLib.HarmonyMethod(patchfunc));
		target = ue_config.GetProperty(
			"Allow_UI_Selection_Outside_UIBase", BindingFlags.Static | BindingFlags.Public
		)?.GetMethod;
		if (target != null)
			Plugin.instance.harmony.Patch(target, prefix: new HarmonyLib.HarmonyMethod(patchfunc));
	}
	public static bool AlwaysTrue(ref bool __result) {
		__result = true;
		return false;
	}
}
