#ifndef NEVERWAS_CLERK_SURFACES_INCLUDED
#define NEVERWAS_CLERK_SURFACES_INCLUDED

TEXTURE2D(_ClerkSurfaces);
SAMPLER(sampler_ClerkSurfaces);

// The atlas stores *variation* in four swatches, sampled as data. Reflect
// each tile at its edge. Reserve a gutter and cap the mip before tiles bleed.
float3 Swatch(float2 tile, float2 uv)
{
    float2 inside = abs(frac(uv*.5)*2-1);
    float footprint = max(length(ddx(uv)),length(ddy(uv)));
    float mip = clamp(log2(max(1,footprint*510)),0,5);
    return SAMPLE_TEXTURE2D_LOD(_ClerkSurfaces,sampler_ClerkSurfaces,
        tile*.5 + .042 + .416*inside,mip).rgb;
}

// FBX packs rest position, in metres, into two UV channels. Blending
// projections in that space keeps the grain attached while the elbow bends.
float3 SurfaceSample(float3 rest, float2 tile, float scale)
{
    float3 q = rest*scale;
    float3 area = abs(cross(ddx(q),ddy(q)));
    float3 w = area*area;
    w /= max(1e-18,w.x+w.y+w.z);
    return Swatch(tile,q.zy)*w.x + Swatch(tile,q.xz)*w.y + Swatch(tile,q.xy)*w.z;
}

float Bell(float d, float width)
{
    float u = d/width;
    return exp2(-u*u);
}

// The desk-pose coordinates are carried with the skinned vertices so the
// creases stay on their knuckles as the hands swing away from the counter.
float3 FingerColor(float2 desk)
{
    float d = -desk.y*1000;
    float x = abs(desk.x)*1000;
    float4 distance = float4(448,464,463,442)-d;
    float4 axis = float4(131,155,181,202)+float4(.188,.115,.03,-.02)*distance;
    float4 dx = x-axis;
    float4 taper = exp2(-dx*dx*.018);
    float4 u = distance+.038*dx*dx;
    float4 joint = min(abs(u-26),abs(u-50));
    float4 crease = exp2(-1.2*joint*joint)+.55*exp2(-.76*(joint-2.5)*(joint-2.5));
    float4 blush = exp2(-.016*joint*joint)+exp2(-.007*(u-83)*(u-83));
    float4 bed = exp2(-.071*dx*dx-.022*(distance-12)*(distance-12));
    float cr = saturate(dot(taper,crease));
    float warmth = saturate(dot(taper,blush));
    float nail = saturate(dot(bed,float4(1,1,1,1)));
    return (1-cr*.39)*(1-nail*.35)*lerp(1,float3(1.08,.78,.72),warmth);
}

// Match the centre line of the fitted brows in the head frame, including
// their lift in both reactions. Keep a softer shadow on the skin beneath.
float BrowDistance(float3 p)
{
    float x = abs(p.x);
    float u = saturate((x-9)/50);
    float lift = lerp(_ClerkExpression.y,_ClerkExpression.z,saturate((x-12)/48));
    float y = 20 + 1.6*sin(3.14159*u) - 8*u*u - 1.4*u + sign(p.x)*.65
        + 1.15*cos((x-12)*.078) + lift*(1+.09*sign(p.x));
    return p.y-y;
}

float3 Brow(float3 p, float3 light, float3 tint)
{
    float d = BrowDistance(p);
    float x = abs(p.x);
    float s = saturate((x-9)/50);
    float strand = noise2(float2(.65*x-1.43*d,.32*d));
    float width = 3.6*(1-.85*s*s*s);
    float edge = smoothstep(.35,1.27,abs(d+.88*(strand-.5))/width);
    float taper = 1-smoothstep(9,15,x);
    float3 pigment = tint*(.48+1.54*strand) + float3(.005,.002,.001);
    pigment += float3(.084,.037,.017)*max(edge,taper)*(.45+strand);
    return pigment*(.38+.52*light);
}

