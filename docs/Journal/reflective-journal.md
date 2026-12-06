# CA3 Reflective Development Journal: Adventurer's Path
 
**Final build:** v1.0.0, release-signed ARM64 IL2CPP (`Builds/Final/FinnClewesMobileGame.apk`) · **Target device:** Samsung Galaxy A55 (SM-A556B), Android 14 · **Date:** 06/12/2026
 
## 1. Timeline of decisions
 
| When | Decision | Why |
|---|---|---|
| Week 1 (15/09) | Chose a micro turn-based tactics game with an energy bar | Turn-based play suits short mobile sessions and one-handed input |
| Week 3 (30/09) | Dropped the placeholder grid of moving squares | Profiling showed it cost 30.63 ms on the main thread, almost double the 16.7 ms budget |
| Weeks 4–5 | **Scope cut:** removed movement and the energy system | The turn loop had to be fun before it could be deep; a grid added cost without adding decisions |
| Week 6 | Added the coin economy and a damage upgrade | A visible, immediate reward for each kill |
| Week 9 (10/11) | **Pivot:** from one fight to escalating waves with a boss every third wave | Telemetry showed `score=1` on every run; there was no arc to a session |
| Week 9 | Added enemy intent and Defend | Applying MDA (Hunicke, LeBlanc and Zubek, 2004): one button gave mechanics but no dynamics |
| Week 9 | Locked orientation to Portrait | Rotation failed the Week 8 test plan |
| Week 11 (16/11) | Planned fixes from showcase and survey feedback | Graphics, button layout, navigation and Defend were the most repeated complaints |
| Week 12 (05/12) | **Risk removed:** deleted the paid coin shop | Purchased coins were wiped on death, a sunk-cost dark pattern (Zagal, Björk and Lewis, 2013) identified in Pack 1 |
| Week 12 | Added thermal scaling, new art, pause and menu navigation | Rubric gaps and survey feedback |
 
The biggest scope cut was the energy system. I regret cutting it as I think the energy system would have added more depth to the gameplay. Adding the wave system instead helped add depth but I feel they would have worked well together. The biggest pivot was turning a single fight into a run. That one change created the reasons to upgrade, to defend, and to come back for "one more go".
 
## 2. Design iteration: from one button to a decision
 
My first playable version (05/10) had a turn loop, but my own notes say "player always wins". Adding enemy intent and Defend gave the player a choice each turn. A simulation of 500 runs with my real values then showed that the choice wasn't real: halving a heavy hit saved exactly the damage that the extra enemy turn cost, so defending never helped. Making Defend block a heavy hit completely, healing between waves and tuning coin rewards moved the median death from wave 2 to waves 5–6. The lesson I took from this is that a mechanic only creates a decision when the numbers make each option correct at different times.
 
The CA3 survey (9 responses) then tested that tuning against real players, with very different results. Testers said the game was **too easy** and that enemies **didn't drop enough coins**. The simulation had assumed a cautious player, but real players learned the heavy-hit pattern quickly. I raised `scalePerWave` and doubled coin rewards (Slime 30, Goblin 50, Ogre 120), so that difficulty and reward rise together. The game definitely felt more balanced and more enjoyable after this change, it made it feel like less of a 'grind' to progress. Simulation was useful for finding broken mechanics, but only players could tell me whether the game felt right.
 
## 3. Acting on feedback
 
| Insight (survey or showcase) | Change made |
|---|---|
| Delay after Defend | The enemy now responds after 0.3 s instead of 1 s when defending |
| Upgrade buttons unclear | Relabelled as “Damage +1 (cost)” and “Health +3 (cost)” |
| No pause button | Added a Pause button, top-right inside the safe area |
| No way back to the menu | Added Main Menu to the pause panel; it unpauses first so `Time.timeScale` isn’t carried into the next scene |
| Too easy | Raised `scalePerWave` |
| Too few coins | Doubled coin rewards |
| Placeholder graphics | New character, button, panel and background art |
 
All six survey insights were acted on. The sample was smaller than the target of 10, so I cross-checked each insight against my own playtests and telemetry before changing anything. The full survey export is in `Docs/QA/survey/`.
 
## 4. Technical deep-dive 1: Awaitable turn sequencing
 
The combat turn is a sequence of timed steps: the player lunges, the enemy recoils, there is a pause, then the enemy attacks. In Week 5 this used nested coroutines with callbacks, which were hard to follow and impossible to cancel cleanly. I rewrote it with Unity’s `Awaitable` (Unity Technologies, 2026a), so a turn reads top to bottom: `await DoAttack(player, enemy)`, then the damage, then `await Awaitable.WaitForSecondsAsync(...)`, then `await EnemyTurn()`.
 
Two details mattered more than I expected:
 
- **Cancellation.** Every wait takes `destroyCancellationToken`. If the player taps Main Menu mid-animation, the scene unloads, the token cancels, and the `OperationCanceledException` is caught. Without this, the awaited code would carry on after the scene was gone and touch destroyed objects.
- **Discarded tasks hide errors.** My Retry button used `_ = SceneLoader.Instance.Load(...)`. When `SceneLoader.Instance` was null (because I had pressed Play from the wrong scene), the exception went into a discarded task and nothing appeared in the Console. My Main Menu button now awaits the load inside `try/catch`, so errors are visible.
 
`EnemyTurn` became its own method because both Attack and Defend end with it. That refactor is what made Defend cheap to add.
 
## 5. Technical deep-dive 2: save integrity
 
