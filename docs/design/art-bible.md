# NEVERWAS · Art Bible

**Art standard · Semi-realism.** Use [The Last Letter](../tasks/letter-realism.md) as the reference for characters, clothing, props, interiors and lighting. The [full-body clerk](../../art/letter-clerk.md) and [post office](../../art/letter-office.md) show the intended level of detail at the counter and across the room. London and Before Midnight examples below describe earlier studies.

**Creative direction · Edition 2**
[Before Midnight in practice](../chapters/before-midnight-art.md) · [Game concept §7](./game-concept.md#7-art-and-audio-direction) · [Title and HUD study](./interface/README.md)

A man lifts his hand in a crowded room. Across the room a woman takes a little too long to wave back. We need to see the joke from a doorway, hear the room continuing around them and recognize that same hesitation hours later, when the two might never meet again.

That is the scale of a performance in NEVERWAS. An entire street, hall or ship can be in motion around it.

## What carries across eras

| Status | Direction |
| --- | --- |
| **Chosen** | First-person historical play in semi-realism. The Vanishing Record as the face-free title. A quiet contextual HUD with numbered actions and a visible countdown for brief opportunities. Players can act on what they remember, including on a first visit. |
| **Current reference** | [The Last Letter](../planning/roadmap.md#visual-review) sets the standard for a close interaction. [Passage 12 Native](../tasks/passage-12.md) sets the visual comparison for the moving crowd and hall. The [offline study](./interface/index.html) establishes the menu composition, focus and type treatment. Each demonstrates part of the experience. |
| **Proposed here** | Chapter-specific colors, lenses, performance detail, audio palette, mix priorities and quality targets below. Review them against a face, a working room and the return to that room. |
| **Still open** | Final hardware floor, production budgets, casting, languages, typography licenses, art for each era and the treatment of later returns. The [concept](./game-concept.md#decision-status) owns player promises. |

### The Vanishing Record

![Existing title backdrop showing ivory sheets in cold light with dark space on the left](./interface/record.png)

*Existing background plate.* In the [moving study](./interface/index.html), the loose sheets lift, break up and gather again. The title and controls stay still. With motion disabled one curl of paper still catches the light.

Keep the left side dark enough to read at a glance. No faces, figures, dates, recognizable disaster, written prophecy or hint of a retry. Save the first human voice for the person addressing the player. Once inside a chapter, leave the paper effect behind. Let a recently occupied chair, a sound returning at the same moment or a hand that finishes a different gesture carry the idea of change.

### The test for another era

Start each location with one ordinary task, one social boundary and one repeated sound. Sketch the room before and after intervention from the same standing position. Draw the third version where the danger was averted, or where the people got clear of a hazard that still arrived. Keep the physical cause of each difference visible.

| Compare | A London workroom study | A shipboard supper study |
| --- | --- | --- |
| Who belongs here? | A worker turns a cuff to the light and keeps a space clear at the bench. | A waiter angles the tray to pass between chairs. A diner makes room. |
| What makes the space familiar? | Side light on pale cloth, the edge of a bench, the stop and start of shears. | Light along a glass rim, the service aisle, the small pause before a plate is set down. |
| What changes on return? | The same hands can be occupied with a different job. Check the chapter’s actual prop state. | The elbow passes through empty air if the glass moved. At a safe breakfast the woman who made him wait waves first. This time he takes his time. |

These are composition exercises. Take the period, actions and costs from the chapter in production. Avoid giving every century the same smoky interiors, brown clothes or orchestration.

## Picture and space

**Semi-realism across eras.** Use human proportions and convincing weight. Simplify small shapes until the direction of a glance, the construction of a tool and the edge of a stair survive movement at play distance. Keep asymmetry in faces, tailoring and posture. Reserve the finest detail for things that come close enough to handle. A player should be able to tell linen from painted wood at arm’s length and a familiar walk from across a hall.

The player sees a person and the things they handle in the same light. In The Last Letter, follow the window reflection along the walnut, the brass lip of the tray and the clerk’s cuff. Keep the red seal distinct as the paper moves between the hands. In another era, choose the materials, light sources and signs of use that fit that place.

**Choosing what to simplify.** Start with the [layered A-pose source](../engineering/3d-modeling.md#character-creation). Make lighter copies for the distances where each figure appears. Protect the eyelids, mouth, fingers, garment edges and silhouette. Use surface detail for fine grain, weave and wear. Compare each copy to the full model at the same camera distance, resolution, light and point in the gesture. A broken blink or a gap between hand and prop disqualifies that copy at that distance. Record exported triangles for the entire dressed figure and measure the cost in the scene.

### Palette and light

The screen samples come from the [study stylesheet](./interface/study.css). The environment samples are proposed starting colors for a painted key frame, before grading. Choose local pigments and finishes from each chapter’s research.

| Role | Sample | Where it belongs |
| --- | --- | --- |
| Interface ink | `#080E10` | Quiet ground under active text. Preserve shadow separation in the world. |
| Interface ivory | `#FFF3DC` | Main reading color. The title uses the slightly softer `#F6EBD8`. |
| Interface gold | `#EFC993` | Short focus mark and speaker name. Pair with position, label or shape. |
| Indirect daylight | `#879BA1` | Cool reflected color in a recess or under an overhang. |
| Worn pale cloth | `#D8CCB4` | A broad light shape against a darker body. Keep folds below clipping. |
| Fired clay | `#905947` | An example of an era-specific accent. Choose one dominant local accent for a busy view. |

1. **Build the room in grayscale.** From the entrance separate the near frame, the person doing the work and the next landmark. Turn around. The exit should still have a shape and a sound.
2. **Give light a source.** Decide what can enter through a window and how a lamp is powered, fixed and maintained. Let light fall off across the room. A hand should remain distinct when it crosses both the face and the wall behind it.
3. **Expose for the decision.** Walk from bright to dark with the key gesture already in motion. Adjust the practical light, bounce or backdrop if exposure hides the gesture. Keep the unlit route readable at low settings. A ring of light following an important NPC gives away too much.
4. **Keep history local.** Record date, place, function and confidence for each reference. Distinguish an original object, a related example and a reconstruction. Mark invented joins on the layout. Get permission separately before reproducing imagery or recordings.

### Characters, clothing and objects

| Viewing distance | Invest in | Reject on review |
| --- | --- | --- |
| Across the space | Head and shoulder contour, gait, how weight is carried, occupation and companions. Repeat two traits after a coat or equipment change. | Recognition depends on a single hue. Two adjacent strangers share a face, idle or turn in sync. |
| Conversation | Eyelids following gaze, cheek and jaw movement, a clean lip silhouette, collar clearance, hands with credible joint limits. | The listener freezes until their line. Eyes lock onto the camera through walls. Speech continues after interruption. |
| Contact | Grip, finger clearance, hinge and latch positions, compression of soft materials, a plausible path into and out of the action. | Sliding wrists, pasted shadows, worn edges on untouched surfaces or a prop that resets between views. |

Design clothes from the body outward. Draw how each layer fastens, what the pockets hold, who launders it and what happens when its wearer sits or reaches. Represent means, work, age and personal taste separately. Avoid treating cleanliness, posture or accent as a shortcut to character.

Block architecture around a human body carrying something. Test two people passing, a turn with an obstructed view and a return in the opposite direction. Build a reusable kit for repetitive bays, doors and trim. Give a real use to the exceptions that people navigate by. Keep distant decoration quieter than the surface behind a hand.

**Surface proposals.** On timber, follow the grain around joints and put polish where hands touch. On metal, shape the highlight with the turned edge and vary roughness at the grip. Make weave follow seams. Paper curls where held and rests against its support. Use thickness, rim reflections and contact shadows to keep glass visible. Compare dry and wet areas by reflected light and boundary shape. Check a neutral turntable, the actual light and a moving view before adding grime.

## Performance and camera

**Direct the task first.** Give the actor a destination, an object or person to attend to and a reason to stop. Play the same action once unobserved, once interrupted and once after receiving help. Keep the preparation and change the response. When a character agrees to help, their feet and attention should eventually go where they promised.

- **Body.** Shift weight before stepping. Plant feet on each tread, let a load lead the turn and settle a coat after the body stops. Preserve foot contact and route speed across animation changes. At a bottleneck show who yields, who checks behind and who keeps moving.
- **Face.** Let the eyes find the subject, then the head and shoulders. Use a blink, a delayed reply or an unfinished breath sparingly. Check the reaction without dialogue, then with speech and captions. An expression can invite an inference. It cannot confirm a hidden state.
- **First person.** Look and locomotion stay with the player during investigation, exchanges and local danger. Try a 75° horizontal field of view at 16:9 as a layout comparison, with adjustment. Check narrow and wide views before locking reaches. Keep seated eye height, standing clearance and interaction range coherent. Offer a stable horizon, independent look sensitivity and reduced bob, shake and camera motion.
- **Cinematography.** Prefer a playable entrance and a clean line of sight to a reverse angle. For a necessary insert, board the last controlled view and first view back. Keep the gesture on the same side of the frame, reserve caption space and cut on a change the player could remember. Avoid forced pans, surprise zooms and focus blur over competing actions.

### Atmosphere and effects

Start with clear air. Add dust only where a source and a beam can reveal it, smoke where it changes visibility, spray where it strikes a surface. Let effects begin and end with their causes. Test the prevented version for leftover particles, sounds, decals and camera impulses. Keep suffering at human distance. Show the effort to reach someone and the later absence without lingering on injury.

Start the grade with natural skin, readable dark fabric and a stable white surface. Let bright fixtures bloom a little if the edge of a hand still reads. Default to no chromatic fringe, full-screen grain, motion blur or heavy vignette during play. Compare still and moving frames with effects off. Losing a cheaper reflection must leave another way to read the action.

## How the world sounds

**Proposed mix.** At the door hear the room. Inside, pick out one task and the nearest exchange. In a changed room listen for the missing task. Build the ambience from separate beds, local sources and occasional events so that removing a person also removes their footsteps and work.

| Layer | Direction | Test |
| --- | --- | --- |
| Speech | Keep the addressed voice intelligible above room tone. Place incidental voices in the scene and soften them through doors. Give overlapping lines a clear order of importance. | Walk away halfway through an answer. The speaker stays behind. A caption follows the audible thought without disclosing another room. |
| Work and movement | Match sole, floor, pace and load. Time a scrape to contact. Vary distance and rhythm before adding volume. | With eyes closed, distinguish a nearby stop from a departure. Muted, identify the same change by posture or caption. |
| Crowd and danger | Layer a room murmur, a few localized exchanges and individual near voices. Thin competing layers for a crucial call. Preserve the sound of routine among people still working. | At the busiest crossing, hear who called and see whom they addressed. No repeated scream loop or warning tone that reveals a deadline. |
| Music | Try a small original acoustic ensemble. Carry a question across eras by leaving a phrase unanswered, then change instrumentation and pacing for the place. Allow long stretches of ordinary sound. | Remove the score. A player can still discover danger and recognize the outcome. No musical reward for an input, hidden condition or rescue total. |
| Silence | Withdraw specific sources. Leave air, movement or breathing where they still exist. | A machine stopping should sound different from muting the game. |

**Voice direction.** Cast for the relationship and research dialect with speakers familiar with it. Record names, languages, pronunciation and what the listener can understand. Give performers the line they just heard, their task, addressee, distance and the fact they still lack. Capture a private, projected and interrupted version where needed. Keep a short alternative for repeat exchanges. Match facial timing to the chosen take. Provide translation review, localized retiming and distinct captions for speech and essential non-speech events. Keep music, speech and effects independently adjustable.

## Interface and access

Carry the serif, ivory and short gold mark from the title into the [minimal HUD](./interface/README.md). At rest show the room. A small point and ring attach to the relevant hand, sleeve or object. Leave faces clear. Put the active verb low left and attributed speech near the lower center. With multiple actions show stable numbers. Retire an impossible action without renumbering the others.

Use one thin line and legible seconds for a closing opportunity. Show only the time left on arrival. Keep prompts steady, make the line static under reduced motion and support Extended and Unlimited. A highlight makes no choice. The [current chapter plan](../planning/phase-2.md#decisions-and-countdowns) owns individual durations. Reading, deliberating over dialogue and keeping an outcome are untimed. Clocks and signs belong in the world. Keep the route, deduction and rescue count out of the overlay.

- Make settings available before speech or motion. Support keyboard navigation, visible focus, alternative bindings, pause, large text, a solid backing, plain speech type and a steady optional center dot. Preserve the focused object on return if it still exists.
- Aim for at least 4.5 to 1 for ordinary text over the brightest and darkest frames. Test enlarged and translated lines together with three actions. Stack or move the timer before covering a face, a hand or the path ahead. Offer readable inspection and an equivalent for spoken clues.
- Test muted, in grayscale, with motion reduced and with music off independently. Name the perceivable source and direction of significant sounds. Keep unknown identities, hidden actions and offscreen outcomes unknown. No flashes or color-only warnings.

## Quality and production review

**Proposed comparison target.** Use Unity 6 LTS and URP. Compare native 1920×1080 and 1280×720 at the same camera, exposure, population and event time. Aim for 60 fps with 16.67 ms per frame. Record frame-time distribution, worst interruptions and frames over budget alongside CPU, GPU and memory cost. Report hardware, power, render scale and active features. Hardware requirements remain open.

[Passage results](../project-record.md#phase-2--passage-12--sustained-crowd-rendering) show why averages alone are insufficient. The UHD 630 AC study averaged 37.72 fps at 1080p and 65.03 at 720p, with 7,192 late frames at 720p. This is a closed rendering study. Chapter play, dialogue, crowds reacting to one another and transitions still need their own evidence.

| Review view | What must survive | First savings to try |
| --- | --- | --- |
| One face and a hand at conversation distance | Eye direction, mouth closure, grip and contact shadow | Background material layers and distant animation detail |
| A walking turn through a busy doorway | Landmark, distinct silhouettes, footing and uninterrupted identities | Distant meshes, hidden surface work and reflection refreshes |
| A changed room with active captions | The same relationship, changed action, readable type and no stale effects | Decorative particles, bloom and costly full-screen effects |

Set triangle, texture, material, rig, voice and memory budgets from the closest view and the number visible together. Keep simulation, timing, route access, voices carrying evidence and actual population intact when lowering quality. Compare the same moment moving and paused. Flag any silhouette pop, missing hand, caption collision or change in who arrives.

**Production handoff.** For each approved model use the [15 stages and 10 checkpoints](../engineering/3d-modeling.md#quality-checkpoints), with a [checklist](../templates/model-checklist.md), source references and a named delivery scope. Review the blockout at C02 before detailing. Check material under neutral and scene light at C08, deformation at C09 where applicable and the reopened result at C10. For a cut, use the [nine production stages](../engineering/cutscenes.md#production-stages) and compare watch, skip and interruption at the same state. Save the references, revision, cost, unchanged control and remaining uncertainty together.

**Review in each era.** Compare two versions of the same glance, one with more surface detail and one with simpler shapes. View each in motion from the doorway, then close up and muted. Choose the treatment that lets someone describe who was waiting for whom. Check how local clothing, architecture and daylight affect that reading in each new setting.
