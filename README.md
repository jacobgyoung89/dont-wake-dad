# Don't Wake Dad

First-person stealth comedy set in a suburban home around 2003. Windows PC via Steam is the target, with a free first-night demo. Two playable missions share the house. See [Just One More Level](MISSION_6A.md) for Night 02 controls, walkthrough, scoring and verification.

## Milestone 5B character review

Open [the character gallery](Review5B.html) and [read the validation record](CHARACTER_5B.md). The saved house contains Future AI > Dad > Second Shift. The rig and all 24 skin bindings must be present. No scene rebuild, Animator setup or import from an external package is required.

For fresh captures, enter normal Play Mode, stay at the main menu and choose Tools > Don't Wake Dad > Character review. The two capture commands end Play Mode on completion and write to Logs/5B. The development player accepts `-dadReview -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile DadReview.log`. Check DAD DONE True, exit status, state coverage, actual captures and the log for exceptions. This trial uses staged observation angles and player placement. Use the Checks menu for the independent input-driven regressions.

## Milestone 5A review

Open [the comparison viewer](Review5A.html) locally with Review/5A/Before and Review/5A/After alongside it. Use the arrows to change rooms and the slider to compare. See [house notes and test evidence](HOUSE_5A.md). The serialized scene already contains the art. No bake, generator run, package installation or pipeline changes are needed.

## Play the Windows build

Launch [Don't Wake Dad.exe](Builds/Milestone6A/Don't%20Wake%20Dad.exe) locally. Keep the entire Milestone6A build folder together. Choose Play, select a mission, then Begin Mission. No test flags are needed. The older Builds/Milestone4 folder contains the pre-stabilization player.

Run the Windows development player with `-nightBenchmark -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile timing.log` for six active samples. Search the log for NIGHT and verify the final result, movement distances, peak stair elevation and alert frames. The test exits automatically. Keep the machine idle during timing.

Development builds also support two earlier checks. Use `-dwdSmoke` for the stationary bedroom measurement. Use `-verifyMission` for a virtual-input run from the main menu through a quiet win and retry. The latter uses test preferences, writes captures to the player data directory and exits. Check Player.log for M4 DONE True and reject any run with unexpected errors, assertions or exceptions. Hidden windows may not render captures.

## Open the project

1. Install Unity **6000.7.1f1** through Unity Hub with Windows standalone support. Keep the pinned version.
2. Add the directory containing this README, Assets, Packages and ProjectSettings to Hub. In the original workspace this is the inner Don't Wake Dad directory.
3. Open the project and allow package restoration and import to finish. Keep manifest.json and packages-lock.json together. Check Window > General > Console for errors.
4. Open [Prototype_House](Assets/_Game/Scenes/Prototype_House.unity) from disk and press Play. Choose Play, select a mission, then Begin Mission. The child starts beside the bed.
5. The shared build list launches Prototype_House. The original SampleScene is retained and disabled.

### Checking the open scene

Use **Tools > Don't Wake Dad > Validate House** before Play if scripts or the scene changed externally. Unity can retain an older hierarchy in an open editor. Preserve unrelated unsaved edits separately, then reopen Assets/_Game/Scenes/Prototype_House.unity from the Project window. Avoid saving a stale hierarchy over the updated scene. The check reads the open scene and also runs before Play and during the player build. It never adds components or assigns mission props.

The Player needs its serialized Footing zones, MissionSession definition and Dad reference, NightSettings, MissionView backdrop and SnackKit object links. The milk carton art is its Dairy child. Do not add empty components to replace these links. Normal startup uses the existing scene with scene reload enabled and domain reload disabled.

### Rerunning stabilization checks

Open the saved house alone in Edit Mode, wait for compilation to finish, then choose **Tools > Don't Wake Dad > Checks**. Run one check at a time. Three startup cycles checks the live hierarchy first and then reopens the saved scene twice. Player and house and Noise and stealth are component regressions that reposition characters for individual scenarios. Packet input and return and Complete mission use virtual devices after the normal menu appears. The mission test performs the full route without teleportation or setting objectives. Leave the Game view focused during a run and avoid editing scripts.

Results go to Logs/Stabilization. Each completed editor check needs a final PASSED line. A scene validation error, assertion, exception, missing completion marker or interrupted run fails the check. Review the matching editor log if Unity exits unexpectedly. Screenshots come from the active game camera.

