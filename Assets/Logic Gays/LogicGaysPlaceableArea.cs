using System.Collections.Generic;

public class LogicGaysPlaceableArea
{
    public string AreaName;
    public float RelativeX, RelativeY;
    public Dictionary<string, float> PossibleComponents;
    public string ChosenComponent;

    public LogicGaysPlaceableArea(string areaName, float relativeX, float relativeY, Dictionary<string, float> possibleComponents, string chosenComponent = "")
    {
        this.AreaName = areaName;
        this.RelativeX = relativeX;
        this.RelativeY = relativeY;
        this.PossibleComponents = possibleComponents;
        this.ChosenComponent = chosenComponent;
    }
}
