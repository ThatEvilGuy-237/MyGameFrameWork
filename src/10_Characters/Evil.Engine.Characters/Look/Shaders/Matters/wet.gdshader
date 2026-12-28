shader_type spatial;
render_mode blend_add, depth_draw_never, cull_back, diffuse_lambert, specular_schlick_ggx, shadows_disabled;

uniform vec4 surroundings : source_color = vec4(1.0);
uniform vec3 tone : source_color = vec3(1.0);
uniform float roughness = 0.05;
uniform float shine = 0.6;

void fragment() {
	ALBEDO = vec3(0.0) * tone * surroundings.rgb;
	ROUGHNESS = roughness;
	SPECULAR = shine;
}
