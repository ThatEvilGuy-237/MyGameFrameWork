shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-paint.gdshaderinc"
#include "effect-arc.gdshaderinc"

varying vec3 rest;

void vertex() {
	rest = CUSTOM0.xyz / rest_unit;
}

void fragment() {
	vec3 own = texture(seen, SCREEN_UV).rgb;
	float grip = smoothstep(0.0, 0.7, force);
	vec3 grey = mix(vec3(luma(own)), own, 0.25) * vec3(0.74, 0.92, 1.32) + vec3(0.006, 0.010, 0.022);
	vec3 tone = mix(own, grey, grip);
	float edge = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.6);
	tone += vec3(0.10, 0.30, 0.90) * edge * 0.75 * grip;
	vec2 parts = eye_parts(UV);
	tone = mix(tone, vec3(0.62, 0.74, 0.95) * 1.1, parts.x * grip * 0.92);
	float beat = floor(TIME * 13.0) / 13.0;
	float on = smoothstep(0.36, 0.62, force);
	float lit = arc(rest * 1.55, beat, 0.012 + 0.010 * force) * on * step(0.30, dice2(vec2(beat * 13.0, 3.0)) + 0.35 * force);
	float halo = arc(rest * 1.55, beat, 0.100) * on;
	tone += vec3(0.05, 0.20, 0.90) * halo * 0.30 * grip;
	tone = mix(tone, vec3(0.95, 0.96, 0.80) * 1.25, lit);
	ALBEDO = tone;
	ALPHA = 1.0;
}
