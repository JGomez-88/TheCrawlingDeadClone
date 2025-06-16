using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuPopup : MonoBehaviour
{
    public GameObject canvas;

    // Determines whether the settings popup is active.
    private bool isPopupActive = false;
    public void TogglePopup()
    {
        isPopupActive = !isPopupActive;
        canvas.SetActive(isPopupActive);
    }
}
