using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wawa.Modules;
using wawa.Extensions;

public class BroSays : ModdedModule
{
    public Material backgroundSolved;
    public MeshRenderer background;
    public Material[] colorsDark;
    public Material[] colorsLight;
    public KMSelectable[] buttons;
    public TextMesh leftText, rightText;
    internal enum BroSaysColor
    {
        RED,
        BLUE,
        YELLOW,
        GREEN
    }
    private List<BroSaysColor> flashingSequence = new List<BroSaysColor>();
    internal List<BroSaysColor> submitSequence = new List<BroSaysColor>();
    private string[] colors = new string[] { "red", "blue", "yellow", "green" };
    private string[] positions = new string[] { "left", "top", "right", "bottom" };

    private readonly string leftTemplate = "yeah so the expert told me\nto press ___-";

    private string[] rightLines = new string[]{
        "bro pressed the\n___ button",
        "___pilled\npressmaxxer",
        "i went to pressing\n___town and everyone\nknew you",
        "in the factory. stra\night up pressing it etc etc\n my ___",
        "not beating the\n___ presser allegations",
        "erm what the sigma\nerm what the sigma\n___. erm what the sigma",
        "press it ___ style"
    };

    private bool playAudio = false;

    private string leftSay, rightSay;

    private string leftWord, rightWord;

    private BroSaysColor flashing;

    internal List<BroSaysColor> submitted = new List<BroSaysColor>();

    private string[] leftAndRight;

    public void Start()
    {
        flashing = (BroSaysColor)UnityEngine.Random.Range(0, 4);
        leftAndRight = NewStage(flashing).Split(' ');
        leftWord = leftAndRight[0];
        rightWord = leftAndRight[1];
        submitSequence.Add(Result(leftWord, rightWord, flashing));
        StartCoroutine(Flash(flashingSequence));
        Log("The correct button for this stage is the " + ColorToString(submitSequence.Last()) + " button.");
        foreach (KMSelectable button in buttons)
        {
            button.Set(onInteract: () =>
            {
                button.AddInteractionPunch(.5f);
                StopAllCoroutines();
                for (int i = 0; i < 4; i++) {
                    buttons[i].GetComponent<MeshRenderer>().material = colorsDark[i];
                }
                if (Status.IsSolved)
                {
                    return;
                }
                playAudio = true;
                StartCoroutine(FlashOnce((BroSaysColor)Array.IndexOf(buttons, button)));
                Log("Pressed the " + ColorToString((BroSaysColor)Array.IndexOf(buttons, button)) + " button.");
                submitted.Add((BroSaysColor)Array.IndexOf(buttons, button));
                if (submitSequence.Take(submitted.Count).SequenceEqual(submitted))
                {
                    if (submitSequence.Count == submitted.Count)
                    {
                        if (submitted.Count == 4)
                        {
                            Solve("All buttons pressed successfully!");
                            for (int i = 0; i < 4; i++)
                            {
                                buttons[i].GetComponent<MeshRenderer>().material = colorsDark[i];
                            }
                            background.material = backgroundSolved;
                            leftText.text = "";
                            rightText.text = "bro solved the\nmodule";
                        }
                        else
                        {
                            submitted.Clear();
                            flashing = (BroSaysColor)UnityEngine.Random.Range(0, 4);
                            leftAndRight = NewStage(flashing).Split(' ');
                            leftWord = leftAndRight[0];
                            rightWord = leftAndRight[1];
                            submitSequence.Add(Result(leftWord, rightWord, flashing));
                            StartCoroutine(Flash(flashingSequence));
                            Log("The correct button for this stage is the " + ColorToString(submitSequence.Last()) + " button.");
                        }
                    }
                }
                else
                {
                    Strike("Incorrect button pressed, must start over.");
                    submitted.Clear();
                    StartCoroutine(Flash(flashingSequence));
                }
            });
        }
    }

