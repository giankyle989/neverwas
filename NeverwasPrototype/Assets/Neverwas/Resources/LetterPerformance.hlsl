#ifndef NEVERWAS_LETTER_PERFORMANCE_INCLUDED
#define NEVERWAS_LETTER_PERFORMANCE_INCLUDED

// Rigid frame at the bridge of the nose, after skinning. Work in millimetres
// so the eyelid, brow and lip regions correspond to the realistic sculpt.
float4x4 _ClerkFaceFrame;
float4x4 _ClerkEyeRotation;
float4 _ClerkExpression; // blink, inner brow lift, outer brow lift, mouth corner lift

float3 ClerkFacePoint(float3 world)
{
    float3 origin = _ClerkFaceFrame._m03_m13_m23;
    return mul(world - origin, (float3x3)_ClerkFaceFrame) * 1000;
}

static const float EyeOffset = 30.889;
float LidSeam(float x) { return -2.4 + .003 * x * x; }
float UpperLid(float x) { return 6.3 - .038 * x * x; }

float3 PerformClerk(float3 world, float facePart)
{
    if (facePart < .5) return world;

    float3x3 frame = (float3x3)_ClerkFaceFrame;
    float3 p = ClerkFacePoint(world);
    float3 delta = 0;
    float3 eye = p - float3(sign(p.x) * EyeOffset, 0, 0);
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
        if (facePart == 1 || facePart == 6)
        {
            // Sweep the existing lid rims over the eye. The upper lid travels
            // farther and both edges follow the curvature of the globe.
            float lid = (1 - smoothstep(13, 18, abs(eye.x))) *
                        (1 - smoothstep(7.8, 14, abs(eye.y + .7))) *
                        smoothstep(5, 10, -eye.z) * blink;
            float seam = LidSeam(eye.x);
            delta.y = (seam - eye.y) * lid * 1.04;
            float open = smoothstep(0,3,eye.y)*(1-smoothstep(6,12,eye.y));
            delta.y += .9 * open * (1-blink) * (1-smoothstep(7,14,abs(eye.x))) * smoothstep(10,14,-eye.z);
            // The front of the cornea lies 16.85 mm in front of its pivot.
            // Leave room for the raised iris and small highlight at closure.
            float radius = 18.2;
            float2 xy = eye.xy + delta.xy;
            float front = sqrt(max(0,radius*radius-dot(xy,xy)));
            delta.z = -lid * max(0,front + eye.z);

            // Move the matching skin under the coloured brow and lip meshes.
            brow = smoothstep(6, 12, p.y) * (1 - smoothstep(24, 39, p.y)) *
                   smoothstep(1, 10, x) * (1 - smoothstep(60, 74, x)) * smoothstep(5, 14, -p.z);
            lip = (1 - smoothstep(7, 20, abs(p.y + 72))) *
                  (1 - smoothstep(26, 44, x)) * smoothstep(12, 23, -p.z);
        }
        float arch = saturate((x - 12) / 48);
        float raise = lerp(_ClerkExpression.y, _ClerkExpression.z, arch) * brow;
        delta.y += raise * (1 + .09 * side);
        delta.x -= side * (1 - arch) * raise * .19;
        float corner = saturate(x / 29);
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
    if (facePart != 1) return color;

    float3 p = ClerkFacePoint(world);
    float x = abs(abs(p.x) - EyeOffset);
    float upper = UpperLid(x);
    float dy = p.y - lerp(upper, LidSeam(x), saturate(blink * 1.025));
    float fade = lerp(.78,1,smoothstep(.12, .82, blink)) * (1 - smoothstep(11, 15, x)) * smoothstep(6, 13, -p.z);
    float width = lerp(1.25, .42, smoothstep(6, 15, x));
    float aa = max(.45, .55 * fwidth(dy));
    float lash = 1 - smoothstep(width - aa, width + aa, abs(dy));
    float shadow = exp2(-dy * dy * .047);
    color *= 1 - fade * shadow * half3(.23, .32, .35);
    return color * (1 - fade * lash * half3(.76, .84, .86));
}

#endif
