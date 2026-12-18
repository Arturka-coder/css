import json
import sys
from pathlib import Path
from statistics import mean

def analyze(data):
    aircraft = data.get("aircraft", [])
    if not aircraft:
        return {"count": 0, "message": "No aircraft data"}

    def avg(field):
        values = [float(a.get(field, 0) or 0) for a in aircraft]
        return round(mean(values), 2) if values else 0

    by_type = {}
    for item in aircraft:
        kind = item.get("type", "Unknown")
        by_type[kind] = by_type.get(kind, 0) + 1

    ranked_range = sorted(
        aircraft, key=lambda a: float(a.get("flightRange", 0) or 0),
        reverse=True
    )
    ranked_capacity = sorted(
        aircraft, key=lambda a: int(a.get("passengerCapacity", 0) or 0),
        reverse=True
    )
    ranked_fuel = sorted(
        aircraft, key=lambda a: float(a.get("fuelConsumption", 0) or 0)
    )

    return {
        "count": len(aircraft),
        "byType": by_type,
        "averageFlightRange": avg("flightRange"),
        "averagePassengerCapacity": avg("passengerCapacity"),
        "averageCargoCapacity": avg("cargoCapacity"),
        "averageFuelConsumption": avg("fuelConsumption"),
        "longestRange": ranked_range[0].get("model"),
        "largestPassengerCapacity": ranked_capacity[0].get("model"),
        "lowestFuelConsumption": ranked_fuel[0].get("model")
    }

def main():
    if len(sys.argv) < 2:
        print("Usage: python fleet_analytics.py input.json [output.json]")
        raise SystemExit(2)

    source = Path(sys.argv[1])
    data = json.loads(source.read_text(encoding="utf-8"))
    report = analyze(data)
    result = json.dumps(report, ensure_ascii=False, indent=2)

    if len(sys.argv) >= 3:
        Path(sys.argv[2]).write_text(result, encoding="utf-8")

    print(result)

if __name__ == "__main__":
    main()
