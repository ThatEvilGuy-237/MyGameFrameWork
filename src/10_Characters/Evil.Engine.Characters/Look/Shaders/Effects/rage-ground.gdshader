shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

const vec3 DEEP = vec3(0.392, 0.003, 0.014);
const vec3 HOT = vec3(1.0, 0.047, 0.012);

void fragment() {
	vec2 p = (UV - 0.5) * 2.2;
	float r = length(p);
	vec2 way = p / max(r, 0.001);
	float torn = cloud(vec3(way * 3.2, TIME * 0.5)) * 0.6 + cloud(vec3(way * 8.0, TIME * 0.9 + 7.0)) * 0.4;
	float rim = 0.34 + 0.30 * torn * (0.5 + 0.5 * force);
	float dark = smoothstep(rim + 0.03, rim - 0.12, r);
	float fire = exp(-abs(r - rim) * 26.0);
	float glow = exp(-r * 2.6);
	float shown = force * smoothstep(1.1, 0.8, r);
	ALBEDO = (HOT * fire * 0.9 + DEEP * glow * 0.55) * shown;
	ALPHA = dark * 0.72 * shown;
}
