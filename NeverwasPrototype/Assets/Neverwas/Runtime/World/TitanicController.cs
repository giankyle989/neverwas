using System.Collections.Generic;
using System.IO;
using Neverwas.Simulation;
using UnityEngine;
using UnityEngine.Rendering;

namespace Neverwas
{
    public sealed partial class TitanicController : MonoBehaviour
    {
        enum Stage { Title, Opening, Coat, Sleeve, Stair, Deck, Offer, Calling, Crossing, Receiving, Assisting, IvyReceived, RailResult, Sea, Greeting, Room, Talk, Account, Retry, Recorded, Letter, End }
        enum Place { None, Foot, Turn, Landing, Exit, Ada, Husband, Ivy, George, First, Second, Seat, Officer, Queue }
        enum Act { Signal, Report, Coat, Urge, Answer, Hold, Ask, Relay, Ascend, Guide, Guess, Invite, Assist, Escort, Pace, Request, Duties, Claim, Knock, Check, Order, TakePost, Relieve, AskCrew, FindIvy }
        Stage stage, beforeRetry;
        TitanicAttempt attempt;
        TitanicStore store;
        bool saveFailed;
        TitanicKit kit;
        TitanicSet scenery;
        TitanicStair stairs;
        TitanicCast cast;
        TitanicRescueView rescues;
        Transform stair, deck, room, sea;
        Camera eye;
        Light sun;
        Walker walker;
        CharacterController body;
        double fraction;
        float elapsed;
        int entered;
        bool helperAfterInsert, paused, firstFrame, large, helperCall, reliefAtEntrance, reliefWaiting, witnessWaiting;
        readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
        readonly List<(Act action, string label)> choices = new List<(Act, string)>();
        Place speaker;
        int choice, crossingStart, leftEntrance;
        string reply, talkingTo;
        float replyTime;
        static readonly Vector3 Entrance = new Vector3(0,0,-2.5f);

        bool Free => stage == Stage.Stair || stage == Stage.Deck || stage == Stage.Room;
        float Duration => stage switch
        {
            Stage.Opening => 55, Stage.Coat or Stage.Sleeve => 7, Stage.Letter => 50, Stage.Crossing => (TitanicAttempt.GuideDuration - crossingStart) / 5f,
            Stage.Calling => TitanicAttempt.DoorDuration / 8f,
            Stage.Assisting => (TitanicAttempt.IvyDuration - crossingStart) / 5f,
            Stage.Receiving or Stage.IvyReceived or Stage.RailResult => 3, Stage.Sea => 35, Stage.Greeting => 35, _ => 0
        };
        void Awake()
        {
            Application.targetFrameRate = 60;
            string folder = Application.persistentDataPath;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            folder = Path.Combine(folder, "Development");
#else
            try { folder = ProfileStore.VisitFolder(folder, System.Environment.GetEnvironmentVariable("NEVERWAS_VISIT")); }
            catch (System.FormatException)
            {
                Debug.LogError("Invalid visit ID. No profile was opened.");
                enabled = false;
                Application.Quit(1);
                return;
            }
#endif
            store = new TitanicStore(folder);
            eye = Camera.main;
            walker = new Walker(eye);
            body = eye.transform.parent.GetComponent<CharacterController>();
            body.name = "Ellis Ward";
            body.enabled = false;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.fieldOfView = 54;
            sun = new GameObject("Sky").AddComponent<Light>();
            sun.transform.SetParent(transform);
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(47, -32, 0);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .55f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.fog = false;
            kit = new TitanicKit();
            stair = kit.Group(transform, "Second class", Vector3.zero);
            stairs = new TitanicStair(kit, stair);
            deck = kit.Group(transform, "Boat Deck", Vector3.zero);
            room = kit.Group(transform, "Passengers", Vector3.zero);
            sea = kit.Group(transform, "North Atlantic", Vector3.zero);
            scenery = new TitanicSet(kit, deck, room, sea);
            cast = new TitanicCast(kit, deck, room);
            rescues = new TitanicRescueView(kit, stair, deck);
            BindPerformance();
            Enter(Stage.Title);
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            StartProbe();
#endif
        }

        void OnDestroy()
        {
            sound?.Dispose();
            walker?.Dispose();
            kit?.Dispose();
            if (body != null) Destroy(body.gameObject);
            if (serif != null) Destroy(serif);
        }

