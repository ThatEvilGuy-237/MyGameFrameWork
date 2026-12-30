shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-arc.gdshaderinc"

void fragment() {
	vec2 p = (UV - 0.5) * 2.2;
	float r = length(p);
	float beat = floor(TIME * 13.0) / 13.0;
	float ring = pow(0.5 + 0.5 * sin(r * 34.0 - TIME * 9.0), 7.0) * exp(-r * 3.2);
	float lit = arc(vec3(p.x, 4.0, p.y) * 1.8, beat, 0.020) * smoothstep(0.85, 0.15, r) * step(0.45, dice2(vec2(beat * 13.0, 5.0)) + 0.3 * force) * smoothstep(0.36, 0.62, force);
	ALBEDO = (vec3(0.10, 0.30, 0.95) * (ring * 0.55 + exp(-r * r * 6.0) * 0.16) + vec3(0.80, 0.90, 1.0) * lit * 1.5) * smoothstep(0.0, 0.6, force) * smoothstep(1.1, 0.7, r);
}
