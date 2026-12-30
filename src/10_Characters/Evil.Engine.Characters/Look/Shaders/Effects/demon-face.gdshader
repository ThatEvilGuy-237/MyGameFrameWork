shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_always, shadows_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-loom.gdshaderinc"

const vec3 HOT = vec3(1.0, 0.0137, 0.112);
const vec3 PALE = vec3(1.0, 0.768, 0.855);
const float AHEAD = 0.16;

uniform vec3 root = vec3(0.0);
uniform float size = 1.0;

vec2 almond(vec2 p, float side) {
	p.x = p.x * side - 0.42;
	p.y -= 0.24;
	float turn = 0.50;
	p = mat2(vec2(cos(turn), -sin(turn)), vec2(sin(turn), cos(turn))) * p;
	float x = p.x / 0.35;
	float upper = 0.100 * (1.0 - x * x) * (1.0 + 0.25 * x);
	float lower = -0.145 * (1.0 - x * x);
	float inside = abs(x) < 1.0 ? min(upper - p.y, p.y - lower) : -1.0;
	float slit = abs(p.x - 0.01) - 0.026 * (1.0 - square(abs(p.y + 0.02) / 0.13));
	return vec2(inside, slit);
}

vec2 grinning(vec2 p) {
	float x = p.x / 0.92;
	if (abs(x) > 1.0) {
		return vec2(-1.0, 1.0);
	}
	float mid = -0.50 + 0.52 * x * x;
	float open = 0.190 * pow(1.0 - x * x, 0.62);
	float y = p.y - mid;
	float saw = abs(fract(p.x * 5.2 + 0.25) - 0.5) * 2.0;
	return vec2(open - abs(y), abs(y - (saw - 0.5) * open * 1.55) - 0.013);
}

void vertex() {
	vec2 on = VERTEX.xy;
	vec3 u = normalize(vec3(on, 0.112 * sqrt(max(0.05, 1.0 - square(on.x / 0.126) - square(on.y / 0.170)))));
	vec3 at = posed(head_space, from_skull(u * (skull(u) + 0.010)));
	vec3 place = (VIEW_MATRIX * vec4(looming(at, root, size, CAMERA_POSITION_WORLD, TIME), 1.0)).xyz;
	place *= 1.0 - AHEAD * size / max(length(place), 0.5);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	vec2 p = vec2(UV.x, UV.y) * 2.0 - 1.0;
	float px = max(fwidth(p.x), 0.004);
	vec2 one = almond(p, 1.0);
	vec2 two = almond(p, -1.0);
	vec2 looks = one.x > two.x ? one : two;
	vec2 grin = grinning(p);
	float eyes = smoothstep(0.0, px * 1.5, looks.x) * smoothstep(-px, px, looks.y);
	float teeth = smoothstep(0.0, px * 1.5, grin.x) * smoothstep(-px, px, grin.y);
	float shown = max(eyes, teeth) * smoothstep(0.05, 0.35, force);
	if (shown < 0.3) {
		discard;
	}
	float pulse = 0.85 + 0.15 * sin(TIME * 5.0) * cloud(vec3(TIME * 3.0, 1.0, 0.0));
	vec3 burning = mix(HOT * 1.8, mix(HOT, PALE, 0.80) * 2.6, smoothstep(0.004, 0.050, looks.x));
	ALBEDO = mix(mix(HOT, PALE, 0.10) * 1.7, burning, step(teeth, eyes)) * pulse;
	ALPHA = 1.0;
}
