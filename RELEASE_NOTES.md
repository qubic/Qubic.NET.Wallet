# v0.9.0

Introduces **Simple and Advanced mode** — the wallet now asks how you want to use it and adapts to that, while keeping everything reachable on demand. First 0.9.x release; covers everything since v0.8.2.

## Features
- **Simple and Advanced mode.** On first start the wallet asks how you want to use it: **Simple** — the essentials (send, receive, balances, history, assets) — or **Advanced** — everything, including trading, governance and developer tools. The choice is one click, is asked only once, and can be changed anytime under *Settings → Interface*; the change applies immediately. In Simple mode the navigation shows only the essentials plus a **More** entry listing every hidden page (QX Trading, QSwap, QEarn, MSVault, SC Auctions, Voting, Governance, CCF, Watchlist, Sign/Verify, Send to Many) — picking one enables it on the spot and jumps straight to it, so nothing is out of reach but nothing clutters the menu. **Show all** restores the full menu at once. Per-page visibility toggles from *Settings → Features* still work on top of either mode and are preserved when you switch. The developer section (Dev Tools, Contract Console) is hidden in Simple mode. On the Send page, Simple mode hides the Target Tick control — timing is handled automatically (a note explains this); Advanced keeps the full control with live tick preview.

---

# v0.8.2

## Features
- **Payment requests apply straight from the destination field on Send.** The dedicated input field above it ("Paste a payment request …") is gone — its placeholder read like a second destination and was easy to mistake for the recipient box. The destination field's existing QR button now applies a **payment request** as well (`qubic:` link or QR image): click it to decode the QR image on the clipboard (falling back to a copied `qubic:` link, or pick an image file), paste a `qubic:` link with Ctrl+V while the form has the focus, or drop a QR image onto the destination field. Destination, amount, tick and message fill in automatically, with the same note and network-mismatch warning as before; a QR image without a code or a link that does not parse shows a warning, and pasting a plain identity keeps working as before. Receive's QR codes and payment links are unchanged.

## Fixes
- **Tracked transactions no longer stay stuck on "Unknown".** Once the tracker gave up on a transaction (target tick long past, no verdict yet) it was never re-checked — even after the wallet's own history sync later recorded that same transaction with its outcome, so it kept showing "Unknown" in *Tracked* while the identical hash sat in *All Transactions* as an included transaction. While a wallet is open, a background reconciler now periodically matches Unknown tracked transactions against the synced history: a hash found there proves the transaction was included in a tick, the recorded outcome decides **Confirmed** vs **Failed** (inclusion without a recorded outcome counts as confirmed), and the repaired status is written back so every page shows it. A small toast tells you how many rows were repaired. Pending transactions are untouched, and Confirmed/Failed are never downgraded.
- **Failed unlocks no longer fail silently.** If opening the wallet database throws during unlock, the error is now logged to the console instead of being swallowed.

---

# v0.8.1

First public 0.8.x release. Brings multi-language support, a redesigned Vault page, computor governance, a send-progress dialog and a number of fixes. Covers everything since v0.7.1.

