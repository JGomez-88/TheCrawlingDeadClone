using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntroPopup : MonoBehaviour
{
    [SerializeField]
    private Button WDLButton;

    void Start()
    {
        GameManager.instance.menuOverlay = true;
        WDLButton.interactable = false;
    }

    private void OnDisable()
    {
        GameManager.instance.menuOverlay = false;
        WDLButton.interactable = true;
    }
}
