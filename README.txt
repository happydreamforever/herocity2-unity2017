Hero City 2 — Unity 2017.4.40f1 migration
======================================

Chapter 1 Stage 1 completion (2026-11-16)
----------------------------------------
Normal GUI play completed all 20 Human Prologue objectives: six field victories,
eleven pickups, two resource captures and the City of Hope siege/capture. The
800 Gold objective reward and one Soul Stone Chest Lv.2 were awarded normally.
Stage 2, An Unexpected Incident, opened at 0/20 and returned to the city without
another objective or cost. Hero level is 4 (166 EXP), city level 3, reputation
1,420, and formation 136: 56 Pikemen, 56 Centaurs and 24 temporary Dragons.
The city-earned 10 Dragon reserve was assigned normally at zero currency cost.
Total replenishment cost was 210 each of Gold/Wood/Rock; no premium refill or
manual progress/resource edit was used.

A long run exposed two NPC speech NullReferenceExceptions during a scene
transition. MonsterTalkPanelControl now binds the normal prefab safely, uses the
actual Text child, retries briefly when the cache is unavailable, and protects
new speech from stale timers. No preload, resource bundle, economy or server
change was needed. The full-controller suite passes 39 cases; the actual Unity
prefab/timer probe passes 12 checks. Both rebuilt Windows players verify all
493 bundles/434 catalog entries and compiled new/retained fixes. Natural speech
show/hide was also captured in the clean Development continuation.
Final Development and Release sessions both exited normally with zero client
runtime/shutdown errors. All 14 tracked sections matched exactly between their
logged-out states, including Action 27 and all production clocks. The earlier
C13 prequit recovery tick is documented separately with its exact exceptions.

Verification/chapter1-stage1-acceptance-20261116.json records the live results,
version and restart bindings, the preserved C12 failure, and exact balances.
Verification/chapter1-stage1-automated-20261116.json records source/build proof.
The remaining NPC text clipping near the right HUD is cosmetic. The retained
portal updates its DB coordinate on a subsequent normal movement end; that
separate gap was not patched. Configured NPC Implosion auto-casting remains
disabled in the retained server and is not claimed exercised here.

The new focused test requires the migration Python environment with UnityPy:
  /home/dev/tools/coh-migration-tools/bin/python Tools/test_monster_talk_panel_lifecycle.py \
    --bundle /absolute/path/to/StreamingAssets/PVE/Other/8816EF91F9A892D9FBD23048EDF59B34.assetBundle \
    --output-dir Builds/Tests/monster-talk
Use a fresh output directory and the Single bundle from a verified Windows build.
The test compiles the full production controller with controlled lifetimes; it
starts no live game, server or database connection.

Tutorial/maps and fresh character creation (2026-11-16)
------------------------------------------------------
Generated default names now fit the retained server's limit of seven UTF16 units,
select actual dictionary entries including the last, and handle missing name
configuration. Manual name input and normal server validation are retained.
Delayed battle effects capture each skill's actual caster, guard missing caption
or particle attachments, and ignore stale actors/battles. Damage helpers and
base action timing are unchanged. The two focused production-code suites pass
603,488 name assertions across 149,040 shipped combinations and 42 battle cases.

Normal GUI continuation finished the guide (GuideFlag 1), completed the remaining
Map 2/Map 3 objectives and left all Prologue maps at 5/5, 6/6 and 9/9 with rewards
claimed. The legitimately earned novice stone added 800 Archer EXP for 800 Gold/
3,200 Crystal; reopening the panel displayed 4%. The corrected Development player won
the final siege, with two logged Frost Breath procs, visible particles, collapsed
walls and the normal capture/chest reward. Chapter 1 opened at 0/20 and returned
normally. Casualties, owned reserves and 76 Gold/Wood/Rock auto-replenishment costs
were recorded. Integer-star advancement was not exercised.

Fresh manual-name creation tested an empty private profile/cache. A separate new
account accepted its untouched generated seven-character default, earned its
first map reward and retained the same character across normal restarts. The
final corrected Release restored that state and exited 0 with zero client runtime
or shutdown errors; all 13 logged-out state sections matched exactly. The final
Development combat session also exited 0 with zero runtime/shutdown errors.
Its final cached re-login restored all 13 state sections exactly, including
Action 29 and Chapter 1 availability, then also quit normally with zero errors.

