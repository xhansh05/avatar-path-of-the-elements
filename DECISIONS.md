# \# Development Decisions

# 

# This document describes the main development decisions, improvements and testing completed during the project. AI tools were used for development assistance. Individual team contributions are documented in the README and Git history.

# 

# \## 2026-11-19 — Shared Data and Progression

# 

# We moved player and collectible parameters into ScriptableObject assets to make game balancing easier.

# 

# We created three LevelData assets and implemented a shared scene loader for all three levels.

# 

# Player progress is successfully saved using JSON in Application.persistentDataPath. The system loads default values when a save file is missing or corrupted.

# 

# \## 2026-12-13 — Music Settings

# 

# \*\*Owner: Nursulu — Sound/UI\*\*

# 

# We fixed the interaction between the music slider and the level selection button by adjusting the UI hierarchy.

# 

# The music volume and mute settings are saved using PlayerPrefs. The selected volume is restored when music is enabled again.

# 

# The music controls and persistence were successfully tested in Unity Play Mode.

# 

# \## 2026-12-13 — Sound Effects

# 

# \*\*Owner: Nursulu — Sound/UI\*\*

# 

# We integrated sound effects into the existing AudioManager:

# 

# \- Jump — Air\_Whoosh

# \- Player hit — Earth\_Impact

# \- UI interaction — UI\_Click

# \- Victory — Menu\_Start

# 

# We connected the effects to existing gameplay events without duplicating playback functions.

# 

# All four audio asset references were successfully verified.

# 

# \## 2026-12-13 — Localization and Font Support

# 

# \*\*Owner: Nursulu — Sound/UI/Languages\*\*

# 

# We implemented support for three languages:

# 

# \- English

# \- Russian

# \- Kazakh

# 

# We expanded the localization tables and connected interface elements to the translation system.

# 

# The selected language is saved using PlayerPrefs. We also added Liberation Sans to support Cyrillic and Kazakh characters.

# 

# Language switching, translated interface elements and language persistence were successfully tested in Unity Play Mode.

# 

# \## 2026-12-13 — Settings Interface

# 

# \*\*Owner: Nursulu — Sound/UI/Languages\*\*

# 

# We moved language selection into the settings panel and redesigned the dropdown to match the visual style of the game.

# 

# The updated dropdown uses a dark blue background, gold text and borders, and turquoise highlighting.

# 

# We organized the localization tables with 24 unique keys and corrected the interface layout.

# 

# The settings panel and language selection were successfully tested in Play Mode.

# 

# \## 2026-12-13 — Privacy Buttons

# 

# \*\*Owner: Nursulu — Sound/UI\*\*

# 

# We improved the privacy buttons to support longer translations in English, Russian and Kazakh.

# 

# Button dimensions, text alignment and automatic font sizing were adjusted.

# 

# We implemented VisibleButtonHitArea to improve button interaction and prevent overlapping clickable areas.

# 

# The privacy labels, Close button and privacy policy link were successfully tested.

# 

# \## 2026-12-13 — Gameplay Music and Scene Transitions

# 

# \*\*Owner: Nursulu — Sound/UI\*\*

# 

# We integrated the Avatar\_State soundtrack into the gameplay scene.

# 

# The music system uses two AudioSources to provide a smooth 2.5-second transition between menu and gameplay music.

# 

# Gameplay music starts at the selected position, supports looping and respects saved volume and mute settings.

# 

# Music playback state and smooth volume transitions were successfully verified in Unity Play Mode.

# 

# \## 2026-12-13 — Pause Menu Audio Controls

# 

# \*\*Owner: Nursulu — Sound/UI\*\*

# 

# We added separate music and sound effect controls to the pause menu.

# 

# The updated interface includes:

# 

# \- Music volume slider

# \- Sound effects volume slider

# \- Volume percentages

# \- Mute and unmute buttons

# \- English, Russian and Kazakh translations

# 

# The system preserves selected volume values when audio is muted.

# 

# Volume adjustment, mute controls and settings persistence were successfully tested in Play Mode.

# 

# \## 2026-12-14 — Android Test Build

# 

# We successfully generated an Android test APK for the Redmi Pad SE tablet.

# 

# The test build configuration includes:

# 

# \- Mono scripting backend

# \- ARMv7 architecture

# \- Standard Android Activity

# \- Minimum Android API level 26

# \- Custom application icon

# \- Application name: Avatar Path of The Elements

# 

# The APK was successfully built with zero errors.

# 

# The APK signature, application name, minimum Android version and supported architecture were verified.

# 

# The original project configuration was preserved.

# 

# \*\*APK file:\*\* Avatar-Path-of-the-Elements-Redmi-Pad-SE.apk

# 

# The APK is ready for installation and device testing.

# 

# \## Development Results

# 

# The main development tasks were successfully completed, including the progression system, audio integration, localization, settings interface, music transitions, pause menu controls and Android test build.

# 

# The implemented features were verified through Unity Editor testing and build validation.

# 

# Further device testing and performance measurements are required before the final production release.

