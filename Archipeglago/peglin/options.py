from dataclasses import dataclass
from Options import Choice, OptionGroup, PerGameCommonOptions, Range, Toggle

# TODO: Everything
class GoalClass(Choice):
	"""
	Need to beat the game as one class, or all of them?
	"""
	display_name = "Win as class"

	option_Any_class = 0
	option_All_classes = 1

	default = option_Any_class

class GoalCount(Range):
	"""
	How many victories are needed to complete the goal.
	"""
	display_name = "Victories needed"

	range_start = 1
	range_end = 10
	default = 3

class GoalAct(Choice):
	"""
	Is reaching Act 4 necessary to count as a victory?
	"""
	display_name = "Required act"

	option_Act_3 = 0
	option_Act_4 = 1

	alias_Act3 = alias_Mines = option_Act_3
	alias_Act4 = alias_Core = option_Act_4

	default = option_Act_3

class GoalCruciball(Range):
	"""
	Is a certain Cruciball level needed to count as a victory?
	"""
	display_name = "Required Cruciball"

	range_start = 0
	range_end = 20
	default = 0

@dataclass
class Options(PerGameCommonOptions):
	goal_act: GoalAct
	goal_class: GoalClass
	goal_cruciball: GoalCruciball
	goal_count: GoalCount

option_groups = [
	OptionGroup(
		"Goal Options",
		[GoalAct, GoalClass, GoalCruciball, GoalCount],
	),
]
option_presets = {}
