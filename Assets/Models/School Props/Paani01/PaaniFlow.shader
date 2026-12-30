Shader "School/PaaniFlow" {
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 pos:SV_POSITION;half3 color:COLOR;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
 V o;
 float t=_Time.y;
 half glow=0;
 if(uv.y<0){
 float pulse=sin(p.y*87+t*18);
 p.xz*=1+0.07*pulse;
 glow=.16+.18*pulse+.34*uv.x;
 }else{
 float f=frac(t*3.6+uv.y);
 p.xz+=float2(cos(uv.x),sin(uv.x))*.068*f;
 p.y+=.18*f*(1-f);
 glow=.54;
 }
 o.pos=TransformObjectToHClip(p);
 o.color=lerp(half3(.095,.36,.41),half3(.84,.98,1),glow);
 return o;
 }
 half4 frag(V i):SV_Target{return half4(i.color,1);}
 ENDHLSL
 }
}
}
