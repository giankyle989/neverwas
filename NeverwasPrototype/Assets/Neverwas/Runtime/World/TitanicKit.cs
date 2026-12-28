using System;
using System.Collections.Generic;
using UnityEngine;

namespace Neverwas
{
    // Shared primitives for the temporary staging. All dimensions in local metres.
    internal sealed class TitanicKit : IDisposable
    {
        readonly Dictionary<(int, bool), Material> palette = new Dictionary<(int, bool), Material>();
        readonly Dictionary<PrimitiveType, Mesh> meshes = new Dictionary<PrimitiveType, Mesh>();
        readonly Material source = Resources.Load<Material>("DistrictLit");
        readonly Shader luminous = Resources.Load<Shader>("TitanicGlow");

        internal Transform Group(Transform parent, string name, Vector3 pos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            return t;
        }

        Transform Shape(Transform parent, PrimitiveType type, int hex, Vector3 pos, Vector3 size,
                        bool solid = false, bool glow = false)
        {
            if (!meshes.TryGetValue(type, out var mesh))
            {
                var sample = GameObject.CreatePrimitive(type);
                mesh = sample.GetComponent<MeshFilter>().sharedMesh;
                sample.SetActive(false);
                UnityEngine.Object.Destroy(sample);
                meshes.Add(type, mesh);
            }
            if (!palette.TryGetValue((hex, glow), out var paint))
            {
                paint = glow ? new Material(luminous) : new Material(source);
                paint.SetColor("_BaseColor", new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255));
                if (!glow) paint.SetFloat("_Smoothness", .15f);
                palette.Add((hex, glow), paint);
            }

            var part = Group(parent, glow ? "Light" : type.ToString(), pos);
            part.localScale = size;
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = paint;
            if (solid) part.gameObject.AddComponent<BoxCollider>();
            return part;
        }

        internal Transform Box(Transform parent, int hex, Vector3 pos, Vector3 size, bool solid = false) =>
            Shape(parent, PrimitiveType.Cube, hex, pos, size, solid);
        internal Transform Glow(Transform parent, int hex, Vector3 pos, Vector3 size) =>
            Shape(parent, PrimitiveType.Cube, hex, pos, size, false, true);
        internal Transform Ball(Transform parent, int hex, Vector3 pos, Vector3 size) =>
            Shape(parent, PrimitiveType.Sphere, hex, pos, size);
        internal Transform Beam(Transform parent, int hex, Vector3 a, Vector3 b, float width)
        {
            var d = b - a;
            var bar = Box(parent, hex, (a + b) / 2, new Vector3(width, d.magnitude, width));
            if (d.sqrMagnitude > 0) bar.localRotation = Quaternion.FromToRotation(Vector3.up, d);
            return bar;
        }

        public void Dispose()
        {
            foreach (var material in palette.Values) UnityEngine.Object.Destroy(material);
        }
    }
}
