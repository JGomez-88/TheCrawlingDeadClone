using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    public int currentHostCount = 550000;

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

    public bool load = false;
    public bool doAutoSave = true;
    [SerializeField]
    private RegionInfoBox regions;
    private bool canSave = false;
    
    public bool menuOverlay = false;

    private void Awake()
    {
        instance = this;
        enableWDLKeyToggle = false;

        //SaveData.current = (SaveData)SerializationManager.Load(Application.persistentDataPath + "/saves/cSave.save");
        
        if (SaveData.current == null)
        {
            SaveData.current = SaveData.curr;
        }

     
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

        /*
        if (doAutoSave == true)
        {
            startAutoSave();
        }
        */

        if (SaveData.current.prof.loaded == 1)
        {
            Debug.Log("LOADING DATA");
            StartCoroutine(startLoad());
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

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus == false && canSave == true)
        {
            OnSave();
            Debug.Log("Saving now");
        }
    }

    IEnumerator startLoad()
    {
        Debug.Log("START LOAD");
        yield return new WaitForSeconds(2.5f);
        OnLoad();
        SaveData.current.setUnLoad();
    }

    IEnumerator autosave()
    {
        Debug.Log("START AUTO - SAVE");
        int i = 0;
        while (true)
        {
            yield return new WaitForSeconds(1f);

            if (i % 60 == 0)
            {
                Debug.Log((i / 60) + " minutes");
            }

            i++;

            if (i >= 120 )
            {
                OnSave();
                Debug.Log("Saving now");
                i = 0;
            }
        }
        
    }

    public void startAutoSave()
    {
        StartCoroutine(autosave());
        canSave = true;
    }

    public void OnSave()
    {

        for (int i = 0; i < 7; i++)
        {
            regions.regions[i].SaveWaspCounts();
            regions.regions[i].SaveHostCounts();
        }

        for (int i = 0; i < VariantManager.instance.variants.Count; i++)
        {
            SaveData.current.prof.wasps[i].pop[0] = VariantManager.instance.variants[i].population;
        }

        SaveData.current.saveGame();
        // Serialize new Data
        SerializationManager.Save("cSave", SaveData.current);
    }

    public void OnLoad()
    {
        SaveData.current = (SaveData)SerializationManager.Load(Application.persistentDataPath + "/saves/cSave.save");

        load = true;

        // Unload old wasps and region data
        VariantManager.instance.UnloadVariant();

        for (int i = 0; i < 7; i++)
        {
            regions.regions[i].DestroyParticle();
            regions.regions[i].UnloadWaspCounts();
        }

        VariantManager.instance.RemoveVariantFromScrollView();

        // Turn off Events

        EventsManager.instance.endEvent();

        // load wasp data

        int len = SaveData.current.prof.wasps.Count;
        wasp temp = new wasp();
        for (int i = 0; i < len; i++)
        {
            if (SaveData.current.prof.wasps[i].name.Length != 0)
            {
                Debug.Log(SaveData.current.prof.wasps[i].name);
            }
            // "create loaded wasps" with current wasp and do image data
            temp = SaveData.current.prof.wasps[i];
            VariantManager.instance.LoadVariant(temp, regions.regions);
            VariantManager.instance.AddVariantToScrollView();

            for (int j = 0; j < 7; j++)
            {
                //Debug.Log(temp.location[j]);
                if (temp.location[j] > 0)
                {
                    regions.LoadVariant(i, j, regions.regions[j]);
                }
                
            }
        }

        // load region data

        for (int i = 0; i < 7; i++)
        {
            regions.regions[i].LoadHostCounts();
        }

        // load game manager data

        genomePoints =  SaveData.current.prof.currPoints;
        genomePointsMult = SaveData.current.prof.multi;

        aphidCount = SaveData.current.prof.aphidCount;
        beetleCount = SaveData.current.prof.beetleCount;
        caterCount = SaveData.current.prof.caterCount;
        maxHostCount = SaveData.current.prof.maxHostCount;
        currentHostCount = SaveData.current.prof.currentHostCount;

        currentTemp = SaveData.current.prof.currTemp;
        maxTemp = SaveData.current.prof.maxTemp;

        floodingSeverity = SaveData.current.prof.floodingSeverity;

        enableWDLKeyToggle = SaveData.current.prof.enableWDLKeyToggle;
        tutorialModeOn = SaveData.current.prof.tutorialModeOn;
        needsToReleaseVariant = SaveData.current.prof.needsToReleaseVariant;
        isStatsDashboardOpen = SaveData.current.prof.isStatsDashboardOpen;

        currentDay = SaveData.current.prof.currDay;
        currentMonth = SaveData.current.prof.currMonth;

        noVariantsLeft = SaveData.current.prof.noVariantsLeft;
        popupGPAward = SaveData.current.prof.popupGPAward;

        load = false;
    }
}
