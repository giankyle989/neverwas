---
name: neverwas-playtest
description: Prepare or analyze NEVERWAS prototype QA, route regressions, or blind playtests. Use to evaluate build readiness and player evidence, not general implementation.
---

# Check routes and evaluate playtests

Use the [verification matrix](../../../docs/planning/prototype-plan.md#6-verification) and [worksheet](../../../docs/templates/prototype-worksheet.md). Identify build, profile, affected T IDs, and what evidence is actually available.

For technical QA, choose the shortest failing route and a contrasting control. Test a clean profile and a retry. Compare expected and actual time, fate, and decision options. Report the first divergence and reproducible steps. Keep unrun checks separate from passes.

For a blind session, keep solutions and internal notes away from participants. Provide controls only, record the first independent prediction, and distinguish a voluntary retry from a forced return. Capture explanations after active play. Keep raw records under ignored Local/ and use anonymous codes.

For analysis, count observations over eligible participants per build. Separate assisted progress and unavailable choices. Report a competing explanation, one change to test, and its regression checks. Do not infer participant behavior from developer rehearsals or fabricate observations.
