public class BuildingConstruction
{
    public int Index { get; set; }
    public Building Building { get; set; }
    public int Progress { get; set; }

    public BuildingConstruction(int index, Building building, int progress)
    {
        Index = index;
        Building = building;
        Progress = progress;
    }
}