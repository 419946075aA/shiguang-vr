Shader "Shiguang/LightShaft"
{
    Properties
    {
        _Color ("Color", Color) = (1.0, 0.85, 0.6, 0.22)
        _EdgePower ("Edge Power", Float) = 1.6
        _Fade ("Top Fade", Float) = 0.35
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend One One
        Cull Off
        ZWrite Off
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
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            fixed4 _Color;
            float _EdgePower;
            float _Fade;

            v2f vert (appdata v)
            {
                v2f o;
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityWorldToClipPos(float4(o.world, 1.0));
                o.normal = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.world);
                float rim = abs(dot(normalize(i.normal), view));
                float edge = pow(rim, _EdgePower);
                float along = lerp(1.0 - _Fade, 1.0, saturate(i.uv.y));
                float fade = saturate(1.0 - i.uv.y) * along;
                return fixed4(_Color.rgb * (_Color.a * edge * fade), 1.0);
            }
            ENDCG
        }
    }
}
