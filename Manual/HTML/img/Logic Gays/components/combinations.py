#!/usr/bin/env python3

from copy import deepcopy
from itertools import product
import json


def transform(nested):
    result = []
    for key, value in nested.items():
        temp = []
        for key2, value2 in value.items():
            for val in value2:
                temp.append({"component": key, "location": key2, "value": val})
        result.append(temp)
    return result


def combinations(placements):
    result = []
    placement = placements["sludge_base"]
    for position, component in placement.items():
        for combination in product(*(placement.values())):
            if len(set(item for item in combination if item is not None)) == len(
                list(item for item in combination if item is not None)
            ):
                temp_result = deepcopy({"sludge_base": {}})
                for i, temp_placement in enumerate(placement.keys()):
                    temp_result["sludge_base"][temp_placement] = combination[i]
                other_combs = False
                placement_components = {
                    comb: placements[comb] for comb in combination if comb in placements
                }
                extensions = []
                extensions.extend(transform(placement_components))
                for combination2 in product(*extensions):
                    other_combs = True
                    for item2 in combination2:
                        if item2["component"] not in temp_result:
                            temp_result[item2["component"]] = {}
                        temp_result[item2["component"]][item2["location"]] = item2[
                            "value"
                        ]
                        result.append(temp_result)
                if not other_combs:
                    result.append(temp_result)
    return result


def main() -> None:
    components = {}
    placements = {}
    with open("component_rules.json", "rt") as f:
        components = json.load(f)
    for component, rules in components.items():
        if "placeable_areas" in rules:
            for area in rules["placeable_areas"]:
                if component not in placements:
                    placements[component] = {}
                if area not in placements[component]:
                    placements[component][area] = [None]
                for component2, rules2 in components.items():
                    if (
                        "positions" in rules2
                        and component in rules2["positions"]
                        and area in rules2["positions"][component]
                    ):
                        placements[component][area].append(component2)
    results = combinations(placements)
    print(len(results))


if __name__ == "__main__":
    main()
