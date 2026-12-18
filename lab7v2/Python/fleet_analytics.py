import json
import sys
from statistics import mean

def analyze(payload):
    aircraft = payload.get("aircraft", [])
    if not aircraft:
        return {"count": 0, "byType": {}, "message": "No aircraft"}

    def avg(field):
        vals = [float(a.get(field, 0) or 0) for a in aircraft]
        return round(mean(vals), 2) if vals else 0

    groups = {}
    for item in aircraft:
        key = item.get("type", "Unknown")
        groups[key] = groups.get(key, 0) + 1

    return {
        "count": len(aircraft),
        "byType": groups,
        "averageFlightRange": avg("flightRange"),
        "averagePassengerCapacity": avg("passengerCapacity"),
        "averageCargoCapacity": avg("cargoCapacity"),
        "averageFuelConsumption": avg("fuelConsumption"),
        "bestRangeModel": max(aircraft, key=lambda a: a.get("flightRange", 0)).get("model"),
        "lowestFuelModel": min(aircraft, key=lambda a: a.get("fuelConsumption", 0)).get("model"),
        "highestCargoModel": max(aircraft, key=lambda a: a.get("cargoCapacity", 0)).get("model")
    }

if __name__ == "__main__":
    with open(sys.argv[1], encoding="utf-8") as f:
        data = json.load(f)
    print(json.dumps(analyze(data), ensure_ascii=False, indent=2))