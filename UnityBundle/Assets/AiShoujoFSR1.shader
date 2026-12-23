Shader "Hidden/AiShoujoFSR1"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #pragma target 5.0
    #include "UnityCG.cginc"
    Texture2D _MainTex;
    SamplerState sampler_MainTex;
    float4 _MainTex_TexelSize; // 1/w, 1/h, w, h
    float4 _OutputSize;        // w, h
    float _Sharpness;          // 0 = paling tajam, 2 = paling lembut
    float _Linear;             // 1 jika project memakai linear color space
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass // 0: ke gamma space (FSR butuh input perceptual)
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag(v2f_img i) : SV_Target
            {
                float4 c = _MainTex.Sample(sampler_MainTex, i.uv);
                if (_Linear > 0.5) c.rgb = LinearToGammaSpace(saturate(c.rgb));
                return c;
            }
            ENDCG
        }

        Pass // 1: EASU (upscale)
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #define A_GPU 1
            #define A_HLSL 1
            #include "ffx_a.h"
            #define FSR_EASU_F 1
            AF4 FsrEasuRF(AF2 p) { return _MainTex.GatherRed(sampler_MainTex, p); }
            AF4 FsrEasuGF(AF2 p) { return _MainTex.GatherGreen(sampler_MainTex, p); }
            AF4 FsrEasuBF(AF2 p) { return _MainTex.GatherBlue(sampler_MainTex, p); }
            #include "ffx_fsr1.h"
            float4 frag(v2f_img i) : SV_Target
            {
                AU4 c0, c1, c2, c3;
                FsrEasuCon(c0, c1, c2, c3, _MainTex_TexelSize.z, _MainTex_TexelSize.w,
                    _MainTex_TexelSize.z, _MainTex_TexelSize.w, _OutputSize.x, _OutputSize.y);
                AF3 col;
                FsrEasuF(col, AU2(i.pos.xy), c0, c1, c2, c3);
                return float4(col, 1);
            }
            ENDCG
        }

        Pass // 2: RCAS (penajaman) lalu kembali ke linear
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #define A_GPU 1
            #define A_HLSL 1
            #include "ffx_a.h"
            #define FSR_RCAS_F 1
            AF4 FsrRcasLoadF(ASU2 p) { return _MainTex.Load(int3(clamp(p, 0, int2(_MainTex_TexelSize.zw) - 1), 0)); }
            void FsrRcasInputF(inout AF1 r, inout AF1 g, inout AF1 b) {}
            #include "ffx_fsr1.h"
            float4 frag(v2f_img i) : SV_Target
            {
                AU4 con;
                FsrRcasCon(con, _Sharpness);
                AF1 r, g, b;
                FsrRcasF(r, g, b, AU2(i.pos.xy), con);
                float3 col = float3(r, g, b);
                if (_Linear > 0.5) col = GammaToLinearSpace(col);
                return float4(col, 1);
            }
            ENDCG
        }
    }
}
