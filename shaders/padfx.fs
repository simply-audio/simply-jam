/*{
  "DESCRIPTION": "Pad FX: 40 performance effects, each an fx_* float 0..1 (pad pressure: harder = stronger), all 0 = the picture untouched. Warps (zoom, liquid: the picture flows like water on the mids, mirror, tile, ripple, twirl, pixel, slices, patches: a few random regions pixelate, shove or stretch and jump to new places on every beat and kick, harder = more and stronger patches, drip: columns run down over each bar and snap back on the downbeat, tear: a band torn sideways that jumps on every beat and shoves on the kick, glitch), reads (RGB split, blur, figure lift: the bright parts pushed forward over a darkened room, swelling on the kick, chromatic bloom: bright parts glow with colour fringes, swelling on the mids and kick, neon edges: outlines in a colour that changes every beat over a darkened picture), memory (trails, tunnel, datamosh drag: blocks of the last frame dragged along, a kick lets the live picture back in; echo: a ghost of the picture one beat ago, slit-scan: past the slit the picture streams away, a horizontal slit by default (below it the picture pours downward; slit_dir 1 for the vertical slit streaming sideways), wandering a little each bar (slit_pos, slit_jump) and streaming faster on the lows, colour lag: green and blue run behind red so movement leaves colour trails, a kick snaps them back), grades (invert, mono, hue, posterize, thermal) and finishers (film light leak flaring on kicks and flickering with the highs, film burn: holes burn through the picture with hot orange rims, growing on the lows and flaring on the kick, blackout, scanlines). Eight more: wave (the picture swayed sideways by the shape of the sound wave), contour (brightness drawn as coloured contour lines that climb with the beat, over a darkened picture), halftone (the picture as printed dots that swell on the kick), relief (the picture embossed, lit from a side that changes each beat), glitter (sparkles twinkling yellow to magenta along the outlines, thicker on the kicks and hats), gels (now in magenta, a moment ago in teal, summed as light; the mids push the past further back), rainbow trails (what moves leaves trails that run through the colours) and smoke (bright things trail smoke that rises and curls, faster on the mids). Sits last on every chain, never swapped, so the pads work on whichever look is live.",
  "CREDIT": "audiodev set; maths from the simply-creative FX library (12, 13, 23, 26, 27, 28, 41, 42, 50, 52, 71, 95, 131 …)",
  "CATEGORIES": ["performance-pads", "feedback", "history", "sound", "beat", "pressure"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "wave", "TYPE": "audio" },
    { "NAME": "spectrum", "TYPE": "audioFFT" },
    { "NAME": "amount", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "DESCRIPTION": "a master over every pad: 1 each pad as pressed, 0 the picture untouched whatever is held" },
    { "NAME": "react", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5, "DESCRIPTION": "how much the music moves the pads: 0 holds them still, 0.5 as tuned, 1 twice as much" },
    { "NAME": "fx_zoom", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_liquid", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_mirror", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_tile", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_ripple", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_twirl", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_pixel", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_slices", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_patches", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_drip", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_tear", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_glitch", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_rgb", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_blur", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_lift", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_bloom", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_edges", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_trails", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_tunnel", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_drag", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_echo", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_slit", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_colourlag", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_invert", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_mono", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_hue", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_posterize", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_thermal", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_leak", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_burn", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_blackout", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_scan", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_wave", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_contour", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_halftone", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_relief", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_glitter", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_gels", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_rainbow", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "fx_smoke", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0 },
    { "NAME": "slit_dir", "TYPE": "long", "MIN": 0, "MAX": 1, "DEFAULT": 0, "VALUES": [0, 1], "LABELS": ["horizontal", "vertical"], "DESCRIPTION": "fx_slit: a horizontal slit, the picture pouring down below it, or the vertical slit streaming sideways" },
    { "NAME": "slit_pos", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6, "DESCRIPTION": "fx_slit: where the slit sits (from the bottom, or from the left when vertical)" },
    { "NAME": "slit_jump", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3, "DESCRIPTION": "fx_slit: how far the slit wanders on each bar" },
    { "NAME": "gain", "TYPE": "float", "MIN": 0.25, "MAX": 8.0, "DEFAULT": 1.0 }
  ],
  "PASSES": [
    { "TARGET": "sig", "WIDTH": "2", "HEIGHT": "1", "FLOAT": true, "PERSISTENT": true },
    { "TARGET": "echo", "WIDTH": "$WIDTH / 2", "HEIGHT": "$HEIGHT / 2", "FLOAT": true, "PERSISTENT": true },
    { "TARGET": "lag", "WIDTH": "$WIDTH / 2", "HEIGHT": "$HEIGHT / 2", "FLOAT": true, "PERSISTENT": true },
    { "TARGET": "fb", "PERSISTENT": true },
    {}
  ]
}*/

