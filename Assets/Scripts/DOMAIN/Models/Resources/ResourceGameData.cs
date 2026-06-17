using UnityEngine;

[CreateAssetMenu(fileName = "NewResource", menuName = "Game/Resource")]
public class ResourceGameData : ScriptableObject
{
    public int Id;
    public Sprite Icon;
}