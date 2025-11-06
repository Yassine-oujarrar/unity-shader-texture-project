// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/CombinedTextureShader"
{
    Properties
    {
        _MainTex ("Texture Damier", 2D) = "white" { }
        _NoiseTex ("Texture Bruit", 2D) = "black" { }
        _Color ("Couleur Clair", Color) = (.5, .5, .5, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // Déclare les textures et la couleur
            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _Color;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                // Récupère les pixels des textures
                half4 mainTexColor = tex2D(_MainTex, i.uv);
                half4 noiseTexColor = tex2D(_NoiseTex, i.uv);

                // Applique la couleur claire si c'est une case claire dans le damier
                if (mainTexColor.r > 0.5) // Case claire (assumons que le damier est en noir et blanc)
                {
                    return noiseTexColor * _Color; // Applique le bruit avec la couleur
                }
                else
                {
                    return mainTexColor; // Case noire, laisse comme ça
                }
            }
            ENDCG
        }
    }
}
