// Ring running across the ground: pushes the image outward from the center and glows softly.
Shader "Flashka/WaveGround"
{
    Properties
    {
        _Strength ("Strength", Float) = 0.05
        _Fade ("Fade", Range(0,1)) = 1
        _Tint ("Tint", Color) = (0.5,1,0.95,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" "IgnoreProjector"="True" }
        GrabPass { "_WaveGrabG" }
        Pass
        {
            ZWrite Off
            Cull Off
            Offset -2, -2
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _WaveGrabG;
            float _Strength;
            float _Fade;
            fixed4 _Tint;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 grab : TEXCOORD0;
                float4 cgrab : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grab = ComputeGrabScreenPos(o.pos);
                o.cgrab = ComputeGrabScreenPos(UnityObjectToClipPos(float4(0, 0, 0, 1)));
                o.uv = v.texcoord.xy;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 d = i.uv - 0.5;
                float r = length(d) * 2.0;
                float ring = 1.0 - saturate(abs(r - 0.75) / 0.2);
                ring = ring * ring * (3.0 - 2.0 * ring);
                float inner = saturate(1.0 - r / 0.75) * 0.25;
                float2 sdir = i.grab.xy / i.grab.w - i.cgrab.xy / i.cgrab.w;
                sdir = normalize(sdir + float2(1e-5, 1e-5));
                float s = _Strength * _Fade * ring;
                float4 g = i.grab;
                float2 o1 = sdir * s * g.w;
                fixed rr = tex2Dproj(_WaveGrabG, float4(g.xy + o1, g.zw)).r;
                fixed gg = tex2Dproj(_WaveGrabG, float4(g.xy + o1 * 0.75, g.zw)).g;
                fixed bb = tex2Dproj(_WaveGrabG, float4(g.xy + o1 * 0.5, g.zw)).b;
                fixed3 col = fixed3(rr, gg, bb) + _Tint.rgb * (ring * 0.55 + inner * 0.3) * _Fade;
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
