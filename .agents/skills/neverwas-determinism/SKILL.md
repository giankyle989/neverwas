---
name: neverwas-determinism
description: Audit the NEVERWAS simulation for repeatable time advancement, causal ordering, reset isolation, and outcome consistency. Use when clock, command, schedule, or retry behavior changes or equivalent attempts diverge.
---

# Trace the first difference between attempts

Read the [simulation boundary](../../../docs/engineering/architecture.md) and [timing rules](../../../docs/planning/prototype-plan.md#4-unity-architecture). Review the relevant cases in T01–T10. Keep audits read-only unless separately assigned implementation work.

Run `python tools/nw.py check` for static checks. When the simulation assembly exists, verify the check covers its engine-free boundary and inspect the assembly definition and dependencies. Look for wall time, scene callbacks, mutable shared assets, persisted clues, or unstable iteration order deciding outcomes. If the assembly or executable tests do not yet exist, mark runtime determinism unassessed. A paper rehearsal can still reveal conflicting rules.

## Compare equivalent histories

Fix the chapter definition and ordered list of commands with their intended simulation ticks. Compare the following runs using the same initial conditions and costs. Coordinate any editor runs with the lead.

1. Repeat the sequence on two fresh attempts. Compare one-tick advances with jumps to the same command boundaries. Keep scheduled events between those boundaries in the trace.
2. Finish a commitment one tick early, exactly at its deadline, and one tick late. At equality, apply the finishing action and evaluate plans before closing the window. Resolve the event once if it still occurs. After prevention, check that its dependent alarms and losses never fire. Delay only the reply to a timely action and verify the same outcome. Unfinished actions cannot change a frozen outcome.
3. Change reading duration, skip presentation, and interrupt focus. Confirm no automatic time passes while paused, cancellation before commitment is free, and a completed exchange is charged once.
4. Change a fate, retry, and replay the baseline sequence. Compare proof location, actor routines, resources, queued work, and departures with a fresh profile. Confirm a recorded outcome survives replay and cannot influence a new attempt.

Compare ordered events by tick, stable actor or object ID, command, cost, and resulting state. Compare at matching simulation boundaries, independent of render frames. If traces differ, isolate the shortest command prefix that reproduces the first mismatch. Report its last agreeing tick, first differing event, expected and observed state, build or test ID, and smallest regression case. Label any comparison that could not be run.
