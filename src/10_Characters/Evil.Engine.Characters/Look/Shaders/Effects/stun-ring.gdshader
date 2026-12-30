shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

void fragment() {
	vec2 p = (UV - 0.5) * 0.6;
	float r = length(p);
	float off = abs(r - 0.235);
	float line = 1.0 - smoothstep(0.0020, 0.0020 + fwidth(r) * 1.4, off);
	float sweep = fract((atan(p.y, p.x) - TIME * 2.6) / AROUND * 5.0);
	ALBEDO = vec3(1.0, 0.75, 0.28) * 1.7 * line * pow(sweep, 3.0) * smoothstep(0.1, 0.5, force);
}
