using Assets.Scripts.DOMAIN.Models.Buildings.Interfaces;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Models.Buildings.Buildings
{
    public class CharcoalBurner : Building, IResourceProvider, IResourceConsumer
    {
        public float ProductionPerMonth { get; private set; }
        public int ProvidedResource { get; private set; }
        public List<(int, float)> ConsumedResources { get; private set; }

        public CharcoalBurner(int id, float productionPerMonth, int providedResource, List<(int, float)> consumedResources) : base(id, "Charcoal Burner", 100, 365, BuildingCategoryEnum.Mining)
        {
            ProductionPerMonth = productionPerMonth;
            ProvidedResource = providedResource;
            ConsumedResources = consumedResources;
        }

        public (int, float) ProduceResources()
        {
            return (ProvidedResource, ProductionPerMonth);
        }

        public override Building Clone()
        {
            return new CharcoalBurner(Id, ProductionPerMonth, ProvidedResource, ConsumedResources);
        }
    }
}
