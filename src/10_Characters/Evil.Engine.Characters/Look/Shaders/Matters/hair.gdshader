shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx, alpha_to_coverage;

uniform vec4 surroundings : source_color = vec4(1.0);
uniform vec3 tone : source_color = vec3(1.0);
uniform sampler2D colour : source_color, hint_default_white, filter_linear_mipmap_anisotropic, repeat_disable;
uniform float cut = 0.3;
uniform float roughness = 0.5;
uniform float shine = 0.35;
uniform float gleam = 0.6;

void fragment() {
	vec4 lock = texture(colour, UV);
	float far = textureQueryLod(colour, UV).x;
	ALBEDO = lock.rgb * COLOR.rgb * tone * surroundings.rgb;
	ALPHA = clamp(lock.a * (1.0 + far * 0.3), 0.0, 1.0);
	ALPHA_SCISSOR_THRESHOLD = cut;
	ALPHA_ANTIALIASING_EDGE = 0.25;
	ALPHA_TEXTURE_COORDINATE = UV * vec2(textureSize(colour, 0));
	ROUGHNESS = roughness;
	SPECULAR = shine;
	ANISOTROPY = gleam;
	ANISOTROPY_FLOW = vec2(0.0, 1.0);
	BACKLIGHT = ALBEDO * 0.25;
}
