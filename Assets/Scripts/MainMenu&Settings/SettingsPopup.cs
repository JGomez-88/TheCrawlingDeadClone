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
}
