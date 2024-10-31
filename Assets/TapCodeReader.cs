using System.Collections.Generic;
using System.Diagnostics;

public class TapCodeReader : IGGSTReader
{
    public Stopwatch timer { get; set; }
    public Stopwatch negativeEdge { get; set; }
    public string result { get; set; }
    private int firstNumber, secondNumber;
    public bool started { get; set; }
    private bool second;
    public bool finished { get; set; }

    public Dictionary<string, char> answers { get; set; }

    public void Restart()
    {
        result = "";
        firstNumber = 0;
        second = false;
        secondNumber = 0;
        finished = false;
        timer.Stop();
        negativeEdge.Stop();
        timer.Reset();
        negativeEdge.Reset();
    }

    public TapCodeReader(Stopwatch timer, Stopwatch negativeEdge)
    {
        this.timer = timer;
        this.negativeEdge = negativeEdge;
        this.result = "";
        this.started = false;
        this.finished = false;
        this.firstNumber = 0;
        this.secondNumber = 0;
        this.second = false;
        this.answers = new Dictionary<string, char>(){
            {"1 1", 'A'},
            {"1 2", 'B'},
            {"1 3", 'C'},
            {"1 4", 'D'},
            {"1 5", 'E'},
            {"2 1", 'F'},
            {"2 2", 'G'},
            {"2 3", 'H'},
            {"2 4", 'I'},
            {"2 5", 'J'},
            {"3 1", 'L'},
            {"3 2", 'M'},
            {"3 3", 'N'},
            {"3 4", 'O'},
            {"3 5", 'P'},
            {"4 1", 'Q'},
            {"4 2", 'R'},
            {"4 3", 'S'},
            {"4 4", 'T'},
            {"4 5", 'U'},
            {"5 1", 'V'},
            {"5 2", 'W'},
            {"5 3", 'X'},
            {"5 4", 'Y'},
            {"5 5", 'Z'},
        };
    }

    public void Press()
    {
        started = true;
        negativeEdge.Stop();
        if (negativeEdge.ElapsedMilliseconds >= 1000)
        {
            second = true;
        }
        if (negativeEdge.ElapsedMilliseconds >= 2000)
        {
            started = false;
            finished = true;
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
        if (second)
        {
            if (timer.ElapsedMilliseconds <= 500)
            {
                secondNumber++;
                if (secondNumber > 5)
                {
                    finished = true;
                    return;
                }
            }
            else
            {
                finished = true;
                return;
            }
        }
        else
        {
            if (timer.ElapsedMilliseconds <= 500)
            {
                firstNumber++;
                if (firstNumber > 5)
                {
                    finished = true;
                    return;
                }
            }
            else
            {
                finished = true;
                return;
            }
        }
        if (second)
        {
            result = "" + firstNumber + " " + secondNumber;
        }
        else
        {
            result = "" + firstNumber;
        }
        timer.Reset();
        negativeEdge.Start();
    }
}

