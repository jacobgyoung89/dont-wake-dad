# Development roadmap

Aim for 30–45 days total. Each milestone ends with the checks below, a changelog entry and owner review. Approval is required to start the next milestone.

## 1. Project Foundation — approved

- [x] Inspect editor version, package lock, template assets and project settings.
- [x] Establish the source folders, metadata, Git exclusions and five project documents.
- [x] Check PC URP, Linear, Input System, Windows, text serialization and visible metadata. Record quality choices and dependency decisions.
- [x] Create Prototype_House without gameplay or scene objects. Preserve the template.
- [x] Compile and load the scene in the pinned editor. Record results and manual steps in CHANGELOG.md and README.md.

## 2. Core Player and House Prototype — approved

- [x] Verify child-height movement, look, crouch, sprint, stair traversal, collision and headroom in Unity Play Mode.
- [x] Reach the kitchen from bed and return. Operate a door, pick up and place an object and distinguish careful and quick use.
- [x] Repeat the route after restart with fresh scene state and confirm both downstairs approaches are accessible.
- [x] Owner approved the prototype for stealth development. Keep controller comfort, capture and sound balance on the recurring manual checklist.

## 3. Dad AI and Noise-Based Stealth — approved

- [x] Compare footsteps across speeds and surfaces. Confirm distance, closed panels, floor separation and walls affect noise. Traverse the quiet route.
- [x] Observe sleeping, stirring, suspicion, getting up, investigation, search, pursuit, return and capture. Move after a sound and verify Dad investigates the old area.
- [x] Test blocked sight, crouched cover, witnessed and unseen hiding, escape, pursuit, navigation across both storeys, blocked doors and restart.
- [x] Exercise the bedroom to kitchen return route, item handling, sleep bluff, debug toggle and pause through the Input System.
- [x] Owner approved progression to the playable mission. Keep difficulty, warning clarity, spatial audio and comfort on the manual checklist.

## 4. First Complete Playable Mission — stabilization approved

- [x] Play Night 1 with virtual input from menu and briefing through cookie retrieval, pouring, cleanup, transport and return to bed. Verify premature sleep and the quiet S result.
- [x] Retry and win after an alarm and an unseen escape under the dining table. Check score, time, noise, evidence, grade boundaries, saved best and pause.
- [x] Get caught, verify the Grounded result and start a fresh attempt from the main menu.
- [x] Stabilize editor startup. Validate the actual open scene, cycle Play Mode three times, rerun movement, stealth and mission regressions, and verify the rebuilt Windows player.
- [x] Owner approved M4 stabilization after testing in Unity.
- [ ] Have a new player finish a Windows build without developer coaching. Record confusing moments and demo blockers.

## 5A. Production Environment, Materials and Lighting — approved

- [x] Archive M4, inventory references and validate the saved scene after dressing.
- [x] Review child bedroom and kitchen in Play Mode before expanding the art pass.
- [x] Dress the house, retain the existing character, controls and mission, and capture matched comparisons.
- [x] Owner approved the 5A environment and requested the character pass.

## 5B. Dad character and animation — approved

- [x] Retain gameplay roots, navigation, collision, validation and mission links. Add an original rig and skinned character.
- [x] Exercise the original nine AI states, a full return and a repeat alarm. Capture [character views](Review5B.html).
- [x] Owner approval of movement, facial acting, staircase contact, bed transitions and the short failure reaction. See [5B evidence](CHARACTER_5B.md).

5B and 5C are approved for continued development.

### Production visuals checklist

- [ ] Replace visible blockout art across the shared house. Check consistent scale, period details, material response and asset licenses.
- [ ] Walk every route at child height. Confirm warm and cool lighting, readable hazards, interaction feedback and audible cues.
- [x] Replay Night 1 after art changes. Record [active room timings and performance gaps](HOUSE_5A.md).

## 6. Additional Missions and Gameplay Content

- [ ] Complete Nights 2–5 in the same house with distinct objectives. Verify each failure, restart and success path.
- [ ] Test all five missions in sequence and individually. Check progression, ratings and reset behavior.
- [ ] Time a fresh campaign against 30–60 minutes. Keep only variations that preserve solvable routes.

## 7. Polish, Optimization and Testing

- [ ] Verify controls, audio mix, UI legibility, settings and transitions across supported resolutions.
- [ ] Profile representative routes on documented modest Windows hardware. Meet 60 FPS at the chosen baseline and investigate frame spikes.
- [ ] Run full campaign and demo regressions. Resolve release blockers, document known issues and verify clean logs.

## 8. Steam Demo and Commercial Release

- [ ] Verify clean Steam installs and launches on Windows. Demo ends after Night 1 and the full build includes all five nights.
- [ ] Confirm store copy, screenshots, pricing, credits, licenses, depot contents and build versions with the owner.
- [ ] Test the release candidates and rollback procedure. Obtain explicit release approval before publishing. Verify live downloads and record release notes.


## Milestone 5C — approved for continued development

Audio and interaction pass on Night 01. Review the mix, navigation with eased doors, appliance legibility, carry and pour alignment, and Dad's timing in the Windows development build. Voice recording, natural sleep Foley and the original score remain open production items. See [5C verification](AUDIO_5C.md). Retain the 967 ms sleeping stall in the optimization backlog.

## 5D • visual redesign deferred

The owner approved the illustrated menu, briefing and pause styling for continued use. The functional mission selector, objective rows and results additions belong to Milestone 6.

## 6A • Just One More Level — manual review pending

- Play and replay Night 01 and Night 02 in the existing house with separate records.
- Review the new living room route, CRT game, quick exit, TV sound risk, capture and power-down requirements.
- See [verification and remaining manual checks](MISSION_6A.md). Keep the 967 ms stall in the optimization backlog.

Stop before 6B until approved.
