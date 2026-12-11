# Releasing NetSpeedLite

A short checklist so every platform ships the same version and the
checksums, NuGet package and winget manifests stay valid.

## 1. Bump the version
1. Set the new version in `src/Properties/AssemblyInfo.cs` (`AssemblyVersion` and `AssemblyFileVersion`).
2. Set the same version in:
   - `platforms/linux/netspeedlite.c` (`NSL_VERSION`)
   - `platforms/macos/Resources/Info.plist`, `platforms/ios/NetSpeedLiteApp/Info.plist` and
     `platforms/ios/NetSpeedLiteWidget/Info.plist` (`CFBundleShortVersionString`)
   - `platforms/ios/project.yml` (`MARKETING_VERSION`)
   - `platforms/android/AndroidManifest.xml` (`versionName`, and `versionCode` = major×10000 + minor×100 + patch)
   - `nuget/NetSpeedLite.nuspec`, the README download link and `winget/*.yaml` (`PackageVersion`, installer URLs)
   - `docs/index.html` (`softwareVersion` in the structured data)
3. Run `bash scripts/check-versions.sh`. It lists anything you missed.
4. Move the `[Unreleased]` section of `CHANGELOG.md` under the new version heading.

## 2. Tag and check the draft
1. Merge to `main`, then push a tag: `git tag v1.2.1 && git push origin v1.2.1`.
2. CI builds every platform and creates a **draft** release with all files,
   one `SHA256SUMS.txt` and the notes from `CHANGELOG.md`.
3. Download a file or two, check them against `SHA256SUMS.txt`, then publish the draft.

## 3. Update winget (after the release is published)
1. Put the published files' SHA-256 values (from `SHA256SUMS.txt`) into
   `winget/git-ysf.NetSpeedLite.installer.yaml`.
2. Submit the manifests to `microsoft/winget-pkgs`.

**Never replace a file in a release after it is published or submitted to
winget.** winget checks the hash of the exact file at the URL, so a
re-uploaded file fails with `Validation-Hash-Verification-Failed`. If a
build was wrong, publish a new patch version instead.
