using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class obamacode : MonoBehaviour{
	public KMAudio Audio;
	public KMBombInfo bomb;
	public KMSelectable obamabutton;
	public KMSelectable alsoobamabutton;
	public Material[] spherelooks;
	public Renderer epicsphere;
	private int sphereIndex = 0;
	static int moduleIdCounter = 1;
	int moduleId;
	private bool moduleSolved;
    private bool otopa;
    private int whentopress;
    private string wheichbutton;

	void Awake(){
		moduleId = moduleIdCounter++;
		obamabutton.OnInteract += delegate () {
			PressObamaButton();
			return false;
		};
		alsoobamabutton.OnInteract += delegate () {
			PressAlsoObamaButton();
			return false;
		};
	}

	void Start()
	{
		{
			PickSphereTexture();
			WhichButton();
		}
	}
	void PressObamaButton(){
		Debug.LogFormat ("[obama module #{0}] you pressed the otopa buttom it says " + obamabutton.GetComponentInChildren<TextMesh>().text, moduleId);
        if (otopa){
            if (bomb.GetFormattedTime().Last().ToString() == whentopress.ToString()){
                Debug.LogFormat("[obama module #{0}] YOU ARE SMART !!!!!!!!!!!!", moduleId);
                GetComponent<KMBombModule>().HandlePass();
            }
            else{
                Debug.LogFormat("[obama module #{0}] right butt wrogn time", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
            }
        }else{
            if (bomb.GetFormattedTime().Last().ToString() == whentopress.ToString()){
                Debug.LogFormat("[obama module #{0}] right teim wrogn butt on", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
            }else{
                Debug.LogFormat("[obama module #{0}] no dumb bad wrong", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
            }
        }
	}
	void PressAlsoObamaButton(){
		Debug.LogFormat ("[obama module #{0}] your pressed the the botm button0 it %saysaysyieuxwrn  " + alsoobamabutton.GetComponentInChildren<TextMesh>().text + " and your gay", moduleId);
        if (!otopa){
            if (bomb.GetFormattedTime().Last().ToString() == whentopress.ToString()){
                Debug.LogFormat("[obama module #{0}] YOU ARE SMART !!!!!!!!!!!!", moduleId);
                GetComponent<KMBombModule>().HandlePass();
            }
            else{
                Debug.LogFormat("[obama module #{0}] right butt wrogn time", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
            }
        }else{
            if (bomb.GetFormattedTime().Last().ToString() == whentopress.ToString()){
                Debug.LogFormat("[obama module #{0}] right teim wrogn butt on", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
            }else{
                Debug.LogFormat("[obama module #{0}] no dumb bad wrong", moduleId);
                GetComponent<KMBombModule>().HandleStrike();
            }
        }
    }
	void PickSphereTexture(){
		sphereIndex = UnityEngine.Random.Range(0,4);
		epicsphere.material = spherelooks[sphereIndex];
		Debug.LogFormat ("[obama module #{0}] the sphere is {1}", moduleId, spherelooks[sphereIndex].name);
	}
	void WhichButton(){
		Debug.LogFormat ("[obama module #{0}] the cereal numebr is " + bomb.GetSerialNumber (), moduleId);
        Debug.LogFormat ("[obama module #{1}] last diget is {0}", bomb.GetSerialNumberNumbers ().Last(), moduleId);
        otopa = bomb.GetSerialNumberNumbers().Last() % 2 == 0;
        if (bomb.IsPortPresent("Serial")){
            otopa = !otopa;
            Debug.LogFormat("[obama module #{0}] but there a serial ports so you press the other one !!!!!!!!!!!! ", moduleId);
        }
        switch (sphereIndex){
            case 0:
                whentopress = 5;
                break;
            case 1:
                whentopress = 9;
                break;
            case 2:
                whentopress = 7;
                break;
            case 3:
                whentopress = 3;
                break;
        }
        whentopress += bomb.GetBatteryCount();
        whentopress -= bomb.GetBatteryHolderCount();
        whentopress *= bomb.GetPortPlateCount();
        whentopress %= 10;
        wheichbutton = otopa ? "obama" : "also obama";
        Debug.LogFormat("[obama module #{0}] pres {2} thwen the thing is ends with {1}", moduleId, whentopress, wheichbutton);
    }
}
//obama buttosn klabel (obama) or [also obama]
//last serial is even peresss top
//odd bottom
//if there cereal port prerss the other one
//sphere tell when ppress eggwork addnumber (start form 0 do no tuse th elast serial thing)
//bedrock joergen - 3
//revager - 5
//goku - 7
//le monke - le monke i mean 9
//plus numebr of bateries minsu numebr of holder
//mutlipication by the the pot plates number 
//moudleo 10 absoliute valeu
//perss button when last timer digit is thata