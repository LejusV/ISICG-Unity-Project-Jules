
Shader "Custom/TrainPlatformGlow"
{
    Properties
    {
        [HDR] _Color ("Base Color", Color) = (0, 0.5, 0.8, 0.08)
        [HDR] _StripeColor ("Stripe Color", Color) = (0, 0.9, 1, 1)

        _StripeDensity ("Stripe Density", Range(1, 80)) = 25
        _StripeWidth ("Stripe Width", Range(0.01, 0.5)) = 0.12
        _StripeSpeed ("Stripe Speed", Range(-5, 5)) = 1.5
        _StripeIntensity ("Stripe Intensity", Range(0, 10)) = 3

        _SurfaceAlpha ("Surface Transparency", Range(0, 1)) = 0.08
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
                float4 _Color;
                float4 _StripeColor;
                float _StripeDensity;
                float _StripeWidth;
                float _StripeSpeed;
                float _StripeIntensity;
                float _SurfaceAlpha;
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

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // Animated diagonal coordinates.
                float diagonal = input.uv.x / 10 + input.uv.y + _Time.y * _StripeSpeed;

                float stripePosition = frac(diagonal * _StripeDensity);

                // Create soft luminous diagonal stripes.
                float stripe = 1.0 - smoothstep(_StripeWidth, _StripeWidth + 0.08, stripePosition);
                float3 color = _Color.rgb + _StripeColor.rgb * stripe * _StripeIntensity;
                float alpha = saturate(_SurfaceAlpha + stripe * 0.12);

                return half4(color, alpha);
            }

            ENDHLSL
        }
    }
}
