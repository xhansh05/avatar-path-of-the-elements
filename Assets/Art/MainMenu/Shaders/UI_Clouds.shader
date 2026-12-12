Shader "AvatarMenu/UI Drifting Clouds"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _NoiseTex ("Noise (tileable)", 2D) = "gray" {}
        _Color ("Cloud Color", Color) = (1.0, 0.98, 0.96, 0.45)
        _Speed ("Drift Speed", Float) = 0.006
        _Scale ("Noise Scale", Vector) = (1.4, 1.0, 0, 0)
        _Threshold ("Coverage Threshold", Range(0,1)) = 0.42
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 texcoord1 : TEXCOORD1;
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _ClipRect;
            sampler2D _NoiseTex;
            fixed4 _Color;
            float _Speed, _Threshold;
            float4 _Scale;
            v2f vert (appdata v)
            {
                v2f o;

                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.color = v.color;
                return o;
            }

            float hash21(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y;
                float2 uv = i.uv;
                float n1 = tex2D(_NoiseTex, uv * _Scale.xy + float2(t * _Speed, 0.0)).r;
                float n2 = tex2D(_NoiseTex, uv * _Scale.xy * 2.3 + float2(t * _Speed * 1.8, 0.13)).r;
                float n = n1 * 0.7 + n2 * 0.3;
                float edge = sqrt(saturate(sin(uv.x * 3.14159))) * saturate(sin(uv.y * 3.14159));
                float dens = smoothstep(_Threshold, _Threshold + 0.3, n) * edge;
                float shade = 0.85 + 0.15 * n2;
                fixed4 col = fixed4(_Color.rgb * shade, dens * _Color.a) * i.color;
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
