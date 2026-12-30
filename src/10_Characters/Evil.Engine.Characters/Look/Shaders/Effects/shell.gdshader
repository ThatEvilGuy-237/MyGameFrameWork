shader_type spatial;
render_mode unshaded, cull_front, depth_draw_always, shadows_disabled;

#include "effect-kit.gdshaderinc"

uniform vec3 tone = vec3(1.0);
uniform float swell = 0.01;
uniform float behind = 0.1;
uniform float wobble = 0.004;

void vertex() {
	float size = body_size(MODEL_MATRIX);
	vec3 at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	float bumps = (cloud((at - MODEL_MATRIX[3].xyz) / size * 11.0 + vec3(0.0, 0.0, TIME * 1.2)) - 0.5) * wobble;
	at += normalize(mat3(MODEL_MATRIX) * TANGENT) * (swell + bumps) * size * smoothstep(0.0, 0.3, force);
	vec3 place = (VIEW_MATRIX * vec4(at, 1.0)).xyz;
	place *= 1.0 + behind * size / max(length(place), 0.1);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	ALBEDO = tone;
	ALPHA = step(0.001, force);
}
