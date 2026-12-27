using UnityEngine;
using Neverwas.Simulation;

namespace Neverwas
{
    public sealed partial class District : System.IDisposable
    {
        readonly Transform root;
        readonly Transform nell,will,joan;
        public Vector3 Start => V(0,0,-1);
        public float StartYaw => 0;
        public Vector3 After => V(52,0,50.45f);
        public float AfterYaw => 180;

        public District(Transform root)
        {
            this.root=root;
            InitPaint();
            StreetPlan();
            Workshop();
            Yard();
            Rail();
            nell=Person(Target.Nell,0x91412D,0xD59872);
            will=Person(Target.Will,0x34516A,0xB57652);
            joan=Person(Target.Joan,0x9C7534,0xBB825F);
            Flush();
            ScatterAsh();
            swatches.Apply(false,true);
        }

        Transform Person(Target who,int coat,int skin)
        {
            bool man=who==Target.Will;
            bool elder=who==Target.Joan;
            var person=Group(who.ToString(),Vector3.zero);
            Solid(0,.9f,0,.61f,1.8f,.49f,who);
            Round(coat,0,.86f,0,.17f,.48f,.239f,.75f);
            Round(Chalk,0,1.31f,0,.237f,.115f,.105f,.8f);
            Round(Timber,0,.89f,0,.19f,.086f,.19f,.85f);
            Box(Brass,0,.932f,-.16f,.087f,.057f,.02f);
            if(!man)
            {
                Round(coat,0,.14f,0,.35f,.75f,.183f,.88f);
                Block(elder?Teal:Chalk,V(0,.53f,-.23f),V(.35f,.72f,.05f),Quaternion.Euler(10,0,0));
            }
            for(int j=-1;j<=1;j+=2)
            {
                Box(Timber,j*.115f,.063f,-.06f,.155f,.126f,.27f);
                if(man)
                {
                    Round(Timber,j*.115f,.1f,0,.074f,.81f,.11f);
                    Round(Oak,j*.115f,.1f,0,.086f,.41f,.11f);
                }
                var elbow=V(j*.26f,1.03f,-.06f);
                var palm=V(j*.195f,elder?.94f:1.072f,-.315f);
                Beam(coat,V(j*.18f,1.285f,0),elbow,.14f);
                Beam(man?coat:Chalk,elbow,palm,.12f);
                Round(skin,palm.x,palm.y-.052f,palm.z,.061f,.12f,.058f,1.21f);
                if(who==Target.Nell && j==-1) Round(Chalk,palm.x,palm.y-.031f,palm.z,.066f,.081f,.064f,1.24f);
            }
            if(elder)
            {
                Beam(Timber,V(.21f,0,-.34f),V(.21f,.97f,-.34f),.04f);
                Box(Oak,.21f,.96f,-.34f,.25f,.051f,.054f);
                Box(Chalk,.19f,.26f,-.237f,.14f,.09f,.075f);
            }
            Round(skin,0,1.35f,0,.076f,.18f,.075f);
            Round(skin,0,1.425f,-.034f,.066f,.12f,.114f,1.04f);
            Round(skin,0,1.545f,-.034f,.114f,.12f,.099f,1.04f);
            Round(Timber,0,1.465f,.029f,.134f,.21f,.127f,.83f);
            for(int j=-1;j<=1;j+=2)
            {
                Box(Ebony,j*.047f,1.556f,-.14f,.021f,.015f,.015f);
                Box(Timber,j*.05f,1.584f,-.139f,.047f,.009f,.014f,j*7);
                Round(skin,j*.116f,1.502f,-.012f,.024f,.062f,.022f);
            }
            Box(skin,0,1.533f,-.148f,.032f,.057f,.039f);
            Box(0x854836,0,1.481f,-.136f,.062f,.011f,.026f);
            if(man)
            {
                Round(Timber,0,1.385f,-.053f,.054f,.086f,.102f);
                Round(Ebony,0,1.63f,0,.27f,.031f,.278f);
                Round(Timber,0,1.661f,0,.146f,.17f,.118f);
                Round(Oak,0,1.664f,0,.149f,.043f,.143f);
            }
            else
            {
                Round(Chalk,0,1.616f,.013f,.16f,.082f,.14f,1.12f);
                Round(Chalk,0,1.698f,.013f,.14f,.064f,.068f);
                Round(Chalk,0,1.53f,.152f,.088f,.14f,.1f);
            }
            return person;
        }

        static void Show(Transform t,bool active)
        {
            if(t.gameObject.activeSelf!=active) t.gameObject.SetActive(active);
        }

        static void Place(Transform t,Vector3 pos,float yaw=0)
        {
            t.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
        }

