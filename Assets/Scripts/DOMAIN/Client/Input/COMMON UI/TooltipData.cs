using System.Collections.Generic;

public class TooltipData
{
    public string Label { get; set; }
    public string Value { get; set; }

    public TooltipData(string label, string value)
    {
        Label = label;
        Value = value;
    }
}

public class Tooltip
{
    public string Header { get; set; }
    public List<TooltipData> TooltipDatas { get; set; }

    public Tooltip(string header, List<TooltipData> tooltipDatas)
    {
        Header = header;
        TooltipDatas = tooltipDatas;
    }
}