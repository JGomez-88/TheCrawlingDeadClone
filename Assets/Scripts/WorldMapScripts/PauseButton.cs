using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PauseButton : MonoBehaviour
{
    // variables
    public Button button;
    public bool flickerOn = false;
    private VariantManager variantManager;

    public string keybindName;
    public KeyCode defaultKey;

    private KeyCode savedKey;
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ToggleTimer);
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();

        InvokeRepeating("Flicker", 0, 0.5f);
    }

    void Flicker()
    {
        if (variantManager.variants.Count <= 0) return;

        if (GlobalTimer.Instance.isPaused)
        {
            Color color = button.image.color;

            if (flickerOn)
                color.a = 0.5f; // semi transparent
            else
                color.a = 1f; // full visible

            button.image.color = color;
            flickerOn = !flickerOn;
        }
        else
        {
            Color color = button.image.color;
            color.a = 1;
            button.image.color = color;
            flickerOn = false;
        }
    }

    public void ToggleTimer()
    {
        GlobalTimer.Instance.ToggleTime();
    }
}
