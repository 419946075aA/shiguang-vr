Shader "Shiguang/HoloPlanet"
{
    Properties
    {
        _OceanColor ("Ocean", Color) = (0.012, 0.035, 0.070, 1)
        _LandColor ("Land", Color) = (0.08, 0.17, 0.20, 1)
        _AtmosphereColor ("Atmosphere", Color) = (0.25, 0.62, 0.82, 1)
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Cull Back
        ZWrite On
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Packages/jp.keijiro.noiseshader/Shader/SimplexNoise3D.hlsl"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };

            fixed4 _OceanColor;
            fixed4 _LandColor;
            fixed4 _AtmosphereColor;

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                float3 world = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.normal = UnityObjectToWorldNormal(input.normal);
                output.viewDir = normalize(UnityWorldSpaceViewDir(world));
                output.uv = input.uv;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float terrain = SimplexNoise(float3(input.uv * 9.0, 0.35));
                float land = smoothstep(0.03, 0.24, terrain);
                float facing = saturate(dot(normalize(input.normal), normalize(input.viewDir)));
                float rim = pow(1.0 - facing, 3.2);
                float2 cells = frac(input.uv * float2(110, 70));
                float2 edges = min(cells, 1.0 - cells);
                float grid = 1.0 - smoothstep(0.01, 0.06, min(edges.x, edges.y));
                float night = pow(1.0 - facing, 1.6);
                fixed3 base = lerp(_OceanColor.rgb, _LandColor.rgb, land);
                fixed3 rgb = base * (0.35 + facing * 0.75) + _AtmosphereColor.rgb * rim * 1.3;
                rgb += _AtmosphereColor.rgb * grid * land * night * 0.09;
                return fixed4(rgb, 1.0);
            }
            ENDCG
        }
    }
}
