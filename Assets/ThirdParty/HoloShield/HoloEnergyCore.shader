Shader "Shiguang/HoloEnergyCore"
{
    Properties
    {
        _CoreColor ("Core Color", Color) = (0.24, 0.66, 0.78, 0.8)
        _RimColor ("Rim Color", Color) = (0.64, 0.86, 0.90, 1)
        _RimPower ("Rim Power", Range(0.5, 6)) = 2.2
        _Distortion ("Distortion", Range(0, 0.08)) = 0.022
        _Activity ("Activity", Range(0, 2)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        Cull Back
        ZWrite Off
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
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
                float noise : TEXCOORD3;
            };

            fixed4 _CoreColor;
            fixed4 _RimColor;
            float _RimPower;
            float _Distortion;
            float _Activity;

            v2f vert(appdata input)
            {
                v2f output;
                float noise = SimplexNoise(input.vertex.xyz * 3.2 + float3(0, _Time.y * 0.22, 0));
                input.vertex.xyz += input.normal * noise * _Distortion;
                output.vertex = UnityObjectToClipPos(input.vertex);
                float3 world = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.worldNormal = UnityObjectToWorldNormal(input.normal);
                output.viewDir = normalize(UnityWorldSpaceViewDir(world));
                output.uv = input.uv;
                output.noise = noise;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float facing = abs(dot(normalize(input.worldNormal), normalize(input.viewDir)));
                float rim = pow(1.0 - facing, _RimPower);
                float2 uv = input.uv + float2(_Time.y * 0.025, _Time.y * 0.012);
                float2 cell = frac(uv * float2(24, 14));
                float2 edge = min(cell, 1.0 - cell);
                float grid = 1.0 - smoothstep(0.015, 0.055, min(edge.x, edge.y));
                float sweep = pow(0.5 + 0.5 * sin((input.uv.y + _Time.y * 0.08 + input.noise * 0.08) * 90.0), 12.0);
                float energy = rim * 1.35 + grid * 0.16 + sweep * 0.18;
                fixed3 rgb = _CoreColor.rgb * (grid * 0.48 + sweep * 0.62) + _RimColor.rgb * rim * 1.85;
                float alpha = energy * _CoreColor.a * _Activity;
                return fixed4(rgb * _Activity, alpha);
            }
            ENDCG
        }
    }
}