## Features
- **Thousands separators on every QU amount field.** Send, Send to Many, Receive (payment request), QEarn lock/unlock, QSwap amounts, QX / SC-Auction price, MSVault deposit, release and fee settings, CCF and Voting amounts, the faucet and the Contract Console all group the amount **as you type** — `1` `2` `5` `0` `0` `0` `0` reads `1,250,000` — so a long amount can be checked at a glance while you enter it. The amount behind the box moves with every keystroke, so totals, fees and payment links stay in step, and the caret holds its place when a separator joins or leaves. Letters never reach the box; a pasted `1.250.000`, `1 250 000` or `1,250,000.00` is read back correctly, and a paste with no number in it (`12abc`) keeps the amount that was there. Entry is still a whole number of QU, and losing focus is when the amount settles — a minimum (Send, QEarn) is applied there, so typing `0` on the way to `500` does not jump to 1; a fraction such as `12,5` counts as 12 QU, never 125. Share counts, ticks, epochs, indices and Governance values (which are in millionths) keep plain number fields. Send to Many's *Import from Text* reads a grouped amount the same way, and a `;`- or tab-separated line no longer breaks when its amount contains commas.
- **Multi-language support.** The wallet displays in **English, Spanish, French, German, Russian and Chinese**, chosen under *Settings → Language* (reachable without unlocking); the choice is saved. The entire interface is translated — every page, the app shell, navigation, the network banner and editor, the signing review, and in-code status/validation/error messages. Library-sourced strings (optional-feature descriptions, capability names, signing-review warning titles) are translated in the wallet, mapped by the stable identifiers the library exposes, so the library stays culture-agnostic. Changing the language restarts the app so the new language applies everywhere. Number formatting is left unchanged regardless of language, so amount entry is unaffected. (The only text still in English is the dynamic *detail* line of signing-review warnings, composed with live values inside the library — a separate follow-up.)
- **One Vault page.** *Vault* (formerly *Vault Overview*, under Home) is now the single place for everything vault-related. It shows every identity with its full address, QU balance and assets, and the total — and also holds the management that used to live under *Settings → Vault*: add / rename / remove / reveal a seed, the address book, change password, change vault-file location and delete. The *Vault* tab was removed from Settings (old links redirect to the page). Balances refresh every 30 seconds; no seed needs to be active.
- **Switch, open or create a vault anywhere.** A *Switch vault* dialog lets you open a recently-used vault, browse for another vault file, or create a new one (with a built-in **Generate seed** button). It is reachable from the Vault page, from Home, and from the header — and the header now shows **which vault file is open**. Switching locks the current vault first and lands on the new one's password prompt.
- **Import from the web or mobile wallet.** Reads a vault file exported by the Qubic **web wallet** or the official **mobile app** (same format) through a stepped dialog: pick the file, enter its password, then choose which accounts to add and adjust their names. Watch-only accounts and ones already in your vault are skipped; the original file is only read, never modified.
- **Create or open a vault from Home.** The *Get Started* screen can open or create a vault directly, and a freshly generated wallet can be saved as a vault in one step (**Save as a vault**).
- **Home wallet status.** The Home screen shows network & connection health (active profile, connected/offline, epoch/tick), a vault summary (open file, identity count, total balance across the vault), and your pending transactions.
- **Transaction progress dialog.** After you send a transaction, a central dialog shows its live status — broadcasting → confirmed / failed — with the target tick and a ticks-remaining countdown. You can hide it (it keeps tracking) or jump straight to history.
- **Computors Governance & CCF.** Two new pages: **Governance** (General Quorum Proposals / GQMPROP) and **CCF** (Community Contribution Fund). Browsing proposals and viewing live results is available to everyone; creating a proposal and voting is enabled only when the active seed is a computor (with a note for everyone else). Each proposal in the browse list has a one-click **View current results**.
- **Default tick offset is now 12** (was 7) for auto-tick targeting.
- **Show only the pages you use.** A *Pages & sections* list (on the first-start Features screen and in *Settings → Features*) lets you hide pages you don't need — Send to Many, Assets, QX, QSwap, QEarn, MSVault, SC Auctions, Voting, Governance, CCF, Watchlist and Sign/Verify. Grouped by section with per-section and enable-all / disable-all switches; everything is shown by default. Hiding a page only removes it from the menu. In addition, account-specific pages (Assets, Watchlist, Tx History, Log Events, Sync Manager and the QX/QSwap/QEarn/MSVault actions) are now hidden from the menu until a seed is active.

