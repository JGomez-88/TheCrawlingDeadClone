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
    [SerializeField] private InputHandler inputHandler;
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ToggleTimer);
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();

        LoadKeybind();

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

    private void Update()
    {
        LoadKeybind();
        if (Input.GetKeyDown(savedKey) && !MiniGameHandler.instance.miniGameOpen && !inputHandler.IsFocusedOnInput())
        {
            ToggleTimer();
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
}
