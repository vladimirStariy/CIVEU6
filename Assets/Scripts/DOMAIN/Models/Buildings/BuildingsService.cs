using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuildingsService : MonoBehaviour
{
    private ResourceDatabase resourceDatabase;
    public List<Building> buildings;
    public Sprite GoldMineIcon;
    public Sprite SawmillIcon;
    public Sprite FarmIcon;
    public Sprite LumberjackIcon;

    public void Initialize(ResourceDatabase resourceDatabase)
    {
        this.resourceDatabase = resourceDatabase;
    }
}