using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using wawa.Extensions;
using wawa.TwitchPlays;
using wawa.TwitchPlays.Domains;

public class GGSTj_TP : Twitch<GGSTjukebox>
{

    public void Start()
    {
        Module.GetComponent<KMBombModule>().Add(onActivate: () =>
        {
            if (IsTP)
            {
                Module.TPactive = true;
            }
        });
    }

    public IEnumerable<Instruction> Submit(params string[] parts)
    {
        int button;
        int firstTap, secondTap;
        if (parts.Length < 2)
        {
            yield return TwitchString.SendToChatError("{0}, too few parameters.");
            yield break;
        }
        if (parts.Length > 3)
        {
            yield return TwitchString.SendToChatError("{0}, too many parameters.");
            yield break;
        }
        if (int.TryParse(parts[0], out button))
        {
            if (button < 1 || button > 3)
            {
                yield return TwitchString.SendToChatError("{0}, the button number must be from 1 to 3.");
                yield break;
            }
        }
        else
        {
            yield return TwitchString.SendToChatError("{0}, the first parameter must be a button number.");
            yield break;
        }
        if (parts.Length == 3)
        {
            if (int.TryParse(parts[1], out firstTap) && int.TryParse(parts[2], out secondTap))
            {
                if (firstTap < 1 || firstTap > 5 || secondTap < 1 || secondTap > 5)
                {
                    yield return TwitchString.SendToChatError("{0}, Tap Code inputs must be two numbers 1 to 5.");
                    yield break;
                }
            }
            else
            {
                yield return TwitchString.SendToChatError("{0}, Tap Code inputs must be two numbers 1 to 5.");
                yield break;
            }
            for (int i = 0; i < firstTap; i++)
            {
                Module.buttons[button - 1].OnInteract();
                yield return new WaitForSeconds(.1f);
                Module.buttons[button - 1].OnInteractEnded();
            }
            yield return new WaitForSeconds(1f);
            for (int i = 0; i < secondTap; i++)
            {
                Module.buttons[button - 1].OnInteract();
                yield return new WaitForSeconds(.1f);
                Module.buttons[button - 1].OnInteractEnded();
            }
            yield return new WaitForSeconds(2.1f);
        }
        else if (parts[1].ToCharArray().Union(new char[] { '.', '-', '_' }).Count() == 3)
        {
            foreach (char morse in parts[1])
            {
                switch (morse)
                {
                    case '.':
                        Module.buttons[button - 1].OnInteract();
                        yield return new WaitForSeconds(.1f);
                        Module.buttons[button - 1].OnInteractEnded();
                        break;
                    case '-':
                    case '_':
                        Module.buttons[button - 1].OnInteract();
                        yield return new WaitForSeconds(.6f);
                        Module.buttons[button - 1].OnInteractEnded();
                        break;
                }
                yield return new WaitForSeconds(.1f);
            }
            yield return new WaitForSeconds(2f);
        }
        else if (parts[1].ToCharArray().Union(new char[] { 'a', 'h', 'r', 't', 'A', 'H', 'R', 'T' }).Count() == 8)
        {
            int time = (int)Module.bomb.GetTime();
            yield return new WaitWhile(() => time == (int)Module.bomb.GetTime());
            foreach (char smbh in parts[1])
            {
                switch (smbh)
                {
                    case 'a':
                    case 'A':
                        yield return new WaitForSeconds(.1f);
                        Module.buttons[button - 1].OnInteract();
                        yield return new WaitForSeconds(.1f);
                        Module.buttons[button - 1].OnInteractEnded();
                        break;
                    case 'h':
                    case 'H':
                        yield return new WaitForSeconds(.1f);
                        Module.buttons[button - 1].OnInteract();
                        break;
                    case 'r':
                    case 'R':
                        yield return new WaitForSeconds(.1f);
                        Module.buttons[button - 1].OnInteractEnded();
                        break;
                    case 't':
                    case 'T':
                        time = (int)Module.bomb.GetTime();
                        yield return new WaitWhile(() => time == (int)Module.bomb.GetTime());
                        break;
                }
            }
            yield return new WaitForSeconds(2.1f);
            Module.buttons[button - 1].OnInteract();
            Module.buttons[button - 1].OnInteractEnded();
        }
        else
        {
            yield return TwitchString.SendToChatError("{0}, invalid input.");
        }
    }

