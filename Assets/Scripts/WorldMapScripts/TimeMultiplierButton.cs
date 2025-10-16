using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeMultiplierButton : MonoBehaviour
{
    // variables
    public Button button;
    public float mult = 1f;

    public string keybindName;
    public KeyCode defaultKey;
    public Image highlight1x;
    public Image highlight2x;
    public Image highlight3x;

    private KeyCode savedKey;
    private AudioManager audioManager;
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private GameObject settingsCanvas;

    void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
        button = GetComponent<Button>();
        button.onClick.AddListener(ChangeMult);

        LoadKeybind();
    }

    private void OnMouseDown()
    {
        ChangeMult();
        audioManager.PlayChangeSpeedSound();
    }

    public void ChangeMult()
    {
        GlobalTimer.Instance.mult = mult;

        // if game is paused, make it so that it unpauses it
        if (GlobalTimer.Instance.isPaused)
        {
            GlobalTimer.Instance.ToggleTime();
        }

        // Update Highlight Outline
        disableAllHighlights();
        // NOTE: If the multiplier values are changed in the Unity editor, change these values to match them
        if (mult == 1f) highlight1x.gameObject.SetActive(true);
        else if (mult == 3f) highlight2x.gameObject.SetActive(true);
        else if (mult == 6f) highlight3x.gameObject.SetActive(true);
        Debug.Log("Button pressed");

    }

    private void Update()
    {
        LoadKeybind();
        if (Input.GetKeyDown(savedKey) && !MiniGameHandler.instance.miniGameOpen && !inputHandler.IsFocusedOnInput() && !settingsCanvas.activeSelf)
        {
            ChangeMult();
            audioManager.PlayChangeSpeedSound();
        }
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

    void disableAllHighlights()
    {
        highlight1x.gameObject.SetActive(false);
        highlight2x.gameObject.SetActive(false);
        highlight3x.gameObject.SetActive(false);
    }
}