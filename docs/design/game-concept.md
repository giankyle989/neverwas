# NEVERWAS
## Game Concept Document

**Version** 0.3 · Pre-production  
**Genre** First-person historical mystery and immersive simulation  
**Mode** Single-player  
**Engine** Unity 6 LTS with URP and C#  
**Proposed release** PC via Steam

*History remembers what happened. You remember what never was.*

---

## 1. High Concept

You wake up in someone else’s life. People know your name, expect you at work, and trust you with responsibilities you barely understand. Before the day is out, a historical tragedy will change their lives. You may already know which one.

When the day begins again, everyone greets you as they did the first time. You remember who believed you, who stayed behind, and what each of them stood to lose. They remember none of what you went through together.

In **NEVERWAS**, the player inhabits an ordinary person shortly before a disaster. Each attempt gives them a chance to understand the people around them and change what happens. Who is in danger? What keeps them there? What would it take to get them to safety in time?

The player can change someone’s fate on the first attempt. After seeing the consequences, they face a harder question.

**How many times would you live through this day to save one more person?**

## 2. Player Experience

### Arrive as a stranger

The opening gives the player an ordinary responsibility and a relationship that already matters to someone else. It offers a natural way to learn their name, occupation, surroundings, and social standing. The player can walk away from that responsibility immediately. The people counting on them may notice.

### Recognize the danger

A player familiar with the period may feel dread within seconds. A newcomer should be able to infer the threat from local observations, testimony, and changes in the environment. Both can act as soon as they have a plan. The game never requires the player to name the historical event.

### Come back knowing someone

An early encounter should mean something different once the player has lived through its consequences. A familiar greeting can become painful. An apparently unreasonable refusal can make sense once the player understands whom that person feels responsible for. On another attempt, the player may choose to help before anyone asks.

### Live with the result

Sometimes you can stop a disaster. Sometimes you can only change who is in its path. Afterward, you have time to see whose circumstances changed, what your choices cost, and what remains uncertain. A rescue can feel worth keeping even if you think you could have prevented the whole tragedy.

## 3. Design Pillars

| Pillar | Commitment |
| --- | --- |
| Historical immersion | The assumed identity, period technology, institutions, and social expectations determine what the player can plausibly do. |
| Player-led deduction | Players form theories and express them through speech, movement, timing, and intervention. The game leaves the connections for them to make. |
| Knowledge-based progression | Understanding a person or a place opens faster and more inventive ways to act. There are no permanent stat upgrades or experience points. |
| Memory and attachment | The player carries the emotional history of encounters that other people have forgotten. Getting to know someone can change whom the player chooses to help. |
| Living timelines | People pursue their own obligations. Their movements and decisions are predictable enough to learn and responsive enough to influence. |
| Meaningful intervention | Several plausible plans can change lives. Each has costs the player can understand through the world and its aftermath. |

## 4. Core Gameplay Loop

**Observe → Form a theory → Act → See what changes → Reconsider**

The loop can repeat several times within one attempt. A player can interrupt an investigation to act on a hunch, discover why a plan failed, and change course while there is still time.

| Moment | Player decision | World response |
| --- | --- | --- |
| Arrival | Follow the familiar routine or pursue an urgent concern? | Existing relationships and obligations shape access and trust. |
| Investigation | Which explanation fits, and what would prove it wrong? | People, records, and the environment provide evidence the player can compare. |
| Intervention | Who can act, what do they need, and how much time can I spare? | People weigh the request against their own priorities. Resources and opportunities change hands. |
| Aftermath | What changed because of me? | The player sees consequences through the people and places they know. |
| Return | What can I do earlier, skip, or approach differently? | The same starting conditions allow the player to test a different plan. |

Across chapters, the player inhabits another identity in another era. Each accepted outcome advances a larger mystery about why these lives are connected.

## 5. Core Gameplay Systems

### 5.1 Exploration and orientation

Use compact, interconnected first-person spaces. Players can walk, run, examine objects, speak to people, and discover routes through interiors and restricted areas. Learning the geography should save time and reveal new opportunities.

