// Cartoon "iris" transition: black screen with a round hole in the middle.
Shader "Flashka/Iris"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Radius ("Radius", Float) = 2
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Radius;
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 sp : TEXCOORD0; fixed4 color : COLOR; };
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.sp = ComputeScreenPos(o.pos);
                o.color = v.color;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.sp.xy / i.sp.w;
                float2 d = uv - 0.5;
                d.x *= _ScreenParams.x / _ScreenParams.y;
                float r = length(d);
                float a = smoothstep(_Radius, _Radius + 0.006, r);
                return fixed4(i.color.rgb, a * i.color.a);
            }
            ENDCG
        }
    }
}
