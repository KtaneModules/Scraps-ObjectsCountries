using System;
using System.Collections.Generic;
using System.Linq;
///<summary>This class represents a character for The Guilty Gear Strive Jukebox.</summary>
public class GGSTjCharacter
{
    ///<summary>The three types of Wild Assault that a character can have.</summary>
    public enum WildAssault
    {
        ORANGE,
        BLUE,
        WHITE
    }

    ///<summary>The five types of button.</summary>
    public enum Button
    {
        PUNCH,
        KICK,
        SLASH,
        HEAVY_SLASH,
        DUST
    }

    ///<value>The three-letter abbreviation for the character.</value>
    public string abbreviation;

    ///<value>The type of Wild Assault the character has.</value>
    public WildAssault wa;

    ///<value>The 5[D] combo that the character has.</value>
    public Button[] dustCombo;

    ///<value>The character's song lyrics.</value>
    public string[][] lyrics;

    ///<summary>The constructor of a class.</summary>
    ///<param name="abbreviation">The three-letter abbreviation.</param>
    ///<param name="wa">The character's Wild Assault.</param>
    ///<param name="dustComboString">The character's 5[D] combo as a string; it is converted to a <c><see cref="Button"/>[]</c> in this constructor.</param>
    ///<param name="lyricsUnformatted">The unformatted lyrics, they are converted to the proper format in this constructor.</param>
    ///<exception cref="ArgumentException">Thrown if <paramref name="abbreviation"/> is not three letters long, if <paramref name="dustCombo"/> does not only contain the capital letters P, K, S, H, or D, or if <paramref name="lyricsUnformatted"/> does not split the lyrics into three parts via newlines.</exception>
    public GGSTjCharacter(string abbreviation, WildAssault wa, string dustComboString, string lyricsUnformatted)
    {
        if (abbreviation.Length != 3)
        {
            throw new ArgumentException("The length of the abbreviation should be exactly three letters.");
        }
        this.abbreviation = abbreviation;
        this.wa = wa;
        List<Button> tempCombo = new List<Button>();
        foreach (char button in dustComboString)
        {
            switch (button)
            {
                case 'P':
                    tempCombo.Add(Button.PUNCH);
                    break;
                case 'K':
                    tempCombo.Add(Button.KICK);
                    break;
                case 'S':
                    tempCombo.Add(Button.SLASH);
                    break;
                case 'H':
                    tempCombo.Add(Button.HEAVY_SLASH);
                    break;
                case 'D':
                    tempCombo.Add(Button.DUST);
                    break;
                default:
                    throw new ArgumentException("The combo can only contain the capital letters P, K, S, H and D.");
            }
        }
        this.dustCombo = tempCombo.ToArray();
        List<string[]> tempLyrics = new List<string[]>();
        string[] remove = new string[] { "(", ")", ",", "!", ".", "?", ";" };
        string[] lyricsSplit = lyricsUnformatted.Split('\n');
        if (lyricsSplit.Length != 3)
        {
            throw new ArgumentException("The lyrics should be split up into three parts via newlines.");
        }
        foreach (string verse in lyricsSplit)
        {
            string verseTemp = verse.ToUpperInvariant();
            foreach (string symbol in remove)
            {
                verseTemp = verseTemp.Replace(symbol, string.Empty);
            }
            tempLyrics.Add(verseTemp.Split(' ').Where(x => x.Length > 3).Distinct().ToArray());
        }
        this.lyrics = tempLyrics.ToArray();
    }
}
