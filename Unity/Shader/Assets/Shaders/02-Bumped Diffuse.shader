Shader "Custom/02-Bumped Diffuse"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _Color ("Color", color) = (1, 1, 1, 1)
        _Gloss ("Gloss", range(4, 256)) = 32
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "LightMode"="ForwardBase" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
            };

            struct v2f
            {
                float4 uvs : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 pos : TEXCOORD1;
                float3 tangent : TEXCOORD2;
                float3 bitangent : TEXCOORD3;
                float3 normal : TEXCOORD4;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _BumpMap;
            float4 _BumpMap_ST;
            fixed4 _Color;
            half _Gloss;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.pos = mul(unity_ObjectToWorld, v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.tangent = UnityObjectToWorldDir(v.tangent.xyz);
                o.bitangent = cross(o.normal, o.tangent) * v.tangent.w;
                
                o.uvs = float4(TRANSFORM_TEX(v.uv, _MainTex), TRANSFORM_TEX(v.uv, _BumpMap));

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3x3 WorldSpaceToTangent = float3x3(i.tangent, i.bitangent, i.normal);
            
                fixed3 viewDir = normalize(UnityWorldSpaceViewDir(i.pos));
                fixed3 lightDir = normalize(UnityWorldSpaceLightDir(i.pos));
                fixed3 halfDir = normalize(viewDir + lightDir);
                
                fixed3 bump = UnpackNormal(tex2D(_BumpMap, i.uvs.zw));
                fixed3 normalDir = normalize(mul(bump, WorldSpaceToTangent));
                
                fixed3 albedo = tex2D(_MainTex, i.uvs.xy).rgb * _Color.rgb;
                fixed3 ambient = UNITY_LIGHTMODEL_AMBIENT.rgb * albedo;
                fixed3 diffuse = saturate(dot(lightDir, normalDir)) * albedo * _LightColor0.rgb;
                fixed3 specular = pow(saturate(dot(halfDir, normalDir)), _Gloss) * albedo;

                return fixed4(ambient + diffuse + specular, 1);
            }
            ENDCG
        }
    }
}
