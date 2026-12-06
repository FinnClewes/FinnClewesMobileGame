# Performance page
 
All measurements are on-device, release builds unless stated. Sources are linked under each section.
 
## Devices tested
 
| Device | SoC | RAM | Android | Panel Hz (tested) | Tier | Role |
|---|---|---|---|---|---|---|
| Samsung Galaxy A55 (SM-A556B) | Exynos 1480 | 7,433 MB reported | 14 (API 34) | 120 Hz panel, ran at 60 Hz | Mid | Target device, all measurements below |
| ELI-NX9 (peer) |  | 11,331 MB | 16 | 60 | Mid | Install and test-plan check |
 
Target: **60 fps (16.7 ms)** in Balanced mode. High FPS (120 fps, render scale 0.8) is an option in Settings.
 
## Frame time
 
| Scene / build | Avg (ms) | 99th percentile (ms) | Notes |
|---|---|---|---|
| Menu, 0.1.1 (01/10) | 16.66 | 17.01 | Locked at the 60 fps cap |
| Steady gameplay, 0.1.1 | 16.67 | 17.01 | |
| Steady gameplay, 0.2.x (18/10) | 16.56 | 17.16 | After adding scenes, spawning and death |
| Worst case, 0.2.x | 17.32 | 21.24 | Scene load / spawn spike |
| 10-minute soak, before (minute 0) | 16.78 | 16.94 | Balanced mode |
| 10-minute soak, after (minute 10) | 16.67 | 17.25 | Balanced mode, no throttling |
| High FPS mode | 16.8 | 17.0 | Panel was at 60 Hz during the test, so this was capped by the display, not the game |
 
**Reading:** the frame time is locked at the 16.7 ms cap and the 99th percentile stays within about 0.6 ms of it, so frame pacing is stable. Because the frame time sits on the cap, it hides the real headroom: the phone finishes early and waits.
 
Sources: `docs/CA2/baseline/Performance_Baseline.md`, `perf-modes.md`, `thermal-soak/before.data`, `after.data`.
 
## Bottleneck fixed (before / after)
 
| | Before (Week 3, 30/09) | After |
|---|---|---|
| What | Placeholder grid of moving squares | Replaced by the turn-based combat scene |
| Main thread, worst frame | 30.63 ms (scale 1.0), 21.29 ms (scale 0.5) | 16.67 ms avg / 17.01 ms p99 steady gameplay |
| Cause | Too many moving objects on the canvas overlay | One player, one pooled enemy at a time |
 
Evidence: `w03-bad-frame.png`, `w03-gpu-pass.png`, `w03-profile.data`, `bottleneck.md`.
 
## Memory
 
| Category | Budget (MB) | Measured (MB) | Inside? |
|---|---|---|---|
| Textures (incl. atlases) | 64 | 6.6 | Yes |
| Audio | 16 | 0 | Yes (no audio in the build) |
| Managed heap | 32 | 39.5 | **No**, 7.5 MB over |
| Total PSS | 400 | 394.1 (earlier builds 352–354) | Yes, but close |
 
**Managed heap over budget:** [explain the cause, e.g. TMP font assets or a large pool, or say it is a known issue with a planned fix.] PSS rose from about 354 MB to 394 MB between builds as content was added.
 
Source: Memory Profiler capture (Week 9) and `dumpsys meminfo` (Week 8).
 
## GC allocations per frame
 
**0 B per frame** in gameplay and menu captures; no `GC.Collect` markers seen.
 
How it was kept at zero:
- Enemies come from an `EnemyPool` (pre-instantiated, reused with `SetActive`), so there is no `Instantiate` during play.
- The HUD uses `TMP_Text.SetText("{0}", value)` and only refreshes on the wallet’s `Changed` event, never in `Update`.
- Turn sequencing uses `Awaitable` instead of coroutines.
 
## Start-up
 
| Metric | Value |
|---|---|
| Cold start (`am start -W` TotalTime, median of 3) | 165 ms |
| Warm start (median of 3) | 52 ms |
| Time to interactive (`[perf] interactive` log) | 2.42–2.45 s |
| APK size | about 33 MB |
 
Earlier cold-start figures of about 1.2 s and about 3.0 s were measured with a different metric (`Displayed` time and `WaitTime`), so they are not directly comparable.
 
## Thermal notes
 
| Field | Value |
|---|---|
| Soak | 10 minutes, Balanced mode, A55 |
| Temperature | 28.4 °C → 27.3 °C (−1.1 °C; phone was already warm from setup at the start) |
| Thermal warnings | No ThrottlingImminent or Throttling in 10 minutes; max thermal level 0.64 |
| Bottleneck (Adaptive Performance) | TargetFrameRate in both Balanced and High FPS |
| Mitigation | On ThrottlingImminent or Throttling, render scale drops to 0.7 and frame rate is capped at 60; the player’s mode is restored on NoWarning. Tested in the Device Simulator (screenshot: thermalDownshift.png, thermalRestore.png) because the A55 never reached a warning |
| Caveat |  |
 
Evidence: `thermal-soak/minute-00.png`, `minute-05.png`, `minute-10.png`, `logcat-soak.txt`, `logcat-ap-events.txt`, `thermalDownshift.png`, `thermalRestore.png`, `thermalScaling.png`.