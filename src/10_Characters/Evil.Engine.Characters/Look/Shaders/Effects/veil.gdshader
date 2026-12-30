shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

uniform vec3 tone = vec3(0.0);
uniform float cover = 0.5;
uniform float behind = 0.6;
uniform vec2 reach = vec2(1.3, 1.9);

varying vec2 p;

void vertex() {
	float size = length(MODEL_MATRIX[0].xyz);
	vec3 centre = (MODELVIEW_MATRIX * vec4(0.0, 0.0, 0.0, 1.0)).xyz;
	centre *= 1.0 + behind * size / max(length(centre), 0.1);
	p = (UV - 0.5) * 2.0;
	POSITION = PROJECTION_MATRIX * vec4(centre + vec3(p.x * reach.x, -p.y * reach.y, 0.0) * size, 1.0);
}

void fragment() {
	ALBEDO = tone;
	ALPHA = cover * force * smoothstep(1.0, 0.05, length(p));
}
