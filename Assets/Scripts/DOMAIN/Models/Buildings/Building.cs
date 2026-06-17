using Assets.Scripts.DOMAIN.Models.Buildings;
using System;
using UnityEngine;

public abstract class Building
{
    public int Id { get; protected set; }
    public string Name { get; protected set; }
    public int Level { get; protected set; }
    public float BuildCost { get; protected set; }
    public int BuildTime { get; protected set; }
    public bool IsActive { get; protected set; }
    public BuildingCategoryEnum Category { get; protected set; }

    public Building(int id, string name, float buildCost, int buildTime, BuildingCategoryEnum category)
    {
        Id = id;
        Name = name;
        BuildCost = buildCost;
        Level = 1;
        IsActive = false;
        BuildTime = buildTime;
        Category = category;
    }

    public abstract Building Clone();

    public void ActivateBuilding()
    {
        IsActive = true;
    }

    public virtual void Upgrade()
    {
        Level++;
    }
}