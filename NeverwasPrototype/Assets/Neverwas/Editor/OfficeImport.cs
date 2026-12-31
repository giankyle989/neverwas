using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Bake the FBX pigments into the two UV channels used for rest coordinates
// on the clerk. Office surfaces use world-space mapping instead.
sealed class OfficeImport : AssetPostprocessor
{
    // LetterRoom.Move limits eye positions to x ±2.15, z [-3.1,-.48]
    // at 1.56 m. Allow extra clearance for reference views. A triangle
    // facing away from the entire box cannot contribute to the camera.
    // A caster also has to face away from the directional light in LetterArt.Build.
    // Leave grazing faces in place for the shadow bias.
    static void StripBacks(GameObject root, MeshFilter filter, bool casts)
    {
        var room = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0,180,0),root.transform.localScale);
        var matrix = room * root.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix;
        var daylight = new Vector3(1,-.55f,.68f).normalized;
        var mesh = filter.sharedMesh;
        var vertices = mesh.vertices.Select(matrix.MultiplyPoint3x4).ToArray();
        var indices = mesh.triangles;
        int count = 0;
        for (int i=0; i<indices.Length; i+=3)
        {
            var a = vertices[indices[i]];
            var b = vertices[indices[i+1]];
            var c = vertices[indices[i+2]];
            var normal = Vector3.Cross(b-a,c-a);
            var corner = new Vector3(normal.x>0 ? 2.4f : -2.4f,
                normal.y>0 ? 1.95f : 1.15f, normal.z>0 ? 0 : -3.4f);
            if (Vector3.Dot(normal,corner-a) < 0 &&
                (!casts || Vector3.Dot(normal,daylight) > .25f * normal.magnitude)) continue;
            Array.Copy(indices,i,indices,count,3);
            count += 3;
        }
        if (count > 0 && count < indices.Length)
            mesh.SetTriangles(indices,0,count,0);
    }

    void OnPostprocessModel(GameObject root)
    {
        if (assetPath != "Assets/Neverwas/Art/Resources/PostOffice.fbx") return;
        var groups = root.GetComponentsInChildren<MeshFilter>()
            .Where(f => f.name.Contains("__"))
            .GroupBy(f => (region: f.name.Split("__")[0], finish: f.name.Split("__")[1].Substring(7)));
        foreach (var group in groups)
        {
            var (region, finish) = group.Key;
            if (region is "Writing mat" or "Counter trim" or "Counter slab" or "Tray floor") continue;
            bool casts = region is not ("Shell" or "Architecture" or "Ceiling" or "Window");
            foreach (var filter in group) StripBacks(root,filter,casts);
            if (group.Count() < 2) continue;
            var target = group.First();
            var parts = group.Select(f =>
            {
                var mesh = f.sharedMesh;
                if (mesh.subMeshCount != 1 || f.transform.childCount != 0)
                    throw new InvalidOperationException("Unexpected office hierarchy at " + f.name);
                if (!ColorUtility.TryParseHtmlString("#" + f.name.Split("__")[1].Substring(0,6), out var tint))
                    throw new InvalidOperationException(f.name);
                var c = tint.linear;
                mesh.uv = Enumerable.Repeat(new Vector2(c.r,c.g),mesh.vertexCount).ToArray();
                mesh.uv2 = Enumerable.Repeat(new Vector2(c.b,0),mesh.vertexCount).ToArray();
                return new CombineInstance { mesh = mesh,
                    transform = target.transform.worldToLocalMatrix * f.transform.localToWorldMatrix };
            }).ToArray();
            var batch = new Mesh { name = region + "_" + finish };
            if (parts.Sum(p => p.mesh.vertexCount) > 65535)
                batch.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            batch.CombineMeshes(parts);
            // Keep the imported subasset identity so the FBX serializer retains the batch.
            var destination = target.sharedMesh;
            batch.name = destination.name;
            EditorUtility.CopySerialized(batch,destination);
            UnityEngine.Object.DestroyImmediate(batch);
            target.name = region + "__Vertex_" + finish;
            foreach (var f in group.Skip(1)) UnityEngine.Object.DestroyImmediate(f.gameObject);
        }
    }
}
