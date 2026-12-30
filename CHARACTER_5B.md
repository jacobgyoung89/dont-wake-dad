# Dad · Milestone 5B review

[Character gallery](Review5B.html) · [14 full-size captures](Review/5B) · [Silent motion reel](Review/5B/Wake.avi)

## Production scene

The local Git checkpoint `checkpoint/approved-5a` points to approved commit `a75ca2feff90cff7353daaf049dd65dec4b60022`. Compare it with [Prototype_House](Assets/_Game/Scenes/Prototype_House.unity) to inspect the migration. One prefab instance was added to Dad’s child list. The prior 33 prototype renderers were disabled. The original pivots, their serialized links, sleep anchor, pillow, Dad, camera, gameplay components, routes and colliders were retained. No gameplay dependencies were created during validation.

Unity was in a paused Play session when work began. The first attempt to start authoring while the editor was returning to Edit Mode was rejected by the clean-scene check. The subsequent operation validated, saved, reopened and checked the house. The stronger preflight now checks for one active rig, the 24 bindings, skeleton root, renderer, material and mesh. Use the saved production scene. Do not run the one-time mesh authoring operation on it again.

## Character and animation

- [Second Shift](Assets/_Game/Prefabs/Second%20Shift.prefab) uses a single skinned mesh with 9,010 vertices, 15,340 triangles and at most two joint influences per vertex. [DadTailor](Assets/_Game/Editor/DadTailor.cs) contains the original cross-section, sweep, color, bind-pose and weight authoring source. [DadRig](Assets/_Game/Scripts/AI/DadRig.cs) maps hips, spine, chest, neck, head, shoulders, elbows, wrists, thighs, knees, ankles, eyes, brows and mouth.
- [One URP shader](Assets/_Game/Materials/SecondShift.shader) uses vertex colors and a filtered procedural plaid pattern. A cool rim and warm key model soft indoor lighting. There are no character texture downloads or real-time shadow maps. [AfterHours](Assets/_Game/Materials/AfterHours.shader) adds a small vertex-level contact shadow and a localized quilt height adjustment. Dad is lying on top of the quilt. No cloth simulation.
- [DadPose](Assets/_Game/Scripts/AI/DadPose.cs) is a custom procedural animation graph on a generic Unity skeleton. There is no imported Humanoid avatar, Mecanim clip library, root motion or gameplay animation event. The controller reads DadBrain, HouseRoute and their existing transforms. Distance advances the gait. A two-link solver positions knees and elbows. The display rig moves inward on the stairs, with foot heights derived from the 16 visual treads. The collision capsule and NavMesh ramp are unchanged.
- Breathing, small shifts, eyelids, eye opening, asymmetric brows, a head turn, sit-up, pivot and foot plant use the existing warnings and 2.15-second rise. Search adds a short hand-to-face gesture. The active panel supplies a moving target for a loose reach. Pursuit changes lean, swing, knee lift and stride. On return, the visual body reverses the stand and pivot over about 2.25 seconds. The AI resumes sleeping on its original schedule.
- On capture the original failure and statistics finalize immediately. Only the presentation continues with unscaled time. Dad turns toward the child and brings his hands to his hips. The camera looks up at him and the existing lawn subtitle precedes the Grounded page by up to 1.72 seconds. Ordinary pause freezes the pose. Restart and menu reload use the existing scene reload path.
- All new character art, procedural animation, shader work and tools were created in this project. Existing house art, game systems and the lawn line are reused. No third-party character, animation, music, voice, purchased pack, package or new licensing requirement. Spend was $0.

## Evidence and scope

The [review driver](Assets/_Game/Scripts/Tests/DadReview.cs) runs the actual saved mission and invokes the microwave action. It stages player positions for observation and pursuit, and briefly borrows the game camera during rendering for clear angles. It does not assign Dad’s state, move his NavMesh root, create mission props or substitute a test scene. The stills are rendered Unity Play Mode frames with the HUD. They include the same Dad returning to the bed, then waking again and catching the player. The silent reel joins selected portions of this diagnostic at 12 frames per second. Camera changes and time cuts separate the views.

The independent Checks menu runs the existing stabilization workflow. Its [local run index](Logs/5B/results.txt), editor logs and Windows players live on the development machine. The gallery is stored outside Unity’s ignored logs.


### Regression results

The pinned editor validated 83 project components and their required references. All five existing checks ended in PASSED. Three ordinary Play Mode startup/shutdown cycles found the menu before input. The player and house check exercised locomotion, stairs, doors and carried items. Stealth covered the alarm, investigation, detection, pursuit, broken line of sight, a blocked door, navigation recovery, feigned sleep, hiding, a witnessed cover entry, capture and return. Packet input and return passed. The complete mission test covered the briefing, pause, cleanup, scoring, failure, retry, menu and replay. Quiet completion scored 99/S with zero evidence, wakes or detections. The recovery win scored 66/B with one wake and one evidence item.

