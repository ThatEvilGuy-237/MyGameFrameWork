shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-sky.gdshaderinc"

uniform sampler2D seen : hint_screen_texture, repeat_disable, filter_linear;
uniform float behind = 0.55;

const vec2 REACH = vec2(1.75, 1.95);

varying vec2 p;
varying vec2 metre;

float ruled(float u, float gap, float wide) {
	float f = fwidth(u);
	float d = abs(fract(u / gap + 0.5) - 0.5) * gap;
	return (1.0 - smoothstep(wide, wide + f * 1.3, d)) * (1.0 - smoothstep(gap * 0.20, gap * 0.55, f));
}

void vertex() {
	float size = length(MODEL_MATRIX[0].xyz);
	vec3 centre = (MODELVIEW_MATRIX * vec4(0.0, -0.16, 0.0, 1.0)).xyz;
	centre *= 1.0 + behind * size / max(length(centre), 0.1);
	p = vec2(UV.x - 0.5, 0.5 - UV.y) * 2.0 * REACH;
	vec3 place = centre + vec3(p, 0.0) * size;
	metre = vec2(PROJECTION_MATRIX[0][0], PROJECTION_MATRIX[1][1]) * 0.5 * size / max(-centre.z, 0.1);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	float t = smoothstep(0.0, 1.0, force);
	float gone = length(p * vec2(1.35, 0.92));
	float angle = atan(p.y * 0.72, p.x);
	float ragged = (cloud(vec3(p * 3.4, TIME * 0.45)) - 0.5) * 0.34 + (cloud(vec3(p * 13.0, TIME * 0.9)) - 0.5) * 0.10;
	float open = mix(0.30, 1.32, pow(force, 1.2)) - gone + ragged * smoothstep(0.0, 0.2, t);
	float inside = smoothstep(0.0, 0.02, open) * step(0.0001, force);
	vec2 way = p / max(length(p), 0.001);
	float pull = 0.055 * t * smoothstep(-0.55, 0.0, open);
	vec3 room = texture(seen, SCREEN_UV - (way + vec2(way.y, -way.x) * 0.7) * pull * metre).rgb;
	vec3 ray = normalize(mat3(INV_VIEW_MATRIX) * VERTEX);
	vec3 across = normalize(vec3(INV_VIEW_MATRIX[0].x, 0.0, INV_VIEW_MATRIX[0].z));
	float bent = 0.55 * exp(-gone * 1.8);
	vec3 shifted = normalize(ray - (across * way.x + vec3(0.0, way.y, 0.0)) * bent);
	vec3 s = sky(shifted, 1.5, TIME);
	vec2 on = p * (1.0 + 0.9 * exp(-gone * 2.2)) + way * 0.05 * TIME * 0.0;
	float mesh = max(ruled(on.x, 0.20, 0.0016), ruled(on.y, 0.20, 0.0016));
	s += vec3(0.115, 0.105, 0.420) * mesh * exp(-gone * gone * 1.1) * 1.3;
	float turn = TIME * (0.22 + 0.30 / (gone * 3.0 + 0.5));
	float streak = cloud(vec3(cos(angle + turn) * 5.0, sin(angle + turn) * 5.0, gone * 26.0)) * 0.62 + cloud(vec3(cos(angle + turn * 1.4) * 13.0, sin(angle + turn * 1.4) * 13.0, gone * 64.0)) * 0.38;
	float beam = 0.42 + 0.58 * square(0.5 + 0.5 * cos(angle - TIME * 0.5 - 2.4));
	float disc = smoothstep(0.30, 0.50, gone) * exp(-max(gone - 0.50, 0.0) * 5.0) * smoothstep(0.58, 0.95, streak);
	s += (vec3(1.0, 0.36, 0.09) * disc * 0.75 + vec3(0.60, 0.06, 0.42) * disc * smoothstep(0.55, 0.95, gone) * 0.7) * beam * (0.40 + 0.85 * force);
	float tear = exp(-square((open - 0.010) / 0.010)) * step(0.0001, force);
	float bruise = exp(-square((open + 0.012) / 0.030)) * step(0.0001, force);
	float bends = smoothstep(-0.50, -0.02, open) * t;
	vec3 colour = mix(room * bends, s, inside);
	colour += vec3(0.80, 0.72, 1.00) * tear * 2.6 + vec3(0.30, 0.14, 0.95) * bruise * 0.9;
	float frame = smoothstep(1.0, 0.94, max(abs(p.x) / REACH.x, abs(p.y) / REACH.y));
	ALBEDO = colour * frame;
	ALPHA = max(inside, bends) * frame;
}
