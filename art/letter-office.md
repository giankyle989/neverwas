# The Last Letter · Post office

The office is a fictional interior built for one decision. Follow the line from the tall windows and lamp to the clerk’s hands, the seal and the low outgoing tray. The clock, ledgers, labeled sorting bays and notices describe the work. The counter, brass hardware and frosted glazing are design choices. No specific building, date or postal authority is claimed.

## Authoring and import

Open [PostOffice-07d.blend](./blender/letter-office/PostOffice-07d.blend) in Blender. Earlier revisions preserve the first assembly, joinery pass and first detailed pass. The room uses metres. The origin is at floor level. The gameplay camera starts at (0, 1.56, −2.25) in Unity with 51° vertical field of view. Leave the [clerk](./letter-clerk.md) and moving letter separate from the static interior.

The [FBX](../NeverwasPrototype/Assets/Neverwas/Art/Resources/PostOffice.fbx) groups static meshes by fixture, pigment and finish. Retain the final double underscore, six hex digits, underscore and finish ID in every part name. [LetterArt](../NeverwasPrototype/Assets/Neverwas/Runtime/World/LetterArt.cs) reads that suffix into a shared material and turns the imported parent 180° around Y. Select the room meshes only for export. Use the existing file axes (+Z forward, +Y up) and unit scale. Check material assignment and the three desk bounds in Play Mode after any export.

| Finish | Intended use |
| --- | --- |
| 0 | Matte pigment |
| 1, 9 | Horizontal and vertical walnut grain |
| 2 | Brass and tooling |
| 3, 4, 6 | Luminous glass, frosted panes and green shade |
| 5, 7, 8 | Paper, plaster and leather |

[LetterLight](../NeverwasPrototype/Assets/Neverwas/Resources/LetterLight.shader) evaluates material variation and lighting in room coordinates. The daylight projection, lamp halo and contact shadows are authored for this layout. Reposition those terms with their fixtures. Check the room from both ends of the counter, behind the player and looking up. The room uses a fixed traversal boundary. The door and furniture remain static.

| Contact mesh | Unity bounds in metres |
| --- | --- |
| Counter slab | Y 0.9695–0.9885, rear Z 0.685 |
| Counter trim | Y 0.8575–0.9745, rear Z 0.675 |
| Writing mat | Top 0.9945, X −0.42 to 0.62, Z −0.153 to 0.607 |
| Tray floor | Top 1.055, centered on X 0.932, Z 0.08 |

## Verification

The final room contains 123 mesh renderers, 38 pigment and finish pairs and 130,108 triangles. Lettering is converted geometry from locally installed Georgia Bold. No font files ship with the study. Retain the local [visual foundation task](../docs/tasks/visual-foundation.md) for revision evidence and limitations.

- Source SHA-256 `1de93efefc7646e5938846030a73e86111420a83ab66ba9d27ca1fb5c9db8b3a`
- FBX SHA-256 `6ddc9b222c6f135a0a8101d1375290a6586c1a724640b53b37290291c266bbff`
