Shader "Project/URP/LowPolyWindGrass"
{
    Properties
    {
        [MainColor] _BaseColor("Root Color", Color) = (0.28, 0.44, 0.14, 1)
        _TipColor("Tip Color", Color) = (0.58, 0.74, 0.24, 1)
        _WindSpeed("Wind Speed", Float) = 2.0
        _WindStrength("Wind Strength", Float) = 0.30
        _WindGustSpeed("Gust Speed", Float) = 0.90
        _WindGustStrength("Gust Strength", Float) = 0.26
        _WindDirection("Wind Direction (XZ)", Vector) = (0.85, 0.0, 0.52, 0.0)
        _WaveScale("Wave World Scale", Float) = 0.15
        _PlayerPushRadius("Player Push Radius", Float) = 1.35
        _PlayerPushStrength("Player Push Strength", Float) = 0.55
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }
        LOD 200

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _TipColor;
            float _WindSpeed;
            float _WindStrength;
            float _WindGustSpeed;
            float _WindGustStrength;
            float4 _WindDirection;
            float _WaveScale;
            float _PlayerPushRadius;
            float _PlayerPushStrength;
        CBUFFER_END

        // Global player brush position set by WindGrassField
        float4 _GrassPlayerPos;

        float3 ApplyWindDisplacement(float3 worldPos, float2 uv, out float gustMask)
        {
            float h = saturate(uv.y);
            float bend = h * h;

            float2 windDir = _WindDirection.xz;
            float dirLen = length(windDir);
            windDir = dirLen > 0.001 ? (windDir / dirLen) : float2(0.85, 0.52);
            float2 crossDir = float2(-windDir.y, windDir.x);

            float waveCoord = dot(worldPos.xz, windDir) * _WaveScale;
            float crossCoord = dot(worldPos.xz, crossDir) * (_WaveScale * 0.72);
            float bladePhase = uv.x * 6.2831853;

            float mainWave = sin(_Time.y * _WindSpeed - waveCoord + bladePhase * 0.35);
            float gustWave = sin(_Time.y * _WindGustSpeed - (waveCoord * 0.55 + crossCoord * 0.65));
            float flutter = sin(_Time.y * (_WindSpeed * 1.95) + bladePhase + worldPos.x * 1.3 + worldPos.z * 1.1) * 0.25;

            gustMask = saturate(gustWave * 0.5 + 0.5) * saturate(mainWave * 0.35 + 0.65);

            float pushAmt = _WindStrength * (0.45 + 0.55 * mainWave)
                          + _WindGustStrength * max(0.0, gustWave)
                          + _WindStrength * flutter;

            float2 windOffset = windDir * (pushAmt * bend) + crossDir * (sin(_Time.y * _WindSpeed * 0.8 + crossCoord) * _WindStrength * 0.24 * bend);

            if (_GrassPlayerPos.w > 0.5)
            {
                float2 away = worldPos.xz - _GrassPlayerPos.xz;
                float vertDelta = abs(worldPos.y - _GrassPlayerPos.y);
                float dist = length(away);
                if (dist > 0.001 && dist < _PlayerPushRadius && vertDelta < 2.2)
                {
                    float pushFactor = smoothstep(_PlayerPushRadius, 0.15, dist) * _PlayerPushStrength * bend;
                    windOffset += (away / dist) * pushFactor;
                }
            }

            worldPos.xz += windOffset;
            worldPos.y -= dot(windOffset, windOffset) * 0.26 * bend;
            return worldPos;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex VertGrass
            #pragma fragment FragGrass
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float4 uvAndGust   : TEXCOORD2;
                float fogCoord     : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings VertGrass(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);
                float gustMask = 0.0;
                worldPos = ApplyWindDisplacement(worldPos, input.uv, gustMask);

                output.positionWS = worldPos;
                output.positionCS = TransformWorldToHClip(worldPos);
                output.normalWS = NormalizeNormalPerVertex(TransformObjectToWorldNormal(input.normalOS));
                output.uvAndGust = float4(input.uv, gustMask, 0.0);
                output.fogCoord = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 FragGrass(Varyings input, bool isFrontFace : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float h = saturate(input.uvAndGust.y);
                float gust = input.uvAndGust.z;

                half3 albedo = lerp(_BaseColor.rgb, _TipColor.rgb, (half)pow(h, 0.85));
                albedo += half3(0.11, 0.14, 0.03) * (half)(gust * h);

                half3 N = normalize(input.normalWS);
                if (!isFrontFace) N = -N;
                N = normalize(lerp(N, half3(0.0, 1.0, 0.0), (half)0.35));

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half ndotl = saturate(dot(N, mainLight.direction) * (half)0.65 + (half)0.35);
                half3 viewDir = normalize(_WorldSpaceCameraPos.xyz - input.positionWS);
                half backlit = pow(saturate(dot(viewDir, -mainLight.direction)), (half)2.5) * (half)(0.35 * h);

                half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
                half3 direct = mainLight.color * ((ndotl + backlit) * atten);
                half3 ambient = SampleSH(N) * lerp((half)0.72, (half)1.05, (half)h);

                half3 finalRgb = albedo * (direct + ambient);
                finalRgb = MixFog(finalRgb, input.fogCoord);
                return half4(finalRgb, (half)1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Off

            HLSLPROGRAM
            #pragma vertex VertDepth
            #pragma fragment FragDepth
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings VertDepth(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);
                float unusedGust = 0.0;
                worldPos = ApplyWindDisplacement(worldPos, input.uv, unusedGust);
                output.positionCS = TransformWorldToHClip(worldPos);
                return output;
            }

            half FragDepth(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return 0;
            }
            ENDHLSL
        }
    }
}
