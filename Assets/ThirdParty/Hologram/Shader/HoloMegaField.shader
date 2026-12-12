Shader "Shiguang/HoloMegaField"
{
    Properties
    {
        _MoodColor ("Mood", Color) = (0.30, 0.58, 0.68, 1)
        _Activity ("Activity", Range(0, 2)) = 1
        _Pulse ("Pulse", Range(0, 1)) = 0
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
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float3 world : TEXCOORD0;
            };

            fixed4 _MoodColor;
            float _Activity;
            float _Pulse;

            v2f vert(appdata input)
            {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.world = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.color = input.color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float baseWave = 0.72 + 0.28 * sin(_Time.y * 0.35 + input.world.z * 0.13 + input.world.x * 0.08);
                float front = lerp(60.0, 0.0, 1.0 - _Pulse);
                float pulse = exp(-abs(length(input.world) - front) * 0.22) * _Pulse;
                fixed4 color = input.color;
                color.rgb = lerp(color.rgb, _MoodColor.rgb, 0.40) * (0.85 + pulse * 1.8);
                color.a *= (baseWave + pulse * 1.6) * _Activity;
                return color;
            }
            ENDCG
        }
    }
}
