// White-hot energy core with a coloured glowing rim and flicker (additive).
Shader "Flashka/Energy"
{
    Properties
    {
        _Color ("Color", Color) = (0.4,1,0.6,1)
        _Intensity ("Intensity", Float) = 1.4
    }
    SubShader
    {
        Tags { "Queue"="Transparent+15" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend One One
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            fixed4 _Color;
            float _Intensity;
            struct v2f { float4 pos : SV_POSITION; float3 wn : TEXCOORD0; float3 wp : TEXCOORD1; UNITY_FOG_COORDS(2) };
            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float3 n = normalize(i.wn);
                float3 vd = normalize(_WorldSpaceCameraPos.xyz - i.wp);
                float f = saturate(dot(n, vd));
                float flick = 0.88 + 0.12 * sin(_Time.y * 70.0 + i.wp.x * 13.0 + i.wp.z * 7.0);
                fixed3 col = lerp(_Color.rgb * 1.3, fixed3(1, 1, 1), pow(f, 3.0)) * (0.35 + 0.9 * f) * _Intensity * flick;
                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0,0,0,0));
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