// ── grab these first ────────────────────────────────────────────────
const float ZOOM_MAX    = 0.45;  // fraction of the frame cut away at full press
const float LIQUID_AMP  = 0.03;  // uv the liquid flow moves the picture at full press
const float DRIP_MAX    = 0.35;  // how far the longest drip runs by the end of a bar at full press
const float BLOOM_R     = 0.035; // bloom radius (uv) at full press
const float EDGE_PX     = 1.5;   // edge detector reach in pixels
const float EDGE_FLOOR  = 0.04;  // luma step under which the neon edges fade out: the camera's grain, not an outline
const float SLIT_SPEED  = 0.006; // uv per frame the past streams away from the slit
const vec2  PATCH_GRID  = vec2(7.0, 4.0); // patches live one per cell of this grid, at most
const float PATCH_SHARE = 0.4;   // share of cells holding a patch at full press (a light press: about 1 in 12)
const float LIFT_GROW   = 0.10;  // how much bigger the lifted figure gets at full press
const vec2  LIFT_SHADOW = vec2(0.012, -0.018); // the lifted figure's shadow falls down-right (y up)
const float DRAG_PX     = 0.010; // uv a datamosh block drags per frame at full press
const float ECHO_DRIFT  = 0.025; // uv the beat's ghost sits off the live picture at full press
const vec3  LEAK_HOT    = vec3(1.0, 0.32, 0.08); // the light leak's colour at its edge …
const vec3  LEAK_CORE   = vec3(1.0, 0.82, 0.40); // … and in its core
const float RIPPLE_AMP  = 0.03;
const float TWIRL_TURNS = 1.2;
const float PIXEL_MAX   = 64.0;  // cells across at full press (fewer = bigger)
const float RGB_MAX     = 0.03;
const float BLUR_MAX    = 0.02;
const vec3  THERMAL_LO  = vec3(0.0, 0.0, 0.05);
const float WAVE_AMP    = 0.08;  // uv the sound wave sways the picture at full press
const float CONTOUR_N   = 9.0;   // contour lines from black to white
const float HALFTONE_ROWS = 70.0; // dot rows a picture height
const float GLITTER_ROWS  = 110.0; // sparkle cells a picture height
const vec3  GEL_NOW     = vec3(1.0, 0.239, 0.431);   // the hackathon bench's gels: now …
const vec3  GEL_PAST    = vec3(0.184, 0.831, 0.769); // … and the past
const float SMOKE_RISE  = 0.0045; // uv a frame the smoke rises at full press
// ──────────────────────────────────────────────────────────────────

// ════ shared: signals ══════════════════════════════════════════════════
vec4 sigPass() {
  vec4 p0 = IMG_NORM_PIXEL(sig, vec2(0.25, 0.5));
  vec4 p1 = IMG_NORM_PIXEL(sig, vec2(0.75, 0.5));
  float dt = mix(clamp(fract(fract(TIME) - p0.b + 1.0), 1.0 / 240.0, 0.1), 1.0 / 60.0, 1.0 - step(1.0, FRAMEINDEX));
  float kL = 1.0 - exp(-6.2832 * 150.0 / 24000.0);   // every other sample: 24 kHz
  float kH = 1.0 - exp(-6.2832 * 600.0 / 24000.0);
  float l1 = 0.0; float l2 = 0.0; float h1 = 0.0; float h2 = 0.0;
  float sl = 0.0; float sm = 0.0;
  for (int i = 0; i < 256; i++) {
    float v = IMG_NORM_PIXEL(wave, vec2((float(i) + 0.25) / 256.0, 0.25)).r * 2.0 - 1.0;
    l1 += kL * (v - l1); l2 += kL * (l1 - l2);
    h1 += kH * (v - h1); h2 += kH * (h1 - h2);
    if (i >= 32) { sl += l2 * l2; float m = h2 - l2; sm += m * m; }
  }
  float bass = sqrt(sl / 224.0) * gain;
  float mids = sqrt(sm / 224.0) * gain;
  float hi = 0.0;
  for (int i = 0; i < 16; i++) {
    hi += IMG_NORM_PIXEL(spectrum, vec2(mix(27.0, 128.0, (float(i) + 0.5) / 16.0) / 256.0, 0.25)).r;
  }
  hi = clamp(hi / 16.0 * 40.0 * gain, 0.0, 1.0);

  if (isf_FragNormCoord.x < 0.5) {
    float env = p0.g; float kick = p0.r; float age = mix(60.0, min(p0.a + dt, 60.0), step(1.0, FRAMEINDEX));
    if (bass > 1.35 * env + 0.012 && age > 0.09) {
      kick = 1.0; env = bass; age = 0.0;
    } else {
      kick *= exp(-dt / 0.15);
      env += (1.0 - exp(-dt / (bass > env ? 0.25 : 0.06))) * (bass - env);
    }
    return vec4(kick, env, fract(TIME), age);
  }
  float lows = clamp(bass / 0.08, 0.0, 1.0);
  float avg = p1.a + (1.0 - exp(-dt / 3.0)) * (mids - p1.a);
  float swell = clamp((mids - avg) / max(avg, 0.004), 0.0, 1.0);
  float a = 1.0 - exp(-dt / 0.08);
  return vec4(mix(p1.r, lows, a), mix(p1.g, swell, 1.0 - exp(-dt / 0.15)), max(hi, p1.b * exp(-dt / 0.1)), avg);
}
vec4 sigA() { return IMG_NORM_PIXEL(sig, vec2(0.25, 0.5)); }
vec4 sigB() { return IMG_NORM_PIXEL(sig, vec2(0.75, 0.5)); }
float kickAge() { return sigA().a; }   // seconds since the last kick (60 = none for a minute)
// react 0.5 is the music as the pads were tuned; 0 holds them still, 1 doubles it.
float reactK() { return 2.0 * react; }
float kickNow() { return reactK() * sigA().r; }
float lowsNow() { return reactK() * sigB().r; }
float midsNow() { return reactK() * sigB().g; }
float highsNow() { return reactK() * sigB().b; }
// ═══════════════════════════════════════════════════════════════════════

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float lumaOf(vec3 c) { return dot(c, vec3(0.2126, 0.7152, 0.0722)); }
vec2 rot(vec2 p, float a) { float c = cos(a); float s = sin(a); return vec2(c * p.x - s * p.y, s * p.x + c * p.y); }
vec3 hueRotate(vec3 c, float turns) {
  float a = 6.2831853 * turns;
  vec3 k = vec3(0.57735);
  return c * cos(a) + cross(k, c) * sin(a) + k * dot(k, c) * (1.0 - cos(a));
}
vec3 ironbow(float t) {
  t = clamp(t, 0.0, 1.0) * 5.0;
  vec3 c0 = THERMAL_LO; vec3 c1 = vec3(0.20, 0.02, 0.45); vec3 c2 = vec3(0.75, 0.05, 0.50);
  vec3 c3 = vec3(1.00, 0.45, 0.05); vec3 c4 = vec3(1.00, 0.85, 0.20); vec3 c5 = vec3(1.0, 1.0, 0.92);
  if (t < 1.0) { return mix(c0, c1, t); }
  if (t < 2.0) { return mix(c1, c2, t - 1.0); }
  if (t < 3.0) { return mix(c2, c3, t - 2.0); }
  if (t < 4.0) { return mix(c3, c4, t - 3.0); }
  return mix(c4, c5, t - 4.0);
}

