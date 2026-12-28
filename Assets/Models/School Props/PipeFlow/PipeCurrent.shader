Shader "School/Pipe Current"
{
 Properties {
  _MainTex ("Water", 2D) = "white" {}
  _Fill ("Distance", Float) = 0
  _Speed ("Speed", Float) = 0.46
 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
  Pass {
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex);
   SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   float _Fill, _Speed;
   CBUFFER_END
   struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
   Varyings vert(float3 pos : POSITION, float2 uv : TEXCOORD0) {
    Varyings o;
    o.positionCS = TransformObjectToHClip(pos);
    o.uv = float2(uv.x,uv.y);
    return o;
   }
   half4 frag(Varyings i) : SV_Target {
    float distanceLeft = _Fill - i.uv.x;
    clip(distanceLeft);
    float2 uv = float2((i.uv.x - _Time.y * _Speed) * 4.5, i.uv.y);
    half3 water = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
    return half4(water + .35h * saturate(1 - distanceLeft * 60), 1);
   }
   ENDHLSL
  }
 }
}
