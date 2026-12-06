#!/usr/bin/env python3
"""Resume un JUnit XML en una tabla Markdown por feature (para $GITHUB_STEP_SUMMARY).

Uso: python3 scripts/junit-summary.py TestResults/e2e.xml "Título"
"""
import sys
import xml.etree.ElementTree as ET
from collections import defaultdict
from pathlib import Path


def main() -> int:
    report = Path(sys.argv[1])
    title = sys.argv[2] if len(sys.argv) > 2 else "Resultados"
    print(f"### {title}\n")
    if not report.exists():
        print("No se encontraron resultados JUnit.")
        return 0

    groups = defaultdict(lambda: {"tests": 0, "failed": 0, "skipped": 0, "time": 0.0})
    failures = []
    for case in ET.parse(report).getroot().iter("testcase"):
        group = case.get("classname", "?").split(".")[-1]
        stats = groups[group]
        stats["tests"] += 1
        stats["time"] += float(case.get("time", 0) or 0)
        if case.find("failure") is not None or case.find("error") is not None:
            stats["failed"] += 1
            failures.append(f"- `{group}`: {case.get('name')}")
        elif case.find("skipped") is not None:
            stats["skipped"] += 1

    total = sum(g["tests"] for g in groups.values())
    failed = sum(g["failed"] for g in groups.values())
    skipped = sum(g["skipped"] for g in groups.values())
    print(f"**{total - failed - skipped}/{total} en verde** ({failed} fallidos, {skipped} omitidos)\n")
    print("| | Feature / clase | Tests | Fallidos | Tiempo (s) |")
    print("|---|---|---|---|---|")
    for name, g in sorted(groups.items()):
        print(f"| {'❌' if g['failed'] else '✅'} | `{name}` | {g['tests']} | {g['failed']} | {g['time']:.1f} |")
    if failures:
        print("\n**Fallidos**\n")
        print("\n".join(failures))
    return 0


if __name__ == "__main__":
    sys.exit(main())
