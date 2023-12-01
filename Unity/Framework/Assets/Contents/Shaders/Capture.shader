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
				float2 uv : TEXCOORD0;
				float4 vertex : SV_POSITION;
			};

			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}
			
			sampler2D _MainTex;
			half4 _Rect;

			fixed4 frag (v2f i) : SV_Target
			{
				half step1 = smoothstep(_Rect.x, _Rect.y, i.uv.x);
				step1 = ceil(frac(step1));

				half step2 = smoothstep(_Rect.w, _Rect.z, i.uv.y);
				step2 = ceil(frac(step2));
				const half step = step1 * step2;

				const fixed4 col = tex2D(_MainTex, i.uv);
				return lerp(fixed4(0, 0, 0, 0), col, step);
			}
			ENDCG
		}
	}
}