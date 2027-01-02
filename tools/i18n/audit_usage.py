#!/usr/bin/env python3
"""Cross-check localization usage: every Loc["Key"] referenced in markup/code
must exist in strings.py, and report keys that are never referenced.

Catches the used-but-undefined class of bug (a missing key renders literally
in the UI). Exit code 1 when any referenced key is missing, so it can gate CI.

Usage:  python3 tools/i18n/audit_usage.py [--root PATH]
"""
import importlib.util
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))

LOC_RE = re.compile(r'Loc\[\s*("([^A-Za-z0-9_$]*)|\'([^A-Za-z0-9_$]*))?([A-Za-z0-9_]+)"?\s*\]')
# Simpler, robust: match Loc["Key"] or Loc['Key'] with literal keys only
LITERAL_RE = re.compile(r'''Loc\[\s*(['"])([A-Za-z0-9_]+)\1\s*\]''')
DYNAMIC_RE = re.compile(r'''Loc\[\s*\$''')


def load_strings():
    spec = importlib.util.spec_from_file_location("strings", os.path.join(HERE, "strings.py"))
    m = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(m)
    return set(m.STRINGS.keys())


def scan(root, defined):
    used = {}          # key -> first file:line
    dynamic_files = [] # files that build keys at runtime (suppress unused warnings)
    for dirpath, dirnames, filenames in os.walk(root):
        dirnames[:] = [d for d in dirnames if d not in ("bin", "obj", "node_modules", "__pycache__", ".git")]
        for fn in filenames:
            if not fn.endswith((".razor", ".cs")) or fn.endswith(".g.cs"):
                continue
            path = os.path.join(dirpath, fn)
            rel = os.path.relpath(path, root)
            text = open(path, encoding="utf-8", errors="replace").read()
            if DYNAMIC_RE.search(text):
                dynamic_files.append(rel)
            for m in LITERAL_RE.finditer(text):
                key = m.group(2)
                line = text.count("\n", 0, m.start()) + 1
                used.setdefault(key, f"{rel}:{line}")
    return used, dynamic_files


def main():
    root = sys.argv[sys.argv.index("--root") + 1] if "--root" in sys.argv else DEFAULT_ROOT
    defined = load_strings()
    used, dynamic_files = scan(root, defined)

    missing = sorted(k for k in used if k not in defined)
    unused = sorted(k for k in defined if k not in used)

    print(f"defined keys: {len(defined)}   referenced keys: {len(used)}")
    if dynamic_files:
        print("note: dynamic Loc keys built at runtime in: " + ", ".join(sorted(dynamic_files)))

    status = 0
    if missing:
        status = 1
        print(f"\nMISSING ({len(missing)}) — referenced in markup but not in strings.py:")
        for k in missing:
            print(f"  {k}   <- {used[k]}")
    if unused:
        print(f"\nunused ({len(unused)}) — defined but never referenced (info only):")
        for k in unused[:20]:
            print(f"  {k}")
        if len(unused) > 20:
            print(f"  … and {len(unused) - 20} more")

    if status == 0:
        print("\nOK — every referenced localization key is defined.")
    return status


if __name__ == "__main__":
    sys.exit(main())
