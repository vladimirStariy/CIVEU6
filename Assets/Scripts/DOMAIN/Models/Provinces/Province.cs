using Assets.Scripts.DOMAIN.Provinces;
using Assets.Scripts.DOMAIN.Server.Utils;
using System.Collections.Generic;

public class Province
{
    public int Id { get; }
    public string Name { get; }

    public ProvinceStatusEnum Status { get; private set; }
    public int OwnerId { get; private set; }
    public List<ProvinceModifier> ActiveModifiers { get; private set; }
    public List<ProvinceResource> Resources { get; private set; }
    public CivData CivData { get; private set; }
    public Color Color { get; private set; }
    public Vector2 Center { get; private set; }

    public Province(int id, Color color, Vector2 center)
    {
        Id = id;
        Name = "Province ¹ " + id;
        OwnerId = -1;
        ActiveModifiers = new List<ProvinceModifier>();
        Resources = new List<ProvinceResource>();
        CivData = null;
        Color = color;
        Status = ProvinceStatusEnum.Unstettled;
        Center = center;
    }

    public void AddModifier(ProvinceModifier modifier)
    {
        ActiveModifiers.Add(modifier);
    }

    public void AddResource(ProvinceResource provinceResource)
    {
        Resources.Add(provinceResource);
    }

    public void Settle()
    {
        Status = ProvinceStatusEnum.Settled;
    }

    public void SetOwner(int civId)
    {
        if (CivData == null)
        {
            CivData = new CivData();
        }
        OwnerId = civId;
    }
}
