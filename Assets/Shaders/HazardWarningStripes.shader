Shader "Custom/HazardWarningStripes"
{
    Properties
    {
        _ColorYellow ("Yellow", Color) = (1.0, 0.78, 0.05, 1.0)
        _ColorBlack ("Black", Color) = (0.1, 0.1, 0.12, 1.0)
        _StripeFrequency ("Stripe Frequency", Float) = 8.0
        _StripeAngle ("Angle", Range(-2.0, 2.0)) = 1.0
        _ScrollSpeed ("Scroll Speed", Float) = 0.0
    }
    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float2 uv         : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _ColorYellow;
                float4 _ColorBlack;
                float _StripeFrequency;
                float _StripeAngle;
                float _ScrollSpeed;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.normalWS = normInputs.normalWS;
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float diagonalCoord = (input.uv.x + input.uv.y * _StripeAngle) * _StripeFrequency + (_Time.y * _ScrollSpeed);

                float stripePattern = step(0.5, frac(diagonalCoord));

                float3 baseAlbedo = lerp(_ColorBlack.rgb, _ColorYellow.rgb, stripePattern);

                Light mainLight = GetMainLight();
                float3 normalWS = normalize(input.normalWS);
                float ndotl = saturate(dot(normalWS, mainLight.direction));
                float3 lighting = mainLight.color * (0.45 + 0.55 * ndotl);

                return half4(baseAlbedo * lighting, 1.0);
            }
            ENDHLSL
        }
    }
}