        void SetLocation(Transform place)
        {
            bool day = place == room;
            stair.gameObject.SetActive(place == stair);
            deck.gameObject.SetActive(place == deck);
            room.gameObject.SetActive(day);
            sea.gameObject.SetActive(place == sea);
            eye.backgroundColor = day ? new Color32(183,201,201,255) : new Color32(20,36,59,255);
            RenderSettings.ambientLight = (day || place == stair) ? new Color(.77f,.70f,.62f) : new Color(.43f,.50f,.65f);
            sun.color = (day || place == stair) ? new Color(1,.91f,.78f) : new Color(.66f,.79f,1);
            sun.intensity = day ? 1.1f : place == sea ? .38f : .72f;
        }

        void View(Vector3 pos, Vector3 target)
        {
            eye.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(target - pos));
        }

        void Control(Vector3 pos, float pitch, float yaw = 0)
        {
            eye.transform.localPosition = new Vector3(0,1.55f,0);
            walker.Place(pos, yaw, pitch);
            Physics.SyncTransforms();
        }

        void Enter(Stage next)
        {
            var last = stage;
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            double startHandoff = Time.realtimeSinceStartupAsDouble;
#endif
            if (last == Stage.IvyReceived) cast.ClearGripView(false);
            cast.ClearProps();
            if (forearm) forearm.gameObject.SetActive(false);
            sound.Stop();
            stage = next;
            entered = Time.frameCount;
            elapsed = 0;
            firstFrame = true;
            if ((last == Stage.Sleeve || last == Stage.Coat) && next == Stage.Stair)
            {
                eye.transform.SetPositionAndRotation(returnEye,returnAngle);
            }
            if (Duration > 0 || stage == Stage.Title || stage == Stage.End) body.enabled = false;
            switch (next)
            {
                case Stage.Title:
                    ClearNight();
                    SetLocation(deck);
                    RefreshStair();
                    cast.AfterParty(false, false);
                    cast.Witness(TitanicCast.Husband, false);
                    cast.Deck(0, false, -1);
                    View(new Vector3(-1.6f,1.55f,-3.6f), new Vector3(.45f,1.35f,1));
                    break;
                case Stage.Stair:
                    if (last == Stage.Calling || last == Stage.Coat || last == Stage.Sleeve)
                    {
                        body.enabled = true;
                        RefreshStair();
                    }
                    else if (last != Stage.Offer)
                    {
                        SetLocation(stair);
                        fraction = 0;
                        RefreshStair();
                        Control(TitanicStair.Foot, 7);
                        Say("STEWARD", "Warm clothes and lifebelts, please. Up the stair! Two calls past the linen, Ellis.");
                    }
                    break;
                case Stage.Deck:
                    if (last == Stage.IvyReceived)
                    {
                        Control(new Vector3(-.65f,0,8.25f), 6);
                        replyTime = 0;
                        Say("STEWARD", (attempt.IvyBoarded ? "Ivy Bell is aboard." : "They’ve gone. I’ll find her a seat.") +
                            (attempt.Seconds >= TitanicAttempt.CrewCall && attempt.Seconds < TitanicAttempt.GeorgeDeadline
                             && attempt.Order == Relief.None ? " The officer here needs a rower. Reed’s at the rail." : ""));
                    }
                    else if (last == Stage.Receiving)
                    {
                        cast.AfterParty(true, attempt.Seconds >= TitanicAttempt.AdaDeadline);
                        Control(new Vector3(-.65f,0,8.25f), 6);
                        replyTime = 0;
                        Say("STEWARD", attempt.AdaBoarded ? "Ada Finch is aboard." : "That party’s gone. Keep moving, please.");
                    }
                    else if (last != Stage.Offer && last != Stage.Crossing && last != Stage.Assisting)
                    {
                        SetLocation(deck);
                        leftEntrance = 0;
                        reliefAtEntrance = reliefWaiting = witnessWaiting = false;
                        fraction = 0;
                        cast.AfterParty(false, false);
                        cast.Deck(0, false, -1);
                        cast.Witness(TitanicCast.Husband, false);
                        Control(Entrance, 6);
                        replyTime = 0;
                        Say("BOAT DECK    /    01:20", attempt.Reunited
                            ? "Ada saw Alf leave with the neighbour. The next party is taking passengers under the lamp."
                            : "Ada is looking for Alf. The man in the red coat is waving by the lamp.");
                    }
                    RefreshDeck();
                    break;
                case Stage.Room:
                    if (last == Stage.Greeting)
                    {
                        cast.Room(false, attempt.AdaBoarded, 1, attempt.IvyBoarded, attempt.GeorgeBoarded);
                        Control(new Vector3(0,0,-1.55f), 12);
                    }
                    break;
                case Stage.End:
                    SetLocation(room);
                    scenery.Evening(false);
                    cast.Room(false,store.Accepted.Ada,1,store.Accepted.Ivy,store.Accepted.George);
                    View(Point(2,1.55f,1.96f),Point(2,.98f,2.72f));
                    break;
                case Stage.IvyReceived:
                    RefreshDeck();
                    cast.ClearGripView(true);
                    break;
                case Stage.Opening:
                case Stage.Greeting:
                case Stage.Letter:
                    SetLocation(room);
                    scenery.Evening(next == Stage.Opening);
                    break;
                case Stage.Sea:
                    SetLocation(sea);
                    break;
            }
            StartSound();
            if (next == Stage.Stair && helperAfterInsert)
            {
                helperAfterInsert = false;
                HelperReply();
            }
            if (next == Stage.Stair && last != Stage.Offer && attempt.Seconds == 0) sound.Call("Watch");
            if (Duration > 0) Pose(0);
            SyncCursor();
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            if (probing && Free) worstHandoff = System.Math.Max(worstHandoff,Time.realtimeSinceStartupAsDouble - startHandoff);
#endif
        }

