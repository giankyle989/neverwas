---
name: neverwas-plan
description: Plan and coordinate every lead-owned NEVERWAS task, including small fixes, research, and documentation. Assigned specialists follow their brief without launching more agents.
---

# Plan the work before making changes

Use the [working agreement](../../../AGENTS.md) for ownership, startup and verification. Follow [worktree preparation](../../../docs/engineering/workflow.md#task-worktrees). Work only in the verified assignment.

Run `python tools/nw.py context KEY` to resume a task. Verify current state against files and sessions. For legacy records, read the specification, relevant plan and applicable evidence. Never infer ownership from a historical instruction.

- Start with the [roadmap](../../../docs/planning/roadmap.md) and default status. Use numbered tasks only for explicit historical requests.
- For briefs use `python tools/nw.py plan --brief "Correct a link" --area docs --scope trivial --save docs-correct-link`. Select [staffing and capacity](../../../docs/engineering/workflow.md#staffing) for the actual risk.
- For read-only reviews omit `--save` and the slug. Keep the plan in chat.
- For chapters, cutscenes and models follow [specialist requirements](../../../docs/engineering/workflow.md#specialist-requirements) and [parallel assignments](../../../docs/engineering/development-guide.md#parallel-pipeline-work). Preserve checklists. Diagnose a correction before choosing affected stages.

For engineering tasks, trace the affected callers and behavior first. Check whether existing behavior already meets the request, then consider configuration, an existing component or a standard library before adding code. Record the choice and why it suffices in one sentence in the existing Plan. If a simpler option fails, name the constraint it violates. For example, reject a shared cache that would carry attempt state across retry.

Replace draft assignments with actual ownership, dependencies, evidence, limits and distinct resource counts before dispatch. Keep one `role | skill | assignment` row per job for `context KEY --role ROLE`. Disambiguate with `--wave N`. Include the absolute checkout, shared input revision and stop condition. Verify the result independently with [neverwas-evidence](../neverwas-evidence/SKILL.md) except for trivial self-checks. Update current state and evidence in place. Record what ran and what remains uncertain.