// Where to read the picture: every geometric pad, in order.
vec2 warpUV(vec2 uv, float kick) {
  float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
  vec2 p = (uv - 0.5) * vec2(aspect, 1.0);
  if (fx_zoom > 0.001) { p *= 1.0 - ZOOM_MAX * fx_zoom * (0.8 + 0.2 * kick); }
  if (fx_liquid > 0.001) {
    // liquid: two layers of folded sines flowing at different speeds; the mids stir it harder
    vec2 w = vec2(sin(p.y * 5.0 + TIME * 0.9 + 1.5 * sin(p.x * 3.0 - TIME * 0.6)),
                  sin(p.x * 4.0 - TIME * 0.7 + 1.5 * sin(p.y * 6.0 + TIME * 0.8)));
    w += 0.5 * vec2(sin(p.y * 11.0 - TIME * 1.3 + 2.0 * w.y), sin(p.x * 9.0 + TIME * 1.1 + 2.0 * w.x));
    p += w * LIQUID_AMP * fx_liquid * (0.6 + 0.8 * midsNow());
  }
  if (fx_twirl > 0.001) {
    float r = length(p);
    p = rot(p, 6.2831853 * TWIRL_TURNS * fx_twirl * smoothstep(0.7, 0.0, r));
  }
  if (fx_ripple > 0.001) {
    float r = length(p);
    p += normalize(p + 1e-5) * RIPPLE_AMP * fx_ripple * sin(40.0 * r - TIME * 10.0) * (0.5 + kick);
  }
  vec2 q = p / vec2(aspect, 1.0) + 0.5;
  if (fx_wave > 0.001) {
    // wave: each row pushed sideways by the sound wave read down the picture; the kick pushes harder
    float w = IMG_NORM_PIXEL(wave, vec2(0.1 + 0.8 * q.y, 0.25)).r * 2.0 - 1.0;
    q.x += w * WAVE_AMP * fx_wave * (0.7 + 0.6 * kick);
  }
  if (fx_mirror > 0.001) { q.x = mix(q.x, 0.5 - abs(q.x - 0.5), step(0.15, fx_mirror)); }
  if (fx_tile > 0.001) { q = fract(q * floor(1.0 + fx_tile * 3.99)); }
  if (fx_pixel > 0.001) {
    float cells = mix(320.0, PIXEL_MAX * 0.25, fx_pixel);
    vec2 cs = vec2(cells, cells / aspect);
    q = (floor(q * cs) + 0.5) / cs;
  }
  if (fx_slices > 0.001) {
    float row = floor(q.y * 18.0);
    q.x += (hash(vec2(row, floor(TIME * 8.0))) - 0.5) * 0.25 * fx_slices * step(0.4, hash(vec2(row, 7.0)));
  }
  if (fx_patches > 0.001) {
    // patches: random rectangles, at most one per grid cell, re-thrown on every beat and every kick;
    // each pixelates, shoves its contents aside, or stretches its left edge across itself
    float age = kickAge();
    float kickSeed = step(age, 30.0) * step(0.001, react) * fract(floor((TIME - age) * 4.0) * 0.6180339) * 977.0;
    float seed = kickSeed + floor(BEAT) * 13.0;
    vec2 off = vec2(hash(vec2(seed, 1.0)), hash(vec2(seed, 2.0)));
    vec2 g = q * PATCH_GRID + off;
    vec2 cell = floor(g);
    vec2 f = g - cell;
    float pick = step(hash(cell + seed), mix(0.08, PATCH_SHARE, fx_patches));
    vec2 lo = vec2(hash(cell + seed + 3.1), hash(cell + seed + 4.7)) * 0.45;
    vec2 hi = lo + 0.3 + 0.25 * vec2(hash(cell + seed + 5.3), hash(cell + seed + 6.9));
    float inside = pick * step(lo.x, f.x) * step(f.x, hi.x) * step(lo.y, f.y) * step(f.y, hi.y);
    if (inside > 0.5) {
      float kind = hash(cell + seed + 8.2);
      float s = fx_patches * (0.6 + 0.4 * kick);
      if (kind < 0.4) {
        float cells = mix(90.0, 10.0, s);
        vec2 cs = vec2(cells, cells / aspect);
        q = (floor(q * cs) + 0.5) / cs;
      } else if (kind < 0.7) {
        q += (vec2(hash(cell + seed + 9.4), hash(cell + seed + 10.1)) - 0.5) * 0.18 * s;
      } else {
        float edge = (cell.x + lo.x - off.x) / PATCH_GRID.x;
        float row = floor(q.y * RENDERSIZE.y / 3.0);
        q.x = mix(q.x, edge, s) + (hash(vec2(row, floor(TIME * 15.0))) - 0.5) * 0.01 * s;
      }
    }
  }
  if (fx_drip > 0.001) {
    // drip: each column runs down by its own length over the bar (the lows lengthen it) and snaps back on the downbeat
    float cx = q.x * 90.0;
    float c0 = hash(vec2(floor(cx), 3.0));
    float c1 = hash(vec2(floor(cx) + 1.0, 3.0));
    float len = mix(c0 * c0, c1 * c1, smoothstep(0.0, 1.0, fract(cx)));
    q.y += DRIP_MAX * fx_drip * len * smoothstep(0.0, 1.0, BAR_PHASE) * (0.6 + 0.6 * lowsNow());
  }
  if (fx_tear > 0.001) {
    // tear: one band torn sideways; a new place and direction every beat, shoved harder on the kick, rolling inside
    float bt = floor(BEAT);
    float h = 0.04 + 0.12 * fx_tear;
    float band = 1.0 - smoothstep(0.8 * h, h, abs(q.y - hash(vec2(bt, 21.0))));
    float line = floor(q.y * RENDERSIZE.y / 2.0);
    float shove = (hash(vec2(bt, 22.0)) - 0.5) * 0.4 * fx_tear * (0.6 + 0.6 * kick)
                + (hash(vec2(line, floor(TIME * 30.0))) - 0.5) * 0.02 * fx_tear;
    q += band * vec2(shove, 0.02 * fx_tear * sin(TIME * 7.0));
  }
  if (fx_glitch > 0.001) {
    vec2 b = floor(q * vec2(12.0, 8.0));
    float h = hash(b + floor(TIME * 10.0));
    float on = step(1.0 - 0.35 * fx_glitch * (0.5 + kick), h);
    q += on * (vec2(hash(b + 3.1), hash(b + 5.7)) - 0.5) * 0.2;
  }
  return q;
}

