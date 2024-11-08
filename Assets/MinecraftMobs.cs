using KModkit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wawa.Modules;
using Wawa.Extensions;

public class MinecraftMobs : ModdedModule
{
    private List<Mob> mobs = new List<Mob>();
    private Mob[] chosenMobs = new Mob[4];

    private enum Ordinal
    {
        FIRST,
        SECOND,
        THIRD,
        FOURTH,
        FIFTH,
        SIXTH,
        SEVENTH
    }
    internal int numberOfMobSoundButtons;
    private int[] mobSoundNumberPossibilities = new int[] { 2, 3, 5, 7 };
    private string[] mobSoundsChosen = new string[7];

    public KMBombInfo bomb;
    public KMRuleSeedable rs;
    public MobTextures mt;
    public MeshRenderer[] quads;
    public KMSelectable[] faceButtons, audioButtons;
    public KMSelectable bruhButton;
    string[] mobList = new string[] { "Allay", "Armadillo", "Axolotl", "Bat", "Bee", "Blaze", "Bogged", "Breeze", "Cat", "Chicken", "Cow", "Creeper", "Dolphin", "Donkey", "Drowned", "Enderman", "Fox", "Frog", "Ghast", "Goat", "Guardian", "Hoglin", "Horse", "Iron Golem", "Llama", "Panda", "Parrot", "Phantom", "Pig", "Piglin", "Pillager", "Polar Bear", "Pufferfish", "Rabbit", "Ravager", "Sheep", "Shulker", "Skeleton", "Slime", "Sniffer", "Snow Golem", "Spider", "Squid", "Strider", "Vex", "Villager", "Warden", "Witch", "Wither Skeleton", "Wolf", "Zoglin", "Zombie", "Zombie Villager", "Zombified Piglin" };
    private string[] buttonRuleTemplates = new string[]{
        "FACE ### AAA",
        "FACE ### BBB",
        "FACE ### TTT",
        "FACE MMM AAA",
        "FACE MMM YYY",
        "FACE MMM NNN",
        "AUDIO !!! BBB",
        "AUDIO !!! TTT",
        "AUDIO !!! BRUH",
    };
    private string[] transformations = new string[] { "MIRROR_Y", "MIRROR_X", "CW", "CCW", "180", "REVERSE", "SWAP_EVEN", "SWAP_ODD" };
    private int[][] numberCombinations = new int[][]{
        new int[]{},
        new int[]{0, 1, 2, 3},
        new int[]{0, 1, 3, 2},
        new int[]{0, 2, 1, 3},
        new int[]{0, 2, 3, 1},
        new int[]{0, 3, 1, 2},
        new int[]{0, 3, 2, 1},
        new int[]{1, 0, 2, 3},
        new int[]{1, 0, 3, 2},
        new int[]{1, 2, 0, 3},
        new int[]{1, 2, 3, 0},
        new int[]{1, 3, 0, 2},
        new int[]{1, 3, 2, 0},
        new int[]{2, 0, 1, 3},
        new int[]{2, 0, 3, 1},
        new int[]{2, 1, 0, 3},
        new int[]{2, 1, 3, 0},
        new int[]{2, 3, 0, 1},
        new int[]{2, 3, 1, 0},
        new int[]{3, 0, 1, 2},
        new int[]{3, 0, 2, 1},
        new int[]{3, 1, 0, 2},
        new int[]{3, 1, 2, 0},
        new int[]{3, 2, 0, 1},
        new int[]{3, 2, 1, 0}
    };
    private string[] operators = new string[] { "AND", "OR", "XOR", "NAND", "NOR", "XNOR" };
    private McMArrow.ArrowColor[] colorsWithNumber = new McMArrow.ArrowColor[]{
        McMArrow.ArrowColor.YELLOW,
        McMArrow.ArrowColor.GREEN,
        McMArrow.ArrowColor.CYAN,
        McMArrow.ArrowColor.MAGENTA,
        McMArrow.ArrowColor.GRAY,
        McMArrow.ArrowColor.BROWN,
        McMArrow.ArrowColor.GOLD
    };
    private Dictionary<string, int[][]>[] conditionsAndResults = new Dictionary<string, int[][]>[]{
        new Dictionary<string, int[][]>(),
        new Dictionary<string, int[][]>(),
        new Dictionary<string, int[][]>(),
        new Dictionary<string, int[][]>()
    };
    private char[] portLetters = new char[] { 'D', 'P', 'S', '2', 'R', 'J' };

