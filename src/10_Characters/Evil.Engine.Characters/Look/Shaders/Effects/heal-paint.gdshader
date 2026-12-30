shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-paint.gdshaderinc"

varying vec3 rest;

void vertex() {
	rest = CUSTOM0.xyz / rest_unit;
}

void fragment() {
	vec3 own = texture(seen, SCREEN_UV).rgb;
	float grip = smoothstep(0.0, 0.6, force);
	float y = rest.y;
	float beam = mod(TIME * 0.74, 2.7) - 0.35;
	float band = exp(-square((y - beam) / 0.075));
	float past = exp(-(beam - y) * 1.9) * step(y, beam);
	float wave = y * 30.0 + (cloud(rest * 5.0) - 0.5) * 2.4;
	float thread = 1.0 - smoothstep(0.05, 0.16, abs(fract(wave) - 0.5));
	float edge = square(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0));
	vec3 given = own * 0.30 + vec3(0.006, 0.016, 0.009);
	given += vec3(0.06, 0.62, 0.28) * edge * 0.80;
	given += vec3(0.20, 1.00, 0.45) * thread * past * 0.55;
	given += vec3(1.00, 0.86, 0.42) * band * (0.55 + 0.45 * thread) * 1.35;
	ALBEDO = given * grip;
	ALPHA = 0.0;
}
