using System;
using System.Collections.Generic;
using System.Diagnostics;

public class SMBHReader : IGGSTReader
{
    public Stopwatch timer { get; set; }
    public Stopwatch negativeEdge { get; set; }
    public string result { get; set; }
    public bool started { get; set; }
    public bool finished { get; set; }
    private KMBombInfo bomb;
    private int time;
    private int timeSinceLastPress;
    public Dictionary<string, char> answers { get; set; }

    public SMBHReader(Stopwatch timer, Stopwatch negativeEdge, KMBombInfo bomb)
    {
        this.timer = timer;
        this.negativeEdge = negativeEdge;
        this.result = "";
        this.started = false;
        this.finished = false;
        this.bomb = bomb;
        this.time = -1;
        this.timeSinceLastPress = -1;
        this.answers = new Dictionary<string, char>(){
            {"II__I", 'A'},
            {"I__I II", 'B'},
            {"II", 'C'},
            {"I__II I", 'D'},
            {"I II I", 'E'},
            {"I I__II", 'F'},
            {"I I__I", 'G'},
            {"II I_I", 'H'},
            {"II_I II", 'I'},
            {"I_I I", 'J'},
            {"I_I II", 'K'},
            {"I II", 'L'},
            {"II II", 'M'},
            {"I_II II", 'N'},
            {"I I I I", 'O'},
            {"II I I", 'P'},
            {"II I", 'Q'},
            {"I II__I", 'R'},
            {"I I II", 'S'},
            {"II_I", 'T'},
            {"I I I_I", 'U'},
            {"II_II", 'V'},
            {"I I_II", 'W'},
            {"I_II", 'X'},
            {"I_II I", 'Y'},
            {"I I I", 'Z'},
        };
    }

    public void Restart()
    {
        result = "";
        finished = false;
        time = -1;
        timeSinceLastPress = -1;
        timer.Stop();
        negativeEdge.Stop();
        timer.Reset();
        negativeEdge.Reset();
    }

    public void Press()
    {
        started = true;
        negativeEdge.Stop();
        if (negativeEdge.ElapsedMilliseconds >= 2000)
        {
            result = result.Trim(' ');
            started = false;
            finished = true;
            return;
        }
        negativeEdge.Reset();
        time = (int)bomb.GetTime();
    }

    public void Release()
    {
        if (finished)
        {
            return;
        }
        int releaseTime = (int)bomb.GetTime();
        if (timeSinceLastPress != -1 && Math.Abs(releaseTime - timeSinceLastPress) >= 1)
        {
            result += " ";
        }
        if (time == releaseTime)
        {
            result += "I";
        }
        else if (time != -1)
        {
            result += "I";
            for (int i = 0; i < Math.Abs(time - releaseTime); i++)
            {
                result += "_";
            }
            result += "I";
        }
        timeSinceLastPress = (int)bomb.GetTime();
        negativeEdge.Start();
    }

}

