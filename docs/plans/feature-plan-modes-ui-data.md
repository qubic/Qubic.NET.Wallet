# Qubic Wallet — Feature Plan: Modes, UI Rewrite, Data Handling

Grounded in the current code (repo `Qubic.NET.Wallet`, base `dev`). Scope facts this plan relies on:

| Fact | Where | Consequence |
|---|---|---|
| 25 razor pages, 6 nav sections (TRANSACTIONS / ASSETS / DEFI / HISTORY / TOOLS / DEVELOPER) | `Components/Pages/*`, `NavMenu.razor` | Full big-bang rewrite is unrealistic; must be incremental |
| **`ModuleVisibilityService` already exists** — 12 toggleable pages (`SendMany, Assets, Qx, Qswap, Qearn, Msvault, ScAuctions, Voting, Governance, Ccf, Watchlist, SignVerify`), stored per-key in `settings.json` via `settings.SetCustom("module.X", bool)`, default **visible**, drives `NavMenu` | `Services/WalletModules.cs` | Simple/Advanced mode can be a **preset layer on top of this** — no new visibility plumbing needed |
| `FeatureService` separately gates `WalletConnect`, `LocalSigningEndpoint`, `DeveloperTools` | `Qubic.Services.Features` | DevTools/Developer section is already feature-gated — perfect anchor for "Advanced" |
| No first-run wizard exists; `Home.razor` is the unlock/landing screen | grep: only `Home_Welcome` string | Clean slate for onboarding |
| `QubicSettingsService` = `settings.json` in `%LOCALAPPDATA%/QubicWallet` (custom key/value API `GetCustom/SetCustom`) | `Qubic.Services.QubicSettingsService` | Mode flag is one `SetCustom("ui.mode", …)` away |
| Vault file: **one encrypted file at a user-chosen path** (default suggestion `Cfg.StorageDirectory/vault.dat`), created via `DialogService.ShowSaveFileAsync`, opened via file picker; `VaultFileHistory` keeps recents in settings; `QubicVaultImporter` imports web/mobile vault files | `VaultOverview.razor`, `Helpers/VaultFileHistory.cs`, `Services/QubicVaultImporter.cs` | The "two files" confusion: vault path is user-visible and user-chosen, wallet DB is hidden with a **hash filename** |
| Wallet DB: per-seed **encrypted SQLite** `~/.local/share/QubicWallet/<sha256(seed)16><netsuffix>.walletdb`, opened with a seed-derived passphrase; holds history, balance cache, tracked txs, sync watermarks. Legacy txdb migration (`MigrateLegacyTxdb`) already exists | `WalletStorageService.GetDbPath` | Pattern for migration already proven — data consolidation can follow it |
| `VaultActivationService.Activate()` is the **single chokepoint** that wires seed → session + DB + tracker + settings | `Services/VaultActivationService.cs` | Data-layer changes only need to touch one activation path |
| `TransactionTrackerService` still carries a legacy non-DB fallback (file + `SetEncryptionKey`) | `TransactionTrackerService.cs` | Dead-ish code that can be deleted during data cleanup |

---

## Recommended order (and why)

**M1 Simple/Advanced mode → M2 Data handling → M3 UI rewrite (tiered).**

- Mode first: small, standalone, immediately user-visible, and it **constrains the UI redesign** (the new UI must be designed for two densities from day one — retrofitting "simple" into a finished redesign is far more expensive).
- Data second: invisible plumbing that everything else sits on. Doing it **before** the redesign means redesigned pages are built against the final data layer, not migrated twice.
- UI rewrite last and **tiered**: it's the longest track; it consumes both prior milestones.

---

# Feature 1 — Simple / Advanced mode

## Concept

Two named presets over existing mechanisms, not a parallel UI:

