shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

uniform sampler2D weave : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform vec4 edge : source_color = vec4(1.0);
uniform float strength = 1.0;

void fragment() {
	float old = clamp(COLOR.r, 0.0, 1.0);
	float young = 1.0 - old;
	float gone = old * 1.25 - 0.12 + 0.07 * old * sin(UV.x * 41.0) * sin(UV.x * 17.0 + 1.3);
	float cloth = smoothstep(gone, gone + 0.12, UV.y) * smoothstep(0.0, 0.10, UV.y);
	vec4 seen = texture(weave, vec2(UV.x, 1.0 - UV.y));
	float there = cloth * seen.a * smoothstep(0.0, 0.35, young);
	float hot = smoothstep(1.0 - 0.18 * young - 0.03, 0.995, UV.y) * young * young;
	ALBEDO = (seen.rgb * there + edge.rgb * hot * 2.4) * strength;
	ALPHA = there * 0.62;
}
