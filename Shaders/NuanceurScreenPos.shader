Shader "Custom/NuanceurScreenPos"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            sampler2D _MainTex;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = o.pos;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Convert screenPos from clip space to normalized space
                float2 uv = i.screenPos.xy *5 / i.screenPos.w *5 ;
                uv = uv * 0.5 + 0.5; // Remettre entre 0 et 1
                return tex2D(_MainTex, uv);
            }
            ENDCG
        }
    }
}
