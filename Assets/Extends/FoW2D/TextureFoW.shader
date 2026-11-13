// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/Tex+FoW" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 200
		Pass {
			Name "MAIN"
			Tags { "RenderType"="Opaque" }
			Cull Off
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			uniform float4 _FogParams;
			uniform float4 _FillParams;
			half4 _MainTex_ST;

			struct v2f {
				float4 pos : SV_POSITION;
				half2 tex0 : TEXCOORD0;
				half3 tex1 : TEXCOORD2;
				half2 tex2 : TEXCOORD3;
			};

			v2f vert(appdata_base v)
			{
				v2f o;
				float4 tmpVer = mul(unity_ObjectToWorld, v.vertex);
				float3 tmpPos = float3((1.0 + (tmpVer.xz * _FogParams.xy)) * 0.5, 1.0 - clamp ((max ((tmpVer.y - _FogParams.z), 0.0) / (_FogParams.w - _FogParams.z)), 0.0, 1.0));
				o.pos = UnityObjectToClipPos (v.vertex);
				o.tex0 = TRANSFORM_TEX (v.texcoord, _MainTex);
				o.tex1 = tmpPos;
				o.tex2 = half2((o.tex1.xy * _FillParams.xy) + _FillParams.zw);
				return o;
			}

			uniform sampler2D _MainTex;
			uniform sampler2D _FogTex;
			uniform sampler2D _FogFillTex;

			fixed4 frag (v2f i) : COLOR
			{
				fixed4 mainTexCol = tex2D(_MainTex, i.tex0);
				half4 tmpCol = half4(lerp(mainTexCol.xyz, tex2D(_FogFillTex, i.tex2).xyz, (i.tex1.z * (1.0 - tex2D (_FogTex, i.tex1.xy).w)).xxx), mainTexCol.w);
				return fixed4(tmpCol);
			}

			ENDCG
		}
	}
	Fallback off
}
