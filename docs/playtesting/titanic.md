# Where You Left Me · private facilitator copy

> **Archive.** For current work use the [project roadmap](../planning/roadmap.md).

**G08 unverified.** No player observations. The muted, large-text Ivy and direct Ada runs are technical evidence only. Keep this sheet, solutions and notes out of the archive. Show players only the normal Windows game and [controls card](titanic-controls.txt).

## S21 · Before a visit

No contact or booking without separate authorization. Require authorized sessions and a recorded Titanic G07 pass for the exact candidate in the [verification record](../tasks/titanic-m5.md) before play. Stop for a crash, blocked progress, missing critical cue, incorrect result or save failure. Record the first divergence and preserve the visit. Resume only after rechecking the affected routes and an unchanged control.

At 1280 × 720 on a saved title, Q and Quit may wrap onto separate lines. The controls card keeps them together.

Use the [small study design](../planning/prototype-plan.md#recruit-and-run) if authorized. Allow 45–60 minutes each for four newcomers on the original, then four different newcomers on a separately verified revision. Vary first-person experience. Separately observe two original players after 3–5 days for about 20 minutes each, on the **original** with fresh visits, the same anonymous codes and no recap. Begin shows the opening again, unlike an immediate retry. Record in-game reminders before each recovery and separate prompted recognition from unaided recall. Defer discussion of specific gestures until after any delayed visit.

### Fresh supervised launch · original only

The checked extraction is `Builds/Titanic-M5/Neverwas.exe`. Direct launch can use existing saves. For each visit run this block once in PowerShell at `D:\GameDev\neverwas`. It verifies the original archive, extracts a private copy and sets `NEVERWAS_VISIT` only for the child. No test switches. Keep the revision under its own ID and verified hash.

```powershell
& {
    $ErrorActionPreference = 'Stop'
    $zip = Resolve-Path 'Builds/Neverwas-Titanic-M5.zip'
    $sha = '27e5b3d6725514368b7f0cd496b114ad0e27bc4d392464aab31698a57adfb1e8'
    if ((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne $sha) { throw 'Archive changed' }
    $id = [Guid]::NewGuid().ToString('N')
    $dir = Join-Path $PWD "Local/Playtests/Titanic-M5/$id"
    New-Item -ItemType Directory -Path $dir | Out-Null
    Expand-Archive -LiteralPath $zip -DestinationPath $dir
    $start = [Diagnostics.ProcessStartInfo]::new((Join-Path $dir 'Neverwas.exe'))
    $start.WorkingDirectory = $dir
    $start.UseShellExecute = $false
    $start.EnvironmentVariables['NEVERWAS_VISIT'] = $id
    $id
    [Diagnostics.Process]::Start($start) | Out-Null
}
```

Check **Enter Begin** before handoff. Stop on Replay, Saved night or a warning. Never clear or reuse a visit, even after a failed launch. Game records use `Visits/<id>` under the Windows save folder. Keep the desktop private. Store the form under ignored `Local/Playtests/<build>/<code>-<visit>.md`. Obtain permission before recording audio or video.

## Observe without prompting

Explain controls and the option to stop. Give no history, objective, loop explanation or route. Let players choose whether to watch or skip, explore, retry, accept or stop. Observe through any next attempt before asking questions. Record the first stall before helping and mark help and spoilers separately.

### Blank visit form

| Code / visit ID / round / days since first | Build / SHA-256 | Machine / resolution / sound / text / motion | First-person experience / previous exposure |
| --- | --- | --- | --- |
| | | | |

Add rows per event. Distinguish spontaneous predictions from later explanations. Record the first self-directed action, unsupported ideas, navigation losses and repeated setup.

| Attempt / elapsed / ship clock | Prediction / cue already seen / first explicit suggestion | Action / response / confusion | Help or spoiler and when |
| --- | --- | --- | --- |
| | | | |

| Scene / attempt | Watched, skipped where, partial or unseen | Seconds from end or skip to first successful input / missed inputs | Evidence noticed before account / from account |
| --- | --- | --- | --- |
| | | | |

| Attempt | Active / reading / scenes / paused / total | Stair help / deck actions / five fates | Options shown / decision / reason | Who sought next / first change and why |
| --- | --- | --- | --- | --- |
| First | | | | |
| Next or delayed | | | | |

| Delayed visit only | First person relocated / when | Important fact recovered / when | Reminders before each / unaided? |
| --- | --- | --- | --- |
| | | | |

### Ask after play, in order

1. What did you expect, and what gave you that idea? What did you try that you couldn't do?
2. Who lived or died? How could you tell? What made the difference?
3. Who did you look for, and why? What mattered to them? Did that affect anything you did?
4. What did you expect your options to keep or erase? Why keep that night, go back or stop? What did you do differently first, and why?
5. What did you already know about the incident?

Record answers before naming any gesture. Keep prompted recognition separate.

| Answers in order | Strongest action or comment | Competing explanation | One change to test |
| --- | --- | --- | --- |
| | | | |

## S22 · Compare and decide

Use a [round table](../templates/prototype-worksheet.md#6-round-decision) per build and cohort. Report observed / eligible people once per signal, total present, exceptions, exclusions and uncertainty. Keep assisted or spoiled results, pilots and QA separate. Retain unaided failures. Mark thin or missing opportunities inconclusive.

Apply the [working thresholds](../planning/prototype-plan.md#decide-what-to-change) to the four fresh players on the revision.

- Seek at least three each for a prediction grounded in evidence before a suggestion, a self-directed action with understood response, and a person's concern influencing a choice.
- Use each person’s first genuine offer of Continue and Try again, even if it follows a forced return. Check everyone’s understanding of saving versus resetting. Count informed acceptance separately. Seek two voluntary retries begun with a specific plan. Losing Ada, Ivy and George leaves only retry for progression. Exclude forced returns, cancellations, Retry save and post-acceptance replay from voluntary retries.
- Among returners seek two purposeful changes they can explain. Break out forced returns. Report both delayed players' unaided relocation and fact recovery separately.

Compare first watches and skips by scene within comparable outcomes. Keep partial views separate. Check whether players distinguish stair help from boarding and identify causes after skips. Among players who demonstrated the shortcut, who sought George before the next call and why? Consider duty, shorter routes and prior knowledge alongside remembered care. Self-selected viewing cannot establish causation. If skipping hides a cause, restore the evidence in play and retest.

Rank obstacles by people blocked from informed choice. For an authorized revision, test the largest shared obstacle, repeat affected checks and an unaffected route, then compare predicted and observed effects. Record effort by delivery, uncertainty and the smallest follow-up. Gather evidence for gaps. Revise if players care but cannot act or explain outcomes. Reconsider only after understanding without motivation across both rounds. Require technical passes, independent completion, demonstrated choices and independent review before recommending expansion. M5 ends with a recommendation.
