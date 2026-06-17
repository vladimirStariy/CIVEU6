using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Models.Buildings.Interfaces
{
    public interface IResourceConsumer
    {
        public List<(int, float)> ConsumedResources { get; }
    }
}
