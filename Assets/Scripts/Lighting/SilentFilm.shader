Shader "Hidden/SilentFilmColorClean"
{
    Properties
    {
        _Tint ("Film Tint", Color) = (1,1,1,1)
        _TintStrength ("Tint Strength", Range(0,1)) = 0

        _GrainIntensity ("Grain Intensity", Range(0,0.25)) = 0.06
        _GrainSize ("Grain Size", Range(0.5,8)) = 1.5

        _ScratchIntensity ("Scratches", Range(0,0.5)) = 0.06
        _DustIntensity ("Dust", Range(0,0.5)) = 0.08

        _VignetteIntensity ("Vignette", Range(0,1)) = 0.2
        _VignetteSoftness ("Vignette Softness", Range(0.5,4)) = 2.0

        _Flicker ("Flicker", Range(-0.1,0.1)) = 0
        _FrameSeed ("Frame Seed", Float) = 0

        _GateOffset ("Gate Offset", Vector) = (0,0,0,0)
        _GateRotation ("Gate Rotation", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "SilentFilmColorClean"

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _Tint;
            float _TintStrength;

            float _GrainIntensity;
            float _GrainSize;

            float _ScratchIntensity;
            float _DustIntensity;

            float _VignetteIntensity;
            float _VignetteSoftness;

            float _Flicker;
            float _FrameSeed;

            float4 _GateOffset;
            float _GateRotation;

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Hash11(float p)
            {
                p = frac(p * 0.1031);
                p *= p + 33.33;
                p *= p + p;
                return frac(p);
            }

            float GrainHash(float2 p)
            {
                float3 p3 =
                    frac(
                        float3(p.xyx) *
                        0.1031
                    );

                p3 +=
                    dot(
                        p3,
                        p3.yzx + 33.33
                    );

                return frac(
                    (p3.x + p3.y) *
                    p3.z
                );
            }

            float2 RotateUV(float2 uv, float angle)
            {
                uv -= 0.5;

                float s = sin(angle);
                float c = cos(angle);

                uv = mul(
                    float2x2(
                        c, -s,
                        s, c
                    ),
                    uv
                );

                uv += 0.5;

                return uv;
            }

            float FilmGrain(float2 uv)
            {
                float grainSize =
                    max(_GrainSize, 0.5);

                float2 p =
                    uv *
                    (_ScreenParams.xy / grainSize);

                float frame =
                    fmod(
                        _FrameSeed,
                        997.0
                    );

                float2 frameOffset =
                    float2(
                        frame * 17.173,
                        frame * 9.137
                    );

                float n1 =
                    GrainHash(
                        p +
                        frameOffset
                    );

                float n2 =
                    GrainHash(
                        p * 1.731 +
                        frameOffset * 0.37 +
                        41.73
                    );

                float n3 =
                    GrainHash(
                        p * 0.613 +
                        frameOffset * 1.21 +
                        91.17
                    );

                float noise =
                    n1 * 0.50 +
                    n2 * 0.30 +
                    n3 * 0.20;

                return noise - 0.5;
            }

            float Scratches(float2 uv)
            {
                float columns = 180.0;

                float column =
                    floor(uv.x * columns);

                float scratchFrame =
                    fmod(
                        floor(_FrameSeed * 0.35),
                        997.0
                    );

                float randomColumn =
                    Hash11(
                        column +
                        scratchFrame * 51.3
                    );

                float active =
                    step(
                        0.996,
                        randomColumn
                    );

                float localX =
                    frac(uv.x * columns);

                float scratchLine =
                    1.0 -
                    smoothstep(
                        0.03,
                        0.15,
                        abs(localX - 0.5)
                    );

                float breakup =
                    Hash21(
                        float2(
                            column,
                            floor(uv.y * 40.0) +
                            scratchFrame
                        )
                    );

                breakup =
                    smoothstep(
                        0.2,
                        0.6,
                        breakup
                    );

                return
                    active *
                    scratchLine *
                    breakup;
            }

            float Dust(float2 uv)
            {
                float2 grid =
                    floor(
                        uv *
                        float2(100.0, 60.0)
                    );

                float dustFrame =
                    fmod(
                        floor(_FrameSeed * 0.5),
                        997.0
                    );

                float random =
                    Hash21(
                        grid +
                        float2(
                            dustFrame * 13.37,
                            dustFrame * 7.91
                        )
                    );

                float active =
                    step(
                        0.990,
                        random
                    );

                float2 cellUV =
                    frac(
                        uv *
                        float2(100.0, 60.0)
                    ) - 0.5;

                float2 particleOffset =
                    float2(
                        Hash21(
                            grid +
                            float2(
                                dustFrame * 3.11,
                                dustFrame * 5.73
                            ) +
                            31.7
                        ),
                        Hash21(
                            grid +
                            float2(
                                dustFrame * 8.17,
                                dustFrame * 2.91
                            ) +
                            87.1
                        )
                    ) - 0.5;

                particleOffset *= 0.5;

                float radius =
                    Hash21(
                        grid +
                        float2(
                            dustFrame * 1.93,
                            dustFrame * 4.37
                        ) +
                        43.17
                    ) * 0.12 + 0.03;

                float particle =
                    1.0 -
                    smoothstep(
                        radius,
                        radius + 0.05,
                        length(
                            cellUV -
                            particleOffset
                        )
                    );

                return particle * active;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv =
                    input.texcoord;

                uv += _GateOffset.xy;

                uv =
                    RotateUV(
                        uv,
                        _GateRotation
                    );

                uv =
                    (uv - 0.5) *
                    0.99 +
                    0.5;

                float4 source =
                    SAMPLE_TEXTURE2D_X(
                        _BlitTexture,
                        sampler_LinearClamp,
                        uv
                    );

                float3 color =
                    source.rgb;

                float3 tinted =
                    color *
                    _Tint.rgb;

                color =
                    lerp(
                        color,
                        tinted,
                        _TintStrength
                    );

                color *=
                    1.0 +
                    _Flicker;

                float grain =
                    FilmGrain(uv);

                color +=
                    grain *
                    _GrainIntensity;

                float scratches =
                    Scratches(uv);

                color +=
                    scratches *
                    _ScratchIntensity;

                float dust =
                    Dust(uv);

                float2 dustGrid =
                    floor(
                        uv *
                        float2(100.0, 60.0)
                    );

                float dustFrame =
                    fmod(
                        floor(_FrameSeed * 0.5),
                        997.0
                    );

                float dustType =
                    Hash21(
                        dustGrid +
                        float2(
                            dustFrame * 2.13,
                            dustFrame * 6.71
                        ) +
                        12.4
                    );

                float dustValue =
                    dustType > 0.5
                    ? dust
                    : -dust;

                color +=
                    dustValue *
                    _DustIntensity;

                float2 centered =
                    uv * 2.0 - 1.0;

                centered.x *= 0.9;

                float dist =
                    dot(
                        centered,
                        centered
                    );

                float vignette =
                    pow(
                        saturate(dist),
                        _VignetteSoftness
                    );

                float vignetteMultiplier =
                    lerp(
                        1.0,
                        0.8,
                        vignette *
                        _VignetteIntensity
                    );

                color *=
                    vignetteMultiplier;

                return half4(
                    saturate(color),
                    source.a
                );
            }

            ENDHLSL
        }
    }
}