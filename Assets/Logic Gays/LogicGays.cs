using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wawa.Extensions;
using wawa.Modules;
using Random = UnityEngine.Random;

/// <summary>On the Subject of <see cref="LogicGays"/>.</summary>
public sealed class LogicGays : ModdedModule
{

    private ulong seed = 18418175325197172645UL;

    private float height = -0.001f;

    public Texture2D sludgeTexture;
    public Texture2D texture_applecrackerlasagna, texture_benson20, texture_buffalo, texture_can_you, texture_cheeseballs, texture_corrupt, texture_craig, texture_depression_starts, texture_groundhog_day, texture_mario_new, texture_mario_old, texture_nik_l_nip, texture_penny, texture_peter_old, texture_samson, texture_steamhappy, texture_timcord, texture_willoff, texture_with_dementia;
    public GameObject sludgeBaseObject;
    private List<LogicGaysResult> finalSequence;
    public Texture2D[] buffalo;
    private List<GameObject> selectableAreas;
    public Material transparent;

    private int componentIndex = 0;
    private int selectableIndex = 0;

    private LogicGaysComponent sludge_base = new LogicGaysComponent("Base", new LogicGaysPlaceableArea[] {
        new LogicGaysPlaceableArea("free space above text", 0.033f, 0.033f, new Dictionary<string, float> {
            { "", 0.0f },
            { "can_you", 1.0f },
            { "nik_l_nip", 0.5f },
            { "peter_old", 0.2f }
        }),
        new LogicGaysPlaceableArea("Benson's face", 0.6f, 0.08f, new Dictionary<string, float> {
            { "", 0.0f },
            { "benson20", 0.67f },
            { "corrupt", 3.0f },
            { "craig", 1.75f },
            { "steamhappy", 1.5f },
            { "willoff", 1.5f }
        }),
        new LogicGaysPlaceableArea("I'LL", 0.1f, 0.29f, new Dictionary<string, float> {
            { "", 0.0f },
            { "can_you", 1.0f },
            { "penny", 1.0f }
        }),
        new LogicGaysPlaceableArea("HEAT", 0.28f, 0.28f, new Dictionary<string, float> {
            { "", 0.0f },
            { "buffalo", 2.0f },
            { "cheeseballs", 3.0f }
        }),
        new LogicGaysPlaceableArea("LASAGNA", 0.07f, 0.48f, new Dictionary<string, float> {
            { "", 0.0f },
            { "applecrackerlasagna", 0.5f },
            { "buffalo", 2.0f },
            { "cheeseballs", 3.0f },
            { "depression_starts", 2.0f },
            { "mario_new", 1.0f },
            { "mario_old", 1.0f },
            { "penny", 1.0f },
            { "samson", 1.0f }
        }),
        new LogicGaysPlaceableArea("free space below text", 0.1f, 0.6f, new Dictionary<string, float> {
            { "", 0.0f },
            { "nik_l_nip", 0.5f },
            { "peter_old", 0.2f },
            { "with_dementia", 0.75f }
        }),
        new LogicGaysPlaceableArea("bottom left corner", 0.017f, 0.9f, new Dictionary<string, float> {
            { "", 0.0f },
            { "buffalo", 1.3f },
            { "cheeseballs", 2.0f },
            { "samson", 0.8f }
            }),
        new LogicGaysPlaceableArea("bottom right corner", 0.63f, 0.9f, new Dictionary<string, float> {
            { "", 0.0f },
            { "buffalo", 1.2f },
            { "cheeseballs", 2.0f },
            { "groundhog_day", 0.25f },
            { "timcord", 1.0f }
            })
        });

