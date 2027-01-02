#!/usr/bin/env python3
"""Keep Simple mode's scoped theme (wwwroot/simple-mode.css) and Advanced's
shared dark tokens (wwwroot/app.css :root) on the same palette.

The two files name the same colors differently (--ww-* vs --qb-*), so this
check compares resolved RGB values: bg / card / raised|card-alt / elevated,
accent cyan, gold, and the two borders. Fails when they drift apart, which
is how one mode ends up visually off-brand again.

Usage:  python3 tools/check_palette.py
"""
import re
import sys

HERE = os_dir = __file__
import os

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
SIMPLE = os.path.join(ROOT, "wwwroot", "simple-mode.css")
APP = os.path.join(ROOT, "wwwroot", "app.css")


def block(path, pattern):
    css = open(path, encoding="utf-8").read()
    m = re.search(pattern, css, re.S)
    if not m:
        sys.exit(f"FAIL: cannot find {pattern} in {path}")
    return m.group(1)


def get(css_block, var):
    m = re.search(re.escape(var) + r"\s*:\s*([^;]+);", css_block)
    return m.group(1).strip() if m else None


def rgb(value):
    """Resolve #RRGGBB or rgba(r,g,b,a) to (r,g,b) for comparison."""
    value = value.strip()
    m = re.match(r"^#([0-9a-fA-F]{6})$", value)
    if m:
        h = m.group(1)
        return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))
    m = re.match(r"^rgba?\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)", value)
    if m:
        return tuple(int(x) for x in m.groups())
    return None


def main():
    simple = block(SIMPLE, r"\.qb-mode-simple\s*\{(.*?)\}")
    app = block(APP, r":root\s*\{(.*?)\}")

    # (name, simple var, app var, exact-match required?)
    checks = [
        ("background",     "--ww-bg",           "--qb-bg-primary"),
        ("card",           "--ww-bg-card",      "--qb-bg-card"),
        ("raised/panel",   "--ww-bg-raised",    "--qb-bg-card-alt"),
        ("hover/elevated", "--ww-bg-hover",     "--qb-bg-elevated"),
        ("accent cyan",    "--ww-accent",       "--qb-accent-cyan"),
        ("gold",           "--ww-gold",         "--qb-accent-gold"),
        ("nav border",     "--ww-border",       "--qb-border"),
        ("text",           "--ww-text",         "--qb-text-primary"),
    ]

    status = 0
    print(f"{'token':<14} {'simple':<22} {'advanced':<22} verdict")
    for name, sv, av in checks:
        s_val, a_val = get(simple, sv), get(app, av)
        s_rgb, a_rgb = rgb(s_val or ""), rgb(a_val or "")
        if s_rgb is None or a_rgb is None:
            print(f"{name:<14} {str(s_val):<22} {str(a_val):<22} UNPARSABLE")
            status = 1
        elif s_rgb == a_rgb:
            print(f"{name:<14} {str(s_val):<22} {str(a_val):<22} ok")
        else:
            print(f"{name:<14} {str(s_val):<22} {str(a_val):<22} DRIFT")
            status = 1

    print()
    if status == 0:
        print("OK — Simple and Advanced dark palettes match.")
    else:
        print("FAIL — palettes drifted; update simple-mode.css or app.css :root.")
    return status


if __name__ == "__main__":
    sys.exit(main())
