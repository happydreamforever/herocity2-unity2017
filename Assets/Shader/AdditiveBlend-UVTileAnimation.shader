// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Effect/UVTileAnimation-AdditiveBlend"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_MainTex ("Particle Texture", 2D) = "white" {}
		_AnimaParam("X: X Tile, Y: Y Tile, Z: Tile Count, W: Tile Speed",Vector) = (8.0,8.0,64.0,30.0)
	}

	Category
	{
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Blend SrcAlpha One
		Cull Off Lighting Off ZWrite Off Fog { Color (0,0,0,0) }
		
		BindChannels
		{
			Bind "Color", color
			Bind "Vertex", vertex
			Bind "TexCoord", texcoord
		}
				
		// ---- Fragment program cards
		SubShader
		{
			Pass
			{
				CGPROGRAM
				#pragma vertex vert
				#pragma fragment frag
				#pragma fragmentoption ARB_precision_hint_fastest
				#include "UnityCG.cginc"

				sampler2D _MainTex;
				fixed4 _TintColor;
				
				struct appdata_t
				{
					float4 vertex : POSITION;
					fixed4 color : COLOR;
					float2 texcoord : TEXCOORD0;
				};
	
				struct v2f
				{
					float4 vertex : POSITION;
					fixed4 color : COLOR;
					float2 texcoord : TEXCOORD0;
				};
				
				float4 _MainTex_ST;
				float4 _AnimaParam;

				inline float2 UVTileAnim(float2 texcoord)
				{
					float2 tileSize = 1.0f / _AnimaParam.xy;
					
					float tileIdx = fmod(_Time.y * _AnimaParam.w, _AnimaParam.z);
					
					float2 uvTile = float2( floor(fmod(tileIdx,_AnimaParam.x)), floor( -tileIdx * tileSize.x ) );
					
					float2 uvOffset = uvTile * tileSize;
					
					return texcoord * tileSize + uvOffset;
				}
				
				v2f vert (appdata_t v)
				{
					v2f o;
					o.vertex = UnityObjectToClipPos(v.vertex);

					float2 texcoord = UVTileAnim(v.texcoord);
					
					o.color = v.color;
					o.texcoord = TRANSFORM_TEX(texcoord,_MainTex);
					
					return o;
				}
				
				fixed4 frag (v2f i) : COLOR
				{
					return 2.0f * i.color * _TintColor * tex2D(_MainTex, i.texcoord);
				}
				ENDCG 
			}
		}
	}
}