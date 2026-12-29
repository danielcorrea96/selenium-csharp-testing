#!/usr/bin/env python3
"""Imprime un filtro de `dotnet test` con los escenarios fallidos de un JUnit XML (vacío si no hay).

Uso: python3 scripts/failed-tests-filter.py TestResults/e2e.xml
Un esquema del escenario se repite entero: el filtro va por método, sin los argumentos del ejemplo.
"""
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def main() -> int:
    report = Path(sys.argv[1])
    if not report.exists():
        return 0

    names = []
    for case in ET.parse(report).getroot().iter("testcase"):
        if case.find("failure") is None and case.find("error") is None:
            continue
        method = case.get("name", "").split("(")[0]
        name = f"{case.get('classname', '')}.{method}"
        if method and name not in names:
            names.append(name)

    print("|".join(f"FullyQualifiedName~{name}" for name in names))
    return 0


if __name__ == "__main__":
    sys.exit(main())