    private Dictionary<string, LogicGaysComponent> sludgeComponents = new Dictionary<string, LogicGaysComponent> {
        {
            "applecrackerlasagna",
            new LogicGaysComponent(
                "Apple Cracker Lasagna",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("Lasagna", 0.67f, 0.5f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "buffalo", 2.0f },
                        { "cheeseballs", 3.0f }
                    })
                }
            )
        },
        {
            "benson20",
            new LogicGaysComponent(
                "Benson",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "buffalo",
            new LogicGaysComponent(
                "BUFFALO WILD WINGS",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("WINGS", 0.66f, 0.0f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "depression_starts", 0.5f }
                    })
                }
            )
        },
        {
            "can_you",
            new LogicGaysComponent(
                "CAN YOU",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("YOU", 0.5f, 0.5f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "depression_starts", 2.0f },
                        { "samson", 1.0f }
                    })
                }
            )
        },
        {
            "cheeseballs",
            new LogicGaysComponent(
                "ooga booga cheeseballs",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("balls", 0.71f, 0.0f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "mario_new", 0.15f },
                        { "mario_old", 0.15f }
                    })
                }
            )
        },
        {
            "corrupt",
            new LogicGaysComponent(
                "Uncanny Cat",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "craig",
            new LogicGaysComponent(
                "Craig",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "depression_starts",
            new LogicGaysComponent(
                "depression starts",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "groundhog_day",
            new LogicGaysComponent(
                "GROUNDHOG DAY",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "mario_new",
            new LogicGaysComponent(
                "#mario-new",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "mario_old",
            new LogicGaysComponent(
                "#mario-old",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "nik_l_nip",
            new LogicGaysComponent(
                "Nik-L-Nip mini drinks",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "penny",
            new LogicGaysComponent(
                "YOU REMIND ME OF A PENNY.",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("PENNY.", 0.71f, 0.0f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "buffalo", 2.0f },
                        { "cheeseballs", 3.0f }
                    })
                }
            )
        },
        {
            "peter_old",
            new LogicGaysComponent(
                "Peter Old",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("Peter Old", 0.14f, 0.8f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "buffalo", 2.0f }
                    })
                }
            )
        },
        {
            "samson",
            new LogicGaysComponent(
                "can i show you a gif",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("gif", 0.69f, 0.5f, new Dictionary<string, float> {
                        { "", 0.0f }
                    })
                }
            )
        },
        {
            "steamhappy",
            new LogicGaysComponent(
                ":steamhappy:",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "timcord",
            new LogicGaysComponent(
                "Timcord",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "willoff",
            new LogicGaysComponent(
                ":willoff:",
                new LogicGaysPlaceableArea[] {}
            )
        },
        {
            "with_dementia",
            new LogicGaysComponent(
                "WITH DEMENTIA?",
                new LogicGaysPlaceableArea[] {
                    new LogicGaysPlaceableArea("DEMENTIA?", 0.33f, 0.0f, new Dictionary<string, float> {
                        { "", 0.0f },
                        { "depression_starts", 2.0f }
                    })
                }
            )
        }
    };
    
    protected override void OnActivate()
    {
        finalSequence = new List<LogicGaysResult>();
        selectableAreas = new List<GameObject>();
        Log("The seed is {0}.", seed);
        sludge_base.Texture = sludgeTexture;
        sludge_base.Area = sludgeBaseObject;
        sludgeComponents["applecrackerlasagna"].Texture = texture_applecrackerlasagna;
        sludgeComponents["benson20"].Texture = texture_benson20;
        sludgeComponents["buffalo"].Texture = texture_buffalo;
        sludgeComponents["can_you"].Texture = texture_can_you;
        sludgeComponents["cheeseballs"].Texture = texture_cheeseballs;
        sludgeComponents["corrupt"].Texture = texture_corrupt;
        sludgeComponents["craig"].Texture = texture_craig;
        sludgeComponents["depression_starts"].Texture = texture_depression_starts;
        sludgeComponents["groundhog_day"].Texture = texture_groundhog_day;
        sludgeComponents["mario_new"].Texture = texture_mario_new;
        sludgeComponents["mario_old"].Texture = texture_mario_old;
        sludgeComponents["nik_l_nip"].Texture = texture_nik_l_nip;
        sludgeComponents["penny"].Texture = texture_penny;
        sludgeComponents["peter_old"].Texture = texture_peter_old;
        sludgeComponents["samson"].Texture = texture_samson;
        sludgeComponents["steamhappy"].Texture = texture_steamhappy;
        sludgeComponents["timcord"].Texture = texture_timcord;
        sludgeComponents["willoff"].Texture = texture_willoff;
        sludgeComponents["with_dementia"].Texture = texture_with_dementia;

        
        
        GenerateAllComponents(seed);
    }

	void GenerateAllComponents(ulong seed)
    {
        ulong i = 1UL;
        List<string> allChosenComponents = new List<string>();
        foreach (LogicGaysPlaceableArea area in sludge_base.PlaceableAreas)
        {
            List<string> keys = new List<string>(area.PossibleComponents.Keys);
            area.ChosenComponent = keys[(int)(((seed * 5UL) + (i * 11UL)) % (ulong)keys.Count)];
            while (area.ChosenComponent != string.Empty && allChosenComponents.Contains(area.ChosenComponent))
            {
                area.ChosenComponent = keys[(int)(((seed * 9UL) + (i * 13UL)) % (ulong)keys.Count)];
                i++;
            }

            if (area.ChosenComponent != string.Empty)
            {
                allChosenComponents.Add(area.ChosenComponent);
            }

            i++;
        }

        foreach (string area in sludge_base.PlaceableAreas.Select(x => x.ChosenComponent))
        {
            if (area != string.Empty && sludgeComponents[area].PlaceableAreas.Length > 0)
            {
                var comp = sludgeComponents[area];
                foreach (LogicGaysPlaceableArea area2 in comp.PlaceableAreas)
                {
                    List<string> keys2 = new List<string>(area2.PossibleComponents.Keys);
                    area2.ChosenComponent = keys2[(int)(((seed * 17UL) + (i * 19UL)) % (ulong)keys2.Count)];
                    while (area2.ChosenComponent != string.Empty && allChosenComponents.Contains(area2.ChosenComponent))
                    {
                        area2.ChosenComponent = keys2[(int)(((seed * 23UL) + (i * 29UL)) % (ulong)keys2.Count)];
                        i++;
                    }

                    if (area2.ChosenComponent != string.Empty)
                    {
                        allChosenComponents.Add(area2.ChosenComponent);
                    }
                    i++;
                }
            }
        }
        
        foreach (LogicGaysPlaceableArea area in sludge_base.PlaceableAreas)
        {
            if (area.ChosenComponent != string.Empty) {
                finalSequence.Add(new LogicGaysResult(sludgeComponents[area.ChosenComponent], area.AreaName, sludge_base));
            }
            selectableAreas.Add(GenerateSelectable(sludge_base, area.AreaName));
            // GenerateComponent(sludgeComponents[area.ChosenComponent], area.AreaName, sludge_base);
        }
        
        this.GetComponent<KMSelectable>().Notify();

        foreach (string component in sludge_base.PlaceableAreas.Select(x => x.ChosenComponent)
                     .Where(x => x != string.Empty))
        {
            foreach (LogicGaysPlaceableArea area in sludgeComponents[component].PlaceableAreas)
            {
                if (area.ChosenComponent != string.Empty)
                {
                    finalSequence.Add(new LogicGaysResult(sludgeComponents[area.ChosenComponent], area.AreaName, sludgeComponents[component]));
                    // GenerateComponent(sludgeComponents[area.ChosenComponent], area.AreaName, sludgeComponents[component]);
                }
            }
        }
	}

    void GenerateComponent(LogicGaysComponent component, string chosenLocation, LogicGaysComponent parent) {
        string name = component.Texture.name;
        LogicGaysPlaceableArea area = parent.PlaceableAreas.First(x => x.AreaName == chosenLocation);
        float scale = area.PossibleComponents.First(kvp => kvp.Key == name).Value;
        
        component.Area = GameObject.CreatePrimitive(PrimitiveType.Quad);
        component.Area.transform.parent = parent.Area.transform;
        component.Area.GetComponent<MeshRenderer>().material.mainTexture = component.Texture;
        component.Area.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
        component.Area.transform.localScale = new Vector3(scale * component.Texture.width / parent.Texture.width, scale * component.Texture.height / parent.Texture.height, 1.0f);
        
        float leftEdge = (scale * component.Texture.width - parent.Texture.width) / (2.0f * parent.Texture.width);
        float topEdge = (parent.Texture.height - scale * component.Texture.height) / (2.0f * parent.Texture.height);
        component.Area.transform.localPosition = new Vector3(leftEdge + area.RelativeX, topEdge - area.RelativeY, height);
        height -= 0.001f;
        Log("{0} over {1} of {2}", component.Name, chosenLocation, parent.Name);
    }

    GameObject GenerateSelectable(LogicGaysComponent component, string chosenLocation) {
        LogicGaysPlaceableArea area = component.PlaceableAreas.First(x => x.AreaName == chosenLocation);
        float width = 100.0f;
        float height = 100.0f;
        GameObject result = GameObject.CreatePrimitive(PrimitiveType.Quad);
        result.transform.parent = component.Area.transform;
        // result.GetComponent<MeshRenderer>().material = transparent;
        result.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
        result.transform.localScale = new Vector3(width / component.Texture.width, height / component.Texture.height, 1.0f);
        result.name = component.Name + " " + chosenLocation;
        
        float leftEdge = (width - component.Texture.width) / (2.0f * component.Texture.width);
        float topEdge = (component.Texture.height - height) / (2.0f * component.Texture.height);
        result.transform.localPosition = new Vector3(leftEdge + area.RelativeX, topEdge - area.RelativeY, -0.001f);

        var selectable = result.AddComponent<KMSelectable>();
        selectable.Children = new KMSelectable[]{};
        selectable.SelectableColliders = new Collider[]{};

        GameObject highlight = GameObject.CreatePrimitive(PrimitiveType.Cube);

        highlight.transform.parent = result.transform;
        highlight.transform.localPosition = new Vector3(0.0f, 0.0f, -0.01f);
        highlight.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
        highlight.transform.localScale = new Vector3(1.2f, 1.2f, 0.01f);
        highlight.name = result.name + " HL";

        highlight.GetComponent<MeshRenderer>().enabled = false;

        var highlightObj = highlight.AddComponent<KMHighlightable>();

        selectable.Parent = this.GetComponent<KMSelectable>();

        this.GetComponent<KMSelectable>().Children[selectableIndex] = selectable;

        selectableIndex++;

        selectable.Highlight = highlightObj;

        selectable.Add(onHighlight: () => {
            Log("Highlighting over {0}.", result.name);
        });
        
        return result;
    }
}
