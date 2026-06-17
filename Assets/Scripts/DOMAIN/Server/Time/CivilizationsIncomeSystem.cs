using Assets.Scripts.DOMAIN.Provinces;
using Assets.Scripts.DOMAIN.Server.Interfaces;

namespace Assets.Scripts.DOMAIN.Time
{
    public class IncomeSystem
    {
        private IServerAPI ServerAPI;

        public void Initialize(IServerAPI serverAPI)
        {
            ServerAPI = serverAPI;
            serverAPI.GameTimeManager.OnDayChanged += OnDayTick;
            serverAPI.GameTimeManager.OnMonthChanged += OnMonthTick;
            serverAPI.GameTimeManager.OnYearChanged += OnYearTick;
        }

        private void OnDayTick()
        {
            foreach (var civ in ServerAPI.CivilizationManager.Civilizations)
            {
                var provinces = ServerAPI.ProvinceManager.GetProvincesOfCivilization(civ.Key);

                foreach(var province in provinces)
                {
                    if (province.Status == ProvinceStatusEnum.Settled)
                    {
                        //province.CivData.Da();
                    }
                }
            }
        }

        private void OnYearTick()
        {
            foreach (var civ in ServerAPI.CivilizationManager.Civilizations)
            {
                var provinces = ServerAPI.ProvinceManager.GetProvincesOfCivilization(civ.Key);
                foreach (var province in provinces)
                {
                    if (province.Status == ProvinceStatusEnum.Settled)
                    {
                        province.CivData.YearlyTick();
                    }
                }
            }
        }

        private void OnMonthTick()
        {
            foreach (var civ in ServerAPI.CivilizationManager.Civilizations)
            {
                var provinces = ServerAPI.ProvinceManager.GetProvincesOfCivilization(civ.Key);
                foreach (var province in provinces)
                {
                    if (province.Status == ProvinceStatusEnum.Settled)
                    {
                        province.CivData.MonthlyTick(civ.Value);
                    }
                }
            }
        }
    }
}
