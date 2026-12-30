# House preservation record

The gallery and its matched images are included in Git. Links under Logs and Builds and the recovery archive refer to local validation artifacts on the development machine.

The checkpoint [Pre-5A.zip](Pre-5A.zip) contains the M4 Assets, Packages, ProjectSettings and project notes. Original Prototype_House.unity SHA-256 was 3225939465823A8AFDA5C63F4961E235A22D0F7BE575461405E97B8CE2EB4669. Extract to a separate project directory to compare or recover. Do not overlay it on an open editor.

## Ownership before dressing

[Hierarchy and component inventory](Logs/5A/map.txt) lists local transforms, source finishes and component types. B means a BoxCollider. [Original component hashes](Logs/5A/baseline.txt) are keyed by Unity local file ID. The production scene is Assets/_Game/Scenes/Prototype_House.unity.

| Owner | Keep intact |
| --- | --- |
| MissionSession, MissionView, player | Menu, briefing, child motor, eyes, hand, camera, audio, mission outcomes and restart |
| SnackKit | Packet at (2.91, 1.083, 6.27) with Opened seam, glass at (3.235, 1.52, 9.214) with Milk level, carton at (4.87, 1.063, 8.969) with Dairy pivot and label transform, Pour, bed, evidence and placements |
| MovingPanel | Child and parent bedroom doors, guest, bathrooms, laundry, garage and linen doors. Kitchen wall cabinet, drawer and fridge each retain their hinge or slider, leaf and collider |
| Architecture, Furniture | Static boxes used by the house route graph. Keep all room openings, window barriers, partitions and SoundBarrier components. The staircase has a continuous traversal collider and a run of 16 separate visual treads |
| Stealth zones | Loose boards at x/z 3.4/3.71 and 7.7/5.41, worn treads at z 2.741, 4.353 and 5.428, surface triggers, couch recess, bed underside and sleep view, linen shelves and table underside |
| Future AI | Dad body, pillow, pose, getting up, hearing, pursuit, navigation, vision and return. Leave the character and its transforms alone |

The dressing pass uses visual children and grouped meshes without physics components. A hinged prop follows its own panel parent. Carton art follows Dairy so pouring can still rotate it. Original action objects remain the targets. The production validation hooks are the authority on the scene contract. Never satisfy a missing reference by manufacturing a replacement at runtime.

## Appearance and costs

[Compare 21 paired views and 3 additional angles](Review5A.html). The [before](Review/5A/Before) and [after](Review/5A/After) images are actual Unity Play Mode captures with the mission active, time stopped, HUD hidden and the existing player camera directed to [recorded eye-height poses](Logs/5A/views.txt). They are 1440 × 810. They do not establish frame rate. [Cookies](Logs/Stabilization/Cookies.png), [cabinet](Logs/Stabilization/Glass.png), [fridge](Logs/Stabilization/Fridge.png) and [pouring](Logs/Stabilization/Pour.png) show the HUD under virtual player input.

The [two-room checkpoint](Logs/5A/Checkpoint) preceded the rest of the house. The first preview exposed a reversed poster, a detached hood and weak grounding. The second showed legible packaging and clock, more convincing wood profiles and bedding, better floor shadows and a connected hood. It took 30.36 ms per frame for 35 paused kitchen frames in this editor session. After extending the pass, the same short editor check measured 31.62 ms. Editor overhead, asset import, capture target, paused simulation and the small sample limit this comparison.

| Area | Changes |
| --- | --- |
| Child | Plaid, rumpled quilt, shaped pillow, turned accents, stars, curtains, clock, lamps, rocket, corkboard, school bag and Saturn rug |
| Kitchen | Framed panels on the operational leaves, chrome faucet, cabinet lighting, appliance controls, range hood and coils, dishware, breakfast appliances, fruit, fridge calendar and magnets. Printed packet, cereal and carton, translucent tumbler with fluted edge and ivory liquid |
| Living and dining | Upholstery, cushions, floor lamp, dark CRT face, media storage, console, controllers, magazine and toy. Chair pads and spindles, runner, pendant, turned table legs and flowers |
| Hall, stairs and parents | Shaped balusters and rails, photographs, plug lights and darker treads. Parent room lamps, slippers, glasses, bed details, clock and personal items |
| Other spaces | Tub curtain, framed mirrors, toiletries, folded laundry, linen piles, spare-room textiles, storage, tools, bike, coat rail, front door trim and non-playable night views |

