using KeepCoding;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class awesomeScript : MonoBehaviour{
    public KMAudio Audio;
    public KMBombInfo bomb;
    public KMSelectable[] btns;
    public TextMesh[] words;
    public Material[] colors;
    public Renderer led;
    private int ledIndex = 0;
    private String[,] groups = new String[5,7]{
            {"Chungus","Swag","Awesome","Based","Balls","Fortnite","Epic"},
            {"Based","Epic","Balls","Swag","Fortnite","Awesome","Chungus"},
            {"Epic","Chungus","Fortnite","Balls","Based","Swag","Awesome"},
            {"Fortnite","Epic","Swag","Based","Chungus","Awesome","Balls"},
            {"Swag","Chungus","Balls","Based","Fortnite","Awesome","Epic"}};
    private String[] correct = new String[7];
    private List<int> chosenWordNums = new List<int>();
    private String correctAnswer = "";
    public Color[] fontColors;
    public AudioClip[] buttonNames;
    static int moduleIdCounter = 1;
    int moduleId;
    private bool colorPicked;
    private bool moduleSolved;
    private int stage = 0;

    void Awake(){
        moduleId = moduleIdCounter++;
        foreach (KMSelectable button in btns){
            KMSelectable pressed = button;
            button.OnInteract += delegate(){pressButton(pressed); return false;};
        }
    }
    
    void Start(){
        if(!colorPicked){
            colorPicked = true;
            Audio.PlaySoundAtTransform("funnysong", transform);
            PickColor();
            DetermineList();
        }
        PickWords();
        DetermineOrder();
    }

    void pressButton(KMSelectable b){
        b.AddInteractionPunch();
        GetComponent<KMAudio>().PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.BigButtonPress, transform);
        if (moduleSolved) return;
        correctAnswer = correct[chosenWordNums[stage]];
        for (int i = 0; i < 3; i++) {
            if (b == btns[i]) Audio.PlaySoundAtTransform(buttonNames[i].name, transform);
        }
        if (b.GetComponentInChildren<TextMesh>().color == fontColors[0] && words[0].color != fontColors[2] && words[1].color != fontColors[2] && words[2].color != fontColors[2]){
            Debug.LogFormat("[Swag Module #{0}] pressed {1}", moduleId, b.GetComponentInChildren<TextMesh>().text);
            if (b.GetComponentInChildren<TextMesh>().text == correctAnswer){
                b.GetComponentInChildren<TextMesh>().color = fontColors[1];
                if (stage < 2) stage++;
                else{
                    Debug.LogFormat("[Swag Module #{0}] congration !!!! your done it", moduleId);
                    GetComponent<KMBombModule>().HandlePass();
                    words[0].text = "cool";
                    words[1].text = "nice";
                    words[2].text = "good job!";
                    StartCoroutine(SolveFlash());
                    moduleSolved = true;
                }
            }else{
                Debug.LogFormat("[Swag Module #{0}] stoopid", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
                b.GetComponentInChildren<TextMesh>().color = fontColors[2];
                StartCoroutine(Strike());
            }
        }
    }

    IEnumerator Strike(){
        yield return new WaitForSeconds(.5f);
        stage = 0;
        chosenWordNums.Clear();
        Start();
    }

    IEnumerator SolveFlash(){
        for (int i = 0; i < 2; i++){
            foreach (TextMesh word in words) word.color = fontColors[1];
            yield return new WaitForSeconds(.5f);
            foreach (TextMesh word in words) word.color = fontColors[0];
            yield return new WaitForSeconds(.5f);
        }
        foreach (TextMesh word in words) word.color = fontColors[1];
    }

    void PickColor(){
        ledIndex = UnityEngine.Random.Range(0,5);
        led.material = colors[ledIndex];
        Debug.LogFormat("[Swag Module #{0}] light is {1}", moduleId, colors[ledIndex].name);
    }

    private int DetermineList(){
        int g;
        //LED not white & lit FRK
        if (ledIndex != 0 && bomb.IsIndicatorOn("FRK")) g=0;
        //LED not orange & even last digit of serial
        else if (ledIndex != 1 && bomb.GetSerialNumberNumbers().Last() % 2 == 0) g=1;
        //LED not green & serial & parallel port
        else if (ledIndex != 2 && bomb.IsPortPresent(Port.Serial) && bomb.IsPortPresent(Port.Parallel)) g=2;
        //LED not red & at least 3 batteries
        else if (ledIndex != 3 && bomb.GetBatteryCount() >= 3) g=3;
        //else
        else g=4;
        for (int i = 0; i < 7; i++) correct[i] = groups[g,i];
        return g;
    }

    void PickWords(){
        for (int i = 0; i < 3; i++){
            int index = UnityEngine.Random.Range(0,7);
                while (chosenWordNums.Contains(index)) index = UnityEngine.Random.Range(0, 7);
            chosenWordNums.Add(index);
            words[i].text = correct[index];
            words[i].color = fontColors[0];
        }
        Debug.LogFormat("[Swag Module #{0}] buttons are {1}, {2} and {3}, being in positions {4}, {5} and {6} of group {7}", moduleId, words[0].text, words[1].text, words[2].text, chosenWordNums[0]+1, chosenWordNums[1]+1, chosenWordNums[2]+1, DetermineList()+1);
    }

    void DetermineOrder(){
        chosenWordNums.ToList();
        chosenWordNums.Sort();
        Debug.LogFormat("[Swag Module #{0}] correct order: {1}, {2}, {3}", moduleId, correct[chosenWordNums[0]], correct[chosenWordNums[1]], correct[chosenWordNums[2]]);
    }
}