## Controls

| Input | Action |
| --- | --- |
| Mouse and WASD | Look and move |
| Hold Left Shift | Sprint until tired. Walk to recover. |
| Hold Left Ctrl or C | Crouch. Standing requires headroom. |
| E | Use, pick up, place, hide, pretend to sleep or leave cover |
| F | Open or close slowly, including the cookie wrapper |
| G | Pick up the cookie packet to reposition it |
| Tab | Show objectives and cleanup status |
| Q | Drop a held item where there is clearance |
| Escape | Pause, resume or back out |
| Enter | Play, begin, resume or leave settings |
| R / M | Retry / main menu from pause or results |
| Left click | Choose a menu button or adjust settings |
| F3 | Toggle stealth diagnostics in the editor or a development build |

Focus the Game view for mouse capture. Aim the dot at the object. A blocked panel waits for clearance and can be reversed. Move back if an item retracts near a wall. Carry one item at a time. The blue cookie package and cereal box are on the kitchen island, the cup on the dining table and the remote beside the couch.

Leave the bedroom, turn right around the stair guard and descend toward the front door. Turn right for the short route past the laundry or left for the longer route through the living and dining rooms. The exterior doors and windows are scenery. The kitchen refrigerator, upper cabinet and utensil drawer are the working appliance and storage examples.

## Operation Midnight Snack walkthrough

1. Start the mission, use F on the bedroom door and crouch on the stairs. Find the kitchen island.
2. Aim at the blue packet. Tap F and keep aiming for 1.25 seconds to pocket all six cookies. E is quicker and louder. Repeat to reseal. Leave the packet in place for cleanup.
3. Open the wall cabinet beside the fridge. Take the glass with E, close the cabinet and place the glass with E on a clear part of the island. Stay clear of overhanging shelves.
4. Open the fridge, take the marked carton and aim at the glass. Tap E and keep aiming until the pour finishes. Aim inside the open refrigerator and press E to return the carton. Close the door.
5. Take the full glass, return upstairs and press E on the quilt. The glass must be in hand. Before then the quilt is a hiding place. Escape pursuit first. Cleanup affects score but never blocks a win.