    public IEnumerator SubmitNotACommand(int button, GGSTjCharacter.WildAssault wa, string input)
    {
        switch (wa)
        {
            case GGSTjCharacter.WildAssault.ORANGE:
                foreach (char morse in input)
                {
                    switch (morse)
                    {
                        case '.':
                            Module.buttons[button].OnInteract();
                            yield return new WaitForSeconds(.1f);
                            Module.buttons[button].OnInteractEnded();
                            break;
                        case '-':
                        case '_':
                            Module.buttons[button].OnInteract();
                            yield return new WaitForSeconds(.6f);
                            Module.buttons[button].OnInteractEnded();
                            break;
                    }
                    yield return new WaitForSeconds(.1f);
                }
                yield return new WaitForSeconds(2f);
                Module.buttons[button].OnInteract();
                yield return null;
                Module.buttons[button].OnInteractEnded();
                break;
            case GGSTjCharacter.WildAssault.BLUE:
                string[] parts = input.Split(' ');
                int firstTap = int.Parse(parts[0]);
                int secondTap = int.Parse(parts[1]);
                for (int i = 0; i < firstTap; i++)
                {
                    Module.buttons[button].OnInteract();
                    yield return new WaitForSeconds(.1f);
                    Module.buttons[button].OnInteractEnded();
                }
                yield return new WaitForSeconds(1.05f);
                for (int i = 0; i < secondTap; i++)
                {
                    Module.buttons[button].OnInteract();
                    yield return new WaitForSeconds(.1f);
                    Module.buttons[button].OnInteractEnded();
                }
                yield return new WaitForSeconds(2.1f);
                Module.buttons[button].OnInteract();
                yield return null;
                Module.buttons[button].OnInteractEnded();
                break;
            case GGSTjCharacter.WildAssault.WHITE:
                int time = (int)Module.bomb.GetTime();
                yield return new WaitWhile(() => time == (int)Module.bomb.GetTime());
                foreach (char smbh in input)
                {
                    switch (smbh)
                    {
                        case 'a':
                            yield return new WaitForSeconds(.1f);
                            Module.buttons[button].OnInteract();
                            yield return new WaitForSeconds(.1f);
                            Module.buttons[button].OnInteractEnded();
                            break;
                        case 'h':
                            yield return new WaitForSeconds(.1f);
                            Module.buttons[button].OnInteract();
                            break;
                        case 'r':
                            yield return new WaitForSeconds(.1f);
                            Module.buttons[button].OnInteractEnded();
                            break;
                        case 't':
                            time = (int)Module.bomb.GetTime();
                            yield return new WaitWhile(() => time == (int)Module.bomb.GetTime());
                            break;
                    }
                }
                yield return new WaitForSeconds(2.1f);
                Module.buttons[button].OnInteract();
                yield return null;
                Module.buttons[button].OnInteractEnded();
                break;
        }
    }


    public override IEnumerable<Instruction> ForceSolve()
    {
        Dictionary<char, string> answer;
        for (int i = 0; i < 3; i++)
        {
            answer = Module.readers[i].answers.ToDictionary(x => x.Value, x => x.Key);
            if (Module.chosenCharacters[i].wa == GGSTjCharacter.WildAssault.WHITE)
            {
                yield return StartCoroutine(SubmitNotACommand(i, GGSTjCharacter.WildAssault.WHITE, SMBHAsciiToInput(answer[Module.threeLetters[i]])));
            }
            else
            {
                yield return StartCoroutine(SubmitNotACommand(i, Module.chosenCharacters[i].wa, answer[Module.threeLetters[i]]));
            }
        }
        yield return null;
    }

    private string SMBHAsciiToInput(string input)
    {
        string result = "";
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == 'I')
            {
                if (i != 0 && input[i - 1] == '_')
                {
                    result += "r";
                }
                else if (i != input.Length - 1 && input[i + 1] == '_')
                {
                    result += "h";
                }
                else
                {
                    result += "a";
                }
            }
            else
            {
                result += "t";
            }
        }
        return result;
    }
}
