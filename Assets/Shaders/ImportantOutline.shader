// Inverted-hull outline for URP, in two passes on a copy of the object's mesh:
//   1. "Mask"    marks the object's own silhouette in the stencil buffer (draws no colour).
//   2. "Outline" draws the same mesh pushed outward by a fixed number of screen pixels, but only
//                where the stencil is NOT marked, which leaves just the border around the object.
// The border is also slid slightly towards the camera so it isn't swallowed by a wall or desk the object
// is set into or resting on.
Shader "Custom/ImportantOutline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1, 0.82, 0.1, 1)
        _OutlineWidth ("Outline Width (pixels)", Float) = 3
        _DepthBias ("Depth Bias (metres towards camera)", Float) = 0.4
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+1" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _OutlineColor;
            float _OutlineWidth;
            float _DepthBias;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS   : NORMAL;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
        };
        ENDHLSL

        // 1. Stamp the object's silhouette into the stencil buffer.
        Pass
        {
            Name "Mask"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Back
            ZWrite Off
            ZTest Always
            ColorMask 0
            Stencil
            {
                Ref 128
                ReadMask 128
                WriteMask 128
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        // 2. Draw the expanded hull everywhere except over the silhouette.
        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "UniversalForward" }
            Cull Front
            ZWrite Off
            ZTest LEqual
            Stencil
            {
                Ref 128
                ReadMask 128
                WriteMask 128
                Comp NotEqual
                Pass Keep
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            Varyings vert(Attributes input)
            {
                Varyings output;

                // Slide the vertex towards the camera along its view ray: same screen pixel, nearer depth.
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 toCamera = GetCameraPositionWS() - positionWS;
                float distToCamera = length(toCamera);
                positionWS += (toCamera / max(distToCamera, 1e-4)) * min(_DepthBias, distToCamera * 0.5);
                float4 positionCS = TransformWorldToHClip(positionWS);

                // Outward direction on screen, measured in pixels so the width is uniform on any aspect ratio.
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float3 normalCS = mul((float3x3)UNITY_MATRIX_VP, normalWS);
                float2 dirPx = normalCS.xy * _ScreenParams.xy;
                dirPx = dirPx / max(length(dirPx), 1e-4);

                // 2 clip units span the full screen; multiply by w to cancel perspective division.
                positionCS.xy += dirPx * (_OutlineWidth * 2.0 / _ScreenParams.xy) * positionCS.w;

                output.positionCS = positionCS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}
