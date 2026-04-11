shader_type canvas_item;

uniform vec4 top_color : source_color = vec4(0.1, 0.2, 0.5, 1.0);
uniform vec4 bottom_color : source_color = vec4(0.0, 0.0, 0.1, 1.0);

uniform float time;

void fragment()
{
    float wave = sin(UV.x * 5.0 + TIME) * 0.02;
    float t = UV.y + wave;

    COLOR = mix(top_color, bottom_color, t);
}