// "Marching ants" outline. The mesh is grown outward on screen by _Width pixels from its
// centre (_Center, object space), and only drawn where MarchingAntsMask did NOT mark the
// object itself, which leaves a rim. The rim is filled with moving diagonal dashes.
// Growing from the centre on screen (not along normals) also works for flat paper.
Shader "Lighthouse/MarchingAnts"
{
    Properties
    {
        _ColorA ("Dash Colour A", Color) = (1, 0.96, 0.85, 1)
        _ColorB ("Dash Colour B", Color) = (0.05, 0.04, 0.03, 1)
        _Width ("Width (pixels at 1080p)", Float) = 3
        _DashSize ("Dash Length (pixels)", Float) = 6
        _Speed ("Speed (dashes per second)", Float) = 1
        _Alpha ("Opacity", Range(0, 1)) = 1
        _Center ("Centre (object space)", Vector) = (0, 0, 0, 0)
        [IntRange] _StencilRef ("Stencil Ref", Range(1, 255)) = 77
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+11" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "MarchingAnts"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off
            Offset -1, -1
            Stencil
            {
                Ref [_StencilRef]
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ColorA;
                half4 _ColorB;
                float _Width;
                float _DashSize;
                float _Speed;
                float _Alpha;
                float4 _Center;
                float _StencilRef;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                float4 clip = TransformObjectToHClip(v.positionOS.xyz);
                float4 centre = TransformObjectToHClip(_Center.xyz);

                // Direction from the object's centre to this vertex, in screen pixels.
                float2 halfScreen = _ScreenParams.xy * 0.5;
                float2 px = (clip.xy / clip.w - centre.xy / centre.w) * halfScreen;
                float len = length(px);
                float2 dir = len > 1e-4 ? px / len : float2(0, 0);

                // Push the vertex outward by _Width pixels (scaled to the screen height).
                float widthPx = _Width * (_ScreenParams.y / 1080.0);
                clip.xy += dir * widthPx / halfScreen * clip.w;
                o.positionCS = clip;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                // Diagonal stripes in screen space, sliding over time: on a thin rim they read as dashes
                // marching around the shape.
                float t = (i.positionCS.x + i.positionCS.y) / max(_DashSize * 2.0, 1.0) - _Time.y * _Speed * 0.5;
                half4 col = frac(t) < 0.5 ? _ColorA : _ColorB;
                col.a *= _Alpha;
                return col;
            }
            ENDHLSL
        }
    }
}
