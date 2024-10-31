using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wawa.TwitchPlays;
using Wawa.TwitchPlays.Domains;

public class BroSaysTP : Twitch<BroSays>
{
    [Command("")]
    public IEnumerable<Instruction> Input(string command)
    {
        if (command.ToCharArray().Union(new char[] { 'R', 'r', 'B', 'b', 'Y', 'y', 'G', 'g' }).Count() != 8)
        {
            yield return TwitchString.SendToChatError("{0}, your command must consist only of the letters R, B, Y and G (case-insensitive).");
            yield break;
        }
        foreach (char button in command)
        {
            switch (button)
            {
                case 'R':
                case 'r':
                    Module.buttons[0].OnInteract();
                    yield return new WaitForSeconds(.1f);
                    break;
                case 'B':
                case 'b':
                    Module.buttons[1].OnInteract();
                    yield return new WaitForSeconds(.1f);
                    break;
                case 'Y':
                case 'y':
                    Module.buttons[2].OnInteract();
                    yield return new WaitForSeconds(.1f);
                    break;
                case 'G':
                case 'g':
                    Module.buttons[3].OnInteract();
                    yield return new WaitForSeconds(.1f);
                    break;
            }
            yield return new WaitForSeconds(.5f);
        }
    }
    public override IEnumerable<Instruction> ForceSolve()
    {
        while (!Module.Status.IsSolved)
        {
            int start = Module.submitted.Count;
            int end = Module.submitSequence.Count;
            for (int i = start; i < end; i++)
            {
                Module.buttons[(int)Module.submitSequence[i]].OnInteract();
                yield return new WaitForSeconds(.1f);
            }
            yield return new WaitForSeconds(.5f);
        }
    }
}