        public void Sync(Day d,double fraction=0)
        {
            int t=d.Seconds;
            // Interpolate from the controller's own remainder. Reading a line holds
            // the exact pose and a wait can skip directly over a whole leg.
            float now=t+Mathf.Clamp01((float)fraction);
            bool later=t>=Day.InspectionAt;
            Drift(now,d.Ended);
            Show(tie,!d.HasTie);
            Show(shirts,!d.Bound);
            Show(sling,d.Bound&&!d.NellGone || d.Ended&&d.A);
            Place(shirts,V(-1.26f,0,later?2.77f:1.4f));
            Place(sling,d.Ended&&d.A?V(51.21f,-.86f,46.7f):shirts.position);
            Show(brace,d.B);
            Show(scorch,later);
            Show(jam,t>=Day.CartDeparture);
            Show(cart,!d.CartGone || d.Ended);
            Place(cart,d.Ended&&d.B?V(54,0,48):V(54,0,40.58f));
            Place(load,d.Staged?V(57.8f,.66f,40.38f):V(54,.91f,40.58f));
            Show(nell,d.Ended?d.A:!d.NellGone);
            Show(will,d.Ended?d.B:!d.CartGone);
            Show(joan,d.Ended?d.B:!d.CartGone);
            if(d.Ended)
            {
                Place(nell,V(51,0,46.2f),180);
                Place(will,V(51.97f,0,46.4f),180);
                Place(joan,V(52.52f,0,48.25f),120);
                return;
            }

            float walk=d.A?Mathf.InverseLerp(Day.NellDeparture-6,Day.NellDeparture,now):0;
            var home=V(0,0,later?2.45f:1);
            var outDoor=Vector3.Lerp(home,Vector3.zero,walk*4);
            Place(nell,outDoor+Vector3.left*(12*Mathf.Max(0,walk-.25f)),walk>.25f?90:d.Bound?-15:0);
            if(d.A && t>=Day.NellCutoff) Place(sling,nell.position+V(0,-.22f,-.45f));

            float u=Mathf.InverseLerp(Day.WillLeavesYard,Day.MeetingAt,now)-Mathf.InverseLerp(Day.MeetingEnds,Day.WillReturns,now);
            float v=Mathf.InverseLerp(Day.MeetingEnds,Day.JoanArrives,now);
            bool going=u>0&&u<1;
            bool following=v>0&&v<1;
            Place(will,V(51-62*u,going?Mathf.Abs(Mathf.Sin(now*9))*.036f:0,40),
                going?(t<Day.MeetingAt?90:-90):u==1?140:0);
            Place(joan,V(-12+61*v,following?Mathf.Abs(Mathf.Sin(now*5))*.024f:0,41),
                following?-90:t>=Day.MeetingAt&&v==0?-45:0);
            if(d.B && t>=Day.CartDeparture-11)
            {
                float board=Mathf.InverseLerp(Day.CartDeparture-11,Day.CartDeparture-5,now);
                float travel=Mathf.InverseLerp(Day.CartDeparture-5,Day.CartDeparture,now);
                Place(cart,V(54,0,40.58f+9*travel));
                Place(will,Vector3.Lerp(V(51,0,40),cart.position+V(-1.5f,0,1.6f),board),180);
                Place(joan,Vector3.Lerp(V(49,0,41),cart.position+V(0,.94f,0),board));
            }
        }

        public string Cue(Day d,Vector3 player)
        {
            if(d.Ended)
            {
                if(d.A&&d.B) return "Nell folds your cuff. Joan’s stick taps the cart rim. Will counts the empty places.";
                if(d.A) return "Nell turns down your cuff. “Your knot held.” She looks up at every passing wheel.";
                if(d.B) return "Joan rests against the cart. Your cuff has worked loose. Will taps the empty bed twice.";
                return "Wheels rattle beyond the smoke. Your cuff comes loose. No one reaches for it.";
            }
            int t=d.Seconds;
            bool later=t>=Day.InspectionAt;
            if(t>=Day.SmokeAt) return "A roar rolls up from the river. The air is thick with smoke.";
            if(Vector3.Distance(player,Start)<8)
            {
                if(t>=Day.NellDeparture) return d.NellGone
                    ? "Nell’s footsteps fade among the walkers."
                    : "The walkers pass the door. Nell stays at the bench.";
                if(!d.Warned && !d.Bound && t<22) return "Nell turns your cuff down. “That’ll rub, Kit.” Ash settles on the shirts.";
                return "Nell reckons the walkers pass at 08:10:30. She needs a minute to be ready.";
            }
            if(Vector3.Distance(player,V(-12,0,40))<9)
            {
                if(t>=Day.MeetingEnds) return "The seat is empty. A worn rail runs to another bench beneath the hoist.";
                if(t>=Day.MeetingAt) return d.B
                    ? "Joan  “Did you find room?”   Will  “Beside me. Follow the rail.”"
                    : "Will  “Only the bench yet, Joan. Follow the rail to the hoist.”";
            }
            if(Vector3.Distance(player,V(52,0,40))<10)
            {
                if(t>=Day.CartDeparture) return "Bundles jam the inland lane. Only walkers can squeeze past.";
                if(later && t<Day.InspectionAt+22) return "Hot sparks bite through the hanging cover beside the cart.";
                return "Will reckons the gap closes at 08:08. He needs a minute and a half to secure a rider.";
            }
            if(Vector3.Distance(player,V(104,0,-14))<9) return "Water slaps the stair. Wheel tracks run inland from the twin posts.";
            return later?"Cinders blow inland on the wind.":"Bells sound across the water.";
        }
    }
}
