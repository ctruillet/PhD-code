Shader "Custom/ClippingShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ClippingBoxCenter ("Clipping Box Center", Vector) = (0, 0, 0, 0)
        _ClippingBoxSize ("Clipping Box Size", Vector) = (1, 1, 1, 0)
        _ClippingBoxMatrixRow0 ("Clipping Box Matrix Row 0", Vector) = (1, 0, 0, 0)
        _ClippingBoxMatrixRow1 ("Clipping Box Matrix Row 1", Vector) = (0, 1, 0, 0)
        _ClippingBoxMatrixRow2 ("Clipping Box Matrix Row 2", Vector) = (0, 0, 1, 0)
        _ClippingBoxMatrixRow3 ("Clipping Box Matrix Row 3", Vector) = (0, 0, 0, 1)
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

            sampler2D _MainTex;
            float3 _ClippingBoxCenter;
            float3 _ClippingBoxSize;
            float4 _ClippingBoxMatrixRow0;
            float4 _ClippingBoxMatrixRow1;
            float4 _ClippingBoxMatrixRow2;
            float4 _ClippingBoxMatrixRow3;

            v2f vert (appdata v)
            {
                v2f o;
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                float3 localPos = float3(dot(_ClippingBoxMatrixRow0, worldPos), dot(_ClippingBoxMatrixRow1, worldPos), dot(_ClippingBoxMatrixRow2, worldPos));
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 minBound = _ClippingBoxCenter - _ClippingBoxSize / 2.0;
                float3 maxBound = _ClippingBoxCenter + _ClippingBoxSize / 2.0;

                if (i.vertex.x < minBound.x || i.vertex.x > maxBound.x ||
                    i.vertex.y < minBound.y || i.vertex.y > maxBound.y ||
                    i.vertex.z < minBound.z || i.vertex.z > maxBound.z)
                {
                    discard;
                }

                return tex2D(_MainTex, i.uv);
            }
            ENDCG
        }
    }
}
