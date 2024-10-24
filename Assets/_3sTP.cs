using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wawa.TwitchPlays;
using Wawa.TwitchPlays.Domains;

public sealed class _3sTP : Twitch<_3s>
{
    private string[] characterNamesLowercase = new string[]{
        "yang",
        "ken",
        "alex",
        "twelve",
        "hugo",
        "sean",
        "makoto",
        "elena",
        "ibuki",
        "chun-li",
        "dudley",
        "necro",
        "q",
        "oro",
        "urien",
        "remy",
        "ryu",
        "akuma",
        "yun"
    };
    [Command("select")]
    public IEnumerable<Instruction> selectCharacter(string character, int button)
    {
        yield return null;
        if ((Module.p1charSelected && !Module.p1superSelected) || (Module.p2charSelected && !Module.p2superSelected))
        {
            yield return TwitchString.SendToChatError("{0}, you must select a Super Art.");
            yield break;
        }
        character = character.ToLowerInvariant();
        if (!characterNamesLowercase.Contains(character))
        {
            yield return TwitchString.SendToChatError("{0}, please enter one of the following for your character: " + string.Join(", ", Module.characterNames) + ".");
            yield break;
        }
        if (button < 0 || button > 5)
        {
            yield return TwitchString.SendToChatError("{0}, the button number must be from 0 to 5 inclusive.");
            yield break;
        }
        if (!Module.p1charSelected)
        {
            while (Module.p1char.nameEN.ToLower() != character)
            {
                Module.directions[2].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
        }
        if (Module.p1charSelected && !Module.p2charSelected)
        {
            while (Module.p2char.nameEN.ToLower() != character)
            {
                Module.directions[2].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
        }
        Module.buttons[button].OnInteract();
        yield return null;
    }

    [Command]
    public IEnumerable<Instruction> superArt(int number)
    {
        yield return null;
        if (!Module.p1charSelected || (!Module.p2charSelected && Module.p1superSelected))
        {
            yield return TwitchString.SendToChatError("{0}, you must select a character.");
            yield break;
        }
        if (number < 1 || number > 3)
        {
            yield return TwitchString.SendToChatError("{0}, the Super Art number must be from 1 to 3 inclusive.");
            yield break;
        }
        if (!Module.p1superSelected)
        {
            while (Module.currentSAp1 != number - 1)
            {
                Module.directions[3].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
        }
        if (Module.p1superSelected && !Module.p2superSelected)
        {
            while (Module.currentSAp2 != number - 1)
            {
                Module.directions[3].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
        }
        Module.buttons[0].OnInteract();
        yield return null;
    }

    public override IEnumerable<Instruction> ForceSolve()
    {
        if (!Module.p1charSelected)
        {
            while (!Module.p1Chars.Contains(Module.p1char.nameEN))
            {
                Module.directions[2].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
            Module.buttons[Module.p1button].OnInteract();
        }
        if (Module.p1charSelected && !Module.p1superSelected)
        {
            while (Module.currentSAp1 != Module.correctSAp1)
            {
                Module.directions[3].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
            Module.buttons[0].OnInteract();
        }
        if (Module.p1charSelected && Module.p1superSelected && !Module.p2charSelected)
        {
            while (!Module.p2Chars.Contains(Module.p2char.nameEN))
            {
                Module.directions[2].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
            Module.buttons[Module.p2button].OnInteract();
        }
        if (Module.p1charSelected && Module.p1superSelected && Module.p2charSelected && !Module.p2superSelected) {
            while (Module.currentSAp2 != Module.correctSAp2)
            {
                Module.directions[3].OnInteract();
                yield return new WaitForSeconds(.05f);
                yield return null;
            }
            Module.buttons[0].OnInteract();
        }
    }
}
