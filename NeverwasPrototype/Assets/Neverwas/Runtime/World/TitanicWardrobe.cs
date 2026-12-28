using UnityEngine;
using static Neverwas.TitanicCast;

namespace Neverwas
{
    // A costume keeps the same cut and identifying silhouette in all three spaces.
    // Lifebelts and the state of the hands change independently of the headwear.
    internal static class TitanicWardrobe
    {
        const int Walnut = 0x4c2b21, Silver = 0xb7afa5, Plum = 0x462339;
        const int Officer = 0x162836, Olive = 0x484939, Lip = 0x793c35;
        internal const int Sore = 0xc16b59;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        internal static void Hand(TitanicKit k, Transform hand, int side, int skin)
        {
            bool raw = skin == Sore;
            k.Ball(hand, Skin, V(0, 0, -.016f), V(.094f, .070f, .111f));
            k.Ball(hand, Skin, V(0, -.005f, .031f), V(.088f, .054f, .075f));
            k.Ball(hand, Skin, V(-side * .042f, -.008f, .003f), V(.036f, .041f, .073f))
                .localRotation = Quaternion.Euler(19, -side * 19, 0);
            if (raw)
            {
                k.Ball(hand, Sore, V(0, -.028f, -.005f), V(.072f, .018f, .074f));
                k.Ball(hand, 0xedab78, V(.011f * side, -.035f, .009f), V(.022f, .01f, .018f));
            }
        }

        internal static void Jacket(TitanicKit k, Transform root, int cloth, bool belt)
        {
            bool crew = cloth == Wool || cloth == GeorgeCoat || cloth == Officer;
            bool scarf = cloth == HusbandCoat || cloth == Rust;
            int accent = cloth switch
            {
                Teal => 0x103f43, WifeCoat => Plum, IvyCoat => 0x43314f,
                Rust => 0x723827, HusbandCoat => Brass, _ => Ink
            };

            // Keep the original solid torso under the rounded shoulders and hem.
            k.Box(root, cloth, V(0, 1.077f, 0), V(.353f, .621f, .236f), true);
            k.Ball(root, cloth, V(0, 1.307f, 0), V(.485f, .218f, .292f));
            k.Ball(root, cloth, V(0, .901f, 0), V(.411f, .305f, .283f));
            k.Box(root, accent, V(0, .994f, 0), V(.371f, .042f, .262f));
            k.Ball(root, Skin, V(0,1.425f,0),V(.132f,.182f,.132f));
            k.Ball(root, scarf ? accent : Linen, V(0, 1.406f, 0), V(.262f, .102f, .239f));
            if (belt)
            {
                for (int i = -1; i <= 1; ++i)
                    k.Box(root, Linen, V(.126f * i, 1.22f, 0), V(.118f, .274f, .347f));
                k.Box(root, 0x85644c, V(0, 1.159f, 0), V(.382f, .028f, .354f));
                k.Box(root, Brass, V(.032f, 1.159f, -.179f), V(.046f, .04f, .01f));
            }
            else
            {
                for (int i = 0; i < 3; ++i)
                    k.Ball(root, Brass, V(.01f, 1.043f + .075f * i, -.122f), .022f * Vector3.one);
                for (int side = -1; side <= 1; side += 2)
                    k.Beam(root, accent, V(.116f * side, 1.375f, -.095f), V(0, 1.208f, -.134f), .043f);
                if (crew)
                    k.Beam(root, 0x843b39, V(0, 1.397f, -.108f), V(0, 1.253f, -.134f), .044f);
                else
                    k.Ball(root, cloth == IvyCoat ? Linen : Brass, V(0, 1.356f, -.137f), .044f * Vector3.one);
            }
            if (cloth == HusbandCoat)
            {
                k.Ball(root, Brass, V(0, 1.403f, -.01f), V(.328f, .119f, .283f));
                k.Beam(root, Brass, V(-.072f, 1.412f, -.119f), V(-.105f, 1.101f, -.201f), .081f);
            }
        }

        internal sealed class Face
        {
            readonly Transform[] eyes = new Transform[2], lips = new Transform[2];

            internal Face(TitanicKit k, Transform head, int cloth)
            {
                bool boy = cloth == Rust;
                bool woman = cloth == Teal || cloth == WifeCoat || cloth == IvyCoat;
                int hair = cloth switch
                {
                    IvyCoat => Silver, GeorgeCoat => 0x874628, WifeCoat => Ink,
                    Olive => 0x786351, _ => Walnut
                };
                k.Ball(head, Skin, Vector3.zero, V(.232f, .287f, .234f));
                k.Ball(head, hair, V(0, .044f, .045f), V(.253f, .238f, .225f));
                k.Ball(head, Skin, V(0, -.011f, -.115f), V(.031f, boy ? .033f : .044f, .035f));
                for (int i = 0; i < 2; ++i)
                {
                    int side = i * 2 - 1;
                    k.Ball(head, Skin, V(side * .113f, 0, 0), V(.032f, .061f, .039f));
                    eyes[i] = k.Ball(head, Ink, V(side * .042f, .012f, -.107f), Vector3.one);
                    k.Beam(head, hair, V(.025f * side, .048f, -.108f), V(.065f * side, .042f, -.086f), .008f);
                    lips[i] = k.Ball(head, Lip, V(side * .013f, -.056f, -.107f), V(.033f, .009f, .009f));
                }
                Pose(0, 0);
                if (woman) Bonnet(k, head, cloth, hair);
                else Cap(k, head, cloth, hair);
            }

