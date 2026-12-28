#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Neverwas.Simulation;
using UnityEngine;

namespace Neverwas
{
    public sealed partial class TitanicController
    {
        void Until(int target)
        {
            Require(attempt.Seconds <= target, "late for " + target);
            if (attempt.Seconds < target) Step(target - attempt.Seconds);
        }

        void Watch(bool skip)
        {
            if (skip) Command(KeyCode.Space);
            else
            {
                var shot = stage;
                for (int frame = 0; frame < 650 && stage == shot; frame++) Step(.1f);
                Require(stage != shot, "shot returns " + shot);
            }
        }

        void AtDoor(int door, bool interrupt, bool skip)
        {
            var target = TitanicRescueView.Door(door);
            var place = door == 0 ? Place.First : Place.Second;
            Walk(new Vector3(target.x,0,-1.4f));
            Look(target);
            Choose(place);
            Require(stage == Stage.Calling && attempt.EllisDoor == door, "reserved door " + door);
            int start = attempt.Seconds;
            if (interrupt)
            {
                Step(11f/8);
                Command(KeyCode.E);
                Require(!attempt.Answered(door) && attempt.EllisDoor == -1 && attempt.Seconds == start+11, "break knock");
                Choose(place);
            }
            Watch(skip);
            Require(attempt.Answered(door) && attempt.Seconds == start + (interrupt ? 71 : 60), "real reply " + door);
        }

        void DoorWalk(bool reverse)
        {
            var linen = new Vector3(TitanicRescueView.Linen.x,0,-1.4f);
            var foot = new Vector3(TitanicStair.Foot.x,0,-1.4f);
            float hg = Walk(foot, linen);
            if (!reverse)
            {
                Look(rescues.Reed);
                Choose(Place.George);
            }
            float gp = Walk(new Vector3(-8.6f,0,-1.4f));
            AtDoor(reverse ? 1 : 0, false, false);
            AtDoor(reverse ? 0 : 1, !reverse, true);
            if (reverse) Walk(new Vector3(-10.13f,0,-1.4f));
            float pg = Walk(linen);
            if (reverse)
            {
                Look(rescues.Reed);
                Choose(Place.George);
            }
            float gh = Walk(foot, TitanicStair.Foot);
            Require(attempt.EscortRequested && attempt.GeorgeDispatch >= 0, "dispatch");
            Debug.Log($"M3 passage reverse={reverse} H-G={hg:F2} G-P1={gp:F2} P2-G={pg:F2} G-H={gh:F2} dispatch={attempt.GeorgeDispatch}");
        }

        void StartRescue(bool reunion, bool help, bool doors, bool reverse)
        {
            Require(stage == Stage.Stair && attempt.Seconds == 0 && !attempt.Answered(0) && !attempt.Answered(1)
                && !attempt.EscortRequested && attempt.Order == Relief.None && attempt.IvyProgress == 0, "clean night");
            if (doors) DoorWalk(reverse);
            if (reunion)
            {
                Look(TitanicStair.Ada);
                Choose(Place.Foot);
                Flight(false,true);
                Flight(true,true);
                Look(TitanicStair.Alf);
                Choose(Place.Landing);
                if (help && !doors)
                {
                    Flight(true,false);
                    Flight(false,false);
                }
            }
            if (help && !doors)
            {
                // The two meet by the linen until 30. A later offer can be made at H.
                if (attempt.Seconds < 30) Walk(new Vector3(-1.65f,0,-1.4f), new Vector3(-4.75f,0,-1.4f));
                Look(rescues.Bell);
                int start = attempt.Seconds;
                Choose(Place.Ivy);
                Require(stage == Stage.Sleeve, "Ivy takes the offered arm");
                Watch(reverse);
                Debug.Log($"M3 personal reunion={reunion} stair commitment={start+10}");
            }
            else
            {
                if (!reunion) { Flight(false,true); Flight(true,true); }
                Walk(TitanicStair.Exit);
                Choose(Place.Exit);
            }
            Require(stage == Stage.Deck && attempt.Seconds == 0 && attempt.Reunited == reunion &&
                attempt.IvyEscort == (doors ? Escort.George : help ? Escort.Ellis : Escort.None), "deck start");
        }

        void ReachLamp(bool direct, int start, bool skip)
        {
            Until(start);
            if (direct) Choose(Place.Ada);
            else
            {
                Walk(new Vector3(-.8f,0,-2.5f),new Vector3(-.8f,0,8.25f));
                Look(TitanicCast.Husband);
                Choose(Place.Husband);
                Walk(new Vector3(-.8f,0,.88f));
                Require(stage == Stage.Offer && attempt.WitnessHere, "report at X");
                Command(KeyCode.Return);
            }
            Watch(skip);
            Require(stage == Stage.Receiving && attempt.Seconds == start + (direct ? 30 : 60), "Ada receipt");
            Watch(skip);
        }

