public class HungerModifier : ProvinceModifier
{
    private float growthRatePenalty;

    public HungerModifier(float growthRatePenalty) : base("Hunger")
    {
        this.growthRatePenalty = growthRatePenalty;
    }

    public override void Apply(CivData civProvinceData)
    {
        if (!isApplied)
        {
            civProvinceData.GrowthRate -= growthRatePenalty;
            isApplied = true;
        }
    }

    public override void Remove(CivData civProvinceData)
    {
        civProvinceData.GrowthRate += growthRatePenalty;
    }

    public override bool ShouldBeRemoved(CivData civProvinceData)
    {
        return civProvinceData.availableFood >= civProvinceData.FoodConsumptionPerMonth;
    }
}