/*{
  "DESCRIPTION": "Picture in picture: a second picture (the image input named inset) as a smaller picture with rounded corners and a soft shadow in the bottom-right corner, over the picture that comes in. It can zoom into the inset's picture, and its aspect sets the inset's own shape, so a camera stretched to the frame's shape on the way comes out true. Still by default; with react up, each kick swells the inset a little and deepens its shadow.",
  "CREDIT": "Chris Poucet, simply-jam (MIT), first written for simply-produce's recording setup; the music block is tussen's standard shaders'",
  "CATEGORIES": ["overlay", "two-pictures", "sound"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "inset", "TYPE": "image" },
    { "NAME": "spectrum", "TYPE": "audioFFT" },
    { "NAME": "amount", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "DESCRIPTION": "how much the inset shows (0: the picture alone)" },
    { "NAME": "react", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0, "DESCRIPTION": "how much each kick swells the inset and deepens its shadow (0: still, the default, so a recording's inset holds steady)" },
    { "NAME": "size", "TYPE": "float", "MIN": 0.05, "MAX": 1.0, "DEFAULT": 0.28, "DESCRIPTION": "the inset's width, a share of the frame's (shrunk to fit inside the margins when it would not)" },
    { "NAME": "aspect", "TYPE": "float", "MIN": 0.5, "MAX": 3.0, "DEFAULT": 1.7778, "DESCRIPTION": "the inset's shape, width over height: its own picture's (16:9 is 1.7778)" },
    { "NAME": "margin", "TYPE": "float", "MIN": 0.0, "MAX": 0.2, "DEFAULT": 0.03, "DESCRIPTION": "gap to the right and bottom edges, a share of the frame's height" },
    { "NAME": "radius", "TYPE": "float", "MIN": 0.0, "MAX": 0.2, "DEFAULT": 0.04, "DESCRIPTION": "corner radius, a share of the frame's height" },
    { "NAME": "zoom", "TYPE": "float", "MIN": 1.0, "MAX": 4.0, "DEFAULT": 1.0, "DESCRIPTION": "how far into the inset's picture: 1 all of it, 2 its centre half (wide and high)" },
    { "NAME": "focusX", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5, "DESCRIPTION": "where the zoom centres, across the inset's picture (0 left, 1 right)" },
    { "NAME": "focusY", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5, "DESCRIPTION": "where the zoom centres, up the inset's picture (0 bottom, 1 top)" },
    { "NAME": "shadow", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.35, "DESCRIPTION": "a soft dark edge around the inset, so it lifts off the picture" }
  ],
  "PASSES": [
    { "TARGET": "sig", "WIDTH": "2", "HEIGHT": "1", "FLOAT": true, "PERSISTENT": true },
    {}
  ]
}*/

// ── shared: the music (the same in every standard shader) ─────────────
// Pass 0 listens once a frame and keeps what it heard in `sig` (2 × 1,
// kept from frame to frame, half floats: never TIME itself, only its
// fraction). Pixel 0: bass, mids, highs (0..1, smoothed), bass's slow
// average. Pixel 1: hit (1 on a kick, then decaying), fract(TIME), level,
// 1 once written. (Only the parts this shader uses.)
// A band of the spectrum: the mean of 12 of its bins, both channels at
// once (read between the left's row and the right's).
float band(float lo, float hi) {
  float s = 0.0;
  for (int i = 0; i < 12; i++) {
    float x = (floor(mix(lo, hi + 1.0, (float(i) + 0.5) / 12.0)) + 0.5) / 256.0;
    s += IMG_NORM_PIXEL(spectrum, vec2(x, 0.5)).r;
  }
  return s / 12.0;
}
vec4 heard(float i) { return IMG_NORM_PIXEL(sig, vec2((i + 0.5) / 2.0, 0.5)); }
vec4 listen() {
  vec4 a = heard(0.0);
  vec4 b = heard(1.0);
  float seen = step(0.5, b.a);
  float dt = mix(1.0 / 60.0, clamp(fract(fract(TIME) - b.g + 1.0), 1.0 / 240.0, 0.1), seen);
  float lo = 1.0 - exp(-8.0 * band(0.0, 2.0));
  float mid = 1.0 - exp(-40.0 * band(4.0, 40.0));
  float hi = 1.0 - exp(-120.0 * band(40.0, 160.0));
  float avg = mix(lo, a.a + (1.0 - exp(-dt / 0.6)) * (lo - a.a), seen);
  float h = b.r * exp(-dt / 0.18) * seen;
  h = mix(h, 1.0, step(avg * 1.25 + 0.04, lo) * step(h, 0.5));
  if (isf_FragNormCoord.x < 0.5) {
    return vec4(mix(a.rgb, vec3(lo, mid, hi), mix(1.0, 1.0 - exp(-dt / 0.06), seen)), avg);
  }
  return vec4(h, fract(TIME), max(lo, max(mid, hi)), 1.0);
}
float hit() { return heard(1.0).r; }
float level() { return heard(1.0).b; }
// The kick, or the beat's own pulse while music plays (silence: 0).
float pulse() { return max(hit(), exp(-6.0 * PHASE) * smoothstep(0.05, 0.2, level())); }
// ── end of the shared music block ──────────────────────────────────────

// Signed distance to a rounded box centred at 0, half size b, corner r.
float roundedBox(vec2 p, vec2 b, float r) {
  vec2 q = abs(p) - b + r;
  return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
}

void main() {
  vec2 uv = isf_FragNormCoord;
  if (PASSINDEX == 0.0) { gl_FragColor = listen(); return; }
  vec2 px = uv * RENDERSIZE;
  vec3 c = IMG_NORM_PIXEL(inputImage, uv).rgb;
  // The music's part, all of it through react: 0 in silence, 0 at react 0.
  float p = pulse() * react;
  // The inset in pixels (y up): bottom-right, `size` of the width, `aspect`'s
  // shape, swelling up to 4% on a kick, then shrunk (shape kept) to fit
  // inside the margins on every side, so it never leaves the frame.
  float m = margin * RENDERSIZE.y;
  vec2 sz = vec2(size * RENDERSIZE.x, size * RENDERSIZE.x / aspect) * (1.0 + 0.04 * p);
  vec2 room = max(RENDERSIZE - 2.0 * m, vec2(1.0));
  sz *= min(1.0, min(room.x / sz.x, room.y / sz.y));
  vec2 lo = vec2(RENDERSIZE.x - m - sz.x, m);
  vec2 centre = lo + 0.5 * sz;
  float r = min(radius * RENDERSIZE.y, 0.5 * min(sz.x, sz.y));
  float d = roundedBox(px - centre, 0.5 * sz, r);
  // Shadow: a soft falloff outside the edge, a little deeper on a kick.
  float sh = min(1.0, shadow * (1.0 + 0.6 * p)) * (1.0 - smoothstep(0.0, 0.02 * RENDERSIZE.y, d)) * step(0.0, d);
  c *= 1.0 - sh * amount;
  // Inside: the inset, its edge antialiased over one pixel.
  float inside = 1.0 - smoothstep(-0.5, 0.5, d);
  vec2 local = clamp((px - lo) / sz, 0.0, 1.0);
  // Zoomed: the window of the inset's picture 1/zoom wide, centred on the
  // focus and kept inside the picture.
  vec2 half_w = vec2(0.5 / zoom);
  vec2 focus = clamp(vec2(focusX, focusY), half_w, 1.0 - half_w);
  vec3 ins = IMG_NORM_PIXEL(inset, focus + (local - 0.5) / zoom).rgb;
  gl_FragColor = vec4(mix(c, ins, inside * amount), 1.0);
}