        void Pose(float t)
        {
            switch (stage)
            {
                case Stage.Opening:
                case Stage.Coat:
                case Stage.Sleeve:
                case Stage.Letter:
                case Stage.Greeting:
                    if (stage == Stage.Sleeve && !forearm)
                    {
                        Debug.LogWarning("Missing offered arm. Returning to the paid exchange.");
                        FinishShot();
                    }
                    else Performance(t);
                    break;
                case Stage.Crossing:
                    float progress = Mathf.Lerp(crossingStart, TitanicAttempt.GuideDuration, t) / TitanicAttempt.GuideDuration;
                    float z = still ? (progress < .5f ? 0 : 5) : 10 * progress;
                    cast.Deck(progress, false, -1);
                    View(new Vector3(-.6f,1.55f,z - 1.8f), new Vector3(.15f,1.29f,z + .3f));
                    break;
                case Stage.Assisting:
                    RefreshDeck();
                    rescues.CrossIvy(Mathf.Lerp(crossingStart, TitanicAttempt.IvyDuration, t));
                    var at = rescues.Bell;
                    if (still)
                    {
                        if (at.z < 0) View(Point(-.75f,1.55f,-4.1f),Point(-2.4f,1.23f,-2));
                        else View(Point(-.75f,1.55f,-1.8f),Point(-2.35f,1.22f,1));
                    }
                    else View(IvyApproach + Vector3.up * 1.55f, at + Vector3.up * 1.24f);
                    break;
                case Stage.IvyReceived:
                    rescues.ReceiveIvy(attempt.IvyBoarded, t);
                    View(new Vector3(1.56f,1.55f,8.95f), new Vector3(-.08f,1.23f,10.14f));
                    break;
                case Stage.Receiving:
                    cast.Deck(1, attempt.AdaBoarded, t);
                    View(new Vector3(.63f,1.55f,8.33f), new Vector3(.38f,1.23f,9.89f));
                    break;
                case Stage.RailResult:
                    RefreshDeck();
                    View(new Vector3(.1f,1.6f,7.15f), new Vector3(.8f,1.23f,9.65f));
                    break;
                case Stage.Sea:
                    scenery.Sink(t);
                    View(new Vector3(0,1,0), new Vector3(0,1,10));
                    break;
            }
        }

        void FinishShot()
        {
            switch (stage)
            {
                case Stage.Opening:
                case Stage.Coat:
                case Stage.Sleeve: Enter(attempt.OnDeck ? Stage.Deck : Stage.Stair); break;
                case Stage.Letter: Enter(Stage.End); break;
                case Stage.Crossing:
                    // Fast-forward only the unfinished part of a committed guide.
                    attempt.GuideAda();
                    Enter(attempt.Guided ? Stage.Receiving : Stage.Sea);
                    break;
                case Stage.Assisting:
                    attempt.AssistIvy();
                    Enter(attempt.Assisted ? Stage.IvyReceived : Stage.Sea);
                    break;
                case Stage.IvyReceived: Enter(attempt.Resolved ? Stage.Sea : Stage.Deck); break;
                case Stage.Calling:
                    attempt.CallDoor(DoorIndex);
                    FinishCall();
                    break;
                case Stage.Receiving: Enter(attempt.Resolved ? Stage.Sea : Stage.Deck); break;
                case Stage.RailResult: Enter(Stage.Sea); break;
                case Stage.Sea: Enter(Stage.Greeting); break;
                case Stage.Greeting: Enter(Stage.Room); break;
            }
        }

