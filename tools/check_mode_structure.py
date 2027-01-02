#!/usr/bin/env python3
"""Structural checks for Simple/Advanced mode wiring (static, fast, no build).

Covers the mode-gating regressions from the Simple-mode work:
  1. MainLayout puts qb-mode-simple on the shell when UiMode.IsSimple
     (Simple's whole theme is scoped under that class).
  2. wwwroot/simple-mode.css exists, is linked from App.razor, and defines
     the token block under .qb-mode-simple.
  3. wwwroot/fonts/MaterialIcons-Regular.woff2 exists (Simple nav glyphs
     silently fall back to text without it).
  4. simple-mode.css does not leak into Advanced: no top-level (unscoped)
     rule outside @font-face/@keyframes and the .qb-mode-simple token/root.

Usage:  python3 tools/check_mode_structure.py
"""
import os
import re
import sys

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
failures = []


def check(cond, message):
    print(("ok   " if cond else "FAIL ") + message)
    if not cond:
        failures.append(message)


layout = open(os.path.join(ROOT, "Components", "Layout", "MainLayout.razor"), encoding="utf-8").read()
app = open(os.path.join(ROOT, "Components", "App.razor"), encoding="utf-8").read()
css_path = os.path.join(ROOT, "wwwroot", "simple-mode.css")
css = open(css_path, encoding="utf-8").read() if os.path.exists(css_path) else ""

check('UiMode.IsSimple ? "qb-mode-simple"' in layout.replace('\r', ''),
      "MainLayout applies .qb-mode-simple when UiMode.IsSimple")
check("simple-mode.css" in app, "App.razor links simple-mode.css")
check(os.path.exists(os.path.join(ROOT, "wwwroot", "fonts", "MaterialIcons-Regular.woff2")),
      "Material Icons woff2 present in wwwroot/fonts")

check(".qb-mode-simple {" in css or ".qb-mode-simple{" in css,
      "simple-mode.css defines the .qb-mode-simple token block")
for var in ("--ww-bg", "--ww-bg-card", "--ww-accent", "--ww-gold", "--ww-nav-active"):
    check(var in css, f"simple-mode.css defines {var}")
for color in ("#101820", "#151E27", "#1BDEF5", "#CDA747", "#494F55", "#222930"):
    check(color.lower() in css.lower(), f"web-wallet token {color} present")

# Leak guard: strip comments, @font-face and @keyframes blocks, then require
# every remaining rule selector to carry the .qb-mode-simple scope.
stripped = re.sub(r"/\*.*?\*/", "", css, flags=re.S)
stripped = re.sub(r"@font-face\s*\{[^{}]*\}", "", stripped)
stripped = re.sub(r"@keyframes\s+[^\{]+\{(?:[^{}]*\{[^{}]*\})*[^{}]*\}", "", stripped)
top_rules = re.findall(r"(^|\})\s*([^{}@]+)\{", stripped)
bad = [sel.strip() for _, sel in top_rules
       if sel.strip() and ".qb-mode-simple" not in sel]
check(not bad, "no unscoped selectors in simple-mode.css (Advanced not affected)"
      + ("" if not bad else f" — offending: {bad[:4]}"))

print()
if failures:
    print(f"FAIL — {len(failures)} check(s) failed.")
    sys.exit(1)
print("OK — Simple/Advanced mode structure intact.")
