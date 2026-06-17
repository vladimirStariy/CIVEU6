public class CivilizationResource
{
    public int ResourceId { get; private set; }
    public float Amount { get; private set; }

    public CivilizationResource(int resourceId, float initialAmount = 0)
    {
        ResourceId = resourceId;
        Amount = initialAmount;
    }

    public void Add(float amount)
    {
        Amount += amount;
    }

    public bool TryConsume(float amount)
    {
        if (Amount - amount < 0) return false;
        else Amount -= amount;
        return true;
    }
}