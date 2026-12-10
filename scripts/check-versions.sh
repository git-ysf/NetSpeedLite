#!/usr/bin/env bash
# Fails if any platform, package manifest or download link disagrees with the
# version in src/Properties/AssemblyInfo.cs (the single source of truth).
# Usage: scripts/check-versions.sh
set -euo pipefail
cd "$(dirname "$0")/.."

version=$(sed -nE 's/.*AssemblyVersion\("([0-9]+\.[0-9]+\.[0-9]+).*/\1/p' src/Properties/AssemblyInfo.cs)
if [ -z "$version" ]; then
  echo "Could not read AssemblyVersion from src/Properties/AssemblyInfo.cs" >&2
  exit 1
fi
echo "Expected version: $version"

status=0
check() {
  local file="$1" pattern="$2"
  if grep -qE -- "$pattern" "$file"; then
    echo "  ok       $file"
  else
    echo "  MISMATCH $file (expected to match: $pattern)" >&2
    status=1
  fi
}

v=${version//./\\.}
check src/Properties/AssemblyInfo.cs           "AssemblyFileVersion\(\"$v\.0\"\)"
check platforms/linux/netspeedlite.c           "#define NSL_VERSION +\"$v\""
check platforms/macos/Resources/Info.plist     "<string>$v</string>"
check platforms/ios/project.yml                "MARKETING_VERSION: \"$v\""
check platforms/ios/NetSpeedLiteApp/Info.plist "<string>$v</string>"
check platforms/ios/NetSpeedLiteWidget/Info.plist "<string>$v</string>"
check platforms/android/AndroidManifest.xml    "android:versionName=\"$v\""
check nuget/NetSpeedLite.nuspec                "<version>$v</version>"
for f in winget/*.yaml; do
  check "$f" "PackageVersion: $v$"
done
check README.md                                "NetSpeedLite-v$v\.zip"
check README.md                                "NetSpeedLite_x64_\(v$v\)"

# Every release download URL in the winget manifests must point at this version.
stale=$(grep -hoE "releases/download/v[0-9]+\.[0-9]+\.[0-9]+/" winget/*.yaml | grep -v "/v$v/" || true)
if [ -n "$stale" ]; then
  echo "  MISMATCH winget installer URLs point at another version:" >&2
  echo "$stale" | sort -u | sed 's/^/           /' >&2
  status=1
else
  echo "  ok       winget installer URLs"
fi

if [ "$status" -ne 0 ]; then
  echo "Version mismatch. Update the files above to $version." >&2
fi
exit "$status"
