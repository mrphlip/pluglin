from dataclasses import asdict
from typing import Any
from BaseClasses import Tutorial
from worlds.AutoWorld import World, WebWorld

from . import items, locations, options

class PeglinWeb(WebWorld):
	game = "Peglin"
	theme = "stone"
	setup_en = Tutorial(
		"Peglin Setup Guide",
		"A guide to setting up Peglin for MultiWorld.",
		"English",
		"setup_en.md",
		"setup/en",
		["phlip"],
	)
	tutorials = [setup_en]

	option_groups = options.option_groups
	options_presets = options.option_presets


class PeglinWorld(World):
	"""
	Peglin is a Pachinko Roguelike - Fight enemies by collecting special orbs and
	popping pegs to deal damage. Acquire special relics that radically change the
	game and ensure no two runs are the same. Aim carefully to survive in this
	unique turn-based RPG! 
	"""

	game = "Peglin"
	web = PeglinWeb()

	options_dataclass = options.Options
	options: options.Options

	location_name_to_id = locations.LOCATION_NAME_TO_ID
	item_name_to_id = items.ITEM_NAME_TO_ID

	#origin_region_name = ...
	def create_regions(self) -> None:
		locations.create_regions(self)
	def create_items(self) -> None:
		items.create_items(self)
	def create_item(self, name: str) -> items.PeglinItem:
		return items.create_item(self, name)
	def get_filler_item_name(self) -> str:
		return items.filler_item_name(self)

	def set_rules(self) -> None:
		#TODO: Logic
		...

	def fill_slot_data(self) -> dict[str, Any]:
		return {
			"options": self.options.as_dict(
				"goal_act", "goal_class", "goal_cruciball", "goal_count",
			),
		}
