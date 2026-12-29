using HarmonyLib;

namespace Archipeglago;

[HarmonyPatch]
public class Hooks {
	[HarmonyPatch(typeof(GameInit), "Start")]
	[HarmonyPrefix]
	static private void StartGame(GameInit __instance) {
		if (__instance.LoadData.NewGame)
			Archipelago.Instance.NewRun();
	}
}
