# Task scenario-prevention

## Specification

**Goal** · Make the prevention direction in [Before Midnight](../chapters/phase-2-first.md) general guidance for future chapters. At d2daa41 the scenario procedure and generated G06 brief carry London’s four rescue results into new work, and architecture assumes the disaster always happens. Preserve the six existing replan changes in this working tree. Do not alter chapters, numbered tasks, historical reviews, builds or Unity.

**Behavior** · For each pitch distinguish the initiating event from the harm. Ask whether a plausible action can avert the event, what can still be prevented if it is fixed and what evidence supports the boundary. Compare the unaided outcome, meaningful partial intervention and fullest credible intervention. Preserve a first-visit solution based on current circumstances, investigation of cause and timing, a late fallback and visible consequences. Apply to direct actions and persuasion. No universal death count, unlock sequence, obligatory loop, or assumption that a natural hazard determines every loss.

**Acceptance** · Generate a full scenario plan, individual checkpoints, and a saved plan in a fixture. The design prompt and relevant assignments address prevention and mitigation, including action versus delayed acknowledgement. Walk a preventable accident and a fixed hazard through the worksheet. Challenge a prediction alone, timely action with a late reply, genuinely late action with a useful fallback and retry after prevention. Keep existing G01–G08, S01–S22, London comparisons, non-scenario plans and review validation compatible.

## Plan

**People** · One lead plus three fresh specialists in parallel. Verify D:/GameDev/neverwas and ownership here. Start from d2daa41 plus the existing replan.
- harness_engineer owns tools/scenario.py and tools/workflows.py only. Add actionable guidance to generated scenario briefs and affected specialist assignments. Preserve structure, counts, flags, validation and existing records.
- verification_engineer owns tools/test_nw.py only. Add targeted CLI fixture regressions for new and preserved behavior, check the failure before integration where possible, then retest.
- scope_reviewer works read-only. Identify the likely generalization failure independently and challenge the integrated revision including docs, skills, agents and CLI after edits.
- Lead owns this record, AGENTS.md, docs/design, docs/templates/prototype-worksheet.md, docs/engineering, relevant .agents/skills and .codex/agents, brief entry points and docs/project-record.md. Align the concept, procedure, workflow, templates and specialist guidance, then inspect all changes and run checks.

**Skills** · Three. Lead uses neverwas-plan for coordination and neverwas-scenario for the scenario workflow. Reviewer and verifier use neverwas-evidence for independent controls.

**Tools** · Five. PowerShell and Git for inspection and edits, Codex agents for separate assignments, nw.py for planning and checks, unittest for CLI regression coverage.

**Order** · Agree on stable intent with both engineers before integration. Lead edits guidance concurrently. Inspect generated plans against the worksheet, run the tool tests and repository checks, request final integrated review, resolve and repeat any failed comparison. No new chapter or milestone.

## Evidence and handoff

**Results** · One lead and three specialists completed the assignments above. The [concept](../design/game-concept.md#prevention-and-mitigation) owns the promise. The [scenario procedure](../design/scenario-creation.md#what-can-change), worksheet, workflow, development guide, architecture and cutscene guidance carry it from pitch through review. Updated AGENTS.md, README, ten skill files, seven role definitions, the [project record](../project-record.md), tools/scenario.py, tools/workflows.py and tools/test_nw.py. A draft initially landed in the previous replan record. Its original specification and plan were restored before dispatch, with the r3 review intact.

**Checks** · The verifier reproduced missing guidance in both full and G06 briefs before the generator change. The new preview and saved-plan test passed afterward. A concurrent run caught the missing README target while the workflow heading was being added. Retesting passed all 54 test_nw cases, then all 73 tests with `python -B -m unittest discover -s tools`. Temporary fixtures covered G01–G08, resumed records, G09 rejection and a docs-only control. The lead checked generated briefs, `python tools/nw.py check`, `python tools/nw.py check --scenario phase-2-replan` and `git diff --check`. Only Git line-ending warnings remained.

**Independent review** · The scope reviewer passed the integrated [cart and storm examples](../engineering/workflow.md#planning-a-chapter), worksheet, specialist guidance and CLI previews. In the cart example an unsupported forecast alone cannot secure the cart. A timely action still works with a late reply. A missed chance leaves time to help the stallholder. Retry restores the starting danger. The storm still arrives even if everyone reaches shelter. London 0.4 retains its four outcomes, B then A and the missed clue comparison. The reviewer checked all agent definitions as TOML.

**Decisions and next action** · The harness prompts for the design decision. Reviewers judge evidence and plausibility. No new approval gate, result quota or review schema. Existing saved briefs resume unchanged. Apply the guidance at the next chapter review. No Unity build, new historical claim or player test was part of this change.
