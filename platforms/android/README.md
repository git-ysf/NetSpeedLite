# NetSpeedLite for Android

Live internet speed in your Android status bar. A tiny native Java app with
no external libraries: the current upload plus download speed is drawn as the
status bar icon, and the notification shows download, upload and data used.

## Features
- **Status bar speed icon** that updates every second, from a foreground service.
- **Notification** with live download and upload speed.
- **App screen** with large live readouts, a 60-second throughput chart, and session totals.
- **Bytes or bits** (`MB/s` or `Mbps`), light, dark or system theme, and accent colors.
- **Start on boot**, and restarts itself after an app update when that option is on.
- No internet permission, no ads, no tracking: it only reads Android's traffic counters (`TrafficStats`).

Requires Android 8.0 (API 26) or newer.

## Install
1. Download [NetSpeedLite-Android.apk](https://github.com/git-ysf/NetSpeedLite/releases/latest/download/NetSpeedLite-Android.apk) from the latest release.
2. Open it and allow installs from your browser or file manager when Android asks.
3. Open NetSpeedLite once and allow notifications, so the speed can show in the status bar.

## Build
The APK is built without Gradle, straight from the Android SDK tools
(`aapt2`, `javac`, `d8`, `zipalign`, `apksigner`, platform 34):

- **Windows:** `powershell -ExecutionPolicy Bypass -File platforms\android\build.ps1`
- **CI:** see the `build-android` job in [`.github/workflows/ci.yml`](../../.github/workflows/ci.yml).
