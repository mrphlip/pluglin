from BaseClasses import Location, Region

def _build_location_dict():
    act_lengths = [13, 13, 14, 6]
    floor_suffix = {
        (1, 5): " (Skippable)",
        (1, 7): " (Skippable)",
        (1, 8): " (Treasure)",
        (1, 9): " (Skippable)",
        (1, 13): " (Boss)",
        (2, 5): " (Skippable)",
        (2, 8): " (Skippable)",
        (2, 9): " (Treasure)",
        (2, 12): " (Skippable)",
        (2, 13): " (Boss)",
        (3, 8): " (Treasure)",
        (3, 14): " (Boss)",
        (4, 1): " (Battle)",
        (4, 2): " (Event)",
        (4, 3): " (Treasure)",
        (4, 4): " (Shop)",
        (4, 5): " (Miniboss)",
        (4, 6): " (Boss)",
    }
    for act, length in enumerate(act_lengths, 1):
        for floor in range(1, length + 1):
            yield (act*20+floor), f"Act {act} Floor {floor:2d}{floor_suffix.get((act, floor), '')}"
    # TODO: Add more check locations

LOCATION_ID_TO_NAME = dict(_build_location_dict())
LOCATION_NAME_TO_ID = {name: key for key, name in LOCATION_ID_TO_NAME.items()}

class PeglinLocation(Location):
    game = "Peglin"

def create_regions(world):
    # TODO: Nontrivial everything
    dummy = Region("Menu", world.player, world.multiworld)
    world.multiworld.regions.append(dummy)
    dummy.locations.extend(
        Location(world.player, name, key, dummy)
        for key, name in LOCATION_ID_TO_NAME.items()
    )
