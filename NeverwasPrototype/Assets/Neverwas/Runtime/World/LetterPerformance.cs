using UnityEngine;

namespace Neverwas
{
    // The room supplies elapsed, unpaused seconds. No simulation time or random
    // state lives here. Each sample is relative to the authored desk pose.
    internal sealed class LetterPerformance
    {
        static readonly int FaceFrame = Shader.PropertyToID("_ClerkFaceFrame");
        static readonly int EyeRotation = Shader.PropertyToID("_ClerkEyeRotation");
        static readonly int Expression = Shader.PropertyToID("_ClerkExpression");
        // Realistic bundle eye midpoint relative to the Head pivot, in room axes at rest.
        static readonly Vector3 Eyes = new(0, .148f, -.075f);
        static readonly Vector3 Waiting = new(-2, 5, -3);

        readonly Transform head, chest, left, right;
        readonly Quaternion desk;
        readonly Vector3 chestRest, leftRest, rightRest, inhale, counter;
        Sample waiting;

        struct Sample
        {
            public Vector3 turn;
            public Vector2 gaze;
            public Vector4 expression;
            public float breath;
        }

        internal LetterPerformance(GameObject figure, Transform head)
        {
            this.head = head;
            desk = head.rotation;
            var bones = figure.GetComponentsInChildren<Transform>();
            chest = System.Array.Find(bones, t => t.name == "Chest");
            left = chest.Find("Clavicle_L");
            right = chest.Find("Clavicle_R");
            chestRest = chest.localPosition;
            leftRest = left.localPosition;
            rightRest = right.localPosition;
            // Let the collar rise with the breath. Counter the same displacement
            // at the clavicles so the elbows and hands stay planted.
            var lift = new Vector3(0, .0012f, -.0006f);
            inhale = chest.parent.InverseTransformVector(lift);
            counter = chest.InverseTransformVector(lift);
        }

        static float Ease(float t, float start, float end) =>
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, end, t));

        static float Blink(float t, float peak) =>
            Ease(t, peak - .075f, peak) - Ease(t, peak + .018f, peak + .14f);

        static Sample Wait(float t)
        {
            if (t <= .5f) return default;
            float enter = Ease(t, .5f, 1.3f);
            float cycle = t % 8.7f;
            float breath = enter * (.5f - .5f * Mathf.Cos((t - .5f) * 1.56f));
            float glance = Ease(cycle, 1.52f, 1.69f) - Ease(cycle, 2.29f, 2.53f);
            float question = Ease(cycle, 2.32f, 2.75f) - Ease(cycle, 3.25f, 4.6f);
            return new Sample {
                turn = new Vector3(.55f * breath - 1.2f * glance, .72f * glance, -.85f * question),
                gaze = new Vector2(-6 * glance, 3.5f * glance - question),
                expression = new Vector4(Blink(cycle, 2.28f) + Blink(cycle, 6.14f),
                    1.4f * question, 2.4f * question, -.65f * breath),
                breath = breath
            };
        }

        static Sample React(bool dispatch, float t)
        {
            // Eyes pick up the seal first. The head follows its path a fraction
            // later, then dips as the letter arrives and relaxes on the exhale.
            float notice = Ease(t, 0, .18f);
            float track = Ease(t, .15f, .94f);
            float lead = Ease(t, .18f, .53f) - track;
            float nod = Ease(t, .53f, .91f) - Ease(t, .91f, 1.22f);
            float settle = Ease(t, .34f, 1.14f);
            float breath = .85f * (notice - settle) + Ease(t, 1.2f, 1.9f) *
                (.5f - .5f * Mathf.Cos((t - 1.2f) * 1.46f));
            Vector3 destination = dispatch ? new(-21, -36, -3) : new(-25, 0, 5);
            var turn = (destination - Waiting) * track;
            turn.x += 1.1f * (notice - track) - (dispatch ? 1 : 2.4f) * nod + .45f * breath;
            turn.y += 2 * (notice - track) - (dispatch ? 1 : 0) * nod;
            var gaze = new Vector2(-7 * notice + 3 * track, 4 * (notice - track) - (dispatch ? 9 : 3) * lead);
            // The dispatch tightens the mouth and draws up the inner brows.
            // On return the brow releases and the corners of the mouth lift.
            float blink = Blink(t, .215f) + Blink(t % 4.6f, 3.35f);
            var expression = dispatch ? new Vector4(blink, 4.6f * settle, -1.6f * settle, -6.5f * settle)
                                      : new Vector4(blink, .85f * settle, .65f * settle, 1.65f * settle);
            expression.y += 2 * (notice - settle);
            expression.z += 2.5f * (notice - settle);
            return new Sample { turn = turn, gaze = gaze, expression = expression, breath = breath };
        }

        internal void Pose(int state, float seconds)
        {
            Sample pose;
            if (state == 0)
                pose = waiting = Wait(seconds);
            else
            {
                pose = React(state == 1, seconds);
                // Carry through a glance or half-blink interrupted by the choice.
                float carry = 1 - Ease(seconds, 0, .18f);
                pose.turn += waiting.turn * carry;
                pose.gaze += waiting.gaze * carry;
                pose.expression += waiting.expression * carry;
                pose.breath += waiting.breath * carry;
            }
            chest.localPosition = chestRest + inhale * pose.breath;
            left.localPosition = leftRest - counter * pose.breath;
            right.localPosition = rightRest - counter * pose.breath;
            var rotation = Quaternion.Euler(Waiting + pose.turn);
            head.rotation = rotation * desk;
            Shader.SetGlobalMatrix(FaceFrame, Matrix4x4.TRS(head.position + rotation * Eyes, rotation, Vector3.one));
            Shader.SetGlobalMatrix(EyeRotation, Matrix4x4.Rotate(Quaternion.Euler(pose.gaze.x, pose.gaze.y, 0)));
            Shader.SetGlobalVector(Expression, pose.expression);
        }
    }
}
