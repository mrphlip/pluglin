from dataclasses import dataclass
import itertools
from BaseClasses import Item, ItemClassification

@dataclass
class ItemData:
	key: int
	name: str
	cls: ItemClassification
	fill_weight: int = 0

# NB: This data must match the enum in Items.cs
ITEMS = [
	ItemData(1, "1 gold", ItemClassification.filler, 2),
	ItemData(2, "5 gold", ItemClassification.filler, 5),
	ItemData(3, "10 gold pegs", ItemClassification.filler, 2),
	ItemData(4, "Heal", ItemClassification.filler, 3),
]

ITEM_NAME_TO_ID = {item.name: item.key for item in ITEMS}
ITEM_BY_ID = {item.key: item for item in ITEMS}

class PeglinItem(Item):
	game = "Peglin"

def create_items(world):
	items = []

	items_needed = len(world.multiworld.get_unfilled_locations(world.player)) - len(items)
	if items_needed > 0:
		items.extend(world.create_filler() for i in range(items_needed - len(items)))
	elif items_needed < 0:
		# TODO: What will we do in this case
		raise ValueError("More non-filler items than checks")

	world.multiworld.itempool.extend(items)

def create_item(world, name):
	key = ITEM_NAME_TO_ID[name]
	cls = ITEM_BY_ID[key].cls
	return PeglinItem(name, cls, key, world.player)

FILLER_ITEMS = [
	item for item in ITEMS
	if item.cls == ItemClassification.filler and item.fill_weight > 0
]
FILLER_NAMES = [item.name for item in FILLER_ITEMS]
FILLER_WEIGHTS = list(itertools.accumulate(item.fill_weight for item in FILLER_ITEMS))
def filler_item_name(world):
	return world.random.choices(FILLER_NAMES, cum_weights=FILLER_WEIGHTS, k=1)[0]
