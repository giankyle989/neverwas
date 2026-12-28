using UnityEngine;
using static UnityEngine.Mathf;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        AudioSource room, reel, response;
        AudioClip hull, receptionRoom;
        const int Rate=32000;
        float answered=-100;
        bool CanAnswer => !reception && !Playing && time-answered>4 && Vector3.Distance(eye.transform.position,V(1.14f,1.48f,0))<2.93f &&
            InView(eye.WorldToViewportPoint(V(1.05f,1.51f,0)));
        static bool InView(Vector3 p) => p.z>0 && p.x>.08f && p.x<.92f && p.y>.1f && p.y<.9f;

        void InitAudio()
        {
            AudioClip Load(string id,int channels,int frames)
            {
                var clip=Resources.Load<AudioClip>(id);
                if(clip && clip.channels==channels && clip.frequency==Rate && clip.samples==frames)
                    return clip;
                Debug.LogError($"{id} requires {frames} frames, {channels} channel(s) at {Rate} Hz. Keeping captions.");
                return AudioClip.Create(id,frames,channels,Rate,false);
            }
            float[] Takes(string id,int frames)
            {
                var data=new float[frames];
                if(!Load(id,1,frames).GetData(data,0)) Debug.LogError($"Cannot read {id}. Keeping captions.");
                return data;
            }
            AudioSource Source(AudioClip clip)
            {
                var src=gameObject.AddComponent<AudioSource>();
                src.playOnAwake=false;
                src.clip=clip;
                return src;
            }
            AudioSource Track(string id,float[] samples)
            {
                var clip=AudioClip.Create(id,samples.Length/2,2,Rate,false);
                clip.SetData(samples,0);
                return Source(clip);
            }

            if (reception)
            {
                hull=Load("C32Hull",2,Rate*(int)End);
                receptionRoom=Load("ReceptionRoom",2,Rate*(int)End);
                room=Source(receptionRoom);
                room.loop=true;
                if(evacuation)
                {
                    response=Source(Load("C32Knocks",1,Rate/2));
                    response.pitch=1.34f;
                    response.panStereo=.24f;
                    response.volume=.58f;
                }
                return;
            }

            const int stride=Rate*2/5, strike=Rate/4;
            var shoes=Takes("C32Shoes",5*stride);
            var wood=Takes("C32Knocks",2*strike);
            var foley=new float[2*Rate*(int)End];
            var reply=new float[2*Rate*4];

            // Both shoes and door share the same two short, damped wall returns.
            void Place(float[] dest,float at,float[] takes,int length,int take,float level,float pan,bool inside)
            {
                int first=RoundToInt(at*Rate);
                float filtered=0, wall=0;
                for(int i=0;i<length;i++)
                {
                    float dry=takes[take*length+i];
                    filtered+=.22f*(dry-filtered);
                    float hit=level*(inside?filtered:dry);
                    wall+=.27f*(hit-wall);
                    int j=2*(first+i);
                    dest[j]+=hit*(1-pan);
                    dest[j+1]+=hit*(1+pan);
                    int left=j+2*Rate*13/1000, right=j+2*Rate*31/1000;
                    dest[left]+=wall*.15f;
                    dest[left+1]+=wall*.10f;
                    dest[right]+=wall*.05f;
                    dest[right+1]+=wall*.076f;
                }
            }

            // Three heel contacts, then two shorter carpet brushes around the first pair.
            int[] steps={0,1,2,0,1,0,2,1,0,1};
            for(int i=0;i<steps.Length;i++)
                Place(foley,.5f+i*.613f,shoes,stride,steps[i],.55f+i*.052f,.02f,false);
            Place(foley,6.63f,shoes,stride,3,.43f,.02f,false);
            Place(foley,7.5f,shoes,stride,4,.32f,.02f,false);

            void Knock(float[] dest,float at,int take,float level,bool inside=true) =>
                Place(dest,at,wood,strike,take,level,inside?.3f:0,inside);
            Knock(foley,6.89f,1,.90f);
            Knock(foley,7.22f,0,.84f);
            Knock(foley,12.2f,0,.96f);
            Knock(foley,12.59f,1,.92f);
            Knock(foley,19.92f,0,.58f);
            Knock(reply,.03f,1,1,inside:false);
            Knock(reply,.32f,0,.90f,inside:false);
            Knock(reply,1.87f,1,.75f);
            Knock(reply,2.38f,0,.70f);
            room=Source(Load("C32Hull",2,Rate*(int)End));
            reel=Track("Approach",foley);
            response=Track("On the other side",reply);
            room.loop=true;
            room.Play();
        }

        void PauseSound()
        {
            foreach(var source in new[]{room,reel,response})
            {
                if (!source) continue;
                source.mute=silent;
                if(Frozen || holdPose) source.Pause();
                else source.UnPause();
            }
        }

        void ResetSound()
        {
            if (reception)
            {
                if(evacuation) response.Stop();
                room.clip=guestCount==0?hull:receptionRoom;
                room.volume=guestCount==12?.55f:guestCount==36?.82f:1;
                room.Play();
                PauseSound();
                return;
            }
            answered=-100;
            response.Stop();
            reel.Stop();
            if (Playing) reel.Play();
        }

        void Answer()
        {
            answered=time;
            response.Play();
        }

        void SoundTick()
        {
            if (Playing && !testing && Abs(reel.time-time)>.09f)
                reel.time=time;
        }

        void OnGUI()
        {
            if (evacuation) { DrawEvacuation(); return; }
            if (autoRunning || autoPath!=null) { DrawAuto(); return; }
            if (benchmarking) { DrawBenchmark(); return; }
            if (clean) return;
            float scale=Screen.height/900f;
            int size=Max(16,RoundToInt(scale*24));
            void Label(string label, float h, int px)
            {
                var style = new GUIStyle(GUI.skin.label) { fontSize=px,alignment=TextAnchor.MiddleCenter };
                style.normal.textColor=new Color(1,.943f,.82f);
                var rect=new Rect(0,h*Screen.height,Screen.width,px*1.7f);
                float w=Min(Screen.width,style.CalcSize(new GUIContent(label)).x+px);
                GUI.color=new Color(0,0,0,.74f);
                GUI.DrawTexture(new Rect((Screen.width-w)/2,rect.y,w,rect.height),Texture2D.whiteTexture);
                GUI.color=Color.white;
                GUI.Label(rect,label,style);
            }
            if (Frozen) { Label("Paused     /     P   Resume",.46f,size); return; }
            if (menuStudy) { DrawMenu(); return; }
            if (reception)
            {
                if (time<7 || time<detailLabelUntil)
                {
                    var modes=scaleStudy ? $"{(lightGuests?"Light":"Original")}      Q   Switch      1–5" : "1–4";
                    Label($"{guestCount} guests      {modes}   Crowd size       M   Sound       P   Pause",.87f,size*4/5);
                    Label("WASD   Walk      Mouse   Look      R   Reset      Esc   Quit",.92f,size*4/5);
                }
                return;
            }
            if (Playing)
            {
                if(time<3.7f) Label("Space   Skip       P   Pause       M   Sound",.91f,size*4/5);
                if(time>=6.89f && time<9.4f || time>=12.2f && time<14.7f)
                    Label("[Two knocks from inside C 32]",.84f,size);
                if(time>=19.92f && time<22.2f) Label("[One softer knock from C 32]",.84f,size);
            }
            else
            {
                if (time-answered<3.7f)
                    Label(time-answered<1.85f?"[You knock twice]":"[Two knocks in reply from C 32]",.84f,size);
                else if (CanAnswer) Label("E    Knock on C 32",.84f,size);
                if (time<End+8) Label("WASD   Walk      Mouse   Look      R   Replay      Esc   Quit",.92f,size*4/5);
            }
        }
    }
}
