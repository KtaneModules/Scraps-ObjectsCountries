using System.Collections.Generic;
using System.Diagnostics;

public class MorseReader : IGGSTReader
{
    public Stopwatch timer { get; set; }
    public Stopwatch negativeEdge { get; set; }
    public string result { get; set; }
    public bool started { get; set; }
    public bool finished { get; set; }

    public Dictionary<string, char> answers { get; set; }

    public MorseReader(Stopwatch timer, Stopwatch negativeEdge)
    {
        this.timer = timer;
        this.negativeEdge = negativeEdge;
        this.result = "";
        this.started = false;
        this.finished = false;
        this.answers = new Dictionary<string, char>(){
        {"._", 'A'},
        {"_...", 'B'},
        {"_._.", 'C'},
        {"_..", 'D'},
        {".", 'E'},
        {".._.", 'F'},
        {"__.", 'G'},
        {"....", 'H'},
        {"..", 'I'},
        {".___", 'J'},
        {"_._", 'K'},
        {"._..", 'L'},
        {"__", 'M'},
        {"_.", 'N'},
        {"___", 'O'},
        {".__.", 'P'},
        {"__._", 'Q'},
        {"._.", 'R'},
        {"...", 'S'},
        {"_", 'T'},
        {".._", 'U'},
        {"..._", 'V'},
        {".__", 'W'},
        {"_.._", 'X'},
        {"_.__", 'Y'},
        {"__..", 'Z'},
    };
    }
    public void Restart()
    {
        result = "";
        finished = false;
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
            finished = true;
            started = false;
            return;
        }
        negativeEdge.Reset();
        timer.Start();
    }

    public void Release()
    {
        timer.Stop();
        if (finished)
        {
            return;
        }
        if (timer.ElapsedMilliseconds <= 500)
        {
            result += ".";
        }
        else
        {
            result += "_";
        }
        timer.Reset();
        negativeEdge.Start();
    }
}
