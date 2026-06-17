using Assets.Scripts.DOMAIN.Models.Buildings;

public class GoldMine : Building, IResourceProvider
{
    public float ProductionPerMonth { get; private set; }
    public int ProvidedResource { get; private set; }

    public GoldMine(int id, float productionPerMonth, int providedResource) : base(id, "Gold Mine", 100, 365, BuildingCategoryEnum.Mining)
    {
        ProductionPerMonth = productionPerMonth;
        ProvidedResource = providedResource;
    }

    public override Building Clone()
    {
        return new GoldMine(Id, ProductionPerMonth, ProvidedResource);
    }

    public (int, float) ProduceResources()
    {
        return (ProvidedResource, ProductionPerMonth);
    }
}