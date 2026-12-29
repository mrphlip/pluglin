using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace Archipeglago;

[HarmonyPatch]
public class CheckHandler {
	public static readonly Dictionary<(int, string), (int, int)> MAP_LOCATION = new() {
		[(1, "Node 11")] = (1, 1),
		[(1, "Node 22")] = (2, 1),
		[(1, "Node 14")] = (2, 2),
		[(1, "Node 36")] = (3, 1),
		[(1, "Node 10")] = (3, 2),
		[(1, "Node 6")] = (3, 3),
		[(1, "Node 24")] = (4, 1),
		[(1, "Node 20")] = (4, 2),
		[(1, "Node 2")] = (4, 3),
		[(1, "Node 15")] = (4, 4),
		[(1, "Node 23")] = (5, 1),
		[(1, "Node 27")] = (5, 2),
		[(1, "Node 1")] = (5, 3),
		[(1, "Node 21")] = (6, 1),
		[(1, "Node 7")] = (6, 2),
		[(1, "Node 3")] = (6, 3),
		[(1, "Node 31")] = (6, 4),
		[(1, "Node 4")] = (7, 1),
		[(1, "Node 12")] = (7, 2),
		[(1, "Node 29")] = (7, 3),
		[(1, "Node 17")] = (8, 1),
		[(1, "Node 35")] = (8, 2),
		[(1, "Node 19")] = (8, 3),
		[(1, "Node 9")] = (8, 4),
		[(1, "Node 30")] = (9, 1),
		[(1, "Node 37")] = (9, 2),
		[(1, "Node 16")] = (9, 3),
		[(1, "Node 8")] = (10, 1),
		[(1, "Node 25")] = (10, 2),
		[(1, "Node 28")] = (10, 3),
		[(1, "Node 13")] = (10, 4),
		[(1, "Node 5")] = (11, 1),
		[(1, "Node 33")] = (11, 2),
		[(1, "Node 34")] = (11, 3),
		[(1, "Node 26")] = (12, 1),
		[(1, "Node 32")] = (12, 2),
		[(1, "BossNode")] = (13, 1),

		[(2, "StartingIcon")] = (1, 1),
		[(2, "Row1-L")] = (2, 1),
		[(2, "Row1-R")] = (2, 2),
		[(2, "Row2-L")] = (3, 1),
		[(2, "Row2-R")] = (3, 2),
		[(2, "Row2-LL")] = (4, 1),
		[(2, "Row2.5-L")] = (4, 2),
		[(2, "Row2.5-R")] = (4, 3),
		[(2, "Row2-RR")] = (4, 4),
		[(2, "Row3-LL")] = (5, 1),
		[(2, "Row3-RR")] = (5, 2),
		[(2, "Row3-L")] = (6, 1),
		[(2, "Row3-R")] = (6, 2),
		[(2, "Row3.5-L")] = (7, 1),
		[(2, "Row3.5-R")] = (7, 2),
		[(2, "Row3.75-Center")] = (8, 1),
		[(2, "Row4-L")] = (9, 1),
		[(2, "Row4-R")] = (9, 2),
		[(2, "Row5-L")] = (10, 1),
		[(2, "Row5-Center")] = (10, 2),
		[(2, "Row5-R")] = (10, 3),
		[(2, "Row5-L (1)")] = (11, 1),
		[(2, "Row4-Center")] = (11, 2),
		[(2, "Row5-R (1)")] = (11, 3),
		[(2, "PB-L")] = (12, 1),
		[(2, "PB-R")] = (12, 2),
		[(2, "BossIcon")] = (13, 1),

		[(3, "StartingIcon1")] = (1, 1),
		[(3, "StartingIcon (1)")] = (2, 1),
		[(3, "Row0-L")] = (3, 1),
		[(3, "Row0-R")] = (3, 2),
		[(3, "Row1-L")] = (4, 1),
		[(3, "Row1-C")] = (4, 2),
		[(3, "Row1-R")] = (4, 3),
		[(3, "Row2-L")] = (5, 1),
		[(3, "Row2-C")] = (5, 2),
		[(3, "Row2-R")] = (5, 3),
		[(3, "Row3-L")] = (6, 1),
		[(3, "Row3-C")] = (6, 2),
		[(3, "Row3-R")] = (6, 3),
		[(3, "Row3.5-L")] = (7, 1),
		[(3, "Row3.5-C")] = (7, 2),
		[(3, "Row3.5-R")] = (7, 3),
		[(3, "Row4-L(Treasure)")] = (8, 1),
		// Having the unbalanced paren inside the string confuses my syntax highlighter for some reason :-/
		[(3, "Row4-Center\x28Treasure")] = (8, 2),
		[(3, "Row4-R(Treasure)")] = (8, 3),
		[(3, "Row5-LL")] = (9, 1),
		[(3, "Row5-L")] = (9, 2),
		[(3, "Row5-R")] = (9, 3),
		[(3, "Row5-RR")] = (9, 4),
		[(3, "Row6-LL")] = (10, 1),
		[(3, "Row6-L")] = (10, 2),
		[(3, "Row6-R")] = (10, 3),
		[(3, "Row6-RR")] = (10, 4),
		[(3, "Row7-LL")] = (11, 1),
		[(3, "Row7-L")] = (11, 2),
		[(3, "Row7-R")] = (11, 3),
		[(3, "Row7-RR")] = (11, 4),
		[(3, "Row8-LL")] = (12, 1),
		[(3, "Row8-L")] = (12, 2),
		[(3, "Row8-R")] = (12, 3),
		[(3, "Row8-RR")] = (12, 4),
		[(3, "Preboss-L")] = (13, 1),
		[(3, "Preboss-R")] = (13, 2),
		[(3, "BossIcon")] = (14, 1),

		[(4, "RegularBattleNode")] = (1, 1),
		[(4, "ScenarioNode")] = (2, 1),
		[(4, "ChestNode")] = (3, 1),
		[(4, "ShopNode")] = (4, 1),
		[(4, "MinibossNode")] = (5, 1),
		[(4, "BossNode")] = (6, 1),
	};

