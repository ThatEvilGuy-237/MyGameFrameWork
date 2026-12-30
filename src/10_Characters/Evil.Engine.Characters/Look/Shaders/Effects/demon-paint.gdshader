shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-paint.gdshaderinc"

const vec3 DEEP = vec3(0.103, 0.0065, 0.279);
const vec3 HOT = vec3(1.0, 0.0137, 0.112);
const vec3 PALE = vec3(1.0, 0.768, 0.855);

void fragment() {
	vec3 own = texture(seen, SCREEN_UV).rgb;
	float grip = smoothstep(0.05, 0.75, force);
	float bright = luma(own);
	vec3 up_way = normalize(mat3(VIEW_MATRIX) * vec3(0.0, 1.0, 0.0));
	float up = dot(NORMAL, normalize(up_way * 0.9 - vec3(0.0, 0.0, 0.42)));
	float edge = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 1.7);
	vec3 dim = own * vec3(0.36, 0.26, 0.50) + DEEP * (0.06 + 0.30 * bright) + DEEP * 0.70 * smoothstep(0.1, 0.9, up);
	dim += HOT * edge * (0.14 + 0.55 * smoothstep(-0.2, 0.7, dot(NORMAL, up_way)));
	vec3 tone = mix(own, dim, grip);
	vec2 parts = eye_parts(UV);
	tone = mix(tone, mix(HOT, PALE, 0.40) * 3.4, parts.x * grip);
	tone = mix(tone, vec3(0.01, 0.0, 0.01), parts.y * smoothstep(0.6, 1.0, force));
	ALBEDO = tone;
	ALPHA = 1.0;
}
