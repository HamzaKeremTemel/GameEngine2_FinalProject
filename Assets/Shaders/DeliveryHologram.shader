Shader "Custom/DeliveryHologram"
{
    Properties
    {
        [HDR] _BaseColor ("Base Color", Color) = (0.0, 0.85, 1.0, 1.0)
        [HDR] _RimColor ("Rim Color", Color) = (0.2, 1.0, 0.8, 1.0)
        _ScanlineDensity ("Scanline Density", Float) = 32.0
        _ScanlineSpeed ("Scanline Speed", Float) = 2.5
        _FresnelPower ("Fresnel Power", Range(0.5, 8.0)) = 2.5
        _BaseAlpha ("Base Alpha", Range(0.05, 0.8)) = 0.22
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
            Name "ForwardLit"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _RimColor;
                float _ScanlineDensity;
                float _ScanlineSpeed;
                float _FresnelPower;
                float _BaseAlpha;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));

                float ndotv = saturate(dot(normalWS, viewDirWS));
                float fresnel = pow(1.0 - ndotv, _FresnelPower);

                float scrolledV = (input.uv.y + input.positionWS.y * 0.5) * _ScanlineDensity - (_Time.y * _ScanlineSpeed);
                float scanline = saturate(sin(scrolledV * 6.2831853) * 0.5 + 0.5);
                scanline = smoothstep(0.2, 0.85, scanline);

                float pulse = 0.85 + 0.15 * sin(_Time.y * 4.0);

                float3 finalColor = lerp(_BaseColor.rgb, _RimColor.rgb, fresnel) * (0.7 + 0.6 * scanline) * pulse;
                float finalAlpha = saturate(_BaseAlpha + fresnel * 0.65 + scanline * 0.25);

                return half4(finalColor, finalAlpha);
            }
            ENDHLSL
        }
    }
}
