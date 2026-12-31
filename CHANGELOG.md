# Changelog

## 2026-12-29 · Milestone 5B · Second Shift

- Checkpointed approved 5A. Added a reusable 24-joint skin, editor mesh authoring source and one URP character material with original procedural plaid. Disabled 33 prototype renderers. Preserved their transforms and DadPose links.
- Added a procedural pose solver, distance-driven gait, arm and leg IK, eyes, brows, mouth controls and a timed hands-on-hips reprimand. DadBrain exposes read-only timing and eye references. HouseRoute exposes the moving panel being operated. The mission still records the loss on the original frame.
- Added local contact shading and a small adjustment to Dad’s quilt. Extended house preflight to validate the skin. Added [Play Mode evidence](Review5B.html) and [review and test notes](CHARACTER_5B.md). No paid content or voice changes.

## 2026-12-29 · Milestone 5A · House art review

- Preserved the approved M4 project in Pre-5A.zip and inventoried gameplay objects before authoring. Reopened and validated the saved production scene.
- Added original procedural surface art, household graphics, custom mesh batches, an amber outlet prefab, a glass shader and a creamier milk finish. Added static contact shading and localized warm and cool vertex lighting.
- Added the opt-in HouseBenchmark development diagnostic, a local comparison viewer and [review notes](HOUSE_5A.md). No changes to Dad, mission rules or runtime validation. Awaiting owner review.

## 2026-12-29 · Milestone 4 stabilization · Editor startup

The original 111 checks covered an isolated copy. NightChecks.Run could also set up and save a scene if the glass was absent. The copy already contained the links on the final run. Its virtual input test checked its own assertions, did not reject every Unity exception and exited the editor without exercising repeated shutdown. That result did not verify the previously open house.

The live editor log records the earlier ChildMotor.Tick failure, then automatic creation of SnackKit, MissionView and MissionSession for PrototypeHUD at lines 112953–112955, followed by the three initialization errors. The open hierarchy was older than the imported scripts. An explicit scene reopen appears at line 122745. See Logs/Stabilization/diagnosis.txt. Domain reload is disabled and scene reload enabled. Reload on Play can restore the open hierarchy, including stale components.

- MissionSession.Awake dereferenced the unassigned mission before it could create Run or cache HouseNoise. OnDisable then tried to unsubscribe from the uncached bus. Validate the definition, objectives, Dad and sibling components before starting, only detach subscribed handlers and clear pending retries between Play sessions.
- Removed the HUD requirement that created a blank mission and its dependent views. The real Player already has the definition, Dad and backdrop. SnackKit now validates the packet, glass, carton, panels, refrigerator, fill, stream, seal, loose props and Dairy hierarchy before using the label.
- ChildMotor.Tick called Travel on a missing Footing. This predates the mission fault. Require a configured Footing at initialization and validate both zone lists before Play. Do not generate an empty replacement.
- The saved house already contained the complete links. Its scene hash remained 3225939465823A8AFDA5C63F4961E235A22D0F7BE575461405E97B8CE2EB4669. The four chair instances resolve to Windsor Chair. No scene or prefab regeneration was needed. HouseValidation examines the loaded scene for missing scripts, broken prefabs, inactive gameplay scripts, missing dependencies and object links. Optional generated audio overrides can remain empty.
- During stabilization the editor stalled on a repeat route, and an interrupted test exposed a lost InputSettings object. The replacement runner preserves the settings object and restores the changed modes. Recompilation during another attempt invalidated readonly sound caches. Kept these arrays across reload and made interrupted checks fail. These earlier attempts are excluded from the passes below.

### Verified in the actual project

The new editor checks require the normal menu before adding input drivers, reject unexpected errors, exceptions and assertions, and wait for Edit Mode before declaring success. They do not repair or generate a scene. The component checks reconstruct the older regression cases from retained test code and records, adapting packet handling and restart to the current controls. They use isolated positions and direct component calls. The two virtual-input routes walk the house without teleporting. See README for the Tools menu.

