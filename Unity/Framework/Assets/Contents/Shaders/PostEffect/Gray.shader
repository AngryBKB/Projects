// URP 版重写：原 CGPROGRAM 顶点片段（Graphics.Blit 后效用），无光照，数学不变。
// _RGB 由 GrayCameraEffect.cs 运行时设置，不进 Properties（默认 0 与原版一致）。
Shader "Hidden/PostEffect/Gray"
{
    Properties
    {
        _RGB ("Color", color) = (1,1,1,1)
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

            CBUFFER_START(UnityPerMaterial)
                half4 _RGB;
            CBUFFER_END

            half4 Frag(Varyings input) : SV_Target
            {
                half4 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord);
                half gray = col.r * _RGB.r + col.g * _RGB.g + col.b * _RGB.b;
                return half4(gray, gray, gray, 1);
            }
            ENDHLSL
        }
    }
}
