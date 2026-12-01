Shader "Flashka/Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.35,0.45,1,1)
        _Mid ("Horizon", Color) = (1,0.65,0.85,1)
        _Bottom ("Bottom", Color) = (0.25,0.15,0.5,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Front
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Top, _Mid, _Bottom;
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float y = d.y;
                fixed3 c = y > 0 ? lerp(_Mid.rgb, _Top.rgb, pow(saturate(y), 0.55)) : lerp(_Mid.rgb, _Bottom.rgb, pow(saturate(-y), 0.45));
                // soft cartoon bands near the horizon
                float band = smoothstep(0.0, 0.02, abs(frac(y * 6.0 + 0.5) - 0.5) - 0.47);
                c += (1.0 - band) * 0.03 * step(0.0, y);
                return fixed4(c, 1);
            }
            ENDCG
        }
    }
}
