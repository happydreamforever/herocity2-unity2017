// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/FogOfWar" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_FogTex ("Fog", 2D) = "white" {}
	}
	SubShader {
		LOD 200
		Tags { "QUEUE"="Geometry" "RenderType"="Transparent" }
		Pass {
			Name "MAIN"
			Tags { "QUEUE"="Geometry" "RenderType"="Transparent" }
			ZTest Always
			ZWrite Off
			Cull Off
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct v2f {
				float4 pos : SV_POSITION;
				float2 tex0 : TEXCOORD0;
				float2 tex1 : TEXCOORD1;
			};

			v2f vert (appdata_base v)
			{
				v2f o;
				float4 tmp = UnityObjectToClipPos(v.vertex);
				o.pos = float4(tmp);
				o.pos.z = tmp.w;
				o.tex0 = mul(UNITY_MATRIX_TEXTURE0,v.texcoord).xy;
				o.tex1 = mul(UNITY_MATRIX_TEXTURE1,v.texcoord).xy;
				return o;
			}

			sampler2D _MainTex;
			sampler2D _FogTex;

			float4 frag (v2f i) : COLOR
			{
				fixed4 tmpCol = tex2D (_FogTex, i.tex1);
				fixed4 texCol = fixed4 (tex2D (_MainTex, i.tex0).xyz * tmpCol.w, tmpCol.w);
				return float4(texCol);
			}
			ENDCG
		}
	} 
	Fallback off
}
