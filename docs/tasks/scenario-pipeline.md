# Scenario creation pipeline

## Specification

Make scenario creation repeatable from two setting candidates through an evidence-based chapter decision. Keep the [prototype plan](../planning/prototype-plan.md) authoritative for the backlog, tuning and playtest criteria. Preserve one chapter worksheet, private raw notes, first-attempt viability and independent NPC decisions. No selection, production, player contact or backlog completion here.

Use 12 stages in pairs. G01 covers S01 historical comparison and S02 player role and stakes (0.1), G02 S03 unchanged day and S04 walkable district (0.2), G03 S05 people and S06 interventions (0.3), G04 S07 clues and S08 timed rehearsal and aftermaths (0.4), G05 S09 playable translation and S10 build verification (7.3), G06 S11 blind observations and S12 revision and decision (8.4). Each checkpoint has a reviewer, evidence, failure response and handoff. Revisions reopen affected evidence. Paper, build and player evidence stay separate.

Check that plans include the relevant checkpoint, open drafts pass ordinary checks, and strict checks reject missing, incomplete or incorrectly scoped evidence. Test successful completion on disposable fixtures. Preserve existing edits on resume, unrelated plans and model workflows.

## Plan

One lead integrates the [procedure](../design/scenario-creation.md), project guidance, agent definitions, skills, this record, 0.1 and project record. Three subagents start together.

- `project_writer` owns only the prototype worksheet, mapping stages to usable evidence fields without duplicating task status.
- `harness_engineer` owns production Python in tools for planning, saving and validating scoped scenario reviews.
- `verification_engineer` owns harness tests, derives independent negative cases and reviews the integrated result after changes.

Four skills cover this work. The lead uses `neverwas-plan` to coordinate and `skill-creator` to update guidance. Content owners use `neverwas-scenario` for constraints. Reviewers use `neverwas-evidence` for failure controls. Six tools cover Git for baseline inspection, PowerShell for local reads and commands, apply_patch for edits, nw.py for planning and checks, unittest for regression fixtures and quick_validate.py for lead skill checks.

Agree checkpoint IDs before parallel work. The lead reconciles the worksheet, procedure, generated plans and roles, runs project checks and tests, obtains an independent review, then records results and the next action.

## Evidence and handoff

**Delivered** · One lead and three parallel specialists as planned. The writer mapped the [worksheet](../templates/prototype-worksheet.md) to S01–S12. The harness engineer added scope, planning and review checks in `tools/scenario.py`, `tools/nw.py` and `tools/planning.py`. The verification engineer added regression fixtures in `tools/test_nw.py`. The lead integrated the [procedure](../design/scenario-creation.md), [commands](../engineering/development-guide.md#scenario-reviews), project entry points, planning and scenario skills, five existing agent briefs and the pending [0.1 review](./0.1.md).

**Review and corrections** · Independent checks identified a false positive when an unrelated document mentioned the heading and missing specialist guidance for narrow or combined reviews. Heading detection now matches standalone headings. After the tooling handoff the lead routed individual G02 and G04 briefs to layout and rehearsal teams and named later review assignments for mixed scopes. Added regression coverage for role selection and a worksheet that incorrectly groups player observations with technical verification.

**Evidence** · `python tools/nw.py check` passed, including stage order, worksheet pairing and links. All 50 unittest cases passed. Both changed skills passed quick_validate.py. A real `plan 0.1 --save` resumed without overwriting the plan. `check --scenario 0.1` exited 1 as expected for an unverified setting. Disposable records passed with completed evidence and failed on missing, duplicated, misassigned or unfinished rows. Existing model checks still passed. The tree has no tracked baseline, so the lead inspected the files directly.

**Limits and next action** · Structural checks cannot establish historical accuracy or player understanding. No Unity project, candidate research or playtests were needed for this procedure. Leave all backlog tasks open. Start 0.1 by comparing two historical settings and challenging the most uncertain fact behind each rescue.
