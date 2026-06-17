using Assets.Scripts.DOMAIN.Server.Interfaces;
using Assets.Scripts.DOMAIN.Models.Civilization;
using System.Collections.Generic;
using Assets.Scripts.DOMAIN.Server.Utils;

namespace Assets.Scripts.DOMAIN.Server
{
    class CivilizationManager : ICivilizationManager
    {
        public Dictionary<int, Civilization> Civilizations { get; private set; }

        public CivilizationManager()
        {
            Civilizations = new Dictionary<int, Civilization>();
        }

        public void CreateCivilization(int id, Color color)
        {
            Civilization civilization = new Civilization(id, color);
            Civilizations.Add(id, civilization);
        }

        public Civilization GetCivilizationById(int id)
        {
            if (Civilizations.TryGetValue(id, out var civilization)) return civilization;
            else return null;
        }
    }
}
