# Don't Wake Dad • Night mix review

Milestone 5C only. Recovery branch `checkpoint/approved-5b` points to d5644d5. Night 01 retains its existing objective data, evidence rules, hideouts, Dad thresholds, navigation and four-second timer. The five-mission plan and $4.99 target are unchanged.

## Audio audit and routing

The old listener multiplied master by effects. Door sounds followed the child, Dad created temporary sources for doors, footsteps reused single bursts and a fixed adult step interval, and the synthesized motor died before the countdown ended. Sleep had a single fixed burst with an abrupt stop. There was no dedicated ambience, score, voice or menu path.

The saved `Assets/_Game/Audio/AfterHours.mixer` has Master → Music and Master → Effects → Environment, Player, Household, Dad, Dialogue and UI. Adjust group trims in Unity. Preferences apply master to the listener and independent linear effects and music multipliers at the sources. Music defaults to 65%. Entering settings from pause keeps the house frozen. Interface clicks, a caught line and result accents may play during listener pause. Reloading discards the scene pool.

Ten reusable one-shot channels, three beds (air, refrigerator, oven), a voice, two crossfade channels and one UI channel bound the mix to 17 sources. No runtime file generation. Short mono effects use Unity's default compressed import and decode on load. The 71 original WAVs total 2,921,638 bytes on disk before import, 22.05 kHz, signed 16-bit. No middleware. Air and compressor are deliberately low. Distant settling is occasional. None calls Emit.

Footing and HouseNoise remain authoritative. Player steps follow the original contact events with three takes per surface, gait gain and slight pitch changes. DadPose signals half strides only on actual displacement. The listener uses the existing wall, door and storey transmission query alongside broad stereo positioning. Long appliance sources refresh transmission four times per second. Short events sample it at onset. The route and AI never listen to a mixer output.

## Content and remaining production audio

All shipped WAVs are original local sound-design studies from `Tools/foley.py` using standard Python. No third-party samples, recordings, fees or attribution. Keep the existing Unity .meta files when re-rendering from the Unity root. Generated effects require human listening approval.

- Replace breath, snore, yawn-like murmur and sigh with a consenting actor's matched close and room takes first. Capture a duvet shift and a mattress spring on the same setup. The synthetic studies are temporary.
- Compare barefoot steps on each home surface, soft slippers, magnetic seal release, hinges, plastic wrapper and a real pour with these studies at gameplay distance. Replace artificial-sounding transients with original isolated mono takes using the existing numbered names.
- [Recording sheet](RECORDING_5C.md) lists all 23 lines. No voice recordings are supplied. A subtitle lasts 2.55 seconds or the assigned take length. Ordinary remarks wait through a cooldown. The short catch overrides it. Capture takes must fit Dad's 1.72-second reaction.
- The original Sound score could not be saved. Five serialized slots currently use **nonmusical temporary effects**. In order, replace them with a restrained alert, search loop, chase loop, success tag and Grounded sting. Sleep and return fade to quiet. Investigation and search share a track. Loops require clips longer than three seconds. Audition transitions under footsteps and avoid masking them.

## Interaction and visual review

- MovingPanel eases rotation and translation while subdividing sweeps to retain obstacle checks. The existing leaf pivots, handles and barriers remain in place. Handle and movement play at the panel, with closure contacts at the end. Careful motion is quieter and slower.
- Existing refrigerator shelves and milk return coordinates stay fixed. A cool bulb follows the door. The microwave has a four-second numeric readout, warm light, keypad confirmation, cancel chirp and completion pulses. Stylized baked surfaces can limit the visible effect of point lights.
- The wrapper seam opens or contracts over the quick or careful duration. Pocketing feedback follows the existing six-cookie check. Pour tilt eases both ways, with a thinner stream from the cap to the rising milk surface.
- Pickups ease toward an offset grip, with slight motion and the existing clearance cast. Placement is immediate. Cover and pretending to sleep use cloth and a short lens settle at the original viewpoints. No first-person arms or camera travel through solid furniture. No room remodel.
- Dad's reprimand uses the approved face and pose. The caption and result sound can continue during the frozen run. Retry remains available.

## Files

New DadLines, recording sheet, AfterHours mixer and Foley sources. Updated HouseCues, HouseSounds, NightSettings, DadBrain, DadPose, ChildMotor, Hand, CarryItem, MovingPanel, MicrowaveTimer, SnackKit, MissionSession and MissionView. Verification changes touch HouseValidation, DadReview, StealthTrial and MissionTrial. Production dependencies are authored in the saved house. Validation must never repair them.

