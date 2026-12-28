Shader "SchoolLab/Glass" {
 Properties { _Color("Rim tint",Color)=(.77,.92,1,.44) }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Back
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 half4 _Color;
 struct v2f { float4 pos:SV_POSITION; half alpha:TEXCOORD0; };
 v2f vert(appdata_base v){
 v2f o; o.pos=UnityObjectToClipPos(v.vertex);
 half3 n=UnityObjectToWorldNormal(v.normal);
 half3 view=normalize(WorldSpaceViewDir(v.vertex));
 half edge=1-saturate(dot(n,view));
 half gloss=saturate(dot(n,half3(-.5,.1,-.86)));
 gloss*=gloss;gloss*=gloss;gloss*=gloss;
 o.alpha=.055+_Color.a*(edge*edge+.48*gloss*gloss);
 return o;
 }
 half4 frag(v2f i):SV_Target{return half4(_Color.rgb,i.alpha);}
 ENDCG
 }
 }
}
