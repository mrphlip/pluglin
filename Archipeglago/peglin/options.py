from dataclasses import dataclass
from Options import Choice, OptionGroup, PerGameCommonOptions, Range, Toggle

# TODO: Everything
class ThingDoer(Toggle):
	"""
	Should it do the thing
	"""
	display_name = "Thing Doer"

@dataclass
class Options(PerGameCommonOptions):
	thing_doer: ThingDoer

option_groups = [
	OptionGroup(
		"Gameplay Options",
		[ThingDoer],
	),
]
option_presets = {
	"Default": {
		"thing_doer": False,
	},
}