float3 Skin(float3 rest, float2 desk, float3 p, float3 n, float3 h, float3 sky, float3 light, float3 albedo)
{
    float3 patchColor = SurfaceSample(rest,float2(0,1),6.7);
    float3 grain = clamp(patchColor/float3(.735,.49,.345),.55,1.58);
    float mottle = noise2((rest.xy+.37*rest.z)*59)-.5;
    float spec = saturate(dot(n,h));
    float broad = pow(spec,16);
    float sheen = pow(spec,85);
    float3 c = albedo * (.24+.76*grain) * (1+.15*mottle);
    float3 glint = .034*broad+.036*sheen;
    if (rest.y < 1.30)
    {
        // The wrist, knuckles and fingertips use the same rest-space grain.
        float palm = smoothstep(.46,.61,abs(rest.x));
        float tendon = noise2(float2(abs(rest.x)+rest.y,rest.z)*float2(36,139));
        c *= lerp(1,float3(1.09,.90,.86),palm);
        c *= (.82+.35*tendon)*FingerColor(desk);
        glint += .06*sheen*grain.r;
        light += float3(.14,.092,.068);
    }
    else
    {
        float3 local = ClerkFacePoint(p);
        float2 f = float2(abs(local.x),local.y);
        float front = smoothstep(-15,13,-local.z);
        float temple = smoothstep(52,78,f.x);
        float cheek = falloff(f-float2(43,-26),float2(28,22));
        float nose = falloff(f-float2(0,-33),float2(15,16));
        float beard = smoothstep(40,80,-f.y)*(1-smoothstep(99,132,-f.y));
        // Wrap around the jaw and under the chin. Fade subpixel specks.
        float2 jaw = float2(local.x+sign(local.x)*temple*.52*local.z,local.y-.46*local.z);
        float coverage = 1-smoothstep(.8,2.4,max(length(ddx(jaw)),length(ddy(jaw))));
        float stubble = lerp(.24,smoothstep(.45,.88,noise2(jaw*.94)),coverage);
        float freckle = smoothstep(.74,.96,noise2(jaw*.49))*coverage;
        c *= lerp(1,float3(1.065,.79,.77),saturate(cheek+nose+temple*.75));
        c *= 1-.25*freckle*(cheek+.4*nose);
        c *= lerp(1,float3(.84,.91,.98)-.16*stubble,beard*front);
        c *= 1-.42*falloff(f-float2(0,-111),float2(76,31));
        c *= 1-.33*falloff(f-float2(0,71),float2(78,21));
        // Brow folds and the soft crescent below each lower lid.
        float x = f.x-EyeOffset;
        float blink = saturate(_ClerkExpression.x);
        float crease = f.y - UpperLid(.87*x) - 3.7;
        float lid = f.y+7.4-.017*x*x;
        float fold = Bell(x,14)*Bell(crease,1.15);
        float rim = Bell(x,13)*Bell(lid,1.22);
        float shadow = falloff(f-float2(31,2),float2(23,14));
        float bag = Bell(x-1,15)*Bell(lid+5,2.7);
        c *= 1-front*(.38*shadow+(.31*fold+.24*rim)*(1-blink)+.19*bag);
        c *= lerp(1,float3(1.14,.83,.78),rim*front*(1-blink));
        float arch = BrowDistance(local);
        c *= 1-.51*Bell(arch+.82,5.15)*Bell(f.x-30,23)*front;
        c *= 1-.22*Bell(f.x-8,3)*Bell(f.y-18,9)*front;
        c *= 1-.19*Bell(f.y-37+.0015*f.x*f.x+.86*sin(.23*local.x),1.45)*Bell(f.x,32)*front;
        c *= 1-.54*falloff(f-float2(8,-40),float2(4,2.6))*front;
        // Vermilion border follows the deformed mouth, with a separate
        // specular lobe on the lower lip and a shadow below the lip roll.
        float corner = saturate(f.x/29);
        float dy = f.y+69.75-(2.1+_ClerkExpression.w)*corner*corner;
        float bow = 2.65*Bell(f.x-6,4.3);
        float width = 1-.88*corner*corner;
        float edge = (1-smoothstep(25,30,f.x))*smoothstep(10,20,-local.z);
        float lips = edge*smoothstep(-9*width,-5.2*width,dy)*
                           (1-smoothstep((3+bow)*width,(6.2+bow)*width,dy));
        float lower = Bell(dy+3.6,2.2)*Bell(f.x,14);
        c *= lerp(1,float3(.86,.43,.48)+lower*.22,lips);
        c *= 1-.49*Bell(dy,1.15)*edge;
        c *= 1-.34*Bell(dy+11,3.1)*Bell(f.x,15)*front;
        c *= 1-.42*Bell(f.x-28,3.6)*Bell(dy,3)*front;
        c *= 1-.13*Bell(f.x-20+.37*(f.y+48),2.9)*Bell(f.y+55,13)*front;
        glint += front*(.064*lower*lips + (.14*nose+.043*cheek)*sheen+.027*broad);
        glint *= saturate(1-.69*shadow);
        // Warm transmitted light at the ears and in the shadowed cheek.
        light += float3(.10,.041,.024)*(.72+temple);
    }
    return c*light + glint*sky*(.58+.42*grain);
}

