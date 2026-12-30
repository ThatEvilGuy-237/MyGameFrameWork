const float AROUND = 6.2831853;

uniform float force = 0.0;
uniform float rest_unit = 1.0;

float square(float x) {
	return x * x;
}

float dice2(vec2 p) {
	vec3 q = fract(vec3(p.xyx) * 0.1031);
	q += dot(q, q.yzx + 33.33);
	return fract((q.x + q.y) * q.z);
}

float dice(vec3 p) {
	p = fract(p * 0.1031);
	p += dot(p, p.zyx + 31.32);
	return fract((p.x + p.y) * p.z);
}

vec3 dices(vec3 p) {
	vec3 q = fract(p * vec3(0.1031, 0.1030, 0.0973));
	q += dot(q, q.yxz + 33.33);
	return fract((q.xxy + q.yxx) * q.zyx);
}

float cloud(vec3 p) {
	vec3 i = floor(p);
	vec3 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float low = mix(mix(dice(i), dice(i + vec3(1.0, 0.0, 0.0)), f.x), mix(dice(i + vec3(0.0, 1.0, 0.0)), dice(i + vec3(1.0, 1.0, 0.0)), f.x), f.y);
	float high = mix(mix(dice(i + vec3(0.0, 0.0, 1.0)), dice(i + vec3(1.0, 0.0, 1.0)), f.x), mix(dice(i + vec3(0.0, 1.0, 1.0)), dice(i + vec3(1.0, 1.0, 1.0)), f.x), f.y);
	return mix(low, high, f.z);
}

float luma(vec3 c) {
	return dot(c, vec3(0.2126, 0.7152, 0.0722));
}

float lightness(vec3 c) {
	return pow(max(luma(c), 0.0), 0.33333);
}

float body_size(mat4 model) {
	return length(model[0].xyz) * rest_unit;
}
