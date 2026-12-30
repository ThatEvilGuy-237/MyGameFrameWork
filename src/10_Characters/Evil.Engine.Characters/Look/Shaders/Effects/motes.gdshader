shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

uniform int shape = 0;
uniform vec3 young = vec3(1.0);
uniform vec3 old = vec3(1.0);
uniform float cover = 0.0;
uniform float pace = 0.5;
uniform float high = 2.2;
uniform float wide = 0.55;
uniform float narrow = 0.15;
uniform float big = 0.02;
uniform float many = 0.8;
uniform float whirl = 0.0;
uniform float spin = 4.0;

varying float age;
varying float glint;

void vertex() {
	vec4 luck = CUSTOM0;
	vec3 more = dices(luck.xyz * 91.7);
	age = fract(TIME * pace * (0.6 + 0.8 * luck.x) + luck.y);
	float angle = luck.z * AROUND + whirl * age * (0.6 + 0.8 * more.x) + sin(TIME * (1.0 + 2.0 * more.y) + luck.w * AROUND) * 0.12;
	float away = mix(narrow, wide, sqrt(luck.w)) * (1.0 + 0.25 * age);
	vec3 centre = (MODELVIEW_MATRIX * vec4(cos(angle) * away, (age * 1.05 - 0.02) * high * (0.75 + 0.25 * more.z), sin(angle) * away, 1.0)).xyz;
	float size = length(MODEL_MATRIX[0].xyz) * big * (0.35 + 0.65 * more.x * more.y + 0.35 * more.z);
	size *= smoothstep(0.0, 0.12, age) * smoothstep(1.0, 0.55, age) * step(more.y, many * force);
	float turn = (more.z - 0.5) * spin * TIME + luck.x * AROUND;
	vec2 corner = (UV - 0.5) * 2.0;
	corner = shape == 1 ? corner : vec2(corner.x * cos(turn) - corner.y * sin(turn), corner.x * sin(turn) + corner.y * cos(turn));
	glint = 0.6 + 0.4 * luck.w;
	POSITION = PROJECTION_MATRIX * vec4(centre + vec3(corner * size, 0.0), 1.0);
}

void fragment() {
	vec2 o = abs((UV - 0.5) * 2.0);
	float soft = max(fwidth(o.x), 0.02);
	float inside;
	if (shape == 1) {
		inside = min(max(o.x - 0.92, o.y - 0.28), max(o.y - 0.92, o.x - 0.28));
	} else if (shape == 2) {
		inside = length(o) - 0.8;
	} else {
		inside = o.x * 1.9 + o.y - 0.95;
	}
	float shown = 1.0 - smoothstep(-soft, soft, inside);
	ALBEDO = mix(young, old, age) * glint * shown;
	ALPHA = shown * cover;
}
