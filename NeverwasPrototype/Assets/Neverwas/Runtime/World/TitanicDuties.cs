using Neverwas.Simulation;
using UnityEngine;

namespace Neverwas
{
    public sealed partial class TitanicController
    {
        int DoorIndex => speaker == Place.First ? 0 : 1;
        Vector3 IvyApproach => new Vector3(-.75f, 0,
            Mathf.Max(-4.1f, rescues.Bell.z - 1.65f));

        float Aim(Vector3 point) =>
            Vector3.Dot(eye.transform.forward, (point + Vector3.up * 1.25f - eye.transform.position).normalized);
        float AimAtIvy => attempt.CanAssist && Facing(rescues.Bell) ? Aim(rescues.Bell) : -1;

        Place NearbyPassage()
        {
            Place best = Place.None;
            float alignment = 0;
            void Consider(Place place, Vector3 point)
            {
                if (!Facing(point, 2.55f) || Aim(point) <= alignment) return;
                alignment = Aim(point);
                best = place;
            }
            if (attempt.AdaAtFoot) Consider(Place.Foot, TitanicStair.Ada);
            if (attempt.IvyWaiting) Consider(Place.Ivy, rescues.Bell);
            if (attempt.GeorgeDispatch < 0 && attempt.Seconds < 240) Consider(Place.George, rescues.Reed);
            Consider(Place.First, TitanicRescueView.Door(0));
            Consider(Place.Second, TitanicRescueView.Door(1));
            return best;
        }

        void RescueOffer(Place place)
        {
            switch (place)
            {
                case Place.Ivy when attempt.OnDeck:
                    choices.Add((Act.Assist, (attempt.IvyProgress == 0 ? "Offer my left arm" : "Resume crossing") +
                        $"   ·   {TitanicAttempt.IvyDuration - attempt.IvyProgress} s"));
                    break;
                case Place.Ivy:
                    choices.Add((Act.Escort, "Offer my left arm and leave this section   ·   10 s"));
                    choices.Add((Act.Pace, "Ask what she needs   ·   10 s"));
                    break;
                case Place.George:
                    choices.Add((Act.Request, attempt.EscortRequested ? "He’s agreed to go after both replies" :
                        "Ask him to walk with Mrs Bell   ·   10 s"));
                    choices.Add((Act.Duties, "Ask about the calls   ·   10 s"));
                    choices.Add((Act.Claim, "Tell him the rooms look empty   ·   10 s"));
                    break;
                case Place.First:
                case Place.Second:
                    if (attempt.Answered(DoorIndex) || attempt.GeorgeDoor == DoorIndex)
                        choices.Add((Act.Check, "Check the threshold"));
                    else choices.Add((Act.Knock, "Knock and wait for an answer   ·   60 s"));
                    break;
                case Place.Seat:
                    choices.Add((Act.FindIvy, "Ask about the seat   ·   10 s"));
                    break;
                case Place.Officer:
                    if (attempt.Seconds >= TitanicAttempt.CrewCall && attempt.Seconds < TitanicAttempt.GeorgeDeadline
                        && attempt.Order == Relief.None)
                    {
                        choices.Add((Act.Order, "Take the order and a spare steward   ·   20 s"));
                        choices.Add((Act.TakePost, "Take the order and cover the rail myself   ·   20 s"));
                    }
                    else choices.Add((Act.AskCrew, attempt.Order == Relief.None ? "Ask about George   ·   10 s" : "Check the order"));
                    break;
                case Place.Queue:
                    if (reliefWaiting) choices.Add((Act.Check, "Rejoin the steward by the entrance"));
                    else if (attempt.Order == Relief.None) choices.Add((Act.AskCrew, "Ask him to leave the rail   ·   10 s"));
                    else
                    {
                        int cost = 20 + Mathf.Max(0, attempt.OrderAt + 20 - attempt.Seconds);
                        string action = attempt.Order == Relief.Ellis ? "Take his post until duties close" : "Hand over to the steward";
                        choices.Add((Act.Relieve, $"{action}   ·   {cost} s"));
                    }
                    break;
            }
        }

