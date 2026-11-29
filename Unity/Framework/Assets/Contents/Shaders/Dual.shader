// URP 版重写：原 CGPROGRAM 双 pass 双重模糊（Graphics.Blit 按索引取 pass），数学不变。
// _Range 由 DualBlur.cs 运行时设置；_MainTex_TexelSize 由引擎按 _MainTex 自动下发。
Shader "Hidden/Blur/Dual"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_TexelSize;
            half _Range;
        CBUFFER_END

        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

        struct Attributes
        {
            float4 positionOS : POSITION;
            float2 uv : TEXCOORD0;
        };
        ENDHLSL

        // Pass 0：下采样（5 tap）
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv[5] : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv[0] = v.uv;
                o.uv[1] = v.uv + float2(-_Range, -_Range) * _MainTex_TexelSize.xy;
                o.uv[2] = v.uv + float2(-_Range,  _Range) * _MainTex_TexelSize.xy;
                o.uv[3] = v.uv + float2( _Range, -_Range) * _MainTex_TexelSize.xy;
                o.uv[4] = v.uv + float2( _Range,  _Range) * _MainTex_TexelSize.xy;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[0]) * 4;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[1]);
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[2]);
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[3]);
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[4]);
                return col * 0.125;
            }
            ENDHLSL
        }

        // Pass 1：上采样（8 tap）
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv[8] : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv[0] = v.uv + float2(-_Range, -_Range) * _MainTex_TexelSize.xy;
                o.uv[1] = v.uv + float2(-_Range,  _Range) * _MainTex_TexelSize.xy;
                o.uv[2] = v.uv + float2( _Range, -_Range) * _MainTex_TexelSize.xy;
                o.uv[3] = v.uv + float2( _Range,  _Range) * _MainTex_TexelSize.xy;
                o.uv[4] = v.uv + float2(-2 * _Range, 0) * _MainTex_TexelSize.xy;
                o.uv[5] = v.uv + float2(0, -2 * _Range) * _MainTex_TexelSize.xy;
                o.uv[6] = v.uv + float2(2 * _Range,  0) * _MainTex_TexelSize.xy;
                o.uv[7] = v.uv + float2(0,  2 * _Range) * _MainTex_TexelSize.xy;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[0]) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[1]) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[2]) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[3]) * 2;
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[4]);
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[5]);
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[6]);
                col += SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv[7]);
                return col * 0.0833;
            }
            ENDHLSL
        }
    }
}
