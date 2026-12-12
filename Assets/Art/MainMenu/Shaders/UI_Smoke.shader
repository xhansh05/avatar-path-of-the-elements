Shader "AvatarMenu/UI Volcano Smoke"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _NoiseTex ("Noise (tileable)", 2D) = "gray" {}
        _Color ("Smoke Color", Color) = (0.22, 0.19, 0.2, 0.7)
        _BaseColor ("Glow Near Crater", Color) = (0.95, 0.42, 0.15, 0.7)
        _Rise ("Rise Speed", Float) = 0.035
        _Base ("Plume Center at Crater (x)", Float) = 0.42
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
            fixed4 _Color, _BaseColor;
            float _Rise, _Base;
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
                float n1 = tex2D(_NoiseTex, uv * float2(1.6, 1.2) + float2(t * 0.01, -t * _Rise)).r;
                float n2 = tex2D(_NoiseTex, uv * float2(3.1, 2.4) + float2(-t * 0.02, -t * _Rise * 1.7)).r;
                float n = n1 * 0.65 + n2 * 0.35;
                float cx = _Base + uv.y * 0.06 + 0.03 * sin(t * 0.3 + uv.y * 3.0);
                float wdt = 0.10 + uv.y * 0.32;
                float sx = (uv.x - cx) / wdt;
                float shape = exp(-sx * sx) * smoothstep(0.0, 0.1, uv.y) * (1.0 - smoothstep(0.6, 1.0, uv.y));
                float dens = smoothstep(0.38, 0.78, n) * shape;
                float3 c = lerp(_BaseColor.rgb, _Color.rgb, smoothstep(0.0, 0.35, uv.y));
                fixed4 col = fixed4(c, dens * _Color.a) * i.color;
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
