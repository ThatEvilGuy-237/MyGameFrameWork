shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

float ruled(float r, float at, float wide, float soft) {
	return 1.0 - smoothstep(wide, wide + soft, abs(r - at));
}

float squared(vec2 p, float turn) {
	float c = cos(turn);
	float s = sin(turn);
	vec2 q = abs(vec2(c * p.x - s * p.y, s * p.x + c * p.y));
	return max(q.x, q.y);
}

void fragment() {
	vec2 p = (UV - 0.5) * 2.0;
	float r = length(p);
	float angle = atan(p.y, p.x);
	float soft = fwidth(r) * 1.2 + 0.001;
	float turn = TIME * 0.16;
	float drawn = ruled(r, 0.655, 0.0060, soft) + ruled(r, 0.720, 0.0035, soft);
	drawn += ruled(squared(p, turn), 0.460, 0.0040, soft) * 0.8 + ruled(squared(p, turn + 0.7854), 0.460, 0.0040, soft) * 0.8;
	drawn += ruled(r, 0.400, 0.0030, soft) * 0.6;
	float ticks = step(0.62, fract(angle * 3.8197 - TIME * 0.10)) * ruled(r, 0.688, 0.012, soft);
	float glow = exp(-abs(r - 0.66) * 9.0) * 0.26 + exp(-square(r / 0.42)) * 0.10;
	vec3 gold = vec3(1.0, 0.62, 0.20);
	vec3 cream = vec3(1.0, 0.88, 0.62);
	vec3 light = gold * (glow + ticks * 0.6) + mix(gold, cream, 0.45) * clamp(drawn, 0.0, 1.0) * 0.85;
	ALBEDO = light * smoothstep(0.0, 0.35, force) * smoothstep(1.0, 0.86, r);
}
