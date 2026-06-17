using Assets.Scripts.DOMAIN.Server.Utils;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface IWorldDataGenerator
    {
        float[,] HeightMap { get; }
        (Dictionary<int, Province>, int[,], int[,]) GenerateWorld(int width, int height, float scale, float persistance, float lacunarity, int octaves, Vector2 octaveOffset, int provinceCount, int seed);
        float[,] CreateNoiseMap(int width, int height, float scale, float persistance, float lacunarity, int octaves, Vector2 octaveOffset, int seed);
        float[,] SmoothNoiseMap(float[,] noiseMap, int width, int height, int kernelSize = 3);
        float GetTemperature(float x, float y, int mapHeight, float noiseScale = 0.01f);
        float GetTemperatureWithNoise(float x, float y, int mapWidth, int mapHeight, float noiseScale = 0.01f, float noiseIntensity = 0.2f);
        (int[,], float[,]) CreateMapGrid(int width, int height, float scale, float persistance, float lacunarity, int octaves, Utils.Vector2 octaveOffset, int seed);
        List<Vector2Int> GetNeighbors(int x, int y, int width, int height);
        List<Vector2Int> SelectProvinceCenters(int width, int height, int[,] mapGrid, int[,] provincesId, int provinceCount, float minProninceDistance);
        Dictionary<int, Province> FloodFillProvinces(int[,] mapGrid, List<Vector2Int> provinceCenters, int[,] provincesId, int width, int height);
        bool IsCenterValid(Vector2Int newCenter, List<Vector2Int> provinceCenters, float provinceMinDistance);
    }
}
