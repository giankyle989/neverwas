#ifndef NEVERWAS_OFFICE_SURFACES_INCLUDED
#define NEVERWAS_OFFICE_SURFACES_INCLUDED

TEXTURE2D(_OfficeSurfaces);
SAMPLER(sampler_OfficeSurfaces);

// Walnut and plaster above brass and paper. Leave a gutter at every mip.
// Reflect instead of wrapping an unrelated edge into the current sample.
float3 OfficeSample(float2 tile, float2 uv)
{
    float2 inside = abs(frac(uv*.5)*2-1);
    float level = log2(max(1,530*max(length(ddx(uv)),length(ddy(uv)))));
    return SAMPLE_TEXTURE2D_LOD(_OfficeSurfaces,sampler_OfficeSurfaces,
        .5*tile + .04 + .42*inside,min(5,level)).rgb;
}

// A broad reflection of the bank of windows and a softer amber glow below.
// Only the polished finishes catch the narrow reflected bars.
float ReflectedPane(float3 ray, float3 p)
{
    float2 pane = ray.zy + .14*p.zy;
    float frame = smoothstep(.025,.085,abs(frac(pane.x*3.1+.15)-.5));
    float bar = smoothstep(.01,.055,abs(pane.y-.33));
    return frame*bar*smoothstep(.08,.28,pane.y)*(1-smoothstep(.73,.99,pane.y))
        *smoothstep(.03,.66,-ray.x);
}

float3 Walnut(float2 surface, float3 p, float3 n, float3 light,
              float3 shine, float rim, float pane, float3 pigment)
{
    float2 q = _Finish == 9 ? surface.yx : surface;
    // Break up the figure across adjoining rails and stiles.
    float bow = noise2(q*float2(1.4,8))-.5;
    q.y += .027*bow + .006*sin(q.x*7+q.y*4);
    float3 rings = OfficeSample(float2(0,1),q*float2(.92,2.42)+.16);
    float vein = OfficeSample(float2(0,1),q*float2(2.15,4.92)+.63).r;
    float grain = clamp(.7*rings.r+.3*vein,.09,.74);
    float polish = smoothstep(.16,.55,grain);
    float3 body = pigment*float3(.90,.78,.66)*(.12+1.69*grain);
    float pores = noise2(q*float2(34,438));
    body *= .84+.31*pores;
    float3 varnish = .085*shine + float3(.22,.172,.115)*(rim*.44+pane*.47);
    // The near lip of the writing counter sees daily wear from sleeves.
    float wear = Bell(p.z+.21,.044)*Bell(p.y-.985,.027)*saturate(n.y+.28);
    body += float3(.096,.054,.021)*wear*(.32+polish);
    // Recessed outgoing tray, lined with dark green baize. Retain the timber lip.
    float2 tray = abs(p.xz-float2(.932,.08));
    if (abs(p.y-1.055)<.001 && n.y>.97 && tray.x<.208 && tray.y<.17)
    {
        float inset = min(.208-tray.x,.17-tray.y);
        float3 lining = float3(.009,.047,.036)*(.78+.40*pores);
        body = lerp(body,lining,smoothstep(.005,.007,inset));
        varnish *= 1-smoothstep(.004,.008,inset);
    }
    return body*light + varnish*(.19+1.25*polish);
}

float3 Wall(float2 surface, float3 p, float3 light, float3 pigment)
{
    float2 q = surface*.54+.21;
    q.x += .14*noise2(q*2.7);
    float3 lime = OfficeSample(float2(1,1),q);
    float fine = OfficeSample(float2(1,1),q*2.73+.34).g;
    float worn = saturate((lime.r-.30)*3.5);
    float3 body = pigment*float3(.84,.64,.58)*(.14+2.33*lime.g+fine);
    body += float3(.072,.048,.019)*worn;
    float dirt = .35*saturate((p.y-2.83)*2.4)+.24*Bell(p.y-1.14,.13);
    return body*light*(1-dirt);
}

