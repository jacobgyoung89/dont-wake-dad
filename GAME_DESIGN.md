# Don't Wake Dad

## Dad · Second Shift · 5B

Dad is a tired, middle-aged suburban parent. A receding brown forelock, heavy eyebrows, moustache, round middle, pocket tee, teal plaid trousers and rust slippers give him a recognizable silhouette in the blue and amber house. The intended expression at capture is disappointment.

The first warning shifts his body. The second opens his eyes and raises his shoulders toward the bedroom door. He swings to the edge of the bed before he stands. Investigation is slower and hunched, with a glance on a turn and a short hand gesture when the search starts. A chase increases the stride and arm drive. Should the search fail, Dad walks home and eases back onto the pillow.

The AI controls reaction time, visibility, route movement, capture and statistics. Pose changes do not emit noise or move the gameplay capsule. Capture records failure immediately. The hands-on-hips reprimand lasts up to 1.72 seconds of unscaled presentation time before the Grounded screen. R and M remain available. The score and simulation are frozen during this beat.

## Suburban Midnight Nostalgia · 5A

It is October 2003. The bedroom clock reads 2:37 AM. Cool blue windows, warm pools around lamps, turned wood, patterned textiles and family snapshots establish a familiar home at child height. The imaginary Lunar Patrol print links the bedroom rocket and the magazine by the CRT. The console becomes interactive on Night 02.

The red Midnight Chips package and the blue and cream Clover carton should read against oak and enamel. Solar Loops is a decoy. Keep decorative props off the work area and preserve the darker worn patches on noisy steps and floorboards. The glass has a pale rim, fluting and a transparent wall. The same milk level and stream transforms still animate during preparation. Exterior views are illustrations. No outside route is playable.

## Confirmed direction

A child is awake after bedtime. Somewhere in a quiet house, Dad is asleep. A trip to the cookie jar gets the solemn treatment of a high-stakes infiltration. The player should understand why a small sound matters, have a moment to regret it and still have a chance to recover.

This is a first-person, single-player Windows PC game for Steam. Target $4.99, 30–60 minutes for five nights, with Night 1 free as a demo. One suburban home supports the whole campaign. The solo production budget is 30–45 days with AI assistance. Target 60 FPS on modest gaming hardware.

### Experience goals

- Start with a familiar childhood desire. Keep briefings short, deadpan and specific. A sample line for Night 1 is “Recover the cookies. Leave no crumbs.”
- Build tension through the pause after an accident. Give the player audible evidence of Dad's response and time to choose a next move.
- Make the house worth learning. Revisit a hallway with a different destination, noisy appliance or reason to hurry. Reward knowledge of surfaces and hiding spots.
- Create stories players want to share through understandable chains of cause and effect. A toy underfoot on the way back to bed should be memorable even without a scripted gag.

## Planned play loop

Night 01 implements the complete loop. At 2:37 AM the briefing reads “The house is quiet. Your stomach isn't.” Aim for 5–10 minutes of first-time discovery. A player who knows the house can finish much faster.

1. Receive a mission and identify the destination from a brief objective.
2. Read the room from a child's height. Choose a route, movement speed and how carefully to handle objects.
3. Perform the task. Listen for a response and decide whether to wait, hide, retreat or press on.
4. Complete the return or exit condition. Getting caught fails the attempt. Allow a clean restart.
5. Summarize time, noise and detection events. Give players a reason to try a cleaner or faster route.

### Player and house

Use familiar mouse look and keyboard movement. Support walking, crouching, limited sprinting, contextual interaction, pickup and placement. A slow action trades time for quiet. A fast one risks attention. Use consistent prompts and clear feedback when a target is out of reach or unavailable. Keep carrying simple.

Design around connected spaces serving the missions, including the child's room, Dad's room, stairs, kitchen and TV area. Test sightlines, countertop height and reach before dressing rooms. Doors, drawers, cabinets, the refrigerator, microwave, snack bags, switches, TV, console and loose toys are interaction candidates. Prioritize only what the current route needs.

