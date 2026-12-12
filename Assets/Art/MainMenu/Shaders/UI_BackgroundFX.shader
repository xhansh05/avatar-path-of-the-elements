Shader "AvatarMenu/UI Background FX"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _FxMask ("FX Mask (R crystals, G lava, B scroll)", 2D) = "black" {}
        _CrystalColor ("Crystal Glow", Color) = (0.45, 0.95, 1.0, 0.55)
        _LavaColor ("Lava Glow", Color) = (1.0, 0.55, 0.15, 0.45)
        _ScrollColor ("Scroll Light", Color) = (1.0, 0.85, 0.5, 0.22)
        _ScrollCenter ("Scroll Center (uv)", Vector) = (0.4967, 0.6493, 1.776, 0)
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
            sampler2D _FxMask;
            fixed4 _CrystalColor, _LavaColor, _ScrollColor;
            float4 _ScrollCenter;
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
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;
                fixed3 m = tex2D(_FxMask, i.uv).rgb;
                // кристалдар баяу жарқырайды
                float cp = 0.55 + 0.45 * sin(t * 1.6 + i.uv.x * 23.0 + i.uv.y * 11.0);
                col.rgb += m.r * _CrystalColor.rgb * (_CrystalColor.a * cp);
                // лава мен от жыпылықтайды
                float lp = 0.6 + 0.4 * sin(t * 2.7 + i.uv.y * 40.0) * sin(t * 1.3 + i.uv.x * 30.0);
                col.rgb += m.g * _LavaColor.rgb * (_LavaColor.a * lp);
                // шиыршық қағаздан шыққан сәулелер баяу айналады
                float2 d = (i.uv - _ScrollCenter.xy) * float2(_ScrollCenter.z, 1.0);
                float ang = atan2(d.y, d.x);
                float rays = pow(saturate(0.5 + 0.5 * sin(ang * 12.0 + t * 0.25)), 6.0) * 0.6 + 0.4;
                float sp = 0.75 + 0.25 * sin(t * 1.1);
                col.rgb += (m.b * m.b) * _ScrollColor.rgb * (_ScrollColor.a * rays * sp);
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