Verification/tutorial-creation-acceptance-20261116.json records the live scope,
version bindings, restart checks and preserved C-v8 exception/bounded shutdown.
Verification/tutorial-creation-automated-20261116.json binds 43 frozen source files
to both rebuilt Windows players, each with 493 bundles/434 catalog entries, and checks
actual compiled caster/name code. The 54 native UI/Guide checks were reused from the
preceding guarded build; the later change only touches battle caster capture.
The unchanged local compatibility server profile is documented below and in the
sibling server repository. Raw identities, profiles, screenshots and logs remain
outside Git. Counter-caster/lifetime edge cases have controlled coverage; the
specific actor mismatch in the earlier C-v8 exception remains unproven.

Run the new focused tests with fresh output directories:
  python3 Tools/test_create_role_generated_names.py \
    --editor /home/dev/tools/unity/2017.4.40f1/Editor \
    --output-dir Builds/Tests/generated-role-names
  python3 Tools/test_battle_attack_effect_lifecycle.py \
    --output-dir Builds/Tests/battle-attack-effects
Neither suite starts a game, server or database connection.

Client/server unblock acceptance (2026-11-16)
-----------------------------------------------
Windows x64 Development and Release include the English UI/tutorial fixes,
bounded Star request recovery, hidden Research-tab effect cleanup and exact
integer progress percentages. Final validation passes 184 distinct controlled
client cases, four NGUI registration variants and 54 native UI/Guide checks.
Both players verify all 493 bundles and 434 catalog entries, embedded English
text tables and the compiled percentage calculation.

Normal private GUI play now succeeds against the explicit compatibility server:
one Archer strengthening consumes an owned Novice stone, spends 800 Gold and
3,200 Crystal and persists 800 EXP. Three research actions acquire Meteor Rain
and Slow, then convert a duplicate to 5 upgrade tokens, retaining the ordinary
cost of 10,000 of each resource and five research tokens per action. A reply held until
Equip was visible updates duplicate counters without a hidden research effect
blocking the other tab. Final Release and Development relogins restore all
state, display 4% for 800/20,000 EXP, and quit normally with zero client runtime or
shutdown errors. Sixteen persisted-state section comparisons pass.

Verification/server-unblock-acceptance-20261116.json records current focused
acceptance; server-unblock-automated-20261116.json records source/build checks.
Verification/live-ui-continuation-20261116.json remains the historical tutorial,
battle, equipment and UI checkpoint, including its original failed server actions.
The sibling ../herocity2-server README documents the reviewed-source overlay and
-Dherocity.compatibility.incompleteConfig=true. Compatibility is default-off,
uses a declared missing-STAR policy and preserved earlier SKILL research rules,
and does not recover the complete authentic balance tables. No direct player,
resource or progress SQL edits were used to obtain these results.

This is focused acceptance. A whole star level was not earned live: the starting
stones supplied 1,100 EXP against Archer's first 20,000-EXP threshold. Full-rank,
carry and cap behavior has separate source tests. Equip retains an existing
cosmetic defect: its five spell-filter captions are blank; Research/Upgrade
captions render. Legacy server monitor/gate-registration diagnostics remain
separately documented. Exhaustive late-game/multiplayer and native Windows GPU
performance are outside this run; Android/Linux retain their earlier checkpoints.

Current private Windows players are under:
  /home/dev/codes/coh/migration-runtime/unity2017-clean-win64-20261110/Builds/StandaloneWindows64
They were built in the dedicated hero2-continue-workspace-20261116 copy. Earlier
players, raw authentication-bearing logs, screenshots and profiles stay outside
Git. Testing uses private Wine/Xvfb displays 90/91 and isolated silent audio.

English localization update (2026-11-14)
----------------------------------------
The shared client now includes English configuration tables, runtime text
fallback and English overlays for reviewed Chinese image captions. IDs, asset
references, numeric gameplay data and the original source images are retained.
Player input/passwords/chat and persisted player/guild names are preserved. See Localization/ENGLISH.txt and the
english-* reports in Verification for the update's exact scope and checks.
English build validation targets Linux x64 Development. At that checkpoint, Windows and
Release outputs still belonged to the older desktop baseline; the current
Windows rebuilds and acceptance are described above. Verification/english-release-acceptance-20261114.json records
the final English-specific checks and remaining coverage limits.
At this English checkpoint, Android conversion had not started; see the separate
Android update below for current work.

