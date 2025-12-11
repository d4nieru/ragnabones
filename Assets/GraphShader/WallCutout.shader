// ========================================
// SHADER: WallCutout.shader
// ========================================
// À placer dans Assets/Shaders/WallCutout.shader

Shader "Custom/WallCutout"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _CutoutPos ("Cutout Position", Vector) = (0,0,0,0)
        _CutoutRadius ("Cutout Radius", Float) = 2.0
        _EdgeSoftness ("Edge Softness", Range(0, 2)) = 0.5
        _CutoutColor ("Cutout Tint", Color) = (1,1,1,0.3)
        _FalloffDistance ("Falloff Distance", Float) = 1.0
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent"
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back
        
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };
            
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Color;
                float3 _CutoutPos;
                float _CutoutRadius;
                float _EdgeSoftness;
                float4 _CutoutColor;
                float _FalloffDistance;
            CBUFFER_END
            
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                return OUT;
            }
            
            half4 frag(Varyings IN) : SV_Target
            {
                // Distance du pixel actuel au centre du cutout
                float dist = distance(IN.positionWS, _CutoutPos);
                
                // Calculer l'alpha basé sur la distance
                float cutoutEffect = smoothstep(_CutoutRadius - _EdgeSoftness, _CutoutRadius + _EdgeSoftness, dist);
                
                // Échantillonner la texture
                half4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * _Color;
                
                // Zone de cutout : mélanger avec la couleur de teinte
                float cutoutMask = 1.0 - cutoutEffect;
                col = lerp(col, col * _CutoutColor, cutoutMask);
                
                // Ajuster l'alpha
                col.a *= cutoutEffect;
                
                // Ajouter un falloff progressif
                float falloff = saturate((dist - _CutoutRadius) / _FalloffDistance);
                col.a = lerp(col.a, 1.0, falloff);
                
                return col;
            }
            ENDHLSL
        }
    }
}