// URP 版重写：原 CGPROGRAM 截屏矩形揭示（Graphics.Blit 后效用），数学不变。
// _Rect 由 CameraCapture.cs 运行时设置（xy=x1,x2 zw=y1,y2，域外输出透明黑）。
Shader "Hidden/Capture"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "UIClipRect.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Rect;
            CBUFFER_END

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float2 uv : TEXCOORD0;
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                const half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                const half inside = UIClipCaptureRect(i.uv, _Rect);
                
                return lerp(half4(0, 0, 0, 0), col, inside);
            }
            ENDHLSL
        }
    }
}
