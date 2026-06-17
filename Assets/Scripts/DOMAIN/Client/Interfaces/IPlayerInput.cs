using UnityEngine;

namespace Assets.Scripts.DOMAIN.Client.Interfaces
{
    public interface IPlayerInput
    {
        Vector3 GetTileCoordinatesFromMouse();
        int? GetProvinceIdFromTile(Vector2Int tileCoordinates);
        void HandleMouseClick(Vector2Int tileCoordinates);
    }
}
