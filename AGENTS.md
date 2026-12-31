# Working on NEVERWAS

Build small, playable changes. Does understanding a person change the player's next decision? The user's scope takes priority over the backlog.

## Commits and branches

Use Conventional Commits with a lowercase type, optional scope and short imperative summary, e.g. `docs(workflow): explain task branches`. Choose the type by intent (`feat`, `fix`, `docs`, `test`, `refactor`, `perf`, `build`, `ci`, `style` or `chore`). Check the full message before committing. Omit Codex signatures, generated-by lines and any `Co-authored-by` trailer for Codex. Preserve human attribution.

Name new branches `<type>/<short-kebab-case-description>`, e.g. `docs/git-conventions` or `fix/retry-clock`. Pass `<type>-<description>` as the free-form worktree key. Keep numbered IDs and dedicated visual study assignments as described in the [workflow](./docs/engineering/workflow.md#task-worktrees). Never add a `task/` prefix or Codex branding to a new branch.

## Plan before editing

The lead uses [neverwas-plan](./.agents/skills/neverwas-plan/SKILL.md). Check sessions, task ownership, `git status --short`, `python tools/nw.py status`, `python tools/nw.py worktree list`, relevant inputs and the [project record](./docs/project-record.md). For read-only work preview without `--save` and share the plan in chat.

Every new writing task, even a small edit, gets [one linked worktree](./docs/engineering/workflow.md#task-worktrees). From primary main run `python tools/nw.py worktree prepare KEY` once. VQ3–6 use `vq prepare N` instead. Reuse verified assignments, including ongoing work in primary. Verify root, branch and owner, repeat startup checks there and share that absolute path. Stop on ambiguity, wrong checkout or missing inputs.

Before implementation or dispatch, the lead saves the specification and plan in one [task record](./docs/templates/task-record.md) under `docs/tasks/`. Update existing records in place. Record branch, base, path, scope, acceptance, failure and control, ownership, dependencies, checks and handoff. Count lead, specialists, skills and tools separately and explain assignments. Share the plan and record path.

## Context and staffing

Read current state, relevant sections and assigned skills first. Search history only to answer an open question. Link evidence, summarize output and preserve unresolved failures. Follow [context and staffing](./docs/engineering/workflow.md#staffing) for new briefs. Trivial wording gets self-review, isolated fixes one independent reviewer, small features two specialists and broad work three. Preserve existing assignments and protected pipelines. Limit concurrency without adding jobs. Report deviations.

For engineering work, use Ponytail's simplicity principle. Choose the smallest maintainable change that meets every acceptance criterion. During review, flag unnecessary abstractions, dependencies and duplicate code. Preserve creative ambition, historical detail, accessibility, tests and independent reviews.

Apply Caveman's brevity to routine progress, diagnostics, specialist returns and technical handoffs. Lead with the result or blocker, link detailed evidence and state what happens next. Cut repetition before cutting detail. Keep natural prose for user conversations, narrative, dialogue, historical research and visual critique.

Only the lead delegates. Give each specialist one field, goal, revision, files, risk, first check, acceptance and stop condition. One writer per file. Start independent assignments together within capacity. Integrate and verify each wave before dependent work. Repeat affected checks and an unchanged control if inputs change.

## Start each milestone with fresh context

Run authorized milestones sequentially in fresh threads in the correct checkout. Never fork, resume the parent or pass chat history or summaries. Set `fork_turns="none"` for all children including reviewers. Follow [handoff, fallback and retry rules](./docs/engineering/workflow.md#fresh-sessions-and-recovery). Save evidence, release writers and editors, check ownership and reconcile timeouts before launching. Never duplicate an uncertain successor.

### Before Midnight visual quality

Each visual milestone needs its own user-opened standalone sidebar chat. No child, side chat or fork. Only independent VQ2–6 Blender source studies may overlap. Follow [VQ procedures](./docs/engineering/vq-parallel.md) before planning or opening editors. Protect VQ2's chat, shared records, priority and default bridge 9876. Defer shared links for parallel harness and VQ3–6 work until one coordinator has release.

VQ3–6 claim the numbered study in its assigned tree before writing. Use the lead UUID including `--vq-owner`, one operator, only scoped VQ commands and assigned paths, approved corrected R2, render reservations, all stages, reviews and screenshots. Show each study before expansion. Creator acceptance and integration stay sequential. No shared scene, Unity or cross-study work.

## Build and verify

Reproduce defects when feasible. Start simulation changes with a failing test. Rehearse content decisions and consequences. Check callers, assets and tests. Inspect the integrated diff and new files. Run `python tools/nw.py check` and [relevant verification](./docs/engineering/development-guide.md). Require independent review after integration except trivial self-checks. Static checks cannot prove playability.

Record results, review, deviations, unverified behavior and next action. Update current state. Link consequential decisions, exits or interruptions from the project record subject to ownership. Mark only verified [backlog items](./docs/planning/prototype-plan.md#5-build-backlog) and recheck. Retain worktrees and evidence. No automatic merge, cleanup, push, publication, participant contact or unrelated edits.

## Design and engineering boundaries

The [concept](./docs/design/game-concept.md) owns player promises, the plan owns timing and T01–T14, [architecture](./docs/engineering/architecture.md) owns code boundaries. Preserve first-attempt success, world navigation and memory-led deduction. No clue gates, automatic journal, minimap or forced failure. One clock and attempt state own causality. Retry restores the day. Only explicit acceptance records outcomes.

Follow [specialist requirements](./docs/engineering/workflow.md#specialist-requirements) for chapters, cutscenes, cues, models, Passage builds and Titanic. Keep all independent scenario and model checkpoints. Use `NeverwasPrototype/` with paired metadata, one integrating owner for scenes, prefabs, packages and settings, and sequential Unity runs. Keep raw participant data in ignored `Local/` and generated outputs out of source control.
