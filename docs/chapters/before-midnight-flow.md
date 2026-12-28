# Before Midnight · The Reply

**Design spoilers · [G01 r6 draft, pitch A](phase-2-first.md#a--the-reply).** Can you change a memory? Can you change a voyage? If the ship strikes ice, who can you still help?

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

**Where time runs out.** Only the glass, the seating list and the call to Marta get a visible countdown. Each gold line shows the time left to act. Try [8 seconds, 16 seconds or Unlimited](../planning/phase-2.md#decisions-and-countdowns). A highlighted choice alone does nothing. Looking away leaves a timed event running. Reading and dialogue pause it. With Unlimited, act, choose **Watch** or walk on to release the moment.

## Act 1 · Something Is Wrong

```mermaid
flowchart TD
    T["Main menu · New Game"] --> F["Waiter, elbow, wine on a white dress"]
    F --> N["A ship sinks · TITANIC SINKS"]
    N --> M["Marta · Hello? Are you listening to me?"]
    F -->|Skip| M
    M --> G{"Countdown 1 · The diner turns"}
    G -->|Zero or watch| W["Wine on the dress"]
    G -->|1 Move or 3 Stop| A["No spill"]
    G -->|2 Warn| C["Wine on the cloth"]
    W --> D["Optional dinner menu · Titanic · 14 April"]
    A --> D
    C --> D
    M -->|Leave now| S["Steward · Spare menu"]
    D -->|Stay with Marta| R["Act 2 · Translate the message"]
    R -->|Visit the desk later| S
    D -->|Go to the desk| S
    S --> L{"Countdown 2 · Hand reaches for the door"}
    L -->|Zero or watch| B["The list blows away"]
    L -->|1 Hold or 2 Warn| P["The list stays put"]
    B --> Q["Explore, warn the crew or stay silent"]
    P --> Q
    S -->|Ask immediately| Q
```

On the title screen, blank sheets rise into the light, dissolve into dust and form again. A gold line marks **New Game**. Choose it and the first memory shows the spill, then a sinking. At supper the woman beside you is still wearing white. The waiter is on his way.

**1 · At the table.** As the diner starts to turn, the gold line appears. Move the glass and his elbow meets empty air. Warn the woman and the wine stains the cloth. Stop the waiter and the diner settles back. “I remember it happening differently. What else can I change?” Let the line run out and his elbow strikes the glass. The woman stands, her dress stained just as you remember.

**2 · At the desk.** You can come straight here. You remember a door opening and a seating list blowing away. When a hand reaches for the door, hold the sheet down or warn the steward to catch it. At zero it skitters across the floor. A spare menu can bring the headline back after a skip. Speak to the steward whenever you’re ready, even while the list is still on the desk.

## Act 2 · A Ship Full of Lives

Marta’s relative is late. Another passenger thinks she means *our* ship. Clearing up the misunderstanding brings the steward over. He can take a question to the watch. Leave without translating and Marta can ask about ice herself.

Tomas waves from the doorway. Lina takes her time answering, then bets she’ll be first to breakfast. A woman travelling alone talks about her new job in America. Meet her now and you’ll recognize someone Lina trusts if they need to leave together. You can still introduce them at the rail.

## Act 3 · How Does It Happen?

Marta lets you share the ice news and keeps the paper. Compare the reported position with what the steward expects before midnight. Or go straight out on deck. Ask a crewman how he’d pick out an iceberg in the dark. He looks for white water at its base. Tonight the surface is still. Would the lookout see it soon enough?

## Act 4 · Nobody Is Panicking

```mermaid
flowchart TD
    S["Supper or straight to the steward"] -->|Predict the sinking| P["The watch already expects ice"]
    S -->|Ask for a check| W["The officer checks ice reports against the course"]
    S -->|No warning before impact| H["Collision · Keep playing"]
    P -->|Revise the appeal| W
    P -->|Chance passes| H
    W --> C{"Does the captain act in time?"}
    C -->|Yes| V["Clear the iceberg · No evacuation"]
    C -->|No| H
    V --> A["Breakfast → Confirm safe arrival → Keep or retry"]
```

**No countdown for the warning.** On your first attempt you can go straight to the steward. If a prediction gets you nowhere, ask him to have the watch check incoming reports against the ship’s course. Send a request through the officer for the captain to slow down. Explain why the calm sea matters. You can make the whole case at once.

## Act 5 · The Longest Night

Marta wants to know if she should wake the others. Decide what you can honestly tell her. Ask a willing companion to stay with Lina if the party gets separated, return to the steward after a refusal, watch the wake or advance to the next event. The ship keeps moving during a wait.

The crew can check the sea now and request the next report or retrieve one already received. In this version the officer puts the *Mesaba* report before the captain. If he slows the ship and posts an extra watch in time, the wake shortens and a lookout spots the ice. **Even if the steward brings the reply late, the ship still clears the berg.**

The [inquiry account](../planning/phase-2.md#what-the-captain-knows) places the report at 21:40 and impact at 23:40. The travellers, relay and captain’s change of mind are fictional. The last moment to act remains open.

## Act 6 · An Ordinary Morning

The berg disappears astern. At breakfast, Lina waves first. Tomas lets her wait. The steward complains about the delay, the woman travelling alone draws up a chair and Marta is finishing her reply. Join them or move on. A later account confirms safe arrival. [Keep this voyage or try again](#which-night-would-you-keep).

## If the ship strikes ice

**Instead of Act 6**, follow the people you met into the evacuation. Its duration falls outside the 35–45 minute target.

```mermaid
flowchart TD
    I["23:40 · Impact"] --> J["Later at the boats · The crewman beckons"]
    J --> T{"Countdown 3 · Marta turns back"}
    T -->|E · Ask him to call again| C["Crewman can repeat the invitation"]
    T -->|Zero or out of reach| D["Marta heads downstairs"]
    C --> R{"Who can you help before launch?"}
    D --> R
    R -->|Marta| M["Relay a current invitation past the bend"]
    R -->|Lina| L["Find someone willing to travel with her"]
    M --> B["Watch who boards and who stays behind"]
    L --> B
    R -->|Neither| B
    B -->|Another boat| R
    B -->|02:20 · Titanic sinks| E["Learn who survived"]
    E -->|Unchanged first night| F["Go on · Marta calls again"]
    E -->|Changed rescue| K["Keep the rescue or retry"]
```

You feel the scrape. Carry on from where you stand. If you arranged company for Lina earlier, you can follow Marta while Lina has help. Try either effort first, both if time allows, or neither.

- **3 · Before the bend.** Marta saw Tomas turned away and missed the next invitation. Her turn starts the countdown. Beside the crewman, press **E** to ask him to call again. Marta can check the invitation and bring several parties back. At the bend, or sooner if the crew withdraw the invitation, the prompt disappears. Without a new call she leads the retreat downstairs. Follow her and ask a neighbour to relay a current invitation. A stale one may lead to an empty rail.
- **Stay with Lina.** She heard the call and fears going alone. Ask Tomas to introduce someone she knows who will go with her. Both must agree. While they decide, the retreat can reach the stairs. Other couples can make introductions in turn.

**No countdown for a promise or a boat.** An open reply waits. Leaving makes no promise and preserves any help already agreed. As you move, the crew keep loading boats. Both groups share the same narrow approach. Either effort can help dozens more escape, but even a timely call guarantees nobody a seat. If the rail is empty, look for the next call. Without either effort or earlier arrangements, Marta’s group retreats and Lina waits with Tomas.

## Which night would you keep?

| What changed | What becomes of the wave |
| --- | --- |
| No effective help | Titanic sinks. A minority aboard survive. Nobody in Lina and Tomas’s small party does. A survivor remembers Tomas still waving. |
| One possible rescue | Titanic sinks. Lina escapes with her companion. Tomas dies. If you told Lina the crew never promised he would follow, they had a chance to wave goodbye. Later she shows her companion how long she used to make him wait. |
| Prevention | Everyone aboard survives this danger. At breakfast Lina waves first. This time Tomas makes her wait. |

**No countdown here.** Confirm safe arrival or learn people’s fates before choosing. A later account fills in the gaps even if you died. Saving only the dress or list leaves the night unchanged. On that first night **Go on** leads back to supper. After a rescue or prevention, **Keep this outcome** records it on confirmation. **Try again** gives up that rescue and goodbye. Leave the decision open and nothing is recorded, lost or restarted. Replay preserves an accepted outcome.

## The first return

Darkness. “Hello? Are you listening to me?” Marta holds the folded message again. The dress is white. The glass is back. Only you remember. You can go straight to the steward, find Lina before the crowd forms or reach for the glass. Someone who keeps a first success may never see this moment.
