using System;
using System.Collections.Generic;
using Neverwas.Simulation;

namespace Neverwas
{
    // A topic opens a free preview. Only the explicit acceptance issues an intent.
    public sealed partial class StoryUI
    {
        public Action<Intent> Commit;
        public float Scale = 1f;
        public bool Contrast;
        public bool Open => page != Page.Closed;

        enum Page { Closed, Topics, Preview, Reply }
        struct Topic
        {
            public Intent Action;
            public string Label, Promise;
        }

        readonly List<Topic> topics = new List<Topic>(5);
        Page page;
        Target subject;
        Topic offer;
        int selected;
        string passage, context;

        public void Reset()
        {
            topics.Clear();
            page = Page.Closed;
            selected = 0;
            subject = Target.None;
            passage = context = "";
            offer = default;
        }

        public void Back()
        {
            if (page == Page.Preview)
            {
                selected = topics.FindIndex(topic => topic.Action == offer.Action);
                page = Page.Topics;
            }
            else Reset();
        }

        public void Interact(Target target, Day day)
        {
            if (Open || target == Target.None) return;
            Reset();
            subject = target;
            page = Page.Topics;
            if (day.Ended) passage = Afterwards(day);
            else Describe(day);
        }

        void Add(Intent action, string label, string promise)
        {
            topics.Add(new Topic { Action = action, Label = label, Promise = promise });
        }

        void Choose(int row, Day day)
        {
            if (page == Page.Topics && row >= 0 && row < topics.Count)
            {
                offer = topics[row];
                if (offer.Action == Intent.Warn || offer.Action == Intent.Bind)
                    offer.Promise += " Once Nell commits to leaving, she won’t turn back.";
                if (offer.Action == Intent.Request || offer.Action == Intent.Show || offer.Action == Intent.Inspect || offer.Action == Intent.Stage)
                    offer.Promise += " Once Will gives up the fare for Joan, the choice stands.";
                selected = 0;
                page = Page.Preview;
                return;
            }

            if (page != Page.Preview || row != 0)
            {
                Back();
                return;
            }

            // Preserve the reply if the speaker moves during the exchange, but
            // require a new sightline to start another conversation.
            page = Page.Reply;
            selected = 0;
            context = "";
            int before = day.Seconds;
            Commit?.Invoke(offer.Action);
            if (day.Ended) Reset();
            else if (Open)
                passage = before == day.Seconds ? "Nothing has changed." : Response(day, offer.Action);
        }

        static string Name(Target target)
        {
            switch (target)
            {
                case Target.Nell: return "Nell";
                case Target.Will: return "Will";
                case Target.Joan: return "Joan";
                case Target.Shirts: return "Mended shirts";
                case Target.Tie: return "Scorched tie";
                case Target.Freight: return "Paid load";
                case Target.Cover: return "Yard cover";
                case Target.Tally: return "Cart tally";
                case Target.Seat: return "Bench by the rail";
                case Target.Box: return "Nell’s box";
                case Target.Gate: return "Split gate";
                case Target.Water: return "River stair";
                default: return "";
            }
        }

        static string Prompt(Target target)
        {
            if (target == Target.Nell || target == Target.Joan || target == Target.Will)
                return "Speak to " + Name(target);
            return (target == Target.Tally ? "Read   ·   " : "Look   ·   ") + Name(target);
        }

