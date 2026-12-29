---
name: neverwas-plan
description: Plan and coordinate every lead-owned NEVERWAS task, including small fixes, research, and documentation. Assigned specialists follow their brief without launching more agents.
---

# Plan the work before making changes

Follow [task worktrees](../../../docs/engineering/workflow.md#task-worktrees) for all new writing tasks. Check the task, session owners and worktree list. Prepare once from primary, then verify the assigned root and branch before saving. Use the [special VQ3–6 procedure](../../../docs/engineering/vq-parallel.md) for those studies. Existing active assignments stay in place. Record the absolute root, branch and starting revision and give all specialists the same root. Keep the worktree and local evidence available for handoff.

Read the [working agreement](../../../AGENTS.md) and inspect the relevant files. From the root, run `python tools/nw.py plan <task-id> --save` for numbered work. For unnumbered work choose the area, size, and a unique short name, as in `python tools/nw.py plan --brief "Correct a heading" --area docs --scope trivial --save correct-heading`. Omit `--save` and its name for a read-only preview.

Open the saved [task record](../../../docs/templates/task-record.md) in `docs/tasks/` before dispatch, including for small tasks. Resume an existing record from its evidence and next action. Check it against the current request and working tree. Write the specification and refine the plan below before any implementation. Record changes of scope and why. Share a concise summary and pass the path to each specialist. If the user requires read-only work, keep the plan in the response.

- **Goal and proof** — State the observable result, scope, acceptance check, and one failure to guard against.
- **People** — Count the lead separately from the subagents. Name each specialist, their distinct question or deliverable, owned paths or read-only scope, and expected evidence.
- **Skills and tools** — Give separate counts of distinct skills and tools, including this skill. Name each and explain its purpose and who uses it. Count a shared tool once regardless of calls.
- **Sequence** — Identify independent work, prerequisites, handoffs, and who runs the integrated checks.

## Plan a scenario

Use [neverwas-scenario](../neverwas-scenario/SKILL.md) and the [review commands](../../../docs/engineering/development-guide.md#scenario-reviews). Tasks 0.1–0.4, 7.3 and 8.4 include their assigned review. For unnumbered design work use `--area scenario` and narrow a revision with `--scenario G03` or other affected paper checkpoints. Keep the review table when replacing the draft.

Include [what can change](../../../docs/design/scenario-creation.md#what-can-change) in the specification. Name the unaided outcome, a useful partial intervention and the fullest plausible change. If the event is fixed, record why. Assign the late fallback and an unchanged control.

Use the generated [parallel assignments](../../../docs/engineering/development-guide.md#parallel-pipeline-work) for the selected stages. Name one chapter writer and assign each [independent check](../../../docs/design/scenario-creation.md#quality-checkpoints). Recheck every stage in the group on the same revision before running `python tools/nw.py check --scenario <id-or-slug>`.

## Plan a model

For [3D modeling](../../../docs/engineering/3d-modeling.md), add `--area blender --model create` for a new asset or `--area blender --model refine` for a correction. Set `--delivery` and repeat `--stage` for additional or affected stage IDs. Without affected IDs, refinement plans cover diagnosis only. Replan before editing. New model records include a [quality checklist](../../../docs/templates/model-checklist.md) for 01–15 and C01–C10. On resumption preserve earlier findings and update assignments and checklist in place.

Use [specialist waves](../../../docs/engineering/development-guide.md#specialists) for research, art direction, technical art or materials where needed. Keep one Blender operator. Schedule independent review at C02 before detailing and C10 on reopened evidence. Record exclusions with reasons, repeat affected checks after changes and run `python tools/nw.py check --model <id-or-slug>` before closing. Inspect the actual evidence separately.

## Dispatch and integrate

Use [scope-based staffing](../../../docs/engineering/workflow.md#staffing) for new tasks. A trivial wording or link edit gets a lead self-check. An isolated low-risk fix gets one independent reviewer alongside the lead. Otherwise launch two specialists concurrently for small work and three for standard work when available. For a read-only request, divide the evidence by field. Give each specialist one focused brief and exclusive write ownership. Only the lead delegates.

Use later waves for dependent work or additional fields. If capacity is limited, use available slots, let the lead handle uncovered work, and disclose the actual staffing. Never count a proposed assignment as a completed review.

Collect each specialist’s findings, changed paths, checks, and uncertainties. Inspect the combined changes and run the [relevant checks](../../../docs/engineering/development-guide.md#verification-by-change). Except for trivial self-checks, have a specialist who did not write the change [challenge the integrated result](../neverwas-evidence/SKILL.md) against the agreed failure case. A concurrent review of the baseline alone cannot verify the final edit.

Resolve disagreements against the request and observed evidence. After a correction, rerun affected checks and have the reviewer recheck the corrected result. If only self-review is possible, disclose it. In the same record, update **Evidence and handoff** with actual assignments, results, differences from the plan, unverified behavior, and the next concrete action. Link interrupted work from the [project record](../../../docs/project-record.md). Report the result to the user.
