shader_type canvas_item;

uniform float speed = 0.02;
uniform float intensity = 0.003;
uniform vec3 color = vec3(0.3, 0.5, 1.0);

float hash(vec2 p)
{
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p)
{
    vec2 i = floor(p);
    vec2 f = fract(p);

    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));

    vec2 u = f * f * (3.0 - 2.0 * f);

    return mix(a, b, u.x) +
           (c - a) * u.y * (1.0 - u.x) +
           (d - b) * u.x * u.y;
}

// 🔥 Fractal noise (adds detail, removes blockiness)
float fbm(vec2 uv)
{
    float value = 0.0;
    float amp = 0.5;

    for (int i = 0; i < 4; i++)
    {
        value += noise(uv) * amp;
        uv *= 2.0;
        amp *= 0.5;
    }

    return value;
}

void fragment()
{
    vec2 uv = UV * 12.0; // 🔥 higher scale = smaller shapes

    float t = TIME * speed;

    // multi-layer movement (breaks grid look)
    float n1 = fbm(uv + vec2(t, t * 0.5));
    float n2 = fbm(uv * 1.3 - vec2(t * 0.3, t * 0.8));

    float nebula = (n1 + n2) * 0.5;

    // soften
    nebula = smoothstep(0.5, 0.8, nebula);

    vec3 base = vec3(0.02, 0.03, 0.06);
    vec3 final = base + color * nebula * intensity;

    COLOR = vec4(final, 1.0);
}