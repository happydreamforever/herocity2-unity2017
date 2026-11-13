Shader "SnailMobile/Self-Illumin-Reflective-Specular"
{
	Properties
	{
		_Color ("Main Color", Color) = (1,1,1,1)
		_SpecColor ("Specular Color", Color) = (0.5, 0.5, 0.5, 1)
		_Shininess ("Shininess", Range (0.01, 1)) = 0.078125
		_MainTex ("Base (RGB), Gloss (A)", 2D) = "white" {}
		_Illum ("Illumin (A)", 2D) = "white" {}
		_EmissionLM ("Emission (Lightmapper)", Float) = 0
		_Cube ("Reflection Cubemap", Cube) = "_Skybox" { TexGen CubeReflect }
		_Reflect ("Reflect (A)", 2D) = "white" {} 
		_ReflectColor ("Reflection Color", Color) = (1,1,1,1)
	}

	SubShader
	{
		Tags { "RenderType"="Opaque" }
		LOD 400

		CGPROGRAM
		#pragma surface surf SnailMobileBlinnPhong halfasview exclude_path:prepass noforwardadd approxview
		#pragma target 2.0
		
		fixed4 _Color;
		float _Shininess;
		sampler2D _MainTex;
		sampler2D _Reflect;
		sampler2D _Illum;
		samplerCUBE _Cube;
		fixed4 _ReflectColor;
		
		struct Input
		{
			float3 worldRefl;
			float2 uv_MainTex;
			half3 worldPos;
			INTERNAL_DATA
		};
		
		inline fixed4 LightingSnailMobileBlinnPhong (SurfaceOutput s, fixed3 lightDir, fixed3 halfDir, fixed atten)
		{
			fixed diff = max (0, dot (s.Normal, lightDir));
			fixed nh = max (0, dot (s.Normal, halfDir));
			fixed spec = pow (nh, s.Specular*128) * s.Gloss;
			
			fixed4 c;
			c.rgb = (s.Albedo * _LightColor0.rgb * diff + _LightColor0.rgb * _SpecColor.rgb * spec) * (atten*2);
			c.a = 0.0;
//			c.a = s.Alpha + _LightColor0.a * _SpecColor.a * spec * atten;

			return c;
		}
		
		void surf (Input IN, inout SurfaceOutput o)
		{
			fixed4 mainTex = tex2D(_MainTex, IN.uv_MainTex);
			fixed4 mainColor = mainTex * _Color;
			
			fixed3 worldRefl = WorldReflectionVector (IN, o.Normal);
			fixed4 cubeColor = texCUBE (_Cube, worldRefl);
			cubeColor *= tex2D(_Reflect,IN.uv_MainTex).a;
			
			//	reflect color
			fixed4 refColor = cubeColor * _ReflectColor;
			
			//	emission calc
			fixed3 emiColor = mainColor.rgb * tex2D(_Illum, IN.uv_MainTex).a;
			
			//	albedo
			o.Albedo = mainColor;
			
			//	emission
			o.Emission = refColor + emiColor;
			
			//	gloss
			o.Gloss = mainTex.a;
			
			//	specular
			o.Specular = _Shininess;
			
			//	alpha
			o.Alpha = mainColor.a;
		}
		ENDCG
	}

	FallBack "Self-Illumin-Specular"
}