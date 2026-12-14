# Android installation build — 2026-12-14

We built **Avatar Path of The Elements** with our supplied app icon for installation testing on Redmi Pad SE 11-inch.

- File: `Avatar-Path-of-the-Elements-Redmi-Pad-SE.apk`
- File size: 102086107 bytes (97.4 MiB).
- Engine used for the build: Unity 6000.6.4f1.
- Android minimum: API 26 / Android 8.0.
- Target API: 36.
- ABI/backend: `armeabi-v7a` / Mono.
- Entry point: standard Android Activity.
- Label: `Avatar Path of The Elements`.
- Package identifier: `com.UnityTechnologies.com.unity.template.urpblank` (the existing project identifier; it should be reviewed before a store release).
- Signing: Unity Android debug key; APK Signature Scheme v2 verified.
- SHA-256: `25e7b9e6adc3f00d356009022a6328970d3b731c6d3698161ffcc1daca89bfde`.

[Download the APK and checksum](https://github.com/xhansh05/avatar-path-of-the-elements/releases/tag/android-test-2026-12-14).

## Validation

Unity reported a successful build with zero errors. Android SDK `apksigner verify --verbose` reported `Verifies` and a valid v2 signature. `aapt dump badging` confirmed the label, API minimum and ARMv7 ABI. No Android device was attached during verification, so installation, frame rate, ads and gameplay on the tablet remain unverified.

## Reproduction notes

The project was copied to an ASCII-only path because Android tools rejected the original path containing non-ASCII characters. IL2CPP/ARM64 compilation failed due to memory limits; a later Mono build also failed when Gradle compiled GameActivity. The successful build uses Mono/ARMv7 and Android Activity, Gradle with one worker and a 1024 MB JVM heap, and disabled Gradle parallelism. Both MainMenuScene and GameScene were included, in that order. The main project's ARM64/backend settings were retained; this is a separate test-build configuration.

This APK is for local device testing, not a release-signed Google Play submission. A 64-bit build and release-signed AAB still need to be prepared and tested.

## Install

Transfer the APK to the tablet, open it in the Files app, allow installation from that app if Android requests it, and install. Launch the game and test all levels, audio, languages, saves and advertising. Record any error message with the tablet model and Android version.
