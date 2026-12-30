shader_type spatial;
render_mode unshaded, cull_front, depth_draw_always, shadows_disabled;

#include "effect-kit.gdshaderinc"

uniform vec3 tone = vec3(1.0);
uniform float tongue = 0.2;
uniform float swell = 0.01;
uniform float behind = 0.2;
uniform float pace = 1.0;

varying vec3 spot;
varying float lick;

void vertex() {
	float size = body_size(MODEL_MATRIX);
	vec3 at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	vec3 outward = normalize(mat3(MODEL_MATRIX) * TANGENT);
	spot = (at - MODEL_MATRIX[3].xyz) / size;
	float climb = TIME * pace;
	float wide = cloud(spot * vec3(8.0, 3.6, 8.0) - vec3(0.0, climb * 2.7, climb * 0.4));
	float fine = cloud(spot * vec3(20.0, 8.0, 20.0) - vec3(0.0, climb * 5.2, 0.0));
	lick = smoothstep(0.30, 0.86, wide * 0.68 + fine * 0.32);
	float grown = smoothstep(0.0, 0.3, force) * (0.40 + 0.60 * force);
	at += (outward * 0.42 + vec3(0.0, 1.0, 0.0)) * (swell + tongue * lick * lick) * grown * size;
	vec3 place = (VIEW_MATRIX * vec4(at, 1.0)).xyz;
	place *= 1.0 + behind * size / max(length(place), 0.1);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	ALBEDO = tone;
	ALPHA = step(0.001, force);
}
