shader_type canvas_item;

uniform vec4 glow_color : source_color = vec4(0.2, 0.8, 1.0, 1.0);
uniform float speed = 5.0;
uniform float intensity = 2.0;
uniform float threshold = 0.5; // contrôle ON/OFF

void fragment()
{
    vec4 tex = texture(TEXTURE, UV);

    // 🔥 signal qui clignote
    float pulse = step(threshold, sin(TIME * speed) * 0.5 + 0.5);

    vec3 final = glow_color.rgb * intensity * pulse;

    COLOR = vec4(tex.rgb + final, tex.a);
}