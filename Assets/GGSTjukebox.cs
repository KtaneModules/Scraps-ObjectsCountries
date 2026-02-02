using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using wawa.Extensions;
using wawa.Modules;

public class GGSTjukebox : ModdedModule
{
    private GGSTjCharacter[] roster = new GGSTjCharacter[] {
        new GGSTjCharacter("SOL", GGSTjCharacter.WildAssault.ORANGE, "DDSDSKD", "Need it back, yes, nobody is gone I’m just saying to step it, buddy Do it out of turn\nStrike back (go excited) Get them out of your way (You don’t care) if along the way’s a little sacrifice\nYou are not me, you’re not the law You are not my downfall either If your voices will fill the sky I'll take the wasteland, but I won't be alone, never!"),
        new GGSTjCharacter("KYK", GGSTjCharacter.WildAssault.ORANGE, "HSHSHKS", "Through the darkest sky, groping for the light Like crying for the moon Never-ending black, forgot what I want Never felt that hard to me\nUnder the sacred briars Never stop, just go I don’t care how many more scars I get\nDive the deep blue sea, it is hard to breathe The light goes out again Never-ending road, a place without color That’s the world we can dye"),
        new GGSTjCharacter("MAY", GGSTjCharacter.WildAssault.ORANGE, "DHHKDK", "Over time, most things fade away Isn’t that right? All of the memories dissolve it all The sunshine, the breeze’s song go by\nAn off-season Swallow, so that’s me Non-stop love song I will follow you wherever you go\nAll you need to know is one or two things, or a few I’m alone, but I’m not alone You know that, right?"),
        new GGSTjCharacter("AXL", GGSTjCharacter.WildAssault.ORANGE, "DPDPSP", "A girl passed by a dog's bark, bow wow The smell from that café makes me hungry I knew all about it\nNot much, no prob even if the world doesn't change I'm a cloud that don't have shapes My password is out of the box\nHappiness issued plenty It will soon come out all right There is the conviction by lie, is it so?"),
        new GGSTjCharacter("CHP", GGSTjCharacter.WildAssault.ORANGE, "DKDKDKD", "I stopped counting so long ago; enemies keep coming after me Skill and knowledge, yeah, you've got it all If you ask me, it's all a game of chance\nFight like a tiger, walk in the park Play the hero, till I die Fly like an eagle, soar through the sky! Be free till you die\nLife never goes the way that you want, that's how it is No matter what happens Face it all head on"),
        new GGSTjCharacter("POT", GGSTjCharacter.WildAssault.BLUE, "HHSHH", "Noise fills the burning sky They struggle to testify Justice brings more corpses A disappointing verdict torches\nDiscord presides in society Your society Vantage creeps into society Your society\nCruel inequality Paves way for our future A black and gray system Always dressed to impress"),
        new GGSTjCharacter("FAU", GGSTjCharacter.WildAssault.BLUE, "DHHDHK", "Alone! Infection! Void! Shit attacking from the other side-yuck-alone! Infection! Chaos! ABCDEF-Go!\nWe've got only one sky Blue, red, and black paranoia What is it like to you? No one can see the colors but you\nLight and (darkness) invisible Your soul dissipates Destruction (destruction) reduction Tower of Babel"),
        new GGSTjCharacter("MLL", GGSTjCharacter.WildAssault.BLUE, "HSSHSHD", "Break yourself inside out, she told me We know deep down, there's no way Even if I smash the mirror How do we look? Not cute\nSo carry on, love the subhuman self Time goes on, lasting road I feel a touch of moonlight\nOh lullaby, don't stop Even in the deepest dreams Don't leave... don't leave me Till time stands still"),
        new GGSTjCharacter("ZAT", GGSTjCharacter.WildAssault.BLUE, "HDSHD", "I once had some sweet memories Its worth remains the same How can I remember those moments, sweetheart? They should have been right there\nVanish into dark Future, now, and past Vanish into dark When it all mixes up\nDrowned in gain, I lost my mind There's no good or bad in there Vanish into dark It is hopelessness filled by the light"),
        new GGSTjCharacter("RAM", GGSTjCharacter.WildAssault.ORANGE, "HDKD", "There is a will, there is a void, there is no growth Just burns up time, just burns up time Running, calling, dying, just burns up time\n(The World of wight) Shine and dark, symbiosis Necessary Discrepancy The Loving Foolish World is down there\nRight and wrong are not for sure The Castle Made of Sand will fall One thing is certain Heart and heart"),
        new GGSTjCharacter("LEO", GGSTjCharacter.WildAssault.ORANGE, "HSKHH", "I wake up one morning, strangers say hello to me Tomorrow their names will be carved onto stones We're going home alive, I'm a terrible liar Forgive me, that's not the Arc de Triomphe\n(Those who dream of heaven) Those who dream of heaven never last very long The rotting flesh and the dirty sky infect my wounds\nMy voice withered away, limbs can't hear my commands But still, I can see the way home I am the reaper, I took my friends to the netherworld That's why I have to go home"),
        new GGSTjCharacter("NAG", GGSTjCharacter.WildAssault.WHITE, "HHHS", "Everything in this world leads to soul enlightenment There is nothing wasted about our lives The snow falling in spring, moon hangs during the day One with self and time\nWelcome to GNN nightly news D.I.O. distributing A.I. automatas for use In the commercial market nation wide Excitement is sky high\nBreak it out! Keep grinding Dive in deep like cold steel I won't face my doom, sayonara!"),
        new GGSTjCharacter("GIO", GGSTjCharacter.WildAssault.ORANGE, "HSHSHSH", "Goodbye! Never will I see 'em again, nor would they even want me to Stop beating around the bush\nDon't get me wrong I'm not goin' to hate myself There's no point in holdin' a grudge about something\nI wanna just be a trigger With a brutish impulse Trigger The Silent Preacher"),
        new GGSTjCharacter("ANJ", GGSTjCharacter.WildAssault.ORANGE, "HDSKSKD", "Countless footsteps And two small ones that I haven't forgotten Sweets and loud music A night of light where no child sleeps\nBattle cry! (Battle cry!) All the sounds and lights seemed to be blessing us ROCK PARADE\nThe music that's finished never ends in my head The promise I made to you Now a single footstep carries two hearts I'm still chasing one"),
        new GGSTjCharacter("INO", GGSTjCharacter.WildAssault.ORANGE, "SHPSH", "Can you feel the night? Would it be warm? It must be bright Like a raging fire\nCut it out! I flew high so that I could see everything Cut it out! I was on a roll, I had to stop\nLet's take some strawberries and go to the hill If you want to see fireworks, bring a cute scarf The pictures in my head tell me a lot of stories None of this is real"),
        new GGSTjCharacter("GLD", GGSTjCharacter.WildAssault.WHITE, "DDSD", "I don't have to think about it What we need to do is clear Don't you think?\nBark and bark Keep going, that's the last sound you'll ever hear Who do you think I am? The kiss of death\nWhen I'm ordered to I'll do anything I want to keep it that way"),
        new GGSTjCharacter("JKO", GGSTjCharacter.WildAssault.BLUE, "HKSKSK", "(Piping hot!) Popping like popcorn (It's all mine!) Can you hear the bells? Ding-dong This is it! This is it!\nWalking and stopping have a meaning I guess so. What can I say? How many miles is life?\nLet's chew on those days I guess it's not all fun and games This journey is my own"),
        new GGSTjCharacter("COS", GGSTjCharacter.WildAssault.BLUE, "KKSKSK", "It took me ten years to find the answer to something I forgot about it in two seconds That's about it\nI drift tonight carried by the waves I will just be a black sea I drift tonight the finite one And the infinite one\nA hundred mouths speak of me A hundred of me will be born The truth is not always real I don't want any conclusions"),
        new GGSTjCharacter("BKN", GGSTjCharacter.WildAssault.BLUE, "HDSS", "If that's what you call karma, I must be a demon. God knows that no voice can be heard by the damned.\nIn the light, that's my way. Break off all vexations. Today, which will never begin. I'm the time exile.\nIf I had a comrade... I wonder what I would tell them. Yes, yes, I knew the answer."),
        new GGSTjCharacter("TST", GGSTjCharacter.WildAssault.ORANGE, "HDHSDS", "Life (sustenance), life (respected) It's drawn to each other (ubiquity) Life (radiant), life (existence) She doesn't need a name to distinguish him\nOh, she flies through the proud darkness rather than the breathless vastness of the world And yet he did not reject the light herself He believes she's one of a chain\nRulers are afraid of the wind For the rustling of the trees would take the night from them"),
        new GGSTjCharacter("BGT", GGSTjCharacter.WildAssault.BLUE, "HHSKH", "The town inside me and everyone's voice Only I'm not there Just watching from afar\nI've been patient, but it was bearable I've had a gray haze for a long time though (boom-boom) I never found out, what it was, I It's my stress, that's for sure\nI'm not waiting (for a Santa Claus) I already have the gifts, just can't open the box (Just can't open the box)"),
        new GGSTjCharacter("SIN", GGSTjCharacter.WildAssault.ORANGE, "HKHSHS", "Though much I don't understand There are only a few words I learned to say But I don't care, I don't care (That's right!) Above is the sky and below is the ground\nThey say, it's all about goals and future And I said nothing's sure of my life yet But I don't care, I don't care\nTen fights One smile, and it all feels good I can't explain it, but I hope you get the idea"),
        new GGSTjCharacter("BED", GGSTjCharacter.WildAssault.WHITE, "DPSPSS", "Welcome to the infinite world What's my endgame? There came a zero Sent here, there's silence everywhere No peace either\nGod, do you see the radiant light? Do you hear the beautiful chant? Do you feel a tender warmth? Nothing here\nConsuming ten billion years in an instant And I'll come to you without a second thought I'm here, I'm here On the border of the circle"),
        new GGSTjCharacter("ASK", GGSTjCharacter.WildAssault.BLUE, "DSHSHH", "Vanishing, vanishing, in cinders Evil shall read all future rights Innocents lied to, just to spare them As if a divine truth seeker\nArises! Find it, find it Something unseen Play back the history, answers within\n(These wings) As the universe turned black (These wings) did the Sun ever defy fate? (Gravity) beyond all, do you recognize me? Does meaning have meaning?"),
        new GGSTjCharacter("JHN", GGSTjCharacter.WildAssault.ORANGE, "HDDPDH", "Just lean It's anyone's call that it's the word of the guy who was hated By the god of failure! Just lean\nNo one here is thinking bad thoughts It's his kingdom, and none dare to waste life's grace It is a fool who hides Because everyone is his eyes and ears\nHe says half the world is my love, oh It's a mess, but nobody thinks it's a joke Whether it be a mother, sister, or daughter Whatever - he doesn't talk about fake love"),
        new GGSTjCharacter("ELP", GGSTjCharacter.WildAssault.BLUE, "HKHPH", "Ignite the drive (drive) within your soul It's calling you Are you brave enough to be a fool?\nI'm soaring higher The clouds took me away No one can find me I know who I am, I was just a little lost\nRub-a-dub-dub (Rub, rub-a-dub) yeah yeah I'm off and running Let's start picking up the little extras of life Oh hallelujah"),
        new GGSTjCharacter("ABA", GGSTjCharacter.WildAssault.BLUE, "HSKSHP", "Break out! Break out! Turn the key to a world untold Life is a maze woven with words\nCourage, Integrity, Purpose, Humility Respect, Loyalty, Responsibility forges the armor\nSick and tired Normal or not, no big deal I'm just a quirky note in the symphony"),
        new GGSTjCharacter("SLY", GGSTjCharacter.WildAssault.BLUE, "HDHKHP", "The darkness is pierced by the morning sun The light is beautiful, and I'm mesmerized by it But soon I can't open my eyes But eventually I get used to it\nHardly the stuff of a bedtime story A happy ending is just a snapshot in time Life is a journey, not a destination Enjoy the ride, with ups and downs\nMy friend enjoyed Paradise for the Palate Holding a platinum knife with sapphire gloves But his eyes did not shine What he needs is an economic overthrow")
};

