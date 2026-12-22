Shader "Pataploof/Pixel Wipe"
{
    Properties
    {
        [PerRendererData] _MainTex ("Unused Texture", 2D) = "white" {}
        _BlocksDown ("Blocks Down The Screen", Range(4, 120)) = 18
        _Jaggedness ("Jaggedness (screen widths of scattered blocks)", Range(0, 1)) = 0.3
        _Crumble ("Crumble (half-size blocks at the edge)", Range(0, 1)) = 0.35
        _Seed ("Seed (another scatter)", Float) = 7

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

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
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float _BlocksDown;
            float _Jaggedness;
            float _Crumble;
            float _Seed;
            float4 _ClipRect;

            static const float EdgeMargin = 0.02;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.color = v.color;
                return OUT;
            }

            float Hash(float2 block)
            {
                return frac(sin(dot(block + _Seed, float2(12.9898, 78.233))) * 43758.5453);
            }

            float ThresholdAt(float2 pixel)
            {
                float blockSize = _ScreenParams.y / max(_BlocksDown, 1.0);
                float2 block = floor(pixel / blockSize);
                float2 halfBlock = floor(pixel / (blockSize * 0.5));
                float columns = _ScreenParams.x / blockSize;
                float across = saturate((block.x + 0.5) / columns);
                float noise = lerp(Hash(block), Hash(halfBlock + 1000.0), _Crumble);
                float threshold = (across + noise * _Jaggedness) / (1.0 + _Jaggedness);
                return lerp(EdgeMargin, 1.0 - EdgeMargin, threshold);
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float phase = IN.color.a * 2.0;
                float covered = saturate(phase);
                float cleared = saturate(phase - 1.0);
                float threshold = ThresholdAt(IN.vertex.xy);
                float isShown = step(threshold, covered) * step(cleared, threshold);

                fixed4 color = fixed4(IN.color.rgb, isShown);

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                return color;
            }
            ENDCG
        }
    }
}
