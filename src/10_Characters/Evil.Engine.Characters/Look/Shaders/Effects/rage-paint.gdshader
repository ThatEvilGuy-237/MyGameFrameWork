shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-paint.gdshaderinc"

const vec3 DEEP = vec3(0.392, 0.003, 0.014);
const vec3 HOT = vec3(1.0, 0.047, 0.012);
const vec3 PALE = vec3(1.0, 0.791, 0.552);
const vec3 BLACK = vec3(0.0065, 0.0022, 0.0050);

void fragment() {
	vec3 own = texture(seen, SCREEN_UV).rgb;
	float bright = lightness(own);
	float grip = smoothstep(0.0, 0.55, force);
	float flat_share = smoothstep(0.42, 0.86, force);
	float under = dot(NORMAL, normalize(vec3(-0.30, -0.78, 0.56)));
	float side = dot(NORMAL, normalize(vec3(-0.86, 0.22, 0.28)));
	vec3 dim = own * vec3(0.30, 0.22, 0.30) + DEEP * (0.10 + 0.50 * bright) * smoothstep(-0.15, 0.70, under);
	dim += HOT * (0.05 + 0.42 * bright) * smoothstep(0.25, 0.85, under) + DEEP * 0.50 * smoothstep(0.55, 0.90, side);
	float v = 0.40 * under + 0.52 * bright + 0.18 * side;
	vec3 drawn = mix(BLACK, DEEP, smoothstep(0.405, 0.423, v));
	drawn = mix(drawn, HOT, smoothstep(0.600, 0.618, v));
	drawn = mix(drawn, PALE * 0.95, smoothstep(0.720, 0.738, v));
	vec3 tone = mix(own, mix(dim, drawn, flat_share), grip);
	float edge = 1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	float beat = floor(TIME * 9.0) / 9.0;
	vec3 spot = (INV_VIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
	float ragged = smoothstep(0.32, 0.50, cloud(spot * vec3(12.0, 9.0, 12.0) + beat * 2.0) + 0.16 * force);
	float rim = smoothstep(0.70, 0.76, edge) * ragged * smoothstep(-0.2, 0.5, dot(NORMAL.xy, vec2(-0.7, -0.5)));
	tone = mix(tone, HOT * 1.6, rim * grip * 0.95);
	vec2 parts = eye_parts(UV);
	tone = mix(tone, mix(HOT, PALE, 0.35) * 3.0, parts.x * grip);
	tone = mix(tone, BLACK, parts.y * flat_share);
	ALBEDO = tone;
	ALPHA = 1.0;
}