    private enum Ordinal
    {
        FIRST,
        SECOND,
        THIRD,
    }

    public KMSelectable[] buttons;
    public KMSelectable burst;
    public TextMesh[] texts;
    public KMBombInfo bomb;
    internal bool TPactive = false;
    internal string threeLetters = "";
    private int[] songIndices = new int[] { 0, 1, 2 };
    private int[] chosenIndices = new int[] { -1, -1, -1 };
    internal GGSTjCharacter[] chosenCharacters = new GGSTjCharacter[3];
    internal IGGSTReader[] readers = new IGGSTReader[3];
    private string[] textBackup = new string[3];
    private bool[] solvedButtons = new bool[] { false, false, false };

    public void Start()
    {
        songIndices.Shuffle();
        chosenIndices[0] = UnityEngine.Random.Range(0, roster.Length);
        do
        {
            chosenIndices[1] = UnityEngine.Random.Range(0, roster.Length);
        } while (chosenIndices[1] == chosenIndices[0]);
        do
        {
            chosenIndices[2] = UnityEngine.Random.Range(0, roster.Length);
        } while (chosenIndices[1] == chosenIndices[2] || chosenIndices[0] == chosenIndices[2]);
        for (int i = 0; i < 3; i++)
        {
            chosenCharacters[i] = roster[chosenIndices[i]];
            Log("The " + ((Ordinal)i).ToString().ToLower() + " character is " + chosenCharacters[i].abbreviation + ".");
            Log("The " + ((Ordinal)songIndices[i]).ToString().ToLower() + " part of their theme was chosen.");
            Log("The letter " + chosenCharacters[i].abbreviation[songIndices[i]] + " from their abbreviation must be used.");
            threeLetters += chosenCharacters[i].abbreviation[songIndices[i]];
            List<string> words = new List<string>();
            string word;
            do
            {
                word = chosenCharacters[i].lyrics[songIndices[i]][UnityEngine.Random.Range(0, chosenCharacters[i].lyrics[songIndices[i]].Length)];
                if (!words.Contains(word))
                {
                    words.Add(word);
                }
            } while (words.Count < 3);
            texts[i].text = string.Join(", ", words.ToArray());
            Log("The displayed words are " + texts[i].text + ".");
            textBackup[i] = texts[i].text;
        }
        Log("The 3 letters to start with are " + threeLetters + ".");
        foreach (GGSTjCharacter.Button button in chosenCharacters[0].dustCombo)
        {
            switch (button)
            {
                case GGSTjCharacter.Button.PUNCH:
                    Log("P reverses the string.");
                    threeLetters = "" + threeLetters[2] + threeLetters[1] + threeLetters[0];
                    break;
                case GGSTjCharacter.Button.KICK:
                    Log("K replaces each letter with the one alphabetically after it, wrapping around.");
                    string temp = "";
                    foreach (char letter in threeLetters)
                    {
                        if (letter == 'Z')
                        {
                            temp += 'A';
                        }
                        else
                        {
                            temp += (char)(letter + 1);
                        }
                    }
                    threeLetters = temp;
                    break;
                case GGSTjCharacter.Button.SLASH:
                    Log("S replaces each letter with the one alphabetically before it, wrapping around.");
                    string temp2 = "";
                    foreach (char letter in threeLetters)
                    {
                        if (letter == 'A')
                        {
                            temp2 += 'Z';
                        }
                        else
                        {
                            temp2 += (char)(letter - 1);
                        }
                    }
                    threeLetters = temp2;
                    break;
                case GGSTjCharacter.Button.HEAVY_SLASH:
                    Log("H shifts the letters to the right.");
                    threeLetters = "" + threeLetters[2] + threeLetters[0] + threeLetters[1];
                    break;
                case GGSTjCharacter.Button.DUST:
                    Log("D shifts the letters to the left.");
                    threeLetters = "" + threeLetters[1] + threeLetters[2] + threeLetters[0];
                    break;
            }
            Log("The three letters are now " + threeLetters + ".");
        }
        bool KtoC = false;
        for (int i = 0; i < 3; i++)
        {
            if (chosenCharacters[i].wa == GGSTjCharacter.WildAssault.BLUE && threeLetters[i] == 'K')
            {
                KtoC = true;
                switch (i)
                {
                    case 0:
                        threeLetters = "C" + threeLetters[1] + threeLetters[2];
                        break;
                    case 1:
                        threeLetters = "" + threeLetters[0] + "C" + threeLetters[2];
                        break;
                    default:
                        threeLetters = "" + threeLetters[0] + threeLetters[1] + "C";
                        break;
                }
                Log("The " + ((Ordinal)i).ToString().ToLower() + " character is a K, and must be converted to Tap Code. It is now a C.");
            }
        }
        if (KtoC)
        {
            Log("The letters have been changed to " + threeLetters + ".");
        }
        burst.Set(
            onInteract: () =>
            {
                for (int i = 0; i < 3; i++)
                {
                    if (readers[i].started && !readers[i].finished)
                    {
                        readers[i].Restart();
                        texts[i].text = textBackup[i];
                        Play("burst");
                    }
                }
            }
        );
        foreach (KMSelectable button in buttons)
        {
            switch (chosenCharacters[Array.IndexOf(buttons, button)].wa)
            {
                case GGSTjCharacter.WildAssault.ORANGE:
                    readers[Array.IndexOf(buttons, button)] = new MorseReader(new Stopwatch(), new Stopwatch());
                    break;
                case GGSTjCharacter.WildAssault.BLUE:
                    readers[Array.IndexOf(buttons, button)] = new TapCodeReader(new Stopwatch(), new Stopwatch());
                    break;
                case GGSTjCharacter.WildAssault.WHITE:
                    readers[Array.IndexOf(buttons, button)] = new SMBHReader(new Stopwatch(), new Stopwatch(), bomb);
                    break;
            }
            button.Set(onInteract: () =>
            {
                button.AddInteractionPunch(.25f);
                Play(Sound.ButtonPress);
                if (!solvedButtons[Array.IndexOf(buttons, button)])
                {
                    readers[Array.IndexOf(buttons, button)].Press();
                }
            }, onInteractEnded: () =>
            {
                Play(Sound.ButtonRelease);
                if (!solvedButtons[Array.IndexOf(buttons, button)])
                {
                    readers[Array.IndexOf(buttons, button)].Release();
                    texts[Array.IndexOf(buttons, button)].text = readers[Array.IndexOf(buttons, button)].result;
                    if (readers[Array.IndexOf(buttons, button)].finished)
                    {
                        char result = ' ';
                        if (readers[Array.IndexOf(buttons, button)].answers.TryGetValue(readers[Array.IndexOf(buttons, button)].result, out result))
                        {
                            Log("Entered " + readers[Array.IndexOf(buttons, button)].result + " for the " + ((Ordinal)(Array.IndexOf(buttons, button))).ToString().ToLower() + " button, which corresponds to " + result + ".");
                            if (threeLetters[Array.IndexOf(buttons, button)] == result)
                            {
                                Log("This was correct.");
                                if (!TPactive)
                                {
                                    Play(chosenCharacters[Array.IndexOf(buttons, button)].abbreviation + "_" + songIndices[Array.IndexOf(buttons, button)]);
                                }
                                texts[Array.IndexOf(buttons, button)].text = textBackup[Array.IndexOf(buttons, button)];
                                texts[Array.IndexOf(buttons, button)].color = Color.green;
                                solvedButtons[Array.IndexOf(buttons, button)] = true;
                                if (solvedButtons[0] && solvedButtons[1] && solvedButtons[2])
                                {
                                    Solve("All buttons have been properly pressed!");
                                }
                            }
                            else
                            {
                                Strike("This was incorrect.");
                                readers[Array.IndexOf(buttons, button)].Restart();
                                texts[Array.IndexOf(buttons, button)].text = textBackup[Array.IndexOf(buttons, button)];
                            }
                        }
                        else
                        {
                            Strike("Entered " + readers[Array.IndexOf(buttons, button)].result + " for the " + ((Ordinal)(Array.IndexOf(buttons, button))).ToString().ToLower() + " button, which does not correspond to anything.");
                            readers[Array.IndexOf(buttons, button)].Restart();
                            texts[Array.IndexOf(buttons, button)].text = textBackup[Array.IndexOf(buttons, button)];
                        }
                    }
                }
            });
        }
    }
}
