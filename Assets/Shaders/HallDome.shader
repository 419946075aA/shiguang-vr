Shader "Shiguang/HallDome"
{
    Properties
    {
        _LowColor ("Low Color", Color) = (0.17, 0.14, 0.11, 1)
        _MidColor ("Mid Color", Color) = (0.07, 0.09, 0.12, 1)
        _HighColor ("High Color", Color) = (0.02, 0.03, 0.05, 1)
        _OculusColor ("Oculus Color", Color) = (1.0, 0.82, 0.55, 1)
        _StarColor ("Star Color", Color) = (0.85, 0.92, 1.0, 1)
        _NebulaColor ("Nebula Color", Color) = (0.32, 0.38, 0.62, 1)
        _Center ("Center XZ", Vector) = (0, 0, -0.8, 0)
        _LowY ("Low Y", Float) = 0
        _MidY ("Mid Y", Float) = 3.2
        _HighY ("High Y", Float) = 6.4
        _OculusRadius ("Oculus Radius", Float) = 2.6
        _StarDensity ("Star Density", Float) = 0.986
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        Lighting Off
        Fog { Mode Off }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
            };

            fixed4 _LowColor;
            fixed4 _MidColor;
            fixed4 _HighColor;
            fixed4 _OculusColor;
            fixed4 _StarColor;
            fixed4 _NebulaColor;
            float4 _Center;
            float _LowY;
            float _MidY;
            float _HighY;
            float _OculusRadius;
            float _StarDensity;

            v2f vert (appdata v)
            {
                v2f o;
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityWorldToClipPos(float4(o.world, 1.0));
                return o;
            }

            float hash31 (float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float noise3 (float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = lerp(lerp(hash31(i), hash31(i + float3(1, 0, 0)), f.x),
                              lerp(hash31(i + float3(0, 1, 0)), hash31(i + float3(1, 1, 0)), f.x), f.y);
                float b = lerp(lerp(hash31(i + float3(0, 0, 1)), hash31(i + float3(1, 0, 1)), f.x),
                              lerp(hash31(i + float3(0, 1, 1)), hash31(i + float3(1, 1, 1)), f.x), f.y);
                return lerp(a, b, f.z);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float low = saturate((i.world.y - _LowY) / max(0.001, _MidY - _LowY));
                float high = saturate((i.world.y - _MidY) / max(0.001, _HighY - _MidY));
                fixed3 color = lerp(_LowColor.rgb, _MidColor.rgb, low);
                color = lerp(color, _HighColor.rgb, high * high);

                float2 offset = i.world.xz - float2(_Center.x, _Center.z);
                float radius = length(offset);
                float glow = saturate(1.0 - radius / max(0.001, _OculusRadius));
                color += _OculusColor.rgb * glow * glow * glow * 0.85;

                // Above the cornice the dome becomes a night sky: a nebula band and a
                // field of stars, both keyed on direction so there is no seam.
                float3 direction = normalize(float3(offset.x, i.world.y, offset.y));
                float sky = saturate((i.world.y - 2.2) / 2.4);
                float nebula = noise3(direction * 2.6) * 0.62 + noise3(direction * 6.3 + 4.7) * 0.38;
                color += _NebulaColor.rgb * smoothstep(0.46, 0.86, nebula) * sky * 0.42;

                float3 cell = direction * 64.0;
                float3 index = floor(cell);
                float seed = hash31(index);
                float3 local = frac(cell) - 0.5;
                float star = step(_StarDensity, seed) * smoothstep(0.20, 0.0, length(local));
                float twinkle = 0.75 + 0.25 * sin(_Time.y * (1.5 + seed * 40.0) + seed * 60.0);
                color += _StarColor.rgb * star * twinkle * sky * 1.4;

                return fixed4(color, 1.0);
            }
            ENDCG
        }
    }
}
