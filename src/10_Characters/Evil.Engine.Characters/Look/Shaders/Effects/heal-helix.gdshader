shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

const float HIGH = 2.12;
const float HALF = 0.075;

varying float across;
varying float along;
varying float pulse;

vec3 strand(float y, float phase) {
	float turn = y * 4.6 - TIME * 2.3 + phase;
	float wide = 0.390 + 0.035 * sin(y * 3.0 + TIME);
	return vec3(cos(turn) * wide, y, sin(turn) * wide);
}

void vertex() {
	float phase = VERTEX.x * AROUND * 0.5;
	across = UV.x * 2.0 - 1.0;
	along = UV.y;
	float y = along * HIGH;
	vec3 here = (MODELVIEW_MATRIX * vec4(strand(y, phase), 1.0)).xyz;
	vec3 next = (MODELVIEW_MATRIX * vec4(strand(y + 0.01, phase), 1.0)).xyz;
	vec3 side = normalize(cross(next - here, here));
	pulse = 0.45 + 0.55 * square(0.5 + 0.5 * sin(y * 8.0 - TIME * 6.5 + phase));
	POSITION = PROJECTION_MATRIX * vec4(here + side * across * HALF * length(MODEL_MATRIX[0].xyz), 1.0);
}

void fragment() {
	float ends = smoothstep(0.0, 0.12, along) * smoothstep(1.0, 0.84, along);
	float off = abs(across);
	float core = 1.0 - smoothstep(0.05 + 0.05 * pulse, 0.05 + 0.05 * pulse + max(fwidth(across), 0.02), off);
	float halo = exp(-off * 5.0) * (1.0 - smoothstep(0.75, 1.0, off));
	ALBEDO = (vec3(1.0, 0.86, 0.42) * core * 2.6 + vec3(0.12, 0.95, 0.42) * halo * 0.55 * pulse) * ends * smoothstep(0.0, 0.6, force);
}
