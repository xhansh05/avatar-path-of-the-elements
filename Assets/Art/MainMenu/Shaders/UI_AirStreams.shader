Shader "AvatarMenu/UI Air Streams"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0.85, 0.95, 1.0, 0.75)
        _Size ("Rect Size (px)", Vector) = (650, 500, 0, 0)
        _Ring0 ("Ring 0 (cx, cy, rx, ry)", Vector) = (325, 415, 280, 48)
        _Ring1 ("Ring 1 (cx, cy, rx, ry)", Vector) = (325, 290, 250, 42)
        _Ring2 ("Ring 2 (cx, cy, rx, ry)", Vector) = (325, 155, 215, 36)
        _Width ("Stream Width (px)", Float) = 7
        _Speed ("Speed", Float) = 0.6
        [Toggle] _Front ("Front Half (1) / Back Half (0)", Float) = 0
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
        Blend SrcAlpha One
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
            fixed4 _Color;
            float4 _Size, _Ring0, _Ring1, _Ring2;
            float _Width, _Speed, _Front;

            float ring(float2 p, float4 r, float t, float k)
            {
                float2 q = (p - r.xy) / r.zw;
                float d = length(q);
                float ang = atan2(q.y, q.x);
                float px = (d - 1.0) * (r.z + r.w) * 0.5;
                float band = exp(-(px * px) / (_Width * _Width)) + 0.6 * exp(-(px * px) / (_Width * _Width * 0.08));
                float dir = (fmod(k, 2.0) < 0.5) ? 1.0 : -1.0;
                float flow = pow(saturate(0.5 + 0.5 * sin(ang * 2.0 - dir * t * _Speed * (1.0 + k * 0.25) + k * 2.1)), 3.0);
                float streak = 0.65 + 0.35 * sin(ang * 7.0 - dir * t * _Speed * 2.3);
                // q.y > 0 — экранда төменгі жарты, яғни кейіпкердің алдындағы бөлік
                float front = smoothstep(-0.12, 0.12, q.y);
                float side = (_Front > 0.5) ? front : (1.0 - front);
                return band * flow * streak * side;
            }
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
                float2 p = float2(i.uv.x * _Size.x, (1.0 - i.uv.y) * _Size.y);
                float a = ring(p, _Ring0, t, 0.0) + ring(p, _Ring1, t, 1.0) + ring(p, _Ring2, t, 2.0);
                float breathe = 0.8 + 0.2 * sin(t * 0.9);
                fixed4 col = fixed4(_Color.rgb, saturate(a) * _Color.a * breathe) * i.color;
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
