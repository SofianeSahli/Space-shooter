shader_type canvas_item;

uniform vec4 glow_color : source_color = vec4(0.2, 0.8, 1.0, 1.0);
uniform float intensity = 2.0;
uniform float progress = 0.0; // 0 → 1
uniform float enabled = 0.0;  // 🔥 NEW (0 = off, 1 = on)

void fragment()
{
    vec4 tex = texture(TEXTURE, UV);

    float pulse = pow(sin(progress * 3.14159), 2.0);

    vec3 final = glow_color.rgb * intensity * pulse * enabled;

    COLOR = vec4(tex.rgb + final, tex.a);
}