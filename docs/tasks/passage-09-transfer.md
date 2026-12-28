# Task passage-09-transfer

## Specification

The user could not save the [Passage 09](./passage-09.md) ZIP. Offer a fresh full ZIP path and a smaller ZIP that extracts directly beside Passage.exe in a copy of 08. Require identical bytes for all 170 shipped files and preserve 08 and 09 originals. An empty destination or a nested extraction fails to produce 09. No upload, game changes or new milestone.

## Plan

One lead owns this record, packaging and checks. Two fresh read-only specialists work in parallel after packaging. transfercheck verifies content against Builds/Neverwas-Passage-08.zip and Neverwas-Passage-09.zip. transfersteps checks Windows folder instructions and wrong-directory risk. Both inspect Builds/P09.zip and Builds/P09-update-from-08.zip. Lead integrates reviews and tests extraction before handoff.

Two skills are neverwas-plan for lead planning and neverwas-evidence for independent checks. Five tools are Git and nw.py for lead status and checks, PowerShell and Python for archive work by all and collaboration for lead assignments. File identity with the previously tested build is sufficient for packaging. The actual remote save remains unobserved.

## Evidence and handoff

The lead and both assigned reviewers completed packaging and review. Builds/P09.zip matches the original 63,393,339 bytes. Builds/P09-update-from-08.zip is 2,241,764 bytes and contains only 24 replacements. PowerShell Expand-Archive with replacement into a disposable clean 08 folder under Artifacts/passage09/transfer-92d61b607bd64852828031ce2f3d6a16 produced 170/170 identical files. The parent directory failed comparison. transfercheck independently confirmed each of the 24 single-file omissions failed. transfersteps confirmed layout and menu identification against the saved image. The initial nw.py check flagged this pending evidence section. Whitespace check passed with existing line-ending warnings.

Close Passage and copy the extracted 08 directory. Extract the update directly into that copy alongside Passage.exe, merge and replace all. Launch the copy and confirm PASSAGE / 09. The remote save failure could not be reproduced here. No Unity rerun or upload. If saving still fails, distinguish a link that fails to open from a failed transfer using the exact client error.
