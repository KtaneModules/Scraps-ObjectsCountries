using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wawa.Modules;
using Wawa.Extensions;

public class BroSays : ModdedModule
{
    public Material backgroundSolved;
    public MeshRenderer background;
    public Material[] colorsDark;
    public Material[] colorsLight;
    public KMSelectable[] buttons;
    public enum BroSaysColor
    {
        RED,
        BLUE,
        YELLOW,
        GREEN
    }
    private List<BroSaysColor> flashingSequence;
    private List<BroSaysColor> submitSequence;
    private string[] colors = new string[] { "red", "blue", "yellow", "green" };
    private string[] positions = new string[] { "left", "top", "right", "bottom" };

    private BroSaysColor left, right, flashing;

    public void Start()
    {

    }

    private BroSaysColor stringToColor(string word)
    {
        switch (word)
        {
            case "red":
            case "left":
                return BroSaysColor.RED;
            case "blue":
            case "top":
                return BroSaysColor.BLUE;
            case "yellow":
            case "right":
                return BroSaysColor.YELLOW;
            default:
                return BroSaysColor.GREEN;
        }
    }

    private BroSaysColor rotate(BroSaysColor button, int amount)
    {
        return (BroSaysColor)((((int)button) + amount) % 4);
    }

    private BroSaysColor result(string first, string second, BroSaysColor flash)
    {
        if (stringToColor(first) == stringToColor(second) && stringToColor(second) == flash)
        {
            if (colors.Contains(first) && colors.Contains(second))
            {
                return flash;
            }
            else if (colors.Contains(first) && positions.Contains(second))
            {
                return rotate(flash, 1);
            }
            else if (positions.Contains(first) && colors.Contains(second))
            {
                return rotate(flash, 2);
            }
            else
            {
                return rotate(flash, 3);
            }
        }
        else{
            return BroSaysColor.BLUE;
        }
    }
}
