Shader "Shiguang/HoloFlowParticles"
{
    Properties
    {
        _MainTex ("Soft Particle", 2D) = "white" {}
        _FlowStrength ("Flow Strength", Range(0, 0.12)) = 0.035
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        Cull Off
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Packages/jp.keijiro.noiseshader/Shader/SimplexNoise3D.hlsl"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float _FlowStrength;

            v2f vert(appdata input)
            {
                v2f output;
                float3 world = mul(unity_ObjectToWorld, input.vertex).xyz;
                float flowX = SimplexNoise(float3(world.xy * 1.4, _Time.y * 0.10 + world.z * 0.35));
                float flowY = SimplexNoise(float3(world.yx * 1.7 + 13.0, _Time.y * 0.08 + world.z * 0.28));
                world.x += flowX * _FlowStrength;
                world.y += flowY * _FlowStrength * 0.65;
                output.vertex = mul(UNITY_MATRIX_VP, float4(world, 1.0));
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                return tex2D(_MainTex, input.uv) * input.color;
            }
            ENDCG
        }
    }
}
