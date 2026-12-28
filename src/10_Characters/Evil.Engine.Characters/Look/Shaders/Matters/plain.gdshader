shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;

uniform vec4 surroundings : source_color = vec4(1.0);
uniform vec3 tone : source_color = vec3(1.0);
uniform sampler2D colour : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D relief : hint_normal, filter_linear_mipmap_anisotropic, repeat_disable;
uniform float relief_depth = 1.0;
uniform float roughness = 0.5;
uniform float shine = 0.5;
uniform float metal = 0.0;

void fragment() {
	vec2 bend = (texture(relief, UV).xy * 2.0 - 1.0) * relief_depth;
	ALBEDO = texture(colour, UV).rgb * tone * surroundings.rgb;
	NORMAL_MAP = vec3(bend * 0.5 + 0.5, 1.0);
	ROUGHNESS = roughness;
	SPECULAR = shine;
	METALLIC = metal;
}
