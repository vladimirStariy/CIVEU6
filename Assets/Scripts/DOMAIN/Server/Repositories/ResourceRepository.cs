using Assets.Scripts.DOMAIN.Models.Resources;
using Assets.Scripts.DOMAIN.Server.Interfaces;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Repositories
{
    public class ResourceRepository : IResourceRepository
    {
        public Dictionary<int, Resource> Resources { get; private set; }

        public ResourceRepository()
        {
            var WoodRes = new Resource(100, "Wood", ResourceType.Natural, null);
            var GoldOreRes = new Resource(101, "GoldOre", ResourceType.Ore, null);
            var WheatRes = new Resource(102, "Wheat", ResourceType.Provision, null);
            var MalachiteRes = new Resource(103, "MalachiteOre", ResourceType.Ore, null);
            var CharcoalRes = new Resource(104, "Charcoal", ResourceType.Ore, new List<Resource> { WoodRes });

            Resources = new Dictionary<int, Resource>()
            {
                { 100, WoodRes },
                { 101, GoldOreRes },
                { 102, WheatRes },
                { 103, MalachiteRes },
                { 104, CharcoalRes }
            };
        }
    }
}
