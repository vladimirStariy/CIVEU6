Shader "Custom/BordersShader"
{
    Properties
    {
        _MainTex ("Definition Texture", 2D) = "white" {} // Definition texture
        _BorderColor ("Border Color", Color) = (0, 0, 0, 1) // Цвет границы
        _Tolerance ("Comparison Tolerance", Float) = 0.05 // Погрешность для сравнения цветов
        _GridSize ("Grid Size (Width, Height)", Vector) = (50, 50, 0, 0) // Размер сетки
        _BorderThickness ("Border Thickness", Float) = 0.01 // Толщина границы
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline" // Шейдер для URP
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
        }

        LOD 100

        // Включаем смешивание для прозрачности
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off // Отключаем запись в Z-буфер для прозрачных областей

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Включаем библиотеку URP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION; // Локальная позиция вершины
                float2 uv : TEXCOORD0;       // UV-координаты
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION; // Клиповое пространство
                float2 uv : TEXCOORD0;          // UV-координаты
            };

            TEXTURE2D(_MainTex); // Definition texture
            SAMPLER(sampler_MainTex);
            float4 _BorderColor; // Цвет границы
            float _Tolerance;     // Погрешность для сравнения цветов
            float2 _GridSize;     // Размер сетки
            float _BorderThickness; // Толщина границы

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz); // Преобразуем в клиповое пространство
                OUT.uv = IN.uv; // Передаем UV-координаты
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                // Читаем значение текущего пикселя из текстуры
                float4 currentColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

                // Игнорируем белый цвет (море)
                if (distance(currentColor.rgb, float3(0, 0, 1)) < _Tolerance)
                {
                    return float4(0, 0, 0, 0); // Прозрачный цвет
                }

                // Определяем индекс текущей клетки
                int cellX = floor(IN.uv.x * _GridSize.x);
                int cellY = floor(IN.uv.y * _GridSize.y);

                // Рассчитываем размер одного пикселя текстуры
                float2 pixelSize = 1.0 / _GridSize;

                // Проверяем только правого и верхнего соседа
                bool isBorder = false;

                // Правый сосед
                if (cellX + 1 < _GridSize.x)
                {
                    float2 rightUV = float2((cellX + 1) / _GridSize.x, cellY / _GridSize.y);
                    float4 rightPixel = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, rightUV);

                    if (distance(currentColor.rgb, rightPixel.rgb) > _Tolerance)
                        isBorder = true;
                }

                // Верхний сосед
                if (cellY + 1 < _GridSize.y)
                {
                    float2 topUV = float2(cellX / _GridSize.x, (cellY + 1) / _GridSize.y);
                    float4 topPixel = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, topUV);

                    if (distance(currentColor.rgb, topPixel.rgb) > _Tolerance)
                        isBorder = true;
                }

                // Ограничиваем зону границы
                if (isBorder && (frac(IN.uv.x * _GridSize.x) < _BorderThickness || frac(IN.uv.y * _GridSize.y) < _BorderThickness))
                {
                    return float4(_BorderColor.rgb, 1); // Граница с alpha = 1
                }

                // Для остальных пикселей возвращаем прозрачный цвет
                return float4(0, 0, 0, 0); // Прозрачный фон
            }
            ENDHLSL
        }
    }
}