- Give each essential location a recognizable silhouette, activity, or sound. Use the same landmarks in spoken directions that players can see on the ground.
- Make important people recognizable by appearance, voice or manner of speaking, occupation, and routine. Other characters should be able to explain where they went.
- Provide no minimap, map menu, position marker, navigation trail, or automatic waypoints. A period-appropriate physical map may exist at a particular location. Every essential route must be discoverable without it.
- Keep key information accessible through repeatable conversations, revisitable records, or independent observations. Where a source disappears, leave another way to understand what happened.

### 5.2 Deduction through action

The player expresses a theory by doing something that depends on it. The game evaluates the action against the current situation. It never checks whether the player followed an intended sequence of clues.

| Player intention | Available interaction | What determines the result |
| --- | --- | --- |
| Test a prediction | Go somewhere early, wait, observe, or prepare for an event. | The actual schedule, prior interventions, and current access. |
| Warn or challenge someone | Choose a person, raise a concern, make a prediction, or question an account. | What the listener believes, who is speaking, and what they can verify. |
| Support a claim | Present an object, bring a witness, or invite someone to inspect conditions. | Whether the evidence is available, relevant, and credible to that person. |
| Change a plan | Ask for help, take over a responsibility, redirect resources, or act directly. | Authority, willingness, time, physical constraints, and competing needs. |

Use a small set of authored interactions. Let the player choose the subject and the action separately where a fully written dialogue option would give away the connection. Offer plausible alternatives, including mistaken ones. A newly available line must never announce the solution simply because the player has seen enough clues.

An inaccurate warning can cost time or credibility. An unsupported accusation may alienate a potential ally. The response should reveal what the listener doubts and leave room to recover where circumstances allow.

There is no in-game journal, clue log, evidence board, deduction checklist, automatic recap, or completion percentage. Players can take their own notes, but the chapter must be playable without them.

### 5.3 Relationships and credibility

Each principal character needs a life the player can observe before the crisis. Define what they want today, whom they feel responsible for, what they fear losing, and what might make them reconsider a decision. Give them a reason to interact with another character independently of the player.

Separate three questions when writing a response.

1. **Do they believe the warning?** Their experience, trust in the speaker, and available proof shape belief.
2. **Are they willing to act?** A person can believe the danger and still choose to stay.
3. **Are they able to act?** Dependents, duties, access, or resources may prevent a willing person from leaving.

Communicate the distinction through words and behavior. A player who understands the obstacle should be able to address it directly. Repeating friendly dialogue cannot substitute for resolving a real concern.

Across resets, people retain their original relationship with the assumed identity. Only the player remembers intimacy earned during an earlier attempt. Using private knowledge too freely may cause alarm. Let the player show care through what they do, including quiet acts that offer no tactical reward.

### 5.4 Time and causality

For the first playable build, use a deterministic timeline with a small number of events that player actions can change. With the same inputs, events should unfold consistently. Characters follow authored routines until something gives them a reason to depart from them.

- Movement, waiting, and physical actions advance the clock. Environmental changes and local time cues signal urgency and approaching deadlines.
- Pause the world while the player reads a document, considers dialogue, or uses a menu. Charge a predictable amount of game time for a completed exchange, independent of reading speed. Signal unusually long commitments before the player agrees.
- Skipping text changes presentation speed only. A player who already knows what to ask can save game time by going straight to the relevant request.
- Give important missed opportunities visible consequences. A player arriving late should have a way to discover what happened and where the people involved went.

### 5.5 Resets and mastery

| What persists | What returns to its starting state |
| --- | --- |
| The player’s understanding of people, routes, evidence, and timing | The clock, world conditions, locations, and routines |
| Memories revealed by the overarching story | Trust earned during the attempt, promises, and cooperation |
| Accepted chapter outcomes and campaign progress | Possessions, physical proof, consumed resources, and preparations |

A reset must be quick. Allow a voluntary restart once the player is ready to test another idea. Keep introductory errands optional from the beginning and make repeated conversations easy to shorten.

Physical proof must exist in the current attempt if someone needs to inspect it. Design a faster way to obtain it once its location is known, or another way to establish credibility. Repeating a long collection sequence should never be the only way to act on a familiar fact.

