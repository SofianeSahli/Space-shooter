shader_type canvas_item;

uniform float glow_strength = 2.0;
uniform vec4 glow_color : source_color = vec4(0.3, 0.8, 1.0, 1.0);

void fragment() {
    vec4 tex = texture(TEXTURE, UV);
    
    // boost brightness beyond 1.0 → triggers glow
    COLOR = tex + glow_color * glow_strength * tex.a;
}