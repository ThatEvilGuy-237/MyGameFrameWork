shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-sky.gdshaderinc"

void fragment() {
	vec2 p = (UV - 0.5) * 2.2;
	float r = length(p);
	float ragged = (cloud(vec3(p * 4.0, TIME * 0.45)) - 0.5) * 0.26 + (cloud(vec3(p * 15.0, TIME * 0.9)) - 0.5) * 0.07;
	float open = mix(0.12, 0.74, force) - r + ragged;
	float inside = smoothstep(0.0, 0.02, open) * step(0.0001, force);
	vec3 ray = normalize(mat3(INV_VIEW_MATRIX) * VERTEX);
	vec3 s = sky(ray, 1.6, TIME);
	float angle = atan(p.y, p.x);
	float streak = cloud(vec3(cos(angle + TIME * 0.6) * 5.0, sin(angle + TIME * 0.6) * 5.0, r * 30.0));
	s += vec3(1.0, 0.42, 0.12) * smoothstep(0.66, 0.95, streak) * exp(-abs(open - 0.06) * 22.0) * 0.45;
	float tear = exp(-square((open - 0.008) / 0.009)) * step(0.0001, force);
	float bruise = exp(-square((open + 0.02) / 0.050)) * step(0.0001, force);
	float edge = smoothstep(1.1, 0.95, r);
	ALBEDO = (s * inside + vec3(0.80, 0.72, 1.00) * tear * 2.4 + vec3(0.30, 0.14, 0.95) * bruise * 0.7) * edge;
	ALPHA = inside * edge;
}
