Shader "School/Pickup Motion"
{
    Properties { _Opacity ("Opacity", Range(0,1)) = .3 }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half _Opacity;
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half edge = 1 - abs(i.uv.x * 2 - 1);
                half fade = smoothstep(0, .13, i.uv.y) * (1 - i.uv.y);
                return half4(.60, .62, .63, edge * fade * _Opacity);
            }
            ENDCG
        }
    }
}
