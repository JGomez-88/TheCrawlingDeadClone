using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class MiniGameHandler : MonoBehaviour
{
    public GameObject tv;
    [Header("Minigames Container")]
    public List<GameObject> minigames;
    
    [Header("Minigames Alert Popup")]
    public GameObject[] popups;

    public static MiniGameHandler instance;

    [Header("Current Variant Tracker")]
    public GameObject currentMiniGame;
    public Variant variant;
    public bool MiniGameTriggerCheck = false;
    public bool miniGameOpen = false;
    public CanvasGroup hudInteractable;
    public CanvasGroup traitWebInteractable;
    [SerializeField] private HighScoreManager highScoreManager;

    private void Awake()
    {
        instance = this;
    }
    public void OpenAlert(int popup, GameObject miniGame, Variant variant)
    {
        if (!popups[popup].activeSelf)
        {
            PopUpHandler handlerScript = popups[popup].GetComponent<PopUpHandler>();
            handlerScript.variant = variant;
            handlerScript.currentMiniGame = miniGame;
            popups[popup].SetActive(true);
            
        }
    }

    public void OpenMiniGame()
    {
        // First, reset highscore alerts in case they were left active previously
        highScoreManager.resetHighScorePopups();
        
        // Then, launch the minigame
        currentMiniGame.SetActive(true);
        miniGameOpen = true;
        Debug.Log("Opening Minigame: " + currentMiniGame);
    }
    public void EnableMainGameInteractables()
    {
        hudInteractable.interactable = true;
        traitWebInteractable.interactable = true;
    }

    public void DisableMainGameInteractables()
    {
        hudInteractable.interactable = false;
        traitWebInteractable.interactable = false;
    }
}
