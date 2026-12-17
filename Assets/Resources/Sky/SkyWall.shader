// Paret de "cel fals" que va pels costats del raïl. No té llum ni textura: cada píxel
// pinta el color que tindria el cel en la direcció en què la càmera el mira. Així la
// paret no es veu, però tapa tot el que hi ha darrere (la resta del nivell).
Shader "Custom/Sky Wall"
{
    Properties
    {
        _ZenithColor ("Zenit", Color) = (0.10, 0.33, 0.80, 1)
        _HorizonColor ("Horitzó", Color) = (0.52, 0.73, 0.95, 1)
        _GroundColor ("Sota l'horitzó", Color) = (0.52, 0.73, 0.95, 1)
        _Exponent ("Exponent del degradat", Float) = 0.5
        _SunSize ("Mida del sol", Float) = 0.0015
        _SunGlow ("Aurèola del sol", Float) = 64
        _SunIntensity ("Intensitat del sol", Float) = 1
        _CloudColor ("Color dels núvols", Color) = (1, 1, 1, 1)
        _CloudShadeColor ("Ombra dels núvols", Color) = (0.72, 0.78, 0.88, 1)
        _CloudCover ("Quantitat (0-1, més gran = menys)", Float) = 0.5
        _CloudSoftness ("Suavitat de les vores", Float) = 0.18
        _CloudScale ("Mida (més gran = més petits)", Float) = 1.2
        _CloudOpacity ("Opacitat", Float) = 0.95
        _CloudWind ("Vent (xy)", Vector) = (0.01, 0.004, 0, 0)
    }

    SubShader
    {
        // Es dibuixa just abans dels objectes opacs: el que quedi darrere ja no es pinta.
        Tags { "Queue" = "Geometry-10" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "SkyGradient.hlsl"
        ENDHLSL

        Pass
        {
            Name "SkyWall"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                // Direcció de la càmera a aquest punt de la paret: la mateixa que faria servir el skybox.
                output.direction = positionWS - GetCameraPositionWS();
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(SkyColor(input.direction), 1.0);
            }
            ENDHLSL
        }

        // Les dues passades següents fan que la paret també surti a la textura de profunditat
        // de la càmera. Sense elles, efectes com l'oclusió ambiental (SSAO) veurien el que
        // hi ha darrere de la paret.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float4 vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 octNormalWS = PackNormalOctQuadEncode(normalWS);
                    float2 remappedOctNormalWS = saturate(octNormalWS * 0.5 + 0.5);
                    return half4(PackFloat2To888(remappedOctNormalWS), 0.0);
                #else
                    return half4(normalWS, 0.0);
                #endif
            }
            ENDHLSL
        }
    }
}
