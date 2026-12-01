// Expanding wall of the antivirus shockwave: refracts what is behind it (heat-haze style)
// with a slight chromatic split, brightest at the base.
Shader "Flashka/WaveBand"
{
    Properties
    {
        _Strength ("Strength", Float) = 0.07
        _Fade ("Fade", Range(0,1)) = 1
        _Tint ("Tint", Color) = (0.5,1,0.95,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" }
        GrabPass { "_WaveGrab" }
        Pass
        {
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _WaveGrab;
            float _Strength;
            float _Fade;
            fixed4 _Tint;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 grab : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float3 vn : TEXCOORD2;
                float3 wn : TEXCOORD3;
                float3 wp : TEXCOORD4;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grab = ComputeGrabScreenPos(o.pos);
                o.uv = v.uv;
                o.wn = UnityObjectToWorldNormal(v.normal);
                o.vn = mul((float3x3)UNITY_MATRIX_V, o.wn);
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float prof = sin(saturate(i.uv.y) * 3.14159);
                prof *= prof;
                float3 vd = normalize(_WorldSpaceCameraPos.xyz - i.wp);
                float facing = abs(dot(normalize(i.wn), vd));
                float s = _Strength * _Fade * prof * (0.4 + 0.6 * facing);
                float2 dir = normalize(i.vn.xy + float2(1e-4, 1e-4));
                float4 g = i.grab;
                float2 o1 = dir * s * g.w;
                fixed r = tex2Dproj(_WaveGrab, float4(g.xy + o1, g.zw)).r;
                fixed gg = tex2Dproj(_WaveGrab, float4(g.xy + o1 * 0.75, g.zw)).g;
                fixed b = tex2Dproj(_WaveGrab, float4(g.xy + o1 * 0.5, g.zw)).b;
                fixed3 col = fixed3(r, gg, b);
                col += _Tint.rgb * prof * _Fade * 0.12;
                col += _Tint.rgb * pow(saturate(1.0 - i.uv.y), 10.0) * _Fade * 0.7;
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
