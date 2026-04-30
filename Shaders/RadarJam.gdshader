shader_type canvas_item;

uniform float thickness = 0.1;

void fragment()
{
    float dist = distance(UV, vec2(0.5));
    float ring = smoothstep(0.5, 0.5 - thickness, dist)
               - smoothstep(0.5 - thickness, 0.5 - thickness * 2.0, dist);

    COLOR = vec4(0.3, 0.8, 1.0, ring);
}