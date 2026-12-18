
Shader "Custom/BloodSplatter"
{
    Properties
    {
        [HDR] _BloodColor ("Blood Color", Color) = (0.25, 0.005, 0.015, 1)
        [HDR] _HighlightColor ("Highlight Color", Color) = (0.5, 0.015, 0.025, 1)

        _Radius ("Splatter Radius", Range(0.1, 0.5)) = 0.32
        _Irregularity ("Edge Irregularity", Range(0, 0.3)) = 0.12
        _DropletSize ("Droplet Size", Range(0.005, 0.08)) = 0.025
        _DropletCount ("Droplet Count", Range(1, 16)) = 10
        _Opacity ("Opacity", Range(0, 1)) = 0.85
        _Seed ("Random Seed", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BloodColor;
                float4 _HighlightColor;
                float _Radius;
                float _Irregularity;
                float _DropletSize;
                float _DropletCount;
                float _Opacity;
                float _Seed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7)))
                    * 43758.5453);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv - 0.5;

                // Irregular central pool.
                float angle = atan2(p.y, p.x);
                float noise = sin(angle * 7 + _Seed) * 0.5
                            + sin(angle * 13 + _Seed * 2) * 0.3
                            + sin(angle * 19) * 0.2;

                float radius = length(p);

                float edgeRadius = _Radius
                    + noise * _Irregularity;

                float pool = 1.0 - smoothstep(
                    edgeRadius - 0.015,
                    edgeRadius + 0.015,
                    radius
                );

                // Scattered droplets.
                float droplets = 0;

                [unroll]
                for (int i = 0; i < 16; i++)
                {
                    if (i >= (int)_DropletCount)
                        break;

                    float fi = (float)i;

                    float randomAngle = Hash(float2(fi, _Seed)) * 6.28318;
                    float randomDistance = 0.24
                        + Hash(float2(fi + 20, _Seed)) * 0.23;

                    float2 dropletPosition = float2(
                        cos(randomAngle),
                        sin(randomAngle)
                    ) * randomDistance;

                    float dropletRadius = _DropletSize
                        * (0.5 + Hash(float2(fi + 40, _Seed)));

                    float distanceToDroplet =
                        length(p - dropletPosition);

                    float droplet = 1.0 - smoothstep(
                        dropletRadius - 0.006,
                        dropletRadius + 0.006,
                        distanceToDroplet
                    );

                    droplets = max(droplets, droplet);
                }

                float alpha = max(pool, droplets) * _Opacity;

                // Slightly brighter central pool.
                float highlight = pool * (1.0 - smoothstep(
                    0.0, _Radius * 0.9, radius
                ));

                float3 color = lerp(
                    _BloodColor.rgb,
                    _HighlightColor.rgb,
                    highlight * 0.3
                );

                return half4(color, alpha);
            }

            ENDHLSL
        }
    }
}