## Fixes
- **Transactions were sometimes marked "Failed" even though they succeeded.** The tracker read Bob's receipt as yes/no, but Bob also reports **"pending"** while still log-verifying the tick. The wallet usually checks right after the target tick — before verification finishes — so a success was read as failed, and because only pending transactions are re-checked, the wrong status stuck. It now treats a pending (or not-yet-available) receipt as still pending and keeps checking until Bob gives a definite verdict.
- **Language change now applies.** Changing the language relaunches the desktop app so the new culture is applied everywhere, instead of appearing to do nothing until the next start.
- **Dark-mode contrast.** Proposal detail panels no longer render as white-on-white; Governance results bars use dark text on the cyan accent; checkboxes and radios are clearly visible and are now selectable by clicking their label text.
- **QSwap now works against the current contract.** Every QSwap action (issue, create pool, transfer, add/remove liquidity, all four swaps) now attaches the QU the QSwap contract requires — the per-operation network fee (100,000 QU) and the issuance/pool/transfer fees — which were previously omitted, so the operations were rejected or under-delivered. The swap panel also shows the pool fee as a percentage and the network fee as a separate line.

## Internals
- Vault management is a single page/component set; activating a vault identity goes through one shared service (`VaultActivationService`); the Switch-vault dialog and the transaction-progress dialog are shared components.
- Requires `Qubic.Services 1.6.3` (pulls `Qubic.Bob 1.6.1`), `Qubic.Core 1.301.9` and `Qubic.WalletConnect 1.0.1`.

---

# v0.7.1

## Security
- **One shared seed generator.** New seeds (create wallet, add seed to vault) now come from `QubicSeed.Generate()` in `Qubic.Core`, the same generator the mobile wallet and the Toolkit use. It draws from the operating system's secure random number generator and picks each of the 26 letters with equal probability. The previous code also used secure randomness, but mapped bytes with `% 26`, which made the letters a–v very slightly more likely than w–z (about 0.05 bits less entropy over a whole seed). Seeds created by earlier versions remain safe; there is nothing to do.

## Features
- **Paste QR codes.** Address fields, the payment-request field on Send and WalletConnect pairing accept a QR code image: paste a screenshot (Ctrl+V), drop an image file, or use the QR button next to the field (it reads a copied image, or opens an image file). A WalletConnect QR pairs right away; a payment QR fills the Send form. Decoding runs locally (jsQR); nothing is uploaded.

## Fixes
- **Two wallet windows no longer conflict.** A second wallet started on the same data folder ran its own WalletConnect client on the same sessions: both windows answered every dApp request, and on Windows the shared `walletconnect.json` caused errors. WalletConnect and the local signing endpoint now run in one window only. The other window shows "running in another window" and takes over automatically when the first one closes. A second window could also delete the first window's `local-endpoint.json`; only the window that owns the endpoint touches it now.
- The QR code on Receive was cut off at the right and bottom edges (the SVG had no viewBox and was shrunk by CSS), so phones could not scan it. It now scales correctly.

## Notes
- Requires `Qubic.Core 1.301.9` and `Qubic.WalletConnect 1.0.1`.

---

# v0.7.0

![Signing review on an AIO devnet](docs/screenshots/0.7.0/05-signing-review.png)

New to local development? Read the [AIO tutorial](docs/guide/aio-tutorial.md). Every new feature is
described in the [user guide](docs/guide/README.md).

