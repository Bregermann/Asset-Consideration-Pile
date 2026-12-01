Shader "LunaWolf/Curved World Gallery"
{
    Properties
    {
        [MainTexture] _BaseMap("Base texture", 2D) = "white" {}
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        _Retro("Retro strength", Range(0,1)) = 0
        _PixelGrid("Screen snapping height", Float) = 240
        _ColorLevels("Color levels", Float) = 32
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            float4 _BaseColor;
            float _Retro;
            float _PixelGrid;
            float _ColorLevels;
        CBUFFER_END
        TEXTURE2D(_BaseMap);
        float3 _LightDirection;
        float3 _LightPosition;
        struct Input
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
            float2 uv : TEXCOORD0;
        };
        struct Surface
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float2 uv : TEXCOORD2;
            noperspective float2 affineUV : TEXCOORD3;
        };
        float4 Snap(float4 clip)
        {
            float2 grid = float2(_ScreenParams.x / max(1, _ScreenParams.y), 1) * max(1, _PixelGrid);
            float safeW = max(0.00001, clip.w);
            float2 ndc = clip.xy / safeW;
            clip.xy = lerp(clip.xy, round(ndc * grid) / grid * safeW, _Retro);
            return clip;
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_local __ CW_BEND
            #pragma multi_compile_local __ CURVEDWORLD_BEND_TYPE_CLASSICRUNNER_Z_POSITIVE CURVEDWORLD_BEND_TYPE_LITTLEPLANET_Y CURVEDWORLD_BEND_TYPE_CYLINDRICALTOWER_Z CURVEDWORLD_BEND_TYPE_CYLINDRICALROLLOFF_Z CURVEDWORLD_BEND_TYPE_SPIRALHORIZONTAL_Z_POSITIVE CURVEDWORLD_BEND_TYPE_SPIRALHORIZONTALDOUBLE_Z CURVEDWORLD_BEND_TYPE_SPIRALHORIZONTALROLLOFF_Z CURVEDWORLD_BEND_TYPE_SPIRALVERTICAL_Z_POSITIVE CURVEDWORLD_BEND_TYPE_SPIRALVERTICALDOUBLE_Z CURVEDWORLD_BEND_TYPE_SPIRALVERTICALROLLOFF_Z CURVEDWORLD_BEND_TYPE_TWISTEDSPIRAL_Z_POSITIVE
            #define CURVEDWORLD_BEND_ID_1
            #include "Assets/Amazing Assets/Curved World/Shaders/Core/CurvedWorldTransform.cginc"
            Surface Vertex(Input input)
            {
                #if defined(CW_BEND) && defined(CURVEDWORLD_TRANSFORM_VERTEX)
                    if (dot(input.tangentOS.xyz, input.tangentOS.xyz) > 0.001)
                    {
                        CURVEDWORLD_TRANSFORM_VERTEX_AND_NORMAL(input.positionOS,input.normalOS,input.tangentOS)
                    }
                    else
                    {
                        CURVEDWORLD_TRANSFORM_VERTEX(input.positionOS)
                    }
                #endif
                Surface output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = Snap(TransformWorldToHClip(output.positionWS));
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv,_BaseMap);
                output.affineUV = output.uv;
                return output;
            }
            half4 Fragment(Surface input) : SV_Target
            {
                float2 uv = lerp(input.uv,input.affineUV,_Retro * 0.7);
                half3 smoothColor = SAMPLE_TEXTURE2D(_BaseMap,sampler_LinearRepeat,uv).rgb;
                half3 retroColor = SAMPLE_TEXTURE2D(_BaseMap,sampler_PointRepeat,uv).rgb;
                half3 tex = lerp(smoothColor,retroColor,_Retro);
                half3 normal = normalize(input.normalWS);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 shadow = ComputeScreenPos(TransformWorldToHClip(input.positionWS));
                #else
                    float4 shadow = TransformWorldToShadowCoord(input.positionWS);
                #endif
                Light light = GetMainLight(shadow);
                half3 color = tex * _BaseColor.rgb * (max(SampleSH(normal),0.35) + max(dot(light.direction,normal),0) * light.color * light.shadowAttenuation * 0.68);
                color = lerp(color,round(color * _ColorLevels) / _ColorLevels,_Retro);
                color = MixFog(color,ComputeFogFactor(TransformWorldToHClip(input.positionWS).z));
                return half4(color,1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_local __ CW_BEND
            #pragma multi_compile_local __ CURVEDWORLD_BEND_TYPE_CLASSICRUNNER_Z_POSITIVE CURVEDWORLD_BEND_TYPE_LITTLEPLANET_Y CURVEDWORLD_BEND_TYPE_CYLINDRICALTOWER_Z CURVEDWORLD_BEND_TYPE_CYLINDRICALROLLOFF_Z CURVEDWORLD_BEND_TYPE_SPIRALHORIZONTAL_Z_POSITIVE CURVEDWORLD_BEND_TYPE_SPIRALHORIZONTALDOUBLE_Z CURVEDWORLD_BEND_TYPE_SPIRALHORIZONTALROLLOFF_Z CURVEDWORLD_BEND_TYPE_SPIRALVERTICAL_Z_POSITIVE CURVEDWORLD_BEND_TYPE_SPIRALVERTICALDOUBLE_Z CURVEDWORLD_BEND_TYPE_SPIRALVERTICALROLLOFF_Z CURVEDWORLD_BEND_TYPE_TWISTEDSPIRAL_Z_POSITIVE
            #define CURVEDWORLD_BEND_ID_1
            #include "Assets/Amazing Assets/Curved World/Shaders/Core/CurvedWorldTransform.cginc"
            float4 ShadowVertex(Input input) : SV_POSITION
            {
                #if defined(CW_BEND) && defined(CURVEDWORLD_TRANSFORM_VERTEX)
                    if (dot(input.tangentOS.xyz,input.tangentOS.xyz)>0.001)
                    {
                        CURVEDWORLD_TRANSFORM_VERTEX_AND_NORMAL(input.positionOS,input.normalOS,input.tangentOS)
                    }
                    else
                    {
                        CURVEDWORLD_TRANSFORM_VERTEX(input.positionOS)
                    }
                #endif
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDir = normalize(_LightPosition-positionWS);
                #else
                    float3 lightDir = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS,normalWS,lightDir)));
            }
            half4 ShadowFragment() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
