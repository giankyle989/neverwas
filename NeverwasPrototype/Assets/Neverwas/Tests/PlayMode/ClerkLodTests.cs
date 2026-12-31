#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using Neverwas.Simulation;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class ClerkLodTests
    {
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        const int Near = 0, Mid = 1, Far = 2;
        static readonly string[] Models = { "ClerkRig", "Clerk15", "Clerk10" };
        static readonly int[] Totals = { 34995, 14997, 9997 };
        LetterRoom room;
        Transform actor, eye, skeleton, head;
        SkinnedMeshRenderer[] parts;

        object Call(string method, params object[] args) =>
            typeof(LetterRoom).GetMethod(method, Private).Invoke(room, args);

        [UnitySetUp]
        public IEnumerator EnterRoom()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Scenes/LetterRoom.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            room = Object.FindAnyObjectByType<LetterRoom>();
            eye = (Transform)typeof(LetterRoom).GetField("eye", Private).GetValue(room);
            Assert.AreSame(Camera.main.transform, eye);
            actor = GameObject.Find("Clerk").transform;
            skeleton = actor.GetComponentsInChildren<Transform>().Single(t => t.name == "ClerkSkeleton");
            head = skeleton.GetComponentsInChildren<Transform>().Single(t => t.name == "Head");
            parts = actor.GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.AreEqual(30, parts.Length);
            Check(Mid);
        }

        // Inspect the displayed geometry independently of the controller's reported level.
        void Check(int expected)
        {
            var scene = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
            Assert.AreSame(actor, scene.Single(t => t.name == "Clerk"));
            Assert.AreSame(skeleton, scene.Single(t => t.name == "ClerkSkeleton"));
            Assert.AreSame(head, skeleton.GetComponentsInChildren<Transform>().Single(t => t.name == "Head"));
            var active = Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None)
                .Where(p => p.enabled && !p.forceRenderingOff);
            CollectionAssert.AreEquivalent(parts, active, "Exactly one dressed figure must stay active");

            var model = Resources.Load<GameObject>(Models[expected]);
            Assert.IsNotNull(model, Models[expected]);
            var reference = model.GetComponentsInChildren<SkinnedMeshRenderer>().ToDictionary(p => p.name);
            int count = 0;
            foreach (var part in parts)
            {
                var source = reference[part.name];
                var mesh = part.sharedMesh;
                Assert.AreSame(source.sharedMesh, mesh, part.name);
                var bones = part.bones;
                Assert.AreEqual(34, bones.Length, part.name);
                Assert.IsTrue(bones.All(b => b && b.IsChildOf(skeleton)), part.name);
                CollectionAssert.AreEqual(source.bones.Select(b => b.name), bones.Select(b => b.name), part.name);
                for (int i = 0; i < mesh.subMeshCount; i++)
                {
                    Assert.AreEqual(MeshTopology.Triangles, mesh.GetTopology(i), part.name);
                    count += (int)mesh.GetIndexCount(i) / 3;
                }
            }
            Assert.AreEqual(Totals[expected], count, $"Camera at {eye.position:F4}");
            TestContext.WriteLine($"{eye.position:F4}  {Models[expected]}  {count} triangles");
        }

        void Place(float radius) =>
            eye.position = new Vector3(actor.position.x, eye.position.y, actor.position.z - radius);

        void Step(float radius, int expected)
        {
            Place(radius);
            Call("LateUpdate");
            Check(expected);
        }

        [UnityTest]
        public IEnumerator BothBandsKeepPreviousMeshUntilInclusiveBoundary()
        {
            Step(2.621f, Mid);
            Step(2.62f, Near);
            Step(2.819f, Near);
            Step(2.70f, Near);
            Step(2.82f, Mid);
            Step(2.70f, Mid);
            Step(3.729f, Mid);
            Step(3.73f, Far);
            Step(3.531f, Far);
            Step(3.60f, Far);
            Step(3.53f, Mid);
            Step(3.60f, Mid);
            yield break;
        }

        [UnityTest]
        public IEnumerator AutomaticSwitchHandlesTeleportStillnessAndSidewaysWalk()
        {
            // Let Unity schedule LateUpdate here. No explicit refresh after either jump.
            Place(2.4f);
            yield return null;
            Check(Near);
            Place(3.9f);
            yield return null;
            Check(Far);
            Place(3.63f);
            for (int i = 0; i < 4; i++)
            {
                yield return null;
                Check(Far);
            }
            Place(2.4f);
            yield return null;
            Check(Near);

            Call("Retry");
            Check(Mid);
            // The left rear corner at the spawn depth crosses the far radius without changing Z.
            var spawn = eye.position;
            Call("Move", Vector3.left * 3, Vector2.zero);
            yield return null;
            Assert.AreEqual(spawn.z, eye.position.z, .0001f);
            Assert.AreEqual(-2.15f, eye.position.x, .0001f);
            Check(Far);
            Call("Move", Vector3.right * 2.15f, Vector2.zero);
            yield return null;
            Check(Mid);
        }

        [UnityTest]
        public IEnumerator SwitchingPreservesReactionAndRetryRestoresSpawnImmediately()
        {
            Call("Pause", false);
            Call("Retry");
            var letter = GameObject.Find("Registered letter").transform;
            var initial = (eye.position, eye.rotation, head.rotation, letter.position);
            foreach (var choice in new[] { LetterOutcome.Dispatched, LetterOutcome.Returned })
            {
                Assert.AreEqual(true, Call("Decide", choice));
                Call("Advance", .5f);
                var reaction = (head.rotation, letter.position);
                Assert.AreNotEqual(initial.Item3, head.rotation);
                Assert.AreNotEqual(initial.Item4, letter.position);
                Step(2.4f, Near);
                Assert.AreEqual(reaction, (head.rotation, letter.position));
                Step(3.9f, Far);
                Assert.AreEqual(reaction, (head.rotation, letter.position));
                Call("Advance", .85f);
                if (choice == LetterOutcome.Dispatched)
                    Assert.AreEqual(.932f, letter.position.x, .0001f);
                else
                {
                    Assert.AreEqual(.41f, letter.position.z, .0001f);
                    Step(2.4f, Near);
                }
                Call("Retry");
                Check(Mid);
                Assert.AreEqual(initial, (eye.position, eye.rotation, head.rotation, letter.position));
            }
            yield break;
        }
    }
}
#endif
