namespace Archipeglago;

public class Options {
	public enum GoalAct {
		Act3 = 0,
		Act4 = 1,
	}
	public GoalAct goal_act;

	public enum GoalClass {
		Any = 0,
		All = 1,
	}
	public GoalClass goal_class;

	public int goal_cruciball;
	public int goal_count;
}