vec3 readAt(vec2 q) {
  vec3 c = IMG_NORM_PIXEL(inputImage, q).rgb;
  if (fx_rgb > 0.001) {
    vec2 d = (q - 0.5) * RGB_MAX * fx_rgb * 4.0;
    c = vec3(IMG_NORM_PIXEL(inputImage, q + d).r, c.g, IMG_NORM_PIXEL(inputImage, q - d).b);
  }
  if (fx_blur > 0.001) {
    vec3 acc = c;
    for (int i = 0; i < 12; i++) {
      float a = float(i) * 2.39996;
      float r = sqrt((float(i) + 0.5) / 12.0) * BLUR_MAX * fx_blur;
      acc += IMG_NORM_PIXEL(inputImage, q + vec2(cos(a), sin(a) * RENDERSIZE.x / max(RENDERSIZE.y, 1.0)) * r).rgb;
    }
    c = acc / 13.0;
  }
  return c;
}

// Figure lift, depth-free: the bright parts (taken as near) grow toward the viewer and cast a
// shadow, the rest of the room dims. The kick swells the lift.
float liftKey(vec2 q) { return smoothstep(0.35, 0.65, lumaOf(IMG_NORM_PIXEL(inputImage, q).rgb)); }
vec3 lift(vec2 q, vec3 c, float kick) {
  float s = 1.0 - LIFT_GROW * fx_lift * (0.7 + 0.3 * kick);
  vec2 ql = (q - 0.5) * s + 0.5;
  vec3 cl = readAt(ql);
  float key = smoothstep(0.35, 0.65, lumaOf(cl));
  float shadow = liftKey((q - LIFT_SHADOW * fx_lift - 0.5) * s + 0.5);
  vec3 room = c * (1.0 - 0.6 * fx_lift * shadow) * (1.0 - 0.35 * fx_lift);
  return mix(room, cl * (1.0 + 0.2 * fx_lift * kick), key * smoothstep(0.0, 0.2, fx_lift));
}

