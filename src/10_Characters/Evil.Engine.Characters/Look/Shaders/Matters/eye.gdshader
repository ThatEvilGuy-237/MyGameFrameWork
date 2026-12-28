shader_type spatial;
render_mode cull_back, diffuse_burley, specular_schlick_ggx;

uniform vec4 surroundings : source_color = vec4(1.0);
uniform vec3 tone : source_color = vec3(1.0);
uniform sampler2D colour : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_disable;
uniform float roughness = 0.35;
uniform float shine = 0.35;

void fragment() {
	ALBEDO = texture(colour, UV).rgb * tone * surroundings.rgb;
	ROUGHNESS = roughness;
	SPECULAR = shine;
}
