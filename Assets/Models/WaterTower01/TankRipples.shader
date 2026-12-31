Shader "School/Tank Ripples" {
SubShader{
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;};
 V vert(float3 p:POSITION){
 V o;o.pos=TransformObjectToHClip(p);o.p=p;return o;
 }
 half4 frag(V i):SV_Target{
 float t=_Time.y;
 float3 p=i.p;
 float k=sin(p.x*9+p.z*11+p.y*22+t*3)+sin(p.z*13-p.x*7+p.y*30+t*2);
 return half4(half3(.018,.21,.24)+k*.035+smoothstep(1.56,2,k)*half3(.19,.42,.38),1);
 }
 ENDHLSL
 }
}}