### Sound and pursuit

Movement and objects emit noise with a world position, intensity and duration. Crouching should be quieter than walking and sprinting should be loudest on the same surface. Contrast carpet and hard floors. Reduce the perceived strength with distance. Keep the simulation cheap and predictable.

Dad starts sleeping. A small disturbance can make him stir. Stronger or repeated evidence builds suspicion. Investigating takes him toward an approximate source. Searching checks plausible nearby places. If evidence expires he returns to bed. A confirmed encounter can lead to capture. Sound alone must never reveal the player's current location. Sightlines, cover, hiding places and breaking contact should all matter. Telegraph transitions through audible or visible reactions.

### Milestone 3 playtest baseline

The following numbers are adjustable prototype defaults. Use the F3 readout during tuning. Keep it off when assessing whether sound cues alone explain a reaction.

| Source | Strength before attenuation |
| --- | --- |
| Carpet, hardwood, tile, concrete, stairs | 3, 8, 10, 11, 12 per walking step |
| Creak | 38, with a 2.2 second cooldown per board |
| Door, slamming door, fridge, cabinet, drawer | 21, 87, 48, 23, 19 |
| Cookie wrapper, drop, collision | 42, 77, 51. Impact speed scales the last two. |
| Microwave start and alarm | 26 and 100 |

Cap strength at 100. Crouching uses 18% of walking noise and sprinting uses 310%. Careful operation uses 22% of the normal panel strength and avoids the slam. The kitchen alarm is a four-second experiment that can be cancelled.

Distance divides strength by 1 + 0.065 per metre. A structural wall transmits 82%, a closed door 70% and a storey change 76%. Limit the wall and door penalties to two each to approximate indirect sound. A single event carries its duration and is counted once. Audio levels are independent.

While asleep Dad gains 1.95 awareness per received unit above 5. After 1.8 quiet seconds he loses 4.8 points per second. Thresholds are 25 for stirring, 50 for suspicion and 75 to commit to waking. Give each warning at least 1.35 seconds and allow 2.15 seconds to get up. A quiet recovery uses lower thresholds on the way back down.

Once up, Dad investigates a point offset by about 0.68 m from the incident. A new sound reaching 12 can divert him outside pursuit. He walks at 1.48 m/s, searches for nine seconds and returns to bed. He pursues at 2.96 m/s after sustained exposure in a 104-degree cone out to eight metres. Central exposure takes about 0.68 seconds. Crouching shortens the range and slows confirmation. A nearby player still gets a 0.55 second pursuit grace period before capture within 1.04 m. Losing sight for 1.25 seconds sends Dad to the last seen position.

The player can use the quilt, the space under the bed, the linen closet, the sofa back or the dining table. A witnessed entry gives Dad the entrance as evidence. He must still approach it. An unseen entry is safe without needing a hiding meter. Use the bedtime bluff to test whether approaching footsteps give enough warning.

### Mission structure

Use reusable mission definitions with separate per-attempt progress. Update a minimal objective display on changes. Success and failure should end the attempt once. Restart resets Dad, objects, objectives and scoring together.

| Night | Working brief | Design focus |
| --- | --- | --- |
| 1 · Operation Midnight Snack | Pocket six cookies, pour milk, carry the glass back to bed. | Teach noise, handling and the return trip. Demo boundary. |
| 2 · Just One More Level | Sneak downstairs and play video games. | Manage TV and console noise. |
| 3 · The Forbidden Feast | Prepare a midnight meal. | Sequence tasks around noisy appliances. |
| 4 · The Great Escape | Retrieve a confiscated controller from Dad's bedroom. | Handle close proximity and escape. |
| 5 · The Ultimate Heist | Complete several household objectives. | Combine learned skills under greater pressure. |

The five-night format is fixed for planning. Exact steps and difficulty depend on prototype tests.

### Night 01 scoring

