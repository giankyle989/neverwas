using System.Collections.Generic;
using UnityEngine;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        Mesh distantGuest, lightNearGuest, lightDistantGuest;
        Mesh compactNearGuest, compactDistantGuest, lowNearGuest, lowDistantGuest;
        Mesh horizonGuest;
        Material middleCloth, horizonCloth;
        Mesh closeGuest, middleGuest, farGuest, remoteGuest;
        Material closeCloth, suitCloth, crowdCloth;
        Material tunedClose, tunedSuit, tunedCrowd;
        Material galleryClose, gallerySuit, galleryCrowd;
        Material finishClose, finishSuit, finishCrowd, finishCaster, finishNoCaster;
        Material shadowOnly, unusedShadow;
        readonly List<Material> guestMaterials=new(2);
        bool referenceCrowd;
        bool referenceCrowd12;
        bool CrowdFast12 => Fast12 && !referenceCrowd12 && !referenceCrowd;
        Texture2D clothGrain;
        MaterialPropertyBlock wardrobe;

        // Linear RGB. The fourth value selects plain, chalk stripe or windowpane
        // for the coat and foulard, diagonal stripe or plain silk for the tie.
        static readonly Vector4[] Coats =
        {
            new Vector4(.61f,1.12f,2.06f,2),
            new Vector4(3.38f,1.89f,1.18f,3),
            new Vector4(.71f,.74f,.84f,1),
            new Vector4(3.95f,4.14f,4.35f,1),
            new Vector4(.96f,1.82f,1.49f,3),
            new Vector4(2.14f,2.25f,2.38f,2),
            new Vector4(1.55f,.86f,.73f,1),
            new Vector4(1.24f,1.69f,2.27f,3),
            new Vector4(3.88f,3.02f,2.04f,2),
            new Vector4(.78f,.86f,1.1f,2),
            new Vector4(1.76f,1.87f,1.33f,1)
        };
        static readonly Vector4[] Silks =
        {
            new Vector4(.23f,.018f,.029f,1),
            new Vector4(.018f,.042f,.106f,2),
            new Vector4(.042f,.103f,.078f,1),
            new Vector4(.104f,.038f,.091f,3),
            new Vector4(.24f,.124f,.036f,2),
            new Vector4(.015f,.014f,.019f,3),
            new Vector4(.051f,.094f,.134f,1)
        };

        // Keep greying, beard cut and the depth of the creases together.
        // Beard cuts are full, moustache, pointed and high on the cheeks.
        static readonly Vector4[] Hair =
        {
            new Vector4(.258f,.246f,.223f,1),
            new Vector4(.025f,.014f,.009f,2),
            new Vector4(.101f,.036f,.015f,3),
            new Vector4(.012f,.009f,.008f,4),
            new Vector4(.141f,.129f,.115f,2),
            new Vector4(.046f,.022f,.011f,1),
            new Vector4(.017f,.013f,.012f,3),
            new Vector4(.15f,.093f,.044f,2),
            new Vector4(.07f,.061f,.054f,4)
        };
        static readonly float[] Age = {1.46f,.46f,.72f,.61f,1.31f,.91f,1.07f,.55f,1.21f};
        static readonly Vector3[] Complexions =
        {
            new Vector3(1.04f,1.08f,1.12f),
            new Vector3(.73f,.65f,.52f),
            new Vector3(.37f,.32f,.29f),
            new Vector3(.91f,.81f,.79f),
            new Vector3(.58f,.52f,.39f)
        };

        void PrepareDress()
        {
            wardrobe = new MaterialPropertyBlock();
            if (performanceStudy)
            {
                // All four 09 presets share the 08 B surfaces, including the
                // six-walker reference. Skip building the unused 07 tiers.
                if (!flowStudy)
                {
                    if (!efficiencyStudy)
                        lowNearGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.LowNear);
                    lowDistantGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.LowFar);
                    compactNearGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.CompactNear);
                    horizonGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.Horizon);
                }
                middleCloth = new Material(finishes[0]);
                middleCloth.EnableKeyword("PASSAGE_MIDDLE");
                horizonCloth = new Material(finishes[0]);
                horizonCloth.EnableKeyword("PASSAGE_HORIZON");
                if (efficiencyStudy) PrepareCrowd();
                foreach (var mesh in new[] { lowNearGuest, compactNearGuest, lowDistantGuest, horizonGuest,
                    closeGuest, middleGuest, farGuest, remoteGuest })
                    if (mesh) Debug.Log($"{mesh.name}: {mesh.vertexCount} vertices, " +
                        $"{mesh.GetIndexCount(0)/3} triangles, {mesh.blendShapeCount} shapes");
                return;
            }
            distantGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.OriginalFar);
            Debug.Log($"Reception guests: {performanceMesh.vertexCount} near vertices, " +
                $"{distantGuest.vertexCount} far vertices, {distantGuest.GetIndexCount(0)/3} far triangles");
            if (!scaleStudy) return;
            lightNearGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.LightNear);
            lightDistantGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.LightFar);
            Debug.Log($"Light guests: {lightNearGuest.vertexCount} near vertices, " +
                $"{lightNearGuest.GetIndexCount(0)/3} near triangles, {lightNearGuest.blendShapeCount} shapes, " +
                $"{lightDistantGuest.vertexCount} far vertices, {lightDistantGuest.GetIndexCount(0)/3} far triangles");
            if (!menuStudy) return;
            compactNearGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.CompactNear);
            compactDistantGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.CompactFar);
            lowNearGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.LowNear);
            lowDistantGuest = ReduceGuest(performanceMesh, faceStart, relaxed, GuestMesh.LowFar);
            for (int i=2;i<=3;i++)
            {
                var near = DetailMesh(i,true);
                var far = DetailMesh(i,false);
                Debug.Log($"{near.name}: {near.vertexCount} near vertices, " +
                    $"{near.GetIndexCount(0)/3} near triangles, {near.blendShapeCount} shapes, " +
                    $"{far.vertexCount} far vertices, {far.GetIndexCount(0)/3} far triangles");
            }
        }

        void PrepareCrowd()
        {
            closeGuest = ReduceGuest(performanceMesh,faceStart,relaxed,GuestMesh.Close,galleryStudy);
            middleGuest = ReduceGuest(performanceMesh,faceStart,relaxed,GuestMesh.Middle,galleryStudy);
            farGuest = ReduceGuest(performanceMesh,faceStart,relaxed,GuestMesh.Far);
            remoteGuest = ReduceGuest(performanceMesh,faceStart,relaxed,GuestMesh.Remote);

            // One small, linear noise tile replaces four hashes at every
            // sample of the moving hair, iris, skin and cloth grain.
            clothGrain = new Texture2D(256,256,TextureFormat.R8,false,true)
            {
                name="Worsted grain", wrapMode=TextureWrapMode.Repeat, filterMode=FilterMode.Bilinear
            };
            var noise = new byte[clothGrain.width*clothGrain.height];
            new System.Random(1912).NextBytes(noise);
            clothGrain.LoadRawTextureData(noise);
            clothGrain.Apply(false,true);
            closeCloth = new Material(finishes[0]);
            closeCloth.EnableKeyword("PASSAGE_CLOSE");
            closeCloth.SetTexture("_Grain",clothGrain);
            BindGalleryLighting(closeCloth);
            suitCloth = new Material(finishes[0]);
            suitCloth.EnableKeyword("PASSAGE_SUIT");
            BindGalleryLighting(suitCloth);
            crowdCloth = new Material(finishes[0]);
            crowdCloth.EnableKeyword("PASSAGE_CROWD");
            BindGalleryLighting(crowdCloth);
            if (!enduranceStudy) return;
            Material TunedCloth(string keyword)
            {
                var variant=new Material(finishes[0]);
                variant.EnableKeyword(keyword);
                BindGalleryLighting(variant);
                return variant;
            }
            tunedClose=TunedCloth("PASSAGE_TUNED_CLOSE");
            tunedClose.SetTexture("_Grain",clothGrain);
            tunedSuit=TunedCloth("PASSAGE_TUNED_SUIT");
            tunedCrowd=TunedCloth("PASSAGE_TUNED_CROWD");
            if (!galleryStudy) return;
            galleryClose=TunedCloth("PASSAGE_GALLERY_CLOSE");
            galleryClose.SetTexture("_Grain",clothGrain);
            gallerySuit=TunedCloth("PASSAGE_GALLERY_SUIT");
            galleryCrowd=TunedCloth("PASSAGE_GALLERY_CROWD");
            // Let nearby coats reject hidden fragments of the same crowd
            // before the tiny faces and folds at the far doors are shaded.
            galleryClose.renderQueue=(int)UnityEngine.Rendering.RenderQueue.Geometry-2;
            gallerySuit.renderQueue=(int)UnityEngine.Rendering.RenderQueue.Geometry-1;

            // Each light needs only one caster. F2 uses the camera triangles,
            // F3–F5 the second index range on the same skinned vertex buffer.
            galleryClose.SetShaderPassEnabled("ShadowCaster",false);
            gallerySuit.SetShaderPassEnabled("ShadowCaster",false);
            Material ShadowPass(bool enabled)
            {
                var material=new Material(finishes[0]);
                material.SetShaderPassEnabled("UniversalForwardOnly",false);
                material.SetShaderPassEnabled("DepthOnly",false);
                material.SetShaderPassEnabled("DepthNormals",false);
                material.SetShaderPassEnabled("ShadowCaster",enabled);
                return material;
            }
            shadowOnly=ShadowPass(true);
            unusedShadow=ShadowPass(false);
            if (!finishStudy) return;

            Material FinishCloth(Material source, string tier)
            {
                var cloth=new Material(source);
                cloth.DisableKeyword("PASSAGE_GALLERY_"+tier);
                cloth.EnableKeyword("PASSAGE_FINISH_"+tier);
                return cloth;
            }
            finishClose=FinishCloth(galleryClose,"CLOSE");
            finishSuit=FinishCloth(gallerySuit,"SUIT");
            finishCrowd=FinishCloth(galleryCrowd,"CROWD");
            finishCaster=TunedCloth("PASSAGE_FINISH_CASTER");
            finishNoCaster=new Material(finishCaster);
            finishNoCaster.SetShaderPassEnabled("ShadowCaster",false);
            PrepareCasterVisibility();
        }

        Mesh DetailMesh(int index, bool near, bool far=false, bool remote=false)
        {
            if (performanceStudy)
            {
                if (flowStudy || (efficiencyStudy && index!=0))
                    return near ? closeGuest : remote ? remoteGuest : far ? farGuest : middleGuest;
                if (!efficiencyStudy && index==0) return near ? lowNearGuest : lowDistantGuest;
                return near ? compactNearGuest : far ? horizonGuest : lowDistantGuest;
            }
            switch (index)
            {
                case 0: return near ? performanceMesh : distantGuest;
                case 1: return near ? lightNearGuest : lightDistantGuest;
                case 2: return near ? compactNearGuest : compactDistantGuest;
                case 3: return near ? lowNearGuest : lowDistantGuest;
                default: throw new System.ArgumentOutOfRangeException(nameof(index));
            }
        }

        Material CrowdMaterial(bool near, bool far, bool volume, bool shadowOff)
        {
            if (volume && CrowdFast12)
                return near ? finishClose : !far ? finishSuit : shadowOff ? finishCrowd : finishCaster;
            if (volume && GalleryFast && !referenceCrowd)
                return near ? galleryClose : !far ? gallerySuit : shadowOff ? galleryCrowd : crowdCloth;
            if (volume && Tuned)
                return near ? tunedClose : !far ? tunedSuit : shadowOff ? tunedCrowd : crowdCloth;
            if (volume) return near ? closeCloth : far ? crowdCloth : suitCloth;
            // On component disable the gallery lights switch back to live
            // points. Only the two farthest meshes need a vertex scan.
            return near ? finishes[0] : far ? horizonCloth : middleCloth;
        }

        void ApplyCrowdMaterial(SkinnedMeshRenderer skin, Material cloth, bool skipCaster=false)
        {
            if (!galleryStudy)
            {
                skin.sharedMaterial=cloth;
                return;
            }
            // Also remove slot 1 when walking into a single-range far mesh.
            guestMaterials.Clear();
            guestMaterials.Add(skipCaster && cloth==finishCaster ? finishNoCaster : cloth);
            if (skin.sharedMesh.subMeshCount>1)
                guestMaterials.Add(!skipCaster && (cloth==galleryClose || cloth==gallerySuit ||
                    cloth==finishClose || cloth==finishSuit) ? shadowOnly : unusedShadow);
            skin.SetSharedMaterials(guestMaterials);
        }

        void SetCrowdLighting(bool volume)
        {
            if (guests==null) return;
            if (finishStudy) UpdateContacts(volume && CrowdFast12);
            for (int i=0;i<guestCount;i++)
            {
                var g=guests[i];
                if (g==null || !g.skin) continue;
                g.skipCaster=false;
                ApplyCrowdMaterial(g.skin,CrowdMaterial(g.near,g.far,volume,g.shadowOff));
            }
        }

        void SetReferenceCrowd12(bool value)
        {
            if (referenceCrowd12==value) return;
            referenceCrowd12=value;
            if (finishStudy) SetCrowdLighting(Efficient);
        }

        MeshRenderer contactBatch;
        Mesh contactMesh;
        Material contactMaterial;
        Matrix4x4[] shoeTransforms;
        int[] shoeIndices;
        int shoeCount;
        static readonly int ShoeMatrices=Shader.PropertyToID("_ShoeMatrices");

        // All shoe marks share the same source mesh, colour and blending.
        // Build the triangle list once, then send just the transforms.
        void PrepareContacts()
        {
            var points=contact.vertices;
            var tint=contact.colors;
            var triangles=contact.triangles;
            var vertices=new Vector3[ScaleCount*points.Length];
            var colors=new Color[vertices.Length];
            var slots=new Vector2[vertices.Length];
            shoeTransforms=new Matrix4x4[ScaleCount];
            shoeIndices=new int[ScaleCount*triangles.Length];
            for(int i=0;i<ScaleCount;i++)
            {
                int start=i*points.Length;
                points.CopyTo(vertices,start);
                tint.CopyTo(colors,start);
                for(int j=0;j<points.Length;j++) slots[start+j]=new Vector2(i,0);
                for(int j=0;j<triangles.Length;j++) shoeIndices[i*triangles.Length+j]=start+triangles[j];
            }
            contactMesh=new Mesh { name="Walking shoe contacts",vertices=vertices,colors=colors,uv=slots };
            // The shader moves vertices in world space throughout both circuits.
            contactMesh.bounds=new Bounds(new Vector3(0,0,9),new Vector3(12,1,30));
            var layer=new GameObject("Walking shoe contacts",typeof(MeshFilter),typeof(MeshRenderer));
            layer.transform.SetParent(transform,false);
            layer.GetComponent<MeshFilter>().sharedMesh=contactMesh;
            contactMaterial=new Material(Resources.Load<Shader>("WalkingContacts"));
            contactBatch=layer.GetComponent<MeshRenderer>();
            contactBatch.sharedMaterial=contactMaterial;
            contactBatch.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            contactBatch.enabled=false;
        }

        void UpdateContacts(bool fast)
        {
            if (!contactBatch)
            {
                if (!fast) return;
                PrepareContacts();
            }
            bool batch=fast && guestCount>0;
            if (contactBatch.enabled!=batch)
            {
                contactBatch.enabled=batch;
                foreach (var guest in guests)
                {
                    if (guest.contactLayer) guest.contactLayer.forceRenderingOff=batch;
                    // Neither FXAA nor the material reads last frame's skin.
                    if (guest.skin) guest.skin.skinnedMotionVectors=!batch && guest.motionVectors;
                }
            }
            if (!batch) return;
            if (shoeCount!=guestCount)
            {
                shoeCount=guestCount;
                contactMesh.SetTriangles(shoeIndices,0,shoeCount*(shoeIndices.Length/ScaleCount),0,false);
            }
            for(int i=0;i<shoeCount;i++) shoeTransforms[i]=guests[i].pivot.localToWorldMatrix;
            contactMaterial.SetMatrixArray(ShoeMatrices,shoeTransforms);
        }

        void DressGuest(SkinnedMeshRenderer renderer, int id, bool near, bool far, bool remote)
        {
            guests[id].skipCaster=false;
            renderer.sharedMesh = DetailMesh(menuStudy ? detailIndex : (lightGuests ? 1 : 0), near, far, remote);
            renderer.quality = near ? SkinQuality.Auto : remote ? SkinQuality.Bone1 : SkinQuality.Bone2;
            ApplyCrowdMaterial(renderer,Efficient ? CrowdMaterial(near,far,true,guests[id].shadowOff) :
                !Optimized || near ? finishes[0] : far ? horizonCloth : middleCloth);
            // The coat belongs to the renderer, independent of mesh range.
            // Only gaze changes after the guest is first dressed.
            if (CrowdFast12 && guests[id].dressed) return;
            guests[id].dressed=true;
            // Different periods break up repetitions within and between groups.
            int head = id % Hair.Length;
            Vector3 tone = Complexions[(id*4 + id/9) % Complexions.Length];
            renderer.GetPropertyBlock(wardrobe);
            wardrobe.SetVector("_ReceptionCoat", Coats[id % Coats.Length]);
            wardrobe.SetVector("_ReceptionSilk", Silks[(id*3) % Silks.Length]);
            wardrobe.SetVector("_ReceptionHair", Hair[head]);
            wardrobe.SetVector("_ReceptionSkin", new Vector4(tone.x,tone.y,tone.z,Age[head]));
            renderer.SetPropertyBlock(wardrobe);
        }

        void ReleaseDress()
        {
            if (finishStudy) UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering-=SelectVisibleCasters;
            if (distantGuest) Destroy(distantGuest);
            if (lightNearGuest) Destroy(lightNearGuest);
            if (lightDistantGuest) Destroy(lightDistantGuest);
            if (compactNearGuest) Destroy(compactNearGuest);
            if (compactDistantGuest) Destroy(compactDistantGuest);
            if (lowNearGuest) Destroy(lowNearGuest);
            if (lowDistantGuest) Destroy(lowDistantGuest);
            if (horizonGuest) Destroy(horizonGuest);
            if (middleCloth) Destroy(middleCloth);
            if (horizonCloth) Destroy(horizonCloth);
            if (closeGuest) Destroy(closeGuest);
            if (middleGuest) Destroy(middleGuest);
            if (farGuest) Destroy(farGuest);
            if (remoteGuest) Destroy(remoteGuest);
            if (closeCloth) Destroy(closeCloth);
            if (suitCloth) Destroy(suitCloth);
            if (crowdCloth) Destroy(crowdCloth);
            if (tunedClose) Destroy(tunedClose);
            if (tunedSuit) Destroy(tunedSuit);
            if (tunedCrowd) Destroy(tunedCrowd);
            if (galleryClose) Destroy(galleryClose);
            if (gallerySuit) Destroy(gallerySuit);
            if (galleryCrowd) Destroy(galleryCrowd);
            if (finishClose) Destroy(finishClose);
            if (finishSuit) Destroy(finishSuit);
            if (finishCrowd) Destroy(finishCrowd);
            if (finishCaster) Destroy(finishCaster);
            if (finishNoCaster) Destroy(finishNoCaster);
            if (contactBatch) Destroy(contactBatch.gameObject);
            if (contactMesh) Destroy(contactMesh);
            if (contactMaterial) Destroy(contactMaterial);
            if (shadowOnly) Destroy(shadowOnly);
            if (unusedShadow) Destroy(unusedShadow);
            if (clothGrain) Destroy(clothGrain);
        }

        enum GuestMesh { OriginalFar, LightNear, LightFar, CompactNear, CompactFar, LowNear, LowFar, Horizon,
            Close, Middle, Far, Remote }

        // Rest-pose voxel pitches in metres. The moving lids and lips, thin
        // ears and knot need closer samples than the crown or broad panels.
        readonly struct GuestPitch
        {
            readonly float face, folds, hair, lapel, hand, hem, body;

            public GuestPitch(float face, float folds, float hair, float lapel, float hand, float hem, float body)
            {
                this.face=face; this.folds=folds; this.hair=hair; this.lapel=lapel;
                this.hand=hand; this.hem=hem; this.body=body;
            }

            public float At(Vector3 p)
            {
                float x = Mathf.Abs(p.x-.009f);
                if (p.y>1.53f)
                {
                    if (p.z>.13f && p.y<1.71f && x<.062f) return face;
                    if (p.y<1.705f && x>=.055f) return folds;
                    return hair;
                }
                if (p.y>1.44f || (p.y>1.14f && p.z>.055f && x<.165f))
                    return p.y>1.34f && p.z>.085f && x<.072f ? folds : lapel;
                if (p.y<1 && Mathf.Abs(p.x)>.235f) return hand;
                // Keep the narrow texture islands above the hem on a finer
                // grid even at distance to avoid dark wedges across the back.
                if (p.y>.78f && p.y<1.18f && p.z<.05f && Mathf.Abs(p.x)<.22f) return hem;
                return body;
            }
        }

        static readonly GuestPitch CompactNear = new GuestPitch(.0035f,.004f,.0075f,.0065f,.01f,.017f,.029f);
        static readonly GuestPitch CompactFar = new GuestPitch(.016f,.019f,.023f,.026f,.022f,.026f,.054f);
        static readonly GuestPitch LowNear = new GuestPitch(.0065f,.0055f,.011f,.01f,.015f,.021f,.043f);
        static readonly GuestPitch LowFar = new GuestPitch(.022f,.028f,.035f,.04f,.033f,.026f,.079f);
        static readonly GuestPitch MiddlePitch = new GuestPitch(.022f,.028f,.035f,.04f,.046f,.026f,.085f);

        static float CellSize(Vector3 p, GuestMesh detail)
        {
            switch (detail)
            {
                case GuestMesh.CompactNear: return CompactNear.At(p);
                case GuestMesh.CompactFar: return CompactFar.At(p);
                case GuestMesh.LowNear: return LowNear.At(p);
                case GuestMesh.LowFar: return LowFar.At(p);
                case GuestMesh.Close:
                    // Keep the upper jacket and head at the reference pitches.
                    // Larger cells fold the collar, hairline and lapel edges.
                    if (p.y>1.10f) return CompactNear.At(p);
                    if (p.y<1 && Mathf.Abs(p.x)>.235f) return .019f;
                    if (p.y>.78f && p.z<.05f && Mathf.Abs(p.x)<.22f) return .025f;
                    return .053f;
                case GuestMesh.Middle: return MiddlePitch.At(p);
                case GuestMesh.Far:
                case GuestMesh.Remote:
                    bool far = detail==GuestMesh.Far;
                    if (p.y>1.53f) return far ? .036f : .052f;
                    if (p.y<.14f) return far ? .065f : .089f;
                    if (p.y<1 && Mathf.Abs(p.x)>.235f) return far ? .059f : .079f;
                    if (p.y>1.34f && p.z>.04f) return far ? .055f : .092f;
                    return far ? .087f : .137f;
                case GuestMesh.Horizon:
                    if (p.y>1.53f) return .025f;
                    if (p.y<.14f) return .043f;
                    if (p.y<1 && Mathf.Abs(p.x)>.235f) return .04f;
                    if (p.y>1.34f && p.z>.04f) return .039f;
                    return .056f;
            }
            bool hand = p.y<1 && Mathf.Abs(p.x)>.235f;
            if (detail==GuestMesh.OriginalFar)
                return p.y>1.44f ? .012f : hand ? .016f : .028f;

            // Preserve the whole head up close. Give the collar and lapel
            // folds their own pitch so the knot stays clear of the shirt.
            bool near = detail==GuestMesh.LightNear;
            if (p.y>1.53f) return near ? 0 : .015f;
            if (p.y>1.44f || (p.y>1.14f && p.z>.055f && Mathf.Abs(p.x)<.165f))
                return near ? .0035f : .019f;
            if (hand) return near ? .006f : .015f;
            // The back panel crosses several narrow texture islands at the waist.
            if (p.y>.78f && p.y<1.14f && p.z<.05f && Mathf.Abs(p.x)<.22f)
                return near ? .014f : .026f;
            return near ? .018f : .039f;
        }

        // Reduce once in the scan's rest pose. One position and skin binding
        // per cell keeps both sides of each texture seam moving together.
        // Only collapse UVs along actual edges, never across a chart boundary.
        static Mesh ReduceGuest(Mesh source, int neutral, int fingers, GuestMesh detail, bool shadowRange=false)
        {
            int count = source.vertexCount;
            var points = new List<Vector3>(count);
            source.GetUVs(2, points);
            var vertices = source.vertices;
            var delta = new Vector3[count];
            bool expressive = detail==GuestMesh.LightNear || detail==GuestMesh.CompactNear ||
                detail==GuestMesh.LowNear || detail==GuestMesh.Close;
            if (!expressive)
            {
                source.GetBlendShapeFrameVertices(neutral,0,delta,null,null);
                for (int i=0;i<count;i++) vertices[i] += delta[i];
                source.GetBlendShapeFrameVertices(fingers,0,delta,null,null);
                for (int i=0;i<count;i++) vertices[i] += .94f*delta[i];
            }

            var weights = source.boneWeights;
            var cell=GuestCells(points,weights,detail,false,out var centre,out var distance);
            // The horizon shader samples the scan at each vertex. No UVs
            // interpolate across triangles, so one vertex per cell suffices
            // even where the scan has many overlapping chart borders.
            bool horizon = detail==GuestMesh.Horizon || detail==GuestMesh.Far || detail==GuestMesh.Remote;
            var parent = horizon ? null : new int[count];
            for (int i=0;!horizon && i<count;i++) parent[i] = i;

            int Root(int i)
            {
                while (parent[i]!=i)
                {
                    parent[i] = parent[parent[i]];
                    i = parent[i];
                }
                return i;
            }
            void Join(int a,int b)
            {
                if (cell[a]!=cell[b]) return;
                a = Root(a);
                b = Root(b);
                if (distance[a]<distance[b]) parent[b] = a;
                else parent[a] = b;
            }
            var triangles = source.triangles;
            for (int t=0;!horizon && t<triangles.Length;t+=3)
            {
                int a = triangles[t], b = triangles[t+1], c = triangles[t+2];
                Join(a,b);
                Join(b,c);
                Join(c,a);
            }

            var uv = source.uv;
            var normals = source.normals;
            var tangents = horizon ? null : source.tangents;
            var positions = new List<Vector3>();
            var restPoints = new List<Vector3>();
            var mapped = new List<Vector2>();
            var directions = new List<Vector3>();
            var axes = new List<Vector4>();
            var skin = new List<BoneWeight>();
            var faces = new List<int>();
            var horizonFaces = horizon ? new HashSet<(int,int,int)>() : null;
            var indices = new Dictionary<int,int>();
            var shapeSources = expressive ? new List<int>() : null;
            int Index(int i)
            {
                int chart = horizon ? centre[cell[i]] : Root(i);
                if (indices.TryGetValue(chart,out int index)) return index;
                index = positions.Count;
                indices.Add(chart,index);
                int v = centre[cell[i]];
                shapeSources?.Add(v);
                positions.Add(vertices[v]);
                restPoints.Add(points[v]);
                skin.Add(weights[v]);
                mapped.Add(uv[chart]);
                directions.Add(normals[chart]);
                if (!horizon) axes.Add(tangents[chart]);
                return index;
            }
            for (int t=0;t<triangles.Length;t+=3)
            {
                int a = triangles[t], b = triangles[t+1], c = triangles[t+2];
                if (cell[a]==cell[b] || cell[b]==cell[c] || cell[c]==cell[a]) continue;
                if (horizon)
                {
                    // Cells share one vertex on this mesh. Rotate each key to
                    // the lowest cell, keeping the winding of two-sided folds.
                    int x = cell[a], y = cell[b], z = cell[c];
                    var key = y<x && y<z ? (y,z,x) : z<x && z<y ? (z,x,y) : (x,y,z);
                    if (!horizonFaces.Add(key)) continue;
                    Vector3 p = vertices[centre[x]];
                    var area = Vector3.Cross(vertices[centre[y]]-p,vertices[centre[z]]-p);
                    if (area.sqrMagnitude==0) continue;
                }
                faces.Add(Index(a));
                faces.Add(Index(b));
                faces.Add(Index(c));
            }
            var mesh = new Mesh { name = detail==GuestMesh.OriginalFar ?
                "Reception distant Walker" : "Reception Walker " + detail };
            if (positions.Count>=65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(positions);
            mesh.SetNormals(directions);
            if (!horizon) mesh.SetTangents(axes);
            mesh.SetUVs(0,mapped);
            mesh.SetUVs(2,restPoints);
            mesh.bindposes = source.bindposes;
            mesh.boneWeights = skin.ToArray();
            mesh.SetTriangles(faces,0);
            if (shadowRange) AddShadowRange(mesh,restPoints,skin,faces,detail);
            if (horizon) mesh.OptimizeIndexBuffers();
            if (expressive)
            {
                // Each channel authored by BindFace and BindBody is a single
                // position frame. Preserve its index and sample the same vertex
                // as the skin weights, including on both sides of a seam.
                var reduced = new Vector3[positions.Count];
                for (int shape=0;shape<source.blendShapeCount;shape++)
                {
                    source.GetBlendShapeFrameVertices(shape,0,delta,null,null);
                    for (int i=0;i<reduced.Length;i++) reduced[i] = delta[shapeSources[i]];
                    mesh.AddBlendShapeFrame(source.GetBlendShapeName(shape),
                        source.GetBlendShapeFrameWeight(shape,0),reduced,null,null);
                }
            }
            return mesh;
        }

        static int[] GuestCells(List<Vector3> rest,IReadOnlyList<BoneWeight> skin,GuestMesh detail,
            bool shadow,out List<int> centres,out float[] distances)
        {
            var grid=new Dictionary<(Vector3Int,float,int),int>();
            var cell=new int[rest.Count];
            centres=new List<int>();
            distances=new float[rest.Count];
            bool close=detail==GuestMesh.Close;
            for(int i=0;i<rest.Count;i++)
            {
                var p=rest[i];
                // The head is closer to the light and needs a finer shadow pitch.
                float step=!shadow ? CellSize(p,detail) :
                    p.y>1.44f ? (close?.020f:.043f) : (close?.047f:.081f);
                if(step==0)
                {
                    cell[i]=centres.Count;
                    centres.Add(i);
                    continue;
                }
                // Never weld a swinging hand to the coat or the legs together.
                int bone=detail==GuestMesh.OriginalFar ? 0 : skin[i].boneIndex0;
                var at=Vector3Int.RoundToInt(p/step);
                var key=(at,step,bone);
                distances[i]=(p-(Vector3)at*step).sqrMagnitude;
                if(!grid.TryGetValue(key,out int slot))
                {
                    slot=centres.Count;
                    grid.Add(key,slot);
                    centres.Add(i);
                }
                else if(distances[i]<distances[centres[slot]]) centres[slot]=i;
                cell[i]=slot;
            }
            return cell;
        }

        // The pendant's wide cone projects many small scan triangles into
        // one shadow texel. Select existing vertices so the silhouette follows
        // every footstep, blend shape and body proportion without another rig.
        static void AddShadowRange(Mesh mesh,List<Vector3> rest,List<BoneWeight> skin,List<int> faces,GuestMesh detail)
        {
            var cell=GuestCells(rest,skin,detail,true,out var centres,out _);
            var indices=new List<int>();
            var unique=new HashSet<(int,int,int)>();
            for(int t=0;t<faces.Count;t+=3)
            {
                int a=centres[cell[faces[t]]],b=centres[cell[faces[t+1]]],c=centres[cell[faces[t+2]]];
                if(a==b || b==c || c==a) continue;
                if(!unique.Add(b<a && b<c ? (b,c,a) : c<a && c<b ? (c,a,b) : (a,b,c))) continue;
                indices.Add(a);
                indices.Add(b);
                indices.Add(c);
            }
            mesh.subMeshCount=2;
            mesh.SetTriangles(indices,1,false);
            Debug.Log($"{mesh.name}: {indices.Count/3} shadow triangles sharing {centres.Count} camera vertices");
        }
    }
}
