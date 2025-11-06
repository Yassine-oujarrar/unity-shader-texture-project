Shader "Custom/NuanceurUV"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {} // On déclare une texture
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

            sampler2D _MainTex;
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex); // Position sur l'écran
                o.uv = v.uv; // Garde les coordonnées UV classiques
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return tex2D(_MainTex, i.uv); // On échantillonne la texture avec UV
            }
            ENDCG
        }
    }
}
