shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

float ruled(float r, float at, float wide, float soft) {
	return 1.0 - smoothstep(wide, wide + soft, abs(r - at));
}

void fragment() {
	vec2 p = (UV - 0.5) * 2.2;
	float r = length(p);
	float angle = atan(p.y, p.x);
	float soft = fwidth(r) * 1.2 + 0.001;
	float drawn = ruled(r, 0.44, 0.0045, soft) + ruled(r, 0.49, 0.0030, soft) * 0.8 + ruled(r, 0.70, 0.0060, soft) * 0.9;
	drawn += ruled(r, 0.56 + 0.105 * cos(angle * 6.0 + TIME * 0.55), 0.0035, soft) * 0.75;
	drawn += ruled(r, 0.56 + 0.105 * cos(angle * 6.0 - TIME * 0.55 + 3.1416), 0.0035, soft) * 0.75;
	float ticks = step(0.5, fract(angle * 7.639 + TIME * 0.4)) * ruled(r, 0.735, 0.010, soft);
	float glow = exp(-square(r / 0.52)) * 0.30 + exp(-abs(r - 0.56) * 11.0) * 0.22;
	vec3 mint = vec3(0.17, 1.00, 0.45);
	vec3 gold = vec3(1.00, 0.89, 0.40);
	vec3 light = mint * (glow + ticks * 0.75) + mix(mint, gold, 0.45) * clamp(drawn, 0.0, 1.0) * 1.7;
	ALBEDO = light * smoothstep(0.0, 0.6, force) * (0.86 + 0.14 * sin(TIME * 2.0)) * smoothstep(1.1, 0.9, r);
}
