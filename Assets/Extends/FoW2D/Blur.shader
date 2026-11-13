// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/TextureBlur" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "" {}
	}
	SubShader {
		Pass {
		ZTest Always
		ZWrite Off
		Cull Off
		Fog { Mode Off }
		
		CGPROGRAM
		#pragma vertex vert
		#pragma fragment frag
		#include "UnityCG.cginc"

		struct v2f {
			float4 pos : SV_POSITION;
			half2 tex0 : TEXCOORD0;
			half2 tex1 : TEXCOORD1;
			half2 tex2 : TEXCOORD2;
			half2 tex3 : TEXCOORD3;
			half2 tex4 : TEXCOORD4;
		};

		half4 offsets;
		half4 _MainTex_TexelSize;
		v2f vert (appdata_base v)
		{
			v2f o;
			o.pos = UnityObjectToClipPos (v.vertex);
			o.tex0 = v.texcoord;
			o.tex1 = v.texcoord.xy + ((offsets.xy * _MainTex_TexelSize.xy) * 1.38462);
			o.tex2 = v.texcoord.xy + ((offsets.xy * _MainTex_TexelSize.xy) * 1.38462);
			o.tex3 = v.texcoord.xy + ((offsets.xy * _MainTex_TexelSize.xy) * 3.23077);
			o.tex4 = v.texcoord.xy + ((offsets.xy * _MainTex_TexelSize.xy) * 3.23077);
			return o;
		}

		sampler2D _MainTex;
		fixed4 frag (v2f i) : COLOR
		{
			return (((((0.227027 * tex2D (_MainTex, i.tex0)) + (0.316216 * tex2D (_MainTex, i.tex1))) + (0.316216 * tex2D (_MainTex, i.tex2))) + (0.0702703 * tex2D (_MainTex, i.tex3))) + (0.0702703 * tex2D (_MainTex, i.tex4)));
		}

		ENDCG
		}
	} 
	FallBack off
}
