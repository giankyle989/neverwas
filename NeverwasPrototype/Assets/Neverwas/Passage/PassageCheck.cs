using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        bool testing,clean;
        void SetupProbe()
        {
#if !UNITY_EDITOR
            var mode=Environment.GetEnvironmentVariable("NW_PASSAGE");
            if (mode!="check" && mode!="movie" && mode!="timing") return;
            testing=true;
            clean=mode=="movie";
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            StartCoroutine(Inspect(mode));
#endif
        }

        IEnumerator Inspect(string mode)
        {
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Artifacts/passage03sound",mode));
            Directory.CreateDirectory(folder);
            var frame=new WaitForEndOfFrame();
            for(int i=0;i<12;i++) yield return frame;
            void Capture(string name)
            {
                var shot=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder,name+".jpg"),shot.EncodeToJPG(96));
                Destroy(shot);
            }
            if (mode=="movie" || mode=="check")
            {
                float[] Samples(AudioSource source)
                {
                    var data=new float[source.clip.samples*2];
                    if(!source.clip.GetData(data,0)) throw new IOException(source.clip.name);
                    return data;
                }
                void Export(string name,float[] data)
                {
                    using var file=new BinaryWriter(File.Create(Path.Combine(folder,name+".pcm")));
                    foreach(float sample in data) file.Write((short)(Mathf.Clamp(sample,-1,1)*32000));
                }
                var bed=Samples(room);
                var approach=Samples(reel);
                if(mode=="check")
                {
                    Export("bed",bed);
                    Export("reel",approach);
                    Export("response",Samples(response));
                }
                for(int i=0;i<bed.Length;i++) bed[i]+=approach[i];
                Export("sound",bed);
            }
            float started=Time.realtimeSinceStartup;
            int count=0;
            while(time<End)
            {
                yield return frame;
                if (clean || mode=="check" && count%3==0) Capture(count.ToString("D4"));
                count++;
                if(clean && count>=720) { Handoff(); break; }
                Tick(mode=="check"?1/6f:mode=="movie"?1/24f:Mathf.Min(.08f,Time.unscaledDeltaTime),false,false,default,default);
            }
            Debug.Log($"STUDY {mode} {count} frames, {Time.realtimeSinceStartup-started:F2}s");
            if (mode=="check")
            {
                yield return frame;
                Capture("watch");
                Debug.Log("Sight " + (skull.Find("headfront").position-skull.position).normalized);
                var anchor=eye.transform.rotation;
                var pose=skull.rotation;
                void Require(bool ok,string id)
                {
                    if (!ok) throw new InvalidOperationException("FAILED "+id);
                }
                foreach (float pos in new[]{0,7.14f,14,20.42f,22.58f,24.4f,29.98f})
                {
                    Begin();
                    time=pos;
                    Frame(time);
                    if (pos==22.58f)
                    {
                        yield return frame;
                        Capture("blink");
                    }
                    paused=true;
                    Tick(.02f,true,true,Vector2.up,default);
                    Require(time==pos,"freeze");
                    paused=false;
                    Tick(.02f,true,true,Vector2.up,default);
                    Require(time==End && eye.transform.position==home && Quaternion.Angle(anchor,eye.transform.rotation)<.1f &&
                        Quaternion.Angle(pose,skull.rotation)<.1f && answered<0 && !reel.isPlaying && CanAnswer,"return "+pos);
                    yield return frame;
                    Capture("skip"+Mathf.RoundToInt(pos));
                    Tick(.02f,false,true,default,default);
                    Require(answered>0 && !CanAnswer,"repeat");
                    for(int i=0;i<120;i++) Tick(.02f,false,false,Vector2.up,default);
                    Require(eye.transform.position.z>1,"walk");
                }
                yield return frame;
                Capture("walk");
                Begin();
                Require(answered<0 && !response.isPlaying && time==0,"replay mid-reply");
                Debug.Log("STUDY transitions PASS");
            }
            Application.Quit();
        }
    }
}
