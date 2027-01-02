#!/usr/bin/env python3
"""One-shot pre-flight: run every static check that guards the
Simple/Advanced mode work. Exit 1 if any fails; wire into CI or run
before pushing.

Usage:  python3 tools/check_all.py
"""
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))


def run(script):
    print(f"── {script} " + "─" * max(1, 50 - len(script)))
    r = subprocess.run([sys.executable, os.path.join(HERE, script)])
    return r.returncode


results = [
    ("gen.py (i18n completeness)", subprocess.run(
        [sys.executable, os.path.join(HERE, "i18n", "gen.py")],
        capture_output=True, text=True)),
]

print("── i18n/gen.py " + "─" * 40)
out = results[0][1]
print(out.stdout.strip())
if out.stderr.strip():
    print(out.stderr.strip())
gen_bad = "0 gaps" not in out.stdout

usage = run(os.path.join("i18n", "audit_usage.py"))
palette = run("check_palette.py")
structure = run("check_mode_structure.py")

print()
failed = gen_bad or usage or palette or structure
if failed:
    print("FAIL — one or more checks failed.")
    sys.exit(1)
print("ALL CHECKS PASSED.")