## Manual sign-off

Listen on headphones and ordinary speakers at two volume levels. Compare careful and normal use, stairs above and below, a shut door, silence before a wake, score mute, retargeting and pursuit. Pause while the motor is running. Relaunch with nondefault preferences. Check a script reload during Play, then retry and return to the menu. Inspect narrow doorways, stove-side angles, carton return, cover views and the caught caption at your target resolution. Review replacement recording needs before approving 5D.

## Verification on the saved production scene

Unity 6000.7.1f1. The editor reopened Prototype_House and validated 83 gameplay components, including the serialized mixer routes, appliance references, cue bank, display font and material, and original SnackKit bindings. Voice slots alone may be intentionally empty. Validation does not create scene dependencies.

| Editor check | Result |
| --- | --- |
| Three startup and exit cycles | Pass, normal menu before input, domain reload disabled |
| Player and house | Pass, movement, panels, physical objects and cover |
| Noise and stealth | Pass, gait strengths, deduplication, microwave start and alarm counted once, cancellation, wake, investigation, return, witnessed capture |
| Packet input and return | Pass, real input path, placement, bed, pause and resume |
| Complete mission | Pass, settings persistence, briefing, quiet success 99/S (zero wakes, detections and evidence), recovery 66/B (one wake), failure, retry, menu, best score and grade boundaries |
| Windows development build | Successful, zero build errors, reported size 204,160,256 bytes |
| Windows `-verifyMission` | Exit 0, visible menu before test input, independent gains, saved settings, 99/S, clean retry and best retained |
| Windows `-dadReview` | Exit 0, all nine states, returned to sleep, second wake, pursuit and catch |

**Zero runtime exceptions** in the passing suites and two player runs. The first stealth pass caught a same-frame pickup/drop regression. Drop clearance now uses the original release position independently of visual easing. The unchanged assertion passed on rerun. The initial editor authoring attempt hit an empty mixer view and a subsequent one-time install guard stopped a duplicate setup. Both were resolved before the final build. A Play Mode image exposed a tiny clock readout. The final display measures 73 × 42 mm, and the full mission passed again after enlargement. No whole-editor quit/relaunch or controlled mid-run script recompile was tested. Check both manually.

### Windows timing

Core i5-8350U, Intel UHD Graphics 620, 8,050 MB RAM reported by Unity. PC quality, 1280 × 720, development player. The scripted observer submits the production URP camera to an offscreen target during real navigation, sight, search and capture. Measurements count visible gameplay intervals outside screenshot frames. This is a single diagnostic run with the editor open. It does not measure a retail Steam build.

| State | Frames | FPS | Mean ms | Median ms | p95 ms | p99 ms | Worst ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Sleeping | 434 | 52.67 | 18.99 | 16.71 | 18.12 | 22.74 | 967.41 |
| Investigating | 902 | 59.00 | 16.95 | 16.70 | 18.85 | 22.66 | 114.38 |
| Searching | 364 | 59.60 | 16.78 | 16.67 | 18.09 | 23.58 | 34.74 |
| Walking back | 569 | 59.75 | 16.74 | 16.69 | 18.09 | 19.81 | 33.52 |
| Pursuing | 82 | 58.77 | 17.01 | 16.61 | 20.00 | 33.82 | 33.82 |

The largest delay approached one second. Memory pressure was observed earlier during imports. The cause of the outlier remains unconfirmed. Profile cold loads on a quiet machine before claiming smooth 60 FPS.

### Review media

[Play Mode stills](Review/5C) include [preferences](Review/5C/Audio.png), [timer](Review/5C/Timer.png), [milk shelf](Review/5C/Fridge.png), [pour](Review/5C/Pour.png), [capture](Review/5C/Caught.png) and results. [Wake recording](Review/5C/Wake.avi) is an edited 19.5-second observer capture from Play Mode before the timer lettering fix, 640 × 360, MJPEG at 12 FPS with Unity-rendered 48 kHz stereo PCM. It follows the real AI with review camera cuts. Audio is from the gameplay listener. The clip includes no voice recording or finished music. Use the character review recording command from the Play Mode menu, then run `python Tools/review_mix.py` from the project directory to assemble another stereo take. Use a fresh Logs/5C/film folder for a new take.

Local output is `Builds/Milestone5C/Don't Wake Dad.exe`. The ignored Logs/5C folder holds the run summaries, mission.log and timing.log. Logs/Stabilization holds the five latest editor test logs.
