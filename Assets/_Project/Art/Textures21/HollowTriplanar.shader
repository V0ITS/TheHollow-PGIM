// World/object-space triplanar PBR surface for scaled primitive masonry, floors and props.
// No UV dependence, so stretched cubes keep a consistent texel density. Forward path (URP 17).
Shader "TheHollowBelow/Triplanar21"
{
    Properties
    {
        [MainColor] _BaseColor("Tint", Color) = (1,1,1,1)
        [MainTexture] _BaseMap("Albedo", 2D) = "white" {}
        [Normal] _BumpMap("Normal", 2D) = "bump" {}
        _SmoothMap("Smoothness", 2D) = "white" {}
        _TileSize("Tile size (m) xy", Vector) = (2,2,0,0)
        _BumpScale("Normal strength", Range(0,2)) = 1
        _Smoothness("Smoothness scale", Range(0,1)) = .55
        _Metallic("Metallic", Range(0,1)) = 0
        _AlbedoBoost("Albedo boost", Range(.5,3)) = 1.6
        _Desaturate("Texture desaturation", Range(0,1)) = .35
        _BlendSharpness("Blend sharpness", Range(1,16)) = 6
        _ObjectSpace("Object space (scaled)", Float) = 0
        _Variation("Macro variation", Range(0,1)) = .35
        _MossColor("Moss / dust colour", Color) = (.22,.26,.16,1)
        _MossAmount("Moss on top faces", Range(0,1)) = 0
        _Wetness("Wetness", Range(0,1)) = 0
        _EmissionColor("Emission", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_SmoothMap); SAMPLER(sampler_SmoothMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float4 _TileSize;
            half _BumpScale, _Smoothness, _Metallic, _AlbedoBoost, _Desaturate, _BlendSharpness, _ObjectSpace, _Variation, _MossAmount, _Wetness;
            half4 _MossColor;
            half4 _EmissionColor;
        CBUFFER_END

        float3 TriplanarPosition(float3 positionWS, float3 positionOS)
        {
            if (_ObjectSpace < .5) return positionWS;
            float3 scale = float3(length(UNITY_MATRIX_M._m00_m10_m20), length(UNITY_MATRIX_M._m01_m11_m21), length(UNITY_MATRIX_M._m02_m12_m22));
            return positionOS * scale;
        }
        float3 TriplanarNormalSpace(float3 normalWS)
        {
            if (_ObjectSpace < .5) return normalWS;
            return normalize(TransformWorldToObjectDir(normalWS));
        }
        float Hash31(float3 p) { p = frac(p * .1031); p += dot(p, p.yzx + 33.33); return frac((p.x + p.y) * p.z); }
        float ValueNoise(float3 p)
        {
            float3 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
            return lerp(lerp(lerp(Hash31(i), Hash31(i + float3(1,0,0)), f.x), lerp(Hash31(i + float3(0,1,0)), Hash31(i + float3(1,1,0)), f.x), f.y),
                        lerp(lerp(Hash31(i + float3(0,0,1)), Hash31(i + float3(1,0,1)), f.x), lerp(Hash31(i + float3(0,1,1)), Hash31(i + float3(1,1,1)), f.x), f.y), f.z);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 triPos : TEXCOORD2;
                half fogFactor : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            Varyings Vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input); UNITY_TRANSFER_INSTANCE_ID(input, o);
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = p.positionCS; o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.triPos = TriplanarPosition(p.positionWS, input.positionOS.xyz);
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 nWS = normalize(input.normalWS);
                float3 n = TriplanarNormalSpace(nWS);
                float3 w = pow(abs(n), _BlendSharpness); w /= max(1e-4, w.x + w.y + w.z);
                float3 axisSign = n < 0 ? -1 : 1;
                float2 tile = 1 / max(.01, _TileSize.xy);
                float3 p = input.triPos;
                float2 uvX = float2(p.z * axisSign.x, p.y) * tile;
                float2 uvY = float2(p.x * axisSign.y, p.z) * tile;
                float2 uvZ = float2(-p.x * axisSign.z, p.y) * tile;
                // Gradients taken outside the dynamic branches: derivatives inside divergent branches pick wrong mips (moire).
                float2 dxX = ddx(uvX), dyX = ddy(uvX), dxY = ddx(uvY), dyY = ddy(uvY), dxZ = ddx(uvZ), dyZ = ddy(uvZ);
                half3 albedo = 0; half smooth = 0; half3 blended = 0;
                // Whiteout normal blend (sign-corrected); planes with negligible weight are skipped.
                UNITY_BRANCH if (w.x > .01)
                {
                    half3 t = UnpackNormalScale(SAMPLE_TEXTURE2D_GRAD(_BumpMap, sampler_BumpMap, uvX, dxX, dyX), _BumpScale); t.x *= axisSign.x;
                    blended += half3(t.xy + n.zy, abs(t.z) * n.x).zyx * w.x;
                    albedo += SAMPLE_TEXTURE2D_GRAD(_BaseMap, sampler_BaseMap, uvX, dxX, dyX).rgb * w.x; smooth += SAMPLE_TEXTURE2D_GRAD(_SmoothMap, sampler_SmoothMap, uvX, dxX, dyX).r * w.x;
                }
                UNITY_BRANCH if (w.y > .01)
                {
                    half3 t = UnpackNormalScale(SAMPLE_TEXTURE2D_GRAD(_BumpMap, sampler_BumpMap, uvY, dxY, dyY), _BumpScale); t.x *= axisSign.y;
                    blended += half3(t.xy + n.xz, abs(t.z) * n.y).xzy * w.y;
                    albedo += SAMPLE_TEXTURE2D_GRAD(_BaseMap, sampler_BaseMap, uvY, dxY, dyY).rgb * w.y; smooth += SAMPLE_TEXTURE2D_GRAD(_SmoothMap, sampler_SmoothMap, uvY, dxY, dyY).r * w.y;
                }
                UNITY_BRANCH if (w.z > .01)
                {
                    half3 t = UnpackNormalScale(SAMPLE_TEXTURE2D_GRAD(_BumpMap, sampler_BumpMap, uvZ, dxZ, dyZ), _BumpScale); t.x *= -axisSign.z;
                    blended += half3(t.xy + n.xy, abs(t.z) * n.z) * w.z;
                    albedo += SAMPLE_TEXTURE2D_GRAD(_BaseMap, sampler_BaseMap, uvZ, dxZ, dyZ).rgb * w.z; smooth += SAMPLE_TEXTURE2D_GRAD(_SmoothMap, sampler_SmoothMap, uvZ, dxZ, dyZ).r * w.z;
                }
                float3 normal = normalize(blended);
                if (_ObjectSpace > .5) normal = TransformObjectToWorldNormal(normal);
                // Grade texture toward the authored palette, then break tiling with low-frequency grime.
                half luma = dot(albedo, half3(.299, .587, .114));
                albedo = lerp(albedo, luma.xxx, _Desaturate) * _BaseColor.rgb * _AlbedoBoost;
                float macro = ValueNoise(input.positionWS * .23) * .65 + ValueNoise(input.positionWS * .9) * .35;
                albedo *= lerp(1, lerp(.62, 1.18, macro), _Variation);
                half moss = saturate((nWS.y - .55) * 3) * saturate(macro * 1.6 - .25) * _MossAmount;
                albedo = lerp(albedo, _MossColor.rgb * (.7 + luma), moss);
                half wet = _Wetness * lerp(.55, 1, macro);
                albedo *= lerp(1, .62, wet);
                SurfaceData s = (SurfaceData)0;
                s.albedo = albedo; s.alpha = 1; s.metallic = _Metallic;
                s.smoothness = saturate(lerp(smooth * _Smoothness * (1 - moss * .7), .82, wet));
                s.occlusion = 1; s.emission = _EmissionColor.rgb; s.normalTS = half3(0,0,1);
                InputData d = (InputData)0;
                d.positionWS = input.positionWS; d.positionCS = input.positionCS; d.normalWS = normal;
                d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                d.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                d.fogCoord = input.fogFactor;
                d.bakedGI = SampleSH(normal);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                d.shadowMask = half4(1,1,1,1);
                half4 color = UniversalFragmentPBR(d, s);
                color.rgb = MixFog(color.rgb, input.fogFactor);
                return half4(color.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection; float3 _LightPosition;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings o; float3 positionWS = TransformObjectToWorld(input.positionOS.xyz); float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 lightDirection = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirection = _LightDirection;
                #endif
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirection)));
                return o;
            }
            half4 Frag(Varyings input) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings Vert(Attributes input) { UNITY_SETUP_INSTANCE_ID(input); Varyings o; o.positionCS = TransformObjectToHClip(input.positionOS.xyz); return o; }
            half4 Frag(Varyings input) : SV_Target { return input.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
            Varyings Vert(Attributes input)
            { UNITY_SETUP_INSTANCE_ID(input); Varyings o; o.positionCS = TransformObjectToHClip(input.positionOS.xyz); o.normalWS = TransformObjectToWorldNormal(input.normalOS); return o; }
            half4 Frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 oct = saturate(PackNormalOctQuadEncode(normalWS) * .5 + .5);
                    return half4(PackFloat2To888(oct), 0);
                #else
                    return half4(normalWS, 0);
                #endif
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
