# Blind sessions · facilitator copy

Give players only the release build and [controls](controls.txt). Keep this sheet, the chapter worksheet, test routes and raw notes out of the archive. This is a blank protocol. No participant results or bookings are recorded here.

## Before play

1. Confirm [7.3](../tasks/7.3.md) has passed G07 for the exact candidate. Preserve the original archive and record its build ID and SHA-256. Check the extracted player on a separate QA account. A crash, soft lock, broken outcome, lost critical cue or save problem stops the session until the affected [technical checks](../planning/prototype-plan.md#6-verification) pass again.
2. Use the local launcher below for each supervised visit. Verify **Begin the day** appears with no previous outcome or save warning. For direct launches use an authorized, isolated Windows account with neither `what-we-owe.v1` nor `preferences.v1.json` under `%USERPROFILE%\AppData\LocalLow\Neverwas\Neverwas`. Leave existing records alone. Extracting a new folder does not isolate saves.
3. Assign anonymous codes. Store one copy of the log below per session under ignored `Local/Playtests/<build-id>/<code>-<visit>.md`. Keep contact details separate. Obtain permission before recording audio or video. No participant outreach or booking without authorization.

| Visit | Who and when | Build and conditions |
| --- | --- | --- |
| [8.1](../tasks/8.1.md) | Four new players, 45–60 minutes each | Original release, clean profiles. Aim for varied first-person experience. |
| [8.2](../tasks/8.2.md) | Team only, after round one | Freeze the original. Rank blockers by affected players and effect on informed choice. Change the largest shared obstacle. Give the revision a new build ID and repeat the failed check plus an unaffected control. |
| [8.3](../tasks/8.3.md) · fresh | Four different players, 45–60 minutes each | Verified revision, clean profiles and the same introduction. |
| [8.3](../tasks/8.3.md) · delayed | Two first-round players, 3–5 days after each original visit, about 20 minutes each | Original archive, same anonymous codes, clean profiles to avoid title-screen reminders. No recap. Note the first person relocated and fact recovered unaided. |

### Invitation draft

Keep this draft private until recruitment is authorized. Offer a choice of session times separately and store replies away from the visit sheets.

> Would you like to try an early first-person game on a Windows PC? You’ll use a keyboard and mouse. No experience with first-person games is required. Please allow 45–60 minutes to play and talk about what you noticed. We’ll take notes under a code. You can stop at any time. We’ll ask separately before any audio or video recording. Some people may be invited back for an optional 20-minute session three to five days later.

Ask how often they play first-person games. Ask about prior knowledge of the incident only after play. Give returnees no reminder of the story or their earlier decisions.

### Local launcher for the facilitator

From the repository root, `python tools/visit.py 0.1.3 --prepare original` checks the local archive and writes blank sheets under `Local/Playtests/0.1.3/`. This step has already run in the working copy. The unused 0.1.2 sheets are superseded. Keep the folder and archive together. The launcher refuses to overwrite a prepared folder. After a revision, use its own version number and `--prepare revision` to produce B1–B4 sheets and a fresh comparison table.

Once G07 passes and a visit is authorized, run `python tools/visit.py 0.1.3 --launch A1-first` for that visit only. Choose A1-first through A4-first for the original round. For return-1 or return-2, record the original anonymous code on the return sheet. For B1-first through B4-first use the verified revision. Keep the notes and facilitator desktop private.

Each launch verifies the pinned archive, extracts a fresh copy and assigns a random ID to the game process only. The visit uses its own `Visits/<id>` folder under the Windows save directory. Neither the ordinary save nor another visit is selected. A used slot stays reserved even if the process stops early. If a launch fails, preserve the notes and folder for investigation. Do not start a second visit from the extracted executable. The launcher isolates game records only. Use a separate Windows account if the participant needs unsupervised desktop access.

## During play

Explain movement, interaction, pause and how to stop. Let the player choose what to do. Avoid questions during timed play. Record what happens before any hint or facilitator help. If someone stalls, note the first point of difficulty and any assistance before they progress. Let them stop, accept or try again on their own. Observe the first change in approach if they return.

### Session log · copy for each visit

| Build ID / archive hash | Code / visit / days since first visit | Machine / resolution / settings | Experience with first-person games |
| --- | --- | --- | --- |
| | | | |

Use one row per event. Separate active elapsed time from reading and pauses. Note the displayed clock separately because waits and actions advance it. Mark each entry as navigation, comprehension, timing, motivation or technical.

| Attempt / time / category | Action or prediction and evidence already seen | Response or missing action | Help given and when | Explanation after play |
| --- | --- | --- | --- | --- |
| | | | | |
| | | | | |
| | | | | |

| Attempt | Active / reading / paused / total | Person and concern that influenced a choice | Outcome and choices actually offered | Choice, reason and next action |
| --- | --- | --- | --- | --- |
| First | | | | |
| Next, if any | | | | |

After play ask the [six debrief questions](../templates/prototype-worksheet.md#ask-after-play), then ask about prior familiarity with the incident. Separate spontaneous statements from retrospective explanations. Record one competing interpretation and the smallest check that could distinguish them.

## Compare visits and decide

Copy the [round decision table](../templates/prototype-worksheet.md#6-round-decision--m8) for each build and cohort. Count each eligible person once per signal. Report observed / eligible, total present, assistance, exclusions and exceptions. Keep technical rehearsals and assisted successes separate. Classify an unchanged outcome with only Retry available for progression as a forced return. Record informed acceptance separately. A missing choice provides no evidence of decision clarity.

Apply the [working thresholds](../planning/prototype-plan.md#decide-what-to-change) to the four fresh players on the revision. Check prediction, agency and attachment separately for at least three people each. Look for at least two voluntary retries with a plan and two purposeful changes explained by returning players. Check understanding for everyone offered a choice. Report whether both delayed players found a person and recovered a fact separately. Mark thin or missing opportunities inconclusive.

For [8.4](../tasks/8.4.md), compare the intended and observed effect of the revision. Include affected checks, effort by milestone, remaining uncertainty and what would change the decision. Proceed only with technical passes and demonstrated independent choices. Revise when players care but encounter barriers. Reconsider the premise only if understanding repeatedly fails to motivate intervention across both rounds. Keep G08 open until the independent review can cite observed actions and explanations.