Android build support (2026-11-14)
----------------------------------
Android uses this shared project with an isolated build workspace. The selected
profile is Mono/ARMv7, OpenGL ES 2.0, API 21 minimum/API 27 target and application
ID com.happydreamforever.herocity2. It uses the stock Unity activity and existing
account login; retained vendor SDK features require separate opt-in integration.
Native Development APK and Gradle export builds pass; the exported project
also passes standalone assembleDebug. Both APKs are signed and independently
verify all 493 Android bundles and 434 catalog entries. Physical-device
gameplay remains untested. See Verification/android-build-acceptance-20261114.json.
See Migration/ANDROID.txt for the pinned JDK8/API27/BuildTools28 toolchain, build
commands, output paths, USB server tunnels and Android acceptance checklist.
Tools/build_android.py supports development/release APKs and Gradle exports;
its --preflight-only check does not start Unity. Android and desktop bundles
stay separate. Android outputs are development artifacts; Google Play release
compatibility and production signing are separate work.

Desktop migration baseline (2026-11-12)
---------------------------
Migration implementation and the documented local acceptance plan are complete.
Linux x64 and Windows x64 development/release players all build successfully.
Each final player passed independent checks of 493 bundles, 434 catalog entries,
seven battle-map lightmap shader variants and its player terrain shader.

Both targets passed native audits of 2,272 assets, 703 prefabs, 149 recovered
native graphs and six build scenes, with zero required findings. Independent
checks found zero differences in all 259 main GameObject child-name/active-state
hierarchies and matched all 179 reviewed animation clip uses across 39 bundles.

Observed core gameplay includes fresh character creation, tutorials, city/UI,
formation/recruitment, movement/fog, manual/auto battle, victories/rewards,
equipment, summon, audio, persistence, repeated login and network recovery.
Latest repaired Windows siege completed tower attacks, wall collapse, normal
defeat/result, map return and normal shutdown with zero errors. Linux completed
tutorial map 3 (9/9), claimed its reward, unlocked chapter one and displayed a
correctly lit battle. Final release players on both targets upgraded all 434
cached bundles, restored saved resources/progress and quit normally with exit 0
and zero runtime/shutdown errors. The Windows release also produced private
city audio. All private test players are closed.

Windows runtime checks use Wine/software rendering on Linux. Native Windows GPU
performance and exhaustive late-game/multiplayer QA remain manual work; local
acceptance does not claim those results. See Migration/USER-TESTING.txt for a
manual run and Verification/release-acceptance-20261112.json for exact evidence
and limitations. Failed/intermediate runs remain retained. Migration/PLAN.txt
records completion of all eight stages within this documented scope.

Original Client, server distribution and earlier unity2017 attempt stay untouched.
Protected input checks cover 15,086 original/previous-attempt hashes. The private
GitHub repository is https://github.com/happydreamforever/herocity2-unity2017.
Source, recovered assets, migration provenance and structured verification reports
are versioned. Local Unity caches, standalone builds, raw process logs, Python
bytecode and host authentication/activation files are excluded by .gitignore and
remain on this workspace. Original client SDK configuration is retained in this
private repository.

Project and runtime
-------------------
Open this directory with Unity 2017.4.40f1. Preserve the .meta files and GUIDs.
Use its Mono/.NET 4.6 equivalent experimental scripting runtime, with C# 6.
A .NET 4.7/4.8 installation is not a replacement for the Unity editor/runtime.
The user has already activated this editor. Do not include license files in the
project or reports.

Assets contains six original build scenes, NGUI, runtime scripts, recovered
source art and explicit main/content descriptors for 493 independent bundles.
Migration/bundles.json is the project-relative resource manifest. Migration also
contains provenance, protected input hashes and before-change snapshots.
Assets/Editor contains native audits, shader gates and the verified build pipeline.
Tools contains source recovery, independent content/log/cache checks and private
runtime test helpers. Verification contains machine-readable results and logs.

Native coverage: 2,272 recovered assets, 703 prefabs, 149 native graphs and six
scenes. Required scene findings and reachable missing GUIDs are zero. Six optional
source/example findings and 34 unreachable missing GUIDs remain recorded; they
are not silently replaced. Bulk integration built and loaded 130 sample bundles.
The shipped effect_constraint material constraint_02 has an original null shader,
preserved and recorded in Verification/hierarchy-original-null-shader-review-20261112.json.
Unity imports that material with Hidden/InternalErrorShader; no shader was invented.

Built outputs (all six scenes per player):
  Builds/StandaloneLinux64/Development/HeroCity2.x86_64
  Builds/StandaloneLinux64/Release/HeroCity2.x86_64
  Builds/StandaloneWindows64/Development/HeroCity2.exe
  Builds/StandaloneWindows64/Release/HeroCity2.exe
