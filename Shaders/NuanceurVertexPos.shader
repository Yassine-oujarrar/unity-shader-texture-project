Shader "Custom/NuanceurVertexPos"
{
    Properties {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"
            
            struct appdata {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };
            
            struct v2f {
                float4 pos : SV_POSITION;
                float2 vertexUV : TEXCOORD0;
            };
            
            sampler2D _MainTex;
            
            v2f vert (appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                
                // N'afficher que si la normale est alignée avec l'axe Z (avant/arrière)
                if (abs(v.normal.z) > 0.5) {
                    o.vertexUV = v.vertex.xy;
                } else {
                    o.vertexUV = float2(0,0);
                }
                
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target {
                return tex2D(_MainTex, i.vertexUV);
            }
            ENDCG
        }
    }
}