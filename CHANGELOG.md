# Changelog

All notable changes to **NetSpeedLite** are documented in this file.

---

## [Unreleased]

### 🐛 Fixes
- **`build.bat`** compiles again: it was missing `src\FlyoutForm.cs` and failed with `CS0246` since v1.1.0.
- **Taskbar text width**: speeds now roll over to the next unit before reaching 1000 (`0.98 MB/s` instead of `1023.9 KB/s`), so the numbers never run into the arrows. Bits mode is measured too.
- **Double-counted speed with VPN or Hyper-V (Windows)**: only adapters with a default gateway are counted, so internal Hyper-V, WSL and Docker adapters, and VPNs that don't take over the default gateway (such as WireGuard), no longer double the shown speed.
- **0.0 KB/s blip every 30 seconds (Windows)**: the routine adapter refresh no longer resets the reading, so the taskbar, sparkline and session totals stay continuous. A rare false speed spike when adapters changed is also fixed.
- **macOS speed drops on fast links**: 32-bit interface counters are now tracked per interface, so passing 4 GiB no longer drops a second of traffic.
- **False 4 GiB spike on iOS**: when cellular or Wi-Fi reconnects and its counter restarts, the app no longer adds almost 4 GiB to the speed, peak and session total.
- **Double-counted speed with VPN (macOS, iOS)**: VPN tunnel interfaces are no longer added on top of Wi-Fi, Ethernet or cellular.
- **Double-counted speed with Docker or VPN (Linux)**: by default only physical interfaces are counted (virtual ones such as `docker0`, `veth*`, `wg0` and `ifb*` are skipped); `-i` still picks any interface.
- **Leftover processes (Linux)**: `--waybar` and `--polybar` now exit when the bar closes the pipe, instead of piling up one background process per bar reload.
- **Speed text width (Linux)**: like Windows, each unit now rolls over before 1000 (`0.98 MB/s` instead of `1003.00 KB/s`), so terminal columns and bar text stay steady.
- **Mistyped interface (Linux)**: `-i` now warns when the interface doesn't exist, and rejects names too long to ever match, instead of silently showing 0 B/s.
- **Start with Windows (Windows)**: after you download a new version under another name or folder, Windows now starts the copy you run instead of the old one.
- **Huge speed spike on Android**: a briefly unavailable traffic reading (for example right after boot) no longer shows the phone's whole traffic history as one sample or sets a nonsense peak.
- **Android monitor after an update**: with start on boot turned on, the speed monitor now starts again right after the app is updated, instead of staying off until the next reboot.
- **Steady menu bar width (macOS)**: the speed reading keeps one width, so icons to its left no longer shift every second, and macOS and iOS readings roll over to the next unit before `1024.0 KB/s` or `1000.0 Kbps`.
- **Cut-off status bar speed (Android)**: the number in the status bar icon is now always four characters or fewer, so readings like 99.96 KB/s show as `100` instead of being cut to `100.`.
- **Version labels**: the Linux binary, macOS and iOS apps reported `1.1.0` and Android `1.0.0` in the v1.2.0 release; all platforms now report the same version.

### 🔧 Build & CI
- `build_all.ps1` reads the version from `AssemblyInfo.cs` for the zip and `SHA256SUMS.txt`.
- New `tests/FormatSpeedTests.cs`, `tests/linux/format_rate_test.c` and `scripts/check-versions.sh`, all run in CI.
- CI checks the ARM build and `build.bat`, uses a read-only token, and cancels superseded PR runs.
- NuGet publishing runs only for release tags.
- Android APKs can be signed with a stable key from repository secrets, so new versions install over old ones.
- Dependabot keeps GitHub Actions up to date.
- Pushing a `v*` tag builds every platform and creates a **draft** GitHub release with all files, one `SHA256SUMS.txt` and notes taken from this changelog.