        void CrossSeat(int start, bool interrupt, bool skip)
        {
            float lx = Walk(new Vector3(-.75f,0,0));
            float xs = Walk(new Vector3(-.75f,0,-2.5f));
            Until(start);
            Look(rescues.Bell);
            Choose(Place.Ivy);
            Require(stage == Stage.Assisting, "offered left arm");
            if (interrupt)
            {
                Step(6.25f);
                Command(KeyCode.E);
                Require(stage == Stage.Deck && attempt.IvyProgress == 31, "Ivy waits beyond X");
                Step(1);
                Choose(Place.Ivy);
            }
            Watch(skip);
            Require(stage == Stage.IvyReceived && attempt.Seconds == start + (interrupt ? 61 : 60), "Ivy receipt");
            Debug.Log($"M3 seat L-X={lx:F2} X-S={xs:F2} start={start} interrupted={interrupt} received={attempt.Seconds} boarded={attempt.IvyBoarded}");
        }

        void CoverRail(int start, bool personal)
        {
            Until(start);
            Look(TitanicRescueView.Officer);
            Choose(Place.Officer, personal ? 1 : 0);
            Require(attempt.OrderAt == start + 20 && !attempt.GeorgeBoarded, "no remote relief");
            float lx = Walk(new Vector3(-.75f,0,0));
            float xq = Walk(new Vector3(-.75f,0,-2.5f),new Vector3(1.45f,0,-2.5f));
            Look(TitanicRescueView.Queue);
            Choose(Place.Queue);
            Require(attempt.GeorgeDeparture == start+60 && attempt.GeorgeRelief == (personal ? Relief.Ellis : Relief.Steward),
                "covered post");
            Require(personal == attempt.Resolved, "personal relief ends duties");
            if (!personal)
            {
                Step(19);
                Require(!attempt.GeorgeBoarded, "needs final order");
                Step(1);
            }
            Require(attempt.GeorgeBoarded == (start <= 220), "George receipt");
            Debug.Log($"M3 rail L-X={lx:F2} X-Q={xq:F2} start={start} personal={personal} arrival={attempt.GeorgeDeparture+20} boarded={attempt.GeorgeBoarded}");
        }

        void CheckRoom(int mask, bool skip)
        {
            if (stage == Stage.RailResult) Watch(skip);
            if (!attempt.Resolved) Until(360);
            Require(stage == Stage.Sea, "one sinking");
            Watch(skip);
            Watch(skip);
            Require(stage == Stage.Room && body.enabled && attempt.Resolved, "untimed room");
            Require(room.Find("Passenger").gameObject.activeInHierarchy == ((mask & 2) == 0) &&
                room.Find("Steward").gameObject.activeInHierarchy == ((mask & 4) == 0), "witness substitution");
            foreach (var (name, flag) in new[] { ("Alf Finch",0), ("Ada Finch",1), ("Ivy Bell",2), ("George Reed",4) })
            {
                var person = room.Find(name);
                bool alive = flag == 0 || (flag & mask) != 0;
                Require(person.gameObject.activeInHierarchy == alive, "identity " + name);
                if (!alive) continue;
                if (mask == 4 && flag == 4)
                    Walk(new Vector3(1.85f,0,-1.55f),new Vector3(1.85f,0,.25f));
                walker.Face(person.TransformPoint(0,1.39f,0) - eye.transform.position);
                Command(KeyCode.E);
                Require(stage == Stage.Talk && talkingTo == name, "talk to " + name);
                if (stage == Stage.Talk) Command(KeyCode.Escape);
            }
            if (mask == 4) Walk(new Vector3(1.85f,0,-1.55f),new Vector3(0,0,-1.55f));
            Command(KeyCode.R);
            Require(stage == Stage.Account && attempt.CanAccept == (mask != 0) &&
                (mask == 0 ? Decision == "" : Decision.Contains(store.Accepted == null ? "Continue" : "End replay")), "decision");
            var losses = new[] { "Ada Finch, Ivy Bell and George Reed", "Ivy Bell and George Reed", "Ada Finch and George Reed",
                "George Reed", "Ada Finch and Ivy Bell", "Ivy Bell", "Ada Finch" };
            Require(Account.Contains(mask == 7 ? "All five of us survived" : losses[mask] + " died"), "named deaths");
            foreach (string name in new[] { "Alf Finch", "Ellis Ward", "Ada Finch", "Ivy Bell", "George Reed" })
                Require(Account.Contains(name), "account " + name);
            if (mask == 0)
            {
                Command(KeyCode.Return);
                Require(stage == Stage.Account && store.Accepted == null, "no acceptance on loss");
            }
        }

