# Avatar: Path of the Elements

We are developing a 3D Android adventure game for **Game Development Fundamentals (CSS4008), OR1 Final Game** at Narxoz University. Our game is inspired by the world of *Avatar: The Last Airbender*.

We guide the player through three levels, collect scrolls, avoid hazards and fight enemies. We combine exploration, touch controls, progression, sound, localization and test advertising in one Unity project.

> **Current status:** our systems are integrated into `main`. A debug-signed Android test APK has been built successfully for Redmi Pad SE (Mono/ARMv7, Android 8.0+), and its APK v2 signature, label and ABI have been verified. We have not yet verified installation/gameplay on a real device, a release-signed AAB, stable 30+ FPS, or testing on three phones.

## Our team and contributions

We develop in branches and integrate our changes through GitHub pull requests. The table summarizes our contribution areas; commit history and individual demonstrations provide the detailed evidence.

| Team member | GitHub | Main contribution areas |
| --- | --- | --- |
| Nursulu Mussa | [nursulumussa](https://github.com/nursulumussa) | Sound, music, main menu and pause UI, saved audio settings, Kazakh/Russian/English localization, animated menu effects |
| Aruzhan Mukanova | [MAruzhan](https://github.com/MAruzhan) | Player data, progression, saves and data assets |
| Makpal Ruskulbek | [makpalrus](https://github.com/makpalrus) | Levels and gameplay integration, third-level camera, controls, air attack and Game Over integration |
| Khanshaiym Arapbek | [xhansh05](https://github.com/xhansh05) | Enemy and environment integration, models, materials, skyboxes and shared scene integration |
| Nazerke Demeu | [nazerke-demeu](https://github.com/nazerke-demeu) | Advertising, rewarded extra lives, level-transition ads and final-level victory conditions |

We explain our use of AI, mistakes we discovered and the fixes we made in [DECISIONS.md](DECISIONS.md). We remain responsible for understanding and explaining our code.

## Gameplay

Our core loop is:

**Main menu в†’ select an unlocked level в†’ explore and collect scrolls в†’ reach the exit в†’ progress to the next level в†’ complete the final challenge.**

- We have three level data assets, `Level_01`, `Level_02` and `Level_03`, managed through a shared `GameScene`.
- Each current level data asset requires three scrolls. Exit logic checks the collected count before progressing.
- Our final-level portal also checks the final enemy condition before allowing victory.
- The player has health, damage and defeat handling, with a rewarded-ad continuation option.
- In level three, an air attack replaces the normal jump action.
- Our pause menu provides resume, main menu, restart, music volume, sound-effect volume and mute controls.

## Controls

| Action | Android | Editor / keyboard |
| --- | --- | --- |
| Move forward / backward | Directional touch controls | W / S |
| Move left / right | Directional touch controls | A / D |
| Jump in the earlier levels | On-screen jump button | Space |
| Air attack in level three | On-screen attack button | J; the jump input also triggers the attack while it is available |
| Pause / resume | Pause and resume buttons | Escape |
| Music / effects volume | Sliders in the pause menu | Mouse or keyboard UI navigation |

Movement uses the player's facing direction. The third-level camera and manual turning are handled separately from movement.

## Engine and dependencies

- **Repository Unity version:** `6000.6.0f1`, as recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
- We also performed local Editor checks using Unity `6000.6.4f1`. We recommend matching the repository version for reproducible work and agreeing on version changes as a team.
- **Target:** Android; the inspected settings use Android 8.0 / API 26 minimum, ARM64 and IL2CPP.
- **Rendering:** Universal Render Pipeline 17.6.0.
- **UI:** Unity UI and TextMesh Pro.
- **Localization:** Unity Localization 1.5.14.
- **Navigation:** AI Navigation 2.0.14.
- **Ads:** Google Mobile Ads Unity plugin with External Dependency Manager 2.1.1.
- **Other dependencies:** Input System 1.20.0 and Unity packages listed in [manifest.json](Packages/manifest.json).

## Open and run our project

1. Clone this repository into a short path containing Latin characters only, for example `C:/UnityProjects/AvatarElements`. Android tools rejected a project path containing non-ASCII characters during our build attempt.
2. Install the matching Unity Editor through Unity Hub, including **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK**.
3. In Unity Hub, add the repository root containing `Assets`, `Packages` and `ProjectSettings`.
4. Open the project and allow package resolution, asset import and script compilation to finish.
5. Open `Assets/Scenes/MainMenuScene.unity` and press **Play**.
6. Use the level selector to enter an unlocked level. All three levels share `Assets/Scenes/GameScene.unity`.

To update our local copy, we stop Play Mode, save our own work, fetch/pull the latest `main`, and refresh assets. If Unity keeps an older scene in memory, we reopen it from disk. We resolve local changes before pulling rather than discarding them.

## Build for Android

1. Open **File в†’ Build Profiles** and select Android.
2. Include these enabled scenes in this order:
   - `Assets/Scenes/MainMenuScene.unity`
   - `Assets/Scenes/GameScene.unity`
3. Confirm Android SDK, NDK and JDK paths, application identifier, version and ARM64/IL2CPP settings.
4. For an installable APK, disable **Build App Bundle (Google Play)** and **Export Project**, then choose **Build**.
5. For the final AAB, enable **Build App Bundle (Google Play)** and configure our private release keystore.
6. Keep keystore files and passwords outside Git. A locally debug-signed APK is for installation/testing; it is not evidence that our final release signing is complete.
7. Install the resulting build on real Android phones and complete the checks below.

Our installable test APK is available in [Android test release 2026-12-14](https://github.com/xhansh05/avatar-path-of-the-elements/releases/tag/android-test-2026-12-14). It uses Mono/ARMv7 and the standard Android Activity to avoid native compiler memory failures on our build laptop. It is debug-signed for device testing; the final release-signed AAB remains pending. See [Android build verification](docs/ANDROID_BUILD.md) for the file checksum and limitations.

## How our systems connect

| System | Main files | Responsibility |
| --- | --- | --- |
| Player and controls | `PlayerController`, `VirtualJoystick`, `WASDButton`, `PlayerAttack`, `PlayerHealth` | Movement, mobile input, attack, damage and health |
| Enemies | `PatrollerEnemy`, `ChargerEnemy`, `ShooterEnemy`, `MixamoMeleeChaser`, `EnemyHealth`, `EnemyBullet` | Enemy behaviour, attacks and damage |
| Levels and exits | `LevelData`, `LevelManager`, `LevelStartLoader`, `LevelExitDoor`, `FinalLevelWinUI` | Level selection, spawn points, scroll requirements, transitions and victory |
| Progress and saves | `SaveSystem`, `SaveData` | Selected/unlocked levels and stored progress |
| Shared game UI | `GameManager`, `ExtraLifeAdButton` | Score, pause, restart, defeat and continuation |
| Audio | `AudioManager`, `ElementalMusicPlayer`, `ElementalMenuSound`, `MusicSettingsUI`, `PauseAudioSettings` | Effects, music crossfade, sliders and saved mute/volume |
| Languages | `GameLanguageMenu`, `LocalizedGameText`, `New Table` assets | Locale selection and translated UI labels |
| Advertising | `AdsManager`, `MainMenuBannerController`, `ExtraLifeAdButton` | Test banner, interstitial and rewarded ad lifecycle |

Our gameplay scripts are primarily in `Assets/Settings`. Sound, menu and localization helpers are in `Assets/Scripts/MainMenuFx`. Configurable data assets are in `Assets/GameData`.

We expose player, collectible, enemy and level parameters through data assets. Some gameplay values remain serialized component fields. Although `LevelData` includes time and difficulty fields, their presence alone does not prove that every field affects gameplay; we must demonstrate the actual connections during our defense.

## Saves and settings

We store progression in `save.json` inside `Application.persistentDataPath`. The exact location depends on the platform and application identifier. `SaveSystem` uses defaults when a save is missing, empty, malformed or fails the implemented validity checks, and catches file I/O errors.

We store language and sound settings using `PlayerPrefs`:

| Key | Purpose |
| --- | --- |
| `ui_language` | Selected locale |
| `music_volume` / `music_muted` | Music level and mute state |
| `Audio_SfxVol` / `sfx_muted` | Sound-effect level and mute state |
| `Audio_MusicVol` | Existing AudioManager mixer music setting |

The music player reads the shared music preferences. The pause UI reuses them, and effect controls update `AudioManager`. Gameplay music starts at nine seconds and crossfades from the menu track over 2.5 seconds. Its transition uses real time so the scene-loading frame does not consume the fade.

## Languages and accessibility

We support **Kazakh (`kk`), Russian (`ru`) and English (`en`)**. The language selector is inside the main-menu settings panel and saves the selected locale. We use a shared dynamic Liberation Sans TMP font for Cyrillic and Kazakh letters.

We have checked menu/settings labels and parts of the gameplay HUD and pause UI in the Editor. Before submission, we still need a complete pass over all three languages on real phones, including victory, defeat, rewarded-ad messages and long labels.

## Advertising and privacy

We use Google's **test ad unit IDs** in `AdsManager`. Our current integration includes menu banners, interstitial transitions and rewarded continuation after defeat. A reward is granted only after the rewarded callback reports it was earned; the code also waits for the ad to close and prevents duplicate grants.

We use unscaled timing for ad-related waits where appropriate. Ad loading and availability require a network connection and must be verified in an Android build, including unavailable/failed/skipped-ad cases.

Our privacy-policy link is: [Privacy Policy](https://xhansh05.github.io/privacy-policy/).

We still need to confirm that the published policy, consent flow and store disclosure accurately describe the final build and its SDK configuration.

## Assets, attribution and licences

We distinguish our code and integration work from third-party or AI-assisted content. The repository is an educational project, not an official Avatar release. We do not claim ownership of third-party characters, music or models.

| Asset / dependency | Source or credit currently available | Licence / release status |
| --- | --- | --- |
| Liberation Sans font | Google / Red Hat; bundled font and attribution | SIL Open Font License 1.1; [licence included](Assets/Resources/Localization/LiberationSans%20-%20OFL.txt) |
| Google Mobile Ads plugin | Google | [Bundled licence](Assets/GoogleMobileAds/LICENSE); SDK/service terms also apply |
| Unity packages | Unity and the package authors | Package-specific licences in the installed packages |
| Elemental WAV effects | AI-assisted procedural synthesis used during our Sound/UI work | Creation notes are recorded in `DECISIONS.md`; we must preserve the provenance with the submission |
| `Avatar_Main_Title.mp3` and `Avatar_State.mp3` | Jeremy Zuckerman; supplied source tracks titled *Avatar The Last Airbender Main Title (Book 3 Fire)* and *Aang (The Avatar State)* | No redistribution permission has been documented in this repository; we must verify permission or replace them before public distribution |
| Avatar-inspired character, logo and menu artwork | Avatar-related references and AI-assisted menu work | We must document the exact provenance and permitted use before public distribution |
| Environment and character packs, including Fantasy Skybox FREE, Haunted Parish and imported models | Imported assets under `Assets/Models`, `Assets/Parish` and other asset folders | Exact original download links, authors and licence evidence are still being collected; a folder name or the word вЂњFREEвЂќ is not licence evidence |

We have not added a blanket open-source licence that would imply ownership of all bundled assets.

## Validation and remaining work

### Checks we have recorded

- [x] Team contributions exist in Git history and merged pull requests.
- [x] Editor checks of the language selector, translated labels and Kazakh font support.
- [x] Editor checks of music volume/mute persistence between Play Mode runs.
- [x] Runtime AudioSource measurements confirm the nine-second gameplay offset and menu/game crossfade. This was not a listening test.
- [x] Pause sliders respond to clicks/dragging, mute buttons change state, and reopening pause retains settings.
- [x] AI-assisted fixes and their limitations are described in `DECISIONS.md`.

### Before we call the release ready

- [x] Produce a debug-signed installable test APK and verify its signature, application label and ABI.
- [ ] Produce and validate the final release-signed AAB.
- [ ] Play from the main menu through all three levels to victory on actual Android hardware.
- [ ] Verify world rendering and the third-level environment/camera. Earlier local tests showed a white world behind the HUD; the latest integrated scene still needs device validation.
- [ ] Verify every enemy, attack, collision, damage, defeat and extra-life flow.
- [ ] Check saved progress and audio/language settings after closing and relaunching the app; test missing and corrupted saves.
- [ ] Test advertisements with test IDs, including early close, load failure and reward delivery.
- [ ] Complete three-phone testing and record measured FPS and crashes. We have not yet established 30+ FPS.
- [ ] Capture performance evidence and document pooling/optimization where implemented.
- [ ] Complete all asset attribution/licence records.
- [ ] Prepare the store-page PDF: icon, screenshots, description and privacy-policy link.
- [ ] Prepare 8вЂ“10 slides and each member's 2вЂ“3 minute English video with their own voice and phone demonstration.

We will add a device test table with phone model, Android version, build version, FPS, result and known issues after those tests are performed. We will not fill it with unmeasured results.

## Development history and submission

Our repository is [xhansh05/avatar-path-of-the-elements](https://github.com/xhansh05/avatar-path-of-the-elements). Examples of our integrated work include [Sound/UI/localization PR #7](https://github.com/xhansh05/avatar-path-of-the-elements/pull/7), [gameplay music PR #8](https://github.com/xhansh05/avatar-path-of-the-elements/pull/8), [pause audio PR #9](https://github.com/xhansh05/avatar-path-of-the-elements/pull/9), [ads PR #10](https://github.com/xhansh05/avatar-path-of-the-elements/pull/10), [third-level integration PR #11](https://github.com/xhansh05/avatar-path-of-the-elements/pull/11) and [final portal PR #12](https://github.com/xhansh05/avatar-path-of-the-elements/pull/12).

For our final submission, we will package the tested builds, this README, `DECISIONS.md`, store-page draft and slides. Each member will also submit their individual proof and narrated video, and be ready to explain both their own system and its connections to the whole game.
