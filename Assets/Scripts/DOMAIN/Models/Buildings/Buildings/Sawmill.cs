using Assets.Scripts.DOMAIN.Models.Buildings;
using Assets.Scripts.DOMAIN.Models.Civilization;
using UnityEngine;

public class Sawmill : Building, IResourceProvider
{
    public float ProductionPerMonth { get; private set; }
    public int ProvidedResource { get; private set; }

    public Sawmill(int id, float productionPerMonth, int providedResource) : base(id, "Sawmill", 100, 365, BuildingCategoryEnum.Agriculture)
    {
        ProductionPerMonth = productionPerMonth;
        ProvidedResource = providedResource;
    }

    public (int, float) ProduceResources()
    {
        return (ProvidedResource, ProductionPerMonth);
    }

    public override Building Clone()
    {
        return new Sawmill(Id, ProductionPerMonth, ProvidedResource);
    }
}