| Final check | Result in Logs/Stabilization |
| --- | --- |
| Actual open scene, then reopen twice | startup.txt · three menu and shutdown cycles, 82 gameplay components validated |
| Movement, collision, handling, doors and restart | motor.txt · 87 passed |
| Hearing, navigation, hiding, detection and capture | stealth.txt · 71 passed |
| Virtual packet pickup, placement and return | packet.txt · 24 passed |
| Virtual mission, including menu, F3, pause, S 99, B 66, Grounded, retry and menu return | mission.txt · 114 passed |
| Windows x64 development | build.txt · succeeded with zero errors. Normal launch displayed the menu, then Quit. Player.log checked. Separate opt-in replay passed 51 checks including S 99 and retry. See Standalone.log and Windows.txt. |

Zero unexpected runtime exceptions in these final runs. Game screenshots in Logs/Stabilization came from the actual editor camera. The hidden executable replay returned black image buffers, so its completion evidence is the player log. The editor had long pauses during compilation and some transitions under memory pressure. Earlier Console entries may remain visible. Clear the Console before a fresh manual check. The prior milestone sections below are historical, including their staging instructions. Do not run NightChecks to prepare the house.


## 2026-12-29 · Milestone 4 · Operation Midnight Snack

### Playable mission

- Added a start menu, brief, contextual prompts, short objective reminders, pause, local settings, results, retry and return to menu in Prototype_House. The menu and results share original NightWatch artwork. Briefing radio, glass, pour, success crunch and failure sounds are generated locally. No music, third-party assets or package changes.
- The cookie packet gives six cookies in one action. The glass and carton use the existing hand. Cleanup is optional. See the README for a complete route and GAME_DESIGN for scoring. Reaching bed early remains a bluff.
- Added MissionDefinition, MissionRun, MissionSession, SnackKit, MissionView, NightSettings and PerformanceSmoke. Added the Operation Midnight Snack asset under ScriptableObjects. Updated PrototypeHUD, Hand, CarryItem, MovingPanel, ChildMotor, HouseNoise, HouseCues and DadBrain. Existing navigation and hiding rules remain in use.
- Only Night 01 is wired. The definition holds shared text and balance. SnackKit and the bed completion check implement this night's rules. Future nights need their own gameplay rules. Milestone 5 awaits approval.

### Verification

Unity 6000.7.1f1, isolated project copy, D3D11 Play Mode. The published scene and owned assets matched the tested files by hash. No duplicate asset GUIDs, C# errors or runtime exceptions in the final run. See Logs/Milestone4/final.txt for 111 passing assertions including route waypoints. Screenshots are 1280×720 camera captures from Play Mode. The virtual keyboard and mouse drove the player all the way through each mission. No teleporting, injected alarm events or forced objective flags.

| Attempt | Observed result |
| --- | --- |
| Quiet | 63.48 game seconds, 407.544 noise, no wakes, detections or traces. Sealed and reopened the packet without getting extra cookies. All three objectives, S 99. |
| Recovery | Quick wrapper and microwave alarm. Hid under the dining table, waited for Dad to return, finished with the open packet. 100.28 game seconds, 728.5 noise, one wake, no detection, one trace, B 66. |
| Exposed at microwave | One detection, no escape, F Grounded. Returned to menu and began again. |

The final run used a fixed simulation step of 40 ms. The first variable-step run took 55.34 game seconds on a known route and scored 100 without the extra packet check. These are scripted game times. They do not measure first-time pacing or rendering performance. An intermediate run used mismatched wait and simulation clocks, so use final.txt for timings.

Verified settings navigation and sensitivity save, pause freeze, early bedtime, retries, best retention across scene reloads, and rejection of a worse score. Isolated scoring checks covered rank boundaries, capped deductions and a simulated pursuit escape. The alarm recovery avoided detection entirely. No claim of a fresh run of every Milestone 2–3 component test.

