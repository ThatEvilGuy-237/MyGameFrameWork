float stars(vec3 way, float many, float few, float clock) {
	vec3 q = way * many;
	vec3 i = floor(q);
	vec3 r = dices(i);
	float on = step(few, dice(i + 7.0));
	float far = length(fract(q) - (0.22 + 0.56 * r));
	float blink = 0.72 + 0.28 * sin(clock * (1.0 + 3.0 * r.x) + r.y * AROUND);
	return on * pow(smoothstep(0.17, 0.0, far), 2.2) * blink * (0.25 + 0.95 * r.z * r.z);
}

float fog(vec3 q) {
	float total = 0.0;
	float part = 0.5;
	for (int i = 0; i < 4; i++) {
		total += cloud(q) * part;
		q = q * 2.03 + 11.7;
		part *= 0.5;
	}
	return total / 0.9375;
}

vec3 sky(vec3 way, float rich, float clock) {
	float veil = fog(way * 2.6 + fog(way * 3.1 + 5.0) * 1.3);
	float other = fog(way * 4.2 + 20.0 + veil);
	vec3 s = vec3(0.0016, 0.0014, 0.0060);
	s += vec3(0.085, 0.018, 0.190) * square(smoothstep(0.42, 0.86, veil)) * rich;
	s += vec3(0.250, 0.022, 0.100) * pow(smoothstep(0.52, 0.90, other), 2.2) * rich;
	s += vec3(0.018, 0.070, 0.210) * square(smoothstep(0.50, 0.92, 1.0 - veil)) * rich * 0.7;
	s += vec3(0.78, 0.84, 1.00) * (stars(way, 26.0, 0.66, clock) * 1.5 + stars(way, 47.0, 0.55, clock) * 0.85 + stars(way, 90.0, 0.45, clock) * 0.45) * 2.6;
	return s;
}