## Features
- **Networks.** The single "backend" selector is replaced by network profiles: Mainnet, "AIO (this machine)" and "AIO (remote host)" are built in, and you can add your own. Each network has one or more methods (Bob, Direct, RPC) in priority order; switch networks from the header bar. Every network keeps its own history database, asset list, imported contracts and tick settings.
- **AIO Qubic Dev Kit support.** The AIO preset talks to the kit's Bob (port 40420), with core-lite's own HTTP API (41841) for what Bob cannot list (assets, IPOs). Direct (31841) is available but off by default.
- **No silent fallback.** Every operation is served only by a method of the active network. If none can serve it, the page says so ("not available on this network") instead of quietly asking rpc.qubic.org. A connection guard blocks any host that is not part of the active network and shows what it blocked. *Settings → Networks* lists where each operation goes, and lets you pick the method per operation (or leave it on "Auto", the priority order).
- **Network check.** The wallet identifies the chain it is connected to: a core-lite devnet (its computors are the public dev seeds), or a chain signed by the mainnet arbitrator. A network that contradicts its settings gets a red warning. (Bob's chain id cannot be used for this — it reports "mainnet" on AIO too.)
- **Chain reset detection.** When an AIO chain is wiped and restarted, the wallet notices that the ticks went backwards and clears that network's cached history.
- **Target tick by time.** Besides the fixed tick offset, a network can use "execute in ~N seconds", based on the measured tick rate. A target beyond what the network accepts (32 ticks on test networks) shows a warning.
- **Signing review.** Every signature — in the wallet, from dev tools, WalletConnect or the local endpoint — now goes through one review sheet. It shows the network, the decoded contract call, the target tick with ETA, and warnings. Send no longer has its own separate confirm step.
- **Replay warnings.** Qubic transactions carry no network id. The wallet records which network class each vault seed has signed on, and warns before the same seed signs on Mainnet and a test network. Public core-lite dev keys used on Mainnet, or funds sent to them, get a red warning.
- **Optional features, opt-in.** A Features screen on first start (and after updates that add options) lets you choose what to enable: remote labels, developer tools, Sign-In with Qubic, WalletConnect and the local signing endpoint. Features that are off do not run at all.
- **Developer tools** (devnets only): public dev accounts with balances, a faucet, QX asset issuance from a dev account, and the AIO commands for genesis funding.
- **Contract Console:** call any contract function or procedure with a typed form. Import your own contract's C++ header to get forms and decoded signing previews for it.
- **Sign-In with Qubic:** structured login messages are recognised, shown field by field and checked (domain, network, expiry, nonce).
- **Payment requests:** Receive can create a `qubic:` payment link / QR code with an amount and message. Send accepts pasted payment links and warns if the link is for a different network.
- **WalletConnect** (opt-in): pair with dApps using the official Qubic method set (`qubic_requestAccounts`, `qubic_sendQubic`, `qubic_signTransaction`, `qubic_sendTransaction`, `qubic_sign`, `qubic_sendAsset`). The project id is built into the app.
- **Local signing endpoint** (opt-in, desktop): JSON-RPC on 127.0.0.1 with a bearer token, for scripts and contract tests. Optional auto-approval applies only to public dev keys on a proven core-lite devnet.

### Screenshots

| | |
|---|---|
| ![Features](docs/screenshots/0.7.0/01-features.png) Opt-in features on first start | ![Networks](docs/screenshots/0.7.0/03-networks.png) Networks and method per operation |
| ![Developer tools](docs/screenshots/0.7.0/04-dev-tools.png) Developer tools | ![Faucet](docs/screenshots/0.7.0/11-faucet-review.png) Faucet transfer in the review |
| ![Contract Console](docs/screenshots/0.7.0/13-contract-import.png) Contract Console with an imported header | ![Sign-In with Qubic](docs/screenshots/0.7.0/07-sign-in-with-qubic.png) Sign-In with Qubic |
| ![Payment request](docs/screenshots/0.7.0/08-receive-payment-request.png) Payment request | ![Send from link](docs/screenshots/0.7.0/09-send-from-link.png) Send from a payment link |
| ![WalletConnect](docs/screenshots/0.7.0/10-walletconnect.png) WalletConnect | ![Local endpoint](docs/screenshots/0.7.0/14-local-endpoint.png) Local signing endpoint |

## Fixes
- Balances refreshed only when the tick number was a multiple of 30, so refreshes were skipped whenever polling missed that tick. Balances now refresh every 30 seconds.
- Fresh builds could fail to open the encrypted history database ("e_sqlite3 doesn't support encryption"): a newer plain-SQLite package displaced SQLCipher. Qubic.Services now references `Microsoft.Data.Sqlite.Core` only, so SQLCipher is the sole provider.
- Transaction tracking marked transactions "Unknown" purely by tick count. It now also waits at least 30 seconds, so fast devnets don't trigger premature resends.

## Notes
- Existing settings are migrated into the "Mainnet" network on first start; your endpoints, preferred backend and tick offset are kept. Mainnet keeps its existing history database files.
- Requires `Qubic.Services 1.6.0` and `Qubic.WalletConnect 1.0.0`.

---

# v0.6.4

## Features
- **Switch vault files from the header bar.** The lock screen now lists recently used vault files next to the password box — pick one and the wallet re-points at it, still locked, ready for that vault's password. A folder button opens any other vault file. Previously this meant going to Settings, disconnecting the vault, and opening the other file by path.
- With no vault connected, an "Open vault..." dropdown offers the vault files used before, so you can get back into one without going through Settings.
- Vault files that share a file name are disambiguated by their containing folder in the list.
- Switching always clears the session first (vault locked, seed cleared), so nothing from the previous vault stays active behind the new lock screen.

## Fixes
- **Locking could leave the vault unlocked.** Lock (manual and auto-lock) cleared the seed session *before* locking the vault: it stopped the sync service and closed the encrypted database first, which can block for seconds or throw, and when it threw the vault was never locked. The result was a wallet that looked locked but wasn't — the vault's labels and identities stayed listed on the home screen and could be activated again without a password. The vault is now locked first, the session torn down afterwards, and each teardown step is isolated so one failure cannot skip the rest. Applies equally to Disconnect Vault and Delete Vault in Settings.
- The locked state is now rendered before the session teardown runs, so Lock reacts immediately instead of appearing to do nothing while the sync service shuts down.
- Picking the vault that is already open (from the header dropdown) now takes you to its password prompt and ends the current session, instead of doing nothing.
- A vault created from Settings left the wallet with the vault unlocked, no identity active and no way to lock it short of restarting. The header now shows a Lock button in that state.

## Notes
- The list of recently used vault files is stored in the wallet's settings file (`vault_recent_paths`) as plain file paths. It holds up to 8 entries, drops paths whose file no longer exists, and is removed for a vault you delete. No vault or on-disk vault format changes.

---

# v0.6.3

## Security — please update immediately
- **FourQ low-order public-key forgery (CVE-class, exploited in the wild).** The verify path admitted public keys lying in FourQ's 392-element cofactor subgroup — most importantly the identity point `{1,0,0,0}`, which is also the QX contract address. For these keys an attacker can produce a deterministic signature that verifies for any message without knowing a private key. This was used on the live network to move QU from the identity point to attacker-controlled wallets. Patched in `Qubic.Crypto 1.5.2` (mirrors qubic/core PR #921 "hotfix fourq library") and pulled in transitively via `Qubic.Services 1.5.2`. Verify now rejects (a) the identity-encoded public key (fast-path) and (b) any decoded public key whose order divides the cofactor, via the `[392]·A == O` check. Eight real network-forgery transactions are pinned as regression tests.
- No vault, on-disk, or wire-format changes. Pure verify-side hardening; legacy/legitimate signatures keep verifying unchanged.

---

# v0.6.2

## Security
- **FourQ signature canonicalisation (CVE-class fix).** The verify path used to admit any scalar `S < 2^246`, but the curve order `N` is also less than `2^246`. Attackers could replay a valid signature `S` as its twin `S' = S + N` — same `(R, pubkey, message)`, so verify still succeeded, but the on-chain tx hash differed, bypassing dedup and enabling **double-execution of the same intent**. Patched in `Qubic.Crypto 1.5.1` (mirrors qubic/core commit `05f7348`) and pulled in transitively via `Qubic.Services 1.5.1`. No vault or on-disk format changes — pure verify-side hardening.

---

# v0.6.1

## Security
- **Vault key derivation upgraded to Argon2id** (`m=64 MiB, t=3, p=1`). Existing vaults written with PBKDF2-HMAC-SHA256 (600 000 iterations) continue to open and silently re-encrypt to Argon2id on the next save (add seed, rename, change password, etc.).
- **New vault file format (v2)** carries an explicit `Version`, `Kdf`, and `KdfParams` in the envelope so future KDF/parameter changes can be rolled out without breaking existing files. Legacy v1 envelopes (no `Version` field) remain readable.
- **Password validator replaced with [zxcvbn](https://github.com/dropbox/zxcvbn) strength estimation.** The old "12 chars + 1 upper + 1 lower + 1 digit + 1 special" recipe pushed users toward predictable patterns (`Password1234!`). The new check requires length ≥ 12 **and** zxcvbn score ≥ 3.
- Fixed README and earlier release notes that incorrectly claimed Argon2id was already in use — those versions were PBKDF2.

## UI
- **Live password-strength meter** on all vault password fields (create vault, change password). Color-coded progress bar, strength label (Very weak → Strong), zxcvbn warning, and concrete improvement suggestions appear as you type. An estimated crack time ("offline slow hashing, 10⁴ guesses/sec") is shown for fair-and-above passwords so the trade-off is visible.

> ⚠️ Vaults saved by v0.6.1 cannot be opened by v0.5.x or earlier (the older builds don't know the Argon2id KDF). Keep a backup of `vault.dat` until you've confirmed the upgrade is working for you.

---

# v0.5.0

## Upgrade
- Upgraded to **.NET 10** runtime and SDK
- Synced Qubic.Net library to latest upstream (v1.279.0.3 core, contract codegen updates)

## Fixes
- Fixed **blazor.web.js 404** in server fallback mode (added `RequiresAspNetWebAssets` and build-time copy target)
- Fixed **CSS not loading** in server mode (removed `MapStaticAssets` interference)
- Fixed deprecated `Rfc2898DeriveBytes` constructor (SYSLIB0060) — now uses static `Pbkdf2()` method

## Improvements
- **Central BalanceService** — header and home page always show the same balance, auto-refreshes every 30 ticks and on identity switch

## Downloads

| Platform | File |
|----------|------|
| Windows x64 | `Qubic.Net.Wallet-0.5.0-win-x64.zip` |
| macOS Intel | `Qubic.Net.Wallet-0.5.0-osx-x64.zip` |
| macOS Apple Silicon | `Qubic.Net.Wallet-0.5.0-osx-arm64.zip` |
| Linux x64 | `Qubic.Net.Wallet-0.5.0-linux-x64.zip` |

Verify downloads with the `.sha256` files included alongside each zip.

---

# v0.4.0

## New Features

### Watchlist
- Dedicated watchlist page for monitoring addresses you don't own
- Add any 60-character identity with a custom label
- View QU balance and owned assets for each watched address
- Compact and extended view modes
- Accessible from the sidebar navigation

### Light Theme
- Full light theme support across the entire application
- Navigation sidebar, navbar, and all cards adapt to the selected theme
- Dual logo: dark logo for dark theme, monochrome logo for light theme
- Theme selection is now persisted and applied on app startup (no longer resets to dark)

## Improvements

- **Vault UI restructured** — Consolidated vault settings tab from 7 separate cards to 3: Seeds (with inline add form), Address Book (with inline add form), and Vault Settings (collapsible change password + delete)
- Improved error boundary handling in layout

## Downloads

| Platform | File |
|----------|------|
| Windows x64 | `Qubic.Net.Wallet-0.4.0-win-x64.zip` |
| macOS Intel | `Qubic.Net.Wallet-0.4.0-osx-x64.zip` |
| macOS Apple Silicon | `Qubic.Net.Wallet-0.4.0-osx-arm64.zip` |
| Linux x64 | `Qubic.Net.Wallet-0.4.0-linux-x64.zip` |

Verify downloads with the `.sha256` files included alongside each zip.

---

# v0.3.1

## New Features

### Tick Drift Detection
- Monitors all three backends (RPC, Bob, Direct Network) every 60 seconds
- Displays a warning badge in the navbar when tick drift exceeds the configured threshold
- Detailed per-backend tick comparison table on the Sync Manager page showing tick, status, and last check time
- Configurable drift threshold in Settings > Connection (default: 15 ticks)

### Optimized Log Sync with Indexed Fetch
- Three-step indexed log catch-up replaces full epoch scan: `findLogIds` > `getTickLogRanges` > `getLogsByIdRange`
- Catches up logs from current epoch minus 2 through the previous epoch before subscribing for live updates
- Snapshot-based watermark ensures subscription starts near real-time after indexed fetch
- Progress bar with percentage shown on the Log Events page during catch-up

### Tx Hash Display Component
- Reusable component with clickable explorer link and copy button
- Applied consistently across all pages: Send, Transaction History, Log Events, Assets, QX Trading, Qswap, Qearn, SC Auctions, MSVault, Voting, Send to Many

## Improvements

- Addresses in the Log Events table are now copyable
- Log sync progress bar with catch-up percentage and epoch indicator
- Bob log subscription catch-up progress from server is now visualized

## Bug Fixes

- Fixed initial sync being skipped for user-entered seeds; skip-sync policy now only applies to freshly generated seeds
- Fixed `qubic_getLogsByIdRange` parameter handling (3rd param is `endLogId`, not batch size)
- Fixed epoch info `endTick` returning 0 for past epochs by adding fallback chain

## Downloads

| Platform | File |
|----------|------|
| Windows x64 | `Qubic.Net.Wallet-0.3.1-win-x64.zip` |
| macOS Intel | `Qubic.Net.Wallet-0.3.1-osx-x64.zip` |
| macOS Apple Silicon | `Qubic.Net.Wallet-0.3.1-osx-arm64.zip` |
| Linux x64 | `Qubic.Net.Wallet-0.3.1-linux-x64.zip` |

Verify downloads with the `.sha256` files included alongside each zip.

---

# v0.3.0

## New Features

### Encrypted Vault
- Password-protected vault file stores multiple seeds and an address book
- AES-256-GCM encryption with PBKDF2-HMAC-SHA256 (600 000 iterations) key derivation; later versions migrated this to Argon2id
- Create, unlock, lock, and delete vault from the top bar
- Switch between stored seeds without re-entering them

### Address Book
- Save contacts with custom labels to the vault
- Manage contacts in Settings (add, rename, delete)
- All address input fields across the app now feature autocomplete with saved identities and contacts
- Save unknown addresses directly from any address input dropdown
- After successful transactions, prompts to save the destination address

### Send to Many Templates
- Save the current recipient list as a named template
- Load, overwrite, and delete templates
- Templates support recipients with zero amounts (address-only lists)
- Stored in the encrypted vault alongside seeds and contacts

### QR Code on Receive Page
- QR code displayed for your identity address
- Copy QR as PNG image to clipboard

### Community Voting
- View active proposals and their options
- Cast votes with your identity

### SC Auctions
- View available smart contract auction slots
- Place bids on smart contract slots

### Settings Page
- Consolidated settings: backend selection, peer management, label sources
- Theme toggle (light/dark)
- Address book management
- Database import/export

## Improvements

- Unified `AddressInput` component with autocomplete across all pages (Send, Send to Many, Assets, QX Trading, Qswap, MSVault, Voting)
- Consistent address display format (`AAAA...ZZZZ`) throughout the app
- Send to Many: import recipients from text (paste tab/comma-separated lists)

## Downloads

| Platform | File |
|----------|------|
| Windows x64 | `Qubic.Net.Wallet-0.3.0-win-x64.zip` |
| macOS Intel | `Qubic.Net.Wallet-0.3.0-osx-x64.zip` |
| macOS Apple Silicon | `Qubic.Net.Wallet-0.3.0-osx-arm64.zip` |
| Linux x64 | `Qubic.Net.Wallet-0.3.0-linux-x64.zip` |

Verify downloads with the `.sha256` files included alongside each zip.
