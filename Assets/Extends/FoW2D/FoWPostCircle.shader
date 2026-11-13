// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/FoWPostCircle" {
	//Properties {
	//	_MainTex ("Base (RGB)", 2D) = "white" {}
	//}
	SubShader {
		Tags { "RenderType"="Transparent" }
		LOD 200
		Pass {
			Name "MAIN"
			Tags { "RenderType"="Transparent" }
			Blend SrcAlpha One
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			
			struct v2f {
				float4 pos : SV_POSITION;
				float2 tex0 : TEXCOORD0;
			};
			
			v2f vert (appdata_base v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.tex0 =((v.texcoord * 2.0) - 1.0).xy;
				return o;
			}
			
			float4 frag (v2f i) : COLOR
			{
				//distance = dot(i.tex0, i.tex0);
				return (1.0 - min ((clamp ((dot(i.tex0, i.tex0) - 1.0), 0.0, 1.0) * 1000.0), 1.0));
			}
			ENDCG
		}
	} 
	FallBack off
}
