using System;

namespace Neverwas.Simulation
{
    /// <summary>A compressed evacuation exercise with fictional passengers and two independent boats.</summary>
    public sealed class EvacuationAttempt
    {
        public const int Count = 150;
        public const int Duration = 75;
        public const int ToBoat = 12;
        public const float WalkSpeed = 1.2f;
        public const int LastHelp = Duration - ToBoat - (Lead + Restart) / Ticks;

        // Milliseconds at walking speed express distances along each folded lane.
        // The first person waits 1.8 m from the doors. The stopped line packs to 90 cm gaps.
        const int Ticks = 1000;
        const int Lead = 1500, PackedGap = 750;
        const int Ramp = 600, Restart = 500, Reaction = 300;
        const int Never = int.MaxValue;

        struct Passenger
        {
            public int side, lane;
            public int start, brake, restart, exit;
            public bool aboard;
        }

        readonly Passenger[] people = new Passenger[Count];
        readonly int[][] order = { new int[Count / 2], new int[Count / 2] };
        readonly int[] boarded = new int[2];
        int now;

        public double Seconds { get; private set; }
        public bool Finished => now == Duration * Ticks;
        public double OpenedAt { get; private set; } = -1;
        public bool Open => OpenedAt >= 0;

        public EvacuationAttempt()
        {
            // Keep the gallery's existing cast distribution and permute names along the line.
            for (int id = 0; id < Count; id++)
            {
                ref var person = ref people[id];
                int path = id < 140 ? id % 4 : 2 * (id % 2);
                person.side = path / 2;
                person.lane = path % 2;
                int slot = id < 140 ? id / 4 : 35 + (id - 140) / 2;
                int rank = slot * 13 % (person.lane == 0 ? 40 : 35);
                person.start = Lead + rank * (person.lane == 0 ? 1125 : 1200);
                person.brake = person.start - (Lead + rank * PackedGap);
                person.restart = Restart + rank * Reaction;
                person.exit = person.side == 0 ? person.start : Never;
                order[person.side][slot + person.lane * 40] = id;
            }
            OrderByArrival(0);
        }

        public bool Help()
        {
            if (Finished || Open) return false;
            OpenedAt = now / (double)Ticks;
            foreach (int id in order[1])
            {
                ref var person = ref people[id];
                person.restart += now;
                // If the release reaches them before they need to brake, they keep walking.
                person.exit = person.start + Math.Max(0, person.restart - person.brake);
            }
            OrderByArrival(1);
            return true;
        }

        void OrderByArrival(int side)
        {
            Array.Sort(order[side], (a, b) =>
            {
                int comparison = people[a].exit.CompareTo(people[b].exit);
                return comparison != 0 ? comparison : a.CompareTo(b);
            });
        }

        public void AdvanceTo(double seconds)
        {
            if (double.IsNaN(seconds) || seconds < Seconds) throw new ArgumentOutOfRangeException(nameof(seconds));
            Seconds = Math.Min(seconds, Duration);
            now = (int)(Seconds * Ticks + 1e-8);
            // Both lanes share one boarding line on each side. Process arrivals through
            // the final tick inclusively before the boat leaves, even on a single jump.
            for (int side = 0; side < 2; side++)
            {
                while (boarded[side] < Capacity(side))
                {
                    ref var next = ref people[order[side][boarded[side]]];
                    if (next.exit > now - ToBoat * Ticks) break;
                    next.aboard = true;
                    boarded[side]++;
                }
            }
        }

        public int Boarded(int side) => boarded[side];
        public int Capacity(int side) => 60;
        public int Side(int id) => people[id].side;
        public int Lane(int id) => people[id].lane;
        public bool Departed(int id) => now >= people[id].exit;
        public bool Saved(int id) => people[id].aboard;
        public double ExitedAt(int id) => Departed(id) ? people[id].exit / (double)Ticks : -1;
        public double BoardedAt(int id) => Saved(id) ? ExitedAt(id) + ToBoat : -1;

        public string Reason(int id)
        {
            if (Saved(id)) return "Aboard";
            if (!Open && Side(id) == 1) return "Door stayed closed";
            if (!Departed(id)) return Finished ? "Still in hall" : "In hall";
            if (people[id].exit > now - ToBoat * Ticks) return "On the stairs";
            return "Boat full";
        }

        // Integral of a linear speed change centred on the given tick. Combining
        // two ramps allows an early release even halfway through braking.
        static double Acceleration(int elapsed, out double speed)
        {
            speed = Math.Min(1, Math.Max(0, .5 + elapsed / (double)Ramp));
            return elapsed >= Ramp / 2 ? elapsed : Ramp * .5 * speed * speed;
        }

