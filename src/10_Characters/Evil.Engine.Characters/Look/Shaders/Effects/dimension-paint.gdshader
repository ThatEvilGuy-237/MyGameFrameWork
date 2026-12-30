shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-paint.gdshaderinc"
#include "effect-sky.gdshaderinc"

void fragment() {
	vec3 own = texture(seen, SCREEN_UV).rgb;
	vec3 ray = normalize(mat3(INV_VIEW_MATRIX) * VERTEX);
	vec3 side = normalize(mat3(INV_VIEW_MATRIX) * NORMAL);
	float hollow = smoothstep(0.08, 0.70, force);
	float edge = 1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	vec3 inside = sky(normalize(ray + side * 0.42), 2.4, TIME) * mix(1.0, 0.45, smoothstep(0.35, 0.8, edge));
	inside += vec3(0.110, 0.070, 0.420) * pow(edge, 2.4) * 1.5;
	inside += own * vec3(0.16, 0.12, 0.34) * (1.0 - 0.6 * force);
	inside += vec3(0.55, 0.62, 1.00) * smoothstep(0.80, 0.92, edge) * 1.2;
	vec2 parts = eye_parts(UV);
	inside = mix(inside, vec3(1.0, 0.92, 0.80) * 4.0, parts.x);
	ALBEDO = mix(own, inside, hollow);
	ALPHA = 1.0;
}
