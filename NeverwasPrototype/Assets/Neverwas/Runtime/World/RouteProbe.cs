#if DEVELOPMENT_BUILD
using UnityEngine;
using Neverwas.Simulation;

namespace Neverwas
{
    public sealed partial class StoryUI
    {
        public bool ProbeChoice(Day state, Intent action)
        {
            int index = topics.FindIndex(t => t.Action == action);
            if (index < 0) return false;
            int before = state.Seconds;
            Choose(index, state);
            Choose(0, state);
            bool paid = state.Seconds == before + Day.Cost(action);
            Back();
            return paid && !Open;
        }
    }

    public sealed partial class AttemptController
    {
        // Same walker, ray, menu choices and costs as play. Turn instantly, walk at 20 steps/s.
        bool WalkTo(float x, float z)
        {
            Vector3 goal = new Vector3(x,0,z);
            for (int i=0; i<900; ++i)
            {
                Vector3 delta = goal - walker.Position;
                delta.y = 0;
                if (delta.magnitude < .13f) return true;
                walker.Face(delta);
                walker.Move(Vector2.up,false,.05f);
                fraction += .05;
                if (fraction >= 1)
                {
                    fraction -= 1;
                    day.Advance(1);
                }
                district.Sync(day,fraction);
                Physics.SyncTransforms();
            }
            Expect(false, $"continuous route stuck at {walker.Position} heading for {goal}");
            return false;
        }

        bool Visit(Target target, Intent action, float x, float y, float z)
        {
            walker.Face(new Vector3(x,y,z) - (walker.Position+Vector3.up*1.61f));
            Physics.SyncTransforms();
            speaking = focus = walker.Focus();
            if (focus != target)
            {
                Expect(false, $"continuous route {walker.Position} expected {target}, got {focus}");
                return false;
            }
            story.Interact(focus,day);
            bool ok = story.ProbeChoice(day,action);
            Expect(ok, "continuous route " + action + " at " + day.Seconds);
            return ok;
        }

        void WholeWalk(bool physical)
        {
            if (physical)
            {
                if (!WalkTo(0,-14) || !WalkTo(102.16f,-14) || !WalkTo(102.16f,-15.7f)
                    || !Visit(Target.Tie,Intent.Take,102.16f,1.18f,-17.69f)
                    || !WalkTo(104,-14) || !WalkTo(104,38)) return;
            }
            else
            {
                day.Advance(180);
                RefreshWorld();
                if (!WalkTo(0,0) || !WalkTo(-26,0) || !WalkTo(-26,38) || !WalkTo(-12,38)) return;
                Expect(district.Cue(day,walker.Position).Contains("rail"), "late route recovers direction");
            }
            if (!WalkTo(54.65f,38) || !Visit(Target.Freight,Intent.Stage,54.65f,1.1f,40.58f)) return;
            while(day.Seconds < Day.WillReturns) day.Wait();
            RefreshWorld();
            if (!WalkTo(51,38) || !Visit(Target.Will,physical ? Intent.Show : Intent.Inspect,51,1.4f,40)
                || !Visit(Target.Will,Intent.Request,51,1.4f,40)) return;
            Expect(day.B,"continuous cart at " + day.Seconds);
            if (!WalkTo(52,38) || !WalkTo(0,0)) return;
            if (!Visit(Target.Nell,Intent.Warn,0,1.35f,day.Seconds < 240 ? 1 : 2.45f)
                || !WalkTo(-1.26f,0) || !Visit(Target.Shirts,Intent.Bind,-1.26f,1.18f,day.Seconds < 240 ? 1.4f : 2.77f)) return;
            Expect(day.B && day.A, "continuous both at " + day.Seconds);
        }
    }
}
#endif
