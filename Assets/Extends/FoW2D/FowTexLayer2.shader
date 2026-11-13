Shader "Custom/FowTexLayer2" {
Properties {
		_Color ("Main Color", Color) = (1, 1, 1, 1)
		_TranpColor ("Spec Color", Color) = (0,0,0,0)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_FogTex ("Base (RGB)", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Transparent" }
		LOD 200
		Pass {
			Tags { "Queue" = "Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			//float4 transparentCol = float4(0, 0, 0, 0);
			//sampler2D _FogTex;
			SetTexture [_MainTex] {
				constantColor [_TranpColor]
				Combine texture * primary DOUBLE,  texture * constant
			}
			SetTexture [_FogTex] {
				constantColor [_Color]
				Combine texture * primary,  texture
			}
		}
	} 
	FallBack off
}
