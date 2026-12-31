# Task bm-vq02-spill

## Specification

**Goal** · [Visual Quality Milestone 2](../planning/before-midnight-visual-milestones.md#milestone-2) only. Make the risk to the woman in white and the cause of the spill readable at the approved table before the player acts. Posed Blender source and screenshots for creator review. Leave animation, fluid simulation, Unity, play tests, distribution and later milestones untouched.

**Starting point** · Preserve the corrected master (`223ae24:art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend`), Supper Thumb 14, Supper R2, frame 1. Protect Marta, both thumb gaps under 0.25 mm, the paper, lighting, calm sea, glass at rest and open route. Repeat Grip, Listener and Seat with additions hidden. Derive Wide and Aisle controls afresh. Log and retest any blocking change separately.

**Acceptance** · Hold 75° horizontal Seat, exposure and lighting fixed. Pair the clean live return with imminent contact. Show the turning diner tipping the bowl, wine reaching the skirt and the woman looking down as she rises. Moving the glass leaves both fabrics dry and a positive miss distance. Warning her clears the skirt and wets the cloth. Stopping service shows the waiter going around with the glass upright. Show the new faces and gestures close, contact in profile and supported tray from the aisle. Use [chapter art](../chapters/before-midnight-art.md), [composition](../design/interface/supper.png) and [art bible](../design/art-bible.md).

**Rejection test** · First test in clay from the protected seat. Require visible skirt left, glass reachable, wire right and waiter rear left. Check swept elbow against bowl in profile, both plausible liquid paths, hand support, occupied clearance and 0.95 m minimum free aisle in unoccupied control. Reject camera cheats, hidden signals, floating props, blocked exit, visible penetration or generic faces even after numerical checks pass. Rework and repeat affected checks plus a protected comparison.

## Plan

**Render priority · M2 active** · The existing operator and review batches use the primary editor on 9876. Memory headroom fell below 1 GB during the 07f stance test. Stagger all heavy Blender work on this host per [the coordination guide](../engineering/vq-parallel.md). The other studies’ render lock does not cover M2.

**Active ownership** · The creator assigned this standalone NEVERWAS chat (01a2c02c) to restart C01. One lead and eleven fresh specialists across the six waves below. The lead uses neverwas-plan and 3d-model, checks sessions with Codex app and owns the design sheet and gallery under review/. The operator alone writes scene and evidence outside review/ and modules/. No successor launch. Target 0–1 mm surface gaps for contact and palm, positive separation throughout the miss and detour, zero overlap with the wire. Refine limits at C01.

One fresh milestone lead owns this record, decisions, evidence integration and updates to the roadmap and project record. The new sidebar lead also owns Artifacts/bm-vq02-spill/review/ for the local screenshot gallery. Six specialist roles plus five isolated module authors, up to three specialists at once in the fresh chat. All child sessions use fork_turns="none". Only the lead dispatches. Advisers and independent reviewers have read-only access.

1. On corrected c152325e, vq_ref (reference_researcher, model-references) checks dated construction and inventions, vq_art (art_director, model-concept) specifies silhouettes, vq_tech (technical_artist, model-technical) sets scale, contacts and cost. Reconcile C01 before construction.
2. On C01, vq_studio (blender_specialist, model-scene and model-blockout) verifies isolated scene and device, saves clay and measured views. Only studio operates Blender MCP and writes art/blender/bm-vq02-spill/ and render evidence under Artifacts/bm-vq02-spill/. vq_review (asset_reviewer, model-review-visual) challenges the wrong approach, reach and sightlines. vq_art checks framing. Require independent C02 pass on saved views before detail.
3. After C02, assign vq_people, vq_clothes and vq_props separate character, tailoring and service modules, then vq_wine and vq_surface liquid and material modules. These five authors use model-forms, model-detail, model-topology or model-materials as applicable and own only people.py, clothes.py, props.py, wine.py and surface.py respectively in Artifacts/bm-vq02-spill/modules/. No editor access. Studio integrates serially, saves 05, 06, 07, 08 in order. In parallel vq_tech uses model-review-technical for geometry and contacts and vq_review tests silhouette, gaze and controls. Review each saved pass before advancing.
4. On C06 studio applies stage 11, vq_mat (material_artist, model-review-technical) tests skin, cloth, glass and paper response, vq_review judges color and grayscale in neutral and scene light. Reopen exclusions if mapping, baking or rigs enter scope.
5. Preserve the detailed master. Studio uses model-optimize for 13, vq_tech checks evaluated costs and dependencies, vq_review checks protected detail and expression.
6. Studio uses model-compare to reopen 14 in isolation, hash and capture. vq_review and vq_tech independently judge the same revision visually and technically. Lead inspects full frames at 1:1, saves logs and verdicts, repeats failures and controls, runs python tools/nw.py check, python tools/nw.py check --model bm-vq02-spill and git diff --check. Show screenshots and hold for explicit creator approval before expanding.

18 skills across the assignments above. $neverwas-plan (lead), $neverwas-evidence (independent review), $3d-model (blender_specialist), $neverwas-blender (blender_specialist), $neverwas-asset-review (asset_reviewer), $model-references, $model-concept, $model-technical, $model-scene, $model-blockout, $model-review-visual, $model-forms, $model-detail, $model-topology, $model-review-technical, $model-materials, $model-optimize, $model-compare

Ten tools. Git and PowerShell for checkout and ownership checks, Codex app for the fresh thread, collaboration for specialist waves, nw.py for lead planning and verification, web search for dated references, Python for module authors and verification, Blender MCP for studio, view_image for visual inspection and headless Chrome for the new lead to check the gallery.

## Evidence and handoff

**Restart** · Lead confirmed D:/GameDev/neverwas at 34c65e3 and no competing active session. Original and all three frame hashes match the corrected manifest. Previous release below is historical. Fresh C01 complete. Restarted from C01. See subsequent decisions below.

**C01 · sheet 1** · vq_ref used [1911 voile](https://fashion2fiber.osu.edu/items/show/1463), [London twill suit](https://collections.lacma.org/object/151993), [saloon service](https://www.titanicinquiry.org/USInq2/AmInq07Crowe01.php), [plated tray analogue](https://www.astebolaffi.it/pdf/auctions/810.pdf#page=88) and [cotton spread](https://www.mdpi.com/1996-1944/15/6/1998). People, supper accident, white service coat, finish and wet edges are inventions. vq_art and vq_tech reconciled in Artifacts/bm-vq02-spill/review/design.md. Test far side with raised skirt fold first. Chair 07 is 937 mm from bowl. A seated lap is hidden. Preserve the table and switch off any setting or seat shifts for controls. Compare a continuous fold against the likely napkin confusion. Source only. Cost triggers prompt review, never detail reduction for time.

**04a · Rework** · vq_studio verified clean isolated MCP 51572, Blender 5.3.1 protocol 19, CPU. Fresh reference/Original-Wide and Original-Aisle at 1080p on c152325e (9eeffeda, b4ceb9ac). Lead inspected both and tested review/references.html with all five R2 references in Chrome. Evidence hereafter relative to Artifacts/bm-vq02-spill/. First assembly preserved as art/blender/bm-vq02-spill/Spill-04a.blend (34d26f68). Shifted chairs 02 and 03 to X −.48 and −1.035 m, cleared plate, serviette and flatware at 02. Restore these for Control. Lead and operator saw hidden waiter, forearm crossing wire in projection and napkin confusion in 04a/Trial-Before-Seat.png. Open gap, lower arm and show the waist join. No detail authorized.

**04b–d · Rework** · vq_art and vq_review independently rejected 04b (671da652). See Test-Spill-Seat, Test-Spill-Aisle and Test-Strike-Profile. The tray touched the diner’s nose in projection and the pickup looked square. Actual upper sleeve clipped even with an acceptable elbow gap. Studio corrected the derivative linen drop for thigh clearance, shifted the head, tested the narrower fold and sleeve and preserved the base linen. At 04d (39bfba71) Strike-Profile and Trial-Spill-Seat showed progress. Move clipped the glass foot. Require a clean fold edge, clearer detour and full sweep proof.

**04e–g · Rework** · Trial positions changed to (−.48,−.629,.75) for Move and 61° change of heading for Stop. 04g (dda61b3e) Clay-Move-Seat and Clay-Warn-Seat show the dry miss and successful withdrawal. vq_review and vq_art rejected the square end of the pickup, tray projection against the turning face and uncertain load support. Lead found the provisional impact marker floating on one side. Keep the landing, curve the pickup, use flat supports and retest the approach.

**04j** · vq_art passed framing for Before, Spill, Warn, Move and Stop (35da9a60). Lead rejected tray balance despite 0.20 mm palm gap. vq_tech measured a 127.1 mm horizontal load offset and identified a 32 mm discontinuity inside the tipped bowl. The near-elbow gap of .724 mm is supported. A single separating plane was inconclusive for the wire. A separate interval check of each arm section against the wire bounds found at least 24.34 mm clearance in 04j. Recheck on accepted pose. Additional C02 technical review in sequence within the three available slots. Operator and lead agreed the module interface in review/contract.md.

**C02 · 04L accepted** · Lead matched 8982cd87 on disk. vq_review independently passed the five blockouts on full-size Mono and Clay comparisons. The pickup now grows out of the waist, the tray clears the profile by 60 px and the arm misses on Move. vq_tech independently confirmed the .95 m empty box, padded 61° occupied sweep, .20 mm centered palm and cover and 17.87 mm minimum wire clearance. See 04L/proof.json and Clay-Strike-Profile, Spill-Service, Stop-Detour and Seat pairs. Adjustments are confined to derivative chairs 02–03, setting 02 and the cloth hanging over knees. C03 must replace the landing marker and close the 33.84 mm internal pool gap in 04L/section.svg. Normalize the diner’s joint spacing and repeat all contacts. Only stage 05 is released to the authors.

**Wave 3 · author rehearsal** · vq_people (5da17c11), vq_clothes (6e62ec0e) and vq_props (42d90bda) handed off 05, followed by vq_wine (07823af4). vq_surface advised on names and materials only. Isolated geometry tests covered all poses. Tray well 1.2 mm thick. D arm nominal 327 and 228 mm. Continuous fill and sheet share a lip, footprint shaped on actual skirt or linen. Standalone trials predict Z .794 and .750 m, pending assembled checks. Use a dark blue service coat with bright shirt and bow to isolate the skirt and tray, subject to C08. Preserve the R2 glass and check its original ruby tint for a second apparent level.

**05a · Rework** · 997df21d. vq_review and lead found pinched shoulders, staring eyes, severe hair part and weak chin in Mono-Spill-Lady and Clay-Before-Seat. vq_tech confirmed changing W bone lengths and a false tilted wine line from the protected object-space ruby tint. D right hand crossed the spoon and trousers met the apron. vq_people and vq_clothes correcting the primary forms. vq_studio to override only the two tipped copies with clear glass and repeat Seat plus Control. Keep the .287 mm gather and .21 mm centered support.

**05b · Rework** · 21e9724a. Better lids, grip, jaw and shoulders. D right hand now clears spoon and trousers clear apron in Strike. Clear Flint on Spill and Warn removes the false reservoir in Clay-Spill-Seat. No change to dry glasses. protected.json confirms unchanged rig and thumb/support gaps (L .109/.095, R .123/.015 mm). vq_review rejected the sharply tapered diner torso and ridge across the waiter’s chest at Solid-Spill-Quarter and Solid-Before-High. vq_tech measured constant W arm lengths but spotted band clipping in Hold. Keep all contacts on the clothing revision.

**C03 · 05c accepted** · f20021da, vq_review on Solid-Before-High, Clay-Before-Seat, Solid-Spill-Pair and Quarter. The ridge is gone, lower chest restored and band clear. Service alone shifted per 05c/service_shift_mm.json to leave room for hair, start .15 m farther back and separate the tray from D. vq_tech confirmed the revised approach, turn and both wet endpoints. Lead matched source and modules and ran review/checks.py on rejected 05a (caught seven conflicts) and passing 05b and 05c (60 checks each). See 05c/proof.json, protected.json, Clay-Spill-Landing and Hold. Revisit grip, sleeves, same-actor edges and hair in 06.

**06a · Rework** · e48822c0. vq_review saw a bright shirt strip below the squared-off tie in Clay-Before-Seat and Solid-Spill-Pair. vq_tech confirmed exposed scalp in Clay-Before-Page around (572,119). Fit a real waistcoat overlap and soften the groom. Studio’s preview queue stopped on a batch variable error. Repeat affected views and controls on 06b. Underlying waist rings retain at least 1.9 mm cover at sampled heights. The gathered fold sits in front on purpose. The 29 twisted skirt quads are outside the grip and impact. Split on their better diagonal at 08 and regenerate the footprint.

**06b · in assembly** · Lead confirmed 60 checks on 06a despite the visible defects. Reverse GripSide also showed a 6.6 mm pinched thumb web. vq_people f7068b84 changed the web to 14.3 mm and corrected hair coverage. vq_clothes 8980f7a4 closed the waistcoat. vq_studio to capture the same views from Spill-06b.blend and repeat all seven states before detail.

**06b · Rework** · cd4a5863. Independent vq_tech pass on seven poses in proof.json and sections.json. All 63 lead checks passed with eight additional diagnostic views logged separately from unchanged cameras. vq_review confirmed repaired GripSide, tie and Page. Lead and studio found a pinpoint of exposed skin in Clay-Spill-Across, near (471,117). hair-probe.json isolated the 1.54 mm breakthrough behind the ear. Recheck the roots on both sides before detail. Default MCP listener 51572 on 9876 remains isolated from the separate harness listeners on other ports.

**06b · further side checks** · Lead audited 74 captures including 45 Cycles previews. vq_review passed all seven seated outcomes and both profiles. In Clay-Stop-Detour the nearer thigh broke through the hem. vq_clothes identified 31 mm excess, contact with hanging fingers and an off-axis boot. Require a planted stride under the coat and recheck the 61° sweep. Preserve pose references and record new lower body coordinates. Add a clear impact view because the shaker hides the linen landing in Warn-Landing. vq_people feb3489b supplied the isolated nape correction for the two views.

**06c · Rework** · 2ff9ca13. vq_review confirmed the two scalp spots and broken hem disappeared. vq_tech confirmed coat coverage ≥4.30 mm and flagged the rear boot crescent. Lead and studio verified Clay-Stop-Rear and boots.json. 10 of 56 right boot cap vertices project through the trouser. vq_clothes 06a80628 tapered the top 7 mm forward while preserving the sole for another pass. New staggered gait in lower() uses local knee and boot XY in mm from the pelvis rotated by spin + .39 radians, L (126,−81) (148,−105), R (−107,31) (−181,116). Keep the revised Impact view clear of the shaker.

**C04 · 06d accepted** · a91d46de. Independent vq_review and vq_tech pass. Lead checked Rear, Sole, Stride, LeftEar, profile and impact comparisons. See 06d/correction-proof.json, sections.json, proof.json, Clay-Stop-Rear and control pairs. Matched evaluation leaves exactly seven revised boots and 1,650 unchanged signatures. 37,660 sections clear. Five controls match 06c pixel data. review/checks.py passed all 63 including source and protected baselines. Release stage 07. Retain the hand grip and free folds, replace heavy hair ridges with fine locks, finish facial, tailoring, plated and liquid details. Match close against Seat and keep all seven controls on contacts.

**Coordination · during 07** · Creator confirmed continuity in the original session. Read [parallel production](../engineering/vq-parallel.md) and updated AGENTS.md. Primary moved from 34c65e3 to a8f0cf5 for harness changes only. Ownership, files and review assignments unchanged. Verified 06d a91d46de, c152325e, the three original frames, and Blender 51572 started 12:39:20 on port 9876. M2 retains render priority outside the other studies’ lock. No new lease, editor, worktree or milestone. vq_people, vq_clothes and vq_props started 07 together, then vq_wine when the first slot freed.

**07a · assembly** · Lead froze people ea99016f, clothes 8b761361, props 89508f8d and wine 51618fb0. Planned source art exceeds the sheet’s review thresholds for W, D and S. Keep the tapered hair, eyelid, hand and tailoring geometry for the R2 close-ups. Share identical meshes across poses. New swept banks replace the original comb caps. Test remaining caps at 08. On fitting the yoke we found a hidden chin overlap on Spill in 06d. Compare ≥2 mm intended chin clearance in 07a and unchanged grip and stain. vq_studio owns the saved assembly and renders in progress. Review against 06 at Seat and close.

**07a · Rework** · f8adeaf4. vq_review, operator and lead saw a bald band below all three hairlines in Clay-Before-Lady, Diner and Page plus a bare area in Solid-Spill-Seat and Nape. vq_tech confirmed four clipped pintucks in Solid-Before-Yoke. Return unfinished sleeve and skirt cords into seams. Preserve 2.089 mm chin-to-embroidery clearance and inspect collar behind jaw. Seven poses passed, controls rig and fingers preserved, 42 captures audited. W 2,079,180, D 1,314,774, S 1,080,386, T 49,920 and F 48,916 triangles in Spill. Direct strands and close detail account for the overages. Check sharp fibre bends and skirt diagonals at 08.

**07b · assembly** · 07a/collar-mm.json confirmed fine lace edges through the neck from the Chin view. vq_clothes 4f8a45c6 gathered the lace, bound the upright pintucks and returned trim into seams. vq_people 74b83b6b fitted the hairline, nape and coil and reports no remaining samples folded on both diagonals after a localized turn correction. Keep all strands, linked across poses. vq_studio to verify in 07b against Seat and close. Use Plant to show the diner’s hand and elbow. Preserve all previous revisions.

**07b · Rework** · 369a1dc8. Lead verified hair in Clay-Before-Lady, Diner, Page and Seat. vq_review and vq_tech confirmed trimmed seams, improved hair and lower collar still emerging through the bodice. See Before-throat.json and Solid-Before-Yoke. All 63 lead checks pass. 07a’s 288 neck contacts with the lace are gone, and chin clearances are 2.318 and 2.149 mm. Retain 4,560,102 shared hair fibre triangles in the detailed master. Without those strands the three characters remain below their review thresholds. Repeat on 07c with the lower collar recessed.

**07c · assembly** · vq_clothes d9b2e269 changed W collar rows 0–5 only. Preserve 07b in full. vq_studio to transfer the changed collar, verify signatures of unchanged geometry and compare Before-Yoke, Spill-Chin and Warn-Across against 07b/collar-wall.json (up to 5.128 mm through the fabric). Reopen for full assembly checks and close captures with memory-intensive jobs staggered. 07c not yet accepted.

**07c · high-detail review and reopened forms** · 6050d013 saved and kept in full. Only seven W collars changed out of 1,898 meshes. vq_tech and lead passed 118 assertions including seven profiles. Negative comparison now catches both 07a lace breaches. All 147 previously exposed collar rays hit the bodice. Minimum cover 3.97 mm over rows 0–3. Warn retains a turned edge under the lace. 402 protected mesh signatures unchanged.

The creator requested a stricter reassessment. vq_art, vq_review, operator and lead rejected the jacket armholes and rectangular fabric bridge in Clay-Before-Points, High, Solid-Spill-Across and Solid-Warn-Hold. D’s eyes miss the tray edge by roughly 14°. GripSide and Plant need better hand weight and articulation. Numbers alone missed these. Return to C03 for the affected silhouettes in the existing detailed assembly, then repeat C04 fit and C05 close comparison. Preserve 07c as control. No restart. vq_clothes owns shoulder, chest and fabric shapes. vq_people owns eyes and hand anatomy. vq_wine checks the footprint on the revised skirt. vq_props tests service detail. Studio keeps all existing controls and retests all affected poses. Recheck with vq_art, vq_review and vq_tech across the available slots.

**07d · focused revision** · 07c/eyelines.json confirms the closest tray vertices are 14.07° and 14.58° away from D’s sightlines. Try a turn in the upper jacket too, coupling neck and eye movements. 07c/crown-patch.json identified 346 exposed cap samples among 586. Replace the empty hand on Warn with a real fold brought toward her body, checking thumb and finger there too. vq_art found the tray convincing. Keep 89508f8d. vq_wine to unite the abrupt stream and separate crescent in Clay-Spill-Break and adapt to the new skirt profile. Check rear stance, natural sleeves, eyelids and nails. Use the same seated camera. Earlier thresholds for content and fit still apply, with the warning withdrawal measured by skirt clearance from the wine.

**07c · preview recovery** · While 07d authors were revising the affected assets, 07c/Clay.log stopped after 44 complete PNGs before Stop-Aft. Background PID 7384 had exited at recheck. No matching crash report in the application log. Lead verified the 44 Cycles and 39 viewport files by PNG audit. Clean editor 51572 still owns 9876. The operator will check the terminated job before resuming the missing 18 only, preserve the original log and compare five controls. No other editor is assigned here.

**Current rendering assignment** · M2 priority in use. Recovery of the remaining 18 clay views from 07c and the new detailed source pass are in progress on this host. At 15:46 the operator staggered memory-intensive work around a separate study. Keep the current source and all successful frames. vq_wine 5e833774 changed the wet film to a continuous spreading fan, compared with 214.79 and 218.54 mL modelled in 07c. Standalone revised volumes including the film are 287.59 and 287.54 mL against 287.48 mL at rest. Repeat on saved meshes. Lead’s review/gaze.py flags the prior D turn off-target and both W eye targets as comparisons for 07d.

**07d · author handoff** · eab43f65 people, bfc70b2e clothes, 89508f8d props and 5e833774 wine verified. D head turns to −114° on a −36° upper jacket. Clean/Stop pitch is 10° with anchor 5 mm lower, to clear the tie. W dry yaw 55° and wet 47°. S waist recentered, knees at local Y −123 and +8 mm with boots unchanged. Keep the measured held pinch when the skirt moves 106 mm left, 71 mm back and 32 mm down on warning. The published clays remain working studies only. Recheck primary forms first on the detailed scene, fit second and detail third before topology.

**07d and 07d2 · C03 rework** · The missing 18 captures on 07c were recovered. Audit verifies 101 images total, 62 Cycles. All five controls match 05c and 06d. 07d 5a3a7e80 introduced a camera called Return that collided with an original name in the derivative. Rig check caught this. 07d2 5da5e5ab restores Return and calls the extra view Pullback. 1,897 mesh signatures unchanged and 89 earlier cameras and lights matched. New camera names checked for collisions. Lead verified R2 separately.

07d gaze checks catch all earlier D misses and confirm both eyes reach the tray. 07d proof finds 0.362 mm warning grip, 103.566 mm drink patch clearance to skirt and 287.58/287.55 mL including thin film against 287.47 mL at rest. vq_art and vq_review accepted the new gather and planted hand but identified a pinched neck on D in Before-Points, disconnected shoulder in Spill-Aisle, and startled dry eyelids on W, D and S. Five W collar samples and lace contact in both wet states also flagged in checks-07d.json. Keep the gaze targets, contact, wrist and grip improvements. vq_people and vq_clothes to correct these forms and overlaps for 07e before repeating primary review.

**07e · assembly** · 07d2 90 images passed PNG audit. All five controls match 05c, 06d and 07c pixel data. Recheck D neck, all relaxed eyelids, wet W neck sections, W crown strand coverage, all shoulders, Warn elbow and yoke and revised hems. Source modules d0385536, 92cebfc9, 89508f8d, 5e833774. Retest clean L welt at 0.31 mm intended clearance. Check W wet skin against the whole collar through the turn.

**07e · C03 rework** · 03a09b99. vq_art and vq_review confirm the lids and D jaw are improved. Lead concurs with rejection. The tray comes within 2.259 px of D in Seat bounds. W’s neck has a hard fold in Solid-Spill-Quarter. vq_people to correct the throat and check target after shifting service. Studio to test moving the service path farther away with an occupied sweep check, preserve Stop stance and create a clean portrait angle clear of Marta. Keep the existing angles. No change to Seat.

**07f · jacket** · Lead and vq_review see an outward bow halfway up D’s right upper arm in 07e/Solid-Before-Pair. vq_clothes to correct the sleeve head and line of the upper arm and inspect the scalloped trim on Warn-Hold while vq_people corrects the neck. Recheck assembled against 07e.

**07e · evidence** · checks-07e.json rejects five of 139 measurements on the tray. Require at least ten pixels between the tray and both heads in the five turning poses at 1920 × 1080, and verify the silhouettes by eye. 42 measured rays checked. Studio reports 37,660 contained sections but three intersecting face pairs at a pocket welt in Clean and Stop. vq_clothes will ease the left sleeve there. Side rays on the wet woman show a fold and a gap to the collar, with closed skin. Compare jaw-Spill, jaw-Warn, Solid-Spill-Quarter, welt-raw and projection-trial. Move the service turn by X −25 and Y +60 mm, preserving Clean and Stop if the sweep holds. Keep both portraits and use Glance for the cleaner angle. Lead verified decoded 07d2 control pixels against 06d independently with review/control-metrics.ps1. Repeat at full size against R2.

**07f · provisional views** · 07e-neckTrial/inputs.json identifies W trial and temporary service shift on 07e. Lead compared Candidate-Spill-Cervical against 07e/Study-Spill-Cervical. 1377c624 restores a continuous curve and keeps the relief above the lace. W wet anchor (+2,+13,+6) mm. Tested D wrist heading −23.61° for Clean and Stop, improving the resting fingers from Y 1080.20 px to projected 1067.85. Two additional assertions now catch the old crop. 07e 77 captures audited. Reinspect after saved assembly. Gallery gained side-by-side seated and detail views. Existing browser checks still pass on clay and references.

**07f · assembly** · Before-Glance exposed a protruding shirt behind the diner’s collar. 7c73736b recesses the collar, reshapes his right shoulder and eases the left sleeve at the welt only on Clean and Stop. Standalone arm checks report zero affected trim intersections and preserve rows 68 onward. vq_clothes confirmed a continuous hem from two reverse angles on Warn. 1377c624, 89508f8d and 5e833774 frozen with it. Recheck on assembled views.

**07f · C03 rework** · 7863d57f. Both reviewers and lead confirm W neck contour and D shirt improvements, gaze and hand framing. D-collar-exposure confirms the only remaining protrusions past the shirt fall beneath the tie and collar points by ≥3.26 mm. Reject the right jacket shoulder. See Solid-Before-Points hook, Clean-Points ledge and Spill-Aisle angular cap. vq_clothes to refit this shoulder and verify seated and turned states. vq_people to repair the spot above the sideburn in Clean-Diner and relieve a wet chin collision against the bodice and inset. Preserve C03 work on nape, contact, aim and hand. Measure actual projected contours for W’s wet hair above the tray. Require ten pixels between silhouettes. Consult the rotated separation test when horizontal bounds alone are inconclusive.

**07g · service balance** · The closer profile Mono-Before-StudyReach exposes an excessive bow at the waist during service. Recheck the hip line in profile, through the occupied turn and from Seat. vq_studio adjusts service hip and waist toward the upper body, vq_clothes coordinates tailoring without changing grip. 07f had .724 mm reach, 31.247 mm miss, 42 gaze rays meeting their targets and 37,660 sections clear. Reopen these on the new pose. Lead checks also flagged Spill chin contact against the embroidery and bodice, up to 0.559 mm at the bodice.

**07f · measured comparison** · Lead verified all five turns against 07f/seat-separation.json. Using a separating line through projected mesh bounds includes every evaluated hair, head, rim and cover vertex. D–tray minimum 11.89 px, W–tray 21.69 px dry and 24.26 px wet, W–waiter 24.87 and 17.58. The wet hair reaches farther right well above the tray. Each projected gap passes. review/checks.py finds Spill chin alone failing among 165 checks. The white patch in Solid-Clean-Diner is smooth cap emerging through strands, with 935 of 2,760 rays in D-temple.json. vq_people will cover it. vq_review also noted the rigid thigh edge in Solid-Stop-Rear. vq_clothes to soften compression at the chair without disturbing the upper fold. Retest the profile from the unobstructed StudyService direction.

**07g · provisional checks** · Compared StudyService to 07f-stanceTrial/Candidate-Before-ServiceLeft. Hip to shoulders lean drops from 31.33° to 12.67°. 07f-peopleTrial b0efb9c1 preserves the mouth, restores 1.55 and 2.62 mm embroidery clearance and replaces the smooth temple with parted strands. The smooth base shows on 68 of 2,760 rays, down from 935. Lead expanded checks to count exposed cap, cloth and sleeve cuts, gather support, signed liquid and wet film. 07f flags chin and temple. 07f-shoulderTrial 4cae9fda smooths the rear shoulder. Address the slight point in Candidate-Before-Points and recheck in 07g. Primary 9876 verified. Additional editor in another study observed. Staggered heavy processes to keep original captures and quality settings.

**Released · awaiting a separate sidebar chat** · The creator requires a new standalone chat under NEVERWAS for every milestone. No child session may replace a milestone chat. Only specialists run as subagents within it. The attempted sidebar creation returned unknown project ID. The creation tool lists only another host's unrelated project. Desktop control of Codex was blocked by product policy. No sidebar successor or pending creation request was found. The fallback /root/vq02_spill and specialists stopped during C01 and have no write assignment. The coordinator has released all files. Do not resume those agents.

**Fresh start** · In a new NEVERWAS sidebar chat, start Visual Quality Milestone 2 only. Verify D:/GameDev/neverwas, ownership and hashes, then claim this record and repeat the C01 wave from the corrected baseline. Use [the documented brief](../planning/before-midnight-visual-milestones.md#milestone-2) and plan above. Show the matched screenshots for creator approval before expansion. No later milestone is active.

**Interrupted work** · Reference and art advisers started together, technical started when a slot freed. No C01 acceptance, Blender specialist review, new model or VQ02 render. An isolated Blender process opened the approved file. PID 51572 was observed with the reference path. Verify current listener, PID, scene, file and dirty state afresh before any use. The approved SHA256 was unchanged on interruption. Only a draft comparison template, build script and approved-reference preview exist under Artifacts/bm-vq02-spill/review/. The gallery is untested. Check sleeve contact and palm support under 1 mm, positive miss and path clearance, and confirm tolerances at C01.

**Entry** · Coordinator verified D:/GameDev/neverwas at 34c65e3. Existing Before Midnight changes preserved. No existing task, active competing project session or running Blender/Unity editor found. Git status and nw.py status inspected. SHA256 c152325e70d8074c9be391c81ac8487a75421ebeca02ea4e14b56cade795f90d and three PNGs Grip 3814c5f2, Listener 721da498 and Seat 1705e4d7 match Artifacts/bm-supper-thumb/14/render-provenance.json.

### Model quality

Delivery: source

Additional stages: 07

**Asset and revision** · Woman in white on corrected R2. VQ02 candidate pending.

**Visual target** · Visible skirt at Seat, dry clearance on warning, rising downward glance on spill. Apply the specification and protected controls above.

**Resume point** · 07c retained. Reassess affected C03 silhouettes, then C04 and C05.

**Final comparison** · Pending reopened Cycles CPU views, 1920 × 1080, denoised 16 samples, AgX Medium High Contrast, exposure −0.82. Independent art and technical findings pending.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | vq_ref. Dated analogues and inventions in sheet 1 notes above. |
| 02 | Concept development | Pass | vq_art. Sheet 1 part groups, assembled and separated targets at fixed Seat and wider angles. |
| 03 | Technical planning | Pass | vq_tech. Sheet 1 limits for contact, support, displacement, cameras and evaluated costs. |
| 04 | Blockout | Pass | 04L. Curved continuous pickup. .553 mm gather, visible rise and hand withdrawal. |
| 05 | Primary form refinement | Pass | 05c. 264/228 mm W arms, high band follows bodice. .342 mm pickup. |
| 06 | Secondary forms | Pass | 06d. Nape and hair restored. Thumb 0.374 mm and finger 0.584 mm across fold. |
| 07 | Tertiary forms and high-poly detailing | Unverified | Await saved evidence. |
| 08 | Retopology and game mesh | Unverified | Await saved evidence. |
| 09 | UV unwrapping | N/A | Object-space surfaces, no mapped textures planned. |
| 10 | Texture baking | N/A | Direct source shaders with no baked transfer. |
| 11 | Texturing and material development | Unverified | Await saved evidence. |
| 12 | Rigging, skinning and deformation | N/A | Separate static poses without a deforming rig. |
| 13 | Optimization | Unverified | Await saved evidence. |
| 14 | Rendering, comparison and refinement | Unverified | Await saved evidence. |
| 15 | Unity integration and validation | N/A | Blender source only. No import assigned. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Lead reconciled all three reports on c152325e. See sheet 1 and clay rejection test. |
| C02 | Blockout | Pass | vq_review and vq_tech on 8982cd87. See 04L visual and clearance findings above. |
| C03 | Primary forms | Rework | 07c raised skirt profile. |
| C04 | Secondary forms | Unverified | Recheck revised fit against 06d and 07c on all seven poses. |
| C05 | High detail | Rework | 07c collar fixed. Retest affected forms, gaze and fine detail. |
| C06 | Game mesh | Unverified | Await saved evidence. |
| C07 | UV and bake | N/A | Procedural surfaces with no UVs or bake. |
| C08 | Material | Unverified | Await saved evidence. |
| C09 | Deformation | N/A | Static studies with no rig or transitions. |
| C10 | Final | Unverified | Await saved evidence. |

**Correction and decision** · Unverified. Creator approval pending.

### Model quality

Delivery: source

Additional stages: 07

**Asset and revision** · Turning diner on corrected R2. VQ02 candidate pending.

**Visual target** · Elbow reaches glass in profile, visibly misses after displacement. Check sleeve and torso turn. Apply the specification and protected controls above.

**Resume point** · 07c retained. Reassess affected C03 silhouettes, then C04 and C05.

**Final comparison** · Pending reopened Cycles CPU views, 1920 × 1080, denoised 16 samples, AgX Medium High Contrast, exposure −0.82. Independent art and technical findings pending.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | vq_ref. Dated analogues and inventions in sheet 1 notes above. |
| 02 | Concept development | Pass | vq_art. Sheet 1 part groups, assembled and separated targets at fixed Seat and wider angles. |
| 03 | Technical planning | Pass | vq_tech. Sheet 1 limits for contact, support, displacement, cameras and evaluated costs. |
| 04 | Blockout | Pass | 04L. Strike .724 mm elbow gap, at least 24.23 mm swept miss. |
| 05 | Primary form refinement | Pass | 05c. Fuller chest, fixed 327/228 mm sleeve, .724 mm contact and 31.25 mm swept miss. |
| 06 | Secondary forms | Pass | 06d. Tie extends under waistcoat. Sash, elbow and wrist clear. Sleeve 0.724 mm from bowl at Strike. |
| 07 | Tertiary forms and high-poly detailing | Unverified | Await saved evidence. |
| 08 | Retopology and game mesh | Unverified | Await saved evidence. |
| 09 | UV unwrapping | N/A | Object-space surfaces, no mapped textures planned. |
| 10 | Texture baking | N/A | Direct source shaders with no baked transfer. |
| 11 | Texturing and material development | Unverified | Await saved evidence. |
| 12 | Rigging, skinning and deformation | N/A | Separate static poses without a deforming rig. |
| 13 | Optimization | Unverified | Await saved evidence. |
| 14 | Rendering, comparison and refinement | Unverified | Await saved evidence. |
| 15 | Unity integration and validation | N/A | Blender source only. No import assigned. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Lead reconciled all three reports on c152325e. See sheet 1 and clay rejection test. |
| C02 | Blockout | Pass | vq_review and vq_tech on 8982cd87. See 04L visual and clearance findings above. |
| C03 | Primary forms | Rework | 07c jacket silhouette. |
| C04 | Secondary forms | Unverified | Recheck revised fit against 06d and 07c on all seven poses. |
| C05 | High detail | Rework | 07c collar fixed. Retest affected forms, gaze and fine detail. |
| C06 | Game mesh | Unverified | Await saved evidence. |
| C07 | UV and bake | N/A | Procedural surfaces with no UVs or bake. |
| C08 | Material | Unverified | Await saved evidence. |
| C09 | Deformation | N/A | Static studies with no rig or transitions. |
| C10 | Final | Unverified | Await saved evidence. |

**Correction and decision** · Unverified. Creator approval pending.

### Model quality

Delivery: source

Additional stages: 07

**Asset and revision** · Waiter on corrected R2. VQ02 candidate pending.

**Visual target** · Rear-left approach and alternate path, balanced service posture and hand contact. Apply the specification and protected controls above.

**Resume point** · 07c retained. Reassess affected C03 silhouettes, then C04 and C05.

**Final comparison** · Pending reopened Cycles CPU views, 1920 × 1080, denoised 16 samples, AgX Medium High Contrast, exposure −0.82. Independent art and technical findings pending.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | vq_ref. Dated analogues and inventions in sheet 1 notes above. |
| 02 | Concept development | Pass | vq_art. Sheet 1 part groups, assembled and separated targets at fixed Seat and wider angles. |
| 03 | Technical planning | Pass | vq_tech. Sheet 1 limits for contact, support, displacement, cameras and evaluated costs. |
| 04 | Blockout | Pass | 04L. Approach and 61° detour clear, rear chair margin 80.99 mm. |
| 05 | Primary form refinement | Pass | 05c. Approach shifted, .95 m empty and 83.68 mm minimum occupied rear clearance. |
| 06 | Secondary forms | Pass | 06d. Rear boot ≥2.70 mm cover. Free hand clears thigh by 15.31 mm. |
| 07 | Tertiary forms and high-poly detailing | Unverified | Await saved evidence. |
| 08 | Retopology and game mesh | Unverified | Await saved evidence. |
| 09 | UV unwrapping | N/A | Object-space surfaces, no mapped textures planned. |
| 10 | Texture baking | N/A | Direct source shaders with no baked transfer. |
| 11 | Texturing and material development | Unverified | Await saved evidence. |
| 12 | Rigging, skinning and deformation | N/A | Separate static poses without a deforming rig. |
| 13 | Optimization | Unverified | Await saved evidence. |
| 14 | Rendering, comparison and refinement | Unverified | Await saved evidence. |
| 15 | Unity integration and validation | N/A | Blender source only. No import assigned. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Lead reconciled all three reports on c152325e. See sheet 1 and clay rejection test. |
| C02 | Blockout | Pass | vq_review and vq_tech on 8982cd87. See 04L visual and clearance findings above. |
| C03 | Primary forms | Rework | 07c sleeve roots. |
| C04 | Secondary forms | Unverified | Recheck revised fit against 06d and 07c on all seven poses. |
| C05 | High detail | Rework | 07c collar fixed. Retest affected forms, gaze and fine detail. |
| C06 | Game mesh | Unverified | Await saved evidence. |
| C07 | UV and bake | N/A | Procedural surfaces with no UVs or bake. |
| C08 | Material | Unverified | Await saved evidence. |
| C09 | Deformation | N/A | Static studies with no rig or transitions. |
| C10 | Final | Unverified | Await saved evidence. |

**Correction and decision** · Unverified. Creator approval pending.

### Model quality

Delivery: source

Additional stages: 07

**Asset and revision** · Service tray on corrected R2. VQ02 candidate pending.

**Visual target** · Supported underside and clear rim through both service paths. Check from Aisle. Apply the specification and protected controls above.

**Resume point** · 07c retained. Reassess affected C03 silhouettes, then C04 and C05.

**Final comparison** · Pending reopened Cycles CPU views, 1920 × 1080, denoised 16 samples, AgX Medium High Contrast, exposure −0.82. Independent art and technical findings pending.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | vq_ref. Dated analogues and inventions in sheet 1 notes above. |
| 02 | Concept development | Pass | vq_art. Sheet 1 part groups, assembled and separated targets at fixed Seat and wider angles. |
| 03 | Technical planning | Pass | vq_tech. Sheet 1 limits for contact, support, displacement, cameras and evaluated costs. |
| 04 | Blockout | Pass | 04L. Centered on palm with .20 mm gaps under tray and cover. |
| 05 | Primary form refinement | Pass | 05c. Plated well, domed cover and .21 mm support. At least 22.7 px clear of D. |
| 06 | Secondary forms | Pass | 06d. No crossing at edges. 0.21 mm at palm and 0.2 mm at dish on both paths. |
| 07 | Tertiary forms and high-poly detailing | Unverified | Await saved evidence. |
| 08 | Retopology and game mesh | Unverified | Await saved evidence. |
| 09 | UV unwrapping | N/A | Object-space surfaces, no mapped textures planned. |
| 10 | Texture baking | N/A | Direct source shaders with no baked transfer. |
| 11 | Texturing and material development | Unverified | Await saved evidence. |
| 12 | Rigging, skinning and deformation | N/A | Separate static poses without a deforming rig. |
| 13 | Optimization | Unverified | Await saved evidence. |
| 14 | Rendering, comparison and refinement | Unverified | Await saved evidence. |
| 15 | Unity integration and validation | N/A | Blender source only. No import assigned. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Lead reconciled all three reports on c152325e. See sheet 1 and clay rejection test. |
| C02 | Blockout | Pass | vq_review and vq_tech on 8982cd87. See 04L visual and clearance findings above. |
| C03 | Primary forms | Pass | vq_review and vq_tech on f20021da. See 05c multi-angle comparison and measured supports. |
| C04 | Secondary forms | Unverified | Recheck revised fit against 06d and 07c on all seven poses. |
| C05 | High detail | Rework | 07c collar fixed. Retest affected forms, gaze and fine detail. |
| C06 | Game mesh | Unverified | Await saved evidence. |
| C07 | UV and bake | N/A | Procedural surfaces with no UVs or bake. |
| C08 | Material | Unverified | Await saved evidence. |
| C09 | Deformation | N/A | Static studies with no rig or transitions. |
| C10 | Final | Unverified | Await saved evidence. |

**Correction and decision** · Unverified. Creator approval pending.

### Model quality

Delivery: source

Additional stages: 07

**Asset and revision** · Wine and wet fabric on corrected R2. VQ02 candidate pending.

**Visual target** · Distinct linen and skirt destinations, empty air on dry branches, continuous plausible spill from bowl. Apply the specification and protected controls above.

**Resume point** · 07c retained. Reassess affected C03 silhouettes, then C04 and C05.

**Final comparison** · Pending reopened Cycles CPU views, 1920 × 1080, denoised 16 samples, AgX Medium High Contrast, exposure −0.82. Independent art and technical findings pending.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | vq_ref. Dated analogues and inventions in sheet 1 notes above. |
| 02 | Concept development | Pass | vq_art. Sheet 1 part groups, assembled and separated targets at fixed Seat and wider angles. |
| 03 | Technical planning | Pass | vq_tech. Sheet 1 limits for contact, support, displacement, cameras and evaluated costs. |
| 04 | Blockout | Pass | 04L. One low rim reaches the fold at Z .790 and linen at .750. Section guide for 05. |
| 05 | Primary form refinement | Pass | 05c. Fitted level pool and sheet. Spill clears linen 6.51 mm. Warn clears skirt 304.5 mm. |
| 06 | Secondary forms | Pass | 06d. Curved sheet meets skirt. Compare 06c Impact on linen and 06d matched skirt. |
| 07 | Tertiary forms and high-poly detailing | Unverified | Await saved evidence. |
| 08 | Retopology and game mesh | Unverified | Await saved evidence. |
| 09 | UV unwrapping | N/A | Object-space surfaces, no mapped textures planned. |
| 10 | Texture baking | N/A | Direct source shaders with no baked transfer. |
| 11 | Texturing and material development | Unverified | Await saved evidence. |
| 12 | Rigging, skinning and deformation | N/A | Separate static poses without a deforming rig. |
| 13 | Optimization | Unverified | Await saved evidence. |
| 14 | Rendering, comparison and refinement | Unverified | Await saved evidence. |
| 15 | Unity integration and validation | N/A | Blender source only. No import assigned. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Lead reconciled all three reports on c152325e. See sheet 1 and clay rejection test. |
| C02 | Blockout | Pass | vq_review and vq_tech on 8982cd87. See 04L visual and clearance findings above. |
| C03 | Primary forms | Pass | vq_review and vq_tech on f20021da. See 05c multi-angle comparison and measured supports. |
| C04 | Secondary forms | Unverified | Recheck revised fit against 06d and 07c on all seven poses. |
| C05 | High detail | Rework | 07c collar fixed. Retest affected forms, gaze and fine detail. |
| C06 | Game mesh | Unverified | Await saved evidence. |
| C07 | UV and bake | N/A | Procedural surfaces with no UVs or bake. |
| C08 | Material | Unverified | Await saved evidence. |
| C09 | Deformation | N/A | Static studies with no rig or transitions. |
| C10 | Final | Unverified | Await saved evidence. |

**Correction and decision** · Unverified. Creator approval pending.
