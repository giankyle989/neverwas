# Before Midnight · The Reply

> **Archive.** For current work use the [project roadmap](../planning/roadmap.md).

**Design spoilers · [The Reply, pitch A](phase-2-first.md#a--the-reply).** Can you change a memory? Can you change a voyage? If the ship strikes ice, who can you still help?

## Six acts to a safe crossing

**[35–45 minutes](../planning/phase-2.md#six-acts-to-a-safe-crossing)** from New Game to confirmed safe arrival on an exploratory first success. The times below show how long a player might spend in each act. The quickest route is open on the first attempt.

```mermaid
flowchart TD
    A["1 · Something Is Wrong · 3–5 min"] -->|Stay at supper| B["2 · A Ship Full of Lives · 7–8 min"]
    B --> C["3 · How Does It Happen? · 7–9 min"]
    C --> D["4 · Nobody Is Panicking · 7–9 min"]
    A -->|Go straight to the steward| D
    A -->|Evening passes without a warning| H
    D -->|Investigate an objection| C
    D --> E["5 · The Longest Night · 6–8 min on a safe crossing"]
    E -->|Refusal with time left| D
    E -->|Captain acts in time| F["6 · An Ordinary Morning · 5–6 min"]
    E -->|No effective order| H["Impact · Play the evacuation"]
    F --> G["Safe arrival · Keep or retry"]
    H --> I["Learn who survived · Decide what comes next"]
```

**Six chances to interrupt what you see.** The numbers below identify moments, so you can encounter them out of order or miss some entirely. The [plan](../planning/phase-2.md#decisions-and-countdowns) gives each trigger and recovery. Standard times appear below. Extended doubles them. Unlimited waits for an action, **Watch** or walking on. One gold line shows the time left, even if you arrive late. A highlight alone does nothing. Looking away leaves the event running. Reading and conversation pause it.

## Act 1 · Something Is Wrong

```mermaid
flowchart TD
    T["Main menu · New Game"] --> F["Waiter, elbow, wine on a white dress"]
    F --> N["A ship sinks · TITANIC SINKS"]
    N --> M["Marta · Hello? Are you listening to me?"]
    F -->|Skip| M
    M --> G{"1 · Wine glass · 5 s"}
    G -->|Zero or watch| W["Wine on the dress"]
    G -->|1 Move or 3 Stop| A["No spill"]
    G -->|2 Warn| C["Wine on the cloth"]
    W --> D["Optional dinner menu · Titanic · 14 April"]
    A --> D
    C --> D
    M -->|Leave now| S["Steward · Spare menu"]
    D -->|Stay with Marta| R["Act 2 · A passenger mishears"]
    R -->|Visit the desk later| S
    D -->|Go to the desk| S
    S --> L{"2 · Seating list · 5 s"}
    L -->|Zero or watch| B["The list blows away"]
    L -->|1 Hold or 2 Warn| P["The list stays put"]
    B --> Q["Explore, warn the crew or stay silent"]
    P --> Q
    S -->|Ask immediately| Q
```

On the [title screen](../design/interface/README.md), blank sheets rise into the light, dissolve into dust and form again. A gold line marks **New Game**. Choose it and the first memory shows the spill, then a sinking. At supper the woman beside you is still wearing white. The waiter is on his way.

**1 · Wine glass · 5 seconds.** As the diner starts to turn, [the gold line appears](../design/interface/choices.html). Move the glass and his elbow meets empty air. Warn the woman and the wine stains the cloth. Stop the waiter and the diner settles back. “I remember it happening differently. What else can I change?” Let the line run out and his elbow strikes the glass. The woman stands, her dress stained just as you remember.

**2 · Seating list · 5 seconds.** You can come straight here. You remember a door opening and a seating list blowing away. When a hand reaches for the door, hold the sheet down or warn the steward to catch it. At zero it skitters across the floor. A spare menu can bring the headline back after a skip. Speak to the steward whenever you’re ready, even while the list is still on the desk.

## Act 2 · A Ship Full of Lives

**3 · Misunderstanding · 8 seconds.** Ice has delayed Marta’s relative. “How late will we be?” Another passenger turns to pass the news to the next table.

```mermaid
flowchart TD
    P{"3 · Misunderstanding · 8 s"} -->|1 Translate with permission| M["Explain whose ship is late"]
    P -->|2 Correct the passenger| C["The passenger turns back"]
    P -->|3 Call the steward| S["The steward clears it up"]
    P -->|Zero| R["The next table hears Titanic is delayed"]
    R --> Q["Someone asks how late · You or Marta can correct it"]
    Q --> A["Ask about ice or move on"]
    M --> A
    C --> A
    S --> A
```

If you say nothing the rumour reaches the next table. You can correct it later without reading the wire aloud. Marta can also ask about ice herself. Either way the steward can carry a question to the watch.

Tomas waves from the doorway. Lina takes her time answering, then bets she’ll be first to breakfast. A woman travelling alone talks about her new job in America. Meet her now and you’ll recognize someone Lina trusts if they need to leave together. You can still introduce them at the rail.

## Act 3 · How Does It Happen?

Marta lets you share the ice news and keeps the paper. Compare the reported position with what the steward expects before midnight. Or go straight out on deck. Ask a crewman how he’d pick out an iceberg in the dark. He looks for white water at its base. Tonight the surface is still. Would the lookout see it soon enough?

## Act 4 · Nobody Is Panicking

**4 · Departing steward · 10 seconds.** Between conversations he turns to begin his rounds. If you’re already speaking, take your time. If he leaves, follow him or ask which way he went. The walk costs time. He still carries any request he has already taken.

```mermaid
flowchart TD
    S["Reach the steward"] -->|Speak straight away| A["Make your case · No countdown"]
    S -->|He turns to leave| D{"4 · Departing steward · 10 s"}
    D -->|1 Stop him| A
    D -->|2 Request an ice check| W["The watch checks the course against ice reports"]
    D -->|3 Ask to see an officer| O["Introduction or relay through the steward"]
    O --> A
    D -->|Zero| R["He leaves on his rounds"]
    R -->|Catch up| A
    R -->|No effective order| H["Collision · Play the evacuation"]
    A -->|Predict the sinking| P["The watch already expects ice"]
    P -->|Revise while there is time| A
    P -->|Chance passes| H
    A -->|Ask for a check| W
    W --> C{"Does the captain act in time?"}
    C -->|Yes| V["Clear the iceberg · Both evacuation prompts disappear"]
    C -->|No| H
    V --> B["Breakfast → Confirm safe arrival → Keep or retry"]
```

**No countdown for persuasion.** Ask the watch to compare incoming reports with the course. Explain why calm water matters and ask the captain to slow down. A request for a check can lead into this conversation. On a first visit you can go straight to the steward and make the whole case immediately.

## Act 5 · The Longest Night

Marta wants to know if she should wake the others. Decide what you can honestly tell her. Ask a willing companion to stay with Lina if the party gets separated, return to the steward after a refusal, watch the wake or advance to the next event. The ship keeps moving during a wait.

The crew can check the sea now and request the next report or retrieve one already received. In this version the officer puts the *Mesaba* report before the captain. If he slows the ship and posts an extra watch in time, the wake shortens and a lookout spots the ice. **Even if the steward brings the reply late, the ship still clears the berg.**

The [inquiry account](../planning/phase-2.md#what-the-captain-knows) places receipt in wireless at 21:40 and impact at 23:40. The travellers, relay and captain’s change of mind are fictional. The [trial clock](../planning/phase-2.md#a02--a-provisional-clock-for-the-warning) times the precaution separately from the messenger. Keep its provisional deadline hidden.

## Act 6 · An Ordinary Morning

The berg disappears astern. At breakfast, Lina waves first. Tomas lets her wait. The steward complains about the delay, the woman travelling alone turns a chair towards you and Marta is finishing her reply. Join them or move on. A later account confirms safe arrival. [Keep this voyage or try again](#which-night-would-you-keep).

## If the ship strikes ice

**Instead of Act 6**, follow the people you met into the evacuation. Its duration falls outside the 35–45 minute target.

```mermaid
flowchart TD
    I["23:40 · Impact"] --> J["Later at the boats · Help either group first"]
    J --> T{"5 · Marta turns · 8 s"}
    T -->|1 Call her back| C["Show her the current invitation"]
    T -->|2 Ask him to repeat the call| C
    T -->|3 Follow her| F["Stay close to the party"]
    T -->|Zero| D["Marta leads families downstairs"]
    D --> M["Find a neighbour to relay a fresh call"]
    F --> M
    J --> L{"6 · A gap opens by Lina · 10 s"}
    L -->|1 Reach for Lina| P["Try to keep them together"]
    L -->|2 Call her companion| P
    L -->|3 Ask Tomas to intervene| P
    L -->|Zero| S["Lina and Tomas lose sight of each other"]
    S --> G["Regroup at the stair landing"]
    G --> A["Find willing company · Leave time for goodbye"]
    P --> A
    C --> B["Watch who actually boards"]
    M --> B
    A --> B
    J -->|No help| B
    B -->|Another boat| R["Seek a fresh call or a companion"]
    R --> B
    B -->|02:20 · Titanic sinks| E["Learn who survived"]
    E -->|Unchanged first night| U["Go on · Marta calls again"]
    E -->|Changed rescue| K["Keep the rescue or retry"]
```

You feel the scrape. Carry on from where you stand. The two moments below happen separately. You can help either group, both if time allows, or neither. If you follow Marta downstairs, you may never see the gap open beside Lina. Establish which rail the crew have actually opened. On this fictional approach the stairs lead away from that call. Elsewhere a crew member might send people down a deck to board.

**5 · Marta’s retreat · 8 seconds.** Marta saw Tomas turned away and missed the next invitation. As she turns back, call her to look again, ask the crewman to repeat his invitation or follow her. Once the crew withdraw the invitation they can no longer repeat it. At zero she rounds the bend and leads several families downstairs. A neighbour can relay a current invitation past the bend. A stale one may lead to an empty rail.

**6 · Lina’s separation · 10 seconds.** The crowd starts to push between Lina and Tomas. Reach for her, call her companion if she agreed and can hear you, or ask Tomas to step in. At zero they lose sight of each other. Look for them at the stair landing. Someone who already agreed to stay with Lina stays beside her or seeks her out. If she still needs company, ask Tomas for an introduction. Both travellers must agree.

**No countdown for a promise or a boat.** An open reply waits. Leaving makes no promise and preserves any help already agreed. Crew keep loading as you move. Both groups share the narrow approach. Either effort can help dozens more escape. Even a timely call guarantees nobody a seat. At an empty rail, look for the next call. With no intervention, the families retreat, Lina and Tomas are separated and their small party is lost.

## Which night would you keep?

| What changed | What becomes of the wave |
| --- | --- |
| No effective help | Titanic sinks. A minority aboard survive. Nobody in Lina and Tomas’s small party does. A survivor remembers Tomas still waving. |
| One possible rescue | Titanic sinks. Lina escapes with her companion. Tomas dies. If you told Lina the crew never promised he would follow, they had a chance to wave goodbye. Later she shows her companion how long she used to make him wait. |
| Prevention | Everyone aboard survives this danger. At breakfast Lina waves first. This time Tomas makes her wait. |

**No countdown here.** Confirm safe arrival or learn people’s fates before choosing. A later account fills in the gaps even if you died. Saving only the dress or list leaves the night unchanged. On that first night **Go on** leads back to supper. After a rescue or prevention, **Keep this outcome** records it on confirmation. **Try again** gives up that rescue and goodbye. Leave the decision open and nothing is recorded, lost or restarted. Replay preserves an accepted outcome.

## The first return

Darkness. “Hello? Are you listening to me?” Marta holds the folded message again. The dress is white. The glass is back. Only you remember. You can go straight to the steward, find Lina before the crowd forms or reach for the glass. Someone who keeps a first success may never see this moment.
