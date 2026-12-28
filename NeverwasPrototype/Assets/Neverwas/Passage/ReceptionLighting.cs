using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        readonly List<Light> galleryPoints=new();
        readonly List<UniversalAdditionalLightData> gallerySpots=new();
        readonly Dictionary<Material,Material> galleryFinishes=new();
        readonly List<(MeshRenderer renderer, Material source)> gallerySurfaces=new();
        Texture3D galleryRed,galleryGreen,galleryBlue;
        Texture2D planeRed,planeGreen,planeBlue;
        Texture2D floorEven,floorOdd;
        MeshRenderer[] galleryRenderers;
        bool HallVisible { get; set; }=true;
        bool HallReference { get; set; }
        bool referenceHall12;
        bool HallFast12 => Fast12 && !referenceHall12;

        void SetReferenceHall12(bool value)
        {
            if(referenceHall12==value) return;
            referenceHall12=value;
            SetGalleryLighting(Efficient);
        }

        void SetHallReference(bool enabled)
        {
            if(HallReference==enabled) return;
            HallReference=enabled;
            SetGalleryLighting(Efficient);
        }

        // The profile hides even the portlights. Keep the light fixtures
        // active so the crowd receives exactly the same illumination.
        void SetHallVisible(bool visible)
        {
            if(HallVisible==visible) return;
            foreach(var renderer in galleryRenderers)
                if(renderer) renderer.enabled=visible;
            HallVisible=visible;
        }

        void PrepareGalleryLighting()
        {
            foreach(var light in panels.GetComponentsInChildren<Light>())
            {
                if(light.type==LightType.Point) galleryPoints.Add(light);
                if(light.type==LightType.Spot) gallerySpots.Add(light.GetUniversalAdditionalLightData());
            }
            BakeGalleryPoints();
            var shader=Resources.Load<Shader>("Gallery");
            galleryRenderers=panels.GetComponentsInChildren<MeshRenderer>();
            foreach(var renderer in galleryRenderers)
            {
                var source=renderer.sharedMaterial;
                if(source==ocean) continue; // The portlights have their own sea and mist shader.
                if(!galleryFinishes.ContainsKey(source))
                {
                    var finish=new Material(source) { shader=shader };
                    if(source.IsKeywordEnabled("_NORMALMAP")) finish.EnableKeyword("GALLERY_TEXTURED");
                    BindGalleryLighting(finish);
                    if(galleryStudy)
                    {
                        finish.SetTexture("_PlaneRed",planeRed);
                        finish.SetTexture("_PlaneGreen",planeGreen);
                        finish.SetTexture("_PlaneBlue",planeBlue);
                        finish.SetTexture("_FloorEven",floorEven);
                        finish.SetTexture("_FloorOdd",floorOdd);
                    }
                    galleryFinishes.Add(source,finish);
                }
                gallerySurfaces.Add((renderer,source));
            }
            Debug.Log($"Reception gallery volume: {galleryPoints.Count} fixed point lights, {gallerySpots.Count} live spots");
        }

        void BindGalleryLighting(Material material)
        {
            material.SetTexture("_GalleryRed",galleryRed);
            material.SetTexture("_GalleryGreen",galleryGreen);
            material.SetTexture("_GalleryBlue",galleryBlue);
        }

        void SetGalleryLighting(bool efficient)
        {
            if(!efficient || !HallFast12 || HallReference) SetAisleBay(-1);
            foreach(var light in galleryPoints)
                if(light) light.enabled=!efficient;
            foreach(var spot in gallerySpots)
                if(spot) spot.softShadowQuality=efficient ? SoftShadowQuality.Low : SoftShadowQuality.UsePipelineSettings;
            if(enduranceStudy)
            {
                foreach(var finish in galleryFinishes.Values)
                {
                    if(!finish) continue;
                    // Draw the opaque hall after the crowd so hidden walls
                    // and floor patches can fail the depth test before lighting.
                    bool tuned=efficient && Tuned;
                    finish.renderQueue=tuned ? (int)UnityEngine.Rendering.RenderQueue.Geometry+1 : -1;
                    bool fast=tuned && GalleryFast && !HallReference;
                    if(tuned && !fast) finish.EnableKeyword("PASSAGE_TUNED");
                    else finish.DisableKeyword("PASSAGE_TUNED");
                    bool aisle=fast && HallFast12;
                    if(aisle) finish.EnableKeyword("PASSAGE_FINISH");
                    else finish.DisableKeyword("PASSAGE_FINISH");
                    if(fast && !aisle) finish.EnableKeyword("PASSAGE_GALLERY");
                    else finish.DisableKeyword("PASSAGE_GALLERY");
                }
            }
            foreach(var part in gallerySurfaces)
                if(part.renderer) part.renderer.sharedMaterial=efficient ? galleryFinishes[part.source] : part.source;
        }

        void ReleaseGalleryLighting()
        {
            foreach(var finish in galleryFinishes.Values) Destroy(finish);
            if(galleryRed) Destroy(galleryRed);
            if(galleryGreen) Destroy(galleryGreen);
            if(galleryBlue) Destroy(galleryBlue);
            if(planeRed) Destroy(planeRed);
            if(planeGreen) Destroy(planeGreen);
            if(planeBlue) Destroy(planeBlue);
            if(floorEven) Destroy(floorEven);
            if(floorOdd) Destroy(floorOdd);
        }

        // Build once from the actual fixtures. The 12 x 4 x 30 m box has
        // five intervals per metre plus edge samples (see GalleryLighting).
        // Each colour channel gets an independent light vector, so a warm
        // lamp and a cool portlight can illuminate opposite sides of a face.
        void BakeGalleryPoints()
        {
            const int width=61,height=21,depth=151;
            var red=new Color[width*height*depth];
            var green=new Color[red.Length];
            var blue=new Color[red.Length];
            foreach(var light in galleryPoints)
            {
                var at=light.transform.position+V(6,0,6);
                var rgb=light.color.linear*light.intensity;
                float radius=light.range, range2=radius*radius;
                int first=Max(0,CeilToInt((at.z-radius)*5)), last=Min(depth-1,FloorToInt((at.z+radius)*5));
                for(int z=first;z<=last;z++)
                for(int y=0;y<height;y++)
                for(int x=0;x<width;x++)
                {
                    var delta=at-V(x,y,z)*.2f;
                    float d2=delta.sqrMagnitude;
                    if(d2>=range2) continue;
                    // URP's smooth inverse-square attenuation with a finite
                    // core to avoid spreading a singularity through the grid.
                    float ratio=d2/range2, falloff=1-ratio*ratio;
                    float energy=falloff*falloff/Max(.04f,d2);
                    var dir=delta/Max(.001f,Sqrt(d2));
                    var sample=new Color(dir.x,dir.y,dir.z,1)*energy;
                    int i=(z*height+y)*width+x;
                    red[i]+=sample*rgb.r;
                    green[i]+=sample*rgb.g;
                    blue[i]+=sample*rgb.b;
                }
            }

            Texture3D Volume(Color[] samples)
            {
                for(int i=0;i<samples.Length;i++)
                {
                    var v=samples[i];
                    // Preserve the residual energy of opposing directions.
                    // A clamped cosine averages 1/4 over a sphere.
                    samples[i].a=.25f*Max(0,v.a-Sqrt(v.r*v.r+v.g*v.g+v.b*v.b));
                }
                var volume=new Texture3D(width,height,depth,TextureFormat.RGBAHalf,false)
                    { wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
                volume.SetPixels(samples);
                volume.Apply(false,true);
                return volume;
            }
            galleryRed=Volume(red);
            galleryGreen=Volume(green);
            galleryBlue=Volume(blue);
            if(!galleryStudy) return;

            // A 2D bilinear lookup exactly spans the two long horizontal
            // surfaces. Use the same directional samples (including residual
            // energy) so normal maps still modulate the light at every pixel.
            Texture2D Planes(Color[] samples)
            {
                var slices=new Color[width*depth*2];
                for(int z=0;z<depth;z++)
                for(int x=0;x<width;x++)
                {
                    int source=z*height*width+x, dest=z*width+x;
                    slices[dest]=samples[source]; // y <= 0 clamps to the first layer
                    slices[dest+depth*width]=Color.Lerp(samples[source+18*width],
                        samples[source+19*width],.75f); // 3.75 m ceiling at 5 samples/m
                }
                var planes=new Texture2D(width,depth*2,TextureFormat.RGBAHalf,false,true)
                    { wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
                planes.SetPixels(slices);
                planes.Apply(false,true);
                return planes;
            }
            planeRed=Planes(red);
            planeGreen=Planes(green);
            planeBlue=Planes(blue);
            floorEven=FloorSpots(0);
            floorOdd=FloorSpots(1);
        }

        // Each half of the six downlights repeats every ten metres. Bake the
        // direction times URP attenuation on the deck. The two tails just
        // overlap. Fade their shadow at the changeover to avoid a moving seam.
        Texture2D FloorSpots(int parity)
        {
            const int width=121,depth=301;
            var pixels=new Color[width*depth];
            foreach(var spot in gallerySpots)
            {
                var light=spot.GetComponent<Light>();
                var at=light.transform.position;
                if((RoundToInt((at.z+3.5f)/5)&1)!=parity) continue;
                float outer=Cos(Deg2Rad*light.spotAngle*.5f);
                float inverse=1/(Cos(Deg2Rad*light.innerSpotAngle*.5f)-outer);
                float range2=light.range*light.range;
                for(int z=0;z<depth;z++)
                for(int x=0;x<width;x++)
                {
                    var delta=at-V(x*.1f-6,0,z*.1f-6);
                    float d2=delta.sqrMagnitude;
                    if(d2>=range2) continue;
                    var dir=delta/Sqrt(d2);
                    float ratio=d2/range2;
                    float cone=Clamp01((dir.y-outer)*inverse);
                    float f=cone*(1-ratio*ratio);
                    float strength=Clamp01((5-Abs(delta.z))*2);
                    int i=z*width+x;
                    pixels[i]+=new Color(dir.x,dir.y,dir.z,0)*(f*f/d2);
                    pixels[i].a=Max(pixels[i].a,strength);
                }
            }
            var texture=new Texture2D(width,depth,TextureFormat.RGBAHalf,false,true)
                { wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear };
            texture.SetPixels(pixels);
            texture.Apply(false,true);
            return texture;
        }
    }
}
