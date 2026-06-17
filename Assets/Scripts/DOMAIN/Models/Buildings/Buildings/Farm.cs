using Assets.Scripts.DOMAIN.Models.Buildings;

public class Farm : Building, IResourceProvider
{
    public float ProductionPerMonth { get; private set; }
    public int ProvidedResource { get; private set; }

    public Farm(int id, float productionPerMonth, int providedResource) : base(id, "Farm", 100, 365, BuildingCategoryEnum.Agriculture)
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
        return new Farm(Id, ProductionPerMonth, ProvidedResource);
    }
}