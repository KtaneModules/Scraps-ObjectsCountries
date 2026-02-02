using UnityEngine;

public class LogicGaysComponent
{
    public string Name;
    public LogicGaysPlaceableArea[] PlaceableAreas;
    public Texture2D Texture;
    public GameObject Area;

    public LogicGaysComponent(string name, LogicGaysPlaceableArea[] placeableAreas, Texture2D texture = null, GameObject area = null)
    {
        this.Name = name;
        this.PlaceableAreas = placeableAreas;
        this.Area = area;
        this.Texture = texture;
    }

    public static bool operator==(LogicGaysComponent first, LogicGaysComponent second) {
        return first.Name == second.Name;
    }

    public static bool operator!=(LogicGaysComponent first, LogicGaysComponent second) {
        return first.Name != second.Name;
    }

}
