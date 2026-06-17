using Assets.Scripts.DOMAIN.Server.Interfaces;
using Assets.Scripts.DOMAIN.Server.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.DOMAIN.Server
{
    public class WorldDataGenerator : IWorldDataGenerator
    {
        public float[,] HeightMap { get; private set; }

        public (int[,], float[,]) CreateMapGrid(int width, int height, float scale, float persistance, float lacunarity, int octaves, Vector2 octaveOffset, int seed)
        {
            var noiseMap = CreateNoiseMap(width, height, scale, persistance, lacunarity, octaves, octaveOffset, seed);
            noiseMap = SmoothNoiseMap(noiseMap, width, height);

            int[,] mapTiles = new int[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float noiseValue = noiseMap[x, y];
                    float scaledY = y - height / 2f;
                    var temperature = GetTemperatureWithNoise(x, scaledY, width, height);

                    // ЗДЕСЬ НАДО ОБОЗНАЧИТЬ КАКОЙ ТАЙЛ ЧЕМ ЯВЛЯЕТСЯ

                    if (noiseValue < 0.55f)
                    {
                        mapTiles[x, y] = 0;
                    } 
                    else if (noiseValue < 0.85f)
                    {
                        mapTiles[x, y] = 1;
                    }
                    else
                    {
                        mapTiles[x, y] = 2;
                    }
                }
            }

            return (mapTiles, noiseMap);
        }

        public float[,] CreateNoiseMap(int width, int height, float scale, float persistance, float lacunarity, int octaves, Vector2 octaveOffset, int seed)
        {
            var noiseMap = new float[width, height];
            var noise = new FastNoiseLite(seed);
            noise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
            //float maxNoiseHeight = float.MinValue;
            //float minNoiseHeight = float.MaxValue;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float sampleX = x / (float)width * scale * 2 - 1;
                    float sampleY = y / (float)height * scale * 2 - 1;

                    float noiseValue = 0f;
                    float amplitude = 1f;
                    float frequency = scale;
                    float noiseHeight = 0;

                    for (int i = 0; i < octaves; i++)
                    {
                        noiseValue += noise.GetNoise(sampleX * frequency, sampleY * frequency) * amplitude;
                        frequency *= 2f;
                        amplitude *= 0.5f;
                        noiseHeight += noiseValue * amplitude;
                    }

                    //if (noiseHeight > maxNoiseHeight)
                    //{
                    //    maxNoiseHeight = noiseHeight;
                    //}
                    //if (noiseHeight < minNoiseHeight)
                    //{
                    //    minNoiseHeight = noiseHeight;
                    //}

                    noiseMap[x, y] = (noiseValue + 1f) / 2f;
                }
            }

            float falloffXOffset = 0.9f;
            float falloffYOffset = 1f;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float xv = x / (float)width * 2 - 1;
                    float yv = y / (float)height * 2 - 1;

                    float xvScaled = xv * falloffXOffset;
                    float yvScaled = yv * falloffYOffset;

                    float v = MathF.Max(MathF.Abs(xvScaled), MathF.Abs(yvScaled));
                    noiseMap[x, y] -= MathF.Pow(v, 3f) / (MathF.Pow(v, 3f) + MathF.Pow(2.2f - 2.2f * v, 3f));
                }
            }

            return noiseMap;
        }

        public Dictionary<int, Province> FloodFillProvinces(int[,] mapGrid, List<Vector2Int> provinceCenters, int[,] provinceIds, int width, int height)
        {
            var queue = new Queue<Vector2Int>();

            foreach (var center in provinceCenters)
            {
                if (mapGrid[center.x, center.y] != 0)
                {
                    queue.Enqueue(center);
                }
            }

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                int x = current.x;
                int y = current.y;

                var currentTile = mapGrid[x, y];

                foreach (var neighbor in GetNeighbors(x, y, width, height))
                {
                    int nx = neighbor.x;
                    int ny = neighbor.y;
                    var point = new Vector2Int(nx, ny);
                    if (provinceIds[nx, ny] == 0 && mapGrid[nx, ny] != 0)
                    {
                        provinceIds[nx, ny] = provinceIds[x, y];
                        queue.Enqueue(point);
                    }
                }
            }

            Dictionary<int, Province> provinces = new Dictionary<int, Province>();
            Dictionary<int, List<Vector2>> provincesTiles = new Dictionary<int, List<Vector2>>(); 
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (mapGrid[x, y] == 0) continue;

                    if (!provinces.ContainsKey(provinceIds[x,y]))
                    {
                        var usedColors = new List<Color>();

                        var random = new Random(x + y);
                        var r = random.NextDouble();
                        var g = random.NextDouble();
                        var b = random.NextDouble();
                        var color = new Color((float)r, (float)g, (float)b, 1);

                        while (usedColors.Contains(color));
                        {
                            r = random.NextDouble();
                            g = random.NextDouble();
                            b = random.NextDouble();
                            color = new Color((float)r, (float)g, (float)b, 1);
                        }

                        provinces.Add(provinceIds[x, y], new Province(provinceIds[x, y], color, new Vector2(0, 0)));
                    }
                }
            }

            foreach(var item in provinces)
            {
                
            }

            return provinces;
        }

        public (Dictionary<int, Province>, int[,], int[,]) GenerateWorld(int width, int height, float scale, float persistance, float lacunarity, int octaves, Utils.Vector2 octaveOffset, int provinceCount, int seed)
        {
            int[,] provinceIds = new int[width, height];
            var gridMap = CreateMapGrid(width, height, scale, persistance, lacunarity, octaves, octaveOffset, seed);
            var provinceCenters = SelectProvinceCenters(width, height, gridMap.Item1, provinceIds, provinceCount, 2f);
            //var provinceCenters = SelectPeaks(gridMap.Item2, width, height, provinceIds, provinceCount);
            var provinces = VoronoiProvinces(gridMap.Item1, provinceCenters, provinceIds, width, height);
            HeightMap = gridMap.Item2;
            return (provinces, gridMap.Item1, provinceIds);
        }

        public List<Vector2Int> GetNeighbors(int x, int y, int width, int height)
        {
            var neighbors = new List<Vector2Int>();

            if (x > 0) neighbors.Add(new Vector2Int(x - 1, y));
            if (x < width - 1) neighbors.Add(new Vector2Int(x + 1, y));
            if (y > 0) neighbors.Add(new Vector2Int(x, y - 1));
            if (y < height - 1) neighbors.Add(new Vector2Int(x, y + 1));

            return neighbors;
        }

        public float GetTemperature(float x, float y, int mapHeight, float noiseScale = 0.01F)
        {
            var FastNoise = new FastNoise();
            float normalizedY = (y + mapHeight / 2f) / mapHeight;
            float distanceFromEquator = MathF.Abs(normalizedY - 0.5f);
            float baseTemperature = 1 - MathF.Pow(distanceFromEquator * 2, 2);
            float noiseValue = FastNoise.GetPerlin(x * noiseScale, y * noiseScale);
            float peakTemperature = MathFloat.Clamp01(baseTemperature + (noiseValue * 2 - 1) * 0.5f);
            if (distanceFromEquator < 0.05f && peakTemperature > 0.8f)
            {
                return 1f;
            }
            float falloffExponent = 2f;
            float t = (distanceFromEquator - 0.05f) / (0.5f - 0.05f);
            float temperature = MathF.Pow(1 - t, falloffExponent);

            return MathFloat.Clamp01(temperature);
        }

        public float GetTemperatureWithNoise(float x, float y, int mapWidth, int mapHeight, float noiseScale = 0.01F, float noiseIntensity = 0.2F)
        {
            var FastNoise = new FastNoise();
            float baseTemperature = GetTemperature(x, y, mapWidth, mapHeight);
            float noiseValue = FastNoise.GetPerlin(x * noiseScale, y * noiseScale);
            float finalTemperature = baseTemperature + (noiseValue * 2 - 1) * noiseIntensity;
            return MathFloat.Clamp01(finalTemperature);
        }

        public bool IsCenterValid(Vector2Int newCenter, List<Vector2Int> provinceCenters, float provinceMinDistance)
        {
            foreach (var center in provinceCenters)
            {
                if (Vector2.Distance(new Vector2(newCenter.x, newCenter.y), new Vector2(center.x, center.y)) < provinceMinDistance) return false;
            }
            return true;
        }

        public List<Vector2Int> SelectProvinceCenters(int width, int height, int[,] mapGrid, int[,] provincesId, int provinceCount, float minProninceDistance)
        {
            var provinceCenters = new List<Vector2Int>();
            var provinceColors = new List<Color>();
            
            for (int i = 0; i < provinceCount; i++)
            {
                var random = new Random();
                int x = random.Next(0, width);
                int y = random.Next(0, height);
                var center = new Vector2Int(x, y);
                if (mapGrid[x, y] == 0)
                {
                    i--;
                }
                else
                {
                    while (provinceCenters.Contains(center))
                    {
                        x = random.Next(0, width);
                        y = random.Next(0, height);
                    }

                    if (!IsCenterValid(center, provinceCenters, minProninceDistance))
                    {
                        i--;
                    }
                    else
                    {
                        provinceCenters.Add(center);
                        provincesId[center.x, center.y] = i + 1;
                    }
                }
            }

            return provinceCenters;
        }

        public float[,] SmoothNoiseMap(float[,] noiseMap, int width, int height, int kernelSize = 3)
        {
            float[,] smoothedMap = new float[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float sum = 0;
                    int count = 0;

                    for (int ky = -kernelSize / 2; ky <= kernelSize / 2; ky++)
                    {
                        for (int kx = -kernelSize / 2; kx <= kernelSize / 2; kx++)
                        {
                            int nx = (int)MathFloat.Clamp(x + kx, 0, width - 1);
                            int ny = (int)MathFloat.Clamp(y + ky, 0, height - 1);

                            sum += noiseMap[nx, ny];
                            count++;
                        }
                    }

                    smoothedMap[x, y] = sum / count;
                }
            }

            return smoothedMap;
        }

        // watershed
        private List<Vector2Int> SelectPeaks(float[,] noiseMap, int width, int height, int[,] provincesId, int provinceCount)
        {
            Random random = new Random();
            var peaks = new List<Vector2Int>();

            for (int i = 0; i < provinceCount; i++)
            {
                int x = random.Next(width);
                int y = random.Next(height);

                if (IsPeakCandidate(noiseMap, x, y))
                {
                    peaks.Add(new Vector2Int(x, y)); // ID провинции = i + 1
                    provincesId[x, y] = i + 1;
                }
                else
                {
                    i--;
                }
            }

            return peaks;
        }

        private bool IsPeakCandidate(float[,] noiseMap, int x, int y)
        {
            float minHeight = 0.55f;
            float maxHeight = 0.8f;

            float heightValue = noiseMap[x, y];
            //float moistureValue = moistureMap[x, z];

            return heightValue >= minHeight && heightValue <= maxHeight;
        }

        // voronoi 

        private Dictionary<int, Province> VoronoiProvinces(int[,] mapGrid, List<Vector2Int> provinceCenters, int[,] provinceIds, int width, int height)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (mapGrid[x, y] == 0) continue; // Пропускаем океанские тайлы

                    int closestProvinceId = FindClosestCenter(x, y, provinceCenters, provinceIds);
                    provinceIds[x, y] = closestProvinceId;
                }
            }

            Dictionary<int, Province> provinces = new Dictionary<int, Province>();
            Dictionary<int, List<Vector2Int>> provinceTiles = new Dictionary<int, List<Vector2Int>>();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (mapGrid[x, y] == 0) continue;

                    if (!provinceTiles.ContainsKey(provinceIds[x, y]))
                    {
                        provinceTiles.Add(provinceIds[x, y], new List<Vector2Int>() { new Vector2Int(x, y) });
                    } 
                    else
                    {
                        provinceTiles[provinceIds[x, y]].Add(new Vector2Int(x, y));
                    }

                    if (!provinces.ContainsKey(provinceIds[x, y]))
                    {
                        var usedColors = new List<Color>();

                        var random = new Random(x + y);
                        var r = random.NextDouble();
                        var g = random.NextDouble();
                        var b = random.NextDouble();
                        var color = new Color((float)r, (float)g, (float)b, 1);

                        while (usedColors.Contains(color)) ;
                        {
                            r = random.NextDouble();
                            g = random.NextDouble();
                            b = random.NextDouble();
                            color = new Color((float)r, (float)g, (float)b, 1);
                        }
                        var prov = new Province(provinceIds[x, y], color, new Vector2(0, 0));
                        prov.AddResource(new ProvinceResource(100));
                        provinces.Add(provinceIds[x, y], prov);
                    }
                }
            }

            Vector2Int[] directions = new Vector2Int[]
            {
                new Vector2Int(1, 0),
                new Vector2Int(-1, 0),
                new Vector2Int(0, 1),
                new Vector2Int(0, -1)
            };

            return provinces;
        }

        private int FindClosestCenter(int x, int y, List<Vector2Int> centers, int[,] provinceIds)
        {
            float minDistance = float.MaxValue;
            int closestProvinceId = 0;

            foreach (var center in centers)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center.x, center.y));

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestProvinceId = provinceIds[center.x, center.y];
                }
            }

            return closestProvinceId;
        }
    }
}
