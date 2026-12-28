using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        SkinnedMeshRenderer suit;
        Mesh performanceMesh;

        // The FBX has one skinned surface, including the eyes and hands. Measure
        // it once in its imported pose before the first walk sample. No camera,
        // playback time or screen coordinates participate in these correctives.
        void BindActing()
        {
            suit=actor.GetComponentInChildren<SkinnedMeshRenderer>();
            var mesh=performanceMesh=Instantiate(suit.sharedMesh);
            var snapshot=new Mesh();
            suit.BakeMesh(snapshot);
            var points=snapshot.vertices;
            Destroy(snapshot);
            var bones=suit.bones;
            var bind=mesh.bindposes;
            var weights=mesh.boneWeights;
            var skin=new Matrix4x4[bones.Length];
            for (int i=0;i<bones.Length;i++) skin[i]=bones[i].localToWorldMatrix*bind[i];
            var inverse=new Matrix4x4[points.Length];
            for (int i=0;i<points.Length;i++)
            {
                points[i]=suit.transform.TransformPoint(points[i]);
                var w=weights[i];
                var m=Matrix4x4.identity;
                for (int j=0;j<3;j++)
                    m.SetColumn(j,skin[w.boneIndex0].GetColumn(j)*w.weight0+
                        skin[w.boneIndex1].GetColumn(j)*w.weight1+
                        skin[w.boneIndex2].GetColumn(j)*w.weight2+
                        skin[w.boneIndex3].GetColumn(j)*w.weight3);
                inverse[i]=m.inverse;
            }
            Vector3 Local(int i,Vector3 d) => inverse[i].MultiplyVector(d);
            mesh.SetUVs(2,new List<Vector3>(points));
            Dress(mesh,points,Local);
            BindFace(mesh,points,Local);
            BindBody(mesh,points,Local);
            suit.sharedMesh=mesh;
        }

        // Shape the neckband, knot, jacket and swept hair before the walk.
        static void Dress(Mesh mesh,Vector3[] points,Func<int,Vector3,Vector3> local)
        {
            var v=mesh.vertices;
            var normals=mesh.normals;
            for(int i=0;i<v.Length;i++)
            {
                var p=points[i];
                float x=p.x-.007f;
                float front=Ease(.084f,.134f,p.z);
                float knot=front*Ease(1.32f,1.46f,p.y)*(1-Ease(1.50f,1.54f,p.y))*(1-Ease(.023f,.060f,Abs(x)));
                float band=(1-Ease(.064f,.099f,Abs(x)))*Ease(1.435f,1.51f,p.y)*(1-Ease(1.53f,1.56f,p.y));
                float lap=Ease(.97f,1.12f,p.y)*(1-Ease(1.21f,1.38f,p.y))*(1-Ease(.16f,.20f,Abs(x)));
                float wave=Ease(1.707f,1.800f,p.y);
                float crop=Ease(1.652f,1.70f,p.y)*Ease(.062f,.078f,Abs(x));
                float comb=Max(crop,Ease(1.721f,1.742f,p.y));
                if(comb>0)
                {
                    // Blend out the deep grooves in the moulded curls. Keep
                    // some relief under the finer strands drawn by Worsted.
                    var outward=V(x*1.42f,p.y-1.682f,p.z-.11f);
                    var smooth=local(i,outward).normalized;
                    normals[i]=Vector3.Slerp(normals[i],smooth,.68f*comb);
                }
                float waistline=Ease(.98f,1.08f,p.y)*(1-Ease(1.13f,1.30f,p.y))*(1-Ease(.16f,.218f,Abs(x)));
                var delta=V(-x*.19f*knot + .066f*waistline*x - (.042f*wave+.098f*crop)*x,
                    .017f*band-.031f*wave, .012f*lap*front-.031f*wave*front);
                if (delta.sqrMagnitude>0) v[i]+=local(i,delta);
            }
            mesh.vertices=v;
            mesh.normals=normals;
        }

        void OnDestroy()
        {
            if (evacuation) ReleaseEvacuationView();
            if (reception)
            {
                ReleaseHall();
                ReleaseDress();
                if (contact) Destroy(contact);
                if (contactInk) Destroy(contactInk);
            }
            if (plateInk) Destroy(plateInk);
            if (performanceMesh) Destroy(performanceMesh);
        }
    }
}