    private string NewStage(BroSaysColor color)
    {
        flashingSequence.Add(color);
        string left, right;
        int combination = UnityEngine.Random.Range(0, 4);
        switch (combination)
        {
            case 0:
                left = colors.PickRandom();
                right = colors.PickRandom();
                break;
            case 1:
                left = colors.PickRandom();
                right = positions.PickRandom();
                break;
            case 2:
                left = positions.PickRandom();
                right = colors.PickRandom();
                break;
            default:
                left = positions.PickRandom();
                right = positions.PickRandom();
                break;
        }
        leftSay = leftTemplate;
        rightSay = rightLines[UnityEngine.Random.Range(0, rightLines.Length)];
        leftSay = leftSay.Replace("___", left);
        rightSay = rightSay.Replace("___", right);
        leftText.text = leftSay;
        rightText.text = rightSay;
        Log("The first person is referring to the " + left + " button, and the second to the " + right + " button. The " + ColorToString(color) + " button is flashing.");
        return left + " " + right;
    }

    private string ColorToString(BroSaysColor color)
    {
        return color.ToString().ToLower();
    }

    private BroSaysColor StringToColor(string word)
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

    private BroSaysColor Result(string first, string second, BroSaysColor flash)
    {
        BroSaysColor firstColor = StringToColor(first);
        BroSaysColor secondColor = StringToColor(second);
        bool firstIsColor = colors.Contains(first);
        bool secondIsColor = colors.Contains(second);
        bool firstIsPosition = positions.Contains(first);
        bool secondIsPosition = positions.Contains(second);

        if (firstColor == secondColor && secondColor == flash)
        {
            Log("Both people are referring to the same button, and it's flashing.");
            if (firstIsColor && secondIsColor)
            {
                Log("Both of them are referring to a color, so this stage's button is the flashing one.");
                return flash;
            }
            else if (firstIsColor && secondIsPosition)
            {
                Log("The first person is referring to a color and the second to a position, so this stage's button is one position clockwise of the flashing one.");
                return rotate(flash, 1);
            }
            else if (firstIsPosition && secondIsColor)
            {
                Log("The first person is referring to a position and the second to a color, so this stage's button is opposite of the flashing one.");
                return rotate(flash, 2);
            }
            else
            {
                Log("Both of them are referring to a position, so this stage's button is one position counterclockwise of the flashing one.");
                return rotate(flash, 3);
            }
        }
        else if (firstColor == secondColor && firstColor != flash)
        {
            Log("Both people are referring to the same button, but a different one is flashing.");
            if (firstIsColor && secondIsColor)
            {
                Log("Both of them are referring to a color, so this stage's button is the flashing one.");
                return flash;
            }
            else if (firstIsColor && secondIsPosition)
            {
                Log("The first person is referring to a color and the second to a position, so this stage's button is opposite of the one referred to.");
                return rotate(firstColor, 2);
            }
            else if (firstIsPosition && secondIsColor)
            {
                Log("The first person is referring to a position and the second to a color, so this stage's button is opposite of the flashing one.");
                return rotate(flash, 2);
            }
            else
            {
                Log("Both of them are referring to a position, so this stage's button is the one referred to by both.");
                return firstColor;
            }
        }
        else if (firstColor != secondColor && (firstColor == flash || secondColor == flash))
        {
            if (firstColor == flash && secondIsColor)
            {
                Log("Both people are referring to different buttons, and the first person's button is flashing.");
                Log("The second person is referring to a color, so this stage's button is the first person's.");
                return firstColor;
            }
            else if (firstColor == flash && secondIsPosition)
            {
                Log("Both people are referring to different buttons, and the first person's button is flashing.");
                Log("The second person is referring to a position, so this stage's button is the second person's.");
                return secondColor;
            }
            else if (secondColor == flash && firstIsColor)
            {
                Log("Both people are referring to different buttons, and the second person's button is flashing.");
                Log("The first person is referring to a color, so this stage's button is the flashing one.");
                return flash;
            }
            else
            {
                Log("Both people are referring to different buttons, and the second person's button is flashing.");
                Log("The first person is referring to a position, so this stage's button is the one referred to that is not flashing.");
                if (firstColor == flash)
                {
                    return secondColor;
                }
                else
                {
                    return firstColor;
                }
            }
        }
        else
        {
            Log("Both people are referring to different buttons, neither of which are flashing.");
            if (firstIsColor && secondIsColor)
            {
                Log("Both of them are referring to a color, so this stage's button is the flashing one.");
                return flash;
            }
            else if (firstIsColor && secondIsPosition)
            {
                Log("The first person is referring to a color and the second to a position, so this stage's button is the first person's.");
                return firstColor;
            }
            else if (firstIsPosition && secondIsColor)
            {
                Log("The first person is referring to a position and the second to a color, so this stage's button is the one neither referred to nor flashing.");
                BroSaysColor[] all = new BroSaysColor[] { firstColor, secondColor, flash };
                for (int i = 0; i < 4; i++)
                {
                    if (!all.Contains((BroSaysColor)i))
                    {
                        return (BroSaysColor)i;
                    }
                }
                return flash; // placeholder to avoid error
            }
            else
            {
                Log("Both of them are referring to a position, so this stage's button is the second person's.");
                return secondColor;
            }
        }
    }