### Assets and rendering

- The 2048² [atlas](Assets/_Game/Textures/AfterHours.png) contains 16 procedural tiles. Oak, stain, hardwood, painted plaster, wallpaper, tile, carpet, bedding and upholstery use tinted regions. Paper graphics, cardboard, appliance enamel, plastic and metallic trim share this material and vary by vertex parameters. Two additional materials serve the glass and milk. See [surface shader](Assets/_Game/Materials/AfterHours.shader) and [glass shader](Assets/_Game/Materials/Tumbler.shader).
- The mesh pass generated 46 mesh assets, approximately 31.7 MiB of serialized source data and 317,732 vertices before outlet instancing. Grouping by furniture area or moving parent limits draw submissions. The Amber outlet prefab reuses geometry. The existing Windsor Chair instances remain. There are no new physics bodies, collision meshes or per-frame dressing scripts.
- Warm local sources, blue spill, directional shading and short collision rays for occlusion are baked into vertex colors in the editor. The shader adds grazing highlights, a small derivative-based normal perturbation and a gloss response. Static shading stays on the art as it moves. Existing live URP lights continue lighting Dad and standard lit surfaces. Unity added its additional-light metadata to the existing 21 lights. No extra real-time lights, camera effects, probes or heavier shadow settings were enabled. No Unity version or package change.
- Original geometry, drawings and fictional product art were generated for this project. The [atlas source](Review/5A/Prints.cs) rasterizes lettering using locally installed Windows fonts. No font files, downloaded artwork, commercial brand assets or outside packages are included. Existing Unity and project assets retain their existing licensing. New purchases cost $0.
- [Comparison script](Logs/5A/compare.py) found zero original objects missing. All original gameplay component records, colliders, lights, camera, original prefab instances, and local transform poses matched the archive. Added objects include URP light data, render children and four instances of the new prefab. The former carton text component remains on the pivot for SnackKit. Its old text is empty so the printed label is visible.

## Editor validation

The existing validation code checked the open production scene, its 82 gameplay components and required links, and checked again after save and reopen. All five checks in [the run index](Logs/5A/results.txt) passed. Logs below include the test assertions.

- [Three clean cycles](Logs/Stabilization/startup.txt) observed the menu before input and returned to Edit Mode each time.
- [Player and house](Logs/Stabilization/motor.txt) exercised walking, sprint, crouch, stairs, doors, cabinets, pickup and release.
- [Noise and stealth](Logs/Stabilization/stealth.txt) covered microwave stimulus, hearing, getting up, investigation, navigation recovery, line of sight, pursuit, witnessed cover, hiding, feigned sleep and return to bed.
- [Packet and return](Logs/Stabilization/packet.txt) checked the handling path. [Complete mission](Logs/Stabilization/mission.txt) covered settings, briefing, pause, premature sleep, six cookies, reopening, pouring, returning items, cleanup, scoring, retry, alarm, hiding under the table, recovery, capture, menu and replay. The quiet run earned 99/S with no evidence, wakes or detections. The recovery run earned 66/B with one wake and one evidence item.

## Review limitations

Artwork repeats, especially the family illustration and skyline. Windows have no parallax, mirrors use a tinted highlight, and the CRT is off. Timber, towels, small props, room corners and some secondary walls remain stylized or sparse. The clock is a fixed printed display. Cookies are illustrated on the wrapper, with the original seam and inventory logic. The pour retains its simple stream shape. There is no new physical simulation. Vertex lighting can show seams and remains fixed on carried or opening objects. Some decorative details extend beyond collision bounds. The reusable outlet, stair clearance, bedding, cloth silhouettes, close-up glass and moving doors warrant a hands-on check. Dad remains the M4 character by design. If higher fidelity is needed, prioritize a cohesive low-poly, URP-ready domestic upholstery and appliance pack with authored fabric normals and several textile variants. No purchase is necessary for this review.

