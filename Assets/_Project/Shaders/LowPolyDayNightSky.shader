Shader "Project/URP/LowPolyDayNightSky"
{
    Properties
    {
        _ZenithColor("Zenith Color", Color) = (0.14, 0.42, 0.84, 1)
        _HorizonColor("Horizon Color", Color) = (0.64, 0.82, 0.96, 1)
        _GroundColor("Ground Color", Color) = (0.28, 0.34, 0.24, 1)
        _HorizonSoftness("Horizon Softness", Range(0.25, 2.5)) = 0.72
        _SunDir("Sun Direction", Vector) = (0.4, 0.75, 0.5, 0)
        _SunColor("Sun Color", Color) = (1.0, 0.96, 0.82, 1)
        _SunSize("Sun Size", Float) = 0.042
        _SunGlowColor("Sun Glow Color", Color) = (1.0, 0.82, 0.48, 1)
        _MoonDir("Moon Direction", Vector) = (-0.4, -0.75, -0.5, 0)
        _MoonColor("Moon Color", Color) = (0.86, 0.92, 1.0, 1)
        _MoonSize("Moon Size", Float) = 0.032
        _StarVisibility("Star Visibility", Range(0, 1)) = 0.0
        _LightningFlash("Lightning Flash", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }
        Cull Off
        ZWrite Off

        Pass
        {
            Name "SkyPass"

            HLSLPROGRAM
            #pragma vertex VertSky
            #pragma fragment FragSky
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor;
                half4 _HorizonColor;
                half4 _GroundColor;
                float _HorizonSoftness;
                float4 _SunDir;
                half4 _SunColor;
                float _SunSize;
                half4 _SunGlowColor;
                float4 _MoonDir;
                half4 _MoonColor;
                float _MoonSize;
                float _StarVisibility;
                float _LightningFlash;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dirOS      : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float Hash31(float3 p)
            {
                p = frac(p * float3(443.8975, 397.2973, 491.1871));
                p += dot(p, p.yxz + 19.19);
                return frac((p.x + p.y) * p.z);
            }

            Varyings VertSky(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.dirOS = input.positionOS.xyz;
                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(worldPos);
                return output;
            }

            half4 FragSky(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 dir = normalize(input.dirOS);

                // Zenith / Horizon / Ground gradient
                half3 skyRgb;
                if (dir.y >= 0.0)
                {
                    float t = pow(saturate(dir.y), max(0.2, _HorizonSoftness));
                    skyRgb = lerp(_HorizonColor.rgb, _ZenithColor.rgb, (half)t);
                }
                else
                {
                    float g = saturate(-dir.y * 3.5);
                    skyRgb = lerp(_HorizonColor.rgb, _GroundColor.rgb, (half)g);
                }

                // Sun glow, corona & disc
                float3 sunDir = normalize(_SunDir.xyz);
                float sunDot = saturate(dot(dir, sunDir));
                float sunAbove = smoothstep(-0.18, 0.14, sunDir.y);

                float glow = pow(sunDot, 8.0) * 0.45 * sunAbove;
                float corona = pow(sunDot, 48.0) * 0.55 * sunAbove;
                float sunDisc = smoothstep(cos(_SunSize * 1.15), cos(_SunSize * 0.72), sunDot) * sunAbove;

                skyRgb += _SunGlowColor.rgb * (half)(glow + corona);
                skyRgb = lerp(skyRgb, _SunColor.rgb, (half)saturate(sunDisc));

                // Moon halo & disc
                float3 moonDir = normalize(_MoonDir.xyz);
                float moonDot = saturate(dot(dir, moonDir));
                float moonAbove = smoothstep(-0.12, 0.14, moonDir.y);

                float moonHalo = pow(moonDot, 18.0) * 0.25 * moonAbove;
                float moonDisc = smoothstep(cos(_MoonSize * 1.12), cos(_MoonSize * 0.78), moonDot) * moonAbove;
                skyRgb += _MoonColor.rgb * (half)moonHalo;
                skyRgb = lerp(skyRgb, _MoonColor.rgb, (half)saturate(moonDisc));

                // Procedural twinkling stars during evening & night
                if (_StarVisibility > 0.01 && dir.y > 0.04)
                {
                    float3 starCell = floor(dir * 135.0);
                    float rnd = Hash31(starCell);
                    if (rnd > 0.9915)
                    {
                        float3 cellCenter = normalize(starCell + 0.5);
                        float distToCenter = length(dir - cellCenter) * 135.0;
                        float starSpot = smoothstep(0.42, 0.05, distToCenter);
                        float twinkle = 0.58 + 0.42 * sin(_Time.y * (1.8 + rnd * 4.5) + rnd * 62.0);
                        float horizonFade = smoothstep(0.04, 0.28, dir.y);
                        float bright = starSpot * twinkle * horizonFade * _StarVisibility;
                        skyRgb += half3(0.90, 0.94, 1.0) * (half)(bright * 1.25);
                    }
                }

                // Distant lightning illumination in sky
                skyRgb += half3(0.75, 0.85, 1.0) * (half)(_LightningFlash * 0.45);

                return half4(skyRgb, (half)1.0);
            }
            ENDHLSL
        }
    }
}
