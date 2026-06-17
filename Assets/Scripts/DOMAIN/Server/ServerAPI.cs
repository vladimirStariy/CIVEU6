using Assets.Scripts.DOMAIN.Server.Interfaces;
using Assets.Scripts.DOMAIN.Server.Repositories;
using Assets.Scripts.DOMAIN.Server.Utils;

namespace Assets.Scripts.DOMAIN.Server
{
    class ServerAPI : IServerAPI
    {
        public int[,] Tiles { get; private set; }
        public IWorldDataGenerator WorldDataGenerator { get; private set; }
        public ICivilizationManager CivilizationManager { get; private set; }
        public IProvinceManager ProvinceManager { get; private set; }
        public IGameTimeManager GameTimeManager { get; private set; }
        public IResourceRepository ResourceRepository { get; private set; }
        public IBuildingsRepository BuildingsRepository { get; private set; }

        public ServerAPI(bool isMultiplayer, int width, int height, float scale, IGameTimeManager? gameTimeManager)
        {
            ResourceRepository = new ResourceRepository();
            BuildingsRepository = new BuildingRepository();

            WorldDataGenerator = new WorldDataGenerator();
           
            CivilizationManager = new CivilizationManager();
            
            var worldData = WorldDataGenerator.GenerateWorld(width, height, scale, 0.5f, 1, 1, new Vector2(0, 0), 100, 1234);
            Tiles = worldData.Item2;
            ProvinceManager = new ProvinceManager(worldData.Item1, worldData.Item3);

            if (!isMultiplayer) GameTimeManager = gameTimeManager;
            else GameTimeManager = new GameTimeManager();

            CivilizationProfitCalculator civilizationProfitCalculator = new CivilizationProfitCalculator();
            civilizationProfitCalculator.Initialize(this);
        }

    }
}
