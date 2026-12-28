// The Vanishing Record. The resting stack is a still. All airborne paper is
// drawn in the same 1672 x 941 coordinate system as the reference.
const recordArt = (() => {
  const canvas = document.querySelector('#record canvas');
  const gl = canvas.getContext('webgl2', {alpha:true, antialias:true, premultipliedAlpha:true});
  const period = 16;
  const reduced = matchMedia('(prefers-reduced-motion: reduce)');
  let active = false, preference, request, last, seconds = 0;

  const header = `#version 300 es
    precision highp float;
    uniform float phase, layer, scale;
    uniform sampler2D grain;
    const vec2 size = vec2(1672.,941.);
    float noise(vec2 p) { return textureLod(grain,p/512.,0.).r - .5; }
    float rough(vec2 p) {
      return noise(p) + .52*noise(p*2.31) + .29*noise(p*5.2) + .18*noise(p*14.);
    }
    // A tilted, curled sheet. A wave travels from one short edge to the
    // other. The surface and newly released flecks use the same positions.
    vec3 surface(vec2 uv) {
      float u=uv.x, v=uv.y-.5;
      bool top=layer==2., back=layer==0.;
      float t=phase+layer*2.;
      float wind=6.1*u-2.*phase+layer;
      float bend=sin(wind+.48*sin(t));
      float twist=(top?2.0:2.8)*u+(top?2.68:back?2.76:1.49)+.52*sin(t)+.35*bend;
      float width=top?288.:292.;
      float lift=1.-cos(t);
      vec3 p;
      if(top) {
        p=vec3(1050.+469.*u+32.*sin(t),466.-292.*u-35.*lift,0.);
      } else if(back) {
        p=vec3(1060.+478.*u,580.-248.*u-18.*lift,0.);
      } else {
        p=vec3(817.+588.*u+22.*sin(t),568.-180.*u-33.*lift,0.);
      }
      p.y+=29.*bend+11.*sin(10.*u+phase)+26.*(u-.5)*sin(t);
      p.z+=42.*cos(wind);
      p+=width*v*vec3(.59+.12*cos(t),.61*sin(twist)-.26,cos(twist));
      p.y+=v*v*105.*cos(5.*u+phase)+9.*sin(11.*v+wind)*(u*u+.3);
      p.y+=1.8*sin(23.*u+11.*v+t)+.9*sin(45.*u-26.*v+phase);
      p.z+=28.*sin(3.*v+wind);
      return p;
    }
    vec4 project(vec3 p) {
      return vec4((p.xy/size*2.-1.)*vec2(1.,-1.),-p.z/500.,1.);
    }
    // The same threshold governs particle birth and the eroding paper edge.
    float remaining(vec2 uv) {
      float h = layer==0. ? -.07+.14*sin(phase) :
                layer==1. ? .30-.42*cos(phase-.84) : .50-.66*cos(phase+1.24);
      return uv.x + .22*(uv.y-.5) - h + .17*rough(uv*vec2(12.,6.)+layer*21.);
    }
  `;
  const sheetVertex = header + `
    in vec2 coord;
    out vec2 uv;
    out vec3 world;
    void main() {
      uv=coord;
      world=surface(uv);
      gl_Position=project(world);
    }`;
  const sheetFragment = header + `
    in vec2 uv;
    in vec3 world;
    out vec4 color;
    void main() {
      vec2 xy=uv*vec2(640.,260.);
      float fiber=noise(xy*.91);
      float wrinkle=rough(xy*.034);
      float fringe=rough(xy*.17);
      vec2 border=min(uv,1.-uv)*vec2(640.,260.);
      float edge=min(border.x,border.y)-3.3+2.*fringe+3.8*wrinkle;
      float torn=remaining(uv)+.044*fringe+.019*fiber;
      vec3 n=normalize(cross(dFdx(world),dFdy(world)));
      if(min(edge,torn)<0.) discard;
      float beam=exp(-pow(abs((world.x-1080.)/390.),2.));
      float turn=abs(dot(n,normalize(vec3(-.72,-.64,.48))));
      float crease=abs(sin(3.*wrinkle+xy.x*.034+xy.y*.045));
      float linen=.075*wrinkle+.095*fiber+.065*fringe+.079*pow(crease,26.);
      float light=.32+.34*beam+.32*turn+.15*pow(1.-abs(n.z),3.)+linen;
      if(layer==0.) light*=.64;
      vec3 paper=mix(vec3(.57,.64,.70),vec3(1.,.925,.81),.64+.26*beam);
      vec3 rgb=paper*light;
      float rim=max(1.-smoothstep(.2,2.5,edge),1.-smoothstep(.002,.023,torn));
      rgb+=vec3(.36,.315,.24)*rim;
      float alpha=clamp(.74+.18*turn+.2*rim+.12*linen,.4,1.);
      color=vec4(rgb,alpha);
    }`;
  const dustVertex = header + `
    in vec4 seed;
    out vec4 tint;
    out float angle;
    void main() {
      float a=seed.z, b=seed.w, t=phase+6.283*a;
      float radius, opacity;
      vec3 p;
      if(layer<0.) {
        // Diffuse motes rising through the light, fading at either end.
        float s=fract(seed.y+phase/6.2831853);
        p=vec3(635.+882.*seed.x+50.*sin(t+s*3.),763.-820.*s,0.);
        radius=1.1+3.2*pow(a,7.);
        opacity=.69*sin(3.14159*s)*(.52+.48*sin(phase*3.+b*65.));
        opacity*=smoothstep(640.,985.,p.x);
      } else {
        float loss=-remaining(seed.xy);
        float s=clamp((loss+.028)/(.29+.40*a),0.,1.);
        p=surface(seed.xy);
        // Angular drag, variable lift and crosswind disperse detached pieces.
        p.y-=s*(106.+246.*a)+s*s*68.;
        p.x+=s*(195.*(seed.x-.82)+93.*sin(2.*phase+7.*b+3.*s));
        p.z+=82.*s*cos(t);
        radius=(1.3+2.3*a+pow(b,230.)*52.)*(1.-.51*s);
        opacity=smoothstep(0.,.08,s)*(1.-smoothstep(.42,1.,s))*(.51+.43*a);
      }
      gl_Position=project(p);
      gl_PointSize=max(1.,radius*scale);
      angle=t*2.+b*18.;
      opacity*=smoothstep(810.,940.,p.x+max(0.,p.y-260.));
      tint=vec4(mix(vec3(.84,.69,.52),vec3(1.,.98,.9),b),opacity);
    }`;
  const dustFragment = header + `
    in vec4 tint;
    in float angle;
    out vec4 color;
    void main() {
      vec2 q=gl_PointCoord-.5;
      float c=cos(angle),s=sin(angle);
      q=mat2(c,s,-s,c)*q;
      q.y*=1.1+1.9*abs(c);
      float d=abs(q.x)+abs(q.y+.09*sin(8.*q.x+angle));
      float mask=1.-smoothstep(.38,.50,d);
      color=vec4(tint.rgb*(.9+.1*sin(12.*q.x+angle)),tint.a*mask);
    }`;

  function program(vs,fs,data,components) {
    const id = gl.createProgram();
    for (const [type,source] of [[gl.VERTEX_SHADER,vs],[gl.FRAGMENT_SHADER,fs]]) {
      const shader = gl.createShader(type);
      gl.shaderSource(shader,source);
      gl.compileShader(shader);
      if (!gl.getShaderParameter(shader,gl.COMPILE_STATUS)) throw Error(gl.getShaderInfoLog(shader));
      gl.attachShader(id,shader);
      gl.deleteShader(shader);
    }
    gl.linkProgram(id);
    if (!gl.getProgramParameter(id,gl.LINK_STATUS)) throw Error(gl.getProgramInfoLog(id));
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER,gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER,new Float32Array(data),gl.STATIC_DRAW);
    const pos = gl.getAttribLocation(id,components===2?'coord':'seed');
    gl.enableVertexAttribArray(pos);
    gl.vertexAttribPointer(pos,components,gl.FLOAT,false,0,0);
    const uniform = key => gl.getUniformLocation(id,key);
    return {id,vao,phase:uniform('phase'),layer:uniform('layer'),scale:uniform('scale')};
  }

  let page, dust, indexCount;
  function build() {
    let state = 1947;
    function random() {
      state = (Math.imul(state,1664525)+1013904223)>>>0;
      return state/4294967296;
    }
    gl.bindTexture(gl.TEXTURE_2D,gl.createTexture());
    gl.texImage2D(gl.TEXTURE_2D,0,gl.R8,512,512,0,gl.RED,gl.UNSIGNED_BYTE,
      Uint8Array.from({length:512*512},()=>random()*256));
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.LINEAR);
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MAG_FILTER,gl.LINEAR);
    const vertices=[], indices=[];
    const w=96,h=42;
    for (let j=0;j<=h;j++) for(let i=0;i<=w;i++) {
      vertices.push(i/w,j/h);
      if (i<w && j<h) {
        const k=j*(w+1)+i;
        indices.push(k,k+1,k+w+1,k+1,k+w+2,k+w+1);
      }
    }
    page=program(sheetVertex,sheetFragment,vertices,2);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER,gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER,new Uint16Array(indices),gl.STATIC_DRAW);
    indexCount=indices.length;
    dust=program(dustVertex,dustFragment,Array.from({length:4*11000},random),4);
    gl.enable(gl.BLEND);
    gl.blendFuncSeparate(gl.SRC_ALPHA,gl.ONE_MINUS_SRC_ALPHA,gl.ONE,gl.ONE_MINUS_SRC_ALPHA);
  }

  function bind(obj,layer) {
    gl.useProgram(obj.id);
    gl.bindVertexArray(obj.vao);
    gl.uniform1f(obj.phase,2*Math.PI*(seconds%period)/period);
    gl.uniform1f(obj.layer,layer);
    gl.uniform1f(obj.scale,canvas.width/1672);
  }
  function draw(time) {
    seconds=time;
    if (!gl || !page || gl.isContextLost()) return;
    gl.clear(gl.COLOR_BUFFER_BIT|gl.DEPTH_BUFFER_BIT);
    for(let layer=0;layer<3;layer++) {
      gl.clear(gl.DEPTH_BUFFER_BIT);
      gl.enable(gl.DEPTH_TEST);
      bind(page,layer);
      gl.drawElements(gl.TRIANGLES,indexCount,gl.UNSIGNED_SHORT,0);
      gl.disable(gl.DEPTH_TEST);
      bind(dust,layer);
      gl.drawArrays(gl.POINTS,0,11000);
    }
    bind(dust,-1);
    gl.drawArrays(gl.POINTS,0,6200);
  }
  function resize() {
    if (!active || !gl || !canvas.clientWidth) return;
    const ratio=Math.min(devicePixelRatio,2400/canvas.clientWidth);
    canvas.width=Math.round(canvas.clientWidth*ratio);
    canvas.height=Math.round(canvas.clientHeight*ratio);
    gl.viewport(0,0,canvas.width,canvas.height);
    draw(seconds);
  }
  function tick(now) {
    if (last!==undefined) draw((seconds+Math.min(.1,(now-last)/1000))%period);
    last=now;
    request=requestAnimationFrame(tick);
  }
  function sync() {
    cancelAnimationFrame(request);
    last=undefined;
    if (!active || document.hidden || !gl || !page || gl.isContextLost()) return;
    resize();
    if (art.motion) request=requestAnimationFrame(tick);
  }
  const art = {
    show(visible) { active=visible; sync(); },
    get motion() { return !!page && (preference ?? !reduced.matches); },
    set motion(on) { preference=on; sync(); },
    // Deterministic rendering for offline capture and seam inspection.
    frame(time) { cancelAnimationFrame(request); draw(time); }
  };
  if (gl) {
    try { build(); } catch(error) { page=null; console.warn(error); }
    new ResizeObserver(resize).observe(canvas);
    canvas.addEventListener('webglcontextlost',e=>{e.preventDefault();sync()});
    canvas.addEventListener('webglcontextrestored',()=>{build();sync()});
  }
  reduced.addEventListener('change',sync);
  document.addEventListener('visibilitychange',sync);
  return art;
})();