        void Describe(Day d)
        {
            switch (subject)
            {
                case Target.Nell:
                    Nell(d);
                    break;
                case Target.Will:
                    Will(d);
                    break;
                case Target.Joan:
                    passage = d.B && d.Seconds >= Day.MeetingAt
                        ? "“I’ll have the stick across my knees. Tell Will to tie the seat down well.”"
                        : d.Seconds < Day.MeetingEnds
                            ? "Joan hooks her stick on the rail. “Will promised me a place to sit by the hoist. I asked him for more than that.”"
                            : d.Seconds < Day.JoanArrives
                                ? "“Go on ahead, Kit. Leave me the rail. I can make it to the bench.”"
                                : "“The rail got me here. What holds me up in that press?” Joan rubs her bad leg.";
                    Add(Intent.Talk, "The road inland", "“How far can you go, Joan?”");
                    if (!d.B) Add(Intent.Arm, "Offer an arm", "“Lean on me. We’ll go together.”");
                    break;
                case Target.Shirts:
                    passage = d.Bound
                        ? (d.NellGone ? "The bench is bare. Only scraps of cloth remain." : "A tight loop holds the linen in one shoulder sling.")
                        : "Ash flecks the white linen. A patch here, a new collar there. Nell’s bandaged hand has left a faint red line on the loose ends of the sheet.";
                    if (d.CanCommit(Intent.Bind)) Add(Intent.Bind, "Offer to bind the sheet", "Gather every shirt into a sling Nell can shoulder. She can carry one load. If she leaves with these, her own box stays behind.");
                    NellTime(d);
                    break;
                case Target.Tie:
                    passage = "A strip of cloth hangs from the post. Two neat cuts at one end. The other is still warm and black at the edge. Deep wheel ruts lead up to the hoist.";
                    if (d.CanCommit(Intent.Take)) Add(Intent.Take, "Take the loose tie", "Slip the strip free of the post and carry it with you.");
                    break;
                case Target.Freight:
                    passage = d.Staged
                        ? "The bundles sit high and dry on the sill. The owner is expecting them inland."
                        : "A full bed of bundles, every tie cut twice. Will lets you move these to the dry sill while he’s away. He keeps the reins himself.";
                    if (d.CanCommit(Intent.Stage)) Add(Intent.Stage, "Move the freight", "Shift the whole load onto the dry sill. Will still answers for it. If he takes a passenger instead, he’ll lose the fare.");
                    CartTime(d);
                    break;
                case Target.Cover:
                    passage = d.Seconds < Day.InspectionAt
                        ? "Old patches on the cover facing the river. A little loose ash brushes straight off."
                        : "Light shows through fresh holes. A spark takes hold at the hem, bright as a pinhead. The river wind is driving it inland.";
                    break;
                case Target.Tally:
                    passage = "“This morning’s load. Two cuts to every tie.”\n\nA sketch beside the words shows two short strokes in the edge of a strip of linen.";
                    break;
                case Target.Seat:
                    passage = "The rail runs from the brick arch to the hoist. A matching seat at either end, both worn smooth. The wood is nicked where a stick has hung.";
                    break;
                case Target.Box:
                    passage = "The little box Nell brought from home. Two carved birds on the lid, their wings worn flat where she rests her hand.";
                    break;
                case Target.Gate:
                    passage = "Wide enough for one person. The hanging shears mark the workshop on one side, the hoist marks the cart yard on the other.";
                    break;
                case Target.Water:
                    passage = "Smoke skims the water below the twin posts. The steps disappear into the crush. Wheel ruts climb to the hoist. The quay runs back to the hanging shears.";
                    break;
            }
        }

        void NellTime(Day d)
        {
            if (!d.NellGone) context = d.Seconds >= Day.NellDeparture
                ? "The walkers have passed."
                : "Walkers due about 08:10:30   ·   Nell needs a minute to get ready.";
        }

        void CartTime(Day d)
        {
            if (!d.CartGone) context = d.Seconds >= Day.CartDeparture
                ? "The inland lane has closed to carts."
                : "Last cart through about 08:08   ·   Will needs 90 seconds to seat a passenger.";
        }

        void Nell(Day d)
        {
            NellTime(d);
            passage = d.A ? "Your sister tests the sling. “I can manage with one hand now. Listen for the walkers.”"
                : d.Seconds > Day.NellCutoff ? "“I can’t catch them with this now.” Nell looks up the lane."
                : d.Bound ? "Your sister fingers the loop, then reaches for her box. “What else is worth taking?”"
                : d.Warned ? "“I heard you, Kit.” The knot slips again. “Whose shirt shall I drop?”"
                : "“That’ll rub.” Your sister folds your cuff over the raw seam. She turns back to the shirts. The knot slips from her wrapped hand.";
            Add(Intent.Talk, "The neighbours’ linen", "“Who’s coming for the shirts?”");
            if (d.CanCommit(Intent.Warn)) Add(Intent.Warn, "Warn her about the fire", "“Nell, the fire’s coming. Leave with the walkers.” If she goes, she’ll leave her box.");
            if (d.CanCommit(Intent.Care)) Add(Intent.Care, "Her sore hand", "“Hold still a moment.” Tuck the loose end of her bandage back in.");
        }