To repeat in a disposable copy named M4Stage, copy Assets, Packages and ProjectSettings. Copy Logs/Milestone4/MissionTrial.cs.txt to Assets/MissionTrial.cs and NightChecks.cs.txt to Assets/Editor/NightChecks.cs in that copy. Use the pinned editor with `-batchmode -force-d3d11 -projectPath "<path to M4Stage>" -executeMethod NightChecks.Run -buildTarget Win64 -logFile "<absolute log path>"`. The runner exits itself. It uses the DWD.test preference prefix. The helper files stay outside the game's Assets folder.

### Windows development player

Built Windows x86-64 with zero errors, 180,767,658 bytes reported by Unity. The hidden D3D11 window ran at 1280×720 on an Intel Core i5-8350U with UHD Graphics 620 using PC quality. After a three-second gameplay warmup, the stationary bedroom view produced 719 frames in 12.00 seconds, mean 59.9 FPS and 95th percentile frame interval 17.14 ms. VSync was disabled. See Logs/Milestone4/Windows.log. A visible window, full mission, real input latency and other hardware remain unmeasured.

### Manual checklist

1. Give the Windows build to a first-time player without the walkthrough. Time the attempt against 5–10 minutes. Record trouble identifying the cabinet, finding a clear pour surface, returning the carton or carrying the glass to bed.
2. Check cursor lock, Alt-Tab, different aspect ratios, windowed/fullscreen switching and all settings across a relaunch. Verify the best score and faster tie persist after closing the player.
3. Compare quick and careful wrapper sounds on headphones and speakers. Check the alarm, footsteps, glass drop, Dad's voice cues and ability to recover by ear. Judge comfort, humor, danger and legibility.
4. Try milk first, dropping and retrieving the glass, obstructing the refrigerator shelf, abandoning a pour, hiding while carrying, getting caught after pouring and retrying from pause. Repeat the earlier milestone movement and stealth checklist.
5. Profile the kitchen, a pursuit on both floors and repeated scene loads in a visible player on target hardware. The bedroom smoke sample cannot establish worst-case performance.

## 2026-12-29 · Milestone 3 · Dad AI and Noise-Based Stealth

### Implemented

- Extended Prototype_House in place, keeping its GUID and build configuration. Added an original jointed placeholder with pajamas, slippers and a moustache, three materials and simple sleep, sit, walk and search poses. Moved the sofa and coffee table to provide cover. Added space under the child's bed.
- Added HouseNoise, Footing, SoundBarrier, HouseCues and MicrowaveTimer. Events retain position, source, time, strength, category and duration. Surface, speed, creaks, panels, crinkling, impacts and the timer feed the same event stream. Sound playback and awareness respond separately.
- Added DadBrain, DadPose and HouseRoute. Unity's existing AI module builds navigation from the room colliders at scene load. Dad checks doors along the route and uses remembered noise and sight positions. Nine states cover sleep through capture. No package or editor upgrade.
- Added HidingSpot and extended ChildMotor, Hand, MovingPanel, CarryItem, HouseSounds and PrototypeHUD. Preserved HouseAction as the shared interaction base. Added five concealment options, temporary spatial sounds, subtitles, optional F3 diagnostics, a caught message and R to restart.
- Updated README.md, GAME_DESIGN.md and ROADMAP.md. No mission objectives, scoring, new maps or final character assets.

### Validation method

Final graphics run passed all 97 checkpoints, comprising 72 component and scenario checks and 25 virtual-input checkpoints. The Windows editor exited with code 0. No C# compilation errors or gameplay exceptions appeared. Unity reported an unavailable licensing token during startup and then resolved entitlements successfully.

Used a separate Windows Unity 6000.7.1f1 project with Direct3D 11, the shared package versions and the same house assets. Verified delivered files against the validation copy. Local Play Mode observer-camera captures and the check summary are in Logs/Milestone3. These are in-engine views taken with a temporary camera, without the HUD.

