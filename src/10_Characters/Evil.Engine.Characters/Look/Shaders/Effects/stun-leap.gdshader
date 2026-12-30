shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-arc.gdshaderinc"

varying vec3 rest;

void vertex() {
	rest = CUSTOM0.xyz / rest_unit;
	float beat = floor(TIME * 13.0) / 13.0;
	float away = 0.012 + 0.110 * cloud(rest * 5.0 + beat * 9.0) * smoothstep(0.1, 0.8, force);
	VERTEX += TANGENT * away * rest_unit;
}

void fragment() {
	float beat = floor(TIME * 13.0) / 13.0;
	vec3 q = rest * 1.35 + 11.0;
	float on = smoothstep(0.36, 0.64, force) * step(0.35, dice2(vec2(beat * 13.0, 7.0)) + 0.35 * force);
	float lit = arc(q, beat, 0.010) * on;
	float halo = arc(q, beat, 0.060) * on;
	ALBEDO = vec3(0.90, 0.95, 0.85) * 0.80 * lit + vec3(0.04, 0.16, 0.80) * halo * 0.07;
}