        Vector3 AdaPosition => Vector3.forward * (10f * attempt.GuideProgress / TitanicAttempt.GuideDuration);

        bool Facing(Vector3 point, float distance = 3)
        {
            Vector3 delta = point + Vector3.up * 1.25f - eye.transform.position;
            return delta.sqrMagnitude <= distance * distance && Vector3.Dot(eye.transform.forward, delta.normalized) > .38f;
        }

        Place Nearby()
        {
            var p = walker.Position;
            if (!attempt.OnDeck)
            {
                if (p.z >= 2.45f && Mathf.Abs(p.y - TitanicStair.Turn.y) < .45f) return Place.Turn;
                if (p.y > 2.5f)
                {
                    if (p.z < -2.25f && (Facing(TitanicStair.Exit) || p.z < -3.5f)) return Place.Exit;
                    if (Facing(TitanicStair.Alf)) return Place.Landing;
                }
                if (p.y < .45f)
                {
                    Place local = NearbyPassage();
                    if (local != Place.None) return local;
                }
            }
            else
            {
                if (!attempt.Guided && (attempt.CanGuide || attempt.Seconds <= TitanicAttempt.AdaDeadline) && Facing(AdaPosition) && Aim(AdaPosition) >= AimAtIvy) return Place.Ada;
                if (!attempt.Reunited && !attempt.WitnessInvited && attempt.Seconds <= TitanicAttempt.AdaDeadline
                    && Facing(TitanicCast.Husband) && (!Facing(TitanicRescueView.Officer)
                        || Aim(TitanicCast.Husband) + .06f >= Aim(TitanicRescueView.Officer))) return Place.Husband;
                if (attempt.CanAssist && Facing(rescues.Bell)) return Place.Ivy;
                if (attempt.Seconds < attempt.IvyArrival && Facing(TitanicRescueView.Seat)) return Place.Seat;
                if (Facing(TitanicRescueView.Officer)) return Place.Officer;
                if (attempt.GeorgeDeparture < 0 && Facing(TitanicRescueView.Queue)) return Place.Queue;
            }
            return Place.None;
        }

        void RefreshStair()
        {
            stairs.Refresh(attempt.Seconds, attempt.ClimbStart, attempt.AlfAtLanding);
            rescues.Refresh(attempt, walker.Position);
        }

        void RefreshDeck()
        {
            if (attempt.Seconds > TitanicAttempt.AdaDeadline)
                cast.AfterParty(attempt.GuideProgress == 0 || attempt.Guided, true);
            if (attempt.Guided || attempt.Reunited || attempt.Seconds > TitanicAttempt.AdaDeadline)
                cast.StandDown();
            rescues.Refresh(attempt, walker.Position, reliefWaiting);
        }

        void Say(string who, string line, string call = null)
        {
            previousReply = replyTime > 0 && reply != null && !reply.StartsWith(who + "    ·") ? reply : null;
            reply = who + "    ·    " + line;
            if (call != null) sound.Call(call);
            else sound.Play(TitanicSound.Sound.Breath);
            replyTime = 6;
        }

        void Tick(int seconds)
        {
            int before = attempt.Seconds;
            attempt.Advance(seconds);
            if (attempt.Resolved) { Enter(Stage.Sea); return; }
            if (stage == Stage.Stair)
            {
                if (attempt.OnDeck) { Enter(Stage.Deck); return; }
                RefreshStair();
                if (before < 450 && attempt.Seconds >= 450) Say("STEWARD", "Last round, Ellis. Come up now!", "Final");
                else if (before < 360 && attempt.Seconds >= 360 && !attempt.MeetingSecured)
                    Say("NEIGHBOUR", "The party upstairs has moved on.");
                else if (before < 330 && attempt.Seconds >= 330 && !attempt.MeetingSecured)
                    Say("NEIGHBOUR", "Time to go, lad. Bring your coat.", "Leave");
                else if (before < 210 && attempt.Seconds >= 210 && attempt.IvyWaiting)
                    HelperReply();
                else if (before < 120 && attempt.Seconds >= 120 && !attempt.MeetingSecured)
                    Say("NEIGHBOUR", "Come with us, lad. We’re going up.", "Wait");
            }
            else if (stage == Stage.Deck)
            {
                RefreshDeck();
                if (before < 80 && attempt.Seconds >= 80 && !attempt.Guided)
                    Say("STEWARD", "Last passengers for this party, under the lamp!", "Lamp");
                if (before <= 110 && attempt.Seconds > 110)
                {
                    Say("STEWARD", "The line turns forward. No more for that boat.", "Close");
                }
                DeckCalls(before);
            }
        }

