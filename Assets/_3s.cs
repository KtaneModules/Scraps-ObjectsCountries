using Wawa.Extensions;
﻿using Wawa.Modules;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class _3s:ModdedModule{

    public _3sCharacter[]roster;
    public _3sCharacter p1char,p2char;
    public Texture[]p1Anim,p2Anim;
    public MeshRenderer p1portrait,p1nameBanner,p2portrait,p2nameBanner;
    public Transform p1Circle,p2Circle;
    public KMSelectable[]directions,buttons;
    public GameObject p1super,p2super;
    public TextMesh p1superName,p2superName;
    private bool p1charSelected=false,p1superSelected=false,p2charSelected=false,p2superSelected=false;
    private enum RomanNumeral{I,II,III};
    public KMRuleSeedable rs;
    public KMBombInfo bomb;
    private string[]characterNames=new string[]{
        "Yang",
        "Ken",
        "Alex",
        "Twelve",
        "Hugo",
        "Sean",
        "Makoto",
        "Elena",
        "Ibuki",
        "Chun-Li",
        "Dudley",
        "Necro",
        "Q",
        "Oro",
        "Urien",
        "Remy",
        "Ryu",
        "Akuma",
        "Yun"
    };
    string[][]supers=new string[][]{
        new string[]{"Raishin Mahhaken","Tenshin Senkyuutai","Sei-ei Enbu"},
        new string[]{"Shoryureppa","Shinryuken","Shippu Jinraikyaku"},
        new string[]{"Hyper Bomb","Boomerang Raid","Stun Gun Headbutt"},
        new string[]{"X.N.D.L.","X.F.L.A.T.","X.C.O.P.Y."},
        new string[]{"Gigas Breaker","Megaton Press","Hammer Frenzy"},
        new string[]{"Hadou Burst","Shoryuu Cannon","Hyper Tornado"},
        new string[]{"Seichusen Godanzuki","Abare Tosanami","Tanden Renki"},
        new string[]{"Spinning Beat","Brave Dance","Healing"},
        new string[]{"Kasumi Suzaku","Yoroi Dooshi","Yami Shigure"},
        new string[]{"Kikosho","Houyoku-Sen","Tensei Ranka"},
        new string[]{"Rocket Upper","Rolling Thunder","Corkscrew Blow"},
        new string[]{"Magnetic Storm","Slam Dance","Electric Snake"},
        new string[]{"Critical Combo Attack","Deadly Double Combination","Total Destruction"},
        new string[]{"Kishin Riki","Yagyou Dama","Tengu Stone"},
        new string[]{"Tyrant Slaughter","Temporal Thunder","Aegis Reflector"},
        new string[]{"Light of Justice","Supreme Rising Rage Flash","Blue Nocturne"},
        new string[]{"Shinku Hadoken","Shin Shoryuken","Denjin Hadoken"},
        new string[]{"Messatsu Gouhadou","Messatsu Goushoryu","Messatsu Gourasen"},
        new string[]{"You-hou","Sourai Rengeki","Gen'ei-jin"}
    };
    private string[]charsCopy=new string[]{
        "Yang",
        "Ken",
        "Alex",
        "Twelve",
        "Hugo",
        "Sean",
        "Makoto",
        "Elena",
        "Ibuki",
        "Chun-Li",
        "Dudley",
        "Necro",
        "Q",
        "Oro",
        "Urien",
        "Remy",
        "Ryu",
        "Akuma",
        "Yun"
    };
    private int currentSAp1=0,currentSAp2=0,correctSAp1,correctSAp2;
    private string[][]p1CharSets=new string[][]{
        new string[]{},
        new string[]{},
        new string[]{},
        new string[]{},
        new string[]{}
    };
	void Start(){
	    var rnd=rs.GetRNG();
	    string[]tempList;
	    for(int i=0;i<5;i++){
	        rnd.ShuffleFisherYates(charsCopy);
            tempList=charsCopy.Skip(0).Take(10).ToArray();
            p1CharSets[i]=tempList;
	    }
	    int SNrow=bomb.GetSerialNumberNumbers().Last()/2;
	    int batteriesRow=Mathf.Clamp(bomb.GetBatteryCount(),0,4);
	    string[]p1Chars;
	    if(SNrow==batteriesRow){
	        p1Chars=p1CharSets[SNrow].Intersect(p1CharSets[(SNrow+1)%5]).ToArray();
	    }else{
	        p1Chars=p1CharSets[SNrow].Intersect(p1CharSets[batteriesRow]).ToArray();
	    }
	    Log("The characters that player 1 can select are: "+String.Join(", ",p1Chars));
	    int p1button=(bomb.GetPortPlateCount()+bomb.GetPortCount())%6;
	    int p2button=(bomb.GetPortPlateCount()-bomb.GetPortCount()+6)%6;
	    Log("Button "+p1button+" should be used to select the character.");
	    foreach(string[]superArt in supers)
	        rnd.ShuffleFisherYates(superArt);
        StartCoroutine(circleAnim(p1Circle.GetComponent<MeshRenderer>(),p1Anim));
        StartCoroutine(circleAnim(p2Circle.GetComponent<MeshRenderer>(),p2Anim));
        directions[0].Set(onInteract:()=>{
            if(!p1charSelected){
                if(Array.IndexOf(roster,p1char)==17)
                    p1char=roster[2];
                else if(Array.IndexOf(roster,p1char)==18)
                    p1char=roster[0];
                else if(Array.IndexOf(roster,p1char)==16)
                    p1char=roster[1];
                else p1char=roster[(Array.IndexOf(roster,p1char)+3)%19];
                p1Circle.position=p1char.transform.position;
                p1portrait.material.mainTexture=p1char.portrait;
                p1nameBanner.material.mainTexture=p1char.nameBanner;
            }else if(!p1superSelected){
                currentSAp1=(currentSAp1+2)%3;
                p1superName.text=""+((RomanNumeral)currentSAp1)+": "+p1char.superArtsEN[currentSAp1];
            }else if(!p2charSelected){
                if(Array.IndexOf(roster,p2char)==17)
                    p2char=roster[2];
                else if(Array.IndexOf(roster,p2char)==18)
                    p2char=roster[0];
                else if(Array.IndexOf(roster,p2char)==16)
                    p2char=roster[1];
                else p2char=roster[(Array.IndexOf(roster,p2char)+3)%19];
                p2Circle.position=p2char.transform.position;
                p2portrait.material.mainTexture=p2char.portrait;
                p2nameBanner.material.mainTexture=p2char.nameBanner;
            }else if(!p2superSelected){
                currentSAp2=(currentSAp2+2)%3;
                p2superName.text=""+((RomanNumeral)currentSAp2)+": "+p2char.superArtsEN[currentSAp2];
            }
        });
        directions[1].Set(onInteract:()=>{
            if(!p1charSelected){
                p1char=roster[(Array.IndexOf(roster,p1char)+18)%19];
                p1Circle.position=p1char.transform.position;
                p1portrait.material.mainTexture=p1char.portrait;
                p1nameBanner.material.mainTexture=p1char.nameBanner;
            }else if(p1superSelected&&!p2charSelected){
                p2char=roster[(Array.IndexOf(roster,p2char)+18)%19];
                p2Circle.position=p2char.transform.position;
                p2portrait.material.mainTexture=p2char.portrait;
                p2nameBanner.material.mainTexture=p2char.nameBanner;
            }
        });
        directions[2].Set(onInteract:()=>{
            if(!p1charSelected){
                p1char=roster[(Array.IndexOf(roster,p1char)+1)%19];
                p1Circle.position=p1char.transform.position;
                p1portrait.material.mainTexture=p1char.portrait;
                p1nameBanner.material.mainTexture=p1char.nameBanner;
            }else if(p1superSelected&&!p2charSelected){
                p2char=roster[(Array.IndexOf(roster,p2char)+1)%19];
                p2Circle.position=p2char.transform.position;
                p2portrait.material.mainTexture=p2char.portrait;
                p2nameBanner.material.mainTexture=p2char.nameBanner;
            }
        });
        directions[3].Set(onInteract:()=>{
            if(!p1charSelected){
                if(Array.IndexOf(roster,p1char)==2)
                    p1char=roster[17];
                else if(Array.IndexOf(roster,p1char)==0)
                    p1char=roster[18];
                else if(Array.IndexOf(roster,p1char)==1)
                    p1char=roster[16];
                else p1char=roster[(Array.IndexOf(roster,p1char)+16)%19];
                p1Circle.position=p1char.transform.position;
                p1portrait.material.mainTexture=p1char.portrait;
                p1nameBanner.material.mainTexture=p1char.nameBanner;
            }else if(!p1superSelected){
                currentSAp1=(currentSAp1+1)%3;
                p1superName.text=""+((RomanNumeral)currentSAp1)+": "+p1char.superArtsEN[currentSAp1];
            }else if(!p2charSelected){
                if(Array.IndexOf(roster,p2char)==2)
                    p2char=roster[17];
                else if(Array.IndexOf(roster,p2char)==0)
                    p2char=roster[18];
                else if(Array.IndexOf(roster,p2char)==1)
                    p2char=roster[16];
                else p2char=roster[(Array.IndexOf(roster,p2char)+16)%19];
                p2Circle.position=p2char.transform.position;
                p2portrait.material.mainTexture=p2char.portrait;
                p2nameBanner.material.mainTexture=p2char.nameBanner;
            }else if(!p2superSelected){
                currentSAp2=(currentSAp2+1)%3;
                p2superName.text=""+((RomanNumeral)currentSAp2)+": "+p2char.superArtsEN[currentSAp2];
            }
        });

        foreach(KMSelectable button in buttons){//if i use a for loop, the variable i will be 6 when logging
            button.Set(onInteract:()=>{
                if(!p1charSelected){
                    if(!p1Chars.Contains(p1char.nameEN)){
                        Strike("Tried to select "+p1char.nameEN+" with button "+Array.IndexOf(buttons,button)+", incorrect character.");
                    }else if(Array.IndexOf(buttons,button)!=p1button){
                        Strike("Tried to select "+p1char.nameEN+" with button "+Array.IndexOf(buttons,button)+", incorrect button.");
                    }else{
                        p1charSelected=true;
                        p1super.SetActive(true);
                        p1superName.text="I: "+p1char.superArtsEN[0];
                        Log("Selected "+p1char.nameEN+" for player 1.");
	                    if(SNrow==batteriesRow){
	                        correctSAp1=(p1CharSets[SNrow].Union(p1CharSets[(SNrow+1)%5]).Count())%3;
	                    }else{
	                        correctSAp1=(p1CharSets[SNrow].Union(p1CharSets[batteriesRow]).Count())%3;
	                    }
                        Log("The correct Super Art is "+((RomanNumeral)correctSAp1)+": "+p1char.superArtsEN[correctSAp1]);
                    }
                }else if(!p1superSelected){
                    if(currentSAp1==correctSAp1){
                        p1superSelected=true;
                        Log("Correct Super Art selected.");
                    }else{
                        Strike("Tried to select "+((RomanNumeral)currentSAp1)+": "+p1char.superArtsEN[currentSAp1]+", incorrect.");
                    }
                }else if(!p2charSelected){
                    p2charSelected=true;
                    p2super.SetActive(true);
                    p2superName.text="I: "+p2char.superArtsEN[0];
                    Log("Selected "+p2char.nameEN+" for player 2 using button "+Array.IndexOf(buttons,button)+".");
                }else if(!p2superSelected){
                    p2superSelected=true;
                    Log("Selected "+p2superName.text+" for player 2's Super Art.");
                    Solve("Selected both characters and Super Arts successfully.");
                }
            });
        }
	}

	private IEnumerator circleAnim(MeshRenderer circle,Texture[]frames){
        while(true){
            circle.material.mainTexture=frames[0];
            yield return new WaitForSeconds(.1f);
            circle.material.mainTexture=frames[1];
            yield return new WaitForSeconds(.1f);
            circle.material.mainTexture=frames[2];
            yield return new WaitForSeconds(.1f);
            circle.material.mainTexture=frames[3];
            yield return new WaitForSeconds(.1f);
        }
	}
}