// Film light leak: two warm soft sources wandering along the left and top edges,
// flaring on the kick and flickering with the highs; screened over the picture.
vec3 leak(vec2 uv, float kick, float hi) {
  float t = TIME * 0.07;
  vec2 a = vec2(-0.05 + 0.12 * sin(t * 1.3), 0.3 + 0.25 * (1.0 + sin(t)));
  vec2 b = vec2(0.2 + 0.3 * (1.0 + sin(t * 0.7 + 2.0)), 1.05);
  vec2 da = (uv - a) * vec2(2.2, 0.9);
  vec2 db = (uv - b) * vec2(0.8, 2.6);
  float la = exp(-3.0 * dot(da, da));
  float lb = exp(-3.0 * dot(db, db));
  vec3 col = mix(LEAK_HOT, LEAK_CORE, la) * la + LEAK_HOT * lb * 0.8;
  return col * (0.55 + 0.45 * kick + 0.25 * hi * (0.5 + 0.5 * sin(TIME * 40.0)));
}

// Chromatic bloom: the bright parts spread into a glow, red reaching furthest and blue least.
vec3 bloom(vec2 q, vec3 c, float kick) {
  float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
  vec3 acc = vec3(0.0);
  for (int i = 0; i < 10; i++) {
    float a = float(i) * 2.39996;
    vec2 o = vec2(cos(a), sin(a) * aspect) * sqrt((float(i) + 0.5) / 10.0) * BLOOM_R * (0.5 + 0.5 * fx_bloom);
    acc.r += max(IMG_NORM_PIXEL(inputImage, q + o * 1.25).r - 0.55, 0.0);
    acc.g += max(IMG_NORM_PIXEL(inputImage, q + o).g - 0.55, 0.0);
    acc.b += max(IMG_NORM_PIXEL(inputImage, q + o * 0.8).b - 0.55, 0.0);
  }
  return c + acc / 10.0 * 3.0 * fx_bloom * (0.6 + 0.8 * midsNow() + 0.4 * kick);
}

// Neon edges: the picture's outlines lit in one colour that moves on every beat, over a darkened picture.
vec3 edges(vec2 q, vec3 c, float kick) {
  vec2 px = EDGE_PX / max(RENDERSIZE, vec2(1.0));
  // four diagonal reads, each landing between pixels so the texture filter averages a 2x2 block:
  // a difference across the pair on each side halves the sensor's noise and keeps a real edge's full step
  float tl = lumaOf(IMG_NORM_PIXEL(inputImage, q + vec2(-px.x, px.y)).rgb);
  float tr = lumaOf(IMG_NORM_PIXEL(inputImage, q + px).rgb);
  float bl = lumaOf(IMG_NORM_PIXEL(inputImage, q - px).rgb);
  float br = lumaOf(IMG_NORM_PIXEL(inputImage, q + vec2(px.x, -px.y)).rgb);
  float lx = (tr + br - tl - bl) * 0.5;
  float ly = (tl + tr - bl - br) * 0.5;
  float g = length(vec2(lx, ly));
  // steps the size of the grain fade out softly; anything clearly above it is lit exactly as strongly as before
  float e = clamp(g * 6.0, 0.0, 1.0) * smoothstep(0.5 * EDGE_FLOOR, 1.5 * EDGE_FLOOR, g);
  vec3 neon = clamp(hueRotate(vec3(1.0, 0.15, 0.6), fract(floor(BEAT) * 0.381966)), 0.0, 1.0);
  vec3 lit = c * 0.25 + neon * e * (1.0 + 0.6 * kick + 0.5 * highsNow());
  return mix(c, lit, fx_edges);
}

// Film burn: holes eat through the picture where a slow noise field falls under the press,
// rimmed hot orange over a scorched edge; the lows widen them and the kick flares the rims.
float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}
vec3 burn(vec2 uv, vec3 c, float kick) {
  vec2 p = uv * vec2(RENDERSIZE.x / max(RENDERSIZE.y, 1.0), 1.0);
  float t = TIME * 0.05;
  float n = 0.6 * vnoise(p * 3.0 + vec2(t, -t)) + 0.3 * vnoise(p * 7.0 - vec2(t * 1.7, 0.0)) + 0.1 * vnoise(p * 17.0);
  float d = n - (0.55 * fx_burn + 0.05 * fx_burn * lowsNow());
  float on = smoothstep(0.0, 0.15, fx_burn);
  float hole = 1.0 - smoothstep(-0.01, 0.0, d);
  float rim = (1.0 - smoothstep(0.0, 0.05, d)) * (1.0 - hole);
  float scorch = 1.0 - smoothstep(0.0, 0.15, d);
  c = mix(c, c * vec3(0.55, 0.35, 0.2), scorch * 0.7 * on);
  c = mix(c, vec3(1.0, 0.45, 0.1) * (1.2 + kick), rim * on);
  return mix(c, vec3(1.0, 0.95, 0.85), hole * on);
}

