# Task move-to-d

## Specification

**Goal** · Move the complete NEVERWAS working tree to `D:\GameDev\neverwas` including Git metadata, ignored files, local builds and Unity content. Preserve game behavior and the [release](7.2.md).

**Starting point and scope** · D reports Full Repair Needed. Keep recoverable originals on C. Account for generated directories already linked to D. Leave unrelated projects and disk settings alone.

**Expected behavior** · The new location opens independently. Preserve access from the old path where possible. Stop on a destination collision, missing link target, write error or mismatched bytes. Do not overwrite any preexisting project.

**Acceptance** · Verify paths and file contents, including hidden files, and run Git and the harness from D. Confirm the original recovery files remain available. Check the collision guard against an existing path.

## Plan

**People** · 1 lead owns the record, copy, path switch and verification. 2 parallel read-only specialists start together. The harness engineer checks dependencies on the old path. The verification engineer reviews storage and link risks and rechecks the integrated result.

**Skills (2)** · The lead uses neverwas-plan to coordinate. The verifier uses neverwas-evidence to assess failure cases.

**Tools (5)** · PowerShell, Robocopy and Python for inventory, transfer and verification, Git for repository comparisons and nw.py for lead planning and checks.

**Order** · Review independent findings, verify the destination against the original, then switch paths with recovery intact. The lead integrates and records checks after independent review.

## Evidence and handoff

**Results** · 1 lead and 2 specialists completed the planned work. The harness engineer found no runtime or configuration dependency on the old root. The lead used Robocopy for the cross-volume copy. SHA-256 comparisons matched all 860 files from C and the inventory matched all 1,531 directories. The collision test refused an existing destination. The seven former junction targets moved within D. File names, sizes and directory listings matched for 24,690 files, with hashes checked for key binaries and Unity databases.

**Checks** · Git resolved both locations to D with the original working status. The project check and 59 tooling tests passed on both drives. The verifier independently confirmed the old path resolves to D, all seven directories are local, the release hash matches, the extracted executable matches the release and both ZIPs pass CRC checks. Unity and the game were not launched for this move.

**Decisions and next action** · D uses exFAT and reports Full Repair Needed. Git required a user-level safe.directory entry scoped to this repository. Windows held the old root open, so the lead moved its contents and converted the empty folder to a junction. The verified recovery archive at `C:\Users\kyleg\project25\neverwas.pre-D.zip` contains the original C files before handoff, including Git, source and the playable release. It excludes generated folders already on D. Keep the archive while the disk warning remains. No disk repair was attempted. Resume [2.4](2.4.md) from D.
