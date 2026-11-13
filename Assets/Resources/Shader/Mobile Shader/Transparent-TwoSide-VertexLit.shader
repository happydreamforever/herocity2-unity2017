// Unlit shader. Simplest possible textured shader.
// - no lighting
// - no lightmap support

Shader "SnailMobile/Transparent-TwoSide-VertexLit"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Color ("Main Color", Color) = (1,1,1,1)
	}

	SubShader
	{
        Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"}
		LOD 100
		Blend SrcAlpha OneMinusSrcAlpha
		Pass
		{
			Tags { "LightMode" = "Vertex" }
	    	Cull Front
			
			Material {
				Diffuse [_Color]
				Ambient [_Color]
				Shininess [_Shininess]
				Specular [_SpecColor]
				Emission [_Emission]	
			}
			Lighting On
			SeparateSpecular On
			SetTexture [_MainTex]
			{
				Combine texture * primary DOUBLE, texture * primary
			} 
		}
		
		Pass
		{
			Tags { "LightMode" = "Vertex" }
	    	Cull Back
			
			Material {
				Diffuse [_Color]
				Ambient [_Color]
				Shininess [_Shininess]
				Specular [_SpecColor]
				Emission [_Emission]	
			}
			Lighting On
			SeparateSpecular On
			SetTexture [_MainTex]
			{
				Combine texture * primary DOUBLE, texture * primary
			} 
		}
	}

}
