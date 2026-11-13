// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

//因为只是适配2D模式下的迷雾，故预计可用此种方案：场景等为一层， 迷雾为盖在所有游戏场景上的另一层，而此shader即为迷雾层使用的shader
//原理：迷雾层仅为一个纯色mesh + texture,未探测区域透明度为1，已探测区域透明度为0.再加上平滑。就这么简单
Shader "Custom/FoWTexLayer" {
	Properties {
		_Color ("Main Color", Color) = (1, 1, 1, 1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
	}
	SubShader {
		Tags { "Queue" = "Transparent" "RenderType"="Transparent"}
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha
		LOD 100
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct appdata_t {
				float4 vertex : POSITION;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f {
				float4 vertex : SV_POSITION;
				float2 texcoord : TEXCOORD0;
			};
			
			sampler2D _MainTex;
			float4 _MainTex_ST;
			
			v2f vert (appdata_t v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				//o.color = v.color;
				o.texcoord = float2(v.texcoord.x, 1 - v.texcoord.y);//TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}
			
			float4 _Color;
			uniform sampler2D _FogTex;
			fixed4 frag (v2f i) : COLOR
			{
				half4 col = _Color * tex2D(_MainTex, i.texcoord);
				//return col;
				return fixed4(col.xyz, col.a * tex2D(_FogTex, i.texcoord).a);
			}
			ENDCG
		}
	} 
	FallBack off
}
