// URP 版重写：基于 Unity 内置 UI/Default 模板 + 截屏矩形采样（UICapture/UIBlur 组件用）。
// 保留 UnityUI 裁剪/AlphaClip/CaptureRect 关键字与 Stencil 状态；
// UnityObjectToClipPos→TransformObjectToHClip，ComputeScreenPos→GetVertexPositionInputs().positionNDC，
// UnityCG 的 fixed4 → half4。渲染状态与关键字由 UICapture.cs 运行时控制，行为不变。
Shader "Custom/UI/Capture"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // 内联自引擎 UnityUI.cginc（该文件含 fixed4，URP Core.hlsl 链路无此定义，不能直接 include）
            float UnityGet2DClipping(in float2 position, in float4 clipRect)
            {
                float2 inside = step(clipRect.xy, position.xy) * step(position.xy, clipRect.zw);
                return inside.x * inside.y;
            }

            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP
            #pragma multi_compile __ UNITY_UI_CAPTURE_RECT

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                half4 color     : COLOR;

                #ifdef UNITY_UI_CAPTURE_RECT
                float4 texcoord  : TEXCOORD0;
                #else
                float2 texcoord  : TEXCOORD0;
                #endif

                float4 worldPosition : TEXCOORD1;

                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _TextureSampleAdd;
                float4 _ClipRect;
                float4 _MainTex_ST;
            CBUFFER_END

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = TransformObjectToHClip(OUT.worldPosition.xyz);

                #ifdef UNITY_UI_CAPTURE_RECT
                // 等价于 UnityCG 的 ComputeScreenPos
                OUT.texcoord = GetVertexPositionInputs(v.vertex.xyz).positionNDC;
                #else
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                #endif

                OUT.color = v.color * _Color;
                return OUT;
            }

            half4 frag(v2f IN) : SV_Target
            {
                #ifdef UNITY_UI_CAPTURE_RECT
                float2 texcoord = IN.texcoord.xy / IN.texcoord.w;
                texcoord = TRANSFORM_TEX(texcoord, _MainTex);
                #else
                float2 texcoord = IN.texcoord;
                #endif

                half4 color = (SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, texcoord) + _TextureSampleAdd) * IN.color;
                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (color.a - 0.001);
                #endif

                return color;
            }
            ENDHLSL
        }
    }
}
