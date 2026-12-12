Shader "AvatarMenu/UI Sparks"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Spark Color", Color) = (1.0, 0.75, 0.35, 1.0)
        _Grid ("Grid (columns, rows)", Vector) = (5, 9, 0, 0)
        _Density ("Density (0-1)", Range(0,1)) = 0.22
        _Speed ("Rise Speed", Float) = 0.35
        _Size ("Spark Size", Float) = 0.06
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
            float4 _Grid;
            float _Density, _Speed, _Size;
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
                float2 g = i.uv * _Grid.xy;
                float2 id = floor(g);
                float2 f = frac(g);
                float h = hash21(id);
                float on = step(h, _Density);
                float life = frac(t * _Speed * (0.5 + hash21(id + 7.3)) + h * 13.0);
                float2 pos = float2(0.25 + 0.5 * hash21(id + 3.1) + 0.12 * sin(t * 1.7 + h * 40.0), 0.1 + life * 0.8);
                float2 dd = f - pos;
                float s = exp(-dot(dd, dd) / (_Size * _Size)) * sin(3.14159 * life) * (0.75 + 0.25 * sin(t * 17.0 + h * 50.0));
                fixed4 col = fixed4(_Color.rgb, saturate(s * on) * _Color.a) * i.color;
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
