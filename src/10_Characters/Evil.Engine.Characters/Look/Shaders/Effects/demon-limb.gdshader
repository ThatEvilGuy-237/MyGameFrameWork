shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_always, shadows_disabled;

#include "effect-kit.gdshaderinc"
#include "effect-loom.gdshaderinc"

const vec3 HOT = vec3(1.0, 0.0137, 0.112);

uniform vec3 root = vec3(0.0);
uniform float size = 1.0;
uniform mat4 chest_space = mat4(1.0);
uniform float claws = 0.0;

varying vec3 facing;
varying vec3 looks;

vec3 grabbing(vec3 at) {
	float hand = at.x < 0.0 ? -1.0 : 1.0;
	float grab = 0.5 + 0.5 * sin(TIME * 1.25 + hand);
	vec3 q = at + vec3(hand * 0.012 * sin(TIME * 0.8 + hand * 2.0), 0.014 * sin(TIME * 0.95 + hand), 0.0) * smoothstep(1.35, 1.0, at.y);
	float reach = smoothstep(0.95, 0.62, at.y);
	q.x -= hand * reach * reach * 0.055 * grab;
	q.y += reach * reach * 0.030 * grab;
	return q;
}

void vertex() {
	vec3 at = claws > 0.5 ? posed(chest_space, grabbing(VERTEX)) : posed(head_space, from_skull(VERTEX * HUGE));
	vec3 side = claws > 0.5 ? NORMAL : skull_across * NORMAL.x + skull_upward * NORMAL.y + skull_forward * NORMAL.z;
	vec3 place = (VIEW_MATRIX * vec4(looming(at, root, size, CAMERA_POSITION_WORLD, TIME), 1.0)).xyz;
	vec3 toward = normalize(vec3(CAMERA_POSITION_WORLD.x - root.x, 0.0, CAMERA_POSITION_WORLD.z - root.z) + 1e-5);
	vec3 right = vec3(toward.z, 0.0, -toward.x);
	facing = mat3(VIEW_MATRIX) * (right * side.x + vec3(0.0, side.y, 0.0) + toward * side.z);
	looks = -normalize(place);
	POSITION = PROJECTION_MATRIX * vec4(place, 1.0);
}

void fragment() {
	if (force < 0.03) {
		discard;
	}
	float edge = 1.0 - abs(dot(normalize(facing), normalize(looks)));
	ALBEDO = mix(vec3(0.004, 0.001, 0.007), HOT * 1.5, smoothstep(0.58, 0.72, edge));
	ALPHA = 1.0;
}
