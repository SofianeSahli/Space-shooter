shader_type canvas_item;

uniform float time_scale = 20.0;

void fragment() {
	float noise = sin(UV.y * 10.0 + TIME * time_scale) * 0.5 + 0.5;

	vec3 color = mix(
		vec3(1.0, 0.3, 0.0),
		vec3(1.0, 1.0, 0.2),
		noise
	);

	float alpha = smoothstep(1.0, 0.2, UV.y);

	COLOR = vec4(color, alpha);
}