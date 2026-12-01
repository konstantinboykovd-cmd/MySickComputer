// Soft additive camera-facing glow (halo / flash). Put on a Quad.
Shader "Flashka/Glow"
{
    Properties
    {
        _Color ("Color", Color) = (0.4,1,0.6,1)
        _Intensity ("Intensity", Float) = 1.5
        _Power ("Falloff", Float) = 2.2
        _Fade ("Fade", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent+20" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Blend One One
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            fixed4 _Color;
            float _Intensity, _Power, _Fade;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };
            v2f vert (appdata_base v)
            {
                v2f o;
                float3 c = UnityObjectToViewPos(float3(0, 0, 0));
                float sx = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                float sy = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21));
                // pull slightly toward the camera so the halo is not cut by the object it surrounds
                c += normalize(-c) * 0.3 * sx;
                o.pos = mul(UNITY_MATRIX_P, float4(c + float3(v.vertex.x * sx, v.vertex.y * sy, 0), 1));
                o.uv = v.texcoord.xy;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float r = length(i.uv - 0.5) * 2.0;
                float a = pow(saturate(1.0 - r), _Power);
                float core = pow(saturate(1.0 - r), 10.0);
                fixed3 col = (_Color.rgb * a + core * 0.8) * _Intensity * _Fade;
                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0,0,0,0));
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