### 📝 Docs
- README: Linux, macOS, Android and iOS download links, macOS first-launch help, and checksum verification.
- New `RELEASING.md` checklist: version bump, draft release and winget update.
- README: table of contents, every platform in the intro and badge, the cross-platform section moved up, the device list folded away, more FAQ answers (macOS menu bar, Waybar/Polybar, Android, safety, uninstalling) and a note that the winget listing is still awaiting approval.
- Bug report form asks for the edition, version and VPN setup, and the New issue page links to the security policy and the FAQ.
- New `docs/` website for GitHub Pages with search-friendly titles, structured data and a sitemap, a 1280×640 social preview image (`resources/social-preview.png`), and a `CODE_OF_CONDUCT.md`.

---

## [v1.2.0] — 2026-11-28

### 🌐 Cross-Platform Edition
- **Android (`platforms/android`)**: Native Java APK (`NetSpeedLite-Android.apk`) with live status-bar/notification speed monitor, foreground service, and `TrafficStats` sampling.
- **macOS (`platforms/macos`)**: Universal (`arm64` + `x86_64`) native Swift/AppKit menu bar app (`NetSpeedLite-macOS.zip`) with popover telemetry card, live sparkline, and adaptive themes.
- **Linux (`platforms/linux`)**: Zero-dependency C99 binary (`netspeedlite-linux-x86_64`) reading `/proc/net/dev` with `--waybar`, `--polybar`, `--tui`, `--once`, and `--json` output modes.
- **iOS / iPadOS (`platforms/ios`)**: Native SwiftUI + WidgetKit app (`NetSpeedLite-iOS-unsigned.ipa` / XcodeGen project) with live throughput dashboard and widgets.
- **Multi-Platform CI**: Added parallel GitHub Actions jobs (`build-linux`, `build-macos`, `build-ios`, `build-android`) in `.github/workflows/ci.yml` and updated `.gitignore` for platform build artifacts.

---

## [v1.1.0] — 2026-11-28

### ✨ Highlights
- **Per-Pixel Alpha Transparent UI (`UpdateLayeredWindow`)**: Replaced color-key transparency with a cached 32-bit `Format32bppPArgb` backbuffer for crisp anti-aliasing, zero color-key fringes, and zero per-tick bitmap allocations.
- **Borderless Transparent Glass Pill & Minimal Mode**: Subtle translucent taskbar pill that adapts automatically to Windows 11/10 Light & Dark taskbars (`SystemUsesLightTheme`), plus a pure floating-text **Minimal** toggle.
- **Opaque Hover Telemetry Flyout**: Hovering over the taskbar widget for 180 ms reveals an opaque, high-contrast telemetry card showing the active network adapter, live & peak speeds, session data transferred, and a smooth Catmull-Rom dual-channel sparkline. Lazy-initialized with zero idle resource cost.
- **10 Adaptive Color Themes**: **Ocean**, **Cyber Neon**, **Amber Dusk**, **Monochrome**, **Aurora**, **Crimson**, **Lavender**, **Matrix**, **Nordic**, and **Sunset** — persisted in `HKCU\Software\NetSpeedLite`.
- **Live Mini Sparkline**: Zero-allocation 16-sample ring buffer plotting real-time download/upload activity right on the taskbar (auto-hides when idle, toggleable).
- **Bits / Bytes Unit Toggle & Session Reset**: Switch between `KB/s`/`MB/s`/`GB/s` and `Kbps`/`Mbps`/`Gbps`, and reset session peaks/totals via middle-click or the right-click menu.
- **Modernized Context Menu**: Rounded hover highlights and custom vector checkmarks in `DarkMenuRenderer`.

---

## [v1.0.2] — 2026-11-15
- Dynamic High-DPI scaling across multi-monitor and 125%–200% display setups.
- Zero-spike network adapter refresh and interactive desktop STA thread attachment.

## [v1.0.1] — 2026-11-09
- IPv6 interface support, multi-architecture builds (`x64`, `x86`, `AnyCpu`), CI workflow, and improved UI spacing.

## [v1.0.0] — 2026-11-08
- Initial portable release: ~18 KB executable, `Stopwatch` microsecond delta sampling, and Windows 11/10 taskbar docking.
