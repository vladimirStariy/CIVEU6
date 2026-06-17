using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DOMAIN.Client.UI
{
    public class ProvinceBuildingsWindow : MonoBehaviour
    {
        [SerializeField] private GameObject BuildingsGrid;
        [SerializeField] private GameObject BuildingSlot;
        [SerializeField] private BuildingsWindow BuildingsListWindow;
        [SerializeField] private Button CloseButton;

        private BuildingDatabase BuildingDatabase;
        private Province CurrentProvince;

        private List<BuildingSlot> Slots;

        public void Initialize(BuildingDatabase buildingDatabase)
        {
            BuildingDatabase = buildingDatabase;

            Slots = new List<BuildingSlot>();

            for (int i = 0; i < 16; i++)
            {
                var slotObj = Instantiate(BuildingSlot, BuildingsGrid.transform);
                var slot = slotObj.AddComponent<BuildingSlot>();
                var button = slotObj.AddComponent<Button>();
                button.onClick.AddListener(OpenBuildingsList);
                Slots.Add(slot);
            }

            transform.gameObject.SetActive(false);
        }

        public void Open(Province province)
        {
            CurrentProvince = province;
            RedrawUI();
            transform.gameObject.SetActive(true);
        }

        public void Close()
        {
            transform.gameObject.SetActive(false);
        }

        private void RecalculateBuildingsInProvince()
        {
            foreach (var item in Slots)
            {
                item.Clear();
            }
            if (CurrentProvince.CivData.Buildings.Count > 0)
            {
                for (int i = 0; i < CurrentProvince.CivData.Buildings.Count; i++)
                {
                    var building = CurrentProvince.CivData.Buildings[i];
                    var sprite = BuildingDatabase.Buildings.Where(x => x.Id == building.Id).FirstOrDefault().Icon;
                    Slots[i].Fill(building.Id, sprite);
                }
                
            }
        }

        private void RedrawUI()
        {
            RecalculateBuildingsInProvince();
            foreach (var item in Slots)
            {
                if (item.IsBusy)
                {
                    foreach(Transform child in item.gameObject.transform)
                    {
                        child.GetComponent<Image>().sprite = item.BuildingSprite;
                        child.GetComponent<Image>().color = Color.white;
                    }
                }
                else
                {
                    foreach (Transform child in item.gameObject.transform)
                    {
                        child.GetComponent<Image>().sprite = null;
                        child.GetComponent<Image>().color = new Color(1, 1, 1, 0);
                    }
                }
            }
        }
    
        private void OpenBuildingsList()
        {
            BuildingsListWindow.Open(CurrentProvince);
            BuildingsListWindow.OnBuildingClickEvent += RedrawUI;
        }
    }
}