The order of cookie and milk preparation is flexible. If interrupted, aim again and retry. Pick a dropped glass back up and place it before pouring. See [scoring](GAME_DESIGN.md#night-01-scoring). Settings save locally on leaving the page. Fullscreen changes apply in the player.

## Try the stealth loop

Listen for snoring before opening the bedroom door carefully. The dark strips on steps 4, 10 and 14 and two loose boards downstairs mark creaks. Crouch across them or step around the worn side. Ordinary walking on distant floors is usually safe. Running, dropping the cup, closing the garage or bedroom door quickly, opening the fridge and handling cookies are riskier.

For an intentional disturbance, aim at the microwave and press E. Press again before four seconds elapse to cancel. Otherwise, leave the kitchen before the alarm. Dad stirs and sits up before getting out of bed. He visits the area he heard, searches, then returns to bed. Break sight around corners and keep moving quietly. If Dad watches you enter cover he can check that entrance.

Aim at the mattress or quilt beside the child's bed to pretend to sleep, or at the lower wooden frame to hide underneath. Step into the linen closet and face its shelves, walk behind the couch and face its back, or look at the dining table edge from beside it. Press E again to leave. While carrying an item, aim at a side face to avoid placing it on top.

## Editing the prototype

Edit [Operation Midnight Snack](Assets/_Game/ScriptableObjects/Operation%20Midnight%20Snack.asset) for the briefing, scoring and three objective labels. Keep the order cookies, pour, bed. Match the cookie label to the count. MissionSession owns the attempt and transitions, SnackKit handles the kitchen rules and MissionRun stores results. The Player contains the mission, input and UI references. NightWatch.png is original menu artwork. No music or separate audio downloads are needed.

The scene stores editable objects under Architecture, Furniture, Interactables, Lighting, Player, Future AI and Stealth zones. Keep the bedside marker and the route to the bedroom door clear. The 16 visual treads share a continuous ramp. Move worn treads and their trigger bounds with it.

Use ChildMotor on Player for camera height, speeds, endurance and mouse sensitivity. Keep the controller on Ignore Raycast so reach and headroom queries exclude it. Hand controls reach. HouseSounds and HouseCues provide temporary effects. HouseCues holds numbered Foley variants and mixer routes. Muting playback leaves gameplay noise intact.

Tune source strengths and transmission on Player > HouseNoise, creak cooldowns and surface zones on Footing, and detection and pursuit on Future AI > Dad > DadBrain. Select Dad during Play Mode to inspect the route and enable Show Gizmos for sight and target. Select Player to see the last noise radius. F3 shows the most recent raw and received values.

HouseRoute builds one small NavMesh from the house's BoxColliders at scene load. No manual bake is needed. Walkable slab names are listed in HouseRoute. Preserve or update them when remodeling. Add new passages to its panels list and mark structural plaster with SoundBarrier. Keep hiding viewpoints clear of colliders.

MovingPanel uses a unit-scale hinge parent, a centered box on its first leaf child and a signed opening angle. Nonzero drawer travel slides the front along local Z instead. CarryItem uses a centered box, an upright Rigidbody and noncolliding visual children. Keep the item root at unit scale. Edit the shared dining chair through its prefab.

## Configuration and local checks

- File > Build Profiles should show Windows x86-64. If another target is active, select Windows and switch platform. The active target is local to the editor.
- Under Edit > Project Settings check Player for Linear color space and Input System Package (New). The project uses Input System 6.7.0 and retains Assets/InputSystem_Actions.inputactions.
- Quality maps Standalone to PC and PC_RPAsset (URP 17.7.0). The quality override supplies the pipeline even with an empty Graphics default. Check the PC asset for render scale 1, MSAA off, 25 m shadow distance and two cascades. Profile again with the furnished house.
- Check Editor for Force Text and Version Control for Visible Meta Files. Navigation uses Unity's existing built-in AI module. No package upgrade or input backend change is required.
- If Unity was open during setup, return to the editor and use Assets > Refresh if needed. Reopen the project if settings appear stale. No mandatory restart is expected.

## Source layout

| Location | Contents |
| --- | --- |
| Assets/_Game/Scenes, Prefabs | Development scenes and reusable objects |
| Assets/_Game/Scripts | Core, Player, Interaction, AI, Stealth, Missions, Audio, UI and Environment |
| Assets/_Game/ScriptableObjects, Settings | Game data and project-owned configuration |
| Assets/_Game/Animations, Audio, Materials, Models, Textures, UI | Game presentation assets |
| Assets/ThirdParty | Licensed external assets |
| Assets/Settings, Scenes, TutorialInfo | Existing Unity template files |
| Packages, ProjectSettings | Dependency versions and shared project configuration |

## Development workflow

Read [AGENTS.md](AGENTS.md), [design](GAME_DESIGN.md), [roadmap](ROADMAP.md) and [change history](CHANGELOG.md) first. Work within the approved milestone. Keep source and .meta files together. Hidden .gitkeep files preserve empty directories in Git. Put local builds under Builds/. Review changes before committing. No repository initialization is required to open the project.

Run the current milestone checklist in the changelog, record failures and update the roadmap before requesting review. Do not start the next milestone without approval.


## Reviewing 5C

Open the saved Prototype_House and run Validate House before Play. Settings offers independent master, effects and music gains. The music channel currently plays temporary sound-design cues. Use the microwave to compare silent sleep, alert, investigation and pursuit. Try turning effects down during pause and listen again after resuming. An alarm still wakes Dad when the listener is muted.

See [mix, interaction changes and checks](AUDIO_5C.md) and the [voice session sheet](RECORDING_5C.md). Keep the authored AfterHours mixer and Foley folder with the scene. No runtime downloads are required.

## Night 02 and Milestone 6A

The 5D visual redesign is deferred. Play opens the selector within the existing illustrated interface. Finish Night 01 or use an existing successful save to unlock Just One More Level. [Walkthrough, controls and scoring](MISSION_6A.md). Aim at the CRT and use E for TV or play, F for console, V for volume, Q for TV off. A/D steer, Space fires or retries, E or Escape leaves play.

Run Tools > Don't Wake Dad > Checks > Orbit mission in Edit Mode with the saved house open. The Windows development build accepts -verifyOrbit for the equivalent input route and timing output in the player log. Use only isolated test preferences for these automated checks. An editor-only test entry on MissionSession is available during Play on the selection screen.
