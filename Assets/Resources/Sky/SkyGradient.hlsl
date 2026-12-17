#ifndef SKY_GRADIENT_INCLUDED
#define SKY_GRADIENT_INCLUDED

// Color del cel en una direcció. El fan servir tant el skybox com les parets de cel
// que van pels costats del raïl: com que totes dues calculen el mateix color per a la
// mateixa direcció, no es veu on s'acaba una paret i comença el cel de veritat.

CBUFFER_START(UnityPerMaterial)
    half4 _ZenithColor;    // color a dalt de tot
    half4 _HorizonColor;   // color a l'horitzó (també el de la boira)
    half4 _GroundColor;    // color per sota de l'horitzó
    half _Exponent;        // com més petit, més de pressa es passa de l'horitzó al zenit
    half _SunSize;         // mida del disc del sol
    half _SunGlow;         // com més gran, més petita és l'aurèola del sol
    half _SunIntensity;
    half4 _CloudColor;     // color dels núvols on hi toca el sol
    half4 _CloudShadeColor;// color de la part més gruixuda dels núvols
    half _CloudCover;      // de 0 a 1: com més gran, menys núvols
    half _CloudSoftness;   // com més gran, més difuminades les vores
    half _CloudScale;      // com més gran, més petits els núvols
    half _CloudOpacity;
    float4 _CloudWind;     // xy: direcció i velocitat a què es mouen els núvols
CBUFFER_END

// Soroll de valors: un número a l'atzar a cada cantonada d'una quadrícula i interpolat
// entre elles. No cal cap textura.
float SkyHash(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float SkyNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = SkyHash(i);
    float b = SkyHash(i + float2(1.0, 0.0));
    float c = SkyHash(i + float2(0.0, 1.0));
    float d = SkyHash(i + float2(1.0, 1.0));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

// Cinc capes de soroll, cada una el doble de detallada i la meitat de forta: fa formes de núvol.
float SkyFbm(float2 p)
{
    float value = 0.0;
    float amplitude = 0.5;
    for (int i = 0; i < 5; i++)
    {
        value += SkyNoise(p) * amplitude;
        p = p * 2.03 + float2(17.1, 9.7);
        amplitude *= 0.5;
    }
    return value;
}

half3 SkyColor(float3 direction)
{
    float3 dir = normalize(direction);

    // Degradat: de l'horitzó cap amunt (zenit) o cap avall (terra).
    half3 color;
    if (dir.y >= 0.0)
        color = lerp(_HorizonColor.rgb, _ZenithColor.rgb, pow(dir.y, _Exponent));
    else
        color = lerp(_HorizonColor.rgb, _GroundColor.rgb, pow(-dir.y, _Exponent));

    // Sol: a la direcció de la llum principal de l'escena, amb una aurèola al voltant.
    float sunDot = saturate(dot(dir, _MainLightPosition.xyz));
    half disc = smoothstep(1.0 - _SunSize, 1.0 - _SunSize * 0.7, sunDot);
    half glow = pow(sunDot, _SunGlow) * 0.4;
    color += _MainLightColor.rgb * (disc + glow) * _SunIntensity;

    // Núvols: es projecta la direcció sobre un pla horitzontal imaginari a dalt del cel
    // i s'hi llegeix el soroll. Prop de l'horitzó el pla queda molt lluny i el soroll es
    // veuria massa petit, i per això els núvols s'hi esvaeixen.
    if (dir.y > 0.0)
    {
        float2 uv = dir.xz / (dir.y + 0.15) * _CloudScale + _CloudWind.xy * _Time.y;
        float n = SkyFbm(uv);
        half density = smoothstep(_CloudCover, _CloudCover + _CloudSoftness, n);
        half thickness = saturate((n - _CloudCover) / max(1.0 - _CloudCover, 0.001));
        half3 cloud = lerp(_CloudColor.rgb, _CloudShadeColor.rgb, thickness);
        half fade = smoothstep(0.02, 0.25, dir.y);
        color = lerp(color, cloud, density * fade * _CloudOpacity);
    }

    return color;
}

#endif
