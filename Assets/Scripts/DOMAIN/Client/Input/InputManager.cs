using Assets.Scripts.DOMAIN.Client.Interfaces;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, IPlayerInput
{
    [SerializeField] private Camera sceneCamera;
    [SerializeField] private Grid grid;

    private IServerAPI ServerAPI;
    private Vector2Int CurrentProvince = new Vector2Int(-1, -1);
    public event Action<int> OnProvinceSelectionChange;

    public void Initialize (IServerAPI serverAPI)
    {
        ServerAPI = serverAPI;
        var inputActions = new PlayerInputActions();
    }

    public int? GetProvinceIdFromTile(Vector2Int tileCoordinates)
    {
        return ServerAPI.ProvinceManager.GetProvinceByMapCoordinates(tileCoordinates.x, tileCoordinates.y).Id;
    }

    public Vector3 GetTileCoordinatesFromMouse()
    {
        if (sceneCamera == null) return Vector3.zero;

        Ray ray = sceneCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, 500))
        {
            return hit.point;
        }

        return Vector3.zero;
    }

    public void HandleMouseClick(Vector2Int tileCoordinates)
    {
        if (CurrentProvince != tileCoordinates)
        {
            int? provinceId = GetProvinceIdFromTile(tileCoordinates);

            if (provinceId.HasValue)
            {
                Debug.Log("Clicked on province " + provinceId.Value);
                CurrentProvince = tileCoordinates;
                OnProvinceSelectionChange?.Invoke(provinceId.Value);
            }
        }
    }

    public void OnRightClickPerformed()
    {
        Vector3 tileCoordinates = GetTileCoordinatesFromMouse();
        Vector3Int gridPos = grid.WorldToCell(tileCoordinates);
        HandleMouseClick(new Vector2Int(gridPos.x, gridPos.z));
    }
}
