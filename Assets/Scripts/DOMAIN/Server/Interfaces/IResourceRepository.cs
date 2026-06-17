using Assets.Scripts.DOMAIN.Models.Resources;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface IResourceRepository
    {
        public Dictionary<int, Resource> Resources { get; }
    }
}
