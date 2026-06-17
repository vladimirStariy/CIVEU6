using Assets.Scripts.DOMAIN.Models.Buildings.Interfaces;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Linq;

namespace Assets.Scripts.DOMAIN.Server
{
    class CivilizationProfitCalculator
    {
        IServerAPI ServerAPI;

        public void Initialize(IServerAPI serverAPI)
        {
            ServerAPI = serverAPI;

            serverAPI.GameTimeManager.OnMonthChanged += CalculateMonthlyCivilizationsProfit;
            serverAPI.GameTimeManager.OnYearChanged += CalculateYearlyCivilizationsProfit;
        }

        private void CalculateMonthlyCivilizationsProfit()
        {
            var settledProvinces = ServerAPI.ProvinceManager.Provinces.Where(x => x.Value.OwnerId > 0);
            foreach (var province in settledProvinces)
            {
                if (province.Value.CivData.Buildings.Count > 0)
                {
                    var currentCiv = ServerAPI.CivilizationManager.GetCivilizationById(province.Value.OwnerId);
                
                    foreach(var building in province.Value.CivData.Buildings)
                    {
                        if (building is IResourceProvider resourceProvider && building is IResourceConsumer resourceConsumer)
                        {
                            if (currentCiv.TryConsumeResources(resourceConsumer.ConsumedResources))
                            {
                                var produced = resourceProvider.ProduceResources();
                                currentCiv.AddResource(produced.Item1, produced.Item2);
                            }
                        }
                        else if (building is IResourceProvider resourceProviderSingle && building is not IResourceConsumer)
                        {
                            var produced = resourceProviderSingle.ProduceResources();
                            currentCiv.AddResource(produced.Item1, produced.Item2);
                        }

                    }
                }
            }
        }

        private void CalculateYearlyCivilizationsProfit()
        {
            var settledProvinces = ServerAPI.ProvinceManager.Provinces.Where(x => x.Value.OwnerId > 0);
            foreach (var province in settledProvinces)
            {
                var currentCiv = ServerAPI.CivilizationManager.GetCivilizationById(province.Value.OwnerId);

                province.Value.CivData.YearlyTick();
            }
        }
    }
}
