#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using Neverwas.Simulation;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class LetterRoomTests
    {
        LetterRoom controller;

        object Call(string name, params object[] args) =>
            typeof(LetterRoom).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(controller, args);

        static (Vector3[] points, int[] triangles, Bounds bounds) Bake(SkinnedMeshRenderer part)
        {
            var mesh = new Mesh();
            try
            {
                // Skin in local space and apply the FBX hierarchy's scale exactly once.
                part.BakeMesh(mesh, false);
                var points = mesh.vertices;
                Assert.IsNotEmpty(points, part.name);
                var world = part.transform.localToWorldMatrix;
                for (int i = 0; i < points.Length; i++)
                    points[i] = world.MultiplyPoint3x4(points[i]);
                var bounds = new Bounds(points[0], Vector3.zero);
                foreach (var p in points) bounds.Encapsulate(p);
                TestContext.WriteLine($"{part.name} bounds {bounds.min:F4} .. {bounds.max:F4}");
                var triangles = mesh.triangles;
                Assert.IsNotEmpty(triangles, part.name);
                return (points, triangles, bounds);
            }
            finally { Object.Destroy(mesh); }
        }

        // The desk spans the whole room. Clip every triangle edge to the slab's
        // vertical range so a large face crossing the thin slab can't escape a vertex test.
        static float RearClearance(Vector3[] points, int[] triangles, Bounds desk)
        {
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < triangles.Length; i++)
            {
                var a = points[triangles[i]];
                var b = points[triangles[i % 3 == 2 ? i - 2 : i + 1]];
                if (a.y > b.y) (a, b) = (b, a);
                if (a.y > desk.max.y || b.y < desk.min.y) continue;
                float low = a.y < desk.min.y ? Mathf.Lerp(a.z, b.z, Mathf.InverseLerp(a.y, b.y, desk.min.y)) : a.z;
                float high = b.y > desk.max.y ? Mathf.Lerp(a.z, b.z, Mathf.InverseLerp(a.y, b.y, desk.max.y)) : b.z;
                nearest = Mathf.Min(nearest, Mathf.Min(low, high));
            }
            return nearest - desk.max.z;
        }

        static void CheckRig(Transform actor, SkinnedMeshRenderer[] parts)
        {
            var source = Resources.Load<GameObject>("Clerk15");
            Assert.IsNotNull(source);
            var skeleton = actor.GetComponentsInChildren<Transform>().Single(t => t.name == "ClerkSkeleton");
            var bones = skeleton.GetComponentsInChildren<Transform>();
            foreach (string name in new[] { "Root", "Hips", "Spine", "Chest", "Neck", "Head",
                "Clavicle_L", "UpperArm_L", "Forearm_L", "Hand_L", "Clavicle_R", "UpperArm_R", "Forearm_R", "Hand_R" })
                Assert.AreEqual(1, bones.Count(t => t.name == name), name);
            var atlas = Resources.Load<Texture2D>("ClerkSurfaces");
            Assert.IsNotNull(atlas);
            Assert.IsFalse(atlas.isDataSRGB, "The shader expects linear texture data");
            Assert.GreaterOrEqual(atlas.mipmapCount, 6);
            var meshes = source.GetComponentsInChildren<SkinnedMeshRenderer>().Select(r => r.sharedMesh).ToArray();
            CollectionAssert.AreEquivalent(meshes, parts.Select(r => r.sharedMesh), "Visible ClerkRig layers");
            foreach (var part in parts)
            {
                Assert.IsTrue(part.enabled, part.name);
                // UV0 and UV1 store undeformed coordinates in metres for the surface texture.
                var mesh = part.sharedMesh;
                if (part.name is "Body" or "Sleeves" or "Waistcoat" or "FaceFringe" or "Nails")
                {
                    Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0), part.name);
                    Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord1), part.name);
                    Assert.AreSame(atlas, part.sharedMaterial.GetTexture("_ClerkSurfaces"), part.name);
                    if (part.name is "Body" or "FaceFringe" or "Nails")
                        Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord2), part.name);
                }
                var bound = part.bones;
                Assert.IsNotEmpty(bound, part.name);
                Assert.IsTrue(bound.All(b => b && b.IsChildOf(skeleton)), part.name + " must share the clerk skeleton");
            }
        }

        static void CheckOfficeSurfaces(SkinnedMeshRenderer[] parts)
        {
            var atlas = Resources.Load<Texture2D>("OfficeSurfaces");
            Assert.IsNotNull(atlas);
            Assert.IsFalse(atlas.isDataSRGB, "The shader expects linear texture data");
            Assert.GreaterOrEqual(atlas.mipmapCount, 6);
            foreach (var part in parts)
            {
                var texture = part.sharedMaterial.GetTexture("_OfficeSurfaces");
                if (part.name is "Boots" or "Soles" or "UniformButtons")
                    Assert.AreSame(atlas, texture, part.name);
                else
                    Assert.AreNotSame(atlas, texture, part.name);
            }
            var office = GameObject.Find("Post office").GetComponentsInChildren<MeshRenderer>();
            Assert.IsNotEmpty(office);
            Assert.Less(office.Length,123,"Static pigment batches were lost");
            Assert.IsTrue(office.Any(r => r.sharedMaterial.GetFloat("_BakedPigment") == 1f));
            foreach (var renderer in office)
            {
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                Assert.IsNotNull(mesh,renderer.name);
                Assert.Greater(mesh.vertexCount,0,renderer.name);
                if (renderer.sharedMaterial.GetFloat("_BakedPigment") == 0f) continue;
                Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0),renderer.name);
                Assert.IsTrue(mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord1),renderer.name);
            }
            foreach (var part in office)
            {
                Assert.AreSame(atlas, part.sharedMaterial.GetTexture("_OfficeSurfaces"), part.name);
                Assert.That(part.sharedMaterial.GetFloat("_Finish"), Is.InRange(0f, 9f), part.name);
            }
            var envelope = GameObject.Find("Registered letter").GetComponentsInChildren<MeshRenderer>();
            foreach (var part in envelope)
                Assert.AreSame(atlas, part.sharedMaterial.GetTexture("_OfficeSurfaces"), part.name);
            // Paper, flap edges, two wax layers, gold imprint in construction order.
            CollectionAssert.AreEqual(new[] { 17f, 0f, 0f, 16f, 16f, 2f },
                envelope.Select(r => r.sharedMaterial.GetFloat("_Finish")));
        }

        [Test]
        public void DressedRigReturnsToNeutralAfterDeskPose()
        {
            var figure = Object.Instantiate(Resources.Load<GameObject>("ClerkRig"));
            try
            {
                var animation = figure.GetComponent<Animation>();
                animation.enabled = false;
                var clip = animation.clip;
                Assert.Greater(clip.length, 0);
                var parts = figure.GetComponentsInChildren<SkinnedMeshRenderer>();
                var body = parts.Single(p => p.name == "Body");
                var cuffs = parts.Single(p => p.name == "Cuffs");
                var sleeves = parts.Single(p => p.name == "Sleeves");
                clip.SampleAnimation(figure, 0);
                var neutral = Bake(body);
                Assert.Greater(neutral.bounds.size.x, 1f, "A-pose hand span");
                float restWidth = Bake(cuffs).bounds.size.x;
                foreach (float t in new[] { .25f, .5f, .75f, 1f })
                {
                    clip.SampleAnimation(figure, t * clip.length);
                    var cloth = Bake(sleeves);
                    var wrists = Bake(cuffs);
                    var skin = Bake(body);
                    // Each cuff must meet both the sleeve and the wrist.
                    foreach (int side in new[] { -1, 1 })
                    {
                        var ring = wrists.points.Where(p => side * p.x > 0).ToArray();
                        var bounds = new Bounds(ring.First(), Vector3.zero);
                        foreach (var v in ring) bounds.Encapsulate(v);
                        Assert.IsTrue(cloth.points.Any(bounds.Contains), $"Sleeve {side} at {t}");
                        Assert.IsTrue(skin.points.Any(bounds.Contains), $"Wrist {side} at {t}");
                    }
                }
                Assert.Less(Bake(cuffs).bounds.size.x, restWidth * .7f, "Cuffs move in toward the letter");
                clip.SampleAnimation(figure, 0);
                var reset = Bake(body);
                float drift = neutral.points.Zip(reset.points, Vector3.Distance).Max();
                Assert.Less(drift, .0001f, "Returning to the neutral pose moved the skin");
            }
            finally { Object.Destroy(figure); }
        }

        [UnityTest]
        public IEnumerator FullBodyFitsCounterAtMetreScale()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Scenes/LetterRoom.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var actor = GameObject.Find("Clerk").transform;
            var reference = GameObject.CreatePrimitive(PrimitiveType.Cube);
            float metre = reference.GetComponent<Renderer>().bounds.size.y;
            Object.Destroy(reference);
            var parts = actor.GetComponentsInChildren<SkinnedMeshRenderer>();
            CheckRig(actor, parts);
            CheckOfficeSurfaces(parts);
            var pose = parts.ToDictionary(r => r.name, Bake);
            foreach (string name in new[] { "Body", "EyeL", "EyeR", "Soles", "Boots", "Trousers",
                "Sleeves", "Cuffs", "UnderShirt", "Shirt", "Waistcoat", "Piping", "FaceHair", "UniformBow",
                "Eyelashes", "Lapels", "ShirtPlacket", "ShirtButtons", "HairWisps", "Nails" })
                Assert.IsTrue(pose.ContainsKey(name), name);
            Assert.That(pose["Body"].bounds.max.y / metre, Is.InRange(1.68f, 1.85f));
            foreach (var eye in new[] { "EyeL", "EyeR" })
                Assert.That(pose[eye].bounds.center.y / metre, Is.InRange(1.56f, 1.66f));
            // Preserve VF06's counter sightline and hand contact during refits.
            var eyes = new[] { pose["EyeL"].bounds.center, pose["EyeR"].bounds.center }.OrderBy(p => p.x).ToArray();
            Assert.LessOrEqual(Vector3.Distance(eyes[0], new Vector3(.28925f,1.61015f,.77490f)), .020f);
            Assert.LessOrEqual(Vector3.Distance(eyes[1], new Vector3(.35395f,1.60675f,.77005f)), .020f);
            Assert.Greater(pose["Trousers"].bounds.size.y, .6f * metre);
            Assert.Greater(pose["Sleeves"].bounds.size.x, .38f * metre);

            var mat = GameObject.Find("Writing mat").GetComponent<Renderer>().bounds;
            Assert.AreEqual(.9945f, mat.max.y, .0001f);
            var skin = pose["Body"].points;
            var hands = skin.Where(p => p.z < actor.position.z - .22f * metre).ToArray();
            Assert.IsNotEmpty(hands);
            Assert.Greater(hands.Max(p => p.x) - hands.Min(p => p.x), .25f * metre);
            Assert.GreaterOrEqual(pose["Nails"].bounds.min.y, mat.max.y, "Nails penetrate the mat");
            Assert.GreaterOrEqual(hands.Min(p => p.y), mat.max.y, "Skin penetrates the mat");
            foreach (int side in new[] { -1, 1 })
            {
                bool OnSide(Vector3 p) => side * (p.x - actor.position.x) > 0;
                var foot = pose["Soles"].points.Where(OnSide).OrderBy(p => p.y).First();
                var fingers = hands.Where(p => OnSide(p) && p.z < actor.position.z - .35f * metre).ToArray();
                Assert.IsNotEmpty(fingers, $"Hand {side} must reach the letter");
                var touch = fingers.OrderBy(p => p.y).First();
                TestContext.WriteLine($"Side {side} sole {foot:F4}, fingertips {touch:F4}, mat {mat.max.y:F4}");
                var control = side < 0 ? new Vector3(.1353f,.9958f,.4004f) : new Vector3(.5248f,.9958f,.4216f);
                // Adjacent fingertips share the contact plane. Vertex reordering can
                // change which of the coplanar vertices sorts first after FBX import.
                var landmark = fingers.Where(p => p.y <= touch.y + .0005f)
                    .OrderBy(p => Vector3.Distance(p, control)).First();
                Assert.LessOrEqual(Vector3.Distance(landmark, control), .005f, $"Hand {side} shifted");
                Assert.AreEqual(0, foot.y, .01f * metre);
                Assert.That(touch.y, Is.InRange(mat.max.y, mat.max.y + .01f * metre));
                Assert.IsTrue(fingers.All(p => p.x >= mat.min.x && p.x <= mat.max.x &&
                    p.z >= mat.min.z && p.z <= mat.max.z), "Fingertips must be over the mat");
            }

            foreach (var (name, rear, bottom, top) in new[] {
                ("Counter slab", .685f, .9695f, .9885f), ("Counter trim", .675f, .8575f, .9745f) })
            {
                var desk = GameObject.Find(name).GetComponent<Renderer>().bounds;
                Assert.AreEqual(rear, desk.max.z, .0001f, name);
                Assert.AreEqual(bottom, desk.min.y, .0001f, name);
                Assert.AreEqual(top, desk.max.y, .0001f, name);
                var nearest = pose.Select(p => (part: p.Key, gap: RearClearance(p.Value.points,
                    p.Value.triangles, desk))).OrderBy(p => p.gap).First();
                TestContext.WriteLine($"{name} rear {desk.max.z:F4}, closest layer {nearest.part}, gap {nearest.gap:F4} m");
                Assert.That(nearest.gap, Is.InRange(0f, float.MaxValue), nearest.part + " against " + name);
            }
        }

        [UnityTest]
        public IEnumerator FocusLossBlocksDispatchAndRetryRestoresTheRoom()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Scenes/LetterRoom.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            controller = Object.FindAnyObjectByType<LetterRoom>();
            var eye = Camera.main.transform;
            var letter = GameObject.Find("Registered letter").transform;
            var actor = GameObject.Find("Clerk");
            var ui = GameObject.Find("Postal HUD").transform;
            bool Visible(string path) => ui.Find(path).gameObject.activeInHierarchy;
            var face = actor.GetComponentsInChildren<Transform>().Single(t => t.name == "Head");
            var initial = (eye.position, eye.rotation, letter.position, face.rotation);
            Call("OnApplicationFocus", false);
            Assert.AreEqual(false, Call("Decide", LetterOutcome.Dispatched));
            Assert.AreEqual(initial.Item3, letter.position);
            Call("Pause", false);
            Assert.AreEqual(true, Call("Decide", LetterOutcome.Returned));
            Assert.AreEqual(initial.Item3, letter.position, "The letter should travel, not teleport");
            Call("Advance", .5f);
            Assert.That(letter.position.z, Is.InRange(.08f,.39f));
            var midway = (letter.position, face.rotation);
            Call("Pause", true);
            Call("Advance", 1f);
            Assert.AreEqual(midway, (letter.position, face.rotation));
            Assert.IsTrue(Visible("Paused"));
            Assert.IsFalse(Visible("In play"));
            Call("Pause", false);
            var parts = actor.GetComponentsInChildren<SkinnedMeshRenderer>();
            var body = parts.Single(r => r.name == "Body");
            var nails = parts.Single(r => r.name == "Nails");
            for (int frame = 0; frame < 28; frame++)
            {
                Call("Advance", 1f/60);
                var fingers = Bake(body).points.Where(p => p.y < 1.03f).ToArray();
                Assert.IsNotEmpty(fingers);
                foreach (var vertex in fingers.Concat(Bake(nails).points))
                {
                    var local = letter.InverseTransformPoint(vertex);
                    if (Mathf.Abs(local.x) <= .1385f && Mathf.Abs(local.y) <= .004f && Mathf.Abs(local.z) <= .084f)
                        Assert.Fail($"Fingertip {vertex:F4} inside moving letter at frame {frame}");
                }
            }
            Call("Advance", .54f);
            Assert.AreEqual(.41f, letter.position.z, .0001f);
            Assert.IsTrue(Visible("In play/Retry option"));
            Assert.IsFalse(Visible("In play/Letter choices"));
            Assert.AreNotEqual(initial.Item4, face.rotation);
            var returned = Bake(body).points.Concat(Bake(nails).points).ToArray();
            var envelope = letter.GetComponentsInChildren<Renderer>();
            Assert.IsNotEmpty(envelope);
            foreach (var part in envelope)
            {
                var bounds = part.bounds;
                foreach (var vertex in returned)
                    if (bounds.Contains(vertex)) Assert.Fail($"Skin vertex {vertex:F4} inside returned {part.name} at {bounds.center:F4}");
            }
            Call("Move", Vector3.right, new Vector2(30, 0));
            Assert.AreNotEqual(initial.Item1, eye.position);
            Call("Retry");
            Assert.AreEqual(initial, (eye.position, eye.rotation, letter.position, face.rotation));
            Assert.AreEqual(true, Call("Decide", LetterOutcome.Dispatched));
            Call("Advance", .64f);
            Assert.Greater(letter.position.y, 1.12f, "Envelope must clear the side rail");
            Call("Advance", 1f);
            var inTray = letter.position;
            var floor = GameObject.Find("Tray floor").GetComponent<Renderer>().bounds;
            Assert.AreEqual(floor.max.y, letter.position.y - .004f, .0001f);
            Assert.AreEqual(.932f, letter.position.x, .0001f);
            Call("Retry");
            Assert.IsTrue(Visible("In play/Letter choices"));
            Assert.IsFalse(Visible("In play/Retry option"));
            Assert.IsTrue((bool)Call("Decide", LetterOutcome.Dispatched));
            Call("Advance", 1.35f);
            Assert.Greater(inTray.x, .7f);
            Assert.AreEqual(false, Call("Decide", LetterOutcome.Returned));
            Assert.AreEqual(inTray, letter.position);
        }

        [UnityTest]
        public IEnumerator VirtualKeyboardAndMouseMoveLookAndChooseOncePerAttempt()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Scenes/LetterRoom.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            controller = Object.FindAnyObjectByType<LetterRoom>();
            var eye = Camera.main.transform;
            var letter = GameObject.Find("Registered letter").transform;
            var start = (eye.position, eye.rotation, letter.position);
            var previousKeyboard = Keyboard.current;
            var previousMouse = Mouse.current;
            var settings = InputSystem.settings;
            var background = settings.backgroundBehavior;
            var editorMode = settings.editorInputBehaviorInPlayMode;
            var updateMode = settings.updateMode;
            Keyboard keys = null;
            Mouse mouse = null;
            try
            {
                settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode =
                    InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
                keys = InputSystem.AddDevice<Keyboard>();
                mouse = InputSystem.AddDevice<Mouse>();
                // Batch editors can lack Game view focus. The separate focus test checks the pause gate.
                string read = Application.isFocused ? "Update" : "ReadControls";
                TestContext.WriteLine("Virtual input through LetterRoom." + read);
                Call("Pause", false);
                void Step(KeyboardState keyboard, float mouseX = 0)
                {
                    InputSystem.QueueStateEvent(keys, keyboard);
                    InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(mouseX, 0) });
                    InputSystem.Update();
                    keys.MakeCurrent();
                    mouse.MakeCurrent();
                    Call(read);
                }

                Step(new KeyboardState(Key.W, Key.A));
                Assert.Greater(eye.position.z, start.Item1.z);
                Assert.Less(eye.position.x, start.Item1.x);
                var moved = eye.position;
                Step(new KeyboardState(Key.S, Key.D));
                Assert.Less(eye.position.z, moved.z);
                Assert.Greater(eye.position.x, moved.x);
                Step(new KeyboardState(Key.W), 60);
                Assert.Greater(eye.forward.x, .01f, "Moving the mouse right should turn right");
                var forward = eye.forward;
                Step(new KeyboardState(Key.UpArrow));
                Assert.Greater(eye.forward.y, forward.y);

                Step(new KeyboardState(Key.Digit1));
                Call("Advance", 1.35f);
                var tray = letter.position;
                Assert.Greater(tray.x, .7f);
                Step(new KeyboardState(Key.Digit2));
                Assert.IsTrue(keys.digit2Key.wasPressedThisFrame);
                Assert.AreEqual(tray, letter.position, "A second choice cannot recall the dispatched letter");
                Step(new KeyboardState(Key.R));
                Assert.AreEqual(start, (eye.position, eye.rotation, letter.position));
                Step(new KeyboardState(Key.Digit2));
                Call("Advance", 1.35f);
                Assert.Greater(letter.position.z, start.Item3.z);
            }
            finally
            {
                if (mouse != null) InputSystem.RemoveDevice(mouse);
                if (keys != null) InputSystem.RemoveDevice(keys);
                settings.updateMode = updateMode;
                settings.editorInputBehaviorInPlayMode = editorMode;
                settings.backgroundBehavior = background;
                if (previousKeyboard?.added == true) previousKeyboard.MakeCurrent();
                if (previousMouse?.added == true) previousMouse.MakeCurrent();
            }
        }
    }
}
#endif
