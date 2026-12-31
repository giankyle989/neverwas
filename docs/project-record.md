# Project record

Keep this short. Add the newest milestone result, consequential decision, or interrupted handoff first. Include the affected task, why the choice matters, evidence or uncertainty, and the next action. Keep raw participant notes in ignored `Local/`. The [roadmap](./planning/roadmap.md) identifies current work.

## The Last Letter · Pinned Windows benchmark

[Standalone results](./tasks/letter-1080.md) on task/letter-1080 show 147.79 FPS for c23aa24 and 140.48 for f96e926 on the GTX 1660 at 1080p. Investigate the regression before promoting the optimized build. Windows did not expose the integrated Vega 11.

## The Last Letter · Office rendering

[Office comparisons](./tasks/letter-cost.md) on task/letter-cost reduced the room to 101,624 triangles and 46 renderers. The matched Unity 6000.7 Play Mode views preserved the desk and clerk. Recheck in the pinned editor and inspect transitions in motion before release.

## Semi-realism and character budgets

The creator chose [semi-realism](./design/art-bible.md#picture-and-space) for NEVERWAS. The Last Letter on `task/letter-realism` now uses the [refined automatic clerk LODs](../art/letter-clerk.md#current-semi-realistic-clerk). The [15K revision](./tasks/letter-realism.md#near-switch-results) aligns both shoulders more closely with the 35K model. The highlight still changes at the 10K switch. Commit `addf264` preserves the original full-detail K/O reference. Earlier build and capture paths are local to the study.

## The Last Letter · Semi-realistic post office

[Office and clerk](./tasks/letter-realism.md) on task/letter-realism share the updated light and surface treatment. O retains the [full-body clerk](../art/blender/letter-realism/Clerk-K.blend) at 113,844 triangles and the [post office](../art/letter-office.md) at 130,108. The change adds no geometry. Compare VF07 or L against O in Artifacts/office.html. Play Builds/The-Last-Letter-Semi-Realism/Neverwas.exe locally. The independent visual review passed both letter routes and retry. Repeated parcels and small trim highlights remain visible. The stylized branch and prior players are intact.

## The Last Letter · Visual foundation in progress

[The Last Letter](./tasks/visual-foundation.md) replaces London and Titanic as the sole active prototype. The verified VF07 Windows build integrates the [Blender post office](../art/letter-office.md), camera HUD, moving letter and the clerk’s reactions. VF06 establishes the [character workflow](./engineering/3d-modeling.md#character-creation) with the [layered clerk](../art/letter-clerk.md). Fit a clothed full-body A-pose first, bind one skeleton, then pose for the room. The creator reviewed the clerk in Unity and approved this approach for the prototype. Preserve the full body in Blender and omit skin hidden by fixed clothing from the Unity export. The separate Phase 2 has been retired. London and Titanic sources, including their chapter-specific tests and Titanic evacuation mode, were removed on this branch. Use Git revision `223ae24` for historical source references. The standalone Passage benchmark remains separate. Older entries below preserve results and open questions. They do not authorize continuing the previous milestones.

## Before Midnight · Visual quality 2 in progress

[The supper spill](./tasks/bm-vq02-spill.md) restarted in the authorized standalone chat. Independent reviews passed clay reach, skirt visibility, tray support and the detour through C04 on 06d. Compare fine details at the approved Seat and close up next. Creator review of the posed source and screenshots is required before expansion.

## Before Midnight · Visual quality 1 approved

The creator approved [Marta and the saloon with the corrected grip](./tasks/bm-supper-thumb.md). Preserve the posed source (`223ae24:art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend`) at `c152325e`. The [original R2 gallery](./tasks/bm-supper-r2.md) predates the correction. The [visual milestone plan](./planning/before-midnight-visual-milestones.md) and [handoff checks](./tasks/bm-visual-milestones.md) are ready. [Milestone 2](./planning/before-midnight-visual-milestones.md#milestone-2) proposes the supper spill in a fresh session. No production started on it. G and H09 remain open. H02 remains withdrawn.

## Before Midnight · Marta and the dining saloon · R1 comparison

[Marta and the saloon](./tasks/bm-visual-supper.md) supersede the previous visual handoff. H02 is archived for regression only at `Builds/Withdrawn/BeforeMidnight-h02`. Older paths below describe the original runs. Reopen G and the final H09 handoff. Retain the first posed source (`223ae24:art/blender/bm-visual-supper/Marta-Saloon-R1-14.blend`) and the 1080p approval views in `Artifacts/bm-visual-supper/14/`. No scene changes in Unity. This host has a GTX 1060 6 GB and UHD 630. H08 deliberately targeted Intel under D76. Those figures do not measure NVIDIA performance.

## Before Midnight · I · Historical review handoff

[I01 and I05](./tasks/bm-i01-review.md) prepared the facilitator procedure and recorded a hold for evidence. Both H02 builds are now archived for regression. The internal design pass awaits a replacement pair. No outside sessions or release. Zero eligible observations leave G08 unverified. Production audio and player testing remain open.

## Before Midnight · H · Windows pair verified for internal testing

[H01–H09 and G07](./tasks/bm-h01-verify.md) passed on ac72981c with bmh02 and dev-bmh02 under Builds/BeforeMidnight-h02. 258 Edit and 122 Play tests passed. Five evacuation cases and 100 measured resets, successful interrupted Continue, failed write and Keep replay, clean extractions and backup. Prefer Low 720p on UHD 630. Expect transition stalls. The 15 questions belong to that historical build. No release or outside play authorized.

## Before Midnight · G · Internal art, performance and review

[G01–08](./tasks/bm-g01-finish.md) and [passenger rig](./tasks/bm-g03-passenger.md) reached dev-bmg06. 164 Edit and 56 Play passed. Identical saved passenger records against F, 15 comparison groups, all six timed starts, original chamber cues and 131 temporary spoken takes. Keep G-06 casting, French and listening review open. D85 applies to temporary art and voices. H verifies actual packages and performance.

## Before Midnight · a place in the boat

[F01–F10](./tasks/bm-f01-boat.md) joins the two calls, crew service, 150 named neighbours, arrival, death and protected acceptance. The Windows player reproduced 54, 84, 84, 108 and 108 boarded. Twelve fates change with the same total. dev-bmf03 passed 134 Edit and 50 Play tests and resumed two remaining seconds after a forced process interruption. The trackable group is fictional and excludes the separate player. G carries provisional art, audio, UI and comparisons. H retains final private verification.

## Before Midnight · Passing the warning

[E01–E07](./tasks/bm-e01-appeal.md) separates a prediction, traffic check, visibility concern and precaution. dev-bme03 passed 71 Edit and 32 Play tests plus a Windows command replay. Keep the actual position and agreements through impact as F adds the manifest.

## Before Midnight · Supper and the working ship

[D01–D08](./tasks/bm-d01-supper.md) reached the rail and both branches in dev-bmd02. All 59 Edit and 24 Play Mode tests passed. Hidden-window frames omit the interface. Preserve exact access at the desk as E adds the appeal.

## Before Midnight · First player

[C01–C09](./tasks/bm-c01-playable.md) has a playable glass, steward, breakfast and late rescue. The dev-bmc05 Windows scene capture follows 30 Edit and 10 Play Mode passes. C09 still needs package parity at H09. Keep five seconds active and preferences empty through D.

## Before Midnight · Paper rehearsal and scope

[B01–B10](./tasks/bm-b01-rehearsal.md) tested a 48-second passenger route on paper. Two messages can reach different families. Twelve identities switch at the same combined count. The [board](./chapters/before-midnight-board.html) and [estimate](./chapters/before-midnight-cost.md) guide C. Test actual reach and contact before polishing.

## Before Midnight · Historical foundation

[A01–A06](./tasks/bm-a01-warning.md) retain The Reply for rehearsal. An ordinary second-class passenger can ask for a check without Marta’s paper. The captain’s change of mind, staff availability and 22:55 confirmation remain provisional. B must time the route and check crew discretion, local invitations and recovery.

## Before Midnight · Approved development direction

The user approved [D01–D88](./planning/phase-2-decisions.md) for *The Reply*. Start with [A01](./planning/phase-2-tasks.md#a--historical-foundation) and verify the warning route. Phase 1 player evidence remains open. Preserve the [comparison groups](./planning/phase-2-decisions.md#final-review) and six timed starts for one review after H09. The [decision record](./tasks/phase-2-decisions.md) covers the documentation checks. Spending, outside sessions, distribution and release require separate approval.

## Before Midnight · Phase 2 task list

The [chapter checklist](./planning/phase-2-tasks.md) starts with the warning route. Continue development with reversible defaults and internal checks. Queue open design choices for [one user test of the completed chapter](./planning/phase-2-tasks.md#final-hands-on-test). Keep the separate private player free of debug tools. The [planning record](./tasks/phase-2-task-list.md) tracks this timing change and the earlier scope correction from the [opening study](./tasks/opening-concepts.md). No new build has been verified.

## Art direction · Proposals for review

The [Art Bible](./design/art-bible.md) connects the chosen title, HUD and Passage reference with proposed image, sound and performance targets. [Before Midnight](./chapters/before-midnight-art.md) applies them to r7, with its own storyboard beats and production list. The [review record](./tasks/art-direction.md) distinguishes text direction from production evidence. Check access, room geometry and gesture readability before commissioning assets.

## Before Midnight · Six decisions

The [r7 plan](./planning/phase-2.md#decisions-and-countdowns) and [flow](./chapters/before-midnight-flow.md) replace the three earlier countdowns with six. A missed chance changes who is nearby or what they believe. The warning itself stays untimed. Prevention removes both evacuation prompts. The [review](./tasks/six-countdowns.md) separates the proposed 5, 8 and 10 second windows from the older glass demonstration. Test reach, reading time and recovery in play.

## Before Midnight · Six acts to a safe crossing

The [plan](./planning/phase-2.md#six-acts-to-a-safe-crossing) and [flow](./chapters/before-midnight-flow.md) target 35–45 minutes for a first successful exploration. The steward can still hear the full case immediately. The [r6 draft](./tasks/before-midnight-acts.md) awaits independent review and a timed playthrough.

## Before Midnight · What happens if you wait

The [r5 plan](./planning/phase-2.md#decisions-and-countdowns) proposes three countdowns. The [flow](./chapters/before-midnight-flow.md) follows the spilled wine, the lost list and Marta’s retreat through the choices still available. A timely order removes the evacuation. The [paper review](./tasks/before-midnight-countdowns.md) leaves the duration, visibility at the bend and crew access open for testing.

## First-person HUD · A closing opportunity

The [countdown preview](./design/interface/choices.html) gives the player eight seconds to interrupt the spill. If they wait, the wine lands on the dress, even when a response is highlighted. The [review](./tasks/hud-countdown.md) covers the deadline, extra time and unlimited reading. Test the duration against the waiter's approach with a newcomer before fixing the timing in play.

## First-person HUD · Simultaneous choices

The [three-choice study](./design/interface/choices.html) lets the player move the glass, warn the woman or stop the waiter with a single number key. One gold line and one ring show the focused action. The [review](./tasks/hud-choices.md) covers input and layout. In play, check that the diner’s turn feels like a natural moment to show the choices and that players know they can walk away.

## First-person HUD · Supper

The [HUD study](./design/interface/hud.html) carries the title’s ivory type and gold selection line into a single action. Looking away clears the action while speech continues. The [review](./tasks/supper-hud.md) compares all four combinations of speech and focus in the offline study. Test sight lines, longer dialogue and legibility under changing light in play.

## Main menu · The Vanishing Record

The user chose blank pages dissolving into dust and forming again. The [animated menu](./design/interface/README.md) replaces the thread study and keeps the first chapter secret. The [review](./tasks/vanishing-record.md) covers the 16-second loop, reduced motion and the return from supper. The offline study has no saved game. Check the effect and focus at the target settings when bringing it into Unity.

## Before Midnight · The first memory and the interface

One consciousness passes between lives. The [r4 opening](./chapters/before-midnight-flow.md) lets the player change a remembered accident at supper, recognize Titanic and go straight to the steward. A return reveals itself through Marta’s greeting and the restored table. Keeping a first success can bypass it entirely. The [menu and HUD study](./design/interface/README.md) precedes the scenario in the [plan](./planning/phase-2.md). The [review](./tasks/first-memory.md) covers the design and offline preview. Next, check the proposed room, service and crew access at G02 and test the opening with a newcomer when playable.

## General chapter design · Prevention and mitigation

The [chapter workflow](./engineering/workflow.md#planning-a-chapter) now asks how far a player can change the cause of a disaster as well as its consequences. Compare no effective help, partial help and the fullest credible change. Where the event is fixed, establish why and test what harm can still be averted. The [task record](./tasks/scenario-prevention.md) covers planning prompts and review guidance. London keeps its four cases. Existing chapters and runtime behavior are unchanged.

## Phase 2 · Scenario one · Before Midnight

The user reopened the collision itself. In the [revised plan](./planning/phase-2.md) you know Titanic will sink and can investigate why, get a warning to the captain and change the voyage. A failed appeal still leads to a playable mass evacuation. The [chapter](./chapters/phase-2-first.md) keeps the unaided loss of a small fictional party distinct from the ship's historical survivors. The [r3 review](./tasks/phase-2-replan.md) covers the concept. Next, test what information a passenger could get to the watch and whether it could change the captain's decision in time. Prevention remains speculative.

## Phase 2 · Scenario one · Earlier evacuation design

Benchmarking is closed. The user kept Titanic and asked for new gameplay and a new story where decisions change many lives. The [replan](./tasks/phase-2-replan.md) proposes [The Next Boat](./chapters/phase-2-first.md). A passenger can reverse a retreat or help households arrange companions. The [150-person example](./planning/phase-2.md) tests how these choices compete across departures. Its numbers are illustrative. M1–M5 and the standalone studies retain their own evidence. Next, check the deck, passenger access, languages and loading opportunities for both pitches before committing to the scenario.

## Phase 2 · Evacuation 01 · The last boats

[The last boats](./tasks/evacuation-01.md) runs separately from the chapter and benchmarks. Opening starboard at 10 seconds saved 120 of the 150 fictional passengers. Waiting until 40 seconds saved 102. Opening at 62 seconds or leaving the door closed saved 60. Both native resolutions produced identical passenger records. The player can remember a person in the hall and find them in the manifest. Boarding is simulated beyond the doors. Passage 12 Native is the accepted visual baseline. The user closed the Iris Xe testing request and chose to continue gameplay development with local UHD 630 checks.

## Phase 2 · Passage 12 · Sustained crowd rendering

[Passage 12](./tasks/passage-12.md) keeps the 150 walking routes, meshes and one-launch report. F2 repeats 11 Native. F3 uses the new rendering path. The extracted player on UHD 630 AC averaged 37.72 FPS at Native 1080p and 65.03 at 720p over ten minutes each. Even at 720p, 7,192 of 39,033 frames exceeded 16.67 ms. Iris Xe 11 Auto measured 35.93 and 54.76 FPS respectively. Earlier NoBloom results can include fallback bloom. See the task for evidence and limitations.

## Phase 2 · Automatic Passage tests

[Passage 11 Auto](./tasks/passage-auto.md) starts the full battery test when Passage.exe opens. Future Passage performance builds keep that behavior. Leave the game in front for about 26 minutes and send only the data.csv shown at completion. The 1080p and 720p ten-minute Native runs come first, then the 1080p comparison and diagnostics. On GTX 1060 the extracted build produced one report and all 74 rows matched the log. The unplugged Iris Xe result is still open.

## Phase 2 · Passage 11 · Reception hall rendering

[Passage 11](./tasks/passage-11.md) preserves the 150 walking routes and camera meshes. F2 shows 10 Native and F3 defaults to 11 Native. On UHD 630 with AC, the short comparisons improved 28.11 → 36.15 FPS at 1080p and 48.38 → 60.40 at 720p. The ten-minute 720p run averaged 53.87 with 29,907 of 32,334 frames late. **Unplugged Iris Xe remains unverified for 11.** On battery, press 8 then F3 then T at 1080p. Repeat with 7 then F3 then T at 720p. Compare both stress CSVs with the 10 battery results.

## Phase 2 · Passage 10 · Battery endurance

[Passage 10](./tasks/passage-10.md) added ten-minute trials and power sampling. The [unplugged Iris Xe results](./tasks/passage-11.md) showed 31.66 FPS at Native 1080p and 47.55 at Native 720p. Every interval recorded 150 walkers on battery with saver off. Both missed sustained 60. One impossible GPU counter at 720p left the independent wall timings intact. Even the empty 1080p hall averaged only 48.45 FPS, motivating the 11 lighting work.

## Phase 2 · Passage 09 · All 150 walking

[Passage 09](./tasks/passage-09.md) uses four continuous circuits with queues at two doorway crossings and a central observation aisle. The 08 B mesh tiers remain unchanged. Native 1080p in the extracted build averaged 170.47 FPS with no misses on a GTX 1060 and 20.63 FPS with every frame late on UHD 630. The Iris Xe laptop reached 66.81 FPS Native at 1080p and 101.33 at 720p in short runs. The two-minute Native 1080p trial slowed sharply after 80 seconds, averaging 56.41 FPS overall with 1,129/6,774 late. Power state was unrecorded. This is a controlled crowd study with no changes to the chapter.

## Phase 2 · Passage 08 · Native performance and GPU measurements

[Passage 08](./tasks/passage-08.md) keeps the 150-guest route, precomputes fixed gallery lighting and uses four passenger distances. The less aggressive close and middle meshes in B fixed visible suit and hair defects. In the extracted ZIP, 1080p Native on **Intel UHD 630** averaged 21.23 FPS against 10.36 on F2 (07 Native). The later Iris Xe 20-second runs measured 105.64 FPS Native at 720p with no misses, 70.62 Native at 1080p with 4 of 1,413 late and 78.29 Balanced at 1080p with none late. Only six guests were walking. No chapter settings chosen.

## Phase 2 · Passage 07 · Iris Xe performance study

[Passage 07](./tasks/passage-07.md) keeps 150 active guests, upgrades close faces from Low and reduces distant detail. Extract `Builds/Neverwas-Passage-07.zip` and run Passage.exe. F2–F5 compare 06 Low, optimized native, Balanced and Speed. Balanced is the starting point. Speed softens eyes and clothing. The extracted package passed both benchmark runs on **Intel UHD 630**, reaching 30.33 FPS at 720p and 23.13 at 1080p on Speed with upscaling. All 125 Unity tests passed. The laptop results subsequently showed 65.47 FPS native at 720p with 178 missed frames and 37.74 at 1080p with all 755 missed. Only 720p Speed had no dips in the short test. 1080p Speed averaged 70.35 FPS with 19 misses at 960 × 540 internal.

## Phase 2 · Passage 06 · Character comparison menu

[The playable comparison](./tasks/passage-06.md) adds Compact and Low alongside Original and Light. Extract `Builds/Neverwas-Passage-06.zip`, run Passage.exe and press C to compare a held face or B in the live menu to benchmark all four presets. Compact starts the study at 150 guests and averaged 92.66 FPS on the GTX 1060 at 1080p. Verified both the extracted 720p CSV export and the 1080p route.

The [Intel Iris Xe target](./tasks/iris-xe-target.md) is sustained **60+ FPS** at every resolution. On the user's laptop, Low was fastest with 150 guests at 41.30 FPS at 720p and 24.60 FPS at 1080p. Both fall short. Recheck both resolutions after optimization.

## Phase 2 · Passage 05 · 150 passengers

[The matched crowd comparison](./tasks/passage-05.md) keeps the close head and reduces body detail and the range of expression updates. In two short 1080p GTX 1060 walks per setting at 150 guests, Light averaged 85.08 fps versus 51.57 for Original. Only two Light frames exceeded 16.67 ms. Compare `Builds/Passage-05-comparison.mp4` or switch in place with Q in `Builds/Passage-05/Passage.exe`. Use Light as the starting point for further crowd studies. The shared male rig, six walkers and 144 stationary guests leave moving groups, distinct silhouettes and an evacuation untested. No chapter changes or successor launched.

## Phase 2 · Passage 04 · The reception

[The crowd study](./tasks/passage-04.md) keeps 36 active guests as the default. The standalone GTX 1060 test averaged 83.42 fps at 1080p. At 72 it averaged 61.78 fps and 36.2% of frames missed the 60 fps budget. Compare `Builds/Passage-04-comparison.jpg` and watch `Builds/Passage-04.mp4`. All 115 tests and the extracted player’s checks passed. One shared male rig and six walking paths at maximum density limit what this proves. Next test distinct people and groups merging at a doorway before budgeting an evacuation. No chapter changes or successor launched.

## Phase 2 · Passage 03 · Corridor mix

[The sound revision](./tasks/passage-03-sound.md) replaces the engine buzz with water moving along the hull, softens the shoes and gives the knocks the same corridor reflections. Watch Builds/Passage-03-Corridor.mp4 for the final fittings and sound, or Passage-03-Sound-comparison.mp4 for the same shots with both mixes. All 111 tests and the extracted player’s seven skips passed. Check speaker translation and physical focus loss before using the mix as a template.

## Phase 2 · Passage 03 · Recognising the knock

[Passage 03 C](./tasks/passage-03.md) improves the passenger’s eyes, listening posture and suit, with distinct wood knocks from C 32. Compare Builds/Passage-03-comparison.mp4. All 111 Unity tests passed and the extracted Windows build matched the watched return at seven skips. The [fresh session rule](../AGENTS.md#start-each-milestone-with-fresh-context) now covers milestones and specialists. A clean child session owned implementation when the remote project could not be targeted. Next check the quiet knock and held skip after a physical focus change. No successor started.

## Phase 2 · Passage 02 · Passenger performance

[Passage 02 B](./tasks/passage-02.md) revises the civilian passenger in the Unity URP study. Watch `Builds/Passage-02.mp4` and compare `Builds/Passage-02-comparison.jpg`. The player passed six skips and the suite passed 85 Edit Mode and 25 Play Mode tests. Review the collar, blink and expression before further art production. The separate projectless chat is superseded. Leave its pending approval untouched. Passage 01 and Titanic M5 archives remain intact.

## Phase 2 · Passage 01 · URP visual study

Keep Unity URP for the [standalone corridor demonstration](./tasks/titanic-urp.md). The 30-second cut leads into first-person exploration and an optional reply at C 32. Review `Builds/Passage-01.mp4` and `Builds/Passage/Passage.exe` before scaling the art direction. This fictional staging uses a stylized costume stand-in. M5, its outcomes and its open player review remain unchanged. Crowd costs and a larger rescue simulation remain open design work.

## Phase 2 · Titanic M5 · Private Windows candidate

The [verification record](./tasks/titanic-m5.md) identifies the frozen `Builds/Neverwas-Titanic-M5.zip` and its extraction. G07 passed automated technical review. The normal player reached eight adult outcomes, seven letter openings, ten alternating retries and the original letter after a failed write, recovery and opposite replay. Development m4c separately repeated 64 controlled comparisons. The saved title wraps Q and Quit separately at 1280 × 720. Hands-on controls, listening and sustained 1080p performance remain unmeasured.

**Decision** · G08 unverified. Gather evidence only after separate authorization using the [private protocol](./playtesting/titanic.md). No conclusions about unaided understanding or motivation. Stop at M5. No outreach or successor.

## Phase 2 · Titanic M4 · Finished chapter

Play `Builds/Titanic-M4/Neverwas.exe`. The [performance record](./tasks/titanic-m4.md) covers five sequences, the two optional exchanges, cast and space changes, voiced calls, captions and fixed crossing views. m4c passed 85 Edit Mode and 22 Play Mode tests, both paths through all 32 outcomes and six isolated launches. The full frame shows Ivy’s grip at +210 and separation at +211. Ada’s two +110 arrivals still succeed. Repeat images have small pixel differences. Controlled comparisons cannot establish what a player understands.

**Next** · [Delivery 5](./planning/phase-2.md#production-order) freezes the private Windows candidate. Check the extracted build on a fresh visit, including first movement after skip and the saved letter after an opposite replay. Keep G07 and G08 separate and use the [session handoff](./tasks/titanic-sessions.md). No outreach or publishing. Stop after M5.

## Phase 2 · Titanic M3 · Everyone accounted for

Play `Builds/Titanic-M3/Neverwas.exe`. The [rescue record](./tasks/titanic-m3.md) covers both doors, the two escorts, all three independent boardings, both relief paths, eight rooms and seven saved letters. m3d passed 85 Edit Mode and 18 Play Mode tests. In the Windows comparison 28 of 32 nights were eligible and four required retry. Six launches checked failed write recovery, an opposite replay and London isolation. The combined signal and personal escort took 40 seconds against 70 predicted. Check whether players still choose George’s calls before retuning.

**Next** · [Delivery 4](./planning/phase-2.md#production-order) starts with the visible grip at +210 against Ivy’s miss at +211. Keep Ada’s two +110 controls and check the full frame including UI. These are silent blockouts. Physical controls, accessibility, unaided understanding and the extracted candidate remain open. Use the [fresh session handoff](./tasks/titanic-sessions.md).

## Phase 2 · Titanic M2 · From stair to boat

Play `Builds/Titanic-M2/Neverwas.exe`. The [route record](./tasks/titanic-m2.md) covers the three stair solutions, full deck time, witness recovery, interruption and retry at the foot. The corrected m2b passed 43 Edit Mode, 13 Play Mode and 16 Windows comparisons. Witness +50 and direct +80 both landed at +110. A second later missed. Controlled stair walks took 4.40 s each way. Check physical input, UI and unaided timing later. Camera stills varied between identical runs.

**Next** · [Delivery 3](./planning/phase-2.md#rescue-checks) begins with Ivy at +150 versus +151. Preserve Ada’s controls, test all 32 combinations and isolate saves. Follow the [fresh session handoff](./tasks/titanic-sessions.md).

## Phase 2 · Titanic M1 · Ada at the lamp

Play `Builds/Titanic-M1/Neverwas.exe`. The [experiment record](./tasks/titanic-m1.md) covers 21 Edit Mode and 11 Play Mode passes, six controlled Windows comparisons and the corrected missed handover. This is a silent deck start with temporary figures. Camera captures exclude the interface. Check text, physical controls and pacing on desktop. London verification remains open.

**Next** · [Delivery 2](./planning/phase-2.md#production-order) begins with a missed reunion. Test bringing the witness at +50 versus +51, then join the stair to the deck and restore the whole night on retry. Follow the [fresh session handoff](./tasks/titanic-sessions.md).

## Phase 2 · Local production authorized

The user requested continued development in [one session per milestone](./tasks/titanic-sessions.md). Start with [Ada at the lamp](./planning/phase-2.md#first-experiment) in the current checkout. This supersedes the earlier sequencing decision. Phase 1 release checks, recruitment authorization and player evidence remain open. Keep the London build and profiles separate.

## Phase 2 development plan · Titanic

The [development plan](./planning/phase-2.md#production-order) divides the proposed chapter into five playable deliveries. Start with [Ada’s crossing](./planning/phase-2.md#first-experiment). Compare arrival at +110 and +111 with Ivy and George’s fates held fixed. The [planning record](./tasks/titanic-development.md) covers reuse risks and the unmeasured estimate. Phase 1 verification and player evidence remain open.

## Phase 2 chapter · Titanic

The user chose Titanic for the first finished chapter. [Where You Left Me](./chapters/titanic.md) follows a second-class steward up the stair, through a playable evacuation and onto Carpathia. The player can change whether Ada, Ivy and George survive. The chapter names all five fates before acceptance. The [design record](./tasks/phase-2-titanic.md) separates the documented route from fictional timings and consequences. Verify the landing geometry, boarding calls, sightlines and three independent rescues, then revisit the design when Phase 1 evidence arrives. The [slice plan](./planning/phase-2.md) starts its performance test with Ada and Alf.

## Phase 2 planning · In-engine cutscenes

The [vertical slice plan](./planning/phase-2.md) includes an opening, personal moments, disaster, branching aftermath and epilogue. Reserve cutscene production for the selected Phase 2 chapter. *What we owe* serves only as a paper example in the [workflow](./engineering/cutscenes.md). The [task record](./tasks/phase-2-cutscenes.md) tracks tooling and review. Phase 1 verification and the playtest decision remain open.

## Phase 1 · What we owe 0.1.3 · pre-playtest candidate

Use `Builds/Play-0.1.3/Neverwas.exe`. The [archive record](./tasks/7.2.md) identifies both ZIPs and the remaining desktop pass. [2.4](./tasks/2.4.md) fixed time charged before control on retry. Three full-speed days lasted 720.006, 665.003 and 720.010 seconds. The second baseline restored the original result. [6.3](./tasks/6.3.md) passed the muted keyboard and large-text rehearsals. The [matrix](./chapters/first-playable.md#verify-the-candidate) has 13 passes and T14 partial.

**Next** · With an unlocked Windows desktop and Unity closed, run `python tools/visit.py 0.1.3 --qa` for the [release checks](./tasks/7.2.md). G07 stays open. [7.3](./tasks/7.3.md) records the isolated profile launcher, unused session sheets and [facilitator instructions](./playtesting/sessions.md). No recruitment, bookings or player observations. The technical rehearsal in [5.4](./tasks/5.4.md) is complete. Recruitment awaits authorization.

## Workspace move

The [move record](./tasks/move-to-d.md) covers the new working folder at `D:\GameDev\neverwas`, the compatibility link on C and the recovery ZIP. Keep the recovery ZIP while D reports Full Repair Needed.

## Phase 1 · Playable Windows build · What we owe 0.1.1

Open `Builds/Play-0.1.1/Neverwas.exe`. The [release record](./tasks/7.2.md) identifies the local archive. [Controls](./playtesting/controls.txt) are included. Use the [build record](./chapters/first-playable.md#4-build-record--m6m8) for the measured routes, test matrix and limitations. The integrated prototype covers M1–M6. Formal verification continues in [7.1](./tasks/7.1.md).

The first extracted player missed short automated Windows key presses. Version 0.1.1 routes discrete keys through the dialogue event stream. The new build started on Enter, waited on T and opened a conversation on E. Pausing, resuming and canceling kept 08:00:33. Confirming once changed it to 08:00:43. No outcome was recorded for the user.

**Next** · Repeat [2.4](./tasks/2.4.md) at normal pace and check muted navigation, sustained input, restarts and all four outcomes on the extracted release. Do not close [G07](./tasks/7.3.md) based on development automation. No invitations or bookings have been made. The [session protocol](./playtesting/sessions.md) and [8.4 decision criteria](./tasks/8.4.md) are ready. There is no player evidence yet.

## Phase 1 · M0 · What we owe

[The working chapter](./chapters/first-playable.md) places Kit in a fictional riverside household during the Great Fire of London. [0.1](./tasks/0.1.md) compared London and Halifax. [0.2](./tasks/0.2.md) established the district. [0.3](./tasks/0.3.md) gave Nell, Will and Joan their reasons to stay. [0.4](./tasks/0.4.md) rehearsed four outcomes. The six reviews cover the paper design. At the paper checkpoint all interactions, walking times and player reactions still needed testing.

**Original M0 handoff** · Measure the rail, shortcut, sight of the freight and cart clearance in [M1](./planning/prototype-plan.md#m1--walk-the-space--3-days). The long detour reaches the cutoff exactly. An informed walk can also finish both commitments with over eight minutes left. Test the wait controls and the value of staying to see people leave before extending the clock.

## Phase 0 · Browser review and setup

The [Phase 0 review](./tasks/phase-0.md) verified setup. The [local Chrome retest](./tasks/phase-0-retest.md) reached 0, 3 and 42 rescues in browser v2. Start fresh stalled the clock until a paid action and the identity prompt persisted after gate clearance. Compare new and restarted days in T09. Keep the Unity build free of objective prompts. Travel estimates and blind player behavior still need [separate checks](./tasks/phase-0.md#questions-for-the-first-playable).

## Parallel scenario and modeling work

The [scenario procedure](./design/scenario-creation.md) now has 22 stages and eight checkpoints. Keep the existing backlog order. Use G04 for the provisional district before G03 names the cast, then repeat affected walks and knowledge checks. The [parallel pipeline record](./tasks/parallel-pipelines.md) covers the revised assignments, tests and scope. The older [scenario record](./tasks/scenario-pipeline.md) describes the original six checkpoints.

Use the [generated waves](./engineering/development-guide.md#parallel-pipeline-work) to assign focused skills. Keep one [working worksheet](./templates/prototype-worksheet.md) per chapter and one Blender operator per live target. A reviewer checks the combined revision before dependent work proceeds. [Task 0.1](./tasks/0.1.md) shows how to compare two pitches before making the historical selection.

## Blender asset work

The six milestones now contain [15 production stages and 10 quality checkpoints](./engineering/3d-modeling.md). Keep a [checklist](./templates/model-checklist.md) per asset and declare conditional work before building. The [implementation record](./tasks/modeling-stages.md) covers specialist assignments and completion checks. The [earlier workflow record](./tasks/model-skills.md) documents creation and refinement routing.

Use the [project Blender MCP connection](./engineering/development-guide.md#blender-mcp) for assigned 3D models. One specialist operates the editor while a second reviews the saved revision. See the [connection record](./tasks/blender-mcp.md) for tested versions and limits. Asset production remains separate from M0.

## Planning and parallel specialist work

**Decision** Save the specification, execution plan, and evidence together in `docs/tasks/` for every task. Use two independent specialists for small changes and three for broader work. One lead owns integration. The plan names and counts agents, skills, and tools and connects each assignment to a testable result.

**Why** Single-file tasks still have independent questions about scope and regression. One writer and one verifier can address them concurrently without conflicting edits. Revisit the split if the observed workload or available capacity changes.

**Evidence** The [workflow record](./tasks/document-task-plans.md) covers saved plans and safe resumption. Run `python tools/nw.py plan --save` to locate the next numbered record. See the [first task](./tasks/0.1.md) for an example.

## Foundation · Project harness

**Decision** Use one local Git repository for the design, tools, and eventual Unity project. Keep one numbered backlog. The harness derives current progress from it, so moving between sessions requires no separate tracker.

**Boundary** The first playable still begins with M0. The named roles, clock, and interventions in the plan are design hypotheses. Unity project generation belongs to M1.

**Verification** Run `python tools/nw.py check` and the harness tests in [Development](./engineering/development-guide.md#verification-by-change). No game or player results are implied.

**Starting point** The [scenario worksheet](./templates/prototype-worksheet.md#1-chapter-choice--m0) preserves historical uncertainty before dialogue work.
