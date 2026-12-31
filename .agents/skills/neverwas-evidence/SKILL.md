---
name: neverwas-evidence
description: Independently review a NEVERWAS task’s acceptance evidence and regression coverage, including small documentation and tooling changes. Use for verification of a deliverable or a corrected result. Use neverwas-playtest for human sessions.
---

# Check what the evidence proves

Review the actual result read-only. Read the assigned task’s specification and plan in `docs/tasks/` when available. Check them against the request. Identify changed files including new files, build or revision, and the expected behavior. When assigned during implementation, first derive a counterexample independently. Return to the integrated output after the writer finishes. Give the lead evidence to record against each acceptance criterion.

For each affected criterion, connect the promise to an observable result. Use the [verification matrix](../../../docs/planning/prototype-plan.md#6-verification) for relevant T IDs. Keep one short line per criterion with the named test or artifact, expected versus observed result, and the gap if any.

- **Rules** — Inspect the assertion. A route that ends without errors can still save the wrong person. Check who departed, when, why, and which decisions are available.
- **Interaction** — Check the saved scene or build, including interruption and retry. Separate technical observations from a player’s own interpretation.
- **Tools** — Pair a valid fixture with an invalid one in disposable storage. Verify the diagnostic and failure status. Confirm a second run cannot reuse stale results.
- **Documentation** — Walk the changed instruction as a new contributor. Check its references, command behavior, and consistency with the owning document. Never execute a destructive instruction to validate prose.

For a fix, find the original failing case and a nearby behavior that must still work. Point to an assertion that distinguishes the two. If evidence is missing, name the smallest test that would expose the defect. Coordinate Unity runs with the lead to avoid concurrent access.

Start technical returns with the outcome or blocker. Tie each finding to the tested revision and an exact command, assertion or artifact path. Keep decisive errors, values, units, unchanged controls and uncertainty explicit. Link full logs and omit repeated successes. End with the next action or decision. Expand beyond the [usual length targets](../../../docs/engineering/workflow.md#context-and-rechecks) whenever needed for reproduction or a safe handoff.

Report demonstrated passes, reproducible failures, and unassessed criteria separately. Identify stale, skipped, or empty runs explicitly. After the writer corrects an issue, check the same counterexample and its control against the revised artifact. Include remaining risks in the handoff.
