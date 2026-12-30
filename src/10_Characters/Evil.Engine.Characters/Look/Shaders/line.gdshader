shader_type spatial;
render_mode unshaded, cull_front, shadows_disabled;

uniform vec3 line_color = vec3(0.05, 0.02, 0.04);
uniform float width = 0.003;
uniform vec4 surroundings : source_color = vec4(1.0);
uniform float least_pixels = 1.0;
uniform float least_share = 0.0;
uniform vec3 glow_color = vec3(0.0);
uniform float glow_amount = 0.0;

void vertex() {
	if (IN_SHADOW_PASS) {
		POSITION = vec4(2.0, 2.0, 2.0, 1.0);
	} else {
		vec3 place = (MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
		vec3 outward = normalize(MODELVIEW_NORMAL_MATRIX * TANGENT);
		float size = length(MODEL_MATRIX[0].xyz);
		float seen = 2.0 * abs(place.z) / abs(PROJECTION_MATRIX[1][1]);
		float least = max(least_pixels / VIEWPORT_SIZE.y, least_share) * seen;
		place += outward * max(width * size, least) * COLOR.a;
		POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
	}
}

void fragment() {
	vec3 line = mix(line_color * surroundings.rgb, glow_color, glow_amount);
#if CURRENT_RENDERER == RENDERER_COMPATIBILITY
	ALBEDO = mix(line * 12.92, 1.055 * pow(max(line, vec3(0.0)), vec3(1.0 / 2.4)) - 0.055, step(vec3(0.0031308), line));
#else
	ALBEDO = line;
#endif
}
