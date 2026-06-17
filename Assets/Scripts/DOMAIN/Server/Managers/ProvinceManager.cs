using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server
{
    class ProvinceManager : IProvinceManager
    {
        public Dictionary<int, Province> Provinces { get; private set; }
        public int[,] MapIds { get; private set; }

        public ProvinceManager(Dictionary<int, Province> provinces, int[,] mapIds)
        {
            Provinces = provinces;
            MapIds = mapIds;
        }

        public Province GetProvinceById(int id)
        {
            if (Provinces.TryGetValue(id, out var province)) return province;
            else return null;
        }

        public List<Province> GetProvincesOfCivilization(int id)
        {
            List<Province> provinces = new List<Province>();

            foreach (var province in Provinces)
            {
                if (province.Value.OwnerId == id)
                {
                    provinces.Add(province.Value);
                }
            }

            return provinces;
        }

        public void SetProvinceOwner(int provinceId, int civilizationId)
        {
            if (Provinces.TryGetValue(provinceId, out var province)) province.SetOwner(civilizationId);
        }

        public Province GetProvinceByMapCoordinates(int x, int y)
        {
            return Provinces[MapIds[x, y]];
        }
    }
}
