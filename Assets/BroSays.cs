using System;
using System.Collections.Generic;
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
    private List<BroSaysColor> colorSequence;
    private Dictionary<BroSaysColor, string> colorNames = new Dictionary<BroSaysColor, string>(){
        {BroSaysColor.RED, "red"},
        {BroSaysColor.BLUE, "blue"},
        {BroSaysColor.YELLOW, "yellow"},
        {BroSaysColor.GREEN, "green"}
    };
    private Dictionary<BroSaysColor, string> positions = new Dictionary<BroSaysColor, string>(){
        {BroSaysColor.RED, "left"},
        {BroSaysColor.BLUE, "top"},
        {BroSaysColor.YELLOW, "right"},
        {BroSaysColor.GREEN, "bottom"}
    };

    public void Start()
    {

    }
}
