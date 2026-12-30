shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"

const float PANES = 14.0;
const float ROWS = 5.0;
const float ROUND_ABOUT = 4.52;
const float HIGH = 2.12;

float off_line(float at) {
	return abs(fract(at + 0.5) - 0.5);
}

void fragment() {
	float a = UV.x * PANES + UV.y * ROWS;
	float b = UV.x * PANES - UV.y * ROWS;
	float near = clamp(1.0 - square(UV.y) * 0.75, 0.12, 1.0);
	float lead = 0.022 / near;
	float line_a = 1.0 - smoothstep(lead, lead + fwidth(a) * 1.3 + 0.008, off_line(a));
	float line_b = 1.0 - smoothstep(lead, lead + fwidth(b) * 1.3 + 0.008, off_line(b));
	float lattice = max(line_a, line_b);
	vec2 cell = vec2(mod(floor(a), PANES), mod(floor(b), PANES));
	float mood = dice2(cell + vec2(3.7, 1.9));
	float glint = pow(0.5 + 0.5 * sin(TIME * 1.25 + mood * AROUND), 9.0);
	float knot = exp(-(off_line(a) + off_line(b)) * 15.0 * near);
	float twinkle = 0.55 + 0.45 * sin(TIME * 3.1 + dice2(vec2(mod(floor(a + 0.5), PANES), mod(floor(b + 0.5), PANES))) * AROUND);
	float facing = min(abs(dot(NORMAL, VIEW)), 1.0);
	float edge = pow(1.0 - facing, 2.4);
	float aside = mix(1.0, 0.36, smoothstep(0.30, 0.92, facing));
	float shut = mix(0.13, 1.03, force);
	float inside = smoothstep(shut + 0.004, shut - 0.05, UV.y);
	float brim = exp(-square((UV.y - shut) / 0.0065)) * smoothstep(1.0, 0.93, shut);
	float lift = mix(0.55, 1.0, smoothstep(0.0, shut, UV.y));
	vec3 gold = vec3(1.0, 0.62, 0.20);
	vec3 cream = vec3(1.0, 0.88, 0.62);
	vec3 light = gold * lattice * 0.80 * lift * aside;
	light += cream * knot * twinkle * 0.95 * aside;
	light += mix(gold, cream, 0.5) * (0.004 + 0.09 * glint * aside) * (1.0 - lattice);
	light += gold * edge * 0.45;
	light *= inside;
	light += mix(gold, cream, 0.6) * brim * 1.15;
	float side = FRONT_FACING ? 1.0 : 0.34;
	ALBEDO = light * side * smoothstep(0.0, 0.12, force) * smoothstep(0.0, 0.02, UV.y);
}
