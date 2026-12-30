shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_always, cull_disabled, shadows_disabled;

#include "effect-kit.gdshaderinc"

const float MANY = 5.0;
const float WIDE = 0.235;

varying float spun;
varying float glint;

float star(vec2 o, float turn) {
	float angle = atan(o.y, o.x) + turn;
	float m = abs(fract(angle * 0.79577) - 0.5) * 2.0;
	return mix(0.40, 1.0, pow(m, 1.25)) - length(o) * 1.28;
}

void vertex() {
	float number = VERTEX.x;
	float turn = TIME * 2.6 + number * AROUND / MANY;
	float size = length(MODEL_MATRIX[0].xyz);
	vec3 centre = (MODELVIEW_MATRIX * vec4(cos(turn) * WIDE, 0.075 + 0.016 * sin(TIME * 3.0 + number * 2.0), sin(turn) * WIDE, 1.0)).xyz;
	spun = turn * 1.6;
	glint = 0.5 + 0.5 * sin(turn);
	POSITION = PROJECTION_MATRIX * vec4(centre + vec3((UV - 0.5) * 2.0 * 0.062 * size * smoothstep(0.0, 0.35, force), 0.0), 1.0);
}

void fragment() {
	float shape = star((UV - 0.5) * 2.0, spun);
	float soft = max(fwidth(shape), 0.01);
	float whole = smoothstep(-0.24 - soft, -0.24 + soft, shape);
	if (whole < 0.4) {
		discard;
	}
	vec3 gold = mix(vec3(1.0, 0.50, 0.03) * 1.3, vec3(1.0, 0.88, 0.35) * 2.6, smoothstep(0.0, 0.5, shape));
	ALBEDO = mix(vec3(0.030, 0.012, 0.002), gold, smoothstep(-soft, soft, shape));
	ALPHA = whole;
}