| | **Simple** (default for new users) | **Advanced** (today's wallet) |
|---|---|---|
| Nav | Home · Send · Receive · History · Assets · Settings | Everything, all sections |
| Hidden | SendToMany, QX, QSwap, QEarn, MSVault, SC Auctions, Voting, Governance, CCF, Watchlist, Sign/Verify, DevTools, Contract Console, Local Endpoint | none |
| Home | Balance + big Send/Receive actions + recent txs | current technical landing |
| Send form | Amount + destination only; tick = Auto (no preview); payment requests via QR button | full form incl. Target Tick control |
| Settings | Language, network, appearance, mode switch, backup | + modules, features, sync, developer |

Mechanically: `UiMode` stored as `settings.SetCustom("ui.mode", "simple"|"advanced")`; a new `UiModeService` maps mode → module visibility defaults and exposes `IsSimple`; `NavMenu`/pages consult it. **Crucially, per-module toggles remain user-overridable on top of the preset** — switching to Simple does not permanently destroy a power user's custom module selection; the custom deltas are kept and restored when they switch back.

**Decided: DeFi is offered on demand in Simple mode.** The Simple nav ends with a **"More"** entry listing everything that's hidden (QEarn, QX, Voting, …) with one-line plain-language descriptions ("Stake and earn", "Trade QU for other assets"). Picking one enables that module on the spot and jumps to it — no Settings detour, no permanent clutter: the module simply appears in the nav from then on (its per-module toggle flips, exactly like the Settings → Modules path would).

## First-run choice

New `FirstRunWizard` modal/overlay shown when `settings.GetCustom<string>("ui.mode") == null` (i.e. only truly-first start; existing users skip it — their current all-visible state maps to Advanced):

1. **Screen 1 — "How do you want to use Qubic Wallet?"** Two large cards: *Simple — the essentials: send, receive, track* / *Advanced — everything including trading, governance and dev tools*. One click, no jargon, changable later.
2. **Screen 2** (Simple pickers only): create-or-unlock vault (existing flows reused) → straight to Home.
3. Advanced pickers land directly on today's Home.

## Phasing

- **1a — foundation (≈2–3 dev-days):** `UiModeService` + mode setting; first-run dialog (mode cards only); Settings UI: mode switcher + "you can always change this"; NavMenu respects mode.
- **1b — mode-aware surfaces (≈3–5 dev-days):** Simple-mode Home (balance hero card, Send/Receive buttons, 5 recent txs, "everything else" link into Advanced areas); Simple-mode Send (hide tick control/preview — PR #11's toggle makes this trivial, hide asset/message rows behind "More options"); Settings page splits into simple/advanced panes.
- **1c — polish (≈2–3 dev-days):** empty-state hints in Simple mode ("Enable QX trading in Settings → Modules"), docs, i18n (6 languages via `strings.py`).

**Total ≈ 1.5–2.5 weeks.** Ship 1a alone as a release — it's self-contained.

---

# Feature 2 — Complete UI rewrite (clearer, less technical)

## Diagnosis — what makes it feel technical today

1. **Information architecture mirrors engineering, not tasks.** Six sections named after subsystems (DEFI with 8 sub-pages, HISTORY, TOOLS, DEVELOPER). A user who wants "get my tokens" must know what QX/QSwap/QEarn/MSVault mean.
2. **Raw primitives surfaced.** Identities as 60-char strings, target ticks, epochs, tick offsets, chain generation, struct editors, contract consoles — all first-class UI citizens.
3. **Inconsistent patterns per page.** Each of the 25 pages grew its own table/filter/form styling (e.g. Assets.razor 44 KB, MsvaultOps.razor 85 KB, Ccf.razor 62 KB — monoliths with bespoke markup).
4. **No visual hierarchy for money.** Home and Assets don't lead with *balance, send, receive*; they lead with grids and tooling.

## Approach — redesign system-first, migrate page-by-page (no fork, no "v2 branch")

- **2a — Design foundations (≈1.5–2 weeks):** a small design token layer (CSS variables: spacing, radii, type scale, colors) + a shared component kit extracted from what already works (`AddressDisplay`, `QuAmountInput`, `QrPasteButton`, `ConfirmModal`, `TransactionProgressHost` — these are the right atoms; unify them). Add the missing atoms every page needs: `AmountDisplay`, `TxRow`, `PageHeader` (title + one-line human description + actions), `EmptyState`, `SectionCard`. Deliverable: a `/styleguide` dev page.
- **2b — Information architecture (≈3–5 dev-days):** task-oriented nav:
  - **Wallet** (Home/Dashboard) · **Send** · **Receive** · **Assets** · **Activity** (history + pending txs merged) · **Earn & Trade** (QX/QSwap/QEarn, with plain-language subtitles: "Trade QU for other assets", "Stake and earn") · **Community** (Voting/Governance/CCF/SC Auctions) · **More** (tools, dev — advanced mode only).
  - Plain-language page subtitles everywhere ("Target tick — when your transaction gets included. Auto is fine for almost everyone").
- **2c–2f — Page migration in four tiers,** each tier shippable:
  - **Tier 1 (the money path):** Home, Send, Receive, TxHistory. Highest traffic, sets the pattern.
  - **Tier 2:** Assets, Watchlist→Activity merge, VaultOverview (accounts).
  - **Tier 3:** QX, QSwap, QEarn, SendToMany.
  - **Tier 4:** MSVault, CCF, Governance, Voting, ScAuctions, SignVerify, DevTools/ContractConsole (these may stay "advanced-skin" longest).
- Rule for every migration: behavior preserved, i18n keys reused, old markup deleted (no parallel old/new page), page-by-page PR with before/after screenshots.

**Total ≈ 6–10 weeks elapsed** (tiers run between other work). The mode work (Feature 1) is deliberately first so Tier-1 pages ship with simple/advanced variants from the start.

---

# Feature 3 — Better data handling (one story instead of "vault file + wallet db")

## The actual problem (from the code)

A user today faces: **a vault file** they had to choose a path for (`vault.dat`, or wherever they saved it — the app even keeps a recents list because people lose it) and **an invisible per-seed wallet DB** with an opaque hashed filename (`3f2a…c1.walletdb`). Nothing in the UI explains the relationship ("the wallet db *belongs to* the seeds in my vault"), where data lives, or what to back up. Backup story = "copy some file somewhere", which users can't articulate.

## Target model — "one wallet, one folder"

- **A single wallet directory** (default `%LOCALAPPDATA%/QubicWallet`), presented in the UI as *your wallet lives here; back up this folder*:
  - `wallet.dat` — the vault (renamed/relocated default; existing `vault.dat` stays and is auto-adopted)
  - `data/` — per-seed DBs (today's hash names move under it; names may become human-readable `data/<label>.walletdb`)
  - `settings.json`
- **UI surfaces one concept: "Wallet data".** A new Settings pane shows: where data lives, which seeds exist, last backup, **Export backup** (zips vault + selected seed DBs + settings into one dated file) and **Restore backup**. This kills the confusion even before any file moves.
- **Vault-file UX for imports stays** (web/mobile import is a real use case) but becomes an explicit *Import* action, not the primary mental model.

## Migration & back-compat (the critical part)

- On startup: if old layout detected (vault at any historical path from `VaultFileHistory`, DBs at root of storage dir) → **auto-migrate by moving** into the new layout, write a marker file, never delete the originals until two successful runs.
- Old vault paths keep working: opening a `*.dat` anywhere still functions (import path unchanged); the new default is only for *new* installs.
- `VaultActivationService.Activate()` is the single chokepoint — path/layout changes are contained there plus `WalletStorageService.GetDbPath`.
- Delete the legacy `TransactionTrackerService` file-fallback path once DB-mode is guaranteed (it's already dead when the DB is open).

## Phasing

- **3a — Wallet data pane + Export/Restore backup (≈3–4 dev-days):** zero file moves; removes 80% of the confusion through explanation + one-click backup. **This alone is shippable.**
- **3b — unified directory layout + auto-migration (≈4–6 dev-days):** move vault default into the wallet dir, DBs under `data/`, marker + rollback, tests with both fresh and migrated profiles.
- **3c — cleanup (≈1–2 dev-days):** remove tracker legacy fallback, tidy `VaultFileHistory` UX (now mostly subsumed), docs.

**Total ≈ 2 weeks.** Highest-risk milestone (touches seed-derived paths) → do it **before** the UI rewrite so pages build on the final layout, and gate with explicit migration tests.

---

## Roadmap at a glance

| Milestone | Scope | Effort | Ships alone? |
|---|---|---|---|
| **M1a** | Mode foundation + first-run dialog | 2–3 d | ✅ |
| **M1b** | Simple Home / Simple Send / split Settings | 3–5 d | ✅ (with 1a) |
| **M3a** ← pulled forward | Wallet-data pane + backup/restore | 3–4 d | ✅ |
| **M3b+c** | Directory consolidation + migration + cleanup | 1–1.5 wk | ✅ |
| **UI 2a** | Design tokens + component kit + styleguide | 1.5–2 wk | ✅ (invisible) |
| **UI 2b** | New IA / nav | 3–5 d | ✅ |
| **UI 2c** | Tier-1 pages: Home, Send, Receive, Activity | 2–3 wk | ✅ |
| **UI 2d–2f** | Tiers 2–4 | 4–6 wk | ✅ per tier |

Total: roughly **3 months** with the UI tail stretching further; every milestone ships value on its own. M1a/M1b and M3a can even run in parallel with early UI 2a design work.

## Risks

- **Data migration** is the only milestone that can lose user data → auto-migrate must copy-then-verify-then-move, keep originals, and be tested against real-world profiles (multiple vault history entries, both networks, chain-generation keys).
- **Module-preset vs. custom toggles** interplay in M1 must preserve user overrides (spec'd above) or power users will revolt.
- **UI rewrite scope creep** — the tier rule ("old markup deleted, behavior preserved") keeps each page PR reviewable; resist redesigning behavior during migration.

## Decisions made

1. **Order: M1 → M3 → UI** (user-approved). Data handling lands before the redesign so pages build on the final layout.
2. **Simple mode offers DeFi on demand** via a "More" entry that enables modules on the spot (user-approved; spec'd in Feature 1).
3. **One vault file in Simple mode; switching stays available** (user-approved). Simple mode presents a single auto-managed vault; multi-vault-file switching remains a first-class *Advanced* feature. The "one wallet, one folder" target model (Feature 3) still applies, with vault switching as an Advanced-only surface.
4. **UI rewrite keeps Bootstrap** (user decided after the framework question — "don't understand" → keep what's proven). Scope is a token-based re-skin + component kit on top of Bootstrap/Bootstrap Icons; no framework swap this cycle.
5. **M1a shipped** on branch `feat/simple-advanced-mode`: UiModeService, first-run wizard, mode-aware nav with "More" on-demand entry, Settings switcher, Simple-mode Send (tick hidden, auto note). Simple-mode Home / split Settings (M1b) still open.

## Open questions
1. **Order: M1 → M3 → UI** (user-approved). Data handling lands before the redesign so pages build on the final layout.
2. **Simple mode offers DeFi on demand** via a "More" entry that enables modules on the spot (user-approved; spec'd in Feature 1).

## Open questions
1. One vault file per install going forward (auto-managed), or keep multi-vault-file switching as a first-class advanced feature?
2. For the UI rewrite: keep Bootstrap + Bootstrap Icons, or is a token-based re-skin (still Bootstrap underneath) the ceiling for this cycle?