The Windows x64 development build succeeded with zero build errors. Its independent `-verifyMission` run returned 0 and M4 DONE True with 99/S and clean retry. Full alarm recovery, failure and menu return also ran in the editor. No unexpected runtime exceptions were recorded in the accepted checks. [Standalone mission log](Logs/5B/mission.log) · [Editor checks](Logs/Stabilization).

### Visible-character benchmark

Windows 11, Intel Core i5-8350U, Intel UHD Graphics 620, 8050 MB RAM, D3D11, PC quality, 1280 × 720. [First run](Logs/5B/timing.log) · [Second run](Logs/5B/repeat.log) · [Captured render targets](Logs/5B/Timing).

The Windows development player ran real AI and navigation with the editor open. The diagnostic submits a URP render request per tick to an offscreen target. It counts elapsed frame intervals when Dad’s head is in the camera viewport with a clear line of sight or a hit on his own capsule. PNG readbacks are excluded from the measured intervals. The walking bucket includes investigation and return routes. The search bucket includes movement within the search. Pursuit is a short sample because capture ends it. These figures measure the whole running scene under observation. They do not isolate animation cost or include ordinary foreground window presentation.

| Run | State | Frames | FPS | Mean ms | Median ms | P95 ms | P99 ms | Worst ms |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | Sleeping | 433 | 53.50 | 18.69 | 16.67 | 17.33 | 19.96 | 864.07 |
| 1 | Walking | 1434 | 57.85 | 17.29 | 16.74 | 20.94 | 33.81 | 178.33 |
| 1 | Searching | 353 | 58.78 | 17.01 | 16.70 | 19.62 | 26.43 | 54.99 |
| 1 | Pursuing | 83 | 59.92 | 16.69 | 16.72 | 17.86 | 18.33 | 18.33 |
| 2 | Sleeping | 265 | 27.76 | 36.02 | 21.98 | 48.36 | 69.89 | 2831.59 |
| 2 | Walking | 977 | 37.04 | 27.00 | 21.54 | 52.87 | 130.53 | 393.17 |
| 2 | Searching | 226 | 37.84 | 26.43 | 20.67 | 54.38 | 99.43 | 181.13 |
| 2 | Pursuing | 55 | 27.74 | 36.05 | 21.50 | 104.55 | 327.13 | 327.13 |
| 3 | Sleeping | 292 | 32.10 | 31.15 | 18.70 | 39.63 | 93.03 | 2551.19 |
| 3 | Walking | 962 | 37.61 | 26.59 | 21.22 | 49.12 | 99.89 | 352.96 |
| 3 | Searching | 291 | 49.08 | 20.37 | 18.59 | 31.74 | 47.31 | 93.81 |
| 3 | Pursuing | 60 | 41.80 | 23.93 | 19.99 | 44.42 | 69.88 | 69.88 |

[Third run](Logs/5B/monitored.log) · [System counters](Logs/5B/system.csv)

**Performance remains open.** The initial sleep interval included a stall in every run, reaching 2.83 seconds in run 2. The first route came closest to 60 FPS. The other two measured about 37 FPS walking. Run 3 sampled machine-wide CPU use every 1.5 seconds, with a median of 87% and peak of 100% after counter initialization. Median available memory was 1,138 MB, median reported disk busy time was 1% and the player working set peaked at 426 MB. High total CPU utilization coincided with lower throughput. These counters cannot separate editor load, player CPU time, GPU work, first-use costs or background activity. The results do not establish a sustainable 60 FPS or attribute the difference from 5A to the skin. The next diagnostic should be an isolated foreground run with the editor closed and a profiler trace covering the first render and a full pursuit.

## Manual review and limitations

1. Open Assets/_Game/Scenes/Prototype_House.unity in Unity 6000.7.1f1. Run Tools > Don't Wake Dad > Validate House. No manual binding or baking is required.
2. Enter Play Mode and start Operation Midnight Snack. Observe Dad’s pillow and feet from the bedroom door. Interrupt a warning by staying quiet. Make noise again, check that he wakes and follows the route, then wait out a search in hiding.
3. Watch his feet from both landings, door clearance and direction changes. Pause and resume. Get caught, let the lawn line finish and verify the Grounded screen. Retry and return to the menu. Run the Windows player interactively as well.
4. Tune stride, lift, settling duration and scanning angle on DadPose. Avoid changing the child’s eye height or Dad’s collider to adjust the animation.

This is a stylized small-team rig. Joint bends and shirt intersections can show at extreme angles. There is no finger rig, explicit lipsync, cloth simulation, precise handle grip or locked foot contact during sharp turns. The face uses separate sculpted features and bone controls. The hand may stop short because the door starts opening beyond arm’s length. The discrete stair solver can slip or hover briefly at transitions. Hair, hands, the transition onto the mattress and the short caught framing deserve manual review in motion. Curtain intersections, repeated outdoor views and the house’s baked material response remain for final polish.

No purchase is necessary to evaluate this pass. If hand-authored motion is needed, prioritize a compatible stylized middle-aged male rig with facial blendshapes and a coordinated bed-exit, stair, walk and run animation set. Retarget and check its contact points against this room before replacing the procedural solver. Milestone 5C has not started.
