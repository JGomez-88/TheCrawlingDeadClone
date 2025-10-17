using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LabManager : MonoBehaviour
{
    [SerializeField] private GameObject webDesignLab;
    [SerializeField] private PolygonCollider2D Region1;
    [SerializeField] private PolygonCollider2D Region2;
    [SerializeField] private PolygonCollider2D Region3;
    [SerializeField] private PolygonCollider2D Region4;
    [SerializeField] private PolygonCollider2D Region5;
    [SerializeField] private PolygonCollider2D Region6;
    [SerializeField] private PolygonCollider2D Region7;
    [SerializeField] private CanvasGroup cg;
    public bool isActive = false;

    public KeyCode defaultKey;
    public string keybindName;
    public GameObject settingsCanvas;
    [SerializeField] private SettingsScript settings;
    private KeyCode savedKey;
    [SerializeField] private InputHandler inputHandler;
    private bool gameWasAlreadyPaused = false;

    void Start()
    {
        webDesignLab.SetActive(false);
        LoadKeybind();
    }

    private void Update()
    {
        /*
        LoadKeybind();
        if (Input.GetKeyDown(savedKey) && GameManager.instance.enableWDLKeyToggle && !MiniGameHandler.instance.miniGameOpen && !inputHandler.IsFocusedOnInput())
        {
            ToggleWaspDesignLab();
            if (GameManager.instance.tutorialModeOn)
            {
                IntroAndTutorialHandler.instance.WDLTutorial();
                GameManager.instance.DisableWDLKeyToggle();
            }

            else
            {
                GameManager.instance.EnableWDLKeyToggle();
            }
        }
        */
    }

    void LoadKeybind()
    {
        if (PlayerPrefs.HasKey(keybindName))
        {
            int savedKeyInt = PlayerPrefs.GetInt(keybindName);

            // Check if the saved integer is within valid KeyCode range (valid values range from 0 to 350, depending on the platform)
            if (Enum.IsDefined(typeof(KeyCode), savedKeyInt))
            {
                savedKey = (KeyCode)savedKeyInt; // Cast the saved integer back to KeyCode enum
            }
            else
            {
                // If the saved key is invalid, fall back to the default key
                Debug.LogWarning($"Invalid keybind in PlayerPrefs: {savedKeyInt}. Using default key.");
                savedKey = defaultKey;
            }
        }
        else
        {
            savedKey = defaultKey;
        }
    }

    public void ToggleWaspDesignLab()
    {
        if(!settingsCanvas.activeSelf)// Disable function while paused
        {
            if(!isActive)
            {
                // Pause if setting is turned on & remember if the game was already paused
                if (settings.pauseWhenWDLIsOpen.isOn)
                {
                    if (GlobalTimer.Instance.isPaused) gameWasAlreadyPaused = true;
                    GlobalTimer.Instance.SetPause(true);
                }

                webDesignLab.SetActive(true);
                ToggleRegionColliders(false);
                isActive = true;
            }
            else{
                CloseWaspDesignLab();
            }
        }
    }

    public void CloseWaspDesignLab()
    {
        // Unpause if setting is turned on, doesnt need to release variant, & game wasnt already paused
        if (settings.pauseWhenWDLIsOpen.isOn && !GameManager.instance.needsToReleaseVariant && !gameWasAlreadyPaused) GlobalTimer.Instance.SetPause(false);

        webDesignLab.SetActive(false);
        ToggleRegionColliders(true);
        isActive = false;
        gameWasAlreadyPaused = false;
    }
    // Disables World Map Region colliders so they dont conflict with trait colliders
    private void ToggleRegionColliders(bool toggle)
    {
        Region1.enabled = toggle;
        Region2.enabled = toggle;
        Region3.enabled = toggle;
        Region4.enabled = toggle;
        Region5.enabled = toggle;
        Region6.enabled = toggle;
        Region7.enabled = toggle;
    }
}