**Design test.** Give someone who understands a solution a fresh save. They should be able to execute it as soon as the world permits. If an unseen discovery flag blocks them, revise the interaction. If the fifth attempt still opens with the same errands as the first, revise the route.

### Prevention and mitigation

**How early in the chain of events can this person make a difference?** Start each chapter with that question. When a credible intervention could avert the disaster, let the player try. Begin early enough to investigate the cause, discover when it will matter and act before the last opportunity passes.

The player may know the danger from the outset or remember it on a return. Let them act on that knowledge immediately. Someone asked to help has their own knowledge and responsibilities. What could they check today? Who can actually make the change? The player might act directly, persuade that person or arrange for someone else to reach them in time.

A hazard can lie beyond anyone’s control while the resulting tragedy is preventable. A storm may still arrive after everyone has left the shore. An accident might be preventable in principle yet already inevitable by the time this person can intervene. Establish those limits for each chapter. If prevention fails, let the player use the time, allies and preparations they still have to protect people.

### 5.6 Outcomes and the decision to continue

Under the proposed campaign rule, preventing a meaningful loss for even one person is enough to move on. Test this rule in the first build before committing to it across the campaign.

| Outcome | What the player experiences | Available decision |
| --- | --- | --- |
| No effective intervention | People act on their own. Show who survives, who suffers and why, including the people who were already helping. | Return with a new plan. |
| Partial intervention | The event goes ahead, but earlier preparation, a rescue or a coordinated response changes one or many lives. Some losses remain. | Keep this outcome and continue, or try again. |
| Fullest credible intervention | The player prevents the event where possible. Where the hazard is fixed, they prevent the greatest harm within reach. Let them experience an ordinary moment that would have been lost. | Keep this outcome and continue, or try again. |

These comparisons guide authors. A chapter can have many outcomes and a player can reach prevention on a first visit. Keep survivor counts specific to the setting. Show who benefited and who bore the cost, especially when two plans protect different people. Leave grades, rescue totals and perfect-ending labels out of play.

Make the decision explicit. **Try again** starts the day over and gives up the current result. In the Phase 1 prototype, **Continue** opens the outcome confirmation. In Before Midnight, **Keep this outcome** confirms acceptance, **Continue** recovers a saved session from the title and **Resume** leaves pause. After acceptance, allow chapter replays without silently replacing the recorded result. The first build needs only to demonstrate the decision and its consequences within one chapter.

## 6. Narrative Structure and Future Chapters

### The mystery behind the loops

**Writers’ premise.** One consciousness moves between ordinary lives at different historical tragedies. A fragment from a future the player remembers can surface before they know whose life they are living. Let recognition, intervention and the first return be separate discoveries. Keep the source of that knowledge a mystery.

In [Before Midnight](../chapters/before-midnight-flow.md), remembering a wine spill gives the player a chance to change something small. The first return reveals itself through a familiar voice and the restored table. Keep it out of the title, opening and early HUD. Someone who keeps a first success can leave the chapter without seeing a return.

The player begins without an explanation. The writing team needs a consistent account of the rules before scripting a polished chapter. Keep those answers private until the story earns each revelation.

| Question to settle in pre-production | Why it matters in play |
| --- | --- |
| Why these people and these moments? | Gives the campaign a reason to move between particular lives and eras. |
| What happens to the person whose life the player inhabits? | Determines how much of their memory, agency, and responsibility the player inherits. |
| What becomes of a timeline the player leaves behind? | Defines the moral weight of trying again and which consequences can resurface. |
| Who or what allows the player to move on? | Connects the proposed outcome rules to the fiction and explains any limits on the player’s choice. |
| What does changing history cost, and can the protagonist return home? | Gives the final decision personal stakes and guides what earlier chapters must establish. |

The first chapter should leave the player curious about the life they inhabited. A later chapter should reveal a connection that changes their understanding of an earlier choice. By the end, the player should understand enough about the cost of intervention to make an informed final decision. Keep the exact explanation and ending open during the first gameplay test.

### Choosing chapters

Choose each setting for the human problem it makes possible. A famous event gives some players advance warning. A less familiar crisis puts more weight on observation. Both must support an informed first attempt using only information available within the chapter.

