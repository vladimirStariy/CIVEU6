using Assets.Scripts.DOMAIN.Models.Civilization;
using Assets.Scripts.DOMAIN.Server.Utils;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface ICivilizationManager
    {
        Dictionary<int, Civilization> Civilizations { get; }
        public Civilization GetCivilizationById(int id);
        public void CreateCivilization(int id, Color color);
    }
}
