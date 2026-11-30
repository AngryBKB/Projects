// URP 版重写：原 CGPROGRAM 双 pass 双重模糊（Graphics.Blit 按索引取 pass），数学不变。
// _Range 由材质设置；_BlurTextureSize（源纹理尺寸 w,h）由 DualBlur.cs 在每次 blit 前逐级设置。
Shader "Hidden/Blur/Dual"
{
    Properties
    {
        _Range ("Range", Range(0.01, 10)) = 1
    }

    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half _Range;
        CBUFFER_END

        uniform float2 _BlurTextureSize;

        ENDHLSL

        // Pass 0：下采样（5 tap）
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragDown

            half4 FragDown(Varyings input) : SV_Target
            {
                float2 texel = rcp(max(_BlurTextureSize, float2(1, 1)));
                float2 uv = input.texcoord;

                half4 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv) * 4;
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(-_Range, -_Range) * texel);
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(-_Range,  _Range) * texel);
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2( _Range, -_Range) * texel);
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2( _Range,  _Range) * texel);
                return col * 0.125;
            }
            ENDHLSL
        }

        // Pass 1：上采样（8 tap）
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment FragUp

            half4 FragUp(Varyings input) : SV_Target
            {
                float2 texel = rcp(max(_BlurTextureSize, float2(1, 1)));
                float2 uv = input.texcoord;

                half4 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(-_Range, -_Range) * texel) * 2;
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(-_Range,  _Range) * texel) * 2;
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2( _Range, -_Range) * texel) * 2;
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2( _Range,  _Range) * texel) * 2;
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(-2 * _Range, 0) * texel);
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(0, -2 * _Range) * texel);
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2( 2 * _Range, 0) * texel);
                col += SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, uv + float2(0,  2 * _Range) * texel);
                return col * 0.0833;
            }
            ENDHLSL
        }
    }
}
