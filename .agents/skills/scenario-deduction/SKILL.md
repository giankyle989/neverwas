---
name: scenario-deduction
description: Reconstruct a newcomer’s reasoning from visible NEVERWAS clues. Detect circular leads, accidental spoilers and deductions that become useful too late.
---

# Follow the evidence without knowing the answer

[S14 · G05](../../../docs/design/scenario-creation.md) · The `narrative_designer` takes the current observation list, source windows, available actions and travel estimates. Reconstruct the route using only information available to a newcomer at each step.

For each question, connect observation → plausible interpretations → action → response → next question. Mark independent discoveries and where two pieces must come together. Give each lead its earliest discovery and latest useful time. Keep this map private to the design team.

Miss the meeting. If only Q can direct the player to R and only R can direct them to Q, identify an accessible starting observation. Try a reasonable wrong inference and recover using the resulting response. Separately check that someone who already knows the answer can act immediately when the world permits.

Send the revision, reasoning paths, first unsupported inference and proposed repair to the chapter writer. Hand the full fallback sequence to the timing reviewer for rehearsal.