        // Walking through the crowd takes at least ten seconds per leg.
        // Credit time already walked, including detours. No time runs while reading.
        int CrowdDelay => Mathf.Max(0, leftEntrance + 10 - attempt.Seconds);

        void WalkDeck(Vector3 previous)
        {
            var p = walker.Position;
            if (attempt.Order == Relief.Steward && attempt.GeorgeDeparture < 0)
            {
                if (Mathf.Abs(p.z) < 1 && Mathf.Abs(p.x) <= 2.25f)
                {
                    reliefAtEntrance = true;
                    if (reliefWaiting) Say("STEWARD", "With you again. Let’s get down to Reed.");
                    reliefWaiting = false;
                }
                else if (reliefAtEntrance && (p.z > 1 || p.x < -1.5f) && !reliefWaiting)
                {
                    reliefWaiting = true;
                    Say("STEWARD", "I’ll wait by the entrance. Come back here for me.");
                }
                rescues.Refresh(attempt, p, reliefWaiting);
            }
            if (attempt.Reunited || attempt.Guided || attempt.WitnessHere || attempt.Seconds > TitanicAttempt.AdaDeadline) return;
            if (!attempt.WitnessInvited)
            {
                // Start when walking towards the lamp. Falling onto the floor,
                // turning, or sidestepping at X cannot bank travel time.
                if (p.z < 1 && p.z <= previous.z + .0001f) leftEntrance = attempt.Seconds;
                return;
            }
            var husband = TitanicCast.Husband;
            if (witnessWaiting)
            {
                if (p.z > 11.5f || Vector3.Distance(p, husband) > 2.5f) return;
                witnessWaiting = false;
                Say("NEIGHBOUR", "I’m with you. Let’s find her at the entrance.");
            }
            else if (p.z > 11.5f || (p.z < 1 && Mathf.Abs(p.x) > 2.25f))
            {
                witnessWaiting = true;
                cast.Witness(husband, false);
                Say("NEIGHBOUR", "Find me under the lamp when you’re ready.");
                return;
            }
            husband.z = Mathf.Clamp(p.z + 1, 0, husband.z);
            bool arrived = p.z < 1 && Mathf.Abs(p.x) <= 2.25f;
            if (arrived && attempt.Seconds <= TitanicAttempt.AdaDeadline && attempt.BringWitness())
            {
                husband.z = 0;
                Offer(Place.Ada);
            }
            if (attempt.Seconds > TitanicAttempt.AdaDeadline) cast.AfterParty(true, true);
            cast.Witness(husband, true);
        }

        void Offer(Place target)
        {
            if (target == Place.None) return;
            speaker = target;
            choice = 0;
            choices.Clear();
            switch (target)
            {
                case Place.Foot:
                    choices.Add((Act.Signal, attempt.SignalOffered ? "Signal arranged" : "Offer to signal from above   ·   10 s"));
                    choices.Add((Act.Report, "Tell her where he’s waiting   ·   10 s"));
                    choices.Add((Act.Coat, "Ask about the coat   ·   10 s"));
                    choices.Add((Act.Urge, "Urge her upstairs   ·   10 s"));
                    break;
                case Place.Landing:
                    if (attempt.AlfAtLanding && !attempt.MeetingSecured)
                    {
                        choices.Add((Act.Answer, "Ask him to call down   ·   10 s"));
                        choices.Add((Act.Hold, attempt.WaitPromised ? "They agreed to wait" : "Ask them to wait here   ·   10 s"));
                        choices.Add((Act.Ask, "Ask about his promise   ·   10 s"));
                    }
                    else choices.Add((Act.Ask, attempt.AlfAtLanding ? "Ask how he’s doing   ·   10 s" : "Ask the neighbour   ·   10 s"));
                    break;
                case Place.Turn:
                    choices.Add((Act.Relay, attempt.MeetingSecured ? "They heard each other" :
                        !attempt.AlfAtLanding || !attempt.AdaAtFoot ? "Listen for a reply" : "Stay and relay the calls   ·   45 s"));
                    break;
                case Place.Exit:
                    choices.Add((Act.Ascend, "End my round and go up"));
                    break;
                case Place.Ada:
                    if (attempt.CanGuide)
                        choices.Add((Act.Guide, (attempt.GuideProgress > 0 ? "Resume" : "Guide her to the lamp") +
                            $"   ·   {TitanicAttempt.GuideDuration - attempt.GuideProgress} s"));
                    else choices.Add((Act.Guess, "Tell her the boy went ahead   ·   10 s"));
                    break;
                case Place.Husband:
                    choices.Add((Act.Invite, $"Ask him to come   ·   {10 + CrowdDelay} s"));
                    break;
                default: RescueOffer(target); break;
            }
            Enter(Stage.Offer);
        }