The packet grants one batch per attempt. Pajama pockets free the child's hands for one physical prop. Opening takes 0.28 seconds or 1.25 seconds carefully. Careful opening emits 18% of normal wrapper noise. Resealing uses 45% of the corresponding strength. A pour takes 1.45 seconds and emits 9 noise units. Glass impacts scale from a base of 84. No spills or breakage. Looking away interrupts preparation.

Start at 100. Deduct 15 per wake (entering GettingUp), 20 per detection (entering Pursuing), and 10 per trace. Count each escape from pursuit into a state other than Caught as one close call. This is descriptive and carries no additional penalty. Count raw emitted noise before attenuation. Above 400, deduct one per started 40 units, capped at 15. Above ten minutes of play, deduct one per started minute, capped at five. Pause stops time. Floor the total at zero.

| Minimum | Rating |
| --- | --- |
| 95 | S · Certified Sneaky Little Goblin |
| 80 | A · Midnight Ninja |
| 65 | B · Professional Snack Thief |
| 45 | C · Suspiciously Hungry |
| 0 on success | D · Walking Noise Complaint |
| Caught | F · Grounded |

A trace is an open fridge, an open glass cabinet, a packet open or displaced over 33 cm, milk outside the fridge or each unrecovered dropped cup, remote or cereal box. Judge the final state. Evidence affects scoring only. Dad responds to sound and sight. The best successful score per mission is saved locally, with faster time breaking ties.

## Presentation

Set the home around 2003 in suburban America. Use warm incandescent pools against cool moonlit windows. Keep dark routes readable and saturation restrained. Wood cabinets, patterned wallpaper, carpet, a CRT, older electronics, family photos, school supplies and toys should suggest who lives here. Slightly exaggerate furniture scale through perspective. Aim for cohesive stylized realism across models, materials, movement and light.

Use small domestic sounds to convey location and danger. Keep feedback audible over ambience. Reserve tactical language for briefings and concise objective updates. Ensure text stays readable against bright and dark rooms.

## Experiments and future possibilities

| Experiment | Decision test |
| --- | --- |
| Separate E and F keys for normal and careful use | Can new players predict the difference without rereading a prompt? Compare with hold versus tap if needed. |
| Current door and floor attenuation | Does closing a door help consistently without making Dad oblivious? |
| Limited obstacle or search variation | Can repeat players still explain a failure and find a viable route? |
| Mission ratings based on time, noise and detections | Do both patient and fast runs feel worthwhile? |

Tune hearing thresholds, sprint limits, eye height and hiding rules during playtests. Keep extra briefing variants for later evaluation. No multiplayer, crafting, complex inventory or procedural house generation.


## Night mix and touch feedback · 5C

A missing snore warns that Dad is listening. Slippers follow the feet on his animated rig, with softer upstairs contacts and a separate stair tread. The listener shares the house's transmission rules. Changing the mix never changes awareness, scoring or which noises travel through a closed door.

Use E for the quick wrapper or panel action and F to slow down. The seam unfolds and the action prompt identifies careful handling. G still moves the packet. A glass on a clear surface receives milk during the middle of the carton tilt. Powering the microwave starts the four-second hazard. A second use silences the motor and cancels the alarm. Entering cover gives a short settling motion and cloth rustle. A catch freezes scoring immediately while Dad delivers one of three short reprimands.

Subtitle dialogue, breath studies and nonmusical score stand-ins remain provisional. See [5C audio notes](AUDIO_5C.md) and [recording list](RECORDING_5C.md).

## Night 02 • Just One More Level

At 12:15 AM, "Bedtime is temporary. High scores are forever." Finish the first night to unlock the second. Take the coffee-table controller, operate the television and console, reach 3,600 in Orbit Invaders, shut both devices down and pretend to sleep. The optional goal is to let Dad sleep. See [mission guide](MISSION_6A.md).

Focusing the television only redirects input and frames the tube. Dad can hear the set and spot the child throughout play. Looking away leaves the round waiting. Powered equipment can still give away the room. A round loss costs the arcade score, while an actual capture ends the mission. Global listening preferences and the TV volume are separate.
