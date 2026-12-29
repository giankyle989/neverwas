# Working on NEVERWAS

Build small, playable changes. The deciding question is whether understanding a person changes what the player chooses to do next time.

## Plan every task before editing

The lead reads the request, inspects `git status --short`, runs `python tools/nw.py status` from the root, and checks the relevant files and [record](./docs/project-record.md). Follow the user’s scope even when it differs from the next checkbox.

Use [one linked Git worktree per new writing task](./docs/engineering/workflow.md#task-worktrees) across NEVERWAS, including small fixes, numbered work, docs, art, tools and Unity. Read-only reviews and previews can stay in place. Check the session list, task and `python tools/nw.py worktree list` first. From primary main run `python tools/nw.py worktree prepare KEY` with the task ID or slug. For Before Midnight VQ3–6 use `python tools/nw.py vq prepare N` instead. Work already underway in primary, including VQ2, can finish there.

Switch to the assigned root before saving the plan. Verify the branch and root, repeat startup checks there and give every specialist the same absolute worktree path. Reuse a verified assignment on resume. Stop on ambiguous ownership, missing inputs or a different checkout. Keep unrelated edits and private files in place. Record branch, base revision, path and handoff evidence. Keep the tree until integration and evidence retention are settled. No automatic merge, cleanup or push.

Before dispatch or implementation, save the **specification and plan for every task**, including small fixes, in one [task record](./docs/templates/task-record.md) under `docs/tasks/`. Run `python tools/nw.py plan <id> --save` for a backlog item or `python tools/nw.py plan --brief "..." --area docs --small --save <slug>` for a small documentation change. Choose the appropriate area and size. If a record exists, read and update it in place. For a user-requested read-only review, preview without `--save` and share the plan in chat.

The lead owns the record. Write testable behavior and constraints in **Specification**, then replace the draft in **Plan** with the actual assignments below. Share a brief summary in the conversation and give specialists the record path. Keep small tasks concise.

- **Outcome and proof.** State the intended change, what stays unchanged, acceptance criteria, and how to test a failure case.
- **People and ownership.** Count the lead and subagents separately. Name each specialist, the question or deliverable they own, allowed files or read-only scope, and dependencies.
- **Skills and tools.** List the distinct skills and tools by name, give a count for each category, and explain who needs each and why. Use zero when none apply.
- **Order and handoff.** Identify work that starts together, dependent steps, checks, and the owner of the integrated result.

## Start each milestone with fresh context

Use one fresh session per authorized milestone. Start a new thread in the correct NEVERWAS checkout. Never fork or resume the parent, attach its transcript or summary, or ask a child to read earlier chats. Always set `fork_turns="none"` for child agents, including reviewers. Give each session just its goal, checkout, task record and relevant paths, ownership, verified starting point, immediate risk, first check, acceptance criteria and stop condition.

Before handing off, save evidence on disk, release the assigned writers and editors, and check for an existing owner in the task record and session list. Recheck after a timeout. Verify the new session's Git root and ownership before edits. Outside Before Midnight visual quality, if the app cannot start a thread in this checkout, use a fresh child session here with `fork_turns="none"` for the milestone implementation. Keep the parent to coordination and verification. Record the fallback and leave any superseded approval pending. Never change permissions, use a different checkout or launch a duplicate. If blocked, record the blocker and recovery step.

An active or uncertain successor blocks a second launch. Only supersede a blocked request after verifying it has done no work and recording that it has no write assignment. A delayed session must recheck ownership on startup and stop if superseded.

Run milestones sequentially except for the source studies below. Start only work the user has authorized. Within a milestone, dispatch the specialist waves below with separate briefs.

### Before Midnight visual quality

Use one user-opened standalone sidebar chat per visual milestone. Never substitute a child, side chat or fork. Only independent Blender source work for VQ2–6 may overlap. Follow [parallel production and prompts](./docs/engineering/vq-parallel.md) before planning or launching an editor. Preserve the existing VQ2 chat, its default Blender MCP on 9876 and its ownership of shared records. Do not restart it or claim its files.

For VQ3–6 check the session list and the assigned task, then claim the matching number from its linked worktree with `python tools/nw.py vq` before writing. Use the lead chat UUID throughout, including `plan --vq-owner`. One operator per milestone uses only the scoped VQ commands for Blender MCP, including reconnect and reopen. Never use the default bridge for these studies. Keep all writes to the assigned task, source and artifact trees and harness-managed local files. Preserve corrected R2 and use approved inputs only. Reserve expensive renders and honor VQ2 priority.

Keep all model stages, independent reviews and screenshots. Show each study before expansion. Defer shared record links for VQ3–6 and parallel harness work to one coordinator after VQ2 releases those files. Creator acceptance, integration and dependent checks proceed in order. No shared scene, Unity, later milestone or cross-study edits under this exception.

## Match staffing to the task

For new unnumbered tasks use the [staffing options](./docs/engineering/workflow.md#staffing). A trivial wording or link edit can use `--scope trivial` with the lead alone. For a low-risk isolated fix use `--scope isolated` with the lead implementing and one independent [specialist](./docs/engineering/development-guide.md#specialists) reviewing. Otherwise launch two specialists in parallel for small work or three for broader work. Keep existing plans and specialist pipelines intact. Review the actual edit after it lands. Use further waves for additional fields or dependencies.

Each subagent focuses on one field, stays within its assignment, and returns findings or changed paths, evidence, and remaining uncertainty to the lead. Only the lead delegates. Subagents do not recursively plan or spawn teams. Give each file one writer at a time. If the environment limits parallelism, state the constraint, use available slots, and cover remaining work in sequence. Report actual staffing and material changes to the plan.

For [scenario and modeling work](./docs/engineering/development-guide.md#parallel-pipeline-work), dispatch each planned wave together. Give specialists their assigned skill, revision, input and expected result. Integrate and verify the shared revision at each handoff before downstream work. If inputs change, reopen affected checks and preserve a comparison that should stay unchanged.

## Build, verify, and hand off

For new Titanic work see the [local workflow tools](./docs/engineering/workflow.md) for timed checks, captured frames and fresh handoff validation. Keep milestone sessions sequential outside the visual source exception and context limited to the task.

For every Passage performance build, opening `Passage.exe` must run the [automatic test](./docs/tasks/passage-auto.md) without key presses and produce one `data.csv` for the user to send. Keep manual controls available. Update the build identifier and stage descriptions with each release. Verify the extracted package and check that an interrupted run cannot publish partial results.

1. **Build.** Reproduce a defect before fixing it where feasible. For simulation changes add a failing test, make it pass, then improve structure. For content rehearse the player’s decision and its consequences. Carry the change through its callers, assets, and tests.
2. **Integrate and verify.** The lead reconciles specialist results, inspects the combined diff and new files, and runs `python tools/nw.py check` plus the relevant [checks](./docs/engineering/development-guide.md). A static check alone cannot establish playable behavior. Report what ran, failed, was skipped, or was blocked.
3. **Hand off.** Update **Evidence and handoff** in the same task file with actual changes, checks, independent review, deviations, remaining gaps, and the next action. Link the task from the [project record](./docs/project-record.md) for a milestone exit, consequential decision, or unfinished handoff. Mark only verified items in [the backlog](./docs/planning/prototype-plan.md#5-build-backlog) and rerun `python tools/nw.py check` after changing it. Summarize results and limits to the user.

## Design and engineering boundaries

- The [concept](./docs/design/game-concept.md) owns player promises. The plan owns tasks, timing hypotheses, and T01–T14. [Architecture](./docs/engineering/architecture.md) owns code boundaries. Reconcile conflicts at their source. A provisional tuning value is adjustable.
- Preserve first-attempt success, world-based navigation, and memory-led deduction. No clue gates, automatic journal, minimap, or forced failure. NPCs can require evidence that exists now.
- For every chapter, ask [what the player can prevent](./docs/design/game-concept.md#prevention-and-mitigation). Offer prevention where credible. Explain any fixed hazard and identify which losses can still be avoided. Compare the unaided day, partial help and fullest credible intervention. Keep a useful response playable after a missed chance.
- For chapter work follow [scenario creation](./docs/design/scenario-creation.md) with [neverwas-scenario](./.agents/skills/neverwas-scenario/SKILL.md). Keep the working design in the chapter worksheet. For [checkpoint tasks](./docs/engineering/development-guide.md#scenario-reviews), record independent review in the task file and run `python tools/nw.py check --scenario <id-or-slug>` before closing.
- For cutscenes use `--area cutscene` and [neverwas-cutscene](./.agents/skills/neverwas-cutscene/SKILL.md). Follow the [production stages](./docs/engineering/cutscenes.md) through the requested delivery. Keep changes to chapter rules with the scenario team. Compare watching and skipping from the same state.
- For navigation, interaction, visual or sound cues, consult the [Hypercho dictionary workflow](./docs/engineering/development-guide.md#game-design-dictionary) when it helps answer a concrete design question. Use generic public terms only. Verify the proposed behavior in NEVERWAS.
- For new models use `--area blender --model create` and [3d-model](./.agents/skills/3d-model/SKILL.md). For corrections use `--area blender --model refine` and [refine-model](./.agents/skills/refine-model/SKILL.md). Use plain `--area blender` for inspection or export.
- Follow the [15 modeling stages and 10 checkpoints](./docs/engineering/3d-modeling.md). Set delivery and additional stages before dispatch. Keep one [checklist](./docs/templates/model-checklist.md) per model in the record. Independently review the blockout before detailing and the reopened result at delivery. Run `python tools/nw.py check --model <id-or-slug>` before reporting completion.
- Assign one `blender_specialist` to operate [Blender MCP](./docs/engineering/development-guide.md#blender-mcp) and one `asset_reviewer` to check saved evidence independently. Verify the target scene before editing. The Unity integrator owns import settings and scene integration.
- One clock and one attempt state own causality. Views present consequences. Retry restores the day. Only explicit acceptance records an outcome.
- Use `NeverwasPrototype/` for Unity. Keep Unity metadata paired with assets. Keep raw participant data under ignored `Local/`. Leave generated files out of source control.
- Keep scenes, prefabs, package changes, and project settings under one integrating owner. Run Unity against the same project sequentially.
- Check scope before broad changes. Do not publish, contact participants, push, or overwrite unrelated changes as a side effect of a local task.
