
Shader "WhispersAfterDark/Lighting/DarknessLightRadius"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}

        _DarknessColor ("Darkness Color", Color) = (0, 0, 0, 0.85)
        _LightCenter ("Light Center", Vector) = (0.5, 0.5, 0, 0)
        _LightRadius ("Light Radius", Range(0.01, 1)) = 0.25
        _Softness ("Edge Softness", Range(0.001, 0.5)) = 0.05
        _PlayerLightIntensity ("Player Light Intensity", Range(0, 1)) = 1.0

        _LampSoftnessFraction ("Lamp Edge Softness", Range(0.01, 1)) = 0.4

        [Header(Flashlight Settings)]

        [HideInInspector]
        _LightDirection ("Light Direction", Vector) = (0, -1, 0, 0)

        _ConeHalfAngle ("Cone Half Angle", Range(5, 85)) = 30

        _ConeEdgeSoftness ("Cone Edge Softness", Range(0.1, 30)) = 8

        _PlayerGlowRadius ("Player Glow Radius", Range(0, 0.2)) = 0.1

        _PlayerGlowIntensity ("Player Glow Intensity", Range(0, 1)) = 0.8

        [Header(Group Cutscene Settings)]

        [HideInInspector]
        _GroupLightMode ("Group Light Mode", Float) = 0

        _GroupLightRadius ("Group Light Radius", Range(0.01, 1)) = 0.35

        _GroupLightSoftness ("Group Edge Softness", Range(0.001, 0.5)) = 0.08

        _GroupLightIntensity ("Group Light Intensity", Range(0, 1)) = 0.95

        [Header(Blinn Phong Settings)]

        [Toggle]
        _UseBlinnPhong ("Use Blinn Phong", Float) = 0

        _LightHeight ("Relative Light Height", Range(0.1, 3)) = 1

        _DiffuseWeight ("Diffuse Weight", Range(0, 1)) = 0.85

        _SpecularWeight ("Specular Weight", Range(0, 1)) = 0.15

        _Shininess ("Shininess", Range(1, 64)) = 16
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Cull Off
        ZWrite Off
        ZTest Always

        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define MAX_LAMPS 32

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

            CBUFFER_START(UnityPerMaterial)

            float4 _DarknessColor;
            float4 _LightCenter;
            float _LightRadius;
            float _Softness;
            float _PlayerLightIntensity;

            float _LampSoftnessFraction;
            float _LampCount;
            float4 _LampLights[MAX_LAMPS];

            float4 _LightDirection;
            float _ConeHalfAngle;
            float _ConeEdgeSoftness;
            float _PlayerGlowRadius;
            float _PlayerGlowIntensity;

            float _GroupLightMode;
            float _GroupLightRadius;
            float _GroupLightSoftness;
            float _GroupLightIntensity;

            float _UseBlinnPhong;
            float _LightHeight;
            float _DiffuseWeight;
            float _SpecularWeight;
            float _Shininess;

            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.uv = input.uv;

                return output;
            }

            float CalculateDistance(
                float2 uv,
                float2 lightCenter)
            {
                float2 difference = uv - lightCenter;

                float aspectRatio =
                    _ScreenParams.x / _ScreenParams.y;

                difference.x *= aspectRatio;

                return length(difference);
            }

            float BlinnPhongFactor(
                float2 uv,
                float2 lightCenter,
                float radius)
            {
                // Preserve the original lighting model when disabled.
                if (_UseBlinnPhong < 0.5)
                    return 1.0;

                // Direction from the pixel towards the light.
                float2 toLight = lightCenter - uv;

                toLight.x *= _ScreenParams.x / _ScreenParams.y;

                // Virtual height above the 2D surface.
                float height = max(
                    radius * _LightHeight,
                    0.0001
                );

                // Surface normal and viewing direction.
                float3 N = float3(0, 0, 1);
                float3 V = float3(0, 0, 1);

                // Normalized light direction.
                float3 L = normalize(
                    float3(toLight, height)
                );

                // Diffuse lighting.
                float diffuse = saturate(dot(N, L));

                // Blinn-Phong halfway vector.
                float3 H = normalize(L + V);

                // Specular lighting.
                float specular = pow(
                    saturate(dot(N, H)),
                    _Shininess
                );

                return saturate(
                    _DiffuseWeight * diffuse +
                    _SpecularWeight * specular
                );
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Moving player light.
                float2 difference = input.uv - _LightCenter.xy;

                float aspectRatio =
                    _ScreenParams.x / _ScreenParams.y;

                difference.x *= aspectRatio;

                float playerDistance = length(difference);

                float illumination = 0.0;

                // GROUP CUTSCENE: circular illumination.
                if (_GroupLightMode > 0.5)
                {
                    illumination = 1.0 - smoothstep(
                        max(0.0, _GroupLightRadius - _GroupLightSoftness),
                        _GroupLightRadius,
                        playerDistance
                    );

                    illumination *= _GroupLightIntensity;

                    illumination *= BlinnPhongFactor(
                        input.uv,
                        _LightCenter.xy,
                        _GroupLightRadius
                    );
                }

                // EXPLORATION: directional flashlight.
                else
                {
                    float2 pixelDirection =
                        difference / max(playerDistance, 0.00001);

                    float2 flashlightDirection =
                        normalize(_LightDirection.xy);

                    float alignment = dot(
                        pixelDirection,
                        flashlightDirection
                    );

                    float outerAngle = _ConeHalfAngle;

                    float innerAngle = max(
                        0.0,
                        outerAngle - _ConeEdgeSoftness
                    );

                    float angularMask = smoothstep(
                        cos(radians(outerAngle)),
                        cos(radians(innerAngle)),
                        alignment
                    );

                    float distanceMask = 1.0 - smoothstep(
                        max(0.0, _LightRadius - _Softness),
                        _LightRadius,
                        playerDistance
                    );

                    float flashlight = angularMask * distanceMask;

                    flashlight *= BlinnPhongFactor(
                        input.uv,
                        _LightCenter.xy,
                        _LightRadius
                    );

                    // Small glow around Miyato himself.
                    float playerGlow = 0.0;

                    if (_PlayerGlowRadius > 0.00001)
                    {
                        playerGlow = 1.0 - smoothstep(
                            0.0,
                            _PlayerGlowRadius,
                            playerDistance
                        );

                        playerGlow *= _PlayerGlowIntensity;
                    }

                    illumination = max(flashlight, playerGlow);

                    illumination *= _PlayerLightIntensity;
                }

                // Stationary lamp lights.
                for (int i = 0; i < (int)_LampCount; i++)
                {
                    float4 lamp = _LampLights[i];

                    float lampDistance = CalculateDistance(
                        input.uv,
                        lamp.xy
                    );

                    float radius = lamp.z;
                    float intensity = lamp.w;

                    float innerRadius =
                        radius * (1.0 - _LampSoftnessFraction);

                    float lampIllumination =
                        1.0 - smoothstep(
                            innerRadius,
                            radius,
                            lampDistance
                        );

                    lampIllumination *= intensity;

                    lampIllumination *= BlinnPhongFactor(
                        input.uv,
                        lamp.xy,
                        radius
                    );

                    // Combine light sources.
                    illumination = max(
                        illumination,
                        lampIllumination
                    );
                }

                half4 color = _DarknessColor;

                color.a *= 1.0 - saturate(illumination);

                return color;
            }

            ENDHLSL
        }
    }
}