float3 Metal(float2 surface, float3 n, float3 r, float pane, float rim,
             float3 shine, float3 sky, float3 pigment, float3 light)
{
    float3 tarnish = OfficeSample(float2(0,0),surface*3.6);
    float polish = saturate((tarnish.g-.18)*2.55);
    float horizon = Bell(r.y-.12,.086);
    float bevel = Bell(r.y+.22,.045);
    float catchLight = pow(saturate(dot(r,normalize(float3(-.54,.45,-1)))),11);
    float3 reflection = sky*(.67*pane+.97*catchLight+.16*saturate(n.y));
    reflection += float3(1,.76,.47)*(1.06*horizon+.48*bevel+.48*rim);
    float3 base = pigment*(.079+.20*light)*(.42+.92*polish);
    return base + pigment*(reflection+shine*1.76)*(.21+1.13*polish);
}

// Matte batches include both the paper stock and the darker dyed bindings.
// The ledgers have exposed pages between their leather covers.
float3 Stationery(float2 surface, float3 p, float3 light, float3 shine,
                  float3 pigment, float rim)
{
    float3 rag = OfficeSample(float2(1,0),surface*3.35);
    float fibre = clamp((rag.g-.50)*2.87,.28,1.38);
    float3 c = pigment*light*(.32+.66*fibre);
    bool ledger = abs(p.x+1.295)<.26 && p.y>.987 && p.y<1.33 && abs(p.z-.2)<.23;
    if (ledger && pigment.r>.48)
    {
        float page = noise2(float2(p.y*380,p.x*3+p.z*4));
        c *= .64+.52*page;
    }
    if (max(pigment.r,pigment.g)<.36)
    {
        float hide = lerp(noise2(surface*232),.5,saturate(length(fwidth(surface))*180));
        c *= .70+.37*hide+.21*noise2(surface*34);
        c += (.025*shine+.018*rim)*(.12+hide);
    }
    // Uneven page edges and storage stains vary from bay to bay.
    if (p.z>1.97 && p.z<2.19 && abs(p.x-1.71)<.72 && p.y>1.137 && p.y<2.50)
    {
        float2 cell = floor((p.xy-float2(1.565,1.12))/float2(.29,.295));
        float age = hash(cell);
        float pageEdge = noise2(float2(8*p.x,194*p.y));
        c *= lerp(float3(.84,.73,.60),float3(1.12,1.14,1.16),age)*(.83+.30*pageEdge);
    }
    // Darken the edge of the dial where the paper slips under the bezel.
    float2 dial = p.xy-float2(-.91,2.445);
    if (abs(p.z-2.439)<.025 && length(dial)<.30)
        c *= 1-.58*smoothstep(.238,.301,length(dial));
    return c;
}

// Local coordinates follow the yaw and tilt during the handoff.
float3 SealingWax(float2 q, float3 light, float3 shine, float3 pigment, float rim)
{
    float r = length(q)*2;
    float wax = noise2(q*34);
    float ring = Bell(r-.79,.07);
    return pigment*(.34+light)*(.87+.25*wax-.48*ring)
        + float3(1,.61,.42)*(.11*shine+.055*rim+.078*Bell(r-.88,.07));
}

float3 LetterPaper(float2 q, float3 light, float3 pigment)
{
    float3 paper = OfficeSample(float2(1,0),q*float2(.89,.54)+.5);
    float edge = smoothstep(.43,.50,max(abs(q.x),abs(q.y)));
    float seal = falloff(q-float2(0,-.054),float2(.11,.17));
    float crease = q.y+.055-abs(q.x)*.98;
    float flap = Bell(crease,.021)*(1-smoothstep(.45,.51,abs(q.x)));
    return pigment*(.65+.57*light)*(.10+1.04*paper)
        *(1-.58*seal-.19*edge-.19*flap);
}
#endif
