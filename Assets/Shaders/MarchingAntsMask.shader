// Marks the exact on-screen shape of a clickable object in the stencil buffer,
// so MarchingAnts.shader can draw only the rim around it. Draws no colour.
// Queue Transparent+10 runs after all opaque objects and before the ants (Transparent+11).
Shader "Lighthouse/MarchingAntsMask"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Ref", Range(1, 255)) = 77
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "MarchingAntsMask"
            ColorMask 0
            ZWrite Off
            ZTest LEqual
            Cull Off
            Offset -1, -1
            Stencil
            {
                Ref [_StencilRef]
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _StencilRef;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            half4 frag(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
