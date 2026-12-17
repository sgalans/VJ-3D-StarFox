// Cel de fons de l'escena: un degradat de l'horitzó al zenit amb el sol.
// El SkyWalls el posa a RenderSettings.skybox en començar la partida.
Shader "Skybox/Gradient Sky"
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
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SkyGradient.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            // La malla del skybox està centrada a la càmera, i per això la posició
            // de cada vèrtex ja és la direcció en què es mira.
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(SkyColor(input.direction), 1.0);
            }
            ENDHLSL
        }
    }
}
