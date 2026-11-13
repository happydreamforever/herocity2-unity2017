// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Effect/Additive-HeatDistort"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_MainTex ("Particle Texture", 2D) = "white" {}
		_BumpAmt  ("Distortion", range (0,128)) = 10
		_BumpMap ("Normalmap", 2D) = "bump" {}
		_InvFade ("Soft Particles Factor", Range(0.01,3.0)) = 1.0
	}

	Category
	{
		SubShader
		{		
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha One
			AlphaTest Greater .01
			ColorMask RGB
			Cull Off
			Lighting Off
			ZWrite Off
			Fog { Color (0,0,0,0) }
			
			Pass
			{
				CGPROGRAM
				#pragma vertex vert
				#pragma fragment frag
				#pragma fragmentoption ARB_precision_hint_fastest
				#pragma multi_compile_particles
				#include "UnityCG.cginc"
				
				sampler2D _MainTex;
				float4 _MainTex_ST;
				fixed4 _TintColor;
				
				sampler2D _CameraDepthTexture;
				float _InvFade;
				
				struct appdata_t
				{
					float4 vertex : POSITION;
					fixed4 color : COLOR;
					float2 texcoord : TEXCOORD;
				};
	
				struct v2f
				{
					float4 vertex : POSITION;
					fixed4 color : COLOR;
					float2 texcoord0 : TEXCOORD0;
					#ifdef SOFTPARTICLES_ON
					float4 projPos : TEXCOORD2;
					#endif
				};
	
				v2f vert (appdata_t v)
				{
					v2f o;
					o.vertex = UnityObjectToClipPos(v.vertex);
					
					#ifdef SOFTPARTICLES_ON
					o.projPos = ComputeScreenPos (o.vertex);
					COMPUTE_EYEDEPTH(o.projPos.z);
					#endif
					
					o.color = v.color;
					o.texcoord0 = TRANSFORM_TEX(v.texcoord,_MainTex);
					
					return o;
				}
				
				fixed4 frag (v2f i) : COLOR
				{
					#ifdef SOFTPARTICLES_ON
					float sceneZ = LinearEyeDepth (UNITY_SAMPLE_DEPTH(tex2Dproj(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos))));
					float partZ = i.projPos.z;
					float fade = saturate (_InvFade * (sceneZ-partZ));
					i.color.a *= fade;
					#endif

					return 2.0f * i.color * _TintColor * tex2D(_MainTex, i.texcoord0);
				}
				ENDCG 
			}
			
			// We must be transparent, so other objects are drawn before this one.
//			Tags { "Queue"="Transparent+500" "RenderType"="Opaque" }
			Tags { "Queue"="Transparent+500" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			AlphaTest Greater .01
			ColorMask RGB
			Cull Off
			Lighting Off
			ZWrite Off
			Fog { Color (0,0,0,0) }

			GrabPass
			{							
				"_SceneBehind"
				Tags { "LightMode" = "Always" }
	 		}

			Pass
			{
				Name "BASE"
				Tags { "LightMode" = "Always" }
			
				CGPROGRAM
				#pragma fragmentoption ARB_precision_hint_fastest
				#pragma fragmentoption ARB_fog_exp2
				#include "UnityCG.cginc"
				#pragma vertex vert
				#pragma fragment frag
				
				struct appdata_t
				{
					float4 vertex : POSITION;
					float2 texcoord: TEXCOORD0;
				};
				
				sampler2D _SceneBehind : register(s0);
				float4 _SceneBehind_TexelSize;
				sampler2D _BumpMap : register(s1);
			
				struct v2f
				{
					float4 vertex : POSITION;
					float4 uvgrab : TEXCOORD0;
					float2 uvbump : TEXCOORD1;
				};
			
				uniform float _BumpAmt;
				uniform float4 _TintColor;
				
				half4 frag( v2f i ) : COLOR
				{
					// calculate perturbed coordinates
					half2 bump = UnpackNormal(tex2D( _BumpMap, i.uvbump )).rg;	// we could optimize this by just reading the x & y without reconstructing the Z
					float2 offset = bump * _BumpAmt * _SceneBehind_TexelSize.xy;
					i.uvgrab.xy = offset * i.uvgrab.z + i.uvgrab.xy;
					
						// Unity 2017's desktop compilers require the projected coordinate
						// to be a float4.  UNITY_PROJ_COORD preserves the legacy x/y/w
						// projection semantics that the old float3 swizzle expressed.
						half4 col = tex2Dproj( _SceneBehind, UNITY_PROJ_COORD(i.uvgrab) );
					
					return col;
				}

				v2f vert (appdata_t v)
				{
					v2f o;
					o.vertex = UnityObjectToClipPos(v.vertex);
					#if UNITY_UV_STARTS_AT_TOP
					float scale = -1.0;
					#else
					float scale = 1.0;
					#endif
					o.uvgrab.xy = (float2(o.vertex.x, o.vertex.y * scale) + o.vertex.w) * 0.5;
					o.uvgrab.zw = o.vertex.zw;
					o.uvbump = MultiplyUV( UNITY_MATRIX_TEXTURE1, v.texcoord );
					
					return o;
				}
				ENDCG
			}
		}
		Fallback Off
	}
}
