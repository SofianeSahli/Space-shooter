shader_type canvas_item;

uniform float reveal : hint_range(0.0, 1.0) = 1.0;
uniform float direction : hint_range(0.0, 1.0) = 0.0; 
// 0 = vanish top->bottom, 1 = appear bottom->top

uniform float distortion_strength = 0.02;
uniform float glow_strength = 0.6;
uniform vec4 glow_color : source_color = vec4(0.3, 0.8, 1.0, 1.0);

void fragment()
{
    vec2 uv = UV;

    // ----------------------------
    // 🌊 DISTORTION (only during transition)
    // ----------------------------
    float fade_factor = 1.0 - abs(reveal - 0.5) * 2.0;

    uv.x += sin(uv.y * 25.0 + TIME * 2.0) * distortion_strength * fade_factor;

    // ----------------------------
    // 🎯 DIRECTION CONTROL
    // ----------------------------
    float mask_uv = mix(UV.y, 1.0 - UV.y, direction);

    float mask = step(mask_uv, reveal);

    vec4 tex = texture(TEXTURE, uv);

    // ----------------------------
    // ✨ GLOW EDGE
    // ----------------------------
    float edge = smoothstep(reveal, reveal + 0.08, mask_uv);

    vec3 glow = glow_color.rgb * (1.0 - edge) * glow_strength * fade_factor;

    // ----------------------------
    // FINAL COLOR
    // ----------------------------
    COLOR = vec4(tex.rgb * mask + glow, tex.a * mask);
}