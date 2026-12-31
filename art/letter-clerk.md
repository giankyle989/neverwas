# The Last Letter · full-body postal clerk

## Current semi-realistic clerk

The [K source](./blender/letter-realism/Clerk-K.blend) and [office player O](../docs/tasks/letter-realism.md) define the [art standard](../docs/design/art-bible.md#picture-and-space). The full figure uses Julien Kaspar’s `GEO-body_male_realistic` with the refitted hands from the earlier `GEO-body_male_stylized` figure. Both come from Blender Human Base Meshes 1.0.0 under CC0. The bundle hashes below apply to both.

Frame 1 holds the clothed A-pose, frame 31 the counter pose and frame 46 the stress test. Keep the complete body and editable layers in Blender. The [exporter](./blender/letter-realism/export_clerk.py) masks covered skin on a copy, writes the surface coordinates and exports frames 1–31. The dressed reference has 113,844 triangles. Commit `addf264` preserves the full-detail Unity reference.

The prototype uses [ClerkLod](../NeverwasPrototype/Assets/Neverwas/Runtime/World/ClerkLod.cs) to change the meshes on one 34-bone skeleton. The following Blender sources correspond to the three Unity resources in `NeverwasPrototype/Assets/Neverwas/Art/Resources`. Use K for full-body refits. The reduced sources omit covered skin.

| Distance | Blender source | Unity resource | Dressed triangles |
| --- | --- | --- | ---: |
| Close | [35B](./blender/letter-realism/Clerk-35B.blend) | ClerkRig.fbx | 34,995 |
| Medium | [15E](./blender/letter-realism/Clerk-15E.blend) | Clerk15.fbx | 14,997 |
| Far | [10B](./blender/letter-realism/Clerk-10B.blend) | Clerk10.fbx | 9,997 |

Start at medium distance. Walk forward to reach the close model and back toward the rear wall for the far model. See the [transition checks](../docs/tasks/letter-realism.md#near-switch-results) for remaining hair differences.

## Earlier stylized study

The original clerk uses Julien Kaspar’s **Body Male - Stylized**, `GEO-body_male_stylized`, with its own head, eyes, hands and legs. The collection metadata in Blender’s [Human Base Meshes bundle v1.0.0](https://download.blender.org/demo/asset-bundles/human-base-meshes/human-base-meshes-bundle-v1.0.0.zip) identifies the source as [CC0](https://creativecommons.org/publicdomain/zero/1.0/). The clerk is a fictional adult. The postal room and clothing are a visual study.

- Original ZIP SHA-256 `46a912c0524072ac3b78c35d5d2471df7b8df102394a050ca8cd7184e3393648`
- Original Blender file SHA-256 `660e245812ef56768bc71293bd4c8bc1fd19a63710e16aafc8258a7351cbc35e`

## Earlier VF06 reusable character source

Follow the [character creation standard](../docs/engineering/3d-modeling.md#character-creation). Open [Clerk-06c.blend](./blender/letter-clerk/Clerk-06c.blend) to edit the clothed A-pose before binding. The Body object retains the base figure's complete 12,502-vertex anatomy. Its mask hides the skin under clothing and can be disabled for fitting. The proportions are adapted for a fictional adult with eyes at approximately 1.61 m.

| Edit | Meshes in the neutral file |
| --- | --- |
| Skin and facial features | Body, EyeL, EyeR, FaceIris, FacePupil, FaceGlint, FaceBrows, FaceMouth |
| Grooming | FaceHair, FaceFringe, FaceLocks |
| Inner layer | UnderShirt, Shirt, Sleeves, Cuffs, UniformCollar |
| Main garments | Waistcoat, Trousers |
| Footwear | Boots, Soles |
| Trim and accessories | Piping, UniformButtons, UniformBow, UniformKnot |

The uniform is for indoor work. There is no overcoat. Keep the original neutral file intact and save refits under a new revision. Check the fingers, collar, rear hem and sleeves after any edits.

## VF06 desk rig

Open [Clerk-06e.blend](./blender/letter-clerk/Clerk-06e.blend) for the rigged source. It opens at rest. Go to frame 31 to inspect the working pose. The corrected elbow at frame 46 removes the original stress overlap. All 121 sampled poses in the exported range match [06d](./blender/letter-clerk/Clerk-06d.blend) exactly.

The clerk uses one 34-bone skeleton across 24 skinned meshes. The body and sleeves share a graduated elbow bend. The cuffs follow the forearms, the hair and face follow the head, and the bow and buttons follow the torso. Each vertex has one or two normalized influences. The neutral silhouette measures approximately 1.77 m from the boot soles to the hair.

| Blender frame | Purpose |
| --- | --- |
| 1 | Clothed rest pose for refitting or resetting the rig |
| 16 | Intermediate shoulder, elbow, wrist and sleeve check away from the desk |
| 31 | Desk pose used in the room |
| 46 | Source-only stress test beyond the desk gesture |

The earlier VF06e export had 39,684 triangles after masking and contained frames 1–31 at 30 fps. The [Unity resource](../NeverwasPrototype/Assets/Neverwas/Art/Resources/ClerkRig.fbx) now uses K. Keep all mesh and bone names stable when re-exporting. The Unity importer retains the skeleton, vertex normals and an uncompressed legacy animation clip. [LetterArt](../NeverwasPrototype/Assets/Neverwas/Runtime/World/LetterArt.cs) turns the parent 180 degrees to face the player, disables automatic playback and samples the last frame. The hands pass below the mat during the isolated fitting sequence, so do not play that transition at the desk. Outcomes rotate the head over the stored desk orientation. Retry restores the original gaze.

The navy waistcoat separates the ivory sleeves and shirt from the warm counter. Red picks out the bow, with brass accents at the buttons. Material assignments use the mesh names and the room shader. No additional Unity geometry is needed for the face or clothing.

- Neutral 06c SHA-256 `92b063de40c68fa968eb9a858c2dca53cf23640622b6be9c84d33ac50e56bf59`
- Rigged 06e SHA-256 `7b511c2b052fb473be92d9981e8d3ded4b3d61b0b930bdac5176e519681e2484`
- Export source 06d SHA-256 `f6e6cd5ee77bd7aa9f09e11c57857644cbe01d07e138870cac619188c293005f`
- FBX SHA-256 `98101a8b639b6ca45897a10051a961e92be66a11d25170c8a721dcab4d97a3c5`

## Reactions in the post office

[LetterPerformance](../NeverwasPrototype/Assets/Neverwas/Runtime/World/LetterPerformance.cs) adds a small breath and occasional glance to the desk pose. It offsets the clavicles to keep the wrists on the mat. On dispatch the eyes follow the letter toward the tray and the mouth tightens. On return the clerk looks down and his expression softens. Pause freezes the pose. Retry resets the presentation clock and gaze.

[The facial shader](../NeverwasPrototype/Assets/Neverwas/Resources/LetterPerformance.hlsl) moves the eyelids, eyes, brows and mouth in the head’s coordinate system. It uses the proportions of this specific face. Recheck those regions after any sculpt or proportion change. Unity’s CPU mesh tests cover the skeleton and hand contacts. Compare the rendered eyes and mouth separately because those tests cannot see vertex shader changes.

## VF05 comparison

[Clerk-05c.blend](./blender/letter-clerk/Clerk-05c.blend) contains the saved posed body. Revision 05a established the silhouette, 05b corrected the fingers and shoulder seams and 05c fitted the shirt sleeves. All eleven other groups match 05b. The export contains 16,043 vertices and 31,420 triangles.

- Blender source SHA-256 `cc5c5cf0d54f730e60b033d74aef96cc02fccf5ca3747248c2ecdb2f50a72952`
- OBJ SHA-256 `be5e9376df156a2f097f42951b12da975516a36e7538840d1ccc78e38d343702`

### Previous import

The clothed figure was posed using the base mesh in Blender 5.3.1. The eyes and hands retain the anatomy of the body asset. The sleeves, trousers and waistcoat follow the body, with shaped cuffs, shirt insert, piping, boots and soles. The exported VF05 OBJ has named mesh groups sharing the same origin at floor level. It carries vertex normals and uses metres. Blender XYZ becomes OBJ −X, Z, Y, accounting for Unity’s X reflection.

VF05 applied materials, hair and facial accents, collar, bow tie and buttons. The head and eyes turned about the collar as a group. This earlier export had a fixed standing pose without a skeleton. The earlier VF04 standalone head was removed from the runtime.

## Review

Open [LetterRoom](../NeverwasPrototype/Assets/Neverwas/Scenes/LetterRoom.unity) and press Play. The desk obscures the lower body during gameplay. The development player’s `-vfSmoke` camera captures also isolate the full figure at four angles, a three-quarter portrait, the A-pose and three intermediate bends, then restore the gameplay camera. All images use the same Unity meshes and shader.

See [the current comparison](../docs/tasks/letter-realism.md) for measured Unity checks and [the visual foundation record](../docs/tasks/visual-foundation.md) for the earlier pose revisions.
