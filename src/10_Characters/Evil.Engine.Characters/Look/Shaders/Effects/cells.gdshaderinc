const float GRAIN = 0.118;

uniform vec3 wound = vec3(0.12, 1.36, 0.05);
uniform vec3 face = vec3(0.0, -99.0, 0.0);
uniform vec3 eye_one = vec3(0.0, -99.0, 0.0);
uniform vec3 eye_two = vec3(0.0, -99.0, 0.0);

struct Cell {
	vec3 name;
	float one;
	float two;
	vec3 first;
	vec3 next;
};

vec3 inside_of(vec3 cell) {
	return dices(cell + 64.5) * 0.86 + 0.07;
}

vec3 middle_of(vec3 cell) {
	return (cell + inside_of(cell)) * GRAIN;
}

Cell cell_at(vec3 spot) {
	vec3 q = spot / GRAIN;
	vec3 i = floor(q);
	vec3 f = q - i;
	Cell found = Cell(i, 9.0, 9.0, vec3(1.0), vec3(1.0));
	for (int k = 0; k < 27; k++) {
		vec3 g = vec3(float(k % 3), float((k / 3) % 3), float(k / 9)) - 1.0;
		vec3 r = g + inside_of(i + g) - f;
		float d = dot(r, r);
		if (d < found.one) {
			found.two = found.one;
			found.next = found.first;
			found.one = d;
			found.first = r;
			found.name = i + g;
		} else if (d < found.two) {
			found.two = d;
			found.next = r;
		}
	}
	return found;
}

float torn(vec3 spot, float from, float to) {
	float reach = 0.03 + 2.10 * force * force;
	float ragged = (cloud(spot * 4.0 + 9.0) - 0.5) * 0.42;
	return (1.0 - smoothstep(from, to, distance(spot, wound) / reach + ragged)) * smoothstep(0.0, 0.06, force);
}

float spared(vec3 spot, float from, float to) {
	return smoothstep(from, to, min(distance(spot, eye_one), distance(spot, eye_two)));
}

float loosened(vec3 cell) {
	vec3 luck = dices(cell + 95.5);
	vec3 centre = middle_of(cell);
	float share = torn(centre, 0.18, 1.0) * mix(0.50, 1.0, luck.x) * step(0.10, luck.y);
	return share * mix(mix(0.10, 0.70, smoothstep(0.75, 1.0, force)), 1.0, smoothstep(0.115, 0.160, distance(centre, face)));
}

vec3 fire(float heat) {
	return mix(vec3(0.80, 0.060, 0.005) * 1.1, vec3(1.0, 0.46, 0.10) * 2.4, smoothstep(0.55, 1.0, heat));
}
