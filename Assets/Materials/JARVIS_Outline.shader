Shader "Custom/JARVISOutline"
{
    Properties
    {
        _Color ("Outline Color", Color) = (0, 0.85, 1, 1)
        _OutlineWidth ("Outline Width", Range(0.001, 0.05)) = 0.008
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Pass
        {
            Name "JARVIS Outline"

            Cull Front
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            CBUFFER_START(UnityPerMaterial)

            float4 _Color;
            float _OutlineWidth;

            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 normal =
                    normalize(input.normalOS);

                float3 position =
                    input.positionOS.xyz +
                    normal * _OutlineWidth;

                output.positionCS =
                    TransformObjectToHClip(position);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return _Color;
            }

            ENDHLSL
        }
    }
}