Shader "SchoolLab/Tricolour Wave" {
 Properties {
 _MainTex("Fabric",2D)="white"{}
 _Wave("Wave amount",Range(0,1))=0
 _Speed("Wave speed",Range(0,10))=4.5
 _Strength("Travel in metres",Range(0,.045))=.029
 _Phase("Phase",Float)=0
 }
 SubShader{
 Tags {"RenderType"="Opaque" "DisableBatching"="True"}
 Pass{
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Wave,_Speed,_Strength,_Phase;
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half shade:TEXCOORD1;};
 v2f vert(appdata_base v){
 v2f o;
 float2 uv=v.texcoord.xy;
 float t=_Time.y*_Speed+_Phase;
 float p=uv.x*7.6-t+uv.y*.7;
 float w=uv.x*_Wave;
 float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
 float3 n=UnityObjectToWorldNormal(v.normal);
 float scale=length(mul((float3x3)unity_ObjectToWorld,float3(1,0,0)))*.01;
 world+=n*(sin(p)+.21*sin(p*2.13+uv.y))*w*_Strength*scale;
 o.pos=mul(UNITY_MATRIX_VP,float4(world,1));
 o.shade=.96-.15*w*(1+cos(p));
 o.uv=uv;return o;
 }
 half4 frag(v2f i):SV_Target{return half4(tex2D(_MainTex,i.uv).rgb*i.shade,1);}
 ENDCG
 }
 }
}
