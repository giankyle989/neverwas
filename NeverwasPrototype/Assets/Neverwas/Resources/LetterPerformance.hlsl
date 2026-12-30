#ifndef NEVERWAS_LETTER_PERFORMANCE_INCLUDED
#define NEVERWAS_LETTER_PERFORMANCE_INCLUDED

// Rigid frame at the bridge of the nose, after skinning. Work in millimetres
// so the eyelid, brow and lip regions correspond to the VF06 sculpt.
float4x4 _ClerkFaceFrame;
float4x4 _ClerkEyeRotation;
float4 _ClerkExpression; // blink, inner brow lift, outer brow lift, mouth corner lift

float3 ClerkFacePoint(float3 world)
{
    float3 origin = _ClerkFaceFrame._m03_m13_m23;
    return mul(world - origin, (float3x3)_ClerkFaceFrame) * 1000;
}

float LidSeam(float x) { return -4.7 + .006 * x * x; }

float3 PerformClerk(float3 world, float facePart)
{
    if (facePart < .5) return world;

    float3x3 frame = (float3x3)_ClerkFaceFrame;
    float3 p = ClerkFacePoint(world);
    float3 delta = 0;
    float3 eye = p - float3(sign(p.x) * 32.53, 0, 0);
    float blink = saturate(_ClerkExpression.x);

    if (facePart == 2 || facePart == 3)
    {
        // Rotate sclera, iris, pupil and catchlight together about each globe.
        delta = mul((float3x3)_ClerkEyeRotation, eye) - eye;
    }
    else
    {
        float x = abs(p.x);
        float side = sign(p.x);
        float brow = facePart == 4 ? 1 : 0;
        float lip = facePart == 5 ? 1 : 0;
        if (facePart == 1)
        {
            // Sweep the existing lid rims over the eye. The upper lid travels
            // farther and both edges follow the curvature of the globe.
            float lid = (1 - smoothstep(22, 28, abs(eye.x))) *
                        (1 - smoothstep(13, 23, abs(eye.y + 1.8))) *
                        smoothstep(12, 18, -eye.z) * blink;
            float seam = LidSeam(eye.x);
            delta.y = (seam - eye.y) * lid * 1.025;
            delta.z = -.016 * abs(eye.y * eye.y - seam * seam) * lid;

            // Move the matching skin under the coloured brow and lip meshes.
            brow = smoothstep(11, 16, p.y) * (1 - smoothstep(30, 46, p.y)) *
                   smoothstep(1, 10, x) * (1 - smoothstep(60, 74, x)) * smoothstep(14, 25, -p.z);
            lip = (1 - smoothstep(7, 20, abs(p.y + 72))) *
                  (1 - smoothstep(26, 44, x)) * smoothstep(34, 46, -p.z);
        }
        float arch = saturate((x - 12) / 48);
        float raise = lerp(_ClerkExpression.y, _ClerkExpression.z, arch) * brow;
        delta.y += raise * (1 + .09 * side);
        delta.x -= side * (1 - arch) * raise * .19;
        float corner = saturate(x / 26);
        float smile = _ClerkExpression.w * lip * corner * corner;
        delta.y += smile * (1 - .08 * side);
        delta.x += side * smile * .22;
    }
    return world + mul(frame, delta) * .001;
}

// The lash line is on the displaced skin. It follows the upper rim down
// and tapers at each canthus. Width is filtered in screen pixels.
half3 ClerkLids(half3 color, float3 world, float facePart)
{
    float blink = saturate(_ClerkExpression.x);
    if (facePart != 1 || blink <= .12) return color;

    float3 p = ClerkFacePoint(world);
    float x = abs(abs(p.x) - 32.53);
    float upper = 10.2 - .023 * x * x;
    float dy = p.y - lerp(upper, LidSeam(x), saturate(blink * 1.025));
    float fade = smoothstep(.12, .82, blink) * (1 - smoothstep(16, 22, x)) * smoothstep(13, 21, -p.z);
    float width = lerp(1.35, .5, smoothstep(9, 21, x));
    float aa = max(.45, .55 * fwidth(dy));
    float lash = 1 - smoothstep(width - aa, width + aa, abs(dy));
    float shadow = exp2(-dy * dy * .047);
    color *= 1 - fade * shadow * half3(.23, .32, .35);
    return color * (1 - fade * lash * half3(.76, .84, .86));
}

#endif
