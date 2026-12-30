shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

uniform vec3 tone = vec3(1.0, 0.35, 0.08);
uniform float reach = 1.3;
uniform float behind = 0.25;

varying vec2 p;

void vertex() {
	float size = length(MODEL_MATRIX[0].xyz);
	vec3 centre = (MODELVIEW_MATRIX * vec4(0.0, 0.0, 0.0, 1.0)).xyz;
	centre *= 1.0 + behind * size / max(length(centre), 0.1);
	p = (UV - 0.5) * 2.0;
	POSITION = PROJECTION_MATRIX * vec4(centre + vec3(p, 0.0) * reach * size, 1.0);
}

void fragment() {
	float r = length(p);
	vec2 way = p / max(r, 0.001);
	float beams = smoothstep(0.42, 0.78, cloud(vec3(way * 6.0, TIME * 0.30)) * 0.6 + cloud(vec3(way * 17.0 + 9.0, TIME * 0.45)) * 0.4);
	ALBEDO = tone * (0.22 + 1.05 * beams) * exp(-r * 3.4) * smoothstep(1.0, 0.7, r) * smoothstep(0.0, 0.3, force) * (0.10 + 0.75 * force * force);
}