	public static readonly Dictionary<Options.GoalAct, (int, int)> FINAL_FLOOR = new() {
		[Options.GoalAct.Act3] = (3, 14),
		[Options.GoalAct.Act4] = (4, 6),
	};

	public static void CompleteCurrentFloor() {
		if (Archipelago.Instance.session == null) {
			return;
		}

		var node = StaticGameData.currentNode;
		if (node == null)	{
			return;
		}

		int act = Map.MapController.instance.Act;
		string nodename = node.name;
		var (floor, room) = MAP_LOCATION[(act, nodename)];
		// TODO: Check the settings for class-specific and nodesanity options
		int checkid = act*20 + floor;

		Archipelago.Instance.session.Locations.CompleteLocationChecks(checkid);

		// Check if this is our final floor
		var (goal_act, goal_floor) = FINAL_FLOOR[Archipelago.Instance.options.goal_act];
		if (act == goal_act && floor == goal_floor) {
			CompleteRun();
		}
	}

	public static void CompleteRun() {
		if (Archipelago.Instance.state.runComplete)
			return;
		Archipelago.Instance.state.runComplete = true;
		Archipelago.Instance.Save();

		Plugin.Logger.LogDebug("Run complete, checking conditions");
		var cruciballManager = Utils.GetResource<Cruciball.CruciballManager>();
		if (cruciballManager.currentCruciballLevel < Archipelago.Instance.options.goal_cruciball)
			return;

		// This counts as a victory, update the count
		Peglin.ClassSystem.Class cls = StaticGameData.chosenClass;
		Archipelago.Instance.state.goalCount[(int)cls]++;
		Archipelago.Instance.Save();

		// Is our goal completed?
		int count = 0;
		switch(Archipelago.Instance.options.goal_class) {
			case Options.GoalClass.Any:
				count = Archipelago.Instance.state.goalCount.Sum();
				break;
			case Options.GoalClass.All:
				count = Archipelago.Instance.state.goalCount.Min();
				break;
		}
		if (count >= Archipelago.Instance.options.goal_count) {
			Archipelago.Instance.session.SetGoalAchieved();
		}
	}

	// Send the check immediately on battle victory, for timely unlocking
	// But also when navigating after the floor, to catch non-battle floors
	// The AP server will dedupe so we don't need to worry about sending it twice
	[HarmonyPatch(typeof(Battle.BattleController), "TriggerVictory")]
	[HarmonyPrefix]
	private static void OnVictory() {
		CompleteCurrentFloor();
	}
	[HarmonyPatch(typeof(Map.MapController), "StartGoblinWalk")]
	[HarmonyPrefix]
	private static void OnNavigation() {
		CompleteCurrentFloor();
	}
}
