Shader "Custom/ClippingVolume"{
    //show values to edit in inspector
    Properties{
        _Color ("Tint", Color) = (0, 0, 0, 1)
        _MainTex ("Texture", 2D) = "white" {}
        _Smoothness ("Smoothness", Range(0, 1)) = 0
        _Metallic ("Metalness", Range(0, 1)) = 0
        [HDR]_Emission ("Emission", color) = (0,0,0)
        _MinBounds ("Min Bounds", Vector) = (0, 0, 0, 0)
        _MaxBounds ("Max Bounds", Vector) = (1, 1, 1, 0)
    }

    SubShader{
        //the material is transparent and is rendered after opaque geometry
        Tags{ "RenderType"="Opaque" "Queue"="Geometry"}

        // render faces regardless if they point towards the camera or away from it
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        CGPROGRAM
        //the shader is a surface shader, meaning that it will be extended by unity in the background 
        //to have fancy lighting and other features
        //our surface shader function is called surf and we use our custom lighting model
        //fullforwardshadows makes sure unity adds the shadow passes the shader might need
        //vertex:vert makes the shader use vert as a vertex shader function
        #pragma surface surf Standard fullforwardshadows alpha:fade
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;

        half _Smoothness;
        half _Metallic;
        half3 _Emission;

        float4 _MinBounds;
        float4 _MaxBounds;

        //input struct which is automatically filled by unity
        struct Input {
            float2 uv_MainTex;
            float3 worldPos;
            float facing : VFACE;
        };

        //the surface shader function which sets parameters the lighting function then uses
        void surf (Input i, inout SurfaceOutputStandard o) {
            //calculate if the position is within the bounds
            if (i.worldPos.x < _MinBounds.x || i.worldPos.x > _MaxBounds.x ||
                i.worldPos.y < _MinBounds.y || i.worldPos.y > _MaxBounds.y ||
                i.worldPos.z < _MinBounds.z || i.worldPos.z > _MaxBounds.z) {
                //discard surface outside cube bounds
                clip(-1);
            }

            float facing = i.facing * 0.5 + 0.5;
            
            //normal color stuff
            fixed4 col = tex2D(_MainTex, i.uv_MainTex);
            col *= _Color;
            o.Albedo = col.rgb * facing;
            o.Metallic = _Metallic * facing;
            o.Smoothness = _Smoothness * facing;
            o.Emission = lerp(_Color, _Emission, facing);
            
            // Set alpha value for transparency
            o.Alpha = col.a * facing;
        }
        ENDCG
    }
    FallBack "Standard" //fallback adds a shadow pass so we get shadows on other objects
}