    private string replaceOnce(string text, string search, string replace)
    {
        int pos = text.IndexOf(search);
        if (pos < 0)
        {
            return text;
        }
        return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
    }

    private List<string> conditions = new List<string>();

    private Dictionary<int, McMArrow[]> cells = new Dictionary<int, McMArrow[]>();

    private List<McMArrow> arrows = new List<McMArrow>();

    private Dictionary<string, string> transformationsAndResults = new Dictionary<string, string>();

    private int[] towards = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 6, 7, 7, 8, 10, 11, 12, 13, 14, 10, 11, 13, 14, 15, 16, 17, 18, 19, 16, 17, 18, 19, 20, 17, 22, 19, 24, 21, 22, 23, 24 };

    private int pressedSoFar = 0;

    private int[][] pressBruh = new int[][]{
        new int[]{1,2},
        new int[]{1,3},
        new int[]{1,4},
        new int[]{1,5},
        new int[]{1,6},
        new int[]{2,3},
        new int[]{2,4},
        new int[]{2,5},
        new int[]{2,6},
        new int[]{3,4},
        new int[]{3,5},
        new int[]{3,6},
        new int[]{4,5},
        new int[]{4,6},
        new int[]{5,6}
    };

    private bool bruhPressedOnce = false;
    private bool bruhPressedTwice = false;

    private int navigationNumber = 0;

    private int[] finalSequenceNoBruh;

    private McMArrow.ArrowDirection[] directions = new McMArrow.ArrowDirection[]{
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.LEFT,
        McMArrow.ArrowDirection.LEFT,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.LEFT,
        McMArrow.ArrowDirection.LEFT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.UP,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.UP,
        McMArrow.ArrowDirection.DOWN,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT,
        McMArrow.ArrowDirection.RIGHT
    };

    internal int[] buttonOrder;

    private int[] prioritySequence;

    internal int[] finalSequence;

    private List<int>[] placements = new List<int>[]{
        new List<int>(),
        new List<int>(),
        new List<int>(),
        new List<int>(),
        new List<int>(),
        new List<int>(),
        new List<int>()
    };

    public void Start()
    {

        var rnd = rs.GetRNG();
        int firstNumber;
        int secondNumber;
        string text;
        for (int i = 0; i < 20; i++)
        {
            firstNumber = rnd.Next(0, buttonRuleTemplates.Length);
            do
            {
                secondNumber = rnd.Next(0, buttonRuleTemplates.Length);
            } while (secondNumber == firstNumber);
            text = buttonRuleTemplates[firstNumber];
            if (rnd.Next(0, 2) == 0)
            {
                text += " " + operators[rnd.Next(0, operators.Length)] + " " + buttonRuleTemplates[secondNumber];
            }
            while (text.Contains("###"))
            {
                text = replaceOnce(text, "###", rnd.Next(0, 5).ToString());
            }
            while (text.Contains("!!!"))
            {
                text = replaceOnce(text, "!!!", rnd.Next(1, 8).ToString());
            }
            while (text.Contains("AAA"))
            {
                text = replaceOnce(text, "AAA", ((Mob.View)rnd.Next(0, 3)).ToString());
            }
            while (text.Contains("BBB"))
            {
                text = replaceOnce(text, "BBB", ((Mob.Behavior)rnd.Next(0, 3)).ToString());
            }
            while (text.Contains("MMM"))
            {
                text = replaceOnce(text, "MMM", mobList[rnd.Next(0, mobList.Length)].Replace(" ", "_"));
            }
            while (text.Contains("TTT"))
            {
                text = replaceOnce(text, "TTT", ((Mob.Type)rnd.Next(0, 6)).ToString());
            }
            conditions.Add(text);
        }

        numberCombinations = rnd.ShuffleFisherYates(numberCombinations);
        List<int[]> temp = new List<int[]>();
        temp.Add(new int[] { });
        for (int i = 0; i < numberCombinations.Length; i++)
        {
            temp.Add(numberCombinations[i]);
        }
        numberCombinations = temp.ToArray();

        arrows.Add(new McMArrow(McMArrow.ArrowColor.ORANGE, McMArrow.ArrowColor.RED, ' ', -1, 1, McMArrow.ArrowDirection.RIGHT));
        McMArrow.ArrowColor fill, stroke;
        int number;
        char port;
        for (int i = 1; i < 40; i++)
        {
            if (i == 4)
            {
                arrows.Add(new McMArrow(McMArrow.ArrowColor.ORANGE, McMArrow.ArrowColor.ORANGE, ' ', -1, 5, McMArrow.ArrowDirection.DOWN));
                continue;
            }
            fill = (McMArrow.ArrowColor)rnd.Next(0, 13);
            stroke = (McMArrow.ArrowColor)rnd.Next(0, 13);
            if (colorsWithNumber.Contains(stroke))
            {
                number = rnd.Next(0, 10);
            }
            else
            {
                number = -1;
            }
            if (fill == McMArrow.ArrowColor.RED)
            {
                port = portLetters[rnd.Next(0, portLetters.Length)];
            }
            else
            {
                port = ' ';
            }
            arrows.Add(new McMArrow(fill, stroke, port, number, towards[i], directions[i]));

        }

        int firstNumber1 = -1;
        int secondNumber1 = -1;

        int[] result;
        int[][] resultBoth = new int[2][];

        transformations = rnd.ShuffleFisherYates(transformations);
        for (int i = 3; i >= 0; i--)
        {
            transformationsAndResults.Add(conditions[((i + 1) * 5) - 1], transformations[i * 2] + "\n" + transformations[(i * 2) + 1]);
            conditions.RemoveAt(((i + 1) * 5) - 1);
        }
        transformationsAndResults = transformationsAndResults.Reverse().ToDictionary(x => x.Key, x => x.Value);
        for (int i = 0; i < 32; i++)
        {
            firstNumber1 = rnd.Next(1, 8) - 1;
            if (rnd.Next(0, 2) == 1)
            {
                do
                {
                    secondNumber1 = rnd.Next(1, 8) - 1;
                } while (secondNumber1 == firstNumber1);
                result = new int[] { firstNumber1, secondNumber1 };
            }
            else
            {
                result = new int[] { firstNumber1 };
            }
            resultBoth[i % 2] = result.Clone() as int[];
            conditionsAndResults[i / 8][conditions[i / 2]] = resultBoth.Clone() as int[][];
        }

        Generate();

        foreach (KMSelectable button in audioButtons)
        {
            button.Set(
                onInteract: () =>
                {
                    button.AddInteractionPunch(.25f);
                    if (!Status.IsSolved)
                    {
                        Play(mobSoundsChosen[Array.IndexOf(audioButtons, button)]);
                    }
                }
            );
        }

        foreach (KMSelectable button in faceButtons)
        {
            button.Set(
                onInteract: () =>
                {
                    button.AddInteractionPunch(.5f);
                    Play(Sound.ButtonPress);
                    if (!Status.IsSolved)
                    {
                        if (finalSequenceNoBruh[pressedSoFar] == buttonOrder[Array.IndexOf(faceButtons, button)] && ((pressBruh[navigationNumber][0] <= pressedSoFar) == bruhPressedOnce) && ((pressBruh[navigationNumber][1] <= pressedSoFar) == bruhPressedTwice))
                        {
                            Log("Correctly pressed button " + (buttonOrder[Array.IndexOf(faceButtons, button)] + 1) + ".");
                            pressedSoFar++;
                            if (pressedSoFar == 7)
                            {
                                Solve("Correctly pressed all buttons!");
                            }
                        }
                        else
                        {
                            Strike("Incorrectly pressed button " + (buttonOrder[Array.IndexOf(faceButtons, button)] + 1) + ", regenerating.");
                            Generate();
                        }
                    }
                }
            );
        }

        bruhButton.Set(
            onInteract: () =>
            {
                bruhButton.AddInteractionPunch(.5f);
                Play(Sound.ButtonPress);
                if (!Status.IsSolved)
                {
                    if (finalSequenceNoBruh[pressedSoFar] == 5)
                    {
                        Log("Correctly pressed the Bruh button as part of the sequence.");
                    }
                    else if ((Math.Floor(bomb.GetTime()) % 60) % numberOfMobSoundButtons == 0 && ((pressBruh[navigationNumber][0] == pressedSoFar && !bruhPressedOnce) || (pressBruh[navigationNumber][1] == pressedSoFar && !bruhPressedTwice)))
                    {
                        Log("Correctly pressed the Bruh button at the right timing.");
                        if (pressBruh[navigationNumber][0] == pressedSoFar)
                        {
                            bruhPressedOnce = true;
                        }
                        if (pressBruh[navigationNumber][1] == pressedSoFar)
                        {
                            bruhPressedTwice = true;
                        }
                    }
                    else
                    {
                        Strike("Incorrectly pressed the Bruh button, regenerating.");
                        Generate();
                    }
                }
            }
        );
    }

    void Generate()
    {
        pressedSoFar = 0;
        bruhPressedOnce = false;
        bruhPressedTwice = false;
        navigationNumber = 0;
        mobs.Clear();
        numberOfMobSoundButtons = mobSoundNumberPossibilities.PickRandom();
        for (int i = 0; i < mobList.Length; i++)
        {
            mobs.Add(new Mob(mobList[i], mt.texturesI[i], mt.texturesF[i], mt.texturesS[i]));
        }

        for (int i = 0; i < 4; i++)
        {
            chosenMobs[i] = mobs.PickRandom();
            quads[i].material = chosenMobs[i].views[(int)chosenMobs[i].view];
            Log("The " + ((Ordinal)i).ToString().ToLower() + " face button shows a(n) " + chosenMobs[i].name + " as " + chosenMobs[i].view.ToString().ToLower().Replace('_', ' ') + ".");
        }

        for (int i = 0; i < 7; i++)
        {
            if (i >= numberOfMobSoundButtons)
            {
                mobSoundsChosen[i] = mobList.PickRandom();
            }
            else
            {
                mobSoundsChosen[i] = "Bruh";
            }
        }
        mobSoundsChosen = mobSoundsChosen.Shuffle();
        Log("The mob sounds are as follows: " + string.Join(", ", mobSoundsChosen));
        mobSoundsChosen = mobSoundsChosen.Select(x => x.Replace(" ", "")).ToArray();
        buttonOrder = Navigate(0);
        Log("The buttons are in the order of " + string.Join(", ", buttonOrder.Select(x => (x + 1).ToString()).ToArray()) + ".");
        for (int i = 0; i < placements.Length; i++)
        {
            placements[i].Clear();
        }

        for (int i = 0; i < 4; i++)
        {
            foreach (KeyValuePair<string, int[][]> kvp in conditionsAndResults[i])
            {
                int[] pl = EvaluateCondition(kvp.Key, kvp.Value);
                foreach (int placement in pl)
                {
                    placements[placement].Add(i);
                }
            }
        }

        placements = placements.Select(x => x.Distinct().ToList()).ToArray();

        Log("The final sequence before priority is " + string.Join("; ", placements.Select(x => string.Join(" ", x.Select(y => (y + 1).ToString()).ToArray())).ToArray()) + ".");
        prioritySequence = Transformations();
        Log("The priority sequence is " + string.Join(", ", prioritySequence.Select(x => (x + 1).ToString()).ToArray()) + ".");
        finalSequence = Priority();
        finalSequenceNoBruh = finalSequence.Clone() as int[];
        List<int> finalSequenceList = finalSequence.ToList();
        finalSequenceList.Insert(pressBruh[navigationNumber][1], 5);
        finalSequenceList.Insert(pressBruh[navigationNumber][0], 5);
        finalSequence = finalSequenceList.ToArray();
        Log("The true final sequence is " + string.Join(", ", finalSequence.Select(x => (x + 1).ToString()).ToArray()) + " (6 represents the Bruh button).");
    }


    private int[] Navigate(int position)
    {
        McMArrow[] arrowsAway = arrows.Where(x => x.awayFrom == position && CheckCondition(x)).ToArray();
        if (arrowsAway.Length == 1)
        {
            navigationNumber++;
            return Navigate(arrowsAway[0].pointingTowards);
        }
        else
        {
            return numberCombinations[position];
        }
    }

    private int[] Priority()
    {
        List<int> final = new List<int>();
        foreach (List<int> placement in placements)
        {
            for (int i = 0; i < 4; i++)
            {
                if (placement.Contains(prioritySequence[i]))
                {
                    final.Add(prioritySequence[i]);
                    break;
                }
                if (i == 3)
                {
                    final.Add(5);
                }
            }
        }
        int[] occurrences = new int[4];
        for (int j = 0; j < 4; j++)
        {
            occurrences[j] = final.Count(x => x == j);
        }
        for (int i = 0; i < 4; i++)
        {
            if (!final.Contains(i))
            {
                final[final.IndexOf(occurrences.IndexOf(x => x == occurrences.Max()))] = i;
            }
        }
        return final.ToArray();
    }


    private readonly int[] primes = new int[] { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97 };

    private int[] Transformations()
    {
        int[] sequence = buttonOrder;
        int[] result;
        string transformation;
        foreach (KeyValuePair<string, string> kvp in transformationsAndResults)
        {
            result = EvaluateCondition(kvp.Key, new int[][] { new int[] { 0 }, new int[] { 1 } });
            transformation = kvp.Value.Split('\n')[result[0]];
            switch (transformation)
            {
                case "MIRROR_Y":
                    sequence = new int[] { sequence[1], sequence[0], sequence[3], sequence[2] };
                    break;
                case "MIRROR_X":
                    sequence = new int[] { sequence[2], sequence[3], sequence[0], sequence[1] };
                    break;
                case "CW":
                    sequence = new int[] { sequence[2], sequence[0], sequence[3], sequence[1] };
                    break;
                case "CCW":
                    sequence = new int[] { sequence[1], sequence[3], sequence[0], sequence[2] };
                    break;
                case "180":
                    sequence = new int[] { sequence[3], sequence[2], sequence[1], sequence[0] };
                    break;
                case "REVERSE":
                    sequence = new int[] { sequence[3], sequence[2], sequence[1], sequence[0] };
                    break;
                case "SWAP_EVEN":
                    sequence = new int[] { sequence[0], sequence[3], sequence[2], sequence[1] };
                    break;
                case "SWAP_ODD":
                    sequence = new int[] { sequence[2], sequence[1], sequence[0], sequence[3] };
                    break;
            }
        }
        return sequence;
    }

    private bool CheckCondition(McMArrow arrow)
    {
        int fillNumber = -1;
        switch (arrow.fill)
        {
            case McMArrow.ArrowColor.RED:
                fillNumber = bomb.GetPortCount(arrow.port);
                break;
            case McMArrow.ArrowColor.ORANGE:
                fillNumber = chosenMobs.Count(x => x.behavior == Mob.Behavior.HOSTILE) + mobSoundsChosen.Count(x => mobs.Where(y => y.name == x).Any(y => y.behavior == Mob.Behavior.HOSTILE));
                break;
            case McMArrow.ArrowColor.YELLOW:
                fillNumber = chosenMobs.Count(x => x.behavior == Mob.Behavior.NEUTRAL) + mobSoundsChosen.Count(x => mobs.Where(y => y.name == x).Any(y => y.behavior == Mob.Behavior.NEUTRAL));
                break;
            case McMArrow.ArrowColor.GREEN:
                fillNumber = chosenMobs.Count(x => x.behavior == Mob.Behavior.PASSIVE) + mobSoundsChosen.Count(x => mobs.Where(y => y.name == x).Any(y => y.behavior == Mob.Behavior.PASSIVE));
                break;
            case McMArrow.ArrowColor.CYAN:
                fillNumber = 7 - numberOfMobSoundButtons;
                break;
            case McMArrow.ArrowColor.BLUE:
                fillNumber = bomb.GetOnIndicators().Count();
                break;
            case McMArrow.ArrowColor.PURPLE:
                fillNumber = bomb.GetBatteryHolderCount();
                break;
            case McMArrow.ArrowColor.MAGENTA:
                fillNumber = bomb.GetBatteryCount();
                break;
            case McMArrow.ArrowColor.BLACK:
                fillNumber = bomb.GetOffIndicators().Count();
                break;
            case McMArrow.ArrowColor.WHITE:
                fillNumber = bomb.GetSerialNumberNumbers().Last();
                break;
            case McMArrow.ArrowColor.GRAY:
                fillNumber = bomb.GetModuleNames().Count - bomb.GetSolvableModuleNames().Count;
                break;
            case McMArrow.ArrowColor.BROWN:
                fillNumber = bomb.GetSolvableModuleNames().Count;
                break;
            case McMArrow.ArrowColor.GOLD:
                fillNumber = bomb.GetModuleNames().Count;
                break;
        }
        switch (arrow.stroke)
        {
            case McMArrow.ArrowColor.RED:
                return fillNumber >= 0;
            case McMArrow.ArrowColor.ORANGE:
                return fillNumber == 0;
            case McMArrow.ArrowColor.YELLOW:
                return fillNumber != arrow.count;
            case McMArrow.ArrowColor.GREEN:
                return fillNumber == arrow.count;
            case McMArrow.ArrowColor.CYAN:
                return fillNumber % 4 == 0;
            case McMArrow.ArrowColor.BLUE:
                return fillNumber % 2 == 1;
            case McMArrow.ArrowColor.PURPLE:
                return !primes.Contains(fillNumber);
            case McMArrow.ArrowColor.MAGENTA:
                return fillNumber >= arrow.count;
            case McMArrow.ArrowColor.BLACK:
                return fillNumber % 2 == 0;
            case McMArrow.ArrowColor.WHITE:
                return primes.Contains(fillNumber);
            case McMArrow.ArrowColor.GRAY:
                return fillNumber <= arrow.count;
            case McMArrow.ArrowColor.BROWN:
                return fillNumber > arrow.count;
            case McMArrow.ArrowColor.GOLD:
                return fillNumber < arrow.count;
        }
        return false;
    }

    private int[] EvaluateCondition(string condition, int[][] outcomes)
    {
        bool result0;
        string[] parts = condition.Split(' ');
        switch (parts[0])
        {
            case "FACE":
                int number;
                if (int.TryParse(parts[1], out number))
                {
                    switch (parts[2])
                    {
                        case "ISOMETRIC":
                            result0 = chosenMobs.Count(x => x.view == Mob.View.ISOMETRIC) >= number;
                            break;
                        case "FACE":
                            result0 = chosenMobs.Count(x => x.view == Mob.View.FACE) >= number;
                            break;
                        case "SPAWN_EGG":
                            result0 = chosenMobs.Count(x => x.view == Mob.View.SPAWN_EGG) >= number;
                            break;
                        case "PASSIVE":
                            result0 = chosenMobs.Count(x => x.behavior == Mob.Behavior.PASSIVE) >= number;
                            break;
                        case "NEUTRAL":
                            result0 = chosenMobs.Count(x => x.behavior == Mob.Behavior.NEUTRAL) >= number;
                            break;
                        case "HOSTILE":
                            result0 = chosenMobs.Count(x => x.behavior == Mob.Behavior.HOSTILE) >= number;
                            break;
                        case "ANIMAL":
                            result0 = chosenMobs.Count(x => x.type == Mob.Type.ANIMAL) >= number;
                            break;
                        case "UNDEAD":
                            result0 = chosenMobs.Count(x => x.type == Mob.Type.UNDEAD) >= number;
                            break;
                        case "WATER_BASED":
                            result0 = chosenMobs.Count(x => x.type == Mob.Type.WATER_BASED) >= number;
                            break;
                        case "NETHER":
                            result0 = chosenMobs.Count(x => x.type == Mob.Type.NETHER) >= number;
                            break;
                        case "ARTHROPOD":
                            result0 = chosenMobs.Count(x => x.type == Mob.Type.ARTHROPOD) >= number;
                            break;
                        default:
                            result0 = chosenMobs.Count(x => x.type == Mob.Type.ILLAGER) >= number;
                            break;
                    }
                }
                else
                {
                    switch (parts[2])
                    {
                        case "ISOMETRIC":
                            result0 = chosenMobs.Any(x => x.view == Mob.View.ISOMETRIC && x.name == parts[1].Replace('_', ' '));
                            break;
                        case "FACE":
                            result0 = chosenMobs.Any(x => x.view == Mob.View.FACE && x.name == parts[1].Replace('_', ' '));
                            break;
                        case "SPAWN_EGG":
                            result0 = chosenMobs.Any(x => x.view == Mob.View.SPAWN_EGG && x.name == parts[1].Replace('_', ' '));
                            break;
                        case "YYY":
                            result0 = chosenMobs.Any(x => x.name == parts[1].Replace('_', ' '));
                            break;
                        default:
                            result0 = !chosenMobs.Any(x => x.name == parts[1].Replace('_', ' '));
                            break;
                    }
                }
                break;
            default:
                int number1 = int.Parse(parts[1]) - 1;
                if (parts[2] == "BRUH")
                {
                    result0 = mobSoundsChosen[number1] == "Bruh";
                    break;
                }
                if (mobs.IndexOf(y => y.name == mobSoundsChosen[number1]) < 0)
                {
                    result0 = false;
                    break;
                }
                switch (parts[2])
                {
                    case "PASSIVE":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].behavior == Mob.Behavior.PASSIVE;
                        break;
                    case "NEUTRAL":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].behavior == Mob.Behavior.NEUTRAL;
                        break;
                    case "HOSTILE":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].behavior == Mob.Behavior.HOSTILE;
                        break;
                    case "ANIMAL":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.ANIMAL;
                        break;
                    case "UNDEAD":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.UNDEAD;
                        break;
                    case "WATER_BASED":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.WATER_BASED;
                        break;
                    case "NETHER":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.NETHER;
                        break;
                    case "ARTHROPOD":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.ARTHROPOD;
                        break;
                    case "ILLAGER":
                        result0 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.ILLAGER;
                        break;
                    default:
                        result0 = mobSoundsChosen[number1] == "Bruh";
                        break;
                }
                break;
        }
        if (parts.Length <= 3)
        {
            return outcomes[result0 ? 0 : 1];
        }
        else
        {
            bool result1;
            switch (parts[4])
            {
                case "FACE":
                    int number;
                    if (int.TryParse(parts[5], out number))
                    {
                        switch (parts[6])
                        {
                            case "ISOMETRIC":
                                result1 = chosenMobs.Count(x => x.view == Mob.View.ISOMETRIC) >= number;
                                break;
                            case "FACE":
                                result1 = chosenMobs.Count(x => x.view == Mob.View.FACE) >= number;
                                break;
                            case "SPAWN_EGG":
                                result1 = chosenMobs.Count(x => x.view == Mob.View.SPAWN_EGG) >= number;
                                break;
                            case "PASSIVE":
                                result1 = chosenMobs.Count(x => x.behavior == Mob.Behavior.PASSIVE) >= number;
                                break;
                            case "NEUTRAL":
                                result1 = chosenMobs.Count(x => x.behavior == Mob.Behavior.NEUTRAL) >= number;
                                break;
                            case "HOSTILE":
                                result1 = chosenMobs.Count(x => x.behavior == Mob.Behavior.HOSTILE) >= number;
                                break;
                            case "ANIMAL":
                                result1 = chosenMobs.Count(x => x.type == Mob.Type.ANIMAL) >= number;
                                break;
                            case "UNDEAD":
                                result1 = chosenMobs.Count(x => x.type == Mob.Type.UNDEAD) >= number;
                                break;
                            case "WATER_BASED":
                                result1 = chosenMobs.Count(x => x.type == Mob.Type.WATER_BASED) >= number;
                                break;
                            case "NETHER":
                                result1 = chosenMobs.Count(x => x.type == Mob.Type.NETHER) >= number;
                                break;
                            case "ARTHROPOD":
                                result1 = chosenMobs.Count(x => x.type == Mob.Type.ARTHROPOD) >= number;
                                break;
                            default:
                                result1 = chosenMobs.Count(x => x.type == Mob.Type.ILLAGER) >= number;
                                break;
                        }
                    }
                    else
                    {
                        switch (parts[6])
                        {
                            case "ISOMETRIC":
                                result1 = chosenMobs.Any(x => x.view == Mob.View.ISOMETRIC && x.name == parts[1].Replace('_', ' '));
                                break;
                            case "FACE":
                                result1 = chosenMobs.Any(x => x.view == Mob.View.FACE && x.name == parts[1].Replace('_', ' '));
                                break;
                            case "SPAWN_EGG":
                                result1 = chosenMobs.Any(x => x.view == Mob.View.SPAWN_EGG && x.name == parts[1].Replace('_', ' '));
                                break;
                            case "YYY":
                                result1 = chosenMobs.Any(x => x.name == parts[1].Replace('_', ' '));
                                break;
                            default:
                                result1 = !chosenMobs.Any(x => x.name == parts[1].Replace('_', ' '));
                                break;
                        }
                    }
                    break;
                default:
                    int number1 = int.Parse(parts[5]) - 1;
                    if (parts[6] == "BRUH")
                    {
                        result1 = mobSoundsChosen[number1] == "Bruh";
                        break;
                    }
                    if (mobs.IndexOf(y => y.name == mobSoundsChosen[number1]) < 0)
                    {
                        result1 = false;
                        break;
                    }
                    switch (parts[6])
                    {
                        case "PASSIVE":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].behavior == Mob.Behavior.PASSIVE;
                            break;
                        case "NEUTRAL":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].behavior == Mob.Behavior.NEUTRAL;
                            break;
                        case "HOSTILE":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].behavior == Mob.Behavior.HOSTILE;
                            break;
                        case "ANIMAL":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.ANIMAL;
                            break;
                        case "UNDEAD":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.UNDEAD;
                            break;
                        case "WATER_BASED":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.WATER_BASED;
                            break;
                        case "NETHER":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.NETHER;
                            break;
                        case "ARTHROPOD":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.ARTHROPOD;
                            break;
                        case "ILLAGER":
                            result1 = mobs[mobs.IndexOf(y => y.name == mobSoundsChosen[number1])].type == Mob.Type.ILLAGER;
                            break;
                        default:
                            result1 = mobSoundsChosen[number1] == "Bruh";
                            break;
                    }
                    break;
            }
            bool final;
            switch (parts[3])
            {
                case "AND":
                    final = result0 && result1;
                    break;
                case "OR":
                    final = result0 || result1;
                    break;
                case "XOR":
                    final = result0 != result1;
                    break;
                case "NAND":
                    final = !result0 || !result1;
                    break;
                case "NOR":
                    final = !result0 && !result1;
                    break;
                default:
                    final = result0 == result1;
                    break;
            }
            return outcomes[final ? 0 : 1];
        }
    }
}
