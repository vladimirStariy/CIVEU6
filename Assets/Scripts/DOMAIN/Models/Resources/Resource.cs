using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Models.Resources
{
    public class Resource
    {
        public int Id;
        public string Name;
        public ResourceType ResourceType;
        public List<Resource> ProvidedOf;

        public Resource(int id, string name, ResourceType resourceType, List<Resource> providedOf)
        {
            Id = id;
            Name = name;
            ResourceType = resourceType;
            ProvidedOf = providedOf;
        }
    }
}