        void Will(Day d)
        {
            CartTime(d);
            passage = d.B ? "“Joan can sit at my side. I’ve a brace for the seat.” Will looks back at the goods."
                : d.Seconds > Day.CartCutoff ? "“Too late to get her seated and clear now.” Will watches the lane fill."
                : d.Believes ? CartReply(d)
                : d.Requested ? "“I’ve your word on the load, Kit. But a wisp of ash can blow half a mile.”"
                : "“Joan’s asked for a place. And the man paying me expects his goods inland.” Will counts the bundles twice.";
            Add(Intent.Talk, "The morning load", "“Where did you load up today?”");
            if (d.B) return;
            if (d.CanCommit(Intent.Request)) Add(Intent.Request, "Ask about a ride for Joan", "“Give Joan a ride. I’ll answer to the owner.” You give your word now. If Will leaves the goods, he gives up the fare.");
            if (!d.Believes)
            {
                Add(Intent.Mistake, "The falling ash", "“Ash here means the fire is under us.”");
                if (d.CanCommit(Intent.Show)) Add(Intent.Show, "Show the scorched tie", "“Found this by the stair. Do you know the mark?” If Will leaves with Joan, he loses the fare.");
                if (d.CanCommit(Intent.Inspect)) Add(Intent.Inspect, "The yard cover", "“Come round to the river side with me.” Inspect the cover together. If Will leaves with Joan, he loses the fare.");
            }
        }

        static string CartReply(Day d)
        {
            if (d.B)
                return d.Seconds >= Day.WillLeavesYard && d.Seconds < Day.WillReturns
                    ? "Across the rail, Will sees the empty bed. He nods once and points to the brace."
                    : "Will reaches for the brace. “There goes my fare. Tell Joan I’ll have her beside me.”";
            if (d.Seconds > Day.CartCutoff) return "“I can’t get her seated and clear in time.”";
            if (!d.Believes) return "“I’ll hold you to that. Ash can blow half a mile.”";
            if (!d.Staged) return "“I see it, Kit. But where would she sit?”";
            return "“Who’ll tell him where his goods went?”";
        }

        string Response(Day d, Intent action)
        {
            switch (action)
            {
                case Intent.Talk:
                    if (subject == Target.Nell)
                        return "“The very people who’ll need them tonight. Follow the eaves to the arch, then the rail to the hoist. You’ll see them going by.”";
                    if (subject == Target.Joan)
                        return "“As far as the cart. I can’t keep pace beyond it. Will knows. He said he’d keep the bench by the hoist clear for me.”";
                    return "“Down by the two posts. Follow the ruts from the hoist. I cut every tie myself at dawn.”";
                case Intent.Care: return "She flexes her fingers. “You used to bring me every cut and scrape. Now look at us.”";
                case Intent.Arm: return "Joan points past the end of the rail. “And when the crowd takes you?”";
                case Intent.Warn:
                case Intent.Bind:
                    if (d.A) return "Nell sets the box down. “Let it burn.” She slips her good arm through the loop.";
                    if (d.Seconds > Day.NellCutoff) return "Nell looks down the lane. “I can’t catch them with this now.”";
                    return d.Bound ? "“Good. There’s time for my box, then.”"
                        : "“I hear you, Kit. And whose shirt shall I drop?” She tries the knot again.";
                case Intent.Take: return "You put the strip in your pocket. A little soot comes off on your fingers.";
                case Intent.Show: return "“My cuts. That was whole at dawn.”\n\n" + CartReply(d);
                case Intent.Inspect: return "“Through the cover, here!” Will pinches out a spark.\n\n" + CartReply(d);
                case Intent.Request: return CartReply(d);
                case Intent.Stage: return d.B ? CartReply(d)
                    : "The bundles stand on the dry sill. The cart bed is clear. The reins are still Will’s.";
                case Intent.Mistake: return "Will shakes his head. “It comes on the wind.”";
                default: return "";
            }
        }

        string Afterwards(Day d)
        {
            switch (subject)
            {
                case Target.Nell: return "“That’ll rub.” Nell folds your cuff down once more. “Your knot held.” She counts the shirts, then reaches for the box she left behind.";
                case Target.Joan: return "Joan hooks her stick on the rim of the cart. “My leg’s asleep. I think I’ll let it be a while.”";
                case Target.Will: return "Will taps the empty bed twice. “You’ll stand with me when he asks?”";
                case Target.Box: return "Two birds under a film of ash. The box stayed behind.";
                case Target.Shirts: return d.A ? "The loop holds. Nell still has every shirt." : d.Bound
                    ? "The sling is still here beside the box." : "A corner of the loose sheet catches at the door.";
                case Target.Freight: return d.Staged ? "The owner’s goods are still on the sill." : "The cart is wedged in, still carrying the load.";
                case Target.Seat: return "The rail ends here. Somewhere in the smoke a wheel turns.";
                default: return "Smoke drifts between the roofs. The sound of feet is fading.";
            }
        }
    }
}
