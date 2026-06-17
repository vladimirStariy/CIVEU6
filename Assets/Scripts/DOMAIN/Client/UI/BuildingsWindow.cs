using Assets.Scripts.DOMAIN.Server.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DOMAIN.Client.UI
{
    public class BuildingsWindow : MonoBehaviour
    {
        [SerializeField] private GameObject BuildingMenuItem;
        [SerializeField] private GameObject BuildingsGrid;

        private IServerAPI ServerAPI;
        private BuildingDatabase BuildingDatabase;
        private Province CurrentProvince;

        private List<int> PossibleBuildings;

        public event Action OnBuildingClickEvent;

        public void Initialize(IServerAPI serverAPI, BuildingDatabase buildingDatabase)
        {
            ServerAPI = serverAPI;
            BuildingDatabase = buildingDatabase;

            PossibleBuildings = new List<int>();
            foreach(var item in BuildingDatabase.Buildings)
            {
                PossibleBuildings.Add(item.Id);
                var buildingObj = Instantiate(BuildingMenuItem, BuildingsGrid.transform);
                buildingObj.GetComponent<Image>().sprite = item.Icon;
                buildingObj.GetComponent<Button>().onClick.AddListener(delegate { OnBuildingClick(item.Id); });
            }

            transform.gameObject.SetActive(false);
        }

        public void Open(Province province)
        {
            CurrentProvince = province;
            Debug.Log(CurrentProvince.Id);
            transform.gameObject.SetActive(true);
        }

        public void Close()
        {
            transform.gameObject.SetActive(false);
        }

        private void OnBuildingClick(int buildingId)
        {
            transform.gameObject.SetActive(false);
            var building = ServerAPI.BuildingsRepository.GetBuildingById(buildingId);
            CurrentProvince.CivData.AddBuilding(building);
            OnBuildingClickEvent?.Invoke();
        }
    }
}
