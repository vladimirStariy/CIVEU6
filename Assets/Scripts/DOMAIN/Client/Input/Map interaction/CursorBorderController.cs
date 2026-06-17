public class CursorBorderController
{
    /*
    private int currentDrawedBorderId;

    private void DrawBorders()
    {
        if (currentCell.provinceId != currentDrawedBorderId && currentCell.provinceId != 0)
        {
            var provinceTiles = worldData.GetProvinceById(currentCell.provinceId).tiles;
            List<Vector2Int> borderTiles = GetProvinceBorder(provinceTiles, worldData.mapWidth, worldData.mapHeight);
            float tileSize = 1f;
            List<Vector3[]> visibleEdges = GetVisibleEdges(borderTiles, provinceTiles, worldData.mapWidth, worldData.mapHeight, tileSize);
            List<Vector3> sortedEdges = SortVisibleEdges(visibleEdges);

            var lr = GetComponent<LineRenderer>();
            lr.startWidth = 0.2f;
            lr.endWidth = 0.2f;
            lr.loop = true;
            lr.useWorldSpace = true;


            lr.positionCount = sortedEdges.Count;
            lr.SetPositions(sortedEdges.ToArray());
        }
        else
        {
            var lr = GetComponent<LineRenderer>();
            lr.positionCount = 0;
        }
    }

    public List<Vector3[]> GetTileEdges(Vector2Int tilePos, float tileSize)
    {
        Vector3 bottomLeft = new Vector3(tilePos.x * tileSize - .5f, 0.1f, tilePos.y * tileSize - .5f);
        Vector3 bottomRight = bottomLeft + Vector3.right * tileSize;
        Vector3 topLeft = bottomLeft + Vector3.forward * tileSize;
        Vector3 topRight = bottomLeft + Vector3.right * tileSize + Vector3.forward * tileSize;
        return new List<Vector3[]>
        {
            new Vector3[] { bottomLeft, bottomRight }, // Нижняя сторона
            new Vector3[] { bottomRight, topRight },   // Правая сторона
            new Vector3[] { topRight, topLeft },       // Верхняя сторона
            new Vector3[] { topLeft, bottomLeft }      // Левая сторона
        };
    }

    public List<Vector3[]> GetVisibleEdges(List<Vector2Int> sortedBorderTiles, List<Vector2Int> provinceTiles, int mapWidth, int mapHeight, float tileSize)
    {
        List<Vector3[]> visibleEdges = new List<Vector3[]>();

        foreach (var tile in sortedBorderTiles)
        {
            // Получаем все четыре стороны тайла
            List<Vector3[]> edges = GetTileEdges(tile, tileSize);

            // Проверяем каждую сторону
            for (int i = 0; i < 4; i++)
            {
                Vector2Int neighbor = tile;
                switch (i)
                {
                    case 0: neighbor = new Vector2Int(tile.x, tile.y - 1); break; // Вниз
                    case 1: neighbor = new Vector2Int(tile.x + 1, tile.y); break; // Вправо
                    case 2: neighbor = new Vector2Int(tile.x, tile.y + 1); break; // Вверх
                    case 3: neighbor = new Vector2Int(tile.x - 1, tile.y); break; // Влево
                }

                // Если сосед либо за пределами сетки, либо не принадлежит провинции
                if (!provinceTiles.Contains(neighbor) ||
                    neighbor.x < 0 || neighbor.x >= mapWidth ||
                    neighbor.y < 0 || neighbor.y >= mapHeight)
                {
                    // Добавляем эту сторону
                    visibleEdges.Add(edges[i]);
                }
            }
        }

        return visibleEdges;
    }

    public List<Vector3> SortVisibleEdges(List<Vector3[]> visibleEdges)
    {
        if (visibleEdges == null || visibleEdges.Count == 0)
            return new List<Vector3>();

        List<Vector3> sortedEdges = new List<Vector3>();
        HashSet<Vector3> visitedPoints = new HashSet<Vector3>();

        // Начинаем с первой точки первой стороны
        Vector3 startPoint = visibleEdges[0][0];
        Vector3 currentPoint = startPoint;

        sortedEdges.Add(currentPoint);
        visitedPoints.Add(currentPoint);

        while (sortedEdges.Count < visibleEdges.Count * 2) // Каждая сторона имеет 2 точки
        {
            Vector3? nextPoint = null;

            // Ищем следующую точку среди всех сторон
            foreach (var edge in visibleEdges)
            {
                if (edge[0] == currentPoint && !visitedPoints.Contains(edge[1]))
                {
                    nextPoint = edge[1];
                    break;
                }
                else if (edge[1] == currentPoint && !visitedPoints.Contains(edge[0]))
                {
                    nextPoint = edge[0];
                    break;
                }
            }

            if (nextPoint != null)
            {
                currentPoint = nextPoint.Value;
                sortedEdges.Add(currentPoint);
                visitedPoints.Add(currentPoint);
            }
            else
            {
                // Если нет доступных соседей, завершаем обход
                break;
            }
        }

        return sortedEdges;
    }

    public List<Vector2Int> GetProvinceBorder(List<Vector2Int> provinceTiles, int mapWidth, int mapHeight)
    {
        List<Vector2Int> borderTiles = new List<Vector2Int>();

        foreach (var tile in provinceTiles)
        {
            Vector2Int[] neighbors = new Vector2Int[]
            {
                new Vector2Int(tile.x + 1, tile.y), // Вправо
                new Vector2Int(tile.x - 1, tile.y), // Влево
                new Vector2Int(tile.x, tile.y + 1), // Вверх
                new Vector2Int(tile.x, tile.y - 1)  // Вниз
            };

            foreach (var neighbor in neighbors)
            {
                if (!provinceTiles.Contains(neighbor) ||
                    neighbor.x < 0 || neighbor.x >= mapWidth ||
                    neighbor.y < 0 || neighbor.y >= mapHeight)
                {
                    borderTiles.Add(tile);
                    break; // Переходим к следующему тайлу
                }
            }
        }

        return borderTiles;
    }
    */
}