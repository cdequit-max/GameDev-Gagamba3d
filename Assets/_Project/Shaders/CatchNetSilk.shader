Shader "Project/URP/CatchNetSilk"
{
    Properties
    {
        [MainColor] _BaseColor("Silk Tint", Color) = (0.93, 0.97, 1.0, 0.88)
        _RimColor("Rim Glow Color", Color) = (0.42, 0.94, 0.78, 1.0)
        _GlowStrength("Rim Glow Strength", Range(0.0, 2.0)) = 0.28
        _MeshDensity("Weave Density", Float) = 18.0
        _NetSwayVel("Inertia Velocity", Vector) = (0.0, 0.0, 0.0, 0.0)
        _WindAmp("Billow Amplitude", Float) = 0.018
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }
        LOD 150
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                float _GlowStrength;
                float _MeshDensity;
                float4 _NetSwayVel;
                float _WindAmp;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                float depth = saturate(IN.uv.y);
                float flex = depth * depth;

                // Subtle organic cloth flutter plus physical scoop/swing inertia lag
                float phase = IN.uv.x * 6.2831853;
                float rippleX = sin(_Time.y * 4.6 + phase * 2.0) * _WindAmp * flex;
                float rippleY = cos(_Time.y * 3.8 + phase + depth * 3.2) * (_WindAmp * 0.75) * flex;

                float3 posOS = IN.positionOS.xyz;
                posOS.x += rippleX;
                posOS.y += rippleY - 0.028 * flex;
                posOS.xyz += _NetSwayVel.xyz * (flex * 0.24);

                VertexPositionInputs posInputs = GetVertexPositionInputs(posOS);
                OUT.positionCS = posInputs.positionCS;
                OUT.uv = IN.uv;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(posInputs.positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Procedural diamond-weave netting
                float u = IN.uv.x * _MeshDensity;
                float v = IN.uv.y * (_MeshDensity * 0.65);

                float d1 = abs(frac(u + v) - 0.5);
                float d2 = abs(frac(u - v) - 0.5);
                float d = min(d1, d2);

                float threadMask = 1.0 - smoothstep(0.055, 0.135, d);
                float edgeBand = 1.0 - smoothstep(0.0, 0.08, saturate(IN.uv.y));

                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);
                float fresnel = pow(1.0 - saturate(abs(dot(N, V))), 2.2);

                half3 silkCol = lerp(_BaseColor.rgb, _RimColor.rgb, saturate(fresnel * 0.65 + edgeBand * 0.35 + _GlowStrength * 0.25));
                silkCol += _RimColor.rgb * (fresnel * _GlowStrength);

                float baseAlpha = _BaseColor.a * (0.08 + threadMask * 0.76 + fresnel * 0.18 + edgeBand * 0.40);
                return half4(silkCol, saturate(baseAlpha));
            }
            ENDHLSL
        }
    }
}
