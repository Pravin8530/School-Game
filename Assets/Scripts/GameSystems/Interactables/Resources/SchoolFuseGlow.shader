Shader "School/FuseGlow"
{
    Properties { [HDR] _EmissionColor ("Emission", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _EmissionColor;
            float4 vert(float4 vertex : POSITION) : SV_POSITION { return UnityObjectToClipPos(vertex); }
            half4 frag() : SV_Target { return _EmissionColor; }
            ENDHLSL
        }
    }
}
