using Assets.Scripts.DOMAIN.Client;
using Assets.Scripts.DOMAIN.Client.UI;
using Assets.Scripts.DOMAIN.Server;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using UnityEngine;

namespace Assets.Scripts.DOMAIN
{
    class SingleplayerInitializer : MonoBehaviour
    {
        [SerializeField] private SingleplayerTimeManager gameTimeManager;
        [SerializeField] private InputManager InputManager;
        [SerializeField] private SingleplayerMapRenderer SingleplayerMapRenderer;
        private BuildingDatabase BuildingDatabase;
        private ResourceDatabase ResourceDatabase;

        // [ UI ] //
        [SerializeField] private ProvinceWindow ProvinceWindow;
        [SerializeField] private ProvinceBuildingsWindow ProvinceBuildingsWindow;
        [SerializeField] private BuildingsWindow BuildingsWindow;
        [SerializeField] private ResourcesListUI ResourcesListUI;

        public GameObject plane;

        public void Start()
        {
            BuildingDatabase = GetComponent<BuildingDatabase>();
            ResourceDatabase = GetComponent<ResourceDatabase>();

            IServerAPI serverAPI = new ServerAPI(false, 800, 600, 20f, gameTimeManager);
            serverAPI.CivilizationManager.CreateCivilization(1, new Server.Utils.Color());
            
            foreach(var item in serverAPI.ProvinceManager.Provinces)
            {
                serverAPI.ProvinceManager.SetProvinceOwner(item.Value.Id, 1);
                serverAPI.ProvinceManager.GetProvinceById(item.Value.Id).Settle();
            }
            
            InputManager.Initialize(serverAPI);

            ProvinceBuildingsWindow.Initialize(BuildingDatabase);
            ProvinceWindow.Initialize(serverAPI, InputManager, ProvinceBuildingsWindow, ResourceDatabase);
            BuildingsWindow.Initialize(serverAPI, BuildingDatabase);
            ResourcesListUI.Initialize(serverAPI, serverAPI.CivilizationManager.GetCivilizationById(1), ResourceDatabase);

            SingleplayerMapRenderer.Initialize(serverAPI, 800, 600);
        }
    }
}
