# Phase 0 · Browser prototype and project setup

## Specification

Turn [roadmap Phase 0](../planning/roadmap.md#project-timeline) into a repeatable review of the existing experiment and a setup check before [Phase 1, M0](../planning/prototype-plan.md#m0--rehearse-the-day-on-paper--2-days). Preserve the [current design](../design/game-concept.md), browser deployment, saved 0.1 plan and backlog. No chapter selection, Unity build or participant study.

- Separate observed behavior, original design descriptions and missing evidence for movement, timing, interaction, consequences and retry. Compare two actions on the same starting state if available. If the build cannot run, record the failure and a reproducible retest without inferring gameplay results.
- Map unresolved questions to specific first playable tasks or tests. Check how a newcomer could navigate without the earlier aids. Keep the old setting and interface out of the requirements.
- Demonstrate setup with status, preview, repository validation and harness tests. An unfinished scenario must fail strict review while remaining discoverable as the next task. Preserve the 0.1 record and all 35 open tasks.

## Plan

One lead owns this plan, browser access, integration, the roadmap link and project handoff. Three specialists start together from the existing concept v0.3, roadmap and prototype plan 1.0.

| Assignment | Scope | Return |
| --- | --- | --- |
| project_writer | Sole draft writer of the Phase 0 section in the roadmap | Steps, owners, evidence and exit condition, with an explicit path for unavailable evidence |
| verification_engineer | Read-only local setup and harness | Versions, regression suite, valid plan and incomplete evidence control, state before and after |
| playability_reviewer | Read-only design and test review | Browser comparisons, possible confounds and concrete Unity follow-ups, then an independent review of the integrated result |

Two skills. The lead uses neverwas-plan for ownership and sequencing. Reviewers use neverwas-evidence to check claims. Six tools. Everyone can inspect with Git and PowerShell. The verifier and lead run nw.py and Python unittest. The lead checks the supplied play link with web and the browser via CUA if needed.

Combine findings here, link this review in the roadmap, check the saved output independently and run nw.py check again. Hand the outstanding questions to the relevant Phase 1 tasks.

## Evidence and handoff

**Setup passed.** The three specialists worked in parallel as assigned. The project writer added the [review steps](../planning/previous-roadmap.md#phase-0--review-the-browser-prototype-and-setup). The verification engineer found Git 2.54.0.windows.1, Python 3.13.17, Unity 6000.3.30f1, Windows x64 support and a 3D template requesting URP 17.0.1. The actual package lock and first build belong to 1.1. Unity was never launched.

- `python tools/nw.py status` returned 0/35 with 0.1 next. `python tools/nw.py plan 0.1` previewed two waves. The verifier compared hashes of the backlog and saved 0.1 record before and after. Both matched.
- `python tools/nw.py check` passed for 35 tasks, 14 QA cases, 67 documents, 46 skills and 21 agents. The lead and verifier each passed all 59 tests with `python -B -m unittest discover -s tools -p "test_*.py"`. These checks cover the harness. Unity and participant checks remain unrun.
- `python tools/nw.py check --scenario 0.1` exited 1 on unverified G01 as expected. The task was still open and discoverable during setup.

### Browser retest · The Mountain Sleeps

On 2026-12-27 the [hosted game](https://unhappen-mountain-sleeps.kyle-groundlink.chatgpt.site) required sign-in. No account was selected. The [retest](phase-0-retest.md) used an isolated local copy of Sites v2, commit `039199fe28b0fc70838cb044d49b39d2c298d3bf`, in Chrome. The developer used the source, minimap and persistent journal. The hosted game was unchanged.

| Run from Home at 08:00 | Observed result |
| --- | --- |
| Ask Livia to leave immediately, ask about your life at 08:07 to earn one memory by 08:11, then let time expire using Wait | Livia refused at 08:07. At 11:00, 0/42 were rescued. Retry kept one memory. |
| Learn about the water from Julia and the animals from Titus, rewind, repeat the same request and lead the family through the gate | Livia agreed at 08:07. At 08:31, 3/42 were rescued. Retry kept three memories and cleared the family commitment. |
| Start fresh, use Wait, visit Julia, Aelius, Felix and Livia, then seek authorization at the forum and leave through the gate | The herald refused before Sabinus signed and agreed afterward. Decimus cleared the gate at 10:02. Attempt I ended at 10:07 with 42/42 rescued and four memories. |
| Reload the full rescue, retry and wait out the day | Reload restored 42/42. Retry kept four memories, cleared all five preparations and restored 08:00. At 11:00, 0/42 were rescued. |

**Clock defect.** Help → Start a new game → Start fresh left the clock at 08:00 through 14 seconds of movement. Wait advanced it to 08:10 and movement resumed ticking. After an ordinary retry a six-second walk reached 08:01. An independent in-memory timer test reproduced the freeze. In 2.4 and T09 compare every restart path before the first paid action.

**Misleading objective.** Even after the gate cleared, “Find out who you are” remained visible. Neither identity nor town knowledge was necessary to finish. Keep the Unity test free of objective tracking and check whether players recognize changed circumstances.

**Limits.** The completed route demonstrates feasibility under the observed clock defect. Repeated traversal timings and controlled fast versus slow reading remain open. These runs cannot establish unaided discovery, motivation to retry or Unity behavior.

### Questions for the first playable

The playability reviewer identified these risks. Follow the [numbered tasks](../planning/prototype-plan.md#5-build-backlog) and [verification matrix](../planning/prototype-plan.md#6-verification) for the checks.

| Question | Check in Phase 1 |
| --- | --- |
| Can a newcomer recover after missing a meeting? | In 0.2 and 0.4 trace the alternate route. In 1.4 measure the walk. In 3.2–3.4 follow a local direction to the moved person with no map or journal. Check stale prompts in T08 and repeat with muted audio in T13. |
| Can someone act without collecting a specific clue? | In 5.1 try direct inspection on a fresh profile with the document left behind. Current evidence should suffice for belief. Check both routes in T04–T05. |
| Does slow reading cost a rescue? | In 4.3 and T07 compare slow reading with skipping. Both completed exchanges should cost the same. Cancellation before commitment should leave the clock unchanged. |
| Does a rescue affect only its own attempt? | In 2.3–2.4 compare baseline, rescue and baseline again. Check people, proof and cues in T01 and T09–T10. Separately test preservation of an explicitly accepted result in 6.2 and T11–T12. |
| Does understanding someone motivate a return? | In 8.1–8.4 distinguish a voluntary retry with a new plan from a forced retry or deliberate acceptance. Only player observations can answer this. |

**Original setup review passed.** The playability reviewer checked this record, the roadmap and the [project record](../project-record.md), then confirmed the T08 check and the clarification that free cancellation applies before commitment. The lead inspected the files directly because the repository has no tracked baseline.

**Handoff** · [0.1](./0.1.md) compared two pitches. The [backlog](../planning/prototype-plan.md#5-build-backlog) owns the remaining Unity and player checks. No setting or timing target was selected from the earlier experiment.
