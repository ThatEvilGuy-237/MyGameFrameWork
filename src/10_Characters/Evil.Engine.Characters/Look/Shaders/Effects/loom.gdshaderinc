const float HUGE = 1.10;
const float FAR = 0.42;

uniform mat4 head_space = mat4(1.0);
uniform vec3 skull_at = vec3(0.0, 1.6, 0.0);
uniform vec3 skull_across = vec3(1.0, 0.0, 0.0);
uniform vec3 skull_upward = vec3(0.0, 1.0, 0.0);
uniform vec3 skull_forward = vec3(0.0, 0.0, 1.0);
uniform float lifted = 0.05;

float skull(vec3 u) {
	float down = max(-u.y, 0.0);
	vec3 r = vec3(mix(0.122, 0.086, smoothstep(0.20, 0.95, down)), u.y > 0.0 ? 0.122 : 0.158, 0.112);
	return HUGE / length(u / r);
}

vec3 from_skull(vec3 o) {
	return skull_at + skull_across * o.x + skull_upward * o.y + skull_forward * o.z;
}

vec3 into_skull(vec3 spot) {
	vec3 o = spot - skull_at;
	return vec3(dot(o, skull_across), dot(o, skull_upward), dot(o, skull_forward));
}

vec3 posed(mat4 space, vec3 spot) {
	return (space * vec4(spot * rest_unit, 1.0)).xyz / rest_unit;
}

vec3 looming(vec3 at, vec3 root, float size, vec3 eye_place, float clock) {
	vec3 toward = normalize(vec3(eye_place.x - root.x, 0.0, eye_place.z - root.z) + 1e-5);
	vec3 right = vec3(toward.z, 0.0, -toward.x);
	float up = clamp(at.y / 1.75, 0.0, 1.4);
	float big = mix(1.24, 1.32, force);
	float broad = big * mix(0.92, 1.32, smoothstep(0.42, 0.76, up)) * mix(1.0, 0.80, smoothstep(0.80, 0.90, up));
	float risen = smoothstep(0.0, 0.42, force);
	vec3 made = vec3(at.x * broad, at.y * big, at.z * broad) * mix(0.55, 1.0, risen);
	made.x += sin(clock * 0.7 + up * 2.2) * 0.021;
	made.y += lifted + 0.021 * sin(clock * 0.9);
	return root + (right * made.x + vec3(0.0, made.y, 0.0) + toward * (made.z - FAR)) * size;
}
