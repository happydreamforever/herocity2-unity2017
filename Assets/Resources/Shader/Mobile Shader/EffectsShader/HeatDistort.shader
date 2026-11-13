// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

// Per pixel bumped refraction.
// Uses a normal map to distort the image behind, and
// an additional texture to tint the color.

Shader "Effect/HeatDistort"
{
	Properties
	{
		_BumpAmt  ("Distortion", Float) = 10
		_MainTex ("Tint Tex", 2D) = "white" {}
		_BumpMap ("Normalmap", 2D) = "bump" {}
	}

	Category
	{
		Tags { "Queue"="Transparent" "RenderType"="Opaque" }
		
		Lighting Off
		
		SubShader
		{
			// This pass grabs the screen behind the object into a texture.
			// We can access the result in the next pass as _GrabTexture
			GrabPass
			{							
				Name "GrabBASE"
				"_SceneBehindTex"
				Tags { "LightMode" = "Always" }
	 		}
 		
 			// Main pass: Take the texture grabbed above and use the bumpmap to perturb it
 			// on to the screen
			Pass
			{
				Name "BASE"
				Tags { "LightMode" = "Always" }
			
				CGPROGRAM
				#pragma vertex vert
				#pragma fragment frag
				#pragma fragmentoption ARB_precision_hint_fastest
				#include "UnityCG.cginc"
				
				struct appdata_t
				{
					float4 vertex : POSITION;
					float2 texcoord: TEXCOORD0;
				};
				
				struct v2f
				{
					float4 vertex : POSITION;
					float4 uvgrab : TEXCOORD0;	//	break float4 varyings into 2 float2  
//					float2 uvgrabxy : TEXCOORD0;
//					float2 uvgrabzw : TEXCOORD1;
					float2 uvmain : TEXCOORD1;
					float2 uvbump : TEXCOORD2;
				};

				sampler2D _SceneBehindTex : register(s0);
				float4 _SceneBehindTex_TexelSize;
				sampler2D _MainTex : register(s1);
				sampler2D _BumpMap : register(s2);
				
				float4 _MainTex_ST;
				float4 _BumpMap_ST;
				
				float _BumpAmt;
				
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
					
					o.uvmain = TRANSFORM_TEX( v.texcoord, _MainTex );
					o.uvbump = TRANSFORM_TEX( v.texcoord, _BumpMap );
					
					return o;
				}
				
				fixed4 frag( v2f i ) : COLOR
				{
					// calculate perturbed coordinates
					
					//	reduce 1 instructions and normalize order
					float2 bump = tex2D( _BumpMap, i.uvbump ).rg * 2.0 - 1.0;		// we could optimize this by just reading the x & y without reconstructing the Z
					//	float2 offset = bump * _BumpAmt * _SceneBehindTex_TexelSize.xy;
					//	i.uvgrab.xy = offset * i.uvgrab.z + i.uvgrab.xy;
					
					i.uvgrab.xy += (_BumpAmt * i.uvgrab.z) * (bump * _SceneBehindTex_TexelSize.xy);
					
					fixed4 col = tex2Dproj( _SceneBehindTex, UNITY_PROJ_COORD( i.uvgrab ) );
					fixed4 tint = tex2D( _MainTex, i.uvmain );
					
					return col * tint;
				}
				ENDCG
			}
		}

		SubShader
		{
			Blend DstColor Zero
			Pass
			{
				Name "BASE"
				SetTexture [_MainTex] {	combine texture }
			}
		}
	}
}
