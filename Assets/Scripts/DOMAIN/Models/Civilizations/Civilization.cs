using Assets.Scripts.DOMAIN.Server.Utils;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Models.Civilization
{
    public class Civilization
    {
        public int id;

        public Color color;
        public Dictionary<int, CivilizationResource> Resources;
        public List<int> PossibleBuildings;

        public float Money { get; private set; }
        public float MoneyIncome { get; set; }

        public delegate void ResourceChangedHandler(ResourceGameData resource, float newAmount);
        public event ResourceChangedHandler OnResourceChanged;

        public Civilization(int id, Color color)
        {
            this.id = id;
            this.color = color;
            Resources = new Dictionary<int, CivilizationResource>();
            MoneyIncome = 0;
        }

        public void AddResource(int id, float amount)
        {
            if (Resources.ContainsKey(id))
            {
                Resources[id].Add(amount);
            }
            else
            {
                Resources.Add(id, new CivilizationResource(id, amount));
            }
        }

        public bool TryConsumeResource(int id, float amount)
        {
            if (Resources.ContainsKey(id))
            {
                return Resources[id].TryConsume(amount);
            }
            return false;
        }

        public bool TryConsumeResources(List<(int, float)> resources)
        {
            foreach(var item in resources)
            {
                if (!Resources.ContainsKey(item.Item1)) return false;
                if (Resources[item.Item1].Amount < item.Item2) return false;
            }

            foreach(var item in resources)
            {
                Resources[item.Item1].TryConsume(item.Item2);
            }

            return true;
        }

        public void AddMoney(float value)
        {
            Money += value;
        }
    }
}