            internal void Pose(float smile, float blink)
            {
                for (int i = 0; i < 2; ++i)
                {
                    eyes[i].localScale = V(.018f, .024f - .020f * blink, .015f);
                    lips[i].localRotation = Quaternion.Euler(0, 0, (i * 2 - 1) * 27 * smile);
                }
            }
        }

        static void Bonnet(TitanicKit k, Transform head, int cloth, int hair)
        {
            bool ivy = cloth == IvyCoat, ada = cloth == Teal;
            int felt = ada ? 0x143a3d : ivy ? 0x4e364f : Plum;
            k.Ball(head, hair, V(0, -.008f, .147f), V(.177f, .153f, .144f));
            for (int side = -1; side <= 1; side += 2)
                k.Ball(head, hair, V(.083f * side, .073f, -.048f), V(.086f, .139f, .108f))
                    .localRotation = Quaternion.Euler(12, 0, 36 * side);

            var hat = k.Group(head, "Hat", V(0, .118f, .006f));
            hat.localRotation = Quaternion.Euler(-5, 0, ada ? -6 : ivy ? 5 : 1);
            float brim = ada ? .391f : ivy ? .324f : .468f;
            k.Ball(hat, felt, Vector3.zero, V(brim, .035f, .91f * brim));
            k.Ball(hat, felt, V(0, .042f, .003f), V(.282f, ivy ? .187f : .139f, .267f));
            k.Ball(hat, ivy ? Silver : cloth, V(0, .034f, 0), V(.292f, .044f, .276f));
            if (ivy)
            {
                k.Ball(hat, IvyCoat, V(-.114f, .103f, -.043f), V(.057f, .194f, .04f))
                    .localRotation = Quaternion.Euler(24, 0, 34);
                k.Ball(hat, Linen, V(-.104f, .04f, -.095f), .052f * Vector3.one);
            }
            else
            {
                for (int side = -1; side <= 1; side += 2)
                    k.Ball(hat, ada ? Teal : 0xab6066, V(.109f + side * .035f, .056f, -.096f),
                        V(.085f, .051f, .042f)).localRotation = Quaternion.Euler(0, -25, side * 27);
                k.Ball(hat, Brass, V(.109f, .048f, -.111f), .043f * Vector3.one);
            }
        }

        static void Cap(TitanicKit k, Transform head, int cloth, int hair)
        {
            bool uniform = cloth == Officer || cloth == GeorgeCoat || cloth == Wool;
            if (cloth == HusbandCoat || cloth == Olive || cloth == Wool)
            {
                for (int side = -1; side <= 1; side += 2)
                    k.Ball(head, hair, V(.029f * side, -.039f, -.11f), V(.073f, .024f, .023f))
                        .localRotation = Quaternion.Euler(0, -18 * side, -12 * side);
            }
            if (cloth == Olive)
            {
                k.Ball(head, Ink, V(0, .096f, 0), V(.363f, .026f, .351f));
                k.Ball(head, Ink, V(0, .151f, 0), V(.267f, .205f, .259f));
                return;
            }
            k.Ball(head, Ink, V(0, .089f, -.094f), V(.235f, .028f, .191f));
            if (uniform)
            {
                int crown = cloth == GeorgeCoat ? GeorgeCoat : Linen;
                k.Ball(head, Ink, V(0, .101f, 0), V(.273f, .085f, .276f));
                k.Ball(head, crown, V(0, .14f, -.012f), V(.32f, .104f, .305f));
                k.Ball(head, Brass, V(0, .116f, -.144f), V(.035f, .042f, .013f));
                if (cloth == Officer)
                    k.Ball(head, Brass, V(0, .095f, -.005f), V(.287f, .025f, .283f));
            }
            else
            {
                int cap = cloth == Rust ? 0x654335 : cloth == HusbandCoat ? 0x995e2a : cloth;
                k.Ball(head, cap, V(-.012f, .127f, -.026f), V(.315f, .127f, .314f))
                    .localRotation = Quaternion.Euler(11, 0, -8);
                k.Ball(head, hair, V(.075f, .076f, -.069f), V(.076f, .084f, .062f));
            }
        }
    }
}
