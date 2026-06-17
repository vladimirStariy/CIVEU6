using Assets.Scripts.DOMAIN.Client.UI;
using Assets.Scripts.DOMAIN.Provinces;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProvinceWindow : MonoBehaviour
{
    [SerializeField] private GameObject SettledProvinceUI;
    [SerializeField] private GameObject UnsettledProvinceUI;
    [SerializeField] private GameObject ProvinceResourcePrefab;
    [SerializeField] private GameObject ProvinceResourcesBlock;

    [SerializeField] private TMP_Text ProvinceId;
    [SerializeField] private TMP_Text ProvinceName;
    [SerializeField] private TMP_Text ProvinceStatus;
    [SerializeField] private TMP_Text PopulationLabel;
    [SerializeField] private TMP_Text PopulationGrowthLabel;
    [SerializeField] private TMP_Text BuildingsCount;

    [SerializeField] private Button CloseButton;
    [SerializeField] private Button BuildingsMenuButton;

    private IServerAPI serverAPI;
    private Province currentProvince;
    private ProvinceBuildingsWindow ProvinceBuildingsWindow;
    private ResourceDatabase ResourceDatabase;

    private bool isProvinceBuildingsOpen = false;

    public void Initialize(IServerAPI serverAPI, InputManager inputManager, ProvinceBuildingsWindow provinceBuildingsWindow, ResourceDatabase resourceDatabase)
    {
        this.serverAPI = serverAPI;
        ResourceDatabase = resourceDatabase;
        inputManager.OnProvinceSelectionChange += Open;
        ProvinceBuildingsWindow = provinceBuildingsWindow;
        transform.gameObject.SetActive(false);
        BuildingsMenuButton.gameObject.SetActive(false);
    }

    public void Open(int provinceId)
    {
        currentProvince = serverAPI.ProvinceManager.GetProvinceById(provinceId);
        ProvinceName.text = currentProvince.Name;

        foreach(Transform child in ProvinceResourcesBlock.transform)
        {
            Destroy(child.gameObject);
        }

        foreach(var item in currentProvince.Resources)
        {
            var resItem = Instantiate(ProvinceResourcePrefab, ProvinceResourcesBlock.transform);
            resItem.GetComponent<Image>().sprite = ResourceDatabase.Resources.Where(x => x.Id == item.ResourceId).FirstOrDefault().Icon;
        }

        if (currentProvince.Status == ProvinceStatusEnum.Settled)
        {
            BuildingsMenuButton.gameObject.SetActive(true);
            BuildingsMenuButton.onClick.AddListener(OpenBuildingsMenu);

            RedrawUI();
            serverAPI.GameTimeManager.OnMonthChanged += RedrawUI;
            UnsettledProvinceUI.gameObject.SetActive(false);
            SettledProvinceUI.gameObject.SetActive(true);

            if (isProvinceBuildingsOpen)
            {
                ProvinceBuildingsWindow.Open(currentProvince);
            }
        }
        else
        {
            SettledProvinceUI.gameObject.SetActive(false);
            UnsettledProvinceUI.gameObject.SetActive(true);
        }
        CloseButton.onClick.AddListener(Close);
        transform.gameObject.SetActive(true);
    }

    public void ProvinceBuildingsWindowClose()
    {
        isProvinceBuildingsOpen = false;
        ProvinceBuildingsWindow.Close();
    }

    public void Close()
    {
        serverAPI.GameTimeManager.OnMonthChanged -= RedrawUI;
        CloseButton.onClick.RemoveAllListeners();
        BuildingsMenuButton.onClick.RemoveAllListeners();
        BuildingsMenuButton.gameObject.SetActive(false);
        transform.gameObject.SetActive(false);
        SettledProvinceUI.gameObject.SetActive(false);
        UnsettledProvinceUI.gameObject.SetActive(false);
    }

    private void RedrawUI()
    {
        ProvinceStatus.text = currentProvince.Status.ToString();
        PopulationLabel.text = currentProvince.CivData.Population.ToString();
        PopulationGrowthLabel.text = currentProvince.CivData.GrowthRate.ToString();
        BuildingsCount.text = currentProvince.CivData.Buildings.Count.ToString();
    }

    private void OpenBuildingsMenu()
    {
        ProvinceBuildingsWindow.Open(currentProvince);
        isProvinceBuildingsOpen = true;
    }
}
