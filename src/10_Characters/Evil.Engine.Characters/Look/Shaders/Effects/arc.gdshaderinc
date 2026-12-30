float kink(vec3 p) {
	vec3 i = floor(p);
	vec3 f = fract(p);
	float low = mix(mix(dice(i), dice(i + vec3(1.0, 0.0, 0.0)), f.x), mix(dice(i + vec3(0.0, 1.0, 0.0)), dice(i + vec3(1.0, 1.0, 0.0)), f.x), f.y);
	float high = mix(mix(dice(i + vec3(0.0, 0.0, 1.0)), dice(i + vec3(1.0, 0.0, 1.0)), f.x), mix(dice(i + vec3(0.0, 1.0, 1.0)), dice(i + vec3(1.0, 1.0, 1.0)), f.x), f.y);
	return mix(low, high, f.z);
}

float arc(vec3 q, float beat, float wide) {
	vec3 warp = vec3(cloud(q * 2.3 + beat * 7.0), cloud(q * 2.3 + beat * 7.0 + 31.0), cloud(q * 2.3 + beat * 7.0 + 57.0)) - 0.5;
	q += (vec3(kink(q * 9.0 + beat * 3.0), kink(q * 9.0 + beat * 3.0 + 13.0), kink(q * 9.0 + beat * 3.0 + 29.0)) - 0.5) * 0.115;
	q += (vec3(kink(q * 23.0 + beat), kink(q * 23.0 + beat + 13.0), kink(q * 23.0 + beat + 29.0)) - 0.5) * 0.040;
	float n = cloud(q * 3.1 + warp * 1.7 + beat * 3.0);
	float m = cloud(q * 7.7 + warp * 2.1 - beat * 5.0);
	float one = 1.0 - smoothstep(0.0, wide, abs(n - 0.5));
	float two = 1.0 - smoothstep(0.0, wide * 1.5, abs(m - 0.5));
	return max(one, two * smoothstep(0.60, 0.72, cloud(q * 1.7 - beat * 2.0 + 90.0)));
}
