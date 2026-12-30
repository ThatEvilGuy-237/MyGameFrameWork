shader_type spatial;
render_mode cull_disabled, diffuse_lambert, specular_schlick_ggx;
#ifdef FACE
render_mode shadows_disabled;
#endif

const float WRAP = 0.3;
const float SHARE_OF_SHINE = 0.5;
const float COLOURED_SHADE = 0.35;
const vec3 EDGE_WARMTH = vec3(1.0, 0.86, 0.68);
const float EDGE_OWN_COLOUR = 0.86;
const float EDGE_BEGINS = 0.64;
const float EDGE_FULL = 0.86;
const float FACE_EDGE_BEGINS = 0.78;
const float FACE_EDGE_FULL = 0.96;
const float EDGE_STRENGTH = 0.20;
const float EDGE_IN_THE_DARK = 0.16;
const float OWN_LIGHT = 0.13;
const float FLAT_BELOW = 6.0;
const float ROUND_ABOVE = 15.0;

uniform vec3 lit_color = vec3(1.0);
uniform vec3 shade_color = vec3(0.5);
uniform vec3 inside_color = vec3(0.0);
uniform float inside_amount = 0.0;
uniform vec4 surroundings : source_color = vec4(1.0);
uniform sampler2D paint_a : source_color, repeat_disable, filter_linear_mipmap_anisotropic;
uniform vec4 paint_a_region = vec4(0.0, 0.0, 1.0, 1.0);
uniform vec3 paint_a_shade_tint = vec3(1.0);
uniform vec4 paint_a_weight = vec4(0.0);
uniform float paint_a_amount = 0.0;
uniform float paint_a_lit_only = 0.0;
uniform sampler2D paint_b : source_color, repeat_disable, filter_linear_mipmap_anisotropic;
uniform vec4 paint_b_region = vec4(0.0, 0.0, 1.0, 1.0);
uniform vec3 paint_b_shade_tint = vec3(1.0);
uniform vec4 paint_b_weight = vec4(0.0);
uniform float paint_b_amount = 0.0;
uniform float paint_b_lit_only = 0.0;

varying vec4 weights;
varying vec3 turned;
varying float rim;

void vertex() {
	weights = COLOR;
}

vec4 painted(sampler2D picture, vec4 region, vec2 uv) {
	vec2 inside = (uv - region.xy) / (region.zw - region.xy);
	float within = step(0.0, inside.x) * step(inside.x, 1.0) * step(0.0, inside.y) * step(inside.y, 1.0);
	vec4 colour = texture(picture, inside);
	return vec4(colour.rgb, colour.a * within);
}

float weighed(vec4 choice) {
	return mix(1.0, dot(choice, weights), step(0.5, choice.r + choice.g + choice.b + choice.a));
}

void fragment() {
	vec3 lit = lit_color;
	vec3 shade = shade_color;
	vec4 first = painted(paint_a, paint_a_region, UV);
	float first_amount = first.a * weighed(paint_a_weight) * paint_a_amount;
	lit = mix(lit, first.rgb, first_amount);
	shade = mix(shade, first.rgb * paint_a_shade_tint, first_amount * (1.0 - paint_a_lit_only));
	vec4 second = painted(paint_b, paint_b_region, UV);
	float second_amount = second.a * weighed(paint_b_weight) * paint_b_amount;
	lit = mix(lit, second.rgb, second_amount);
	shade = mix(shade, second.rgb * paint_b_shade_tint, second_amount * (1.0 - paint_b_lit_only));
	float inner = FRONT_FACING ? 0.0 : inside_amount;
	lit = mix(lit, inside_color, inner);
	shade = mix(shade, inside_color, inner);
	vec3 share = shade / max(lit, vec3(0.002));
	turned = mix(vec3(1.0), clamp(share / max(max(share.r, share.g), max(share.b, 0.001)), vec3(0.0), vec3(1.0)), COLOURED_SHADE);
	ALBEDO = lit * surroundings.rgb;
	ROUGHNESS = 0.7;
	SPECULAR = 0.35;
#ifdef LIGHT_EDGE
	float away = 1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0);
#ifdef FACE
	rim = smoothstep(FACE_EDGE_BEGINS, FACE_EDGE_FULL, away);
#else
	float bends = length(fwidth(NORMAL)) / max(length(fwidth(VERTEX)), 0.00001);
	rim = smoothstep(EDGE_BEGINS, EDGE_FULL, away) * smoothstep(FLAT_BELOW, ROUND_ABOVE, bends);
#endif
	EMISSION = ALBEDO * OWN_LIGHT + mix(EDGE_WARMTH, ALBEDO, EDGE_OWN_COLOUR) * rim * EDGE_IN_THE_DARK * surroundings.rgb;
#endif
}

void light() {
	float facing = dot(NORMAL, LIGHT);
	float soft = clamp((facing + WRAP) / (1.0 + WRAP), 0.0, 1.0);
	vec3 tone = mix(turned, vec3(1.0), smoothstep(0.05, 0.65, soft));
	vec3 arriving = LIGHT_COLOR * ATTENUATION;
	DIFFUSE_LIGHT += arriving * soft * soft * tone / PI;
	float edge = clamp(dot(NORMAL, normalize(LIGHT + VIEW)), 0.0, 1.0);
	SPECULAR_LIGHT += arriving * SPECULAR_AMOUNT * SHARE_OF_SHINE * pow(edge, 16.0) * clamp(facing, 0.0, 1.0) * 0.05;
#ifdef LIGHT_EDGE
	float behind = 0.35 + 0.65 * clamp(0.5 - 0.5 * dot(LIGHT, VIEW), 0.0, 1.0);
	SPECULAR_LIGHT += arriving * mix(EDGE_WARMTH, ALBEDO, EDGE_OWN_COLOUR) * rim * behind * EDGE_STRENGTH;
#endif
}
