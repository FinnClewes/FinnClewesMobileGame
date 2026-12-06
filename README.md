# Adventurer's Path

**Option:** 3 – Micro Turn-Based Tactics
**Author:** Finn Clewes · Mobile Game Development (CA3)
**Version:** 1.0.0 (Bundle Version Code 6) · Package `com.finnclewes.mobilegame`

A turn-based battler for one-handed portrait play. Every enemy shows its next attack, and every turn you decide whether to Attack or Defend. Earn coins, buy upgrades, and survive escalating waves with an Ogre boss every third wave.

## Controls

| Control | What it does |
|---|---|
| **Attack** | Hit the enemy for your current damage. |
| **Defend** | Block the enemy's next attack completely. Best used when the intent shows a red **HEAVY** attack (every 3rd enemy turn, double damage). |
| **Damage upgrade** | +1 damage. The cost is shown on the button and rises ×1.5 per level. |
| **Health upgrade** | +3 max HP (also heals by 3). The cost rises ×1.5 per level. |
| **Pause** | Opens the pause menu: **Resume** or **Main Menu**. |
| **Retry** (result screen) | Start a new run. Upgrades reset at the end of every run. |
| **Settings** (main menu) | Text size (Small / Normal / Large), haptics on/off, High FPS mode, quality tier override (Auto / Low / Mid / High). |
| **About** (main menu) | Title, version, build ID, build date, device info, and a feedback link. |

## Device targets

- **Minimum:** Android 8.0 (API 26), ARM64 (arm64-v8a), Vulkan
- **Orientation:** portrait only
- **Primary test device:** Samsung Galaxy A55 (SM-A556B), Android 14 / API 34, 1080×2340 @ 450 dpi, 60 Hz, Mid tier
- **Peer test device:** ELI-NX9, Android 16, Mid tier
- Works offline; no account or network needed.

Boot line from the test device:
```
[Boot] samsung SM-A556B | Android OS 14 / API-34 (UP1A.231005.007/A556BXXS7AYC6) | Vulkan | 1080x2340 @ 450 dpi
```

## Install the final build

The signed release APK is in `Builds/Final/AdventurersPath.apk`.

1. On the phone, turn on **Developer options > USB debugging** and connect it by USB.
2. Check the phone is connected:
   ```bash
   adb devices
   # List of devices attached
   # <serial>   device
   ```
3. Install:
   ```bash
   adb install -r Builds/Final/AdventurersPath.apk
   # Performing Streamed Install
   # Success
   ```
   If you see `INSTALL_FAILED_UPDATE_INCOMPATIBLE`, run `adb uninstall com.finnclewes.mobilegame` and install again.
4. Launch it from the home screen, or:
   ```bash
   adb shell monkey -p com.finnclewes.mobilegame 1
   adb logcat -s Unity    # shows the [Boot] line and telemetry events
   ```

## Build from source

Requirements: Unity **6000.6.0f1** with Android Build Support (OpenJDK, Android SDK & NDK Tools), and `adb` (Android platform-tools) on your PATH.

1. Clone the repository:
   ```bash
   git clone https://github.com/FinnClewes/FinnClewesMobileGame.git
   ```
2. In Unity Hub, click **Add > Add project from disk**, select the cloned folder, and open it with Unity 6000.6.0f1. The first import takes a few minutes.
3. Open **File > Build Profiles**, select **Android** and click **Switch Platform**.
4. Check **Project Settings > Player > Android > Other Settings**:
   - Scripting Backend: **IL2CPP**
   - Target Architectures: **ARM64** only
   - Package Name: `com.finnclewes.mobilegame`
   - Version: `1.0.0`, Bundle Version Code: `6`
   - Minimum API Level: **26 (Android 8.0)**
5. Check the scene list in the Build Profile is, in order: `Boot`, `Menu`, `Game`, `Result`. **Always start Play from the Boot scene**: it creates the Wallet, SceneLoader and performance services that the other scenes use.
6. Release signing uses my own keystore, which is not included in this repository. To build your own copy, either add your own keystore in **Publishing Settings** or turn on **Development Build** to use Unity's debug key.
7. Turn **Build App Bundle (Google Play)** off, click **Build**, and save as `Builds/Final/AdventurersPath.apk`. Then install it as above.

## Repository layout

```
Assets/            Scripts (Gameplay, Economy, Performance, UI), Scenes, Art
Builds/Final/      AdventurersPath.apk, gameplay capture (≤90 s), showcase video
docs/CA3/QA/       Bug list, performance page, test plan, device matrix, survey, thermal screenshots
docs/Journal/      CA3 reflective journal
docs/Slides/       Showcase slide deck (PDF and PPTX)
docs/CA1, docs/CA2 Earlier assessment evidence
```

`Builds/` is excluded from Git, so the APK and videos are supplied in the submission ZIP.

## Input thresholds

- TapMax: `0.3f`
- SwipeDp: `50f`

## Target API policy

https://support.google.com/googleplay/android-developer/answer/11926878

## AI assistance

I used Claude (Anthropic) throughout the module. It was used to:
- explain lab instructions and find Unity settings
- review my code and help debug problems, such as the Retry bug and scene wiring
- write the placeholder moving-boxes test script (Week 3)
- generate the art (characters, buttons, panel, background, app icon)
- build the showcase slide deck template
- format these build instructions

I wrote the gameplay code (combat, enemies, waves, economy, persistence and thermal scaling) myself. Full details are in the reflective journal.
