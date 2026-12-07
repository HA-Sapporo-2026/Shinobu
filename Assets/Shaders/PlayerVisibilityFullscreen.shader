
Shader "Custom/PlayerVisibilityFullscreen"
{
    Properties
    {
        [NoScaleOffset]
        _VisibilityMask("Visibility Mask", 2D) = "black" {}

        _VisibilityCenterRadius(
            "Center X / Z / Radius",
            Vector
        ) = (0, 0, 12, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "PlayerVisibility"

            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            TEXTURE2D(_VisibilityMask);
            SAMPLER(sampler_VisibilityMask);

            CBUFFER_START(UnityPerMaterial)
                float4 _VisibilityCenterRadius;
            CBUFFER_END

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                // 元のゲーム画面を取得
                half4 sceneColor = SAMPLE_TEXTURE2D_X_LOD(
                    _BlitTexture,
                    sampler_LinearClamp,
                    input.texcoord,
                    _BlitMipLevel
                );

                // スクリーンUV
                float2 screenUV =
                    input.positionCS.xy / _ScaledScreenParams.xy;

                // Depth取得
                float rawDepth = SampleSceneDepth(screenUV);

                #if UNITY_REVERSED_Z

                    if (rawDepth <= 0.00001)
                        return half4(0, 0, 0, 1);

                    float depth = rawDepth;

                #else

                    if (rawDepth >= 0.99999)
                        return half4(0, 0, 0, 1);

                    float depth = lerp(
                        UNITY_NEAR_CLIP_VALUE,
                        1.0,
                        rawDepth
                    );

                #endif

                // ワールド座標に変換
                float3 worldPos = ComputeWorldSpacePosition(
                    screenUV,
                    depth,
                    UNITY_MATRIX_I_VP
                );

                // 視界マスクのUVを計算
                float radius = max(
                    _VisibilityCenterRadius.z,
                    0.0001
                );

                float2 minCorner =
                    _VisibilityCenterRadius.xy - radius;

                float2 maskUV =
                    (worldPos.xz - minCorner) / (radius * 2.0);

                // マスク範囲外なら黒
                if (any(maskUV < 0.0) ||
                    any(maskUV > 1.0))
                {
                    return half4(0, 0, 0, 1);
                }

                // 視界マスクを取得
                float visibility = SAMPLE_TEXTURE2D(
                    _VisibilityMask,
                    sampler_VisibilityMask,
                    maskUV
                ).r;

                // 視界外なら黒
                if (visibility < 0.5)
                    return half4(0, 0, 0, 1);

                // 視界内なら元の画面を表示
                return sceneColor;
            }

            ENDHLSL
        }
    }
}
