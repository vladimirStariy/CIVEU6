using UnityEngine;

namespace Assets.Scripts.DOMAIN.Client.UI
{
    class BuildingSlot : MonoBehaviour
    {
        public int BuildingId { get; private set; }
        public Sprite BuildingSprite { get; private set; }
        public bool IsBusy { get; private set; }

        public BuildingSlot()
        {
            BuildingId = -1;
            IsBusy = false;
        }

        public void Fill(int buildingId, Sprite sprite)
        {
            BuildingId = buildingId;
            BuildingSprite = sprite;
            IsBusy = true;
        }

        public void Clear()
        {
            BuildingId = -1;
            BuildingSprite = null;
            IsBusy = false;
        }
    }
}
