shader_type canvas_item;

uniform float fill : hint_range(0.0, 1.0) = 1.0; // 1 = full, 0 = empty
uniform vec4 tint_color : source_color = vec4(0.0, 0.0, 0.0, 0.6);

void fragment()
{
    vec2 uv = UV;

    // Cut from TOP → DOWN
    if (uv.y < (1.0 - fill))
        discard;

    COLOR = texture(TEXTURE, UV) * tint_color;
}