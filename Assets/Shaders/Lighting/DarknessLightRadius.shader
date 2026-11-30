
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