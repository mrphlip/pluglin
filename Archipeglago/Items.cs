using HarmonyLib;

namespace Archipeglago;

// NB: this enum must match the data in items.py
public enum ItemType {
	Gold1 = 1,
	Gold5 = 2,
	GoldPeg10 = 3,
	Heal = 4,
}

[HarmonyPatch]
public class ItemHandler {
	[HarmonyPatch(typeof(Battle.BattleController), "DrawBall")]
	[HarmonyPrefix]
	private static bool OnDrawBall() {
		while (true) {
			ItemType? item = Archipelago.Instance.ItemPump();
			if (item != null) {
				if (!HandleItem((ItemType)item)) {
					return false;
				}
			} else {
				break;
			}
		}
		return true;
	}

	public static bool HandleItem(ItemType item) {
		// Do the processing for a single item
		// For things that can be done synchronously: do it, then return true
		// For things that take time (eg animations or UI): start it, return false
		//   then call BattleController.DrawBall again when you're done

		// TODO: Replace this log line with a proper UI for showing items
		// (ideally not here, where it has to wait until the game is ready, but
		// instead somewhere that it can happen immediately)
		Plugin.Logger.LogInfo($"Received item {item}");

		switch (item) {
			case ItemType.Gold1:
				return HandleGold(1);
			case ItemType.Gold5:
				return HandleGold(5);
			case ItemType.GoldPeg10:
				return HandleGoldPeg(10);
			case ItemType.Heal:
				return HandleHeal();
			default:
				Plugin.Logger.LogDebug($"Received unrecognised item {item}");
				return true;
		}
	}

	public static bool HandleGold(int amount) {
		Currency.CurrencyManager.Instance.AddGold(amount);
		return true;
	}

	public static bool HandleGoldPeg(int amount) {
		Battle.PegManager.AddGoldToPegsRequest(amount);
		return true;
	}

	public static bool HandleHeal() {
		Battle.PlayerHealthController.OnExternalPercentageHealRequested(0.15f);
		return true;
	}
}
