using System.Collections.Generic;
using System.Diagnostics;

public interface IGGSTReader
{
    Stopwatch timer { get; set; }
    Stopwatch negativeEdge { get; set; }
    string result { get; set; }
    bool started { get; set; }
    bool finished { get; set; }
    Dictionary<string, char> answers { get; set; }
    void Press();
    void Release();
    void Restart();
}
