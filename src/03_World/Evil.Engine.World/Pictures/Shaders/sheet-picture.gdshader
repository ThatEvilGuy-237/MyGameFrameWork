shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

uniform sampler2D sheet : source_color, filter_linear_mipmap, repeat_disable;
uniform vec2 grid = vec2(1.0);
uniform float shown = 0.0;
uniform float turn = 0.0;
uniform float strength = 1.0;
uniform float there = 1.0;
uniform float toward = 0.0;
uniform bool faces = true;

void vertex() {
	vec2 at = vec2(VERTEX.x * cos(turn) - VERTEX.y * sin(turn), VERTEX.x * sin(turn) + VERTEX.y * cos(turn));
	vec3 middle = MODELVIEW_MATRIX[3].xyz;
	float far = max(length(middle), 0.001);
	float nearer = max(far - toward, 0.05) / far;
	vec3 flat_ = vec3(at * vec2(length(MODEL_MATRIX[0].xyz), length(MODEL_MATRIX[1].xyz)), 0.0);
	vec3 off = faces ? flat_ : mat3(MODELVIEW_MATRIX) * vec3(at, 0.0);
	POSITION = PROJECTION_MATRIX * vec4((middle + off) * nearer, 1.0);
}

void fragment() {
	vec2 cell = vec2(mod(shown, grid.x), floor(shown / grid.x));
	vec4 seen = texture(sheet, (cell + clamp(UV, 0.002, 0.998)) / grid);
	ALBEDO = seen.rgb * strength * there;
	ALPHA = seen.a * there;
}
