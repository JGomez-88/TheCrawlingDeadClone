using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum HostId
{
    Aphid,
    Beetle,
    Caterpillar
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // Static variables
    public int genomePoints = 1500;
    public float genomePointsMult = 0.35f;

    public int aphidCount = 0;
    public int beetleCount = 0;
    public int caterCount = 0;
    public int maxHostCount = 550000;
    public int currentHostCount;

    public float floodingSeverity = 0f;

    public bool isEventTriggered = false;
    public bool inEvent = false;
    public GameEvent currentEvent;

    public bool enableWDLKeyToggle = false;
    public bool tutorialModeOn = false;
    public bool needsToReleaseVariant = false;
    public bool isStatsDashboardOpen = false;

    public CanvasGroup hudInteractable;
    public CanvasGroup traitWebInteractable;

    public int currentDay = 1;
    public int currentMonth = 0;
    public float currentTemp = 15f;
    public float maxTemp = 95f;
    public bool noVariantsLeft = false;
    public int popupGPAward = 500;

    private void Awake()
    {
        instance = this;
        enableWDLKeyToggle = false;
        
        // Difficulty settings adjustments
        if (GlobalSettings.difficulty == GameDifficulty.Easy)
        {
            genomePointsMult = 0.5f;
        }
        else if (GlobalSettings.difficulty == GameDifficulty.Hard)
        {
            genomePointsMult = 0.20f;
        }
        else // Normal difficulty
        {
            genomePointsMult = 0.35f;
        }
    }
    
    public void EnableTutorialMode() => tutorialModeOn = true;
    public void DisableTutorialMode() => tutorialModeOn = false;

    public void EnableWDLKeyToggle() => enableWDLKeyToggle = true;

    public void DisableWDLKeyToggle() 
    { 
        if (tutorialModeOn)
            enableWDLKeyToggle = false; 
    }
    
    public void EnableMainGameInteractables()
    {
        if (!MiniGameHandler.instance.MiniGameTriggerCheck)
        {
            hudInteractable.interactable = true;
            traitWebInteractable.interactable = true;
        }
    }

    public void DisableMainGameInteractables()
    {
        hudInteractable.interactable = false;
        traitWebInteractable.interactable = false;
    }

    public void DisableTimerInteractables()
    {
        hudInteractable.interactable = false;
    }
}