The [first playable](../chapters/first-playable.md#1-chapter-choice--m0) tests a fictional household during the Great Fire of London. The campaign’s chapter count and settings remain open. Before selecting a setting, assess historical sources, sensitivity, feasible interventions, production cost, and how its central decisions differ from earlier chapters.

Separate documented events from fictional characters and speculative interventions. Review the social and practical limits of the era. Avoid implying that people who suffered a real tragedy could easily have prevented it with knowledge available to them at the time.

## 7. Art and Audio Direction

The [Art Bible](./art-bible.md) separates the chosen title and HUD from proposed treatments across eras. [Before Midnight](../chapters/before-midnight-art.md) applies them to a single voyage.

**Proposed visual direction.** Stylized historical realism with grounded proportions, atmospheric lighting, distinctive silhouettes, and restrained color. Use architecture, clothing, tools, and daily activity to convey social position and make places easy to recognize.

Give the player an opportunity to hear and see ordinary life before it changes. Reuse familiar sounds, routines, and gathering places in the aftermath so players can notice who is present, who is missing, and what their intervention changed. Keep depictions of suffering restrained.

**Proposed audio direction.** Spatial voices, recognizable work sounds, distant signals, and deliberate silence help the player locate people and judge urgency. Use understated original music where appropriate. Give essential audio cues a readable visual or subtitle equivalent.

**Interface and accessibility.** Keep contextual prompts, subtitles, legible document text, pause controls, and local time cues. Support adjustable text size and reading at the player’s pace. Avoid objective tracking that supplies deductions or routes.

## 8. Product Direction and Audience

| Attribute | Direction |
| --- | --- |
| Technology | Unity 6 LTS, Universal Render Pipeline, C# |
| Format | Single-player, first-person 3D, chapter-based campaign |
| Core activities | Investigation, conversation, planning, and intervention |
| Combat | Outside the core design |
| Audience | Players who enjoy deduction, atmospheric exploration, time loops, and narrative sandboxes |
| Proposed release | Premium PC game on Steam, with no live-service systems planned |
| Replay value | New ways to act on knowledge, different relationships, and different lives changed |

Design references include *Outer Wilds* for knowledge-based progression, *The Forgotten City* for a social mystery within a time loop, and *Return of the Obra Dinn* for the satisfaction of independent deduction.

Price, chapter count, campaign length, and release date remain open. Each new era carries its own research, writing, environment, character, audio, and testing costs. Estimate those costs from one finished chapter before planning the campaign.

## 9. Development Roadmap

The [project roadmap](../planning/roadmap.md) turns these design phases into a development sequence, with the current task and the evidence needed to move forward.

### Phase 0 — Existing browser prototype

The browser build is an earlier proof of concept. It can inform movement, pacing, interaction, and reset design. Its minimap, automatic journal, and placeholder assets predate the current direction. The next build must test whether players can make sense of the world without those aids.

### Phase 1 — First playable Unity prototype

Use the first build to answer one question. **Does getting to know these people make players want to live through the same day again?**

| Element | Proposed scope |
| --- | --- |
| Setting | One era, one compact interconnected area, limited interiors |
| Attempt length | Target 10–15 minutes of active play, allowing additional reading time |
| Cast | 3–5 principal characters with distinct obligations, relationships, and short routines |
| Investigation | First-person movement and interaction, physical evidence, environmental cues, and text dialogue |
| Interventions | Two plans that rely on different decisions and resources, each possible on a fresh save |
| Outcomes | 3–5 observable variations across unchanged, individual, and wider outcomes |
| Presentation | Simple 3D blockout with distinctive landmarks, lighting, basic sound, and readable text |
| Story | One personal relationship that changes meaning across attempts, with minimal overarching exposition |

Build the whole attempt, including the aftermath, retry, and acceptance decision. A second era, final art, full voice acting, large crowds, and a complete campaign framework can wait.

Before inviting players, verify that both plans work from a clean save, that essential routes can be found without a map, and that a reset restores the same starting conditions. Test alternate action orders, missed appointments, unsupported warnings, and slow reading. Confirm that different plans visibly affect different people.

### Phase 2 — Polished vertical slice

[Decision D81](../planning/phase-2-decisions.md#development-and-handoff) allows internal work on Before Midnight to proceed while Phase 1 evidence is outstanding. Use the playtests in Section 10 to assess whether players reason independently, care about the outcome and use memory to change their approach. If players struggle, revise the interactions and retest in the blockout.

Polish one chapter. Establish the narrative rules, complete historical review, refine character performances and accessible onboarding, and measure the work required to produce and test each intervention. Add characters or locations only when they introduce a meaningful decision.

Use [in-engine cutscenes](../planning/phase-2.md) to make a relationship memorable. Let an ordinary gesture return, change or go unanswered when the danger has passed. Keep the day still while a scene holds control. Players can pause or skip from the first viewing, act on what they know and explore the aftermath themselves. Only a confirmed, saved choice leads to the chapter epilogue.

### Phase 3 — Production foundation and further chapters

Separate reusable Unity systems from chapter content. Use C# components for interaction, ScriptableObjects for chapter definitions, and separate runtime state for the current attempt and accepted campaign outcomes. Consider Unity AI Navigation where authored movement requires pathfinding.

Build tools for writing and testing schedules, dialogue conditions, evidence, and outcomes. Automate checks for reset consistency, unintended dead ends, and solutions blocked by prior-play requirements. Establish a historical review process and estimate the cost of each additional era before expanding production.

## 10. Playtest Plan and Risks

Run the first sessions without a walkthrough. Include players who recognize the event and players who do not. Observe their actions before asking for explanations. Record where they hesitate, which ideas they try, and what they expect to happen. Avoid teaching a solution through the interview.

| Question | Evidence to look for | If the test falls short |
| --- | --- | --- |
| Do players form their own theories? | They can explain a prediction and point to something they noticed before a dialogue choice suggested it. | Revise revealing dialogue and make the underlying evidence clearer. |
| Can they pursue a plan the game never suggested? | They try a plausible action out of order and understand the response, even if it fails. | Review blocked actions and remove unnecessary prerequisites. |
| Does failure invite another attempt? | After the aftermath, players can name a specific change they want to try and choose to retry without prompting. | Make consequences easier to trace and remove repeated setup. |
| Do individual people matter? | Players remember someone’s concerns and voluntarily change plans or spend scarce time to help them. | Strengthen everyday relationships and make personal consequences visible. |
| Does the second attempt show understanding? | Players take a different route, arrive earlier, avoid an unnecessary task, or change whom they approach for a reason they can explain. | Add opportunities to act directly on knowledge and shorten repeated tasks. |

### Follow-up sessions

- **First attempt.** Observe whether a newcomer can infer the danger and take meaningful action. Separately verify that prior historical knowledge helps without solving the social and practical problems.
- **Repeated attempts.** For players who keep experimenting, compare later attempts with the first. Identify stretches they repeat out of obligation and check whether either plan consistently makes the other pointless.
- **After several days away.** Invite players back without a recap. Observe how they find a familiar person, recover an important fact, and form a new plan. If they get stuck, improve landmarks, directions, and access to sources.
- **Acceptance.** Ask what players thought would happen when they chose to continue or try again. Check whether an imperfect outcome felt like a legitimate choice and whether they understood what would be lost on reset.

**Decision after testing.** Move to polish when independent players repeatedly demonstrate the behaviors above and can explain the consequences of their choices. If progress depends on guessing dialogue options, following a single sequence, or receiving hints from the facilitator, keep working on the prototype. A player who understands the trade-off and chooses to keep an imperfect rescue has also demonstrated that the decision works.

## 11. Concept Statement

You know what is coming. The people around you have every reason to carry on with their day. To change their future, you have to understand what matters to them today.

**They remember who you were yesterday. Only you remember what happens today.**

---

### Decision status

**Confirmed foundations** include the title, core premise, Unity 6 LTS with URP and C#, the absence of a minimap and automatic journal, and optional physical maps where appropriate to the setting.

**Proposals to test** include the timing of conversations, alternatives to gathering proof again, the conditions for accepting an imperfect outcome, replay behavior, and the scope of the first Unity build. The narrative explanation, chapter settings, presentation, and commercial plan remain open.
