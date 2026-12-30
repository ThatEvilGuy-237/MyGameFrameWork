shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

const vec3 DEEP = vec3(0.103, 0.0065, 0.279);
const vec3 HOT = vec3(1.0, 0.0137, 0.112);

void fragment() {
	vec2 p = (UV - 0.5) * 3.0;
	float r = length(p);
	vec2 way = p / max(r, 0.001);
	float fingers = cloud(vec3(way * 4.0, TIME * 0.30)) * 0.6 + cloud(vec3(way * 11.0, TIME * 0.45 + 7.0)) * 0.4;
	float rim = (0.42 + 0.85 * fingers) * (0.55 + 0.45 * force);
	float dark = smoothstep(rim + 0.02, rim - 0.10, r);
	float shown = force * smoothstep(1.5, 1.2, r);
	ALBEDO = (DEEP * exp(-abs(r - rim) * 9.0) * 0.8 + HOT * exp(-abs(r - rim) * 42.0) * 0.45) * shown;
	ALPHA = dark * 0.90 * shown;
}
