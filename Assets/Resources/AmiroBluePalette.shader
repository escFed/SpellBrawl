Shader "Spell Brawl/Amiro Blue Palette"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 0)
        [HideInInspector] _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex UnlitVertex
            #pragma fragment UnlitFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY SKINNED_SPRITE

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _OutlineColor;
            CBUFFER_END

            float4 _MainTex_TexelSize;

            Varyings UnlitVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings output = CommonUnlitVertex(input);
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }

            half4 UnlitFragment(Varyings input) : SV_Target
            {
                half4 texel = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);

                // Amiro's coat uses saturated red. Leave skin, hair and neutral pixels alone.
                if (texel.r > 0.035h && texel.g < texel.r * 0.25h && texel.b < texel.r * 0.45h)
                    texel.rgb = half3(texel.b * 0.35h + texel.r * 0.05h,
                                      texel.r * 0.40h,
                                      texel.r * 0.97h);

                half outlineAlpha = 0;
                if (_OutlineColor.a > 0 && texel.a < 1)
                {
                    float2 stepUV = _MainTex_TexelSize.xy;
                    outlineAlpha = max(outlineAlpha, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + float2(stepUV.x, 0)).a);
                    outlineAlpha = max(outlineAlpha, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv - float2(stepUV.x, 0)).a);
                    outlineAlpha = max(outlineAlpha, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv + float2(0, stepUV.y)).a);
                    outlineAlpha = max(outlineAlpha, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv - float2(0, stepUV.y)).a);
                    outlineAlpha = (1 - texel.a) * outlineAlpha * _OutlineColor.a;
                }

                half4 result = texel * input.color;
                if (outlineAlpha > 0)
                    result.rgb = lerp(result.rgb, _OutlineColor.rgb,
                                      outlineAlpha / max(result.a + outlineAlpha, 0.0001h));
                result.a = max(result.a, outlineAlpha * input.color.a);
                return result;
            }
            ENDHLSL
        }
    }
}