Each contains 493 rebuilt platform bundles and a 434-entry updater catalog.
Catalogs: Linux 2017.4.2507.71506; Windows 2017.4.2507.71484. Resource caches are isolated beneath
persistentDataPath/HeroCity2-Unity2017. Do not mix Linux and Windows bundles.

Server.xml points to the local gate at 127.0.0.1:9090. The copied test stack lives
outside the repo at /home/dev/codes/coh/migration-runtime. Game/fight/database
ports are 7007/7009/33306. Migration/local-server-profile.json records the local
profile; the earlier server list is in Migration/before-local-server-profile.
A player moved to another machine needs a reachable server profile. Credentials,
raw authentication-bearing player logs and local database administration files
must stay out of source control. Local gameplay test roles are disposable data;
no role progress was edited directly to pass a tutorial or combat check.

Build and verify
-----------------
Installed editor wrapper:
  /home/dev/tools/unity/2017.4.40f1/unity2017
It supplies the recovered Linux library dependencies. A normal shell invocation:
  nice -n 10 /home/dev/tools/unity/2017.4.40f1/unity2017 \
    -batchmode -nographics -projectPath /absolute/path/to/project \
    -buildTarget Linux64 -executeMethod HeroCity2017Build.BatchDevelopmentBuild \
    -quit -logFile /absolute/path/to/development-build.log
For Windows x64 use -buildTarget Win64 in a separate project copy. Full builds
rebuild, load-check and install all target bundles before building a player.
Use HeroCity2017Build.BatchBuild for a full release build. After a successful full
bundle build for the active target, BatchDevelopmentPlayerOnly and
BatchReleasePlayerOnly rebuild players without restaging unchanged bundles.

Run one Unity editor per project. Do not edit Assets during a batch build. Keep
platform builds in separate project copies because StreamingAssets is specific
to the active platform. Runtime sessions that overlap builds use --snapshot-player.

Independent content verification (from this directory):
  python3 Tools/verify_built_content.py --target StandaloneLinux64 \
    --content Builds/StandaloneLinux64/Release/HeroCity2_Data/StreamingAssets \
    --report Verification/player-content-check.json
This checks every bundle SHA-256 against its successful native build report,
UnityFS format, zero external dependencies, exact names, catalog double-MD5 and
kilobyte sizes. A successful C# compilation or splash screen is insufficient.

Native Unity batch methods (use a distinct log for each):
  HeroCity2017Audit.RecheckAssets        recovered assets, GUIDs and components
  HeroCity2017SceneAudit.Run             prefabs, native graphs and enabled scenes
  HeroCity2017ShaderDiagnostics.AuditSourceShaders   native shader diagnostics
Portable protected-input/structure check:
  python3 Tools/verify_project.py --source-root /home/dev/codes/coh/coh2 \
    --require-complete
Recovery tools using UnityPy/PyYAML use /home/dev/tools/coh-migration-tools/bin/python.

Background testing and acceptance evidence
------------------------------------------
Migration/BACKGROUND-TESTING.txt describes private displays, cookies, caches,
audio capture, input discipline and safe log auditing. These tests never use the
user's desktop or speakers. Keep observing screenshots between gameplay actions.
Tools/audit_runtime_errors.py detects exceptions, custom errors, native upload
errors and all captured Unity Error/Assert/Exception severities without exposing
packet payloads. An error-free log also needs the observed gameplay checkpoint.

Recent focused results:
  Verification/native-battle-upload-regression-20261110.json
  Verification/role-timer-lifecycle-regression-20261110.json
  Verification/release-audio-regression-20261110.json
  Verification/network-pause-regression-20261109.json
  Verification/network-drop-recovery-20261110.json
  Verification/active-guide-enter-regression-20261110.json
Final focused results:
  Verification/final-artifacts-20261112.json
  Verification/final-graph-and-animation-fidelity-20261112.json
  Verification/siege-repaired-runtime-win64-20261112.json
  Verification/linux-completion-and-lighting-retest-20261112.json
  Verification/final-release-runtime-linux-20261112.json
  Verification/final-release-runtime-win64-20261112.json
  Verification/protected-input-and-structure-hierarchy-final-20261112.txt
The unchanged original client completed normal tutorial travel and a lit graveyard
battle with victory/rewards. Verification/original-wangling-reference-20261112.json
records that comparison. Its existing exceptions and hung shutdown are retained;
it is not a zero-error runtime baseline. Final migrated lighting was observed on
grassland, with seven-map binding and compiled-program coverage checked separately.
