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

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				float2 uv[5] : TEXCOORD0;
			};
			
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			half _Range;

			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv[0] = v.uv;
				o.uv[1] = v.uv + float2(-_Range, -_Range) * _MainTex_TexelSize.xy;
				o.uv[2] = v.uv + float2(-_Range, _Range) * _MainTex_TexelSize.xy;
				o.uv[3] = v.uv + float2(_Range, -_Range) * _MainTex_TexelSize.xy;
				o.uv[4] = v.uv + float2(_Range, _Range) * _MainTex_TexelSize.xy;

				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 col = tex2D(_MainTex, i.uv[0]) * 4;
				col += tex2D(_MainTex, i.uv[1]);
				col += tex2D(_MainTex, i.uv[2]);
				col += tex2D(_MainTex, i.uv[3]);
				col += tex2D(_MainTex, i.uv[4]);

				return col * 0.125;
			}
			ENDCG
		}

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			
			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				float2 uv[8] : TEXCOORD0;
			};

			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			half _Range;

			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv[0] = v.uv + float2(-_Range,-_Range) * _MainTex_TexelSize.xy;
				o.uv[1] = v.uv + float2(-_Range, _Range) * _MainTex_TexelSize.xy;
				o.uv[2] = v.uv + float2(_Range, -_Range) * _MainTex_TexelSize.xy;
				o.uv[3] = v.uv + float2(_Range,  _Range) * _MainTex_TexelSize.xy;
				o.uv[4] = v.uv + float2(-2 * _Range, 0) * _MainTex_TexelSize.xy;
				o.uv[5] = v.uv + float2(0, -2 * _Range) * _MainTex_TexelSize.xy;
				o.uv[6] = v.uv + float2(2 * _Range,  0) * _MainTex_TexelSize.xy;
				o.uv[7] = v.uv + float2(0,  2 * _Range) * _MainTex_TexelSize.xy;
				return o;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 col = tex2D(_MainTex, i.uv[0]) * 2;
				col += tex2D(_MainTex, i.uv[1]) * 2;
				col += tex2D(_MainTex, i.uv[2]) * 2;
				col += tex2D(_MainTex, i.uv[3]) * 2;
				col += tex2D(_MainTex, i.uv[4]);
				col += tex2D(_MainTex, i.uv[5]);
				col += tex2D(_MainTex, i.uv[6]);
				col += tex2D(_MainTex, i.uv[7]);
				return col * 0.0833;
			}
			ENDCG
		}
	}
}