        void RetryAccount()
        {
            Command(KeyCode.R);
            Command(KeyCode.Return);
            Require(stage == Stage.Stair && Nearby() == Place.Foot, "retry at H");
        }

        IEnumerator RescueMatrix()
        {
            Command(KeyCode.F2);
            // No introduction, first opportunity for each adult, then both stair successes and no aid.
            StartRescue(false,false,false,false);
            ReachLamp(false,0,true);
            Require(attempt.AdaBoarded && attempt.Seconds == 60, "first rescue without help below");
            CrossSeat(135,false,true);
            Watch(true);
            CoverRail(195,false);
            CheckRoom(7,true);
            RetryAccount();
            StartRescue(true,true,false,false);
            CheckRoom(0,false);
            RetryAccount();
            StartRescue(true,true,true,true);
            ReachLamp(true,79,false);
            CrossSeat(149,true,false);
            Watch(false);
            CoverRail(219,true);
            Require(stage == Stage.RailResult, "ordered aboard after personal handover");
            yield return Capture("order");
            CheckRoom(7,false);
            RetryAccount();
            // Ivy alone, one second either side of the last successful start.
            foreach (int start in new[] { 149, 150, 151 })
            {
                StartRescue(false,false,false,false);
                Until(134);
                Look(TitanicRescueView.Seat);
                Require(Nearby() == Place.Seat && !attempt.IvyHere, "still waiting below");
                Until(135);
                Require(Nearby() == Place.Ivy && attempt.IvyHere, "late seat arrival");
                Until(start);
                Choose(Place.Ivy);
                Watch(start == 150);
                Require(attempt.Seconds == start + 60, "only Ivy " + start);
                Watch(true);
                CheckRoom(start <= 150 ? 2 : 0,true);
                Debug.Log($"M3 only Ivy start={start} boarded={attempt.IvyBoarded}");
                RetryAccount();
            }
            // Signal first, then cover both doors instead of leaving early with Ivy.
            Choose(Place.Foot);
            Flight(false,true);
            Flight(true,true);
            Look(TitanicStair.Alf);
            Choose(Place.Landing);
            Flight(true,false);
            Flight(false,false);
            DoorWalk(false);
            Look(TitanicRescueView.Door(0));
            yield return Capture("passage");
            Until(480);
            Require(attempt.Reunited && attempt.IvyEscort == Escort.George, "signal before doors");
            ReachLamp(true,0,false);
            CrossSeat(50,false,true);
            Watch(true);
            CoverRail(180,false);
            CheckRoom(7,true);
            RetryAccount();
            for (int retry = 0; retry < 10; retry++)
            {
                StartRescue(true,false,false,false);
                bool saved = retry % 2 == 0;
                ReachLamp(true,saved ? 80 : 81,true);
                CheckRoom(saved ? 1 : 0,true);
                RetryAccount();
                Debug.Log($"M3 retry={retry+1} saved={saved} failures={failures}");
            }
            var letters = new HashSet<string>();
            int eligible = 0;
            foreach (bool skip in new[]{false,true})
            for (int stairsMask = 0; stairsMask < 4; stairsMask++)
            for (int mask = 0; mask < 8; mask++)
            {
                bool reunited = (stairsMask & 1) != 0, help = (stairsMask & 2) != 0;

                bool doors = help && (mask & 2) != 0;
                StartRescue(reunited,help,doors,(mask & 1) != 0);
                if (!skip && stairsMask == 2 && mask == 2)
                {
                    Look(rescues.Bell);
                    yield return Capture("early-ivy");
                    Look(Vector3.zero);
                }
                ReachLamp(reunited,(reunited ? 80 : 50) + ((mask & 1) == 0 ? 1 : 0),skip);
                CrossSeat((mask & 2) != 0 ? 150 : 151,false,skip);
                if (!skip && stairsMask == 0 && mask <= 3)
                {
                    Step(1.8f);
                    yield return Capture("ivy-" + mask);
                }
                Watch(skip);
                CoverRail((mask & 4) != 0 ? 220 : 221, (stairsMask & 1) != 0);
                if (stage == Stage.RailResult && stairsMask == 1 && mask == 0) yield return Capture("missed-order");
                CheckRoom(mask,skip);
                if (stairsMask == 0)
                {
                    Command(KeyCode.Escape);
                    Look(Vector3.zero);
                    if (!skip) yield return Capture("room-" + mask);
                    Command(KeyCode.R);
                    if (!skip && mask == 0) yield return Capture("account");
                    if (mask != 0)
                    {
                        Command(KeyCode.Return);
                        Require(stage == Stage.Letter && (skip ? letters.Contains(Letter) : letters.Add(Letter)) && Letter.Length > 0 &&
                            Letter.Contains((mask & 1) != 0 ? "Ada steadies" : "Ellis steadies") &&
                            Letter.Contains((mask & 2) != 0 ? "Ivy says" : "Alf shows") &&
                            Letter.Contains("George signs") == ((mask & 4) != 0), "matching letter");
                        if (!skip)
                        {
                            Step(19);
                            Require(room.Find("Ada Finch").gameObject.activeInHierarchy == ((mask & 1) != 0)
                                && room.Find("Ivy Bell").gameObject.activeInHierarchy == ((mask & 2) != 0)
                                && room.Find("George Reed").gameObject.activeInHierarchy == ((mask & 4) != 0), "letter identity");
                            yield return Capture("letter-" + mask);
                            Step(18);
                            if (mask == 7) yield return Capture("signed");
                        }
                        Watch(skip);
                        Require(stage == Stage.End && !room.Find("Ellis offers his hands").gameObject.activeInHierarchy
                            && !room.Find("Letter home").gameObject.activeInHierarchy, "letter end");
                        if (mask == 7) yield return Capture("end-" + skip);
                        Command(KeyCode.R);
                        store = new TitanicStore(Path.Combine(Application.temporaryCachePath, Guid.NewGuid().ToString("N")));
                    }
                    else RetryAccount();
                }
                else RetryAccount();
                if (mask > 0) eligible++;
                Debug.Log($"M3 comparison stairs={stairsMask} survivors={mask} skip={skip} failures={failures}");
                yield return null;
            }
            Require(eligible == 56 && letters.Count == 7, "matrix totals");
        }

