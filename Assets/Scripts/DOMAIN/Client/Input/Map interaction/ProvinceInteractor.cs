using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ProvinceInteractor : MonoBehaviour
{
    [SerializeField] private GameObject mouseIndicator;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Grid grid;
    //private IWorldAPI worldAPI;
    public static event Action<int> OnProvinceSelectionChangeEvent;

    public int currentHoveredProvinceId = 0;

    //public void Initialize(IWorldAPI worldAPI)
    //{
        //this.worldAPI = worldAPI;
    //}

    private void Update()
    {
        ProvinceMouseClick();
    }

    private void HoverProvince(Vector3Int gridPos)
    {
        //var tile = worldAPI.mapTiles[new Vector2Int(gridPos.x, gridPos.z)];
        //if (tile.provinceId != 0)
        //{
        //    currentHoveredProvinceId = tile.provinceId;
        //}
    }

    private void ProvinceMouseClick()
    {
        if (Input.GetMouseButtonDown(0) && currentHoveredProvinceId != 0 && !EventSystem.current.IsPointerOverGameObject())
        {
            OnProvinceSelectionChangeEvent?.Invoke(currentHoveredProvinceId);
        }
    }
}