        double Walked(int id, out double speed)
        {
            ref var person = ref people[id];
            if (Departed(id))
            {
                speed = 0;
                return person.start;
            }
            if (person.side == 0 || (Open && person.restart <= person.brake))
            {
                speed = 1;
                return now;
            }
            double braking = 1, resuming = 0;
            double lost = person.brake == 0 ? now : Acceleration(now - person.brake, out braking);
            double regained = Open ? Acceleration(now - person.restart, out resuming) : 0;
            speed = 1 - braking + resuming;
            return now - lost + regained;
        }

        public float Travel(int id) => (float)(Walked(id, out _) * WalkSpeed / Ticks);
        public float Remaining(int id) => (float)((people[id].start - Walked(id, out _)) * WalkSpeed / Ticks);
        public float Speed(int id)
        {
            Walked(id, out double speed);
            return (float)(speed * WalkSpeed);
        }

        public string Name(int id) => Names[id];

        static readonly string[] Names =
        {
            "Walter Abbott", "John Ackroyd", "Philip Adams", "Ernest Allen", "Arthur Archer",
            "Gordon Ashton", "Thomas Atwood", "Alfred Bailey", "William Baker", "Harold Banks",
            "Edward Barrett", "Joseph Barry", "Robert Bell", "Hugh Bennett", "Gilbert Birch",
            "Percy Bishop", "Edgar Blake", "Bernard Bolton", "Louis Booth", "Harry Bowman",
            "Leonard Boyd", "Patrick Brady", "Samuel Briggs", "Edmund Brooks", "Charles Brown",
            "James Burns", "Frank Byrne", "Hector Campbell", "Richard Carr", "Walter Carter",
            "Lewis Chandler", "Jack Chapman", "Andrew Clark", "George Clay", "Alvin Cole",
            "Lawrence Collins", "Robert Conway", "Thomas Cook", "Albert Cooper", "Benjamin Cox",
            "Stephen Crane", "Martin Cross", "Henry Dale", "Isaac Davies", "John Dawson",
            "Frederick Dean", "Peter Dixon", "Charles Dunn", "Robert Ellis", "Lionel Evans",
            "David Finch", "Oscar Fisher", "Basil Ford", "Daniel Fox", "Noel Fraser",
            "Albert Freeman", "Geoffrey Gale", "Vincent Gardner", "Oliver Gibson", "Henry Giles",
            "William Gordon", "Charles Graham", "Donald Grant", "Cecil Gray", "Edward Green",
            "Frank Hale", "Roger Hall", "Andrew Hardy", "Philip Harris", "Sidney Hart",
            "Reginald Hayes", "Francis Hill", "Samuel Holt", "James Howard", "David Hughes",
            "Leonard Hunt", "Clifford Jackson", "John James", "Arthur Jenkins", "Louis Jones",
            "Hugh Kelly", "Victor King", "Alfred Knight", "Percy Lane", "Stanley Lee",
            "Laurence Lewis", "Edwin Lloyd", "Thomas Long", "William Lowe", "Robert Marsh",
            "Henry Martin", "Malcolm Mason", "Edward Miles", "Patrick Miller", "Douglas Moore",
            "Francis Morgan", "Charles Morris", "Lewis Nash", "Harold Nelson", "Laurence North",
            "Robert Owen", "Maurice Page", "Frederick Palmer", "John Parker", "Gordon Payne",
            "Roger Perry", "Wilfred Price", "Albert Quinn", "Jasper Reed", "Walter Rhodes",
            "Samuel Rice", "Benjamin Riley", "Dennis Roberts", "Clive Rose", "Frederick Ross",
            "Ian Russell", "Arthur Scott", "Alfred Shaw", "James Simpson", "Edmund Smith",
            "Kenneth Snow", "Graham Spencer", "Leonard Steele", "Philip Stone", "Colin Sutton",
            "Adrian Taylor", "George Thomas", "Daniel Todd", "Patrick Turner", "Howard Vale",
            "Peter Walker", "Geoffrey Wallace", "Thomas Walsh", "Frank Ward", "William Warren",
            "Henry Watson", "Ernest Webb", "Owen West", "George White", "Joseph Wild",
            "Alexander Wilkes", "Alfred Williams", "James Wilson", "Paul Winter", "Robert Wood",
            "Harvey Woods", "Walter Wright", "Gerald Wyatt", "Richard York", "Walter Young"
        };
    }
}