        IEnumerator CheckProfile(string path, string pass)
        {
            yield return null;
            store = new TitanicStore(path);
            string record = Path.Combine(path, "titanic.v1");
            Require(new ProfileStore(path).Accepted == "Nell", "London retained");
            if (pass == "first")
            {
                Require(store.Accepted == null && !File.Exists(record) && !Directory.Exists(record), "fresh profile");
                if (failures == 0)
                {
                    Command(KeyCode.Return);
                    Watch(true);
                    StartRescue(true,false,false,false);
                    ReachLamp(true,80,true);
                    CheckRoom(1,true);
                    var frozen = Account;
                    Directory.CreateDirectory(record);
                    Command(KeyCode.Return);
                    Require(stage == Stage.Account && saveFailed && Account == frozen && store.Accepted == null, "safe write failure");
                    Directory.Delete(record);
                    Command(KeyCode.Return);
                    Require(stage == Stage.Letter && store.Accepted?.Ada == true, "saved on retry");
                    Command(KeyCode.Space);
                }
            }
            else if (pass == "replay")
            {
                var original = File.ReadAllText(record);
                Command(KeyCode.Return);
                Watch(false);
                StartRescue(false,true,true,false);
                Walk(new Vector3(-.75f,0,-2.5f));
                Look(rescues.Bell);
                Choose(Place.Ivy);
                Watch(true);
                Watch(true);
                CoverRail(180,false);
                CheckRoom(6,true);
                Command(KeyCode.Return);
                Require(stage == Stage.End && File.ReadAllText(record) == original, "opposite replay preserves original");
                Command(KeyCode.L);
                Command(KeyCode.Return);
                Step(36);
                Require(room.Find("Ada Finch").gameObject.activeInHierarchy &&
                    !room.Find("George Reed").gameObject.activeInHierarchy &&
                    !room.Find("Ivy Bell").gameObject.activeInHierarchy, "same process saved letter");
                Command(KeyCode.Space);
                Command(KeyCode.L);
                Command(KeyCode.Escape);
                Require(stage == Stage.Title, "back to title");
                Command(KeyCode.Return);
                Watch(true);
                Require(stage == Stage.Stair && Nearby() == Place.Foot && attempt.Seconds == 0 &&
                    !attempt.OnDeck && !attempt.Answered(0) && !attempt.EscortRequested && store.Accepted.Ada,
                    "title replay starts afresh");
            }
            else
            {
                Command(KeyCode.L);
                Require(stage == Stage.Recorded && store.Accepted?.Ada == true && !store.Accepted.Ivy && !store.Accepted.George,
                    "reopened Ada alone");
                Command(KeyCode.Return);
                Require(stage == Stage.Letter && Letter.Contains("Ada steadies"), "original letter");
                Step(37);
                Require(room.Find("Ada Finch").gameObject.activeInHierarchy &&
                    !room.Find("Ivy Bell").gameObject.activeInHierarchy &&
                    !room.Find("George Reed").gameObject.activeInHierarchy, "original letter cast");
            }
            Require(new ProfileStore(path).Accepted == "Nell", "London after " + pass);
            Debug.Log($"M3 profile {pass} failures={failures}");
            Application.Quit(failures == 0 ? 0 : 1);
        }
    }
}
#endif
