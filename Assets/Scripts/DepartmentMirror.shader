Shader "Departamento/Espejo"
{
    Properties { _Reflection("Reflejo", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Reflection);
            SAMPLER(sampler_Reflection);

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPosition : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(position);
                output.screenPosition = ComputeScreenPos(output.positionCS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.screenPosition.xy / input.screenPosition.w;
                uv.x = 1.0 - uv.x;
                return SAMPLE_TEXTURE2D(_Reflection, sampler_Reflection, uv) * half4(.91,.95,.98,1);
            }
            ENDHLSL
        }
    }
}
