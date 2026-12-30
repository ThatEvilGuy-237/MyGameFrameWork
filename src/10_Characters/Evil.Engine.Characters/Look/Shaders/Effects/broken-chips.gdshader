shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_always, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-cells.gdshaderinc"

uniform sampler2D seen : hint_screen_texture, repeat_disable, filter_linear;

varying vec3 rest;
varying vec3 owner;
varying vec4 was;
varying float loose;

vec3 spun(vec3 v, vec3 around, float turn) {
	return v * cos(turn) + cross(around, v) * sin(turn) + around * dot(around, v) * (1.0 - cos(turn));
}

void vertex() {
	rest = CUSTOM0.xyz / rest_unit;
	was = PROJECTION_MATRIX * (MODELVIEW_MATRIX * vec4(VERTEX, 1.0));
	owner = cell_at(rest).name;
	loose = loosened(owner);
	vec3 luck = dices(owner + 95.5);
	vec3 centre = middle_of(owner);
	float share = loose * (0.80 + 0.20 * sin(TIME * 1.15 + luck.z * AROUND + owner.y * 0.7));
	float gone = share * share;
	float turn = gone * (luck.x - 0.5) * 3.0 + share * sin(TIME * 0.7 + luck.y * AROUND) * 0.10;
	vec3 outward = normalize(vec3(centre.x * 1.1, 0.09 * (luck.y - 0.2), centre.z) * 5.2 + (luck - 0.5) * 1.3 + 0.001);
	vec3 o = rest - centre;
	vec3 moved = spun(o, normalize(luck - 0.5 + 0.001), turn) * (1.0 - 0.10 * gone) - o;
	moved += outward * (0.006 + gone * (0.050 + 0.260 * luck.z * luck.z)) + vec3(0.0, gone * 0.052, 0.0);
	VERTEX += moved * rest_unit;
	if (loose < 0.10) {
		VERTEX = vec3(0.0);
	}
}

void fragment() {
	vec3 rounded = floor(owner + 0.5);
	vec3 off = abs(owner - rounded);
	if (max(off.x, max(off.y, off.z)) > 0.002 || loose < 0.10) {
		discard;
	}
	Cell cell = cell_at(rest);
	float apart = (sqrt(cell.two) - sqrt(cell.one)) * GRAIN;
	vec3 own = texture(seen, was.xy / was.w * 0.5 + 0.5).rgb * vec3(0.80, 0.68, 0.62);
	vec3 tone = FRONT_FACING ? own : vec3(0.22, 0.030, 0.010);
	float edge = 1.0 - smoothstep(0.004, 0.011, apart);
	ALBEDO = mix(tone, fire(0.62 + 0.3 * edge), edge * 0.85);
	ALPHA = 1.0;
}
