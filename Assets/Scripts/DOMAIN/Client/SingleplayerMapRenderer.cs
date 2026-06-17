using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.DOMAIN.Client
{
    class SingleplayerMapRenderer : MonoBehaviour
    {
        [SerializeField] private Material terrainMaterial;
        [SerializeField] private Material edgeMaterial;
        [SerializeField] private Material transparentMaterial;
        [SerializeField] private Material borderMaterial;

        [SerializeField] private Terrain terrain;
        

        public void Initialize(IServerAPI serverAPI, int width, int height)
        {
            int chunkSize = 50;
            int chunkCountX = width / chunkSize;
            int chunkCountY = height / chunkSize;

            CreateTerrainOptimized(serverAPI.Tiles, serverAPI, chunkCountX, chunkCountY, chunkSize);
        }

        private void CreateTerrainOptimized(int[,] mapGrid, IServerAPI server, int chunkCountX, int chunkCountY, int chunkSize)
        {
            for (int chunkY = 0; chunkY < chunkCountY; chunkY++)
            {
                for (int chunkX = 0; chunkX < chunkCountX; chunkX++)
                {
                    Mesh mesh = new Mesh();
                    List<Vector3> vertices = new List<Vector3>();
                    List<int> triangles = new List<int>();
                    List<Vector2> uvs = new List<Vector2>();
                    Texture2D texture = new Texture2D(chunkSize, chunkSize);
                    Color[] colorMap = new Color[chunkSize * chunkSize];

                    for (int y = 0; y < chunkSize; y++)
                    {
                        for (int x = 0; x < chunkSize; x++)
                        {
                            var tile = mapGrid[chunkX * chunkSize + x, chunkY * chunkSize + y];

                            if (tile != 0)
                            {
                                var height = 0;
                                if (tile == 2) height = 1;
                                Vector3 a = new Vector3(x - 0.5f, height, y + .5f);
                                Vector3 b = new Vector3(x + 0.5f, height, y + .5f);
                                Vector3 c = new Vector3(x - 0.5f, height, y - .5f);
                                Vector3 d = new Vector3(x + 0.5f, height, y - .5f);

                                Vector2 uvA = new Vector2(x / (float)chunkSize, y / (float)chunkSize);
                                Vector2 uvB = new Vector2((x + 1) / (float)chunkSize, y / (float)chunkSize);
                                Vector2 uvC = new Vector2(x / (float)chunkSize, (y + 1) / (float)chunkSize);
                                Vector2 uvD = new Vector2((x + 1) / (float)chunkSize, (y + 1) / (float)chunkSize);

                                Vector3[] v = new Vector3[] {
                                a, b, c, b, d, c
                            };

                            Vector2[] uv = new Vector2[] { uvA, uvB, uvC, uvB, uvD, uvC };

                            for (int k = 0; k < v.Length; k++)
                            {
                                vertices.Add(v[k]);
                                triangles.Add(triangles.Count);
                                uvs.Add(uv[k]);
                            }
                                var province = server.ProvinceManager.GetProvinceByMapCoordinates(chunkX * chunkSize + x, chunkY * chunkSize + y);
                                
                                if (province != null)
                                {
                                    colorMap[y * chunkSize + x] = new Color(province.Color.r, province.Color.g, province.Color.b);
                                } 
                                else 
                                {
                                    colorMap[y * chunkSize + x] = Color.green;
                                }
                            }
                        }
                    }

                    mesh.vertices = vertices.ToArray();
                    mesh.triangles = triangles.ToArray();
                    mesh.uv = uvs.ToArray();
                    mesh.RecalculateNormals();

                    var chunkObj = new GameObject();
                    chunkObj.name = $"Chunk({chunkX}, {chunkY})";
                    chunkObj.transform.position = new Vector3(chunkX * chunkSize, 0, chunkY * chunkSize);
                    chunkObj.transform.SetParent(transform);
                    chunkObj.layer = 6;
                    texture.filterMode = FilterMode.Point;
                    texture.SetPixels(colorMap);
                    texture.Apply();

                    MeshFilter meshFilter = chunkObj.AddComponent<MeshFilter>();
                    meshFilter.mesh = mesh;

                    MeshRenderer meshRenderer = chunkObj.AddComponent<MeshRenderer>();
                    meshRenderer.material = terrainMaterial;
                    meshRenderer.material.mainTexture = texture;

                    var collider = chunkObj.AddComponent<MeshCollider>();
                    collider.sharedMesh = mesh;

                    //chunks.Add(new Vector2(chunkX, chunkY), chunkObj);
                }
            }
        }
    }
}
