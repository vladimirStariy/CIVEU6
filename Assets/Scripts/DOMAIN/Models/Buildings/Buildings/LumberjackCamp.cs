using Assets.Scripts.DOMAIN.Models.Buildings;

public class LumberjackCamp : Building, IResourceProvider
{
    public float ProductionPerMonth { get; private set; }
    public int ProvidedResource { get; private set; }

    public LumberjackCamp(int id, float productionPerMonth, int providedResource) : base(id, "LubmerjackCamp", 100, 365, BuildingCategoryEnum.Agriculture)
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
        return new LumberjackCamp(Id, ProductionPerMonth, ProvidedResource);
    }
}