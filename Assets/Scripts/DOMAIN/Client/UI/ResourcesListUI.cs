using Assets.Scripts.DOMAIN.Models.Civilization;
using Assets.Scripts.DOMAIN.Server;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DOMAIN.Client.UI
{
    class ResourcesListUI : MonoBehaviour
    {
        IServerAPI ServerAPI;

        [SerializeField] private GameObject ResourcesList;
        [SerializeField] private GameObject ResourceItemPrefab;

        private Dictionary<int, ResourceItemUi> Resources = new Dictionary<int, ResourceItemUi>();
        private Civilization Civilization;
        private ResourceDatabase ResourceDatabase;

        public void Initialize(IServerAPI serverAPI, Civilization civilization, ResourceDatabase resourceDatabase)
        {
            ServerAPI = serverAPI;
            Civilization = civilization;
            ResourceDatabase = resourceDatabase;
            serverAPI.GameTimeManager.OnMonthChanged += Redraw;
        }

        private void Recalculate()
        {
            Debug.Log(ServerAPI.CivilizationManager.GetCivilizationById(Civilization.id).Resources.Count);
            foreach (var item in Civilization.Resources)
            {
                
                if (Resources.ContainsKey(item.Key))
                {
                    Resources[item.Key].Count = item.Value.Amount;
                }
                else
                {
                    var resItem = Instantiate(ResourceItemPrefab, ResourcesList.transform);
                    var res = resItem.AddComponent<ResourceItemUi>();
                    res.Count = item.Value.Amount;
                    res.Sprite = ResourceDatabase.Resources.Where(x => x.Id == item.Key).FirstOrDefault().Icon;
                    Resources.Add(item.Key, res);
                }
            }
        }

        public void Redraw()
        {
            Debug.Log("IM WORKED");
            Recalculate();
            foreach(var item in Resources)
            {
                item.Value.gameObject.GetComponentInChildren<Image>().sprite = item.Value.Sprite;
                item.Value.gameObject.GetComponentInChildren<TMP_Text>().text = item.Value.Count.ToString();
            }
        }
    }
}
