shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_front, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

uniform vec3 tone = vec3(1.0);
uniform float swell = 0.02;
uniform float behind = 0.05;

varying vec3 away;

void vertex() {
	float size = body_size(MODEL_MATRIX);
	vec3 place = (MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
	away = normalize(MODELVIEW_NORMAL_MATRIX * TANGENT);
	place += away * swell * size * smoothstep(0.0, 0.4, force);
	place *= 1.0 + behind * size / max(length(place), 0.1);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	ALBEDO = tone * smoothstep(0.0, 0.5, force) * (0.8 + 0.2 * sin(TIME * 2.0));
}
