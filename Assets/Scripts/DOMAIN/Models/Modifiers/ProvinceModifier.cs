public abstract class ProvinceModifier
{
    public string Name { get; protected set; }
    public bool isApplied { get; protected set; }

    public ProvinceModifier(string name)
    {
        Name = name;
        isApplied = false;
    }

    public virtual void Apply(CivData civProvinceData)
    {
        //Debug.Log($"Applied {Name} modifier.");
    }

    public virtual void Remove(CivData civProvinceData)
    {
        //Debug.Log($"Removed {Name} modifier.");
    }

    public virtual bool ShouldBeRemoved(CivData civProvinceData)
    {
        return false; // По умолчанию модификатор не удаляется
    }
}