shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-cells.gdshaderinc"

const float THICK = 0.013;

uniform float eye = 0.0;

varying vec3 rest;
varying float metre;

void vertex() {
	rest = CUSTOM0.xyz / rest_unit;
	metre = body_size(MODEL_MATRIX);
}

float gap_of(Cell cell, vec3 flat_way) {
	vec3 way = cell.first / max(sqrt(cell.one), 1e-4) - cell.next / max(sqrt(cell.two), 1e-4);
	way -= flat_way * dot(way, flat_way);
	return (sqrt(cell.two) - sqrt(cell.one)) * GRAIN / max(length(way), 0.5);
}

vec3 slid(vec3 spot, vec3 at, vec3 toward, vec3 up, float deep) {
	vec3 lean = (toward - up * dot(toward, up)) / max(dot(toward, up), 0.30) * deep;
	vec3 px = dFdx(at);
	vec3 py = dFdy(at);
	float a = dot(px, px);
	float b = dot(px, py);
	float c = dot(py, py);
	vec2 to = vec2(dot(px, lean), dot(py, lean));
	vec2 step_ = vec2(c * to.x - b * to.y, a * to.y - b * to.x) / max(a * c - b * b, 1e-14);
	return spot - (dFdx(spot) * step_.x + dFdy(spot) * step_.y);
}

void fragment() {
	vec4 laid = vec4(0.010, 0.002, 0.0, 0.34) * smoothstep(0.0, 0.25, force);
	vec3 across = dFdx(rest);
	vec3 along = dFdy(rest);
	float px = max(length(across), length(along));
	vec3 flat_way = normalize(cross(across, along) + 1e-12);
	Cell cell = cell_at(rest);
	float apart = gap_of(cell, flat_way);
	float crack = torn(rest, 0.70, 1.55) * spared(rest, 0.020, 0.042) * (1.0 - eye);
	float width = (0.0012 + 0.0024 * crack) * smoothstep(0.02, 0.35, crack);
	float glow = crack * (1.0 - smoothstep(width, width + max(px * 1.2, 0.0019), apart));
	glow = max(glow, crack * 0.34 * exp(-apart / 0.0075));
	float hole = smoothstep(0.10, 0.15, loosened(cell.name)) * step(width, apart) * (1.0 - eye);
	if (hole > 0.01) {
		vec3 deep = slid(rest, VERTEX, VIEW, NORMAL, THICK * metre);
		Cell under = cell_at(deep);
		float veins = cloud(deep * 19.0 - vec3(0.0, TIME * 0.5, 0.0)) * 0.6 + cloud(deep * 47.0 - vec3(0.0, TIME * 0.9, 0.0)) * 0.4;
		vec3 core = mix(vec3(0.16, 0.006, 0.002), vec3(0.85, 0.09, 0.008), smoothstep(0.30, 0.60, veins));
		core = mix(core, vec3(1.0, 0.42, 0.09) * 1.7, smoothstep(0.58, 0.82, veins));
		float wall = 1.0 - step(0.10, loosened(under.name));
		core = mix(core, vec3(0.16, 0.022, 0.008), wall);
		laid = mix(laid, vec4(core, 1.0), hole);
	}
	laid = mix(laid, vec4(fire(glow), 1.0), glow);
	ALBEDO = laid.rgb;
	ALPHA = laid.a;
}
