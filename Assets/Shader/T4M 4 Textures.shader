Shader "T4MShaders/ShaderModel2/Diffuse/T4M 4 Textures" {
Properties {
	_Splat0 ("Layer 1", 2D) = "white" {}
	_Splat1 ("Layer 2", 2D) = "white" {}
	_Splat2 ("Layer 3", 2D) = "white" {}
	_Splat3 ("Layer 4", 2D) = "white" {}
	_Control ("Control (RGBA)", 2D) = "white" {}
	_MainTex ("Never Used", 2D) = "white" {}
}
                
SubShader {
	Tags {
   "SplatCount" = "4"
   "RenderType" = "Opaque"
	}
CGPROGRAM
#pragma surface surf Lambert vertex:vert
#pragma exclude_renderers xbox360 ps3

struct Input {
	float2 terrainUV;
};
 
sampler2D _Control;
sampler2D _Splat0,_Splat1,_Splat2,_Splat3;
float4 _Control_ST, _Splat0_ST, _Splat1_ST, _Splat2_ST, _Splat3_ST;

// Share one interpolator; preserve each original texture's scale and offset.
void vert (inout appdata_full v, out Input o) {
	UNITY_INITIALIZE_OUTPUT(Input, o);
	o.terrainUV = v.texcoord.xy;
}
 
void surf (Input IN, inout SurfaceOutput o) {
	fixed4 splat_control = tex2D (_Control, IN.terrainUV * _Control_ST.xy + _Control_ST.zw).rgba;
		
	fixed3 lay1 = tex2D (_Splat0, IN.terrainUV * _Splat0_ST.xy + _Splat0_ST.zw);
	fixed3 lay2 = tex2D (_Splat1, IN.terrainUV * _Splat1_ST.xy + _Splat1_ST.zw);
	fixed3 lay3 = tex2D (_Splat2, IN.terrainUV * _Splat2_ST.xy + _Splat2_ST.zw);
	fixed3 lay4 = tex2D (_Splat3, IN.terrainUV * _Splat3_ST.xy + _Splat3_ST.zw);
	o.Alpha = 0.0;
	o.Albedo.rgb = (lay1 * splat_control.r + lay2 * splat_control.g + lay3 * splat_control.b + lay4 * splat_control.a);
}
ENDCG 
}
// Fallback to Diffuse
Fallback "Diffuse"
}