float3 Cloth(float3 rest, float3 n, float3 h, float rim, float3 light, float3 c, float finish)
{
    bool wool = finish == 10;
    bool silk = finish == 15;
    float3 sampleColor = SurfaceSample(rest,wool ? float2(1,1) : float2(0,0),wool ? 9.0 : 7.2);
    float nap = wool ? sampleColor.g/.123 : sampleColor.g/.807;
    float detail = clamp(nap,.48,1.7);
    float3 q = rest*1000;
    float2 surface = float2(q.x+.48*q.z,q.y+.16*q.z);
    float crease = noise2(surface*float2(.23,.047)+.7*noise2(surface*.038));
    float folds = noise2(surface*float2(.065,.024));
    float blend = wool ? .86 : .97;
    c *= lerp(1,detail,blend)*(.70+.28*crease+.32*folds);
    // Occlusion under the bow, plus a small seam at the front overlap.
    c *= 1-.41*falloff(q.xy-float2(0,1391),float2(101,45));
    if (wool && q.y > 900 && q.z<0)
        c *= 1-.33*Bell(q.x+10,1.5);
    float spec = pow(saturate(dot(n,h)),silk ? 31 : 10);
    float gloss = silk ? .041 : (wool ? .006 : .021);
    return c*light + detail*(gloss*spec + (silk ? .046 : .013)*rim);
}

float3 Hair(Varyings v, float3 n, float3 h, float3 sky, float3 light, float3 c)
{
    // UV2 runs along each curved lock. Reconstruct the strand tangent so
    // the highlight crosses the sweep rather than tracking a plastic cap.
    float2 coord = v.detail;
    float3 t = ddx(v.world)*ddy(coord.y)-ddy(v.world)*ddx(coord.y);
    // Project the triangle derivative onto the smooth shading plane.
    t -= n*dot(n,t);
    t = t*rsqrt(max(1e-24,dot(t,t)));
    float fiber = Swatch(float2(1,0),coord*float2(7,12)).r;
    float wave = noise2(coord*float2(34,235));
    float ratio = clamp(fiber/.158,.34,2.5);
    float across = dot(h,t);
    float spec = .25+.75*pow(saturate(1-across*across),11);
    float fresnel = saturate(dot(n,h));
    c *= (.16+.92*ratio)*(.55+.85*wave);
    float3 glint = float3(.42,.252,.14)*spec*ratio*pow(fresnel,8);
    float3 bounce = float3(.011,.005,.002)*(.6+.4*wave);
    return c*light + bounce + (.26+.74*sky)*glint*(.16+.92*wave);
}

float3 Eye(float3 p, float3 c, float part, float highlight)
{
    float3 q = ClerkFacePoint(p);
    float side = sign(q.x);
    float3 eye = q-float3(side*EyeOffset,0,0);
    float lid = lerp(UpperLid(eye.x),LidSeam(eye.x),_ClerkExpression.x);
    c *= .45+.65*smoothstep(0,6,lid-eye.y);
    if (part == 3)
    {
        float2 iris = mul(eye,(float3x3)_ClerkEyeRotation).xy+float2(side*.4,.9);
        float r = length(iris);
        float radial = noise2(iris/max(.3,r)*14);
        c *= (.59+.79*radial)*(1-.75*smoothstep(5.2,6.85,r));
        c += float3(.037,.012,.003)*Bell(r-4.7,1.15);
    }
    return c + .24*pow(highlight,4);
}
#endif
