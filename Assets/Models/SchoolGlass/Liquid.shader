Shader "SchoolLab/Mobile Liquid" {
 Properties {
 _Color("Liquid", Color) = (.05,.55,.85,1)
 _Fill("Fill", Range(0,1)) = .65
 _Wave("Surface motion", Range(0,.35)) = .12
 _Speed("Speed", Range(0,6)) = 2.1
 _Phase("Phase", Float) = 0
 [HideInInspector] _Extent("Local half size", Vector) = (.0149,.0149,.076,0)
 }
 SubShader {
 Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "DisableBatching"="True" }
 Pass {
 Cull Off ZWrite On
 CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Fill,_Speed,_Wave,_Phase;
 float4 _Extent;
 half4 _Color;
 struct v2f {float4 pos:SV_POSITION; float level:TEXCOORD0; half shade:TEXCOORD1;};
 v2f vert(appdata_base v){
 v2f o;
 o.pos=UnityObjectToClipPos(v.vertex);
 float t=_Time.y*_Speed+_Phase;
 float3 up=float3(sin(t)*_Wave,1,cos(t*1.37)*_Wave*.65);
 float3 plane=mul(up,(float3x3)unity_ObjectToWorld);
 float span=dot(abs(plane),_Extent.xyz);
 o.level=(2*_Fill-1)*span-dot(plane,v.vertex.xyz);
 half3 n=UnityObjectToWorldNormal(v.normal);
 o.shade=.66h+.34h*saturate(dot(n,half3(-.45,.65,-.6)));
 return o;
 }
 half4 frag(v2f i,half facing:VFACE):SV_Target{
 clip(min(i.level,_Fill-.0001));
 half3 surface=lerp(_Color.rgb,half3(1,1,1),.33h);
 return half4(facing>0 ? _Color.rgb*i.shade : surface,1);
 }
 ENDCG
 }
 }
}