Coins and upgrades are saved through `WalletPersistence` on the persistent `App` object. I chose to save on **every** `Changed` event, plus in `OnApplicationPause(true)`, rather than in `OnApplicationQuit`. Android often kills a backgrounded app without calling `OnApplicationQuit`, so a save there can never be relied on. The Week 8 test plan proved this design: background-and-return, `am force-stop` and `am kill` all restored the exact coin count.
 
One trap was ordering. `WalletSave.Load` calls `Restore`, which fires `Changed`. Subscribing to `Changed` before loading would have saved the old values straight back over the file. Loading first and then subscribing avoids that write. When I made death reset the run, I used `wallet.Restore(0, 0)` rather than `PlayerPrefs.DeleteAll()`. `DeleteAll` would also have wiped the player’s High FPS, haptics and text-size settings, and that kind of collateral data loss is easy to miss in testing.
 
## 6. Performance story
 
| Metric | Before | After | What changed |
|---|---|---|---|
| Main thread, worst frame | 30.63 ms (Week 3 grid) | 16.67 ms avg / 17.01 ms p99 | Removed the grid; one pooled enemy at a time |
| GC allocated per frame | small, from coroutines | **0 B** | `Awaitable`, `EnemyPool` (Nystrom, 2014), `TMP_Text.SetText` on change only |
| Thermal behaviour | no response to heat | render scale 0.7 and 60 fps cap on ThrottlingImminent; restored on NoWarning | Adaptive Performance thermal events (Unity Technologies, 2026b) |
| Memory | PSS 352 MB | PSS 394 MB, managed heap 39.5 MB vs 32 MB budget | Content grew; the heap overrun is documented as a known issue |
 
The 10-minute soak held 60 fps with no throttling: the maximum thermal level was 0.64, and the 99th percentile was 16.94 ms at minute 0 and 17.25 ms at minute 10. Because the phone never reached a warning, I verified the thermal mitigation in the Device Simulator and kept the log output as evidence. That is a weaker test than a real throttle, and I say so in the performance page.
 
The most important thing I learned is that **a locked 16.7 ms frame time hides headroom.** The phone was finishing each frame early and waiting, so frame time alone could not tell me how close to the limit I was. Measurement definitions caught me out too. My cold start was about 3,000 ms on 01/11 (`WaitTime`) and 165 ms on 15/11 (`TotalTime`). These measure different things, so they cannot be compared. In future I will record the metric next to every number.
 
## 7. What I would do differently
 
- **Playtest earlier.** The survey found problems in one round that I had missed for weeks, such as the Defend delay and the missing pause button.
- **Wire and verify in the scene, not just the code.** The High FPS toggle had nothing listening to it, a Haptics label pointed at the wrong text, my EventSystem had been renamed to “Text (TMP)”, and five labels had `TextScale` added twice, which compounds the scaling. None of these showed in code review.
- **Respect cross-scene ownership.** Objects in `Boot` can’t be referenced from the Inspector in other scenes, and almost every confusing bug traced back to pressing Play from the wrong scene.
- Time management was poor throughout this project, some weeks I completed multiple labs in one sitting and others I did not touch the ppriject at all. If I had made a more consistent effort, it would have been less stressfull and more productive.
 
## 8. AI-assisted development statement
 
I used Claude (Anthropic, 2026) throughout CA2 and CA3 as an assistant.
 
**Where it helped:**
- **Understanding labs:** explaining what each lab step asked for, and translating generic lab commands to my package name and Windows tools.
- **Debugging:** reading my project files to find wiring problems I couldn’t see, such as the unconnected High FPS toggle, the wrong Haptics label and the nested `PlayerUI` canvas that made my safe area look half-height.
- **Balancing:** running a 500-run simulation of my combat numbers, which showed that Defend was mathematically useless.
- **Art:** generating the original character, UI and background sprites and the store icon.
 
**Where I corrected it, and why:**
- Early on it edited my code directly. I asked it to stop, and wrote the remaining gameplay code myself (enemy types, intent, Defend, waves) so that I understood it. It then only reviewed my code and explained errors.
- Its first CA2 draft claimed my render-scale probe showed “barely any change”; my numbers (21.29 ms vs 30.63 ms) said otherwise, so it was corrected.
- Its first suggestion, that Defend halve damage, turned out to be useless once simulated, and I changed it to a full block.
 
**Accountability:** I built and tested every change on my phone before committing it, and I checked every number in these documents against my own captures and logs. For the last week beforw CA3 was due I gave the agent the rubric for CA3 and asked it to prioritise the tasks set in the labs as I was quite behind on the labs and needed to streamline the process. This ended up being very useful. Next time I would do this earlier in my process and do it each time a rubric was released.
 
## References
 
Anthropic (2026) *Claude* [Large language model]. Available at: https://claude.ai (Accessed: 6 December 2026).
 
Hunicke, R., LeBlanc, M. and Zubek, R. (2004) ‘MDA: a formal approach to game design and game research’, *Proceedings of the AAAI Workshop on Challenges in Game AI*. San Jose, CA: AAAI Press.
 
Nystrom, R. (2014) *Game programming patterns*. Genever Benning. Available at: https://gameprogrammingpatterns.com/object-pool.html (Accessed: 6 December 2026).
 
Unity Technologies (2026a) *Awaitable*. Unity 6.6 Scripting API. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Awaitable.html (Accessed: 6 December 2026).
 
Unity Technologies (2026b) *Adaptive Performance*. Package documentation. Available at: https://docs.unity3d.com/Packages/com.unity.adaptiveperformance@latest (Accessed: 6 December 2026).
 
Zagal, J.P., Björk, S. and Lewis, C. (2013) ‘Dark patterns in the design of games’, *Foundations of Digital Games 2013*. Chania, Greece: Society for the Advancement of the Science of Digital Games.
 