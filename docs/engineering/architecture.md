# Architecture and ownership

These are implementation targets for the first Unity build. Create pieces as their first behavior arrives. A new abstraction should remove a demonstrated source of drift or make a rule testable.

## Repository boundaries

| Path | Owner and responsibility |
| --- | --- |
| [README.md](../../README.md), [AGENTS.md](../../AGENTS.md) | Project entry point and working agreement |
| `docs/design/`, `docs/planning/` | [Game concept](../design/game-concept.md), [roadmap](../planning/roadmap.md), and [numbered backlog](../planning/prototype-plan.md#5-build-backlog) |
| `docs/engineering/`, [project record](../project-record.md) | Architecture, development practices, and decisions |
| `docs/templates/` | Reusable task records and chapter worksheets |
| `docs/tasks/`, `docs/chapters/` | Task specifications, plans and evidence in the first folder. Chapter research and rehearsals in the second. |
| `art/blender/` | Editable Blender sources outside Unity. Hand off [verified exports](./development-guide.md#blender-mcp) to the Unity integrator. |
| `tools/` | Local automation and its tests |
| `.agents/skills/`, `.codex/agents/` | Reusable project workflows and parallel specialist briefs |
| `NeverwasPrototype/` | Unity project from M1. Commit Assets with metadata, Packages including lockfile, and ProjectSettings. |
| `Artifacts/`, `Builds/`, `Local/` | Ignored test results, standalone builds, and private working material respectively |

## Dependency direction

Start under `NeverwasPrototype/Assets/Neverwas/`. Use a small simulation assembly and one Unity-facing runtime assembly once gameplay rules arrive. Keep the detailed [component responsibilities](../planning/prototype-plan.md#4-unity-architecture) beside the backlog.

```text
Prototype scene → AttemptController → simulation commands → AttemptState
                       ↑                                      ↓
       player input / dialogue                    events and read models
                       ↑                                      ↓
                       └────────── world and UI views ────────┘

Chapter assets → validated plain definitions → fresh attempt
Frozen result → explicit Continue → ProfileStore
```

| Location | Responsibility | Boundary |
| --- | --- | --- |
| `Runtime/Simulation` | Pure C# rules, schedules, clock, action costs, outcomes | Assembly Neverwas.Simulation has no engine references. No scene, save, UI, wall clock, or persistent discovery dependency. |
| `Runtime/World` | Scene composition, movement, focus, actor views, lighting, sound | Translate input to intent and render state. Never award a rescue from an animation callback. |
| `Runtime/UI` | Text, confirmation, input focus, pause modes | Show what the person can observe. Ask the controller to commit an action once. |
| `Runtime/Persistence` | Versioned preferences and accepted outcome | A replay or failed write leaves the previous accepted result intact. |
| `Content`, `Scenes`, `Prefabs` | Authored definitions, scene anchors, reusable presentation | Treat source assets as immutable during play. Validate stable IDs before starting. |
| `Tests/EditMode`, `Tests/PlayMode` | Deterministic rule tests and scene integration | Test assemblies depend on production assemblies. Production never depends on test helpers. |

Use namespaces that follow ownership. Keep the first playable in one scene. Add a separate adapter, package, or service only when the existing boundary cannot express the behavior simply.

## Trace a change through the loop

1. An interaction issues a command with actor, target, and intent. Check current facts and explain a refusal through the character.
2. Advance through one ordered clock. For simultaneous events use the [timing rules](../planning/prototype-plan.md#4-unity-architecture). Apply cost once, including when skipping text. Canceling before commitment is free.
3. Re-evaluate plans from current obligations, evidence, requests, and access. Record each departure once. Freeze the result when the chapter’s consequences are settled. London uses the disaster as its cutoff.
4. Views react to the resulting facts. Provide a visible alternative for critical sound cues. Aftermath feedback should let a player infer the cause without exposing internal flags.
5. Retry destroys transient state and subscriptions. Rebuild from clean definitions. Continue persists a changed result only after confirmation. Re-run the same commands from a fresh profile to expose accidental dependencies.

For [preventable events](../design/game-concept.md#prevention-and-mitigation), distinguish the time of a request, the action that takes effect and the news reaching the player. Only the effective change determines whether the event occurs. Recheck dependent events on the same clock. After prevention, omit alarms, losses and scenes that depended on the event. After a miss, keep valid preparations and continue any rescue window. Test retry from both branches and compare watching with skipping.

## When the architecture changes

Record changes to time ordering, reset ownership, serialization, dependencies between assemblies, or authoritative content in [the project record](../project-record.md). Include the reason, consequence, and a test that would catch regression. Keep small implementation choices close to the code. Avoid storing the same rule in both a ScriptableObject and a MonoBehaviour.
