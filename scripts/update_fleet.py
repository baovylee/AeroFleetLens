#!/usr/bin/env python3
"""Rebuild Datasets/aircraft.csv from the Canadian Civil Aircraft Register.

Usage: python3 scripts/update_fleet.py [--owner "Jazz Aviation LP"] [--zip FILE]
"""
import argparse
import csv
import io
import urllib.request
import zipfile
from pathlib import Path

URL = "https://wwwapps.tc.gc.ca/Saf-Sec-Sur/2/CCARCS-RIACC/download/ccarcsdb.zip"
OUTPUT = Path(__file__).resolve().parent.parent / "Datasets" / "aircraft.csv"

# Column positions in carscurr.txt (documented in carslayout.txt inside the zip)
MARK, COMMON_NAME, MODEL, SERIAL = 0, 3, 4, 5
EFFECTIVE_DATE, MANUFACTURE_DATE, STATUS = 22, 31, 38

# Register model name -> (display name, manufacturer)
MODELS = {
    "CL-600-2D24 (Series 900)": ("CRJ-900", "Bombardier"),
    "DHC-8-402": ("Dash 8-400", "De Havilland Canada"),
    "ERJ 170-200 SU": ("Embraer 175", "Embraer"),
}


def read_rows(archive, name):
    text = archive.read(name).decode("latin-1")
    return csv.reader(io.StringIO(text))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--owner", default="Jazz Aviation LP")
    parser.add_argument("--zip", help="use an already downloaded ccarcsdb.zip")
    args = parser.parse_args()

    if args.zip:
        data = Path(args.zip).read_bytes()
    else:
        with urllib.request.urlopen(URL, timeout=120) as response:
            data = response.read()

    with zipfile.ZipFile(io.BytesIO(data)) as archive:
        owner = args.owner.casefold()
        marks = {
            row[0].strip()
            for row in read_rows(archive, "carsownr.txt")
            if len(row) > 1 and row[1].strip().casefold() == owner
        }
        fleet = []
        for row in read_rows(archive, "carscurr.txt"):
            if len(row) <= STATUS or row[MARK].strip() not in marks:
                continue
            if row[STATUS].strip() != "Registered":
                continue
            raw_model = row[MODEL].strip()
            model, maker = MODELS.get(raw_model, (raw_model, row[COMMON_NAME].strip()))
            registered = row[EFFECTIVE_DATE].strip().replace("/", "-")
            year = row[MANUFACTURE_DATE].strip()[:4]
            if not registered or not year:
                print(f"Skipped C-{row[MARK].strip()}: missing date")
                continue
            # The register has no delivery date, so DeliveryDate holds the
            # date the current registration took effect. ImageUrl stays empty.
            fleet.append([f"C-{row[MARK].strip()}", model, maker, year,
                          row[SERIAL].strip(), registered, ""])

    if not fleet:
        raise SystemExit(f"No registered aircraft found for {args.owner!r}; CSV not changed.")

    fleet.sort()
    with OUTPUT.open("w", newline="", encoding="utf-8") as file:
        writer = csv.writer(file, lineterminator="\n")
        writer.writerow(["Registration", "Model", "Manufacturer", "ManufacturingYear",
                         "SerialNumber", "DeliveryDate", "ImageUrl"])
        writer.writerows(fleet)
    print(f"Wrote {len(fleet)} aircraft to {OUTPUT}")


if __name__ == "__main__":
    main()
