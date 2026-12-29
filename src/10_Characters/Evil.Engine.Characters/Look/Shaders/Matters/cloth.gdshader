shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;

uniform vec4 surroundings : source_color = vec4(1.0);
uniform vec3 tone : source_color = vec3(1.0);
uniform sampler2D colour : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D relief : hint_normal, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D grain : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D grain_light : hint_default_white, filter_linear_mipmap_anisotropic, repeat_enable;
uniform float relief_depth = 1.0;
uniform float grain_repeats = 1.0;
uniform float grain_depth = 0.0;
uniform float grain_strength = 0.0;
uniform sampler2D glow : source_color, hint_default_black, filter_linear_mipmap_anisotropic, repeat_disable;
uniform float glow_strength = 0.0;
uniform float through = 0.0;
uniform float roughness = 0.85;
uniform float shine = 0.25;
uniform float fuzz = 0.2;

void fragment() {
	vec2 bend = (texture(relief, UV).xy * 2.0 - 1.0) * relief_depth;
	bend += (texture(grain, UV * grain_repeats).xy * 2.0 - 1.0) * grain_depth;
	float threads = mix(1.0, texture(grain_light, UV * grain_repeats).r * 2.0, grain_strength);
	ALBEDO = texture(colour, UV).rgb * tone * surroundings.rgb * threads;
	NORMAL_MAP = vec3(bend * 0.5 + 0.5, 1.0);
	ROUGHNESS = roughness;
	SPECULAR = shine;
	RIM = fuzz;
	RIM_TINT = 0.7;
	BACKLIGHT = ALBEDO * through;
	EMISSION = texture(glow, UV).rgb * glow_strength;
}
