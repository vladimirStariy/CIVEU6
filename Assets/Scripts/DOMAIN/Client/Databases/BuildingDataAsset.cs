using UnityEngine;

namespace Assets.Scripts.DOMAIN.Client.Databases
{
    [CreateAssetMenu(fileName = "Building", menuName = "Game/Building")]
    public class BuildingDataAsset : ScriptableObject
    {
        public int Id;
        public Sprite Icon;
    }
}
