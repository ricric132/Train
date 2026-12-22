Shader "Custom/SpriteClipOverride"
{
    Properties
    {
        [MainTexture] _MainTex ("Texture", 2D) = "white" {}
        [MainColor] _Color ("Color", Color) = (1,1,1,1)
        _AlphaLimit ("Cutoff", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct In { float4 pos : POSITION; float2 uv : TEXCOORD0; float4 col : COLOR; };
            struct Out { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 col : COLOR; };
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _Color; float _AlphaLimit;
            Out vert(In v) { Out o; o.pos = TransformObjectToHClip(v.pos.xyz); o.uv = v.uv; o.col = v.col * _Color; return o; }
            half4 frag(Out i) : SV_Target { half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.col; clip(c.a - _AlphaLimit); return c; }
            ENDHLSL
        }
    }
}