        void Confirm()
        {
            Enter(attempt.OnDeck ? Stage.Deck : Stage.Stair);
            replyTime = 0;
            int before = attempt.Seconds;
            var selected = choices[choice].action;
            switch (selected)
            {
                case Act.Signal:
                    attempt.OfferSignal();
                    Say("ADA", attempt.SignalOffered ? "Put him where I can hear him. I’ll know his voice." : "Where’s he gone?");
                    break;
                case Act.Report:
                    bool met = attempt.Report();
                    Say("ADA", met ? "Then I’ll go up to him." :
                        attempt.ClimbStart >= 0 ? "I’ll see if they’re still there." : "Has he said he’ll wait?");
                    break;
                case Act.Coat:
                    attempt.Advance(10);
                    Say("ADA", "Alf’s coat. We promised to wait at the stair. He must be coming down.");
                    break;
                case Act.Urge:
                    attempt.Advance(10);
                    Say("ADA", "And when he comes down and finds me gone?");
                    break;
                case Act.Answer:
                    if (attempt.AnswerSignal()) Exchange();
                    else Say("ALF", attempt.AlfAtLanding ? "Mum? … Only the people on the landing turn." : "I’ve got to go, sir.");
                    break;
                case Act.Hold:
                    attempt.AskToWait();
                    Say("NEIGHBOUR", attempt.WaitPromised ? "Until our party moves, sir." : "We’re going up now.");
                    break;
                case Act.Ask:
                    attempt.Advance(10);
                    if (attempt.AlfAtLanding) Say("ALF", attempt.MeetingSecured ? "Mum’s coming up!" : "At the stair. I am at the stair.");
                    else Say("NEIGHBOUR", attempt.Reunited ? "His mother found him." : "The boy went up with them.");
                    break;
                case Act.Relay:
                    if (attempt.MeetingSecured) Say("ELLIS", "They heard each other.");
                    else if (attempt.AdaAtFoot && attempt.Relay()) Exchange();
                    else Say("ELLIS", "No answering call.");
                    break;
                case Act.Ascend: attempt.Ascend(); break;
                case Act.Guess:
                    Tick(10);
                    if (attempt.Seconds <= 110) Say("ADA", "Who took him? That man under the lamp was watching.");
                    break;
                case Act.Invite:
                    Tick(CrowdDelay);
                    if (attempt.InviteWitness())
                        Say("NEIGHBOUR", "My wife took him. Lead me back to his mother at the entrance.");
                    else
                    {
                        cast.AfterParty(true, true);
                        Say("NEIGHBOUR", "She’s already gone with the line.");
                    }
                    break;
                case Act.Guide:
                    crossingStart = attempt.GuideProgress;
                    Enter(Stage.Crossing);
                    return;
                default: RescueAction(choices[choice].action); break;
            }
            if (stage == Stage.Stair)
            {
                if (selected == Act.Escort && attempt.IvyEscort == Escort.Ellis)
                {
                    Insert(Stage.Sleeve);
                    return;
                }
                Tick(0);
                if (stage != Stage.Stair) return;
                bool helperDue = before < 210 && attempt.Seconds >= 210 && attempt.IvyWaiting;
                if (selected == Act.Coat && attempt.AdaAtFoot) Insert(Stage.Coat);
                else if (selected == Act.Coat) Say("ELLIS", "She’s started up the stair.");
                if (selected == Act.Pace && attempt.IvyWaiting) Insert(Stage.Sleeve);
                if (helperDue)
                {
                    if (stage == Stage.Stair) HelperReply();
                    else helperAfterInsert = true;
                }
            }
            else if (stage == Stage.Deck && speaker == Place.Ada) leftEntrance = attempt.Seconds;
        }

