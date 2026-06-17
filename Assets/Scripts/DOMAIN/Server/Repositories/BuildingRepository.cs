using Assets.Scripts.DOMAIN.Models.Buildings.Buildings;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Repositories
{
    public class BuildingRepository : IBuildingsRepository
    {
        public Dictionary<int, Building> Buildings { get; private set; }

        public BuildingRepository()
        {
            var Farm = new Farm(1000, 10f, 102);
            var GoldMine = new GoldMine(1001, 5f, 101);
            var Lumberjack = new LumberjackCamp(1002, 10f, 100);
            var CharcoalBurner = new CharcoalBurner(1003, 2f, 104, new List<(int, float)> { (100, 1) });

            Buildings = new Dictionary<int, Building>()
            {
                { 1000, Farm },
                { 1001, GoldMine },
                { 1002, Lumberjack },
                { 1003, CharcoalBurner }
            };
        }

        public Building GetBuildingById(int id)
        {
            if (Buildings.TryGetValue(id, out var building))
            {
                return building.Clone();
            }
            return null;
        }
    }
}
