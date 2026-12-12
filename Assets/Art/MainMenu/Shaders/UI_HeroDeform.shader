Shader "AvatarMenu/UI Hero Deform"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _BreathAmp ("Breath Amplitude", Float) = 2.6
        _BreathPeriod ("Breath Period (sec)", Float) = 4.0
        _SwayAmp ("Cloth Sway Amplitude", Float) = 4.0
        _SwaySpeed ("Cloth Sway Speed", Float) = 1.7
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
            float _BreathAmp, _BreathPeriod, _SwayAmp, _SwaySpeed;
            v2f vert (appdata v)
            {
                v2f o;
                // uv1.x = киім тербелісінің салмағы, uv1.y = тыныс салмағы (таяқ пен қолдарда 0)
                float t = _Time.y;
                float2 w = v.texcoord1.xy;
                float br = 0.5 + 0.5 * sin(t * 6.2831853 / max(_BreathPeriod, 0.1));
                v.vertex.y += w.y * _BreathAmp * br;
                float ph = v.texcoord.y * 5.0 + v.texcoord.x * 2.0;
                v.vertex.x += w.x * _SwayAmp * sin(t * _SwaySpeed + ph);
                v.vertex.y += w.x * _SwayAmp * 0.3 * sin(t * _SwaySpeed * 1.37 + ph * 1.7);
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
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
