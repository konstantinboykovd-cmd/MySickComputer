Shader "Flashka/Toon"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _Emission ("Emission", Color) = (0,0,0,0)
        _OutlineWidth ("Outline Width", Float) = 0.02
        _OutlineColor ("Outline Color", Color) = (0.12,0.07,0.2,1)
        _Flash ("Flash", Range(0,1)) = 0
        _RimColor ("Rim Color", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        CGINCLUDE
        #include "UnityCG.cginc"
        fixed4 _Color;
        fixed4 _Emission;
        sampler2D _MainTex;
        float4 _MainTex_ST;
        float _Flash;
        float4 _ToonAmbient;
        fixed4 _RimColor;
        ENDCG

        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 wn : TEXCOORD1;
                float3 wp : TEXCOORD2;
                SHADOW_COORDS(3)
                UNITY_FOG_COORDS(4)
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed3 alb = tex.rgb * _Color.rgb;
                float3 n = normalize(i.wn);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float3 vd = normalize(_WorldSpaceCameraPos.xyz - i.wp);
                float ndl = dot(n, l);
                float sh = SHADOW_ATTENUATION(i);
                float lit = smoothstep(0.0, 0.06, ndl) * smoothstep(0.3, 0.6, sh);
                float3 light = _ToonAmbient.rgb + _LightColor0.rgb * lerp(0.22, 1.0, lit);
                float rim = smoothstep(0.62, 0.7, 1.0 - saturate(dot(n, vd))) * (0.25 + 0.5 * lit);
                fixed3 col = alb * light + alb * rim * 0.6 + _Emission.rgb * tex.rgb;
                float fr = 1.0 - saturate(dot(n, vd));
                col += _RimColor.rgb * smoothstep(0.4, 0.8, fr) * _RimColor.a;
                col = lerp(col, fixed3(1,1,1), _Flash);
                fixed4 c = fixed4(col, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }

        Pass
        {
            Tags { "LightMode"="ForwardAdd" }
            Blend One One
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdadd
            #pragma multi_compile_fog
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 wn : TEXCOORD1;
                float3 wp : TEXCOORD2;
                LIGHTING_COORDS(3,4)
                UNITY_FOG_COORDS(5)
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                TRANSFER_VERTEX_TO_FRAGMENT(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed3 alb = tex2D(_MainTex, i.uv).rgb * _Color.rgb;
                float3 n = normalize(i.wn);
                float3 l = _WorldSpaceLightPos0.w == 0 ? normalize(_WorldSpaceLightPos0.xyz) : normalize(_WorldSpaceLightPos0.xyz - i.wp);
                UNITY_LIGHT_ATTENUATION(atten, i, i.wp);
                float d = smoothstep(0.0, 0.1, dot(n, l));
                float a = smoothstep(0.02, 0.12, atten) * 0.5 + smoothstep(0.35, 0.45, atten) * 0.5;
                fixed4 c = fixed4(alb * _LightColor0.rgb * d * a, 1);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, c, fixed4(0,0,0,0));
                return c;
            }
            ENDCG
        }

        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode"="Always" }
            Cull Front
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            float _OutlineWidth;
            fixed4 _OutlineColor;

            struct v2f
            {
                float4 pos : SV_POSITION;
                UNITY_FOG_COORDS(0)
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 wn = UnityObjectToWorldNormal(v.normal);
                float dist = distance(wp, _WorldSpaceCameraPos.xyz);
                wp += wn * _OutlineWidth * clamp(dist * 0.15, 0.4, 3.0);
                o.pos = mul(UNITY_MATRIX_VP, float4(wp, 1.0));
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = _OutlineColor;
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    FallBack "VertexLit"
}
