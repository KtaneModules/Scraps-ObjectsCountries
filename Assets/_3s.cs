using wawa.Extensions;
using wawa.Modules;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class _3s : ModdedModule
{
    public _3sCharacter[] roster;
    public _3sCharacter p1char, p2char;
    public Texture[] p1Anim, p2Anim;
    public MeshRenderer background;
    public Texture2D solvedBG;
    public MeshRenderer p1portrait, p1nameBanner, p2portrait, p2nameBanner;
    public Transform p1Circle, p2Circle;
    public GameObject rosterImage;
    public KMSelectable[] directions, buttons;
    public GameObject p1super, p2super;
    public TextMesh p1superName, p2superName;
    internal bool p1charSelected = false, p1superSelected = false, p2charSelected = false, p2superSelected = false;
    private enum RomanNumeral { I, II, III };
    public KMRuleSeedable rs;
    public KMBombInfo bomb;
    private string[] voiceLines = new string[]{
        "Yeah! I've been waiting for this!",
        "Yeah! That makes sense!",
        "Well, I got the picture.",
        "Yeah, I see.",
        "That's what I expected!"
    };
    private Dictionary<string, string> lineToAudio = new Dictionary<string, string>{
        {"Yeah! I've been waiting for this!", "waiting"},
        {"Yeah! That makes sense!", "sense"},
        {"Well, I got the picture.", "picture"},
        {"Yeah, I see.", "yeahisee"},
        {"That's what I expected!", "expected"}
    };
    internal string[] characterNames = new string[]{
        "Yang",
        "Ken",
        "Alex",
        "Twelve",
        "Hugo",
        "Sean",
        "Makoto",
        "Elena",
        "Ibuki",
        "Chun-Li",
        "Dudley",
        "Necro",
        "Q",
        "Oro",
        "Urien",
        "Remy",
        "Ryu",
        "Akuma",
        "Yun"
    };
    string[][] supers = new string[][]{
        new string[]{"Raishin Mahhaken","Tenshin Senkyuutai","Sei-ei Enbu"},
        new string[]{"Shoryureppa","Shinryuken","Shippu Jinraikyaku"},
        new string[]{"Hyper Bomb","Boomerang Raid","Stun Gun Headbutt"},
        new string[]{"X.N.D.L.","X.F.L.A.T.","X.C.O.P.Y."},
        new string[]{"Gigas Breaker","Megaton Press","Hammer Frenzy"},
        new string[]{"Hadou Burst","Shoryuu Cannon","Hyper Tornado"},
        new string[]{"Seichusen Godanzuki","Abare Tosanami","Tanden Renki"},
        new string[]{"Spinning Beat","Brave Dance","Healing"},
        new string[]{"Kasumi Suzaku","Yoroi Dooshi","Yami Shigure"},
        new string[]{"Kikosho","Houyoku-Sen","Tensei Ranka"},
        new string[]{"Rocket Upper","Rolling Thunder","Corkscrew Blow"},
        new string[]{"Magnetic Storm","Slam Dance","Electric Snake"},
        new string[]{"Critical Combo Attack","Deadly Double Combination","Total Destruction"},
        new string[]{"Kishin Riki","Yagyou Dama","Tengu Stone"},
        new string[]{"Tyrant Slaughter","Temporal Thunder","Aegis Reflector"},
        new string[]{"Light of Justice","Supreme Rising Rage Flash","Blue Nocturne"},
        new string[]{"Shinku Hadoken","Shin Shoryuken","Denjin Hadoken"},
        new string[]{"Messatsu Gouhadou","Messatsu Goushoryu","Messatsu Gourasen"},
        new string[]{"You-hou","Sourai Rengeki","Gen'ei-jin"}
    };
    private string[] charsCopy = new string[]{
        "Yang",
        "Ken",
        "Alex",
        "Twelve",
        "Hugo",
        "Sean",
        "Makoto",
        "Elena",
        "Ibuki",
        "Chun-Li",
        "Dudley",
        "Necro",
        "Q",
        "Oro",
        "Urien",
        "Remy",
        "Ryu",
        "Akuma",
        "Yun"
    };
    private List<string> supers1d = new List<string>();
    private List<List<string>> p2supersGrid = new List<List<string>>();
    internal int currentSAp1 = 0, currentSAp2 = 0, correctSAp1, correctSAp2;
    private string[][] p1CharSets = new string[][]{
        new string[]{},
        new string[]{},
        new string[]{},
        new string[]{},
        new string[]{}
    };
    internal string[] p1Chars;
    internal string[] p2Chars = new string[] { };
    internal int p1button, p2button;
    private bool unicorn;
    void Start()
    {
        unicorn = bomb.IsIndicatorOn("BOB") && bomb.IsPortPresent("RJ45") && bomb.GetSerialNumberNumbers().SequenceEqual(new int[] { 3, 7 });
        // unicorn = true;
        Play("intro");
        var rnd = rs.GetRNG();
        string[] tempList;
        for (int i = 0; i < 5; i++)
        {
            rnd.ShuffleFisherYates(charsCopy);
            tempList = charsCopy.Skip(0).Take(10).ToArray();
            p1CharSets[i] = tempList;
        }
        int SNrow = bomb.GetSerialNumberNumbers().Last() / 2;
        int batteriesRow = Mathf.Clamp(bomb.GetBatteryCount(), 0, 4);
        if (SNrow == batteriesRow)
        {
            p1Chars = p1CharSets[SNrow].Intersect(p1CharSets[(SNrow + 1) % 5]).ToArray();
        }
        else
        {
            p1Chars = p1CharSets[SNrow].Intersect(p1CharSets[batteriesRow]).ToArray();
        }
        if (unicorn)
        {
            Log("The unicorn is active! Select Ken (Shippu Jinraikyaku) with the bottom-right button and Chun-Li (Houyoku-Sen) with the bottom-middle button.");
            p1Chars = new string[] { "Ken" };
            p2Chars = new string[] { "Chun-Li" };
            p1button = 5;
            p2button = 4;
        }
        else
        {
            Log("The characters that player 1 can select are: " + String.Join(", ", p1Chars));
            p1button = (bomb.GetPortPlateCount() + bomb.GetPortCount()) % 6;
            p2button = (bomb.GetPortPlateCount() - bomb.GetPortCount() + 6) % 6;
            Log("Button " + p1button + " should be used to select the character.");
        }
        foreach (string[] superArt in supers)
            rnd.ShuffleFisherYates(superArt);
        rnd.ShuffleFisherYates(voiceLines);
        for (int i = 0; i < supers.Length; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                supers1d.Add(supers[i][j]);
            }
        }
        rnd.ShuffleFisherYates(supers1d);
        for (int i = 0; i < 9; i++)
        {
            List<string> temp = new List<string>();
            for (int j = 0; j < 4; j++)
            {
                temp.Add(supers1d[j + (4 * i)]);
            }
            p2supersGrid.Add(temp);
        }
        for (int i = 12; i < 19; i++)
        {
            List<string> temp = new List<string>();
            for (int j = 0; j < 3; j++)
            {
                temp.Add(supers1d[j + (3 * i)]);
            }
            p2supersGrid.Add(temp);
        }
        rnd.ShuffleFisherYates(p2supersGrid);
        StartCoroutine(circleAnim(p1Circle.GetComponent<MeshRenderer>(), p1Anim));
        StartCoroutine(circleAnim(p2Circle.GetComponent<MeshRenderer>(), p2Anim));
        int p1Sound = UnityEngine.Random.Range(0, 5);
        bomb.Set(
            onBombSolved: () => { Play("defused"); },
            onBombExploded: () => { Play("exploded"); }
        );
        directions[0].Set(onInteract: () =>
        {
            Play("move");
            if (!p1charSelected)
            {
                if (Array.IndexOf(roster, p1char) == 17)
                    p1char = roster[2];
                else if (Array.IndexOf(roster, p1char) == 18)
                    p1char = roster[0];
                else if (Array.IndexOf(roster, p1char) == 16)
                    p1char = roster[1];
                else p1char = roster[(Array.IndexOf(roster, p1char) + 3) % 19];
                p1Circle.position = p1char.transform.position;
                p1portrait.material.mainTexture = p1char.portrait;
                p1nameBanner.material.mainTexture = p1char.nameBanner;
            }
            else if (!p1superSelected)
            {
                currentSAp1 = (currentSAp1 + 2) % 3;
                p1superName.text = "" + ((RomanNumeral)currentSAp1) + ": " + p1char.superArtsEN[currentSAp1];
            }
            else if (!p2charSelected)
            {
                if (Array.IndexOf(roster, p2char) == 17)
                    p2char = roster[2];
                else if (Array.IndexOf(roster, p2char) == 18)
                    p2char = roster[0];
                else if (Array.IndexOf(roster, p2char) == 16)
                    p2char = roster[1];
                else p2char = roster[(Array.IndexOf(roster, p2char) + 3) % 19];
                if (p2char.nameEN == p1char.nameEN)
                {
                    Play(lineToAudio[voiceLines[p1Sound]]);
                }
                p2Circle.position = p2char.transform.position;
                p2portrait.material.mainTexture = p2char.portrait;
                p2nameBanner.material.mainTexture = p2char.nameBanner;
            }
            else if (!p2superSelected)
            {
                currentSAp2 = (currentSAp2 + 2) % 3;
                p2superName.text = "" + ((RomanNumeral)currentSAp2) + ": " + p2char.superArtsEN[currentSAp2];
            }
        });
        directions[1].Set(onInteract: () =>
        {
            Play("move");
            if (!p1charSelected)
            {
                p1char = roster[(Array.IndexOf(roster, p1char) + 18) % 19];
                p1Circle.position = p1char.transform.position;
                p1portrait.material.mainTexture = p1char.portrait;
                p1nameBanner.material.mainTexture = p1char.nameBanner;
            }
            else if (p1superSelected && !p2charSelected)
            {
                p2char = roster[(Array.IndexOf(roster, p2char) + 18) % 19];
                if (p2char.nameEN == p1char.nameEN)
                {
                    Play(lineToAudio[voiceLines[p1Sound]]);
                }
                p2Circle.position = p2char.transform.position;
                p2portrait.material.mainTexture = p2char.portrait;
                p2nameBanner.material.mainTexture = p2char.nameBanner;
            }
        });
        directions[2].Set(onInteract: () =>
        {
            Play("move");
            if (!p1charSelected)
            {
                p1char = roster[(Array.IndexOf(roster, p1char) + 1) % 19];
                p1Circle.position = p1char.transform.position;
                p1portrait.material.mainTexture = p1char.portrait;
                p1nameBanner.material.mainTexture = p1char.nameBanner;
            }
            else if (p1superSelected && !p2charSelected)
            {
                p2char = roster[(Array.IndexOf(roster, p2char) + 1) % 19];
                if (p2char.nameEN == p1char.nameEN)
                {
                    Play(lineToAudio[voiceLines[p1Sound]]);
                }
                p2Circle.position = p2char.transform.position;
                p2portrait.material.mainTexture = p2char.portrait;
                p2nameBanner.material.mainTexture = p2char.nameBanner;
            }
        });
        directions[3].Set(onInteract: () =>
        {
            Play("move");
            if (!p1charSelected)
            {
                if (Array.IndexOf(roster, p1char) == 2)
                    p1char = roster[17];
                else if (Array.IndexOf(roster, p1char) == 0)
                    p1char = roster[18];
                else if (Array.IndexOf(roster, p1char) == 1)
                    p1char = roster[16];
                else p1char = roster[(Array.IndexOf(roster, p1char) + 16) % 19];
                p1Circle.position = p1char.transform.position;
                p1portrait.material.mainTexture = p1char.portrait;
                p1nameBanner.material.mainTexture = p1char.nameBanner;
            }
            else if (!p1superSelected)
            {
                currentSAp1 = (currentSAp1 + 1) % 3;
                p1superName.text = "" + ((RomanNumeral)currentSAp1) + ": " + p1char.superArtsEN[currentSAp1];
            }
            else if (!p2charSelected)
            {
                if (Array.IndexOf(roster, p2char) == 2)
                    p2char = roster[17];
                else if (Array.IndexOf(roster, p2char) == 0)
                    p2char = roster[18];
                else if (Array.IndexOf(roster, p2char) == 1)
                    p2char = roster[16];
                else p2char = roster[(Array.IndexOf(roster, p2char) + 16) % 19];
                if (p2char.nameEN == p1char.nameEN)
                {
                    Play(lineToAudio[voiceLines[p1Sound]]);
                }
                p2Circle.position = p2char.transform.position;
                p2portrait.material.mainTexture = p2char.portrait;
                p2nameBanner.material.mainTexture = p2char.nameBanner;
            }
            else if (!p2superSelected)
            {
                currentSAp2 = (currentSAp2 + 1) % 3;
                p2superName.text = "" + ((RomanNumeral)currentSAp2) + ": " + p2char.superArtsEN[currentSAp2];
            }
        });
        foreach (KMSelectable button in buttons)
        {//if i use a for loop, the variable i will be 6 when logging
            button.Set(onInteract: () =>
            {
                Play("select");
                if (!p1charSelected)
                {
                    if (!p1Chars.Contains(p1char.nameEN))
                    {
                        Strike("Tried to select " + p1char.nameEN + " with button " + Array.IndexOf(buttons, button) + ", incorrect character.");
                    }
                    else if (Array.IndexOf(buttons, button) != p1button)
                    {
                        Strike("Tried to select " + p1char.nameEN + " with button " + Array.IndexOf(buttons, button) + ", incorrect button.");
                    }
                    else
                    {
                        p1charSelected = true;
                        p1super.SetActive(true);
                        p1superName.text = "I: " + p1char.superArtsEN[0];
                        Log("Selected " + p1char.nameEN + " for player 1.");
                        if (unicorn)
                        {
                            correctSAp1 = 2;
                        }
                        else if (SNrow == batteriesRow)
                        {
                            correctSAp1 = (p1CharSets[SNrow].Union(p1CharSets[(SNrow + 1) % 5]).Count()) % 3;
                            int charIndex = supers.IndexOf(x => p1char.superArtsEN.Contains(x[0]));
                            string super = supers[charIndex][correctSAp1];
                            correctSAp1 = p1char.superArtsEN.IndexOf(x => x == super);
                        }
                        else
                        {
                            correctSAp1 = (p1CharSets[SNrow].Union(p1CharSets[batteriesRow]).Count()) % 3;
                            int charIndex = supers.IndexOf(x => p1char.superArtsEN.Contains(x[0]));
                            string super = supers[charIndex][correctSAp1];
                            correctSAp1 = p1char.superArtsEN.IndexOf(x => x == super);
                        }
                        Log("The correct Super Art is " + ((RomanNumeral)correctSAp1) + ": " + p1char.superArtsEN[correctSAp1]);
                    }
                }
                else if (!p1superSelected)
                {
                    if (currentSAp1 == correctSAp1)
                    {
                        Play(lineToAudio[voiceLines[p1Sound]]);
                        p1superSelected = true;
                        Log("Correct Super Art selected.");
                        if (unicorn)
                        {
                            Log("Now select Chun-Li with button 4.");
                        }
                        else
                        {
                            p2Chars = solveP2Char(p1char.nameEN, p1button, p1Sound).ToArray();
                        }
                        Log("Button " + p2button + " should be used to select the character.");
                    }
                    else
                    {
                        Strike("Tried to select " + ((RomanNumeral)currentSAp1) + ": " + p1char.superArtsEN[currentSAp1] + ", incorrect.");
                    }
                }
                else if (!p2charSelected)
                {
                    if (!p2Chars.Contains(p2char.nameEN))
                    {
                        Strike("Tried to select " + p2char.nameEN + " with button " + Array.IndexOf(buttons, button) + ", incorrect character.");
                    }
                    else if (Array.IndexOf(buttons, button) != p2button)
                    {
                        Strike("Tried to select " + p2char.nameEN + " with button " + Array.IndexOf(buttons, button) + ", incorrect button.");
                    }
                    else
                    {
                        p2charSelected = true;
                        p2super.SetActive(true);
                        p2superName.text = "I: " + p2char.superArtsEN[0];
                        Log("Selected " + p2char.nameEN + " for player 2 using button " + Array.IndexOf(buttons, button) + ".");
                        if (unicorn)
                        {
                            correctSAp2 = 1;
                        }
                        else
                        {
                            correctSAp2 = solveP2super(p1char.superArtsEN[correctSAp1]);
                        }
                    }
                }
                else if (!p2superSelected)
                {
                    if (currentSAp2 == correctSAp2)
                    {
                        p2superSelected = true;
                        Log("Selected " + p2superName.text + " for player 2's Super Art.");
                        background.material.mainTexture = solvedBG;
                        rosterImage.SetActive(false);
                        p1Circle.gameObject.SetActive(false);
                        p2Circle.gameObject.SetActive(false);
                        Play("solved");
                        Solve("Selected both characters and Super Arts successfully.");
                    }
                    else
                    {
                        Strike("Tried to select " + ((RomanNumeral)currentSAp2) + ": " + p2char.superArtsEN[currentSAp2] + ", incorrect.");
                    }
                }
            });
        }
    }

    private List<string> solveP2Char(string character, int button, int line)
    {
        Log("The spoken line was \"" + voiceLines[line] + "\".");
        Log("Determing options for player 2's character.");
        List<string> possibleChars = new List<string>(characterNames.ToList());
        Dictionary<int, string[]> tierList = new Dictionary<int, string[]>{
            {4, new string[]{"Chun-Li", "Yun", "Makoto", "Dudley"}},
            {3, new string[]{"Akuma", "Ken", "Yang", "Ryu"}},
            {2, new string[]{"Urien", "Oro", "Ibuki", "Alex"}},
            {1, new string[]{"Hugo", "Elena", "Necro", "Q"}},
            {0, new string[]{"Remy", "Sean", "Twelve"}}
        };
        List<string> temp = new List<string>();
        if (bomb.GetOnIndicators().Count() > bomb.GetOffIndicators().Count())
        {
            if (tierList[4].Contains(character))
            {
                temp = tierList[4].ToList();
            }
            else
            {
                int beginning = tierList.Where(x => x.Value.Contains(character)).Select(x => x.Key).First();
                for (int i = beginning + 1; i <= 4; i++)
                {
                    temp.AddRange(tierList[i]);
                }
            }
        }
        else if (bomb.GetOnIndicators().Count() < bomb.GetOffIndicators().Count())
        {
            if (tierList[0].Contains(character))
            {
                temp = tierList[0].ToList();
            }
            else
            {
                int beginning = tierList.Where(x => x.Value.Contains(character)).Select(x => x.Key).First();
                for (int i = beginning - 1; i >= 0; i--)
                {
                    temp.AddRange(tierList[i]);
                }
            }
        }
        else
        {
            int tier = tierList.Where(x => x.Value.Contains(character)).Select(x => x.Key).First();
            temp.AddRange(tierList[tier]);
        }
        possibleChars = possibleChars.Intersect(temp).ToList();
        Log("The first condition leaves the following characters: " + string.Join(", ", possibleChars.ToArray()));
        temp.Clear();
        if (possibleChars.Intersect(p1CharSets[line]).Count() == 0)
        {
            Log("If the second condition were applied, there would be no characters remaining. No changes have been made to the list, and the remaining conditions are ignored.");
            return possibleChars;
        }
        else if (possibleChars.Intersect(p1CharSets[line]).Count() == 1)
        {
            possibleChars = possibleChars.Intersect(p1CharSets[line]).ToList();
            Log("If the second condition were applied, there would be one character remaining: " + possibleChars[0] + ". Use this character for player 2.");
            return possibleChars;
        }
        else
        {
            possibleChars = possibleChars.Intersect(p1CharSets[line]).ToList();
            Log("The second condition leaves the following characters: " + string.Join(", ", possibleChars.ToArray()));
        }
        string[][] columns = new string[][]{
            new string[]{"Akuma", "Urien", "Necro", "Ibuki", "Sean", "Alex"},
            new string[]{"Yun", "Remy", "Q", "Chun-Li", "Makoto", "Twelve", "Yang"},
            new string[]{"Ryu", "Oro", "Dudley", "Elena", "Hugo", "Ken"}
        };
        if (possibleChars.Intersect(columns[button % 3]).Count() == 0)
        {
            Log("If the third condition were applied, there would be no characters remaining. No changes have been made to the list.");
            return possibleChars;
        }
        else
        {
            possibleChars = possibleChars.Intersect(columns[button % 3]).ToList();
            Log("The third condition leaves the following characters: " + string.Join(", ", possibleChars.ToArray()));
        }
        return possibleChars;
    }

    private int solveP2super(string p1super)
    {

        string[][] supersCopy = new string[][]{
            new string[]{"Raishin Mahhaken","Tenshin Senkyuutai","Sei-ei Enbu"},
            new string[]{"Shoryureppa","Shinryuken","Shippu Jinraikyaku"},
            new string[]{"Hyper Bomb","Boomerang Raid","Stun Gun Headbutt"},
            new string[]{"X.N.D.L.","X.F.L.A.T.","X.C.O.P.Y."},
            new string[]{"Gigas Breaker","Megaton Press","Hammer Frenzy"},
            new string[]{"Hadou Burst","Shoryuu Cannon","Hyper Tornado"},
            new string[]{"Seichusen Godanzuki","Abare Tosanami","Tanden Renki"},
            new string[]{"Spinning Beat","Brave Dance","Healing"},
            new string[]{"Kasumi Suzaku","Yoroi Dooshi","Yami Shigure"},
            new string[]{"Kikosho","Houyoku-Sen","Tensei Ranka"},
            new string[]{"Rocket Upper","Rolling Thunder","Corkscrew Blow"},
            new string[]{"Magnetic Storm","Slam Dance","Electric Snake"},
            new string[]{"Critical Combo Attack","Deadly Double Combination","Total Destruction"},
            new string[]{"Kishin Riki","Yagyou Dama","Tengu Stone"},
            new string[]{"Tyrant Slaughter","Temporal Thunder","Aegis Reflector"},
            new string[]{"Light of Justice","Supreme Rising Rage Flash","Blue Nocturne"},
            new string[]{"Shinku Hadoken","Shin Shoryuken","Denjin Hadoken"},
            new string[]{"Messatsu Gouhadou","Messatsu Goushoryu","Messatsu Gourasen"},
            new string[]{"You-hou","Sourai Rengeki","Gen'ei-jin"}
        };
        int cell = p2supersGrid.IndexOf(x => x.Contains(p1super));
        int index = Array.IndexOf(characterNames, p2char.nameEN);
        int[] xCoords = new int[3];
        int[] yCoords = new int[3];
        int SAindex;
        for (int i = 0; i < 3; i++)
        {
            SAindex = p2supersGrid.IndexOf(x => x.Contains(supersCopy[index][i]));
            xCoords[i] = SAindex % 4;
            yCoords[i] = SAindex / 4;
        }
        int[] manhattanDistances = new int[]{
            Math.Abs(xCoords[0]-(cell%4)) + Math.Abs(yCoords[0]-(cell/4)),
            Math.Abs(xCoords[1]-(cell%4)) + Math.Abs(yCoords[1]-(cell/4)),
            Math.Abs(xCoords[2]-(cell%4)) + Math.Abs(yCoords[2]-(cell/4))
        };
        int answer = manhattanDistances.IndexOf(x => x == manhattanDistances.Min());
        Log("The correct Super Art is " + ((RomanNumeral)answer) + ": " + p2char.superArtsEN[answer]);
        return answer;
    }

    private IEnumerator circleAnim(MeshRenderer circle, Texture[] frames)
    {
        while (true)
        {
            circle.material.mainTexture = frames[0];
            yield return new WaitForSeconds(.1f);
            circle.material.mainTexture = frames[1];
            yield return new WaitForSeconds(.1f);
            circle.material.mainTexture = frames[2];
            yield return new WaitForSeconds(.1f);
            circle.material.mainTexture = frames[3];
            yield return new WaitForSeconds(.1f);
        }
    }
}
