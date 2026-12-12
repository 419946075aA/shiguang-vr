Shader "Shiguang/HoloField"
{
    Properties
    {
        _Pulse ("Evidence Pulse", Range(0, 1)) = 0
        _Density ("Window Density", Range(0, 1)) = 0.62
        _Gather ("Gathering", Range(0, 1)) = 0
        _MoodColor ("Mood", Color) = (0.48, 0.64, 0.66, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 meta : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 meta : TEXCOORD0;
                float depth : TEXCOORD1;
            };

            float _Pulse;
            float _Density;
            float _Gather;
            fixed4 _MoodColor;

            v2f vert(appdata input)
            {
                v2f output;
                input.vertex.x *= 1.0 - _Gather * 0.55;
                input.vertex.y = lerp(input.vertex.y, 1.15, _Gather * 0.45);
                output.vertex = UnityObjectToClipPos(input.vertex);
                float3 world = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.depth = -world.z;
                output.meta = input.meta;
                output.color = input.color;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float breath = 0.82 + 0.18 * sin(_Time.y * 0.55 + input.depth * 0.8);
                float front = lerp(1.0, 18.0, 1.0 - _Pulse);
                float wave = exp(-abs(input.depth - front) * 1.2) * _Pulse;
                fixed4 color = input.color;
                float visibility = input.meta.x < 1.5 ? saturate((_Density - input.meta.y) * 7.0 + 0.35) : 1.0;
                color.a *= visibility * saturate(breath + wave * 1.8);
                color.rgb = lerp(color.rgb, _MoodColor.rgb, 0.22) * (0.92 + wave * 1.4);
                return color;
            }
            ENDCG
        }
    }
}
