using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Neverwas
{
    // Keep the animated hierarchy and LetterArt materials on the original renderers.
    internal sealed class ClerkLod
    {
        const int Near = 0, Mid = 1, Far = 2;
        readonly Transform actor;
        readonly SkinnedMeshRenderer[] parts;
        readonly Mesh[][] levels = new Mesh[3][];
        internal int Level { get; private set; }

        internal ClerkLod(Transform actor)
        {
            this.actor = actor;
            parts = actor.GetComponentsInChildren<SkinnedMeshRenderer>();
            if (parts.Length != 30)
                throw new InvalidOperationException("Expected 30 active clerk parts");

            // Validate the entire set before changing the first renderer.
            levels[Near] = Collect(actor.gameObject, 34995);
            levels[Mid] = Collect(Resources.Load<GameObject>("Clerk15"), 14997);
            levels[Far] = Collect(Resources.Load<GameObject>("Clerk10"), 9997);
            Apply(Mid);
        }

        Mesh[] Collect(GameObject source, int expectedTriangles)
        {
            if (!source) throw new InvalidOperationException("Missing clerk LOD resource");
            var byName = new Dictionary<string, SkinnedMeshRenderer>();
            foreach (var part in source.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                byName.Add(part.name, part);

            var meshes = new Mesh[parts.Length];
            long triangles = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                var live = parts[i];
                if (!byName.TryGetValue(live.name, out var part) || !part.enabled)
                    throw new InvalidOperationException($"Missing or disabled {source.name}/{live.name}");
                var mesh = part.sharedMesh;
                if (!mesh || mesh.subMeshCount != 1 || mesh.GetTopology(0) != MeshTopology.Triangles ||
                    !mesh.HasVertexAttribute(VertexAttribute.Normal) ||
                    !mesh.HasVertexAttribute(VertexAttribute.TexCoord0) ||
                    !mesh.HasVertexAttribute(VertexAttribute.TexCoord1) ||
                    !mesh.HasVertexAttribute(VertexAttribute.TexCoord2))
                    throw new InvalidOperationException($"Incompatible mesh {source.name}/{live.name}");

                var bones = part.bones;
                var reference = live.bones;
                var poses = mesh.bindposes;
                var rest = live.sharedMesh.bindposes;
                if (bones.Length != 34 || poses.Length != 34)
                    throw new InvalidOperationException($"Incomplete skeleton {source.name}/{live.name}");
                for (int j = 0; j < bones.Length; j++)
                    if (!bones[j] || bones[j].name != reference[j].name || poses[j] != rest[j])
                        throw new InvalidOperationException($"Incompatible bone {j} on {source.name}/{live.name}");

                meshes[i] = mesh;
                triangles += mesh.GetIndexCount(0) / 3;
            }
            if (byName.Count != parts.Length || triangles != expectedTriangles)
                throw new InvalidOperationException($"Unexpected {source.name} import ({byName.Count} parts, {triangles} triangles)");
            return meshes;
        }

        internal void Update(Vector3 eye)
        {
            Vector3 offset = eye - actor.position;
            offset.y = 0;
            float distance = offset.magnitude;
            // Check both entry thresholds first so teleports skip the middle level.
            int next = distance <= 2.62f ? Near :
                       distance >= 3.73f ? Far :
                       Level == Near && distance < 2.82f ? Near :
                       Level == Far && distance > 3.53f ? Far : Mid;
            if (next != Level) Apply(next);
        }

        void Apply(int level)
        {
            var meshes = levels[level];
            for (int i = 0; i < parts.Length; i++)
                parts[i].sharedMesh = meshes[i];
            Level = level;
        }
    }
}