        void RescueAction(Act action)
        {
            int before = attempt.Seconds;
            switch (action)
            {
                case Act.Assist:
                    if (attempt.Order == Relief.Steward && attempt.GeorgeDeparture < 0)
                        reliefWaiting = reliefAtEntrance = true;
                    crossingStart = attempt.IvyProgress;
                    Enter(Stage.Assisting);
                    return;
                case Act.Escort:
                    if (!attempt.EscortIvy())
                        Say("ELLIS", attempt.IvyEscort == Escort.George ? "She’s taken George’s arm." : "The helper has taken her to wait.");
                    return;
                case Act.Pace:
                    attempt.Advance(10);
                    if (attempt.IvyWaiting) Say("IVY", "Your left arm, please. Let me take it. George knows how.");
                    else Say("ELLIS", attempt.IvyEscort == Escort.George ? "She’s taken George’s arm." : "The party’s moved on.");
                    return;
                case Act.Request:
                    Say("GEORGE", attempt.EscortRequested || attempt.RequestEscort()
                        ? (attempt.GeorgeDispatch < 0 && attempt.Seconds > 230 ? "They’ll be off before I can get there." :
                            attempt.GeorgeDispatch >= 0 ? "I’ll catch her at the stair." : "Once both answer, I’ll go to her. Can you call them?")
                        : "I can’t reach her before the party moves. Those calls are still mine.");
                    return;
                case Act.Duties:
                case Act.Claim:
                    attempt.Advance(10);
                    Say("GEORGE", action == Act.Claim ? "It takes a while to reach the door. I need to hear them."
                        : "Those two beyond the linen. Knock and wait. Warm coats, belts on, up the stair.");
                    return;
                case Act.Knock:
                    if (attempt.CallFor(DoorIndex, 0)) Enter(Stage.Calling);
                    return;
                case Act.Check:
                    if (speaker == Place.Queue)
                    {
                        Say("ELLIS", "The spare steward is waiting by the entrance.");
                        return;
                    }
                    Say("ELLIS", attempt.Answered(DoorIndex) ? "They’ve answered." : "George is listening for them.");
                    return;
                case Act.FindIvy:
                    Tick(10);
                    Say("HELPER", attempt.IvyHere ? "Mrs Bell’s here. Offer her an arm." : "We’ll bring Mrs Bell here. She’ll need an arm to the lamp.");
                    return;
                case Act.AskCrew:
                    if (attempt.Order == Relief.None) Tick(10);
                    if (speaker == Place.Queue)
                        Say("GEORGE", "I need someone here before I can leave. Ask the officer at the lamp.");
                    else Say("ELLIS", CrewLine);
                    return;
                case Act.Order:
                case Act.TakePost:
                    if (attempt.CollectOrder(action == Act.Order ? Relief.Steward : Relief.Ellis))
                        Say("OFFICER", "Fetch Reed from the rail beyond the entrance. Allow twenty seconds through the crowd.");
                    break;
                case Act.Relieve:
                    if (attempt.BringRelief() && attempt.Handover())
                        Say("GEORGE", "An oarsman? There go my hands again.");
                    break;
            }
            if (attempt.Resolved) Enter(attempt.GeorgeRelief == Relief.Ellis ? Stage.RailResult : Stage.Sea);
            else
            {
                RefreshDeck();
                DeckCalls(before);
            }
        }

        string CrewLine => attempt.GeorgeBoarded ? "George has taken the oar." :
            attempt.Seconds >= TitanicAttempt.GeorgeDeadline ? "They’ve finished calling for hands." :
            attempt.GeorgeDeparture >= 0 ? "George is on his way to the lamp." :
            attempt.Order != Relief.None ? "The order must reach George at the rail. His post needs covering." :
            attempt.Seconds >= TitanicAttempt.CrewCall ? "The officer needs a rower. George can’t leave the rail without relief." :
            "They’re calling for passengers. George is turning people back at the rail.";

        // Give a knock crossing the helper’s call a real interruption point,
        // even when fast-forwarding the presentation.
        bool PauseForHelper(bool skip)
        {
            if (helperCall) return true;
            int until = 210 - attempt.Seconds;
            if (until <= 0 || !attempt.IvyWaiting || until >= TitanicAttempt.DoorDuration - attempt.CallProgress ||
                (!skip && (int)(elapsed * 8) < attempt.CallProgress + until)) return false;
            attempt.CallFor(DoorIndex, until);
            elapsed = attempt.CallProgress / 8f;
            RefreshStair();
            helperCall = true;
            sound.Call("Stair");
            return true;
        }

        void HelperReply() => Say("HELPER", "Mrs Bell? Come with us if there’s no arm for you here.", "Stair");

        void FinishCall()
        {
            if (attempt.OnDeck) { Enter(Stage.Deck); return; }
            Enter(Stage.Stair);
            if (attempt.Seconds == 210 && attempt.IvyWaiting) HelperReply();
            Say("PASSENGER", DoorIndex == 0 ? "Belt fastened, sir. I’m ready." : "I hear you! Pass me that belt. We’re coming.", DoorIndex == 0 ? "Reply" : "Second");
        }

        void DeckCalls(int before)
        {
            int now = attempt.Seconds;
            if (before < attempt.IvyArrival && now >= attempt.IvyArrival)
                Say("HELPER", "Mrs Bell is at the sheltered seat behind the entrance. She needs an arm to the lamp.", "Seat");
            if (before < TitanicAttempt.CrewCall && now >= TitanicAttempt.CrewCall)
                Say("PASSENGER", "The officer under the lamp wants an oarsman! Reed’s back by the rail.", "Order");
            if (before <= TitanicAttempt.IvyDeadline && now > TitanicAttempt.IvyDeadline && !attempt.IvyBoarded)
                Say("STEWARD", "That party’s away. Make room for the lady to sit.");
            int arrival = attempt.GeorgeDeparture + 20;
            if (attempt.GeorgeBoarded && before < arrival && now >= arrival)
                Say("OFFICER", "George Reed! Get in and take that oar.", "Reed");
            else if (before < TitanicAttempt.GeorgeDeadline && now >= TitanicAttempt.GeorgeDeadline && !attempt.GeorgeBoarded)
                Say("OFFICER", "No more hands. Lower away.", "Launch");
        }
    }
}
