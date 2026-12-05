# Bug list: Adventurer's Path
 
Owner for all items: FC (sole developer). Device: Samsung Galaxy A55 (SM-A556B), Android 14, unless stated.
 
**Severity:** Critical = crash, soft lock or data loss · High = core loop broken or misleading · Medium = feature broken, workaround exists · Low = cosmetic or polish.
 
## Resolved
 
| ID | Title | Severity | Repro steps | Expected / actual | Resolution | Evidence |
|---|---|---|---|---|---|---|
| B-01 | Retry button does nothing | Critical | Press Play from the Result or Game scene in the Editor, lose a fight, tap Retry | Expected: Game reloads. Actual: nothing happens and no error appears | Cause: `SceneLoader` and `Wallet` live on `App` in Boot, so starting Play from another scene left `SceneLoader.Instance` null. The error was hidden because `Retry` discards the task with `_ = Load(...)`. Resolution: always start Play from Boot; release builds always launch from Boot, so players can’t hit this | `ResultScreen.cs` |
| B-02 | Coin purchase throws NullReferenceException | High | Tap the Buy 500 coins button | Expected: +500 coins. Actual: `NullReferenceException` at `CoinShop.cs:10` | `wallet` was never assigned; added the lookup in `Awake` | Logcat stack trace |
| B-03 | Coins double-counted per kill | High | Start a fight, kill one enemy, compare `level_start coins=` with the previous `coins_earned` | Expected: +25 per kill. Actual: wallet +50 while telemetry said 25 | Duplicate `Earn` call removed; one `Earn` per kill | `telemetry.log` lines from 09/11 |
| B-04 | High FPS toggle does nothing | Medium | Settings > tick High FPS | Expected: `perf_mode=HighFps` in the log. Actual: no change | The toggle had no listener and `HighFpsToggle` was not attached; attached it and assigned the Toggle field | `logcat-ap-events.txt` |
| B-05 | Haptics button label never changes | Low | Settings > tap Haptics | Expected: label switches On and Off. Actual: Probe button text changed instead | `PauseMenu.label` pointed at the Probe button’s text; reassigned to the Haptics text | Scene diff |
| B-06 | Wave scaling has no effect on enemy HP | High | Reach wave 2 or later, compare enemy HP with wave 1 | Expected: HP × scale on spawn. Actual: unscaled HP; the label only updated after the first hit | In `Enemy.Setup` the scaled values were set after `Health` and `PlanNextMove`. Moved the scaling to the top of `Setup` | Code diff |
| B-07 | Heavy attack never triggers | Medium | Fight any enemy for 3+ turns | Expected: HEAVY on every 3rd turn. Actual: always a normal hit | `PlanNextMove` was only called once, in `Setup`, and the enemy used `Damage` not `NextAttack`. Now called after every enemy attack | Code diff |
| B-08 | UI rotates and breaks layout | High | Disable auto-rotate, `adb shell settings put system user_rotation 1` mid-fight | Expected: stays portrait. Actual: window resized to 2340×1080 | Default Orientation set to Portrait in Player Settings | `test-plan.md` row 3; `logcat-w08-testplan.txt` |
| B-09 | Defend felt laggy | Medium | Press Defend | Expected: quick response. Actual: 1 s wait before the enemy acts | Wait shortened to 0.3 s when defending (survey insight) | `survey/insights.md` |
| B-10 | No pause button / no way back to the menu | Medium | Start a fight; look for a pause control | Expected: on-screen pause. Actual: only Android back or Home paused | Added a Pause button (top-right, in SafeArea) and a Main Menu button that unpauses before loading Menu | `survey/insights.md` |
| B-11 | Difficulty too easy / coins too low | Medium | Play a full run | Expected: first death around waves 4–6. Actual: testers found it easy | `scalePerWave` raised and coin rewards doubled (Slime 30, Goblin 50, Ogre 120) | `survey/insights.md` |
| B-12 | Balanced mode overrides the device tier’s render scale | Low | Force tier Low, relaunch, open Settings and toggle Balanced | Render scale becomes 1.0 instead of 0.75. | PerformanceMode now stores the active tier's render scale on first Apply and scales relative to it (Balanced = tier scale, High FPS = tier × 0.8) | code diff |
| B-13 | Text size setting does not change all text | Low | Settings > Large text | Some labels stay the same size. | TextScale was attached to 7 of 29 labels; added to every TMP text in Game, Menu, Result and the Enemy prefab | scene diff |
| K-04 | Coins bought in the shop are lost on death | High (ethical) | Buy 500 coins, die | Run reset wipes purchased coins. Remove the CoinShop button | Removed the paid coin shop button. Run-reset design meant purchased coins were lost on death (ethical issue from Pack 1). The game now has no in-app purchases. | scene diff |
 
## Open (known issues)
 
| ID | Title | Severity | Repro steps | Workaround / plan |
|---|---|---|---|---|
| K-02 | Managed heap over budget (39.5 MB vs 32 MB) | Medium | Memory Profiler capture after 60 s in a fight | No player-visible effect; total PSS still inside budget. lower the budget-vs-measured gap by checking TMP font assets and the pool size after CA3; re-measure on a release build. |
| K-05 | Survey sample below target | — | — | 8 of 10 responses collected; insights drawn from the smaller sample |