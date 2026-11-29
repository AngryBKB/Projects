// URP 版重写（2022.3 / URP 14）。原为 CGPROGRAM 顶点片段 shader：
// 1) 原片段用内置管线 uniform _WorldSpaceLightPos0，URP 不下发 → 光照失效（全黑）
// 2) 原 pass 无标签可被 URP 以 SRPDefaultUnlit 渲染，但无阴影投射/深度 pass、不参与 SRP Batcher
// 保留：PatchList 间接实例化绘制、LOD 缝隙修复、高度图顶点采样、LOD 调试着色，数学与原版一致
Shader "Custom/Terrain"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _NormalMap ("Normal", 2D) = "white" {}
        _HeightMap ("Height", 2D) = "white" {}
    }
    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }
        LOD 100

        HLSLINCLUDE
        // GPU 间接实例化绘制：GPUTerrain.cs 用 DrawMeshInstancedIndirect + argsBuffer（实例数来自剔除 compute 的 counter）
        #pragma multi_compile_instancing
        #pragma shader_feature ENABLE_FIX_LOD_CONNECT_SEAM

        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "GPUDrivenCommon.cginc"

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 PositionOffset; // GPUTerrain.cs 每帧 SetVector
        CBUFFER_END

        TEXTURE2D(_MainTex);   SAMPLER(sampler_MainTex);
        TEXTURE2D(_HeightMap); SAMPLER(sampler_HeightMap);
        TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);

        StructuredBuffer<RenderPatch> PatchList;

        static const half3 debugColorForMip[6] =
        {
            half3(0, 1, 0),
            half3(0, 0, 1),
            half3(1, 0, 0),
            half3(1, 1, 0),
            half3(0, 1, 1),
            half3(1, 0, 1),
        };

        struct Attributes
        {
            float4 positionOS : POSITION;
            float2 uv : TEXCOORD0;
            uint instanceID : SV_InstanceID;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
        };

        // 原版逻辑：与相邻 patch 的 LOD 差值不为 0 时，折叠边缘顶点消除 T 型缝隙
        void FixLODConnectSeam(inout Attributes v, uint lodDelta)
        {
            if (lodDelta == 0)
            {
                return;
            }

            const uint2 vertexIndex = floor((v.positionOS.xz + PATCH_MESH_SIZE * 0.5 + 0.01) / PATCH_MESH_GRID_SIZE);
            const float uvGridStrip = 1.0 / PATCH_MESH_GRID_COUNT;

            //左
            uint delta = lodDelta & 0x000000ff;
            if (delta > 0 && vertexIndex.x == 0)
            {
                const uint gridStripCount = pow(2, delta);
                const uint modIndex = vertexIndex.y % gridStripCount;
                if (modIndex != 0)
                {
                    v.positionOS.z -= PATCH_MESH_GRID_SIZE * modIndex;
                    v.uv.y -= modIndex * uvGridStrip;
                }
            }

            //下
            delta = (lodDelta & 0x0000ff00) >> 8;
            if (delta > 0 && vertexIndex.y == 0)
            {
                const uint gridStripCount = pow(2, delta);
                const uint modIndex = vertexIndex.x % gridStripCount;
                if (modIndex != 0)
                {
                    v.positionOS.x -= PATCH_MESH_GRID_SIZE * modIndex;
                    v.uv.x -= modIndex * uvGridStrip;
                }
            }

            //右
            delta = (lodDelta & 0x00ff0000) >> 16;
            if (delta > 0 && vertexIndex.x == PATCH_MESH_GRID_COUNT)
            {
                const uint gridStripCount = pow(2, delta);
                const uint modIndex = vertexIndex.y % gridStripCount;
                if (modIndex != 0)
                {
                    v.positionOS.z -= PATCH_MESH_GRID_SIZE * modIndex;
                    v.uv.y -= modIndex * uvGridStrip;
                }
            }

            //上
            delta = (lodDelta & 0xff000000) >> 24;
            if (delta > 0 && vertexIndex.y == PATCH_MESH_GRID_COUNT)
            {
                const uint gridStripCount = pow(2, delta);
                const uint modIndex = vertexIndex.x % gridStripCount;
                if (modIndex != 0)
                {
                    v.positionOS.x -= PATCH_MESH_GRID_SIZE * modIndex;
                    v.uv.x -= modIndex * uvGridStrip;
                }
            }
        }

        struct PatchVertex
        {
            float3 positionWS;
            float2 worldUV;
            float2 uv;
            uint lod;
        };

        // 原版顶点变换：LOD 缩放 → patch 平移 → 高度图采样抬升 → PositionOffset
        PatchVertex TransformPatch(Attributes v)
        {
            PatchVertex o;
            RenderPatch patch = PatchList[v.instanceID];

            #if ENABLE_FIX_LOD_CONNECT_SEAM
            FixLODConnectSeam(v, patch.lodDelta);
            #endif

            const float scale = pow(2, patch.lod);
            v.positionOS.xz *= scale;
            v.positionOS.xz += patch.position.xy;

            o.worldUV = (v.positionOS.xz + 5120.5) / 10241.0;
            const float height = _HeightMap.SampleLevel(sampler_HeightMap, o.worldUV, 0).r;
            v.positionOS.y += height * 2048;

            v.positionOS.xyz += PositionOffset.xyz;

            o.positionWS = v.positionOS.xyz;
            o.uv = v.uv;
            o.lod = patch.lod;
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 uv : TEXCOORD0;
                half3 color : TEXCOORD1;
                float3 t2w0 : TEXCOORD2;
                float3 t2w1 : TEXCOORD3;
                float3 t2w2 : TEXCOORD4;
                float3 positionWS : TEXCOORD5;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                PatchVertex pv = TransformPatch(v);

                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);
                float3 tangentWS = TransformObjectToWorldDir(v.tangentOS.xyz);
                float3 bitangentWS = cross(normalWS, tangentWS) * v.tangentOS.w;
                o.t2w0 = float3(tangentWS.x, bitangentWS.x, normalWS.x);
                o.t2w1 = float3(tangentWS.y, bitangentWS.y, normalWS.y);
                o.t2w2 = float3(tangentWS.z, bitangentWS.z, normalWS.z);

                o.color = debugColorForMip[pv.lod];

                o.positionCS = TransformWorldToHClip(pv.positionWS);
                o.positionWS = pv.positionWS;
                o.uv.xy = TRANSFORM_TEX(pv.uv, _MainTex) * 8;
                o.uv.zw = pv.worldUV;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 normal = UnpackNormal(_NormalMap.SampleLevel(sampler_NormalMap, i.uv.zw, 0));
                normal = normalize(float3(dot(i.t2w0, normal), dot(i.t2w1, normal), dot(i.t2w2, normal)));

                // 原版：max(0.05, NdotL) 的 Lambert；URP 下改为 GetMainLight()（原 _WorldSpaceLightPos0 不下发）
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                const float ndl = max(0.05, dot(normal, normalize(mainLight.direction)));

                half4 col = _MainTex.Sample(sampler_MainTex, i.uv.xy);
                col.rgb *= ndl * mainLight.shadowAttenuation * i.color;
                return col;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            // Shadows.hlsl 的 SampleShadowmap 无条件调用 LerpWhiteTo，其定义在 CommonMaterial.hlsl（仅被光照链路引入），此处需显式引入
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct ShadowVaryings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 GetShadowPositionHClip(Attributes v)
            {
                PatchVertex pv = TransformPatch(v);
                float3 normalWS = TransformObjectToWorldNormal(v.normalOS);

                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 lightDirectionWS = normalize(_LightPosition - pv.positionWS);
                #else
                float3 lightDirectionWS = _LightDirection;
                #endif

                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(pv.positionWS, normalWS, lightDirectionWS));

                #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif

                return positionCS;
            }

            ShadowVaryings ShadowPassVertex(Attributes v)
            {
                ShadowVaryings o;
                o.positionCS = GetShadowPositionHClip(v);
                return o;
            }

            half4 ShadowPassFragment(ShadowVaryings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment

            struct DepthVaryings
            {
                float4 positionCS : SV_POSITION;
            };

            DepthVaryings DepthOnlyVertex(Attributes v)
            {
                DepthVaryings o;
                PatchVertex pv = TransformPatch(v);
                o.positionCS = TransformWorldToHClip(pv.positionWS);
                return o;
            }

            half4 DepthOnlyFragment(DepthVaryings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
