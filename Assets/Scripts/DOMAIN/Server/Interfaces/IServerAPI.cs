using Assets.Scripts.DOMAIN.Server.Utils;
using System.Collections.Generic;

namespace Assets.Scripts.DOMAIN.Server.Interfaces
{
    public interface IServerAPI
    {
        int[,] Tiles { get; }
        IWorldDataGenerator WorldDataGenerator { get; }
        ICivilizationManager CivilizationManager { get; }
        IProvinceManager ProvinceManager { get; }
        IGameTimeManager GameTimeManager { get; }
        IBuildingsRepository BuildingsRepository { get; }
        IResourceRepository ResourceRepository { get; }
    }
}
