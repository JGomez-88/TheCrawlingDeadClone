using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class Variant
{
    public Dictionary<string, bool> traits;
    
    public float aphidEff;
    public float caterpillarEff;
    public float beetleEff;

    public int variantID;
    public int population = 1000;
    #region Minigame Variables
    public List<GameObject> compatibleMiniGames = new List<GameObject>();
    public float miniGamePopupTimer;
    public float miniGameCountDownDuration = 90f;
    #endregion
    public List<Region> currentOccupiedRegion = new List<Region>();
    public string title;
    public float timeReleased = 0f;
    public Variant(Dictionary<string, bool> currentTraits, float a, float c, float b, int id, string t)
    {
        traits = new Dictionary<string, bool>(currentTraits);
        aphidEff = a;
        caterpillarEff = c;
        beetleEff = b;
        variantID = id;
        title = t;
        
        miniGamePopupTimer = miniGameCountDownDuration;        
    }
}


