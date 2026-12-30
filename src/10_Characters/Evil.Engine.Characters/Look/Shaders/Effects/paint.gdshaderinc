#include "effect-kit.gdshaderinc"

uniform sampler2D seen : hint_screen_texture, repeat_disable, filter_nearest;
uniform float eye = 0.0;
uniform sampler2D paint_a : source_color, repeat_disable, filter_linear_mipmap;
uniform vec4 paint_a_region = vec4(0.0, 0.0, 1.0, 1.0);

vec2 eye_parts(vec2 uv) {
	vec2 inside = (uv - paint_a_region.xy) / (paint_a_region.zw - paint_a_region.xy);
	vec3 colour = texture(paint_a, inside).rgb;
	float white = smoothstep(0.27, 0.48, min(colour.r, min(colour.g, colour.b)));
	return vec2(1.0 - white, white) * eye;
}