        void Exchange() => Say("ALF    /    ADA", "“Mum? I did wait.”    “I know, love. Stay there.”");
        void SyncCursor()
        {
            bool capture = !paused && Free && Application.isFocused;
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        void Pause(bool value)
        {
            paused = value;
            sound.Pause(value);
            entered = Time.frameCount;
            firstFrame = true;
            SyncCursor();
        }

        void OnApplicationFocus(bool focus)
        {
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            if (probing) return;
#endif
            if (!focus)
            {
                held.Clear();
                if (stage != Stage.Title && stage != Stage.End) Pause(true);
            }
            else SyncCursor();
        }

        void Update()
        {
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            if (probing) return;
#endif
            if (!Application.isFocused || paused || entered == Time.frameCount) return;
            float dt = firstFrame ? 0 : Time.unscaledDeltaTime;
            firstFrame = false;
            Step(dt);
        }

        void Step(float dt)
        {
            if (paused || helperCall) return;
            sound.Update();
            if (Duration > 0)
            {
                ShotSound(elapsed, elapsed+dt);
                elapsed += dt;
                if (stage == Stage.Calling && PauseForHelper(false)) return;
                if (elapsed >= Duration) FinishShot();
                else
                {
                    if (stage == Stage.Crossing)
                    {
                        int delta = crossingStart + (int)(elapsed * 5) - attempt.GuideProgress;
                        if (delta > 0) attempt.GuideFor(delta);
                        if (attempt.Resolved) { Enter(Stage.Sea); return; }
                    }
                    else if (stage == Stage.Assisting)
                    {
                        int delta = crossingStart + (int)(elapsed * 5) - attempt.IvyProgress;
                        if (delta > 0) attempt.AssistFor(delta);
                        if (attempt.Resolved) { Enter(Stage.Sea); return; }
                    }
                    else if (stage == Stage.Calling)
                    {
                        int delta = (int)(elapsed * 8) - attempt.CallProgress;
                        if (delta > 0) attempt.CallFor(DoorIndex, delta);
                        if (attempt.OnDeck) { Enter(Stage.Deck); return; }
                        RefreshStair();
                    }
                    Pose(elapsed / Duration);
                }
                return;
            }
            if (!Free) return;
            if (!WalkTime(dt)) return;
            var previous = walker.Position;
            walker.Step(Mathf.Min(dt, .1f), 1);
            stride += Vector3.Distance(walker.Position, previous);
            if (stride >= 1.48f) { sound.Play(TitanicSound.Sound.Step); stride = 0; }
            if (stage == Stage.Deck) WalkDeck(previous);
        }

        bool WalkTime(float dt)
        {
            replyTime -= dt;
            if (stage != Stage.Room)
            {
                fraction += dt;
                int whole = (int)fraction;
                fraction -= whole;
                var current = stage;
                if (whole > 0) Tick(whole);
                if (stage != current) return false;
            }
            return true;
        }

        void InputEvent(Event e)
        {
            if (e.type == EventType.KeyUp) held.Remove(e.keyCode);
            if (e.type != EventType.KeyDown || e.alt || e.control || e.keyCode == KeyCode.None) return;
            if (held.Add(e.keyCode) && entered != Time.frameCount) Command(e.keyCode);
            e.Use();
        }

        void Command(KeyCode key)
        {
            bool ok = key == KeyCode.Return || key == KeyCode.KeypadEnter;
            bool back = key == KeyCode.Escape;
            if (key == KeyCode.F3) { still = !still; return; }
            if (key == KeyCode.M) { muted = !muted; sound.Mute(muted); return; }
            if (key == KeyCode.F2) { large = !large; return; }
            if (paused)
            {
                if (back || key == KeyCode.P) Pause(false);
                else if (key == KeyCode.Q) Application.Quit();
                return;
            }
            if (key == KeyCode.P || back && (Free || Duration > 0))
            {
                Pause(true);
                return;
            }
            if (Duration > 0)
            {
                if (stage == Stage.Letter && ok) FinishShot();
                else if (stage == Stage.Calling && helperCall && (ok || key == KeyCode.Space))
                {
                    helperCall = false;
                    if (key == KeyCode.Space) FinishShot();
                }
                else if (key == KeyCode.Space)
                {
                    if (stage != Stage.Calling || !PauseForHelper(true)) FinishShot();
                }
                else if (stage == Stage.Calling && key == KeyCode.E)
                {
                    helperCall = false;
                    attempt.InterruptCall();
                    Enter(Stage.Stair);
                    Say("ELLIS", "No reply yet. I’ll have to start that call again.");
                }
                else if (stage == Stage.Assisting && key == KeyCode.E)
                {
                    Enter(Stage.Deck);
                    Control(IvyApproach, 7);
                    walker.Face(rescues.Bell + Vector3.up * 1.24f - eye.transform.position);
                    Say("IVY", "I’ll rest here. Come back for me.");
                    if (attempt.Seconds >= TitanicAttempt.CrewCall && attempt.Seconds < TitanicAttempt.GeorgeDeadline
                        && attempt.Order == Relief.None) Say("OFFICER", "Bring Reed from the rail. I need a rower!");
                }
                else if (stage == Stage.Crossing && key == KeyCode.E)
                {
                    cast.Deck(attempt.GuideProgress / 30f, false, -1);
                    Enter(Stage.Deck);
                    Control(AdaPosition + new Vector3(-.6f,0,-1.8f), 7);
                    Say("ADA", "I’ll wait here.");
                }
                return;
            }
            switch (stage)
            {
                case Stage.Title:
                    if (ok) Enter(Stage.Opening);
                    else if (key == KeyCode.L && store.Accepted != null) Enter(Stage.Recorded);
                    else if (key == KeyCode.Q || back) Application.Quit();
                    break;
                case Stage.Stair:
                case Stage.Deck:
                    if (key == KeyCode.E) Offer(Nearby());
                    else if (key == KeyCode.T || key == KeyCode.Y)
                    {
                        sound.Stop();
                        Tick(key == KeyCode.T ? 10 : 30);
                        if (stage == Stage.Deck && walker.Position.z < 1) leftEntrance = attempt.Seconds;
                    }
                    break;
                case Stage.Offer:
                    if (back) Enter(attempt.OnDeck ? Stage.Deck : Stage.Stair);
                    else if (ok) Confirm();
                    else if (key == KeyCode.DownArrow || key == KeyCode.S) choice = (choice + 1) % choices.Count;
                    else if (key == KeyCode.UpArrow || key == KeyCode.W) choice = (choice + choices.Count - 1) % choices.Count;
                    break;
                case Stage.Room:
                    if (key == KeyCode.E)
                    {
                        talkingTo = cast.Speaker(eye.transform);
                        if (talkingTo != null) Enter(Stage.Talk);
                    }
                    else if (key == KeyCode.R) Enter(Stage.Account);
                    break;
                case Stage.Talk:
                    if (back || ok || key == KeyCode.E) Enter(Stage.Room);
                    break;
                case Stage.Account:
                    if (back) Enter(Stage.Room);
                    else if (ok && attempt.CanAccept)
                    {
                        if (store.Accepted != null) Enter(Stage.End);
                        else if (store.Accept(attempt)) Enter(Stage.Letter);
                        else saveFailed = true;
                    }
                    else if (key == KeyCode.R) { beforeRetry = stage; Enter(Stage.Retry); }
                    break;
                case Stage.Retry:
                    if (back) Enter(beforeRetry);
                    else if (ok) ResetNight();
                    break;
                case Stage.Recorded:
                    if (back) Enter(Stage.Title);
                    else if (ok) Enter(Stage.Letter);
                    break;
                case Stage.End:
                    if (key == KeyCode.L && store.Accepted != null) Enter(Stage.Recorded);
                    else if (key == KeyCode.Q || back) Application.Quit();
                    else if (key == KeyCode.R) ResetNight();
                    break;
            }
        }

        void ClearNight()
        {
            fraction = 0;
            stride = replyTime = 0;
            reply = previousReply = null;
            crossingStart = leftEntrance = 0;
            saveFailed = helperAfterInsert = helperCall = reliefAtEntrance = reliefWaiting = witnessWaiting = false;
            attempt = new TitanicAttempt();
        }

        void ResetNight()
        {
            ClearNight();
            Enter(Stage.Stair);
        }
    }
}
