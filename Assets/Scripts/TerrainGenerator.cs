using UnityEngine;
using UnityEngine.UIElements;

public class TerrainGenerator : MonoBehaviour
{
    public Plane plane;
    public Material material;
    public Terrain terrain;

    public int width = 1025;
    public int height = 1025;

    public Texture2D grassTexture;
    public Texture2D stoneTexture;
    public Texture2D waterTexture;
    public Texture2D sandTexture;

    public void Start()
    {
        float[,] heights = GenerateHeightmap(width, height);

        // Генерация Falloff Map
        float[,] falloffMap = GenerateFalloffMap(width, height);

        // Применение Falloff Map
        ApplyFalloffMap(heights, falloffMap);

        // Применение к террейну
        TerrainData terrainData = terrain.terrainData;
        terrainData.heightmapResolution = width;
        terrainData.size = new Vector3(1000, 100, 1000); // Размер террейна
        terrainData.SetHeights(0, 0, heights);

        AddTextures(terrainData);

        // Создание карты смешивания текстур
        CreateAlphaMap(terrainData);

        terrain.terrainData = terrainData;
    }

    float[,] GenerateHeightmap(int width, int height)
    {
        float[,] heights = new float[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float noise = Mathf.PerlinNoise(x * 0.01f, y * 0.01f);
                heights[x, y] = noise;
            }
        }

        return heights;
    }

    float[,] GenerateFalloffMap(int width, int height)
    {
        float[,] falloffMap = new float[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float normalizedX = x / (float)width;
                float normalizedY = y / (float)height;
                float distance = Mathf.Sqrt(Mathf.Pow(normalizedX - 0.5f, 2) + Mathf.Pow(normalizedY - 0.5f, 2));
                falloffMap[x, y] = Mathf.Clamp01(1 - Mathf.Pow(distance * 2, 3));
            }
        }

        return falloffMap;
    }

    void ApplyFalloffMap(float[,] heights, float[,] falloffMap)
    {
        int width = heights.GetLength(0);
        int height = heights.GetLength(1);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                heights[x, y] *= falloffMap[x, y];
            }
        }
    }

    void AddTextures(TerrainData terrainData)
    {
        TerrainLayer grassLayer = CreateTerrainLayer(grassTexture);
        TerrainLayer sandLayer = CreateTerrainLayer(sandTexture);
        TerrainLayer rockLayer = CreateTerrainLayer(stoneTexture);
        TerrainLayer snowLayer = CreateTerrainLayer(waterTexture);

        terrainData.terrainLayers = new TerrainLayer[] { grassLayer, sandLayer, rockLayer, snowLayer };
    }

    TerrainLayer CreateTerrainLayer(Texture2D texture)
    {
        TerrainLayer layer = new TerrainLayer();
        layer.diffuseTexture = texture;
        layer.tileSize = new Vector2(10, 10); // Размер тайлов
        return layer;
    }

    void CreateAlphaMap(TerrainData terrainData)
    {
        int alphaMapWidth = terrainData.alphamapWidth;
        int alphaMapHeight = terrainData.alphamapHeight;
        int numTextures = terrainData.terrainLayers.Length;

        float[,,] alphaMap = new float[alphaMapWidth, alphaMapHeight, numTextures];

        for (int y = 0; y < alphaMapHeight; y++)
        {
            for (int x = 0; x < alphaMapWidth; x++)
            {
                float normX = x / (float)alphaMapWidth;
                float normY = y / (float)alphaMapHeight;
                float height = terrainData.GetInterpolatedHeight(normX, normY);

                if (height < 0.3f)
                {
                    alphaMap[x, y, 1] = 1; // Песок
                }
                else if (height < 0.6f)
                {
                    alphaMap[x, y, 0] = 1; // Трава
                }
                else if (height < 0.8f)
                {
                    alphaMap[x, y, 2] = 1; // Камни
                }
                else
                {
                    alphaMap[x, y, 3] = 1; // Снег
                }
            }
        }
    }
}
