using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SettingsPopup : MonoBehaviour
{
    public GameObject settingsCanvas;
    public string keybindName;
    public KeyCode defaultKey;
    private KeyCode savedKey;
    [SerializeField] private GameObject quitWarning;

    // Determines whether the settings popup is active.
    private bool isPopupActive = false;

    void Start()
    {
        //LoadKeybind();
    }

    private void Update()
    {
        LoadKeybind();
        if (Input.GetKeyDown(savedKey))
        {
            TogglePopup();
        }
    }

    public void TogglePopup()
    {
        if (isPopupActive)
        {
            quitWarning.SetActive(false);
        }
        isPopupActive = !isPopupActive;
        settingsCanvas.SetActive(isPopupActive);

        // Pause game if the popup is active, resume otherwise.
        Time.timeScale = isPopupActive ? 0f : 1f;
    }

    public void QuitGame()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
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
}