// Contour: brightness as coloured iso-lines climbing with the beat, over a darkened picture.
vec3 contour(vec2 q, vec3 c, float kick) {
  vec2 px = 1.5 / max(RENDERSIZE, vec2(1.0));
  // brightness a little blurred (camera grain would draw its own lines), and its slope
  float lr = lumaOf(IMG_NORM_PIXEL(inputImage, q + vec2(px.x, 0.0)).rgb);
  float ll = lumaOf(IMG_NORM_PIXEL(inputImage, q - vec2(px.x, 0.0)).rgb);
  float lu = lumaOf(IMG_NORM_PIXEL(inputImage, q + vec2(0.0, px.y)).rgb);
  float ld = lumaOf(IMG_NORM_PIXEL(inputImage, q - vec2(0.0, px.y)).rgb);
  float l = 0.25 * (lr + ll + lu + ld);
  float v = l * CONTOUR_N + BEAT * 0.25;
  float f = fract(v);
  // a line about two pixels wide wherever it falls: its width in level units follows the slope
  float w = clamp(length(vec2(lr - ll, lu - ld)) * 0.5 * CONTOUR_N * 1.3, 0.001, 0.45);
  float line = 1.0 - smoothstep(w * 0.5, w, min(f, 1.0 - f));
  vec3 col = clamp(hueRotate(vec3(1.0, 0.2, 0.5), fract(floor(v) * 0.13 + floor(BAR) * 0.07)), 0.0, 1.0);
  vec3 lit = c * 0.2 + col * line * (0.9 + 0.6 * kick);
  return mix(c, lit, fx_contour);
}

// Halftone: printed dots on a fixed 45° screen, sized by brightness, swelling on the kick.
vec3 halftone(vec2 q, vec3 c, float kick) {
  float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
  vec2 p = rot(q * vec2(aspect, 1.0) * HALFTONE_ROWS, 0.785398);
  vec2 id = floor(p) + 0.5;
  vec2 centre = rot(id, -0.785398) / HALFTONE_ROWS / vec2(aspect, 1.0);
  vec3 cc = IMG_NORM_PIXEL(inputImage, centre).rgb;
  float r = sqrt(lumaOf(cc)) * 0.62 * (1.0 + 0.25 * kick);
  float d = length(p - id);
  float dotm = 1.0 - smoothstep(r - 0.08, r + 0.02, d);
  vec3 ink = clamp(cc * 1.35, 0.0, 1.0);
  vec3 printed = mix(vec3(0.03), ink, dotm);
  return mix(c, printed, smoothstep(0.0, 0.35, fx_halftone));
}

// Relief: the picture embossed, lit from a side picked anew on each beat (never turning).
vec3 relief(vec2 q, vec3 c, float kick) {
  vec2 px = 2.0 / max(RENDERSIZE, vec2(1.0));
  float gx = lumaOf(IMG_NORM_PIXEL(inputImage, q + vec2(px.x, 0.0)).rgb) - lumaOf(IMG_NORM_PIXEL(inputImage, q - vec2(px.x, 0.0)).rgb);
  float gy = lumaOf(IMG_NORM_PIXEL(inputImage, q + vec2(0.0, px.y)).rgb) - lumaOf(IMG_NORM_PIXEL(inputImage, q - vec2(0.0, px.y)).rgb);
  float side = floor(hash(vec2(floor(BEAT), 41.0)) * 3.0);
  vec2 L = side < 0.5 ? vec2(-0.8, 0.6) : (side < 1.5 ? vec2(0.8, 0.6) : vec2(0.0, 1.0));
  float k = 5.0 * (1.0 + 0.8 * kick);
  float shade = clamp(0.55 + dot(vec2(gx, gy), L) * k, 0.0, 1.5);
  vec3 embossed = c * (0.35 + 0.9 * shade) + vec3(0.25) * pow(max(shade - 0.9, 0.0), 2.0);
  return mix(c, embossed, fx_relief);
}

// Glitter: sparkles twinkling along the outlines, yellow when born, magenta as they die.
vec3 glitter(vec2 q, vec3 c, float kick) {
  float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
  vec2 g = q * vec2(aspect, 1.0) * GLITTER_ROWS;
  vec2 cell = floor(g);
  vec2 centre = (cell + 0.5) / GLITTER_ROWS / vec2(aspect, 1.0);
  // the outline, read a cell wide so the sparkles lie in a band along it
  vec2 px = vec2(1.0 / aspect, 1.0) / GLITTER_ROWS;
  float lx = lumaOf(IMG_NORM_PIXEL(inputImage, centre + vec2(px.x, 0.0)).rgb) - lumaOf(IMG_NORM_PIXEL(inputImage, centre - vec2(px.x, 0.0)).rgb);
  float ly = lumaOf(IMG_NORM_PIXEL(inputImage, centre + vec2(0.0, px.y)).rgb) - lumaOf(IMG_NORM_PIXEL(inputImage, centre - vec2(0.0, px.y)).rgb);
  float e = smoothstep(0.06, 0.2, length(vec2(lx, ly)));
  float hats = highsNow();
  float t = floor(TIME * (10.0 + 10.0 * hats));
  float born = hash(cell + 0.173 * t);
  float on = e * step(born, fx_glitter * (0.55 + 0.3 * kick + 0.3 * hats));
  float d = length(fract(g) - 0.5);
  float dotm = 1.0 - smoothstep(0.25, 0.45 + 0.05 * kick, d);
  vec3 col = mix(vec3(1.0, 0.15, 0.9), vec3(1.0, 0.95, 0.1), hash(cell + t * 0.37));
  return mix(c, col, on * dotm);
}

