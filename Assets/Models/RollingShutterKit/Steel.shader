Shader "SchoolLab/EnamelShutter" {
 Properties { _MainTex("Stand",2D)="white"{} }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half shade:TEXCOORD1;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.shade=.48+.52*saturate(dot(UnityObjectToWorldNormal(v.normal),half3(-.3,.65,.68)));return o;}
 half4 frag(v2f i):SV_Target{return half4(tex2D(_MainTex,i.uv).rgb*i.shade,1);}
 ENDCG
 }}
}

