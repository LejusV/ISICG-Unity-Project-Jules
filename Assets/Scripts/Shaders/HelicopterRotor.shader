
Shader "Custom/HelicopterRotor"
{
    Properties
    {
        _RotorColor ("Rotor Color", Color) = (0.25, 0.28, 0.3, 0.5)
        _RotationSpeed ("Rotation Speed", Float) = 15
        _BladeCount ("Blade Count", Float) = 3
        _BladeWidth ("Blade Width", Range(0.01, 0.3)) = 0.08
        _Opacity ("Opacity", Range(0, 1)) = 1
        _Radius ("Rotor Radius", Range(0.1, 0.5)) = 0.48
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _RotorColor;
                float _RotationSpeed;
                float _BladeCount;
                float _BladeWidth;
                float _Opacity;
                float _Radius;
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

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.uv = input.uv;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv - 0.5;

                float radius = length(uv);

                float angle = atan2(uv.y, uv.x);

                // Animate rotor rotation
                float rotation = _Time.y * _RotationSpeed;

                float rotatedAngle = angle - rotation;

                // Create radial blades
                float bladePattern =
                    sin(rotatedAngle * _BladeCount);

                float blade = 1.0 - smoothstep(
                    _BladeWidth,
                    _BladeWidth + 0.04,
                    abs(bladePattern)
                );

                // Fade the centre and outer edge
                float innerFade = smoothstep(0.04, 0.12, radius);

                float outerFade = 1.0 - smoothstep(
                    _Radius - 0.04,
                    _Radius,
                    radius
                );

                float alpha =
                    blade * innerFade * outerFade * _Opacity;

                return half4(
                    _RotorColor.rgb,
                    alpha
                );
            }

            ENDHLSL
        }
    }
}
