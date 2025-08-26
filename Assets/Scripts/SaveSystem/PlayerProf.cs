using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct wasp
{
    public string name;
    public float a;
    public float b;
    public float c;
    public int[] pop;
    public int[] location;
    public bool[] abilities;
}


[System.Serializable]
public struct reg
{
    public int aphidCount;
    public int beetleCount;
    public int caterCount;
}



[System.Serializable]
public class PlayerProf
{
    // Basic Info

    public int difficulty;
    public int loaded;
    public bool cantLoad;
 

    // Wasp data
    public List<wasp> wasps;
    
    // Region Data
    public reg[] region;

    // Game Manager Values
    public int currPoints;
    public float multi;

    public int aphidCount;
    public int beetleCount;
    public int caterCount;
    public int maxHostCount;
    public int currentHostCount;

    public float currTemp;
    public float maxTemp;

    public float floodingSeverity;

    public bool enableWDLKeyToggle;
    public bool tutorialModeOn;
    public bool needsToReleaseVariant;
    public bool isStatsDashboardOpen;

    public int currDay;
    public int currMonth;

    public bool noVariantsLeft;
    public int popupGPAward;


    /*
      Values not needed at momment
    public bool isEventTriggered = false;
    public bool inEvent = false;
    public GameEvent currentEvent;


    public CanvasGroup hudInteractable;
    public CanvasGroup traitWebInteractable;
    */


}



