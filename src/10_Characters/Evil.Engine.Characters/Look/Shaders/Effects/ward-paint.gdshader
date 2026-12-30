shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-paint.gdshaderinc"

varying vec3 rest;

void vertex() {
	rest = CUSTOM0.xyz / rest_unit;
}

void fragment() {
	vec3 own = texture(seen, SCREEN_UV).rgb;
	float shut = mix(0.13, 1.03, force) * 2.12;
	float held = smoothstep(shut + 0.05, shut - 0.25, rest.y);
	float edge = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.8);
	vec3 given = own * vec3(0.12, 0.07, 0.0) + vec3(1.0, 0.62, 0.22) * edge * 0.70;
	ALBEDO = given * held * smoothstep(0.0, 0.35, force);
	ALPHA = 0.0;
}