## Windows development player

[Milestone5A player](Builds/Milestone5A/Don't%20Wake%20Dad.exe) · Unity 6000.7.1f1, StandaloneWindows64 development build, 202,965,401 bytes reported, zero build errors. [Standalone mission](Logs/5A/mission.log) returned exit code 0, M4 DONE True. Quiet completion scored 99/S, with clean retry and best retained. The more extensive alternate win, capture and replay routes ran in the editor. **Unexpected runtime exceptions recorded in validation and accepted player runs — 0.**

### Active gameplay timing

Windows 11, Intel Core i5-8350U, Intel UHD Graphics 620, 8050 MB system memory reported by Unity, D3D11, PC preset, 1280 × 720. [Raw intervals summary](Logs/5A/timing.log) and [rendered sample images](Logs/5A/Timing).

| Area | Frames | FPS | Mean ms | Median ms | P95 ms | P99 ms | Worst ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Child bedroom | 299 | 59.68 | 16.76 | 16.72 | 17.98 | 22.70 | 29.24 |
| Upstairs hall | 299 | 59.77 | 16.73 | 16.76 | 18.29 | 19.15 | 21.28 |
| Kitchen | 290 | 57.97 | 17.25 | 16.73 | 21.46 | 28.06 | 45.32 |
| Living | 300 | 59.82 | 16.72 | 16.74 | 17.98 | 19.06 | 20.85 |
| Stairs | 298 | 59.58 | 16.78 | 16.70 | 17.71 | 18.71 | 29.87 |
| Dad investigating | 188 | 60.07 | 16.65 | 16.68 | 18.21 | 20.42 | 21.96 |

The [development diagnostic](Assets/_Game/Scripts/Tests/HouseBenchmark.cs) uses real elapsed time, the production scene and virtual keyboard and mouse events. It stages the character between samples, then walks and turns with normal simulation for about five seconds per location. The stair sample reached 2.82 m and returned. The last interval ran for 3.13 seconds with 187 alert frames and one transition to Searching. This measures the cost of active AI even when Dad is off camera. The kitchen shot and bedroom view are distinct loads. PNG readback occurs outside the timed loops.

The initial hidden-window trial skipped rendering and missed the requested AI state. It failed and was excluded. The replacement submits a URP camera stack into a 1280 × 720 render target every tick and rejects blank captures. This is an offscreen render test, with the editor still open. It excludes normal foreground presentation and may not include screen-space overlay cost. VSync was disabled and the target frame rate unset. Intervals cluster near 16.7 ms. The earlier roughly 60 FPS stationary bedroom trial had a different load. These short runs do **not** establish a sustained 60 FPS or measure a like-for-like regression.

In the [640 × 360 diagnostic](Logs/5A/half.log), with `-nightHalf` alongside `-nightBenchmark`, kitchen throughput rose to 59.51 FPS and P95 fell to 17.36 ms. The worst kitchen frame still took 42.82 ms. Pixel cost appears to contribute in the kitchen. Additional spikes in other samples and a near-60 cadence at both resolutions make attribution uncertain. Profile render-thread and GPU waits, visible batches, first-use shader work and allocations in a longer foreground run before changing quality defaults.

## Owner checklist

1. Open the pinned Unity version and saved Prototype_House, or use the existing reloaded editor. Choose Tools > Don't Wake Dad > Validate House. Preserve any unrelated unsaved changes separately if reopening. No manual linking or baking is required.
2. Press Play, start Night 1 and check brightness and readability on your display. Try crouching under the bed, walking over each worn tread and moving through both approaches to the kitchen. Inspect the packet, cupboard, stream, glass fill and fridge door in motion.
3. Listen for creaks, check hallway sightlines and hiding, then try clean and caught attempts, restart and return to the menu. Run the Windows player visibly for a longer frame-pacing and input check.
4. For another set of stills, start the mission, then choose Tools > Don't Wake Dad > Capture active mission and exit Play Mode. This optional editor command ends that Play session and saves to a dated Logs/5A/Review folder. The original comparison images stay unchanged.
5. Milestone 5B remains on hold for manual approval.
