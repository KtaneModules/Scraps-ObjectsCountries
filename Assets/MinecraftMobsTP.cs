using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using wawa.TwitchPlays;
using wawa.TwitchPlays.Domains;

public class MinecraftMobsTP : Twitch<MinecraftMobs>
{

    [Command]
    public IEnumerable<Instruction> PlayAll()
    {
        for (int i = 0; i < 7; i++)
        {
            Module.audioButtons[i].OnInteract();
            yield return new WaitForSeconds(1f);
        }
    }

    [Command]
    public IEnumerable<Instruction> Play(string command)
    {
        yield return null;
        int number;
        if (int.TryParse(command, out number))
        {
            if (number < 1 || number > 7)
            {
                yield return TwitchString.SendToChatError("{0}, the number must be from 1 to 7.");
                yield break;
            }
        }
        else
        {
            yield return TwitchString.SendToChatError("{0}, please enter a valid number as your first argument.");
            yield break;
        }
        Module.audioButtons[number].OnInteract();
    }

    [Command]
    public IEnumerable<Instruction> Submit(params string[] command)
    {
        List<KMSelectable> buttons = new List<KMSelectable>();
        int bruhNumber;
        if (int.TryParse(command[0], out bruhNumber))
        {
            if (bruhNumber < 1 || bruhNumber > 7)
            {
                yield return TwitchString.SendToChatError("{0}, the number must be from 1 to 7.");
                yield break;
            }
        }
        else
        {
            yield return TwitchString.SendToChatError("{0}, please enter a valid number as your first argument.");
            yield break;
        }
        foreach (string word in command)
        {
            switch (word.ToLower())
            {
                case "tl":
                    buttons.Add(Module.faceButtons[0]);
                    break;
                case "tr":
                    buttons.Add(Module.faceButtons[1]);
                    break;
                case "bl":
                    buttons.Add(Module.faceButtons[2]);
                    break;
                case "br":
                    buttons.Add(Module.faceButtons[3]);
                    break;
                case "bruh":
                    buttons.Add(Module.bruhButton);
                    break;
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                    break;
                default:
                    yield return TwitchString.SendToChatError("{0}, " + word.ToLower() + " is not one of tl/tr/bl/br/bruh/a number 1 to 7.");
                    yield break;
            }
        }
        foreach (KMSelectable button in buttons)
        {
            if (button == Module.bruhButton)
            {
                yield return new WaitUntil(() => (Math.Floor(Module.bomb.GetTime()) % 60) % bruhNumber == 0);
                yield return new WaitForSeconds(.25f);
                Module.bruhButton.OnInteract();
                yield return null;
            }
            else
            {
                button.OnInteract();
                yield return null;
            }
        }
    }

    public override IEnumerable<Instruction> ForceSolve()
    {
        yield return null;
        foreach (int button in Module.finalSequence)
        {
            if (button == 5)
            {
                yield return new WaitUntil(() => (Math.Floor(Module.bomb.GetTime()) % 60) % Module.numberOfMobSoundButtons == 0);
                yield return new WaitForSeconds(.25f);
                Module.bruhButton.OnInteract();
                yield return null;
            }
            else
            {
                Module.faceButtons[Array.IndexOf(Module.buttonOrder, button)].OnInteract();
                yield return null;
            }
        }
    }
}