    private IEnumerator FlashOnce(BroSaysColor button)
    {
        switch (button)
        {
            case BroSaysColor.RED:
                Play("red");
                buttons[0].GetComponent<MeshRenderer>().material = colorsLight[0];
                yield return new WaitForSeconds(.5f);
                buttons[0].GetComponent<MeshRenderer>().material = colorsDark[0];
                break;
            case BroSaysColor.BLUE:
                Play("blue");
                buttons[1].GetComponent<MeshRenderer>().material = colorsLight[1];
                yield return new WaitForSeconds(.5f);
                buttons[1].GetComponent<MeshRenderer>().material = colorsDark[1];
                break;
            case BroSaysColor.YELLOW:
                Play("yellow");
                buttons[2].GetComponent<MeshRenderer>().material = colorsLight[2];
                yield return new WaitForSeconds(.5f);
                buttons[2].GetComponent<MeshRenderer>().material = colorsDark[2];
                break;
            case BroSaysColor.GREEN:
                Play("green");
                buttons[3].GetComponent<MeshRenderer>().material = colorsLight[3];
                yield return new WaitForSeconds(.5f);
                buttons[3].GetComponent<MeshRenderer>().material = colorsDark[3];
                break;
        }
    }

    private IEnumerator Flash(List<BroSaysColor> sequence)
    {
        while (true)
        {
            foreach (BroSaysColor button in sequence)
            {
                switch (button)
                {
                    case BroSaysColor.RED:
                        if (playAudio)
                        {
                            Play("red");
                        }
                        buttons[0].GetComponent<MeshRenderer>().material = colorsLight[0];
                        yield return new WaitForSeconds(.5f);
                        buttons[0].GetComponent<MeshRenderer>().material = colorsDark[0];
                        break;
                    case BroSaysColor.BLUE:
                        if (playAudio)
                        {
                            Play("blue");
                        }
                        buttons[1].GetComponent<MeshRenderer>().material = colorsLight[1];
                        yield return new WaitForSeconds(.5f);
                        buttons[1].GetComponent<MeshRenderer>().material = colorsDark[1];
                        break;
                    case BroSaysColor.YELLOW:
                        if (playAudio)
                        {
                            Play("yellow");
                        }
                        buttons[2].GetComponent<MeshRenderer>().material = colorsLight[2];
                        yield return new WaitForSeconds(.5f);
                        buttons[2].GetComponent<MeshRenderer>().material = colorsDark[2];
                        break;
                    case BroSaysColor.GREEN:
                        if (playAudio)
                        {
                            Play("green");
                        }
                        buttons[3].GetComponent<MeshRenderer>().material = colorsLight[3];
                        yield return new WaitForSeconds(.5f);
                        buttons[3].GetComponent<MeshRenderer>().material = colorsDark[3];
                        break;
                }
                yield return new WaitForSeconds(.25f);
            }
            yield return new WaitForSeconds(1.5f);
        }
    }
}
