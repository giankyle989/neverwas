using Neverwas.Simulation;
using UnityEngine;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        EvacuationAttempt rescue,control;
        bool inReach,rescueStarted,rescuePaused,confirmDeparture;
        int focusGuest=-1;

        void ResetEvacuation()
        {
            rescue=new EvacuationAttempt();
            if(control==null)
            {
                control=new EvacuationAttempt();
                control.AdvanceTo(EvacuationAttempt.Duration);
            }
            inReach=rescuePaused=confirmDeparture=false;
            focusGuest=-1;
            ResetEvacuationView();
        }

        void PauseEvacuation()
        {
            confirmDeparture=false;
            rescuePaused=rescueStarted && !rescue.Finished;
        }

        void UpdateEvacuation()
        {
            if(lost) return;
            if(Input.GetKeyDown(KeyCode.Escape)) { EvacuationKey(KeyCode.Escape); return; }
            if(Input.GetKeyDown(KeyCode.R)) { EvacuationKey(KeyCode.R); return; }
            if(Input.GetKeyDown(KeyCode.Q)) { EvacuationKey(KeyCode.Q); return; }
            if(Input.GetKeyDown(KeyCode.M)) EvacuationKey(KeyCode.M);
            if(!rescueStarted)
            {
                if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                    EvacuationKey(KeyCode.Return);
                return;
            }
            if(Input.GetKeyDown(KeyCode.Tab)) { EvacuationKey(KeyCode.Tab); return; }
            // Remember the person under the reticle on the last displayed frame.
            EvacuationViewInput();
            if(Frozen) return;
            if(Input.GetKeyDown(KeyCode.E)) EvacuationKey(KeyCode.E);
            EvacuationStep(Time.unscaledDeltaTime,
                new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),
                Time.frameCount<=ignoreLookThrough ? Vector2.zero :
                new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y")));
        }

        void EvacuationKey(KeyCode key)
        {
            if(lost) return;
            if(key==KeyCode.M) { silent=!silent; PauseSound(); return; }
            if(key==KeyCode.Q && (rescuePaused || rescue.Finished || !rescueStarted))
            {
                Application.Quit();
                return;
            }
            if(!rescueStarted)
            {
                if(key!=KeyCode.Return) return;
                rescueStarted=true;
                Lock();
                return;
            }
            if(key==KeyCode.R)
            {
                ResetEvacuation();
                Begin();
                return;
            }
            if(rescue.Finished) return;
            if(key==KeyCode.Escape)
            {
                if(confirmDeparture) confirmDeparture=false;
                else rescuePaused=!rescuePaused;
                Lock();
                PauseSound();
                return;
            }
            if(rescuePaused) return;
            if(key==KeyCode.Tab)
            {
                if(!rescue.Open && !confirmDeparture)
                {
                    confirmDeparture=true;
                    Lock();
                    PauseSound();
                    return;
                }
                confirmDeparture=false;
                EvacuationStep(EvacuationAttempt.Duration-rescue.Seconds,Vector2.zero,Vector2.zero);
                return;
            }
            if(key==KeyCode.E && !confirmDeparture && inReach && rescue.Help())
            {
                inReach=false;
                response.Play();
            }
        }

        void EvacuationStep(double dt,Vector2 move,Vector2 look)
        {
            if(!rescueStarted || Frozen) return;
            double before=rescue.Seconds;
            rescue.AdvanceTo(before+dt);
            WalkReception((float)(rescue.Seconds-before),move,look);
            var d=eye.transform.position-releaseLever.position;
            inReach=!rescue.Open && !rescue.Finished && d.x*d.x+d.z*d.z<=1.85f*1.85f;
            focusGuest=rescue.Finished?-1:PointedGuest();
            int remaining=0;
            for(int i=0;i<guestCount;i++) if(!rescue.Departed(i)) remaining++;
            room.volume=Mathf.Sqrt(remaining/(float)guestCount);
            if(!rescue.Finished) return;
            Lock();
            PauseSound();
        }

        // Passage builds a batched hall with no physics colliders. Intersect
        // the reticle with the piers and lamp before testing nearby people.
        int PointedGuest()
        {
            var ray=new Ray(eye.transform.position,eye.transform.forward);
            float nearest=4.5f;
            bool Hit(Vector3 centre,Vector3 size)
            {
                if(!new Bounds(centre,size).IntersectRay(ray,out float at) || at>=nearest) return false;
                nearest=at;
                return true;
            }
            foreach(float z in DoorDepths)
                for(int side=-1;side<=1;side+=2)
                    for(int pier=-1;pier<=1;pier++)
                        Hit(V(side*DoorCentre+pier*PierSpacing,1.23f,z),V(.23f,2.46f,.31f));
            Hit(releaseLever.position+V(.11f,.21f,0),V(.23f,.78f,.2f));
            int id=-1;
            foreach(var g in guests)
            {
                if(rescue.Departed(g.id) || (g.pivot.position-ray.origin).sqrMagnitude>29) continue;
                if(Hit(g.head.position+Vector3.up*.07f,V(.245f,.33f,.245f)) ||
                    Hit(g.spine.position,V(.4f,.66f,.4f))) id=g.id;
            }
            return id;
        }
    }
}
