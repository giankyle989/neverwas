using UnityEngine;
using UnityEngine.Rendering;

namespace Neverwas
{
    public sealed partial class AttemptController
    {
        Light sun;
        AudioSource ambience;
        AudioClip wind, collapse;

        void InitAtmosphere(Camera camera)
        {
            sun = FindFirstObjectByType<Light>();
            sun.transform.rotation = Quaternion.Euler(36, -32, 0);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .75f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientGroundColor = new Color(.34f,.28f,.24f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            camera.clearFlags = CameraClearFlags.SolidColor;
            ambience = camera.gameObject.AddComponent<AudioSource>();
            wind = Air("River wind", 9, false);
            collapse = Air("Falling timber", 2, true);
            ambience.clip = wind;
            ambience.loop = true;
            ambience.mute = options.muted;
            ambience.Play();
        }

        static AudioClip Air(string label, int seconds, bool impact)
        {
            const int hz = 22050;
            var clip = AudioClip.Create(label, seconds * hz, 1, hz, false);
            var samples = new float[clip.samples];
            var random = new System.Random(impact ? 241 : 481);
            float air = 0, rumble = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)hz;
                float noise = (float)random.NextDouble() * 2 - 1;
                air += .12f * (noise - air);
                rumble += .026f * (air - rumble);
                float edge = Mathf.Clamp01(Mathf.Min(t,seconds-t) * 12);
                float pulse = impact ? Mathf.Exp(-2*t) + .44f*Mathf.Exp(-5*Mathf.Abs(t-.46f))
                    : .4f + .18f*Mathf.Sin(t*2) + .12f*Mathf.Cos(t*5);
                samples[i] = Mathf.Clamp(edge*pulse*(rumble*3 + air*.35f), -1, 1);
            }
            clip.SetData(samples, 0);
            return clip;
        }

        void UpdateAtmosphere()
        {
            float haze = day.Ended ? .44f : day.Seconds >= 660 ? 1 : Mathf.Clamp01(day.Seconds / 950f);
            Color sky = Color.Lerp(new Color(.75f,.82f,.83f),new Color(.63f,.38f,.26f),haze);
            Camera.main.backgroundColor = RenderSettings.fogColor = sky;
            RenderSettings.fogDensity = day.Ended ? .009f : Mathf.Lerp(.009f,.042f,haze*haze);
            RenderSettings.ambientSkyColor = sky * .95f;
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(.56f,.54f,.52f),new Color(.49f,.34f,.31f),haze);
            sun.color = Color.Lerp(new Color(1,.875f,.69f),new Color(1,.53f,.28f),haze);
            sun.intensity = Mathf.Lerp(1.75f,.7f,haze);
            ambience.volume = day.Ended ? .26f : .16f + haze * .33f;
            ambience.mute = options.muted;
            if (day.Ended) ambience.PlayOneShot(collapse, 3);
        }
    }
}
