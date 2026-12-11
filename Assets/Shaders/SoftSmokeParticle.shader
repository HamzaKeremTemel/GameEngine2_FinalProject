Shader "Custom/SoftSmokeParticle"
{
    Properties
    {
        [HDR] _BaseColor ("Color", Color) = (0.85, 0.88, 0.92, 0.72)
        _Softness ("Softness", Range(0.5, 4.0)) = 1.85
    }
    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ForwardUnlit"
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
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Softness;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;
                float r2 = dot(p, p);
                if (r2 > 1.0) discard;

                float angle = atan2(p.y, p.x);
                float puffWave = 0.92 + 0.08 * sin(angle * 5.0 + p.x * 3.0);
                float radial = saturate(1.0 - (r2 / (puffWave * puffWave)));
                float softAlpha = pow(radial, _Softness);

                float3 smokeShade = lerp(_BaseColor.rgb * 0.72, _BaseColor.rgb * 1.15, saturate(input.uv.y * 0.85 + radial * 0.35));
                float3 finalRGB = smokeShade * input.color.rgb;
                float finalAlpha = softAlpha * _BaseColor.a * input.color.a;

                return half4(finalRGB, finalAlpha);
            }
            ENDHLSL
        }
    }
}