// Gels: now in magenta, the lagged past in teal, summed as light (the hackathon bench).
vec3 gels(vec2 q, vec3 c, float kick) {
  vec3 past = IMG_NORM_PIXEL(lag, q).rgb;
  vec3 sum = c * GEL_NOW * lumaOf(c) + past * GEL_PAST * lumaOf(past);
  vec3 lit = 1.0 - exp(-sum * (2.2 + 0.8 * kick));
  return mix(c, lit, fx_gels);
}

vec3 grade(vec3 c, float kick) {
  if (fx_hue > 0.001) { c = clamp(hueRotate(c, fx_hue + 0.1 * kick * fx_hue), 0.0, 1.0); }
  if (fx_posterize > 0.001) {
    float steps = mix(12.0, 2.0, fx_posterize);
    c = mix(c, floor(c * steps + 0.5) / steps, smoothstep(0.0, 0.1, fx_posterize));
  }
  if (fx_thermal > 0.001) { c = mix(c, ironbow(lumaOf(c) * 1.2 + 0.2 * kick), fx_thermal); }
  if (fx_mono > 0.001) {
    float l = lumaOf(c);
    c = mix(c, vec3(clamp((l - 0.5) * (1.0 + fx_mono) + 0.5, 0.0, 1.0)), fx_mono);
  }
  if (fx_invert > 0.001) { c = mix(c, 1.0 - c, fx_invert); }
  return c;
}

