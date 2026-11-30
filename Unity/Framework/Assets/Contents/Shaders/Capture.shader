// URP 版重写：原 CGPROGRAM 截屏矩形揭示（Graphics.Blit 后效用），数学不变。
// _Rect 由 CameraCapture.cs 运行时设置（xy=minX,minY zw=maxX,maxY，域外输出透明黑）。
Shader "Hidden/Capture"
{
    Properties
    {
        _Rect ("Rect (minX, minY, maxX, maxY)", Vector) = (0,0,1,1)
    }
    
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #include "UIClipRect.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Rect;
            CBUFFER_END

            half4 Frag(Varyings input) : SV_Target
            {
                const half4 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord);
                const half inside = UIClipRect2D(input.texcoord, _Rect);
                
                return lerp(half4(0, 0, 0, 0), col, inside);
            }
            ENDHLSL
        }
    }
}
