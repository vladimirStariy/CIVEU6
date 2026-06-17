using Assets.Scripts.DOMAIN.Models.Civilization;

public interface IResourceProvider
{
    public (int, float) ProduceResources();
}