void main() {
  vec2 uv = isf_FragNormCoord;
  if (PASSINDEX == 0.0) { gl_FragColor = sigPass(); return; }
  float kick = kickNow();

  if (PASSINDEX == 1.0) {
    // echo: hold the incoming picture from the start of the beat; alpha keeps the phase to spot the wrap
    vec4 held = IMG_NORM_PIXEL(echo, uv);
    float take = max(step(PHASE + 0.5, held.a), 1.0 - step(1.0, FRAMEINDEX));
    gl_FragColor = vec4(mix(held.rgb, IMG_NORM_PIXEL(inputImage, uv).rgb, take), PHASE);
    return;
  }

  if (PASSINDEX == 2.0) {
    // lag: the incoming picture followed slowly (alpha keeps fract(TIME) for the frame time); the mids slow it
    vec4 prev = IMG_NORM_PIXEL(lag, uv);
    float dt = clamp(fract(fract(TIME) - prev.a + 1.0), 1.0 / 240.0, 0.1);
    float tau = 0.12 + 0.6 * midsNow();
    float k = max(1.0 - exp(-dt / tau), 1.0 - step(1.0, FRAMEINDEX));
    gl_FragColor = vec4(mix(prev.rgb, IMG_NORM_PIXEL(inputImage, uv).rgb, k), fract(TIME));
    return;
  }

  if (PASSINDEX == 3.0) {
    vec2 q = warpUV(uv, kick);
    vec3 c = readAt(q);
    if (fx_lift > 0.001) { c = lift(q, c, kick); }
    if (fx_bloom > 0.001) { c = bloom(q, c, kick); }
    if (fx_edges > 0.001) { c = edges(q, c, kick); }
    if (fx_relief > 0.001) { c = relief(q, c, kick); }
    if (fx_contour > 0.001) { c = contour(q, c, kick); }
    if (fx_halftone > 0.001) { c = halftone(q, c, kick); }
    if (fx_gels > 0.001) { c = gels(q, c, kick); }
    if (fx_glitter > 0.001) { c = glitter(q, c, kick); }
    c = grade(c, kick);
    // feedback: trails keep the brighter past, the tunnel pulls it inward and turns it
    if (fx_trails > 0.001) {
      vec3 prev = IMG_NORM_PIXEL(fb, uv).rgb;
      c = max(c, prev * mix(0.6, 0.97, fx_trails));
    }
    if (fx_tunnel > 0.001) {
      vec2 p = rot(uv - 0.5, 0.03 * fx_tunnel) * (1.0 - 0.06 * fx_tunnel) + 0.5;
      vec3 prev = IMG_NORM_PIXEL(fb, p).rgb;
      float keep = mix(0.0, 0.92, fx_tunnel) * (1.0 - 0.6 * smoothstep(0.15, 0.6, lumaOf(c)));
      c = mix(c, prev, keep);
    }
    if (fx_drag > 0.001) {
      // datamosh drag: each block drags the last frame its own way (new ways every beat); a kick lets the live picture in
      float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
      vec2 cell = floor(uv * vec2(24.0, 24.0 / aspect));
      float bt = floor(BEAT);
      vec2 dir = vec2(hash(cell + bt), hash(cell + bt + 17.3)) - 0.5;
      vec3 prev = IMG_NORM_PIXEL(fb, uv - dir * 2.0 * DRAG_PX * fx_drag).rgb;
      float keep = fx_drag * 0.96 * (1.0 - 0.85 * kick) * step(0.25, hash(cell + 3.7 + bt));
      c = mix(c, prev, keep);
    }
    if (fx_slit > 0.001) {
      // slit-scan: right of the slit the last frame streams away sideways, so the slit's column smears out;
      // the slit jumps every bar, the lows speed the stream
      // horizontal (the default): below the slit the last frame pours downward, so the slit's row runs down the picture
      float at = clamp(slit_pos + (hash(vec2(floor(BAR), 31.0)) - 0.5) * 0.6 * slit_jump, 0.05, 0.95);
      float sp = SLIT_SPEED * (0.6 + 0.8 * lowsNow());
      if (slit_dir < 0.5) {
        vec3 prev = IMG_NORM_PIXEL(fb, uv + vec2(0.0, sp * RENDERSIZE.x / max(RENDERSIZE.y, 1.0))).rgb;
        c = mix(c, prev, (1.0 - smoothstep(at - 0.01, at, uv.y)) * fx_slit);
      } else {
        vec3 prev = IMG_NORM_PIXEL(fb, uv - vec2(sp, 0.0)).rgb;
        c = mix(c, prev, smoothstep(at, at + 0.01, uv.x) * fx_slit);
      }
    }
    if (fx_colourlag > 0.001) {
      // colour lag: green and blue run behind red, so movement leaves colour trails; a kick snaps them back
      vec3 prev = IMG_NORM_PIXEL(fb, uv).rgb;
      float k = fx_colourlag * (1.0 - 0.5 * kick);
      c.g = mix(c.g, prev.g, 0.8 * k);
      c.b = mix(c.b, prev.b, 0.95 * k);
    }
    if (fx_echo > 0.001) {
      // echo: the picture from one beat ago, offset a little, brightest early in the beat
      float bt = floor(BEAT);
      vec2 off = (vec2(hash(vec2(bt, 4.0)), hash(vec2(bt, 9.0))) - 0.5) * 2.0 * ECHO_DRIFT * fx_echo;
      vec3 g = IMG_NORM_PIXEL(echo, uv + off).rgb;
      float a = fx_echo * mix(1.0, 0.35, PHASE);
      c = mix(c, max(c, g), a);
      c = mix(c, g, 0.3 * a);
    }
    if (fx_rainbow > 0.001) {
      // rainbow trails: the brighter past kept, its colour turned a little each frame, so what moves leaves a spectrum behind
      vec3 prev = IMG_NORM_PIXEL(fb, uv).rgb;
      vec3 turned = clamp(hueRotate(prev, 0.035 + 0.05 * kick), 0.0, 1.0) * mix(0.7, 0.95, fx_rainbow);
      // only where the past is brighter than now (something moved away), so still things keep their colour
      float trail = smoothstep(0.01, 0.06, dot(turned - c, vec3(0.3333)));   // the sum: turning a colour keeps it
      c = mix(c, turned, trail);
    }
    if (fx_smoke > 0.001) {
      // smoke: the brighter past rises and curls, greying as it goes; the mids lift it faster
      float rise = SMOKE_RISE * (0.6 + 0.9 * midsNow());
      vec2 curl = vec2(sin(uv.y * 23.0 + TIME * 1.7) + 0.5 * sin(uv.y * 57.0 - TIME * 2.3), 0.0) * 0.0025;
      vec3 prev = IMG_NORM_PIXEL(fb, uv - vec2(curl.x, rise)).rgb;
      float l = lumaOf(prev);
      vec3 smoke = mix(prev, vec3(l) * vec3(0.95, 0.97, 1.0), 0.35) * mix(0.8, 0.955, fx_smoke);
      c = max(c, smoke);
    }
    gl_FragColor = vec4(c, 1.0);
    return;
  }

  vec3 c = IMG_NORM_PIXEL(fb, uv).rgb;
  if (fx_scan > 0.001) {
    float line = 0.5 + 0.5 * sin((isf_FragNormCoord.y * RENDERSIZE.y) * 3.14159 * 0.5);
    c *= 1.0 - 0.6 * fx_scan * line;
    c *= 1.0 + 0.3 * fx_scan * (hash(vec2(floor(TIME * 30.0), 1.0)) - 0.5);
  }
  if (fx_burn > 0.001) { c = burn(uv, c, kick); }
  if (fx_leak > 0.001) {
    vec3 l = clamp(leak(uv, kick, highsNow()) * fx_leak * 1.4, 0.0, 1.0);
    c = 1.0 - (1.0 - c) * (1.0 - l);
    c += vec3(0.04, 0.015, 0.0) * fx_leak;
  }
  if (fx_blackout > 0.001) { c *= 1.0 - fx_blackout; }
  gl_FragColor = vec4(mix(IMG_NORM_PIXEL(inputImage, uv).rgb, clamp(c, 0.0, 1.0), amount), 1.0);
}