- Scenario tests repositioned actors and invoked components for controlled checks. They covered sound loss and cooldowns, gait, creaks, timer start and cancellation, door and impact sources, five hiding interactions, a blocked exit, furniture occlusion, exposure, pursuit, escape, a witnessed entry, capture and reset.
- The alarm scenario used the actual microwave interaction and AI updates. Dad opened his own door, walked downstairs, searched near the microwave and returned to sleep while the player was concealed upstairs. Separate route checks covered the living room, an unreachable destination and a blocked doorway that reopened.
- A virtual keyboard and mouse exercised the real Input System and gameplay Update methods in a fresh attempt. The driver supplied input frames to the batch Game view. It walked from spawn to the kitchen and back, used the door carefully, crouched on stairs, picked up and placed cookies, pretended to sleep, left bed, toggled F3 and paused and resumed. No actor warps during this trip.
- Fixed a NavMeshPath initialization error and a search turn that could interrupt sight confirmation. Separated the alarm and sprint tests so preceding noise cannot change the initial awareness. Test-only input routing and scene setup utilities are excluded from the game.

### Owner playtest checklist

- [ ] Reload the scene from disk and press Play. Listen for snoring, locate the marked treads and try a quiet trip without F3.
- [ ] Compare walking, crouching and sprinting on carpet, wood, tile, concrete and stairs. Check that the cues are distinct on headphones and speakers.
- [ ] Try E and F on the bedroom and garage doors, drop the cup and try the microwave. Check whether snoring stops and the warnings leave enough time to react.
- [ ] Hide unseen, then enter the same spot in view. Try the closet shelves, sofa back, table edge, lower bed frame and quilt. Check view comfort and exit clearance.
- [ ] Break sight during pursuit. Let Dad return to bed. Get caught, press R and check that doors, props and awareness reset.
- [ ] Verify F3, captions, mouse capture and menu clicks. Check Console and profile representative Windows hardware before committing final tuning.

The sounds and poses are temporary. The acoustic model uses direct obstacle checks and limited transmission penalties. Navigation is calculated from the fixed layout, with runtime checks for panels. Review any future furniture changes in Play Mode. Approval is required before Milestone 4.

## 2026-12-29 · Milestone 2 · Core Player and House Prototype

### Implemented

- Populated Prototype_House in place and made it the enabled starting scene. Kept SampleScene disabled in the shared build list. Preserved the scene GUID, template, package versions and PC quality settings.
- Added a two-storey 10 × 9.6 m house with an attached garage, connected rooms, two downstairs approaches, linen storage, a bedside Dad marker and 16 visible stair treads over a ramp. Added temporary furniture, a reusable dining chair, 18 URP materials, warm lights and cool window lighting.
- Added ChildMotor, Hand, HouseAction, MovingPanel, CarryItem, HouseSounds and PrototypeHUD. The controller uses a 1.28 m eye height, limited sprint, crouch and a headroom check. One carried item can be dropped or placed. Eight interior doors and three kitchen panels share normal and careful operation.
- Added original temporary sound effects, a reticle, interaction prompts and Escape pause with Resume and Restart. No AI, noise detection, missions or hiding mechanics.

### Verification

Unity 6000.7.1f1 compiled the runtime scripts. The final graphics-enabled Windows editor run exited successfully with 76 passing checks and no C# errors, exceptions or failed checks. The isolated harness drove controller and interaction methods in Play Mode. Scene, script, material, prefab and metadata files matched the delivered copies by hash. The harness and builder were temporary and are excluded from the game.

- Verified spawn and look, movement and sprint exhaustion, stairs in both directions, room entrances, both kitchen approaches, wall occlusion, headroom, door obstruction and reversals of panel state.
- Verified the cookie pickup, placement and drop sequence, pickup and release of the other three objects, careful and normal operation, kitchen panels, prompt state, pause, resume, restart and a second return trip.
- Tightened sprint braking after measuring overshoot. Corrected a test waypoint that ran into the stair enclosure. Early batch runs logged an editor search indexing exception. Starting Play Mode after editor initialization resolved it in both graphics runs.
- Reviewed camera renders of the bedroom, stairwell and kitchen and reduced window glare and warm light intensity. Local captures and a check summary are in Logs/Milestone2, outside version control.

### Owner playtest checklist

