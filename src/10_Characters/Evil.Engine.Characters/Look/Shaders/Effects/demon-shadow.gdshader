shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_always, shadows_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-loom.gdshaderinc"

uniform vec3 tone = vec3(0.004, 0.001, 0.007);
uniform vec3 streaks = vec3(0.0);
uniform float swell = 0.0;
uniform float behind = 0.0;

varying vec3 spot;
varying float height;

void vertex() {
	vec3 rest = CUSTOM0.xyz / rest_unit;
	vec3 at = VERTEX / rest_unit;
	vec3 o = into_skull(rest);
	float head = smoothstep(-0.185, -0.105, o.y) * (1.0 - smoothstep(0.25, 0.33, length(o.xz)));
	float jag = cloud(at * vec3(15.0, 6.0, 15.0) - vec3(0.0, TIME * 0.9, 0.0));
	float fine = cloud(at * vec3(38.0, 12.0, 38.0) - vec3(0.0, TIME * 1.5, 0.0));
	float spike = pow(smoothstep(0.50, 0.92, jag), 1.6) * 0.100 + square(smoothstep(0.55, 0.95, fine)) * 0.040;
	float low = smoothstep(0.50, 0.10, at.y / 1.75);
	spike *= 1.0 - 0.85 * smoothstep(-0.40, -0.20, o.y) * (1.0 - smoothstep(0.22, 0.34, length(o.xz)));
	at += (TANGENT * 0.8 + vec3(0.0, 1.0, 0.0)) * (0.004 + spike * (0.40 + 0.90 * force) * (1.0 - 0.4 * low)) * (1.0 - head);
	vec3 u = normalize(o + vec3(0.0, 0.0, 1e-5));
	float tuft = pow(abs(fract(atan(u.y + 0.35, abs(u.x)) * 2.4) - 0.5) * 2.0, 3.0) * smoothstep(0.35, 0.85, abs(u.x)) * smoothstep(0.35, -0.25, u.y) * smoothstep(0.62, 0.30, u.z);
	at = mix(at, posed(head_space, from_skull(u * (skull(u) + swell + 0.034 * tuft))), head);
	at += TANGENT * swell * (1.0 - head);
	spot = at;
	height = at.y / 1.75;
	float size = body_size(MODEL_MATRIX);
	vec3 place = (VIEW_MATRIX * vec4(looming(at, MODEL_MATRIX[3].xyz, size, CAMERA_POSITION_WORLD, TIME), 1.0)).xyz;
	place *= 1.0 + behind * size / max(length(place), 0.1);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	float melts = cloud(spot * vec3(9.0, 5.0, 9.0) - vec3(0.0, TIME * 1.1, 0.0)) * 0.6 + cloud(spot * vec3(24.0, 11.0, 24.0) - vec3(0.0, TIME * 1.9, 0.0)) * 0.4;
	float there = smoothstep(0.02, 0.42, height) * 1.1 + 0.05;
	if (melts > there || force < 0.001) {
		discard;
	}
	float drift = cloud(spot * vec3(7.0, 2.6, 7.0) - vec3(0.0, TIME * 0.42, 0.0)) * 0.55 + cloud(spot * vec3(17.0, 6.0, 17.0) - vec3(0.0, TIME * 0.8, 0.0)) * 0.45;
	ALBEDO = tone + streaks * smoothstep(0.52, 0.86, drift);
	ALPHA = 1.0;
}
