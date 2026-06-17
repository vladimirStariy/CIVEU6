using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface IProvinceManager
    {
        Dictionary<int, Province> Provinces { get; }
        int[,] MapIds { get; }

        public Province GetProvinceById(int id);
        public List<Province> GetProvincesOfCivilization(int id);
        public Province GetProvinceByMapCoordinates(int x, int y);
        public void SetProvinceOwner(int provinceId, int civilizationId);
    }
}
