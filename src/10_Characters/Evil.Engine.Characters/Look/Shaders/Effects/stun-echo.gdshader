shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_disabled, shadows_disabled;
#ifdef SECOND
stencil_mode read, write, compare_not_equal, 22;
#else
stencil_mode read, write, compare_not_equal, 21;
#endif

#include "effect-kit.gdshaderinc"

uniform vec3 tone = vec3(1.0);
uniform float turn = 0.0;
uniform float cover = 0.4;
uniform float behind = 0.16;

void vertex() {
	float size = body_size(MODEL_MATRIX);
	float phase = TIME * 2.1 + turn * AROUND;
	vec3 place = (MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
	place.xy += vec2(cos(phase), 0.22 * sin(phase)) * 0.125 * force * size;
	place *= 1.0 + behind * size / max(length(place), 0.1);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	ALBEDO = tone;
	ALPHA = cover * smoothstep(0.30, 0.56, force);
}