- [ ] Refresh assets if necessary, reopen Prototype_House from disk, press Play and focus the Game view. Check Console and confirm the cursor locks.
- [ ] Check mouse sensitivity and eye height. Walk and sprint both routes, listen for footstep changes, and crouch under the kitchen island. Release crouch under it and confirm standing waits until clear.
- [ ] Try E and F on the bedroom door from both sides. Block a swing and reverse it. Check the refrigerator, upper cabinet and drawer.
- [ ] Check the reticle and prompt wording. Carry a single object against a wall, drop with Q and place with E. Check stability and cue levels.
- [ ] Review visibility, camera clipping and comfort. Click Resume and Restart, then repeat the trip. Confirm a clean Console.

Physical input, rendered menu clicks, audio balance, full-house visual review and standalone performance remain manual. The panel fronts, furnishings, blue window panes and sounds are prototype representations. Milestone 3 requires owner approval.

## 2026-12-29 · Milestone 1 · Project Foundation

### Added

- Created Assets/_Game with 11 asset categories and nine script categories, plus Assets/ThirdParty. Added folder metadata and hidden Git placeholders.
- Created Assets/_Game/Scenes/Prototype_House.unity with only Unity scene settings and an empty root list. Preserved the template scene and build list.
- Added AGENTS.md, GAME_DESIGN.md, ROADMAP.md, README.md, this changelog and Unity Git exclusions.

### Configuration

- Retained Unity 6000.7.1f1, URP 17.7.0 via the PC quality override, Linear color, Input System 6.7.0, Windows standalone, visible metadata and Force Text.
- Reduced PC_RPAsset directional shadow distance from 50 to 25 metres and cascades from four to two. This is an indoor starting point. Check visible transitions and frame cost after the house exists.
- Left package versions and input actions intact. AI Navigation is deferred until pathfinding is needed. No runtime systems or art were added.

### Reproduction checklist

- [ ] Open the pinned editor and let imports finish. Check Console for compilation errors.
- [ ] Open Prototype_House directly and confirm zero root objects. Confirm SampleScene is still available.
- [ ] Check the Windows profile, PC pipeline, shadow settings, color, input and serialization as described in README.md.
- [ ] Check .meta pairs and unique GUIDs. Confirm Git excludes generated output and retains assets, packages and settings.

### Verification record

Folder metadata and GUID checks passed for all 22 new folders. A temporary Git repository confirmed representative cache, build and local IDE paths are ignored while scene, metadata, placeholder, package and settings paths remain eligible for tracking.


Both project assemblies compiled with Unity's bundled compiler. An isolated copy of Assets, Packages and ProjectSettings passed a clean Unity 6000.7.1f1 batch import and script build. A temporary editor check opened Prototype_House and reported zero roots, StandaloneWindows64, PC_RPAsset, Linear and ForceText. Unity exited with code 0. The check was confined to the copy because the original editor session held the project lock.

Unity logged an unavailable licensing token during startup and subsequently resolved entitlements. Package Manager reported missing built-in package fingerprint files, disabling change detection for those modules. Package resolution succeeded. If import problems recur, check the installation of the same editor version in Hub. No Windows executable or performance test was required for this milestone.

Milestone 1 complete. Awaiting approval for Milestone 2.

## Milestone 5C · audio and interactions

- Routed the house through a scene-local pool with surface variants, attenuated slippers, bed reactions, household contacts, appliance ambience and independent settings.
- Added 23 contextual subtitle takes, voice slots, state-driven temporary cues and result accents.
- Eased panel movement, pickups and carton tilt. Animated the packet seam and added timer, bulb, bedding and careful-action feedback.
- Extended the saved-scene checks, settings regression and Dad timing probe. See [review notes](AUDIO_5C.md) for test coverage and provisional audio.

## Milestone 6A • Just One More Level

- Preserved approved 5C on local checkpoint/approved-5c. Deferred 5D visual work by owner request. Functional menu changes are part of 6A.
- Added selection, legacy win recognition, independent records and selected-night retry.
- Added a recoverable arcade round, real-time TV noise, revised living room interactions, reaction subtitles and electronics evidence.
- Extended saved-scene validation and virtual input tests. See [6A report](MISSION_6A.md) for results and limitations.
