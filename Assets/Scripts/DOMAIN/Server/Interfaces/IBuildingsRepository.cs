using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface IBuildingsRepository
    {
        public Dictionary<int, Building> Buildings { get; }
        public Building GetBuildingById(int id);
    }
}
