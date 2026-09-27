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
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // 1. 开启 gpu instancing
            #pragma multi_compile_instancing
            #pragma shader_feature ENABLE_FIX_LOD_CONNECT_SEAM

            #include "UnityCG.cginc"
            #include "GPUDrivenCommon.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                uint instanceID : SV_InstanceID;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 uv : TEXCOORD0;
                half3 color : TEXCOORD1;
                float3 t2w0 : TEXCOORD2;
                float3 t2w1 : TEXCOORD3;
                float3 t2w2 : TEXCOORD4;
            };

            static half3 debugColorForMip[6] = {
                half3(0, 1, 0),
                half3(0, 0, 1),
                half3(1, 0, 0),
                half3(1, 1, 0),
                half3(0, 1, 1),
                half3(1, 0, 1),
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _HeightMap;
            sampler2D _NormalMap;

            StructuredBuffer<RenderPatch> PatchList;
            float4 PositionOffset;

            void FixLODConnectSeam(inout appdata v, uint lodDelta)
            {
                if (lodDelta == 0)
                {
                    return;
                }
                
                const uint2 vertexIndex = floor((v.vertex.xz + PATCH_MESH_SIZE * 0.5 + 0.01) / PATCH_MESH_GRID_SIZE);
                const float uvGridStrip = 1.0 / PATCH_MESH_GRID_COUNT;

                //左
                uint delta = lodDelta & 0x000000ff;
                if (delta > 0 && vertexIndex.x == 0)
                {
                    const uint gridStripCount = pow(2, delta);
                    const uint modIndex = vertexIndex.y % gridStripCount;
                    if (modIndex != 0)
                    {
                        v.vertex.z -= PATCH_MESH_GRID_SIZE * modIndex;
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
                        v.vertex.x -= PATCH_MESH_GRID_SIZE * modIndex;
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
                        v.vertex.z -= PATCH_MESH_GRID_SIZE * modIndex;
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
                        v.vertex.x -= PATCH_MESH_GRID_SIZE * modIndex;
                        v.uv.x -= modIndex * uvGridStrip;
                    }
                }
            }
            
            v2f vert (appdata v)
            {
                v2f o;

                RenderPatch patch = PatchList[v.instanceID];

                #if ENABLE_FIX_LOD_CONNECT_SEAM
                FixLODConnectSeam(v, patch.lodDelta);
                #endif
                
                const float scale = pow(2, patch.lod);
                v.vertex.xz *= scale;
                v.vertex.xz += patch.position.xy;
                
                float2 world_uv = (v.vertex.xz + 5120.0) / 10240.0;
                const float height = tex2Dlod(_HeightMap, float4(world_uv, 0, 0)).r;
                v.vertex.y += height * 2048;

                v.vertex.xyz += PositionOffset.xyz;
                
                float3 normalWS = UnityObjectToWorldNormal(v.normal);
                float3 tangentWS = UnityObjectToWorldDir(v.tangent.xyz);
                float3 bitangentWS = cross(normalWS, tangentWS) * v.tangent.w;
                o.t2w0 = float3(tangentWS.x, bitangentWS.x, normalWS.x);
                o.t2w1 = float3(tangentWS.y, bitangentWS.y, normalWS.y);
                o.t2w2 = float3(tangentWS.z, bitangentWS.z, normalWS.z);
                
                o.color = debugColorForMip[patch.lod];

                o.vertex = UnityWorldToClipPos(v.vertex);
                o.uv.xy = TRANSFORM_TEX(v.uv, _MainTex) * 8;
                o.uv.zw = world_uv;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                float3 normal = UnpackNormal(tex2Dlod(_NormalMap, float4(i.uv.zw, 0, 0)));
                normal = normalize(float3(dot(i.t2w0, normal), dot(i.t2w1, normal), dot(i.t2w2, normal)));

                const float color = max(0.05, dot(normal, normalize(_WorldSpaceLightPos0.xyz)));

                // sample the texture
                half4 col = tex2D(_MainTex, i.uv.xy);
                col.rgb *= color * i.color;
                return col;
            }
            ENDCG
        }
    }
}
