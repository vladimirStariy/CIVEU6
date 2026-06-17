using Assets.Scripts.DOMAIN.Models.Civilization;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CivData
{
    public List<Building> Buildings = new List<Building>();
    public List<BuildingConstruction> buildingsToBuild = new List<BuildingConstruction>();
    public List<ProvinceModifier> provinceModifiers = new List<ProvinceModifier>();

    public int Population { get; private set; }
    public float BaseTax { get; private set; }
    public float BaseMaintance { get; private set; }
    public float BaseProduction { get; private set; }

    public int BaseConstructionTime { get; private set; }

    public int BuildingsLimit => 16;

    public float GrowthRate { get; set; }
    public float BaseFoodConsumptionPerUnit { get; set; }

    public float ProvisionProductionModifier { get; set; }

    public float FoodConsumptionPerMonth => BaseFoodConsumptionPerUnit * 30 * Population;

    public float availableFood { get; private set; } = 0;

    public float ProvinceMoneyIncome => BaseTax;

    public bool IsAvailableToBuild => Buildings.Count < BuildingsLimit;

    public CivData()
    {
        Population = 10;
        BaseTax = 0.05f;
        BaseMaintance = 0.01f;
        BaseProduction = 1f;

        ProvisionProductionModifier = 0;

        GrowthRate = 0.001f;
        BaseFoodConsumptionPerUnit = 0.006f;
        BaseConstructionTime = 1;
    }

    public void MonthlyTick(Civilization civilization)
    {
        RecalculateBuildingsIncome(civilization);
        ConsumeFood(civilization);
        CalculateMonthlyPopulation();
        RecalculateModifiers();
    }

    public void YearlyTick()
    {
        CalculateYearlyPopulation();
    }

    public void RecalculateModifiers()
    {
        if (provinceModifiers.Count > 0)
        {
            for (int i = 0; i < provinceModifiers.Count; i++)
            {
                if (!provinceModifiers[i].isApplied) provinceModifiers[i].Apply(this);

                if (provinceModifiers[i].ShouldBeRemoved(this))
                {
                    provinceModifiers[i].Remove(this);
                    provinceModifiers.RemoveAt(i);
                }
            }
        }
    }

    public void RecalculateBuildingsIncome(Civilization civilization)
    {
        if (Buildings.Count > 0)
        {
            for (int i = 0; i < Buildings.Count; i++)
            {
                if (Buildings[i] is IResourceProvider resourceProvider)
                {
                    resourceProvider.ProduceResources();
                }
            }
        }
    }

    public void AddBuilding(Building building)
    {
        if (IsAvailableToBuild)
        {
            building.ActivateBuilding();
            Buildings.Add(building);
            buildingsToBuild.Add(new BuildingConstruction(Buildings.Count - 1, building, 0));
        }
    }

    public void AddModifier(ProvinceModifier modifier)
    {
        provinceModifiers.Add(modifier);
        modifier.Apply(this);
    }

    public void IncreaseTax()
    {
        BaseTax += 0.05f;
    }

    public void DecreaseTax()
    {
        BaseTax -= 0.05f;
        if (BaseTax < 0)
        {
            BaseTax = 0;
        }
    }

    private void CalculateMonthlyPopulation()
    {
        /*
        if (availableFood < FoodConsumptionPerMonth && provinceModifiers.FindIndex(x => x.Name == "Hunger") < 0)
        {
            AddModifier(new HungerModifier(0.01f));
        }
        */
    }

    private void ConsumeFood(Civilization civilization)
    {
        
    }

    private void CalculateYearlyPopulation()
    {
        Population += (int)Mathf.Ceil(Population * GrowthRate);
    }
}
