# Task before-midnight-flow

## Specification

**Goal** · Explain Before Midnight G01 r3 A with a visual flow, preserving chapter rules

**Starting point and scope** · Explain [The Reply](../chapters/phase-2-first.md) from the [Phase 2 plan](../planning/phase-2.md). This is a reading aid for the current proposal. Leave the alternate pitch, design, review status, game, tools and backlog unchanged.

**Expected behavior** · Trace discovery and immediate action through the steward. Show an unsupported appeal, a revised one, timely prevention, a missed chance and both independent evacuation efforts. Distinguish ship and party survival. Show what can be kept or retried.

**Acceptance** · Follow all three outcomes on paper. A late reply to timely action still yields a safe crossing. A late action leaves room to help passengers. Removing supper must leave a first attempt possible. Test the interactive comparison and check narrow layout and links.

## Plan

**People** · 1 lead and 2 parallel specialists. The project_writer owns only docs/chapters/before-midnight-flow.md, a short Mermaid flow with a plain reading path. The verification_engineer independently derives counterexamples read-only and then reviews both integrated views. Lead owns this record, a link in docs/chapters/phase-2-first.md and the interactive comparison in the conversation.

**Skills (5)** · Lead uses neverwas-plan for coordination, neverwas-scenario for chapter boundaries and visualize for the interactive flow. The writer uses scenario-outcomes to check the three aftermaths. Reviewer uses neverwas-evidence for the integrated challenge.

**Tools (9)** · Git for scope and diff, PowerShell for all readers, apply_patch for writers, nw.py for lead checks, Python, Playwright and Edge for lead interaction and layout checks, render.py for the conversation preview and Mermaid for diagram checks.

**Order** · Writer, reviewer and lead start from r3 together. Lead links the document, compares the two versions, checks interactions, inspects changes and runs nw.py check. Reviewer rechecks the combined result and corrections before lead records evidence. No new chapter checkpoint.

## Evidence and handoff

**Results** · One lead, project_writer and verification_engineer. Writer drafted [the guide](../chapters/before-midnight-flow.md). Lead added the silent path and evacuation loop after handoff, linked it from [pitch A](../chapters/phase-2-first.md), and made the interactive comparison for this conversation. The reviewer traced the combined sources and found the three outcomes, first attempt, revised warning and timing consistent with r3. Skipping supper was checked on paper.

**Checks** · Both diagrams rendered in Mermaid 11.6.0. Verified the document links. Edge passed at 736 and 320 px for a silent passenger, prediction and specific appeal, each with four choices after impact, plus timely action with either reply. The two safe runs removed the evacuation. Checked restored selections and no horizontal overflow. Rebuilt the temporary preview after an overwrite guard and repeated the checks on the final text. The preview warning concerned widget state, the only host feature used. nw.py check and git diff --check passed with existing line ending warnings.

**Decisions and next action** · The comparison shows example rescues. The guide covers a missed boat and competition for space. No Unity changes, playable tests or checkpoint advancement. Research into access to the watch and timing of effective action remains open at G02.
