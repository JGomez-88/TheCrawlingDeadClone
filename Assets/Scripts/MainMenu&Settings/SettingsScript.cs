using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class SettingsScript : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider volumeSlider;
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public Toggle pauseWhenWDLIsOpen;

    public TMP_InputField keybind1; // Pause Simulation - Space
    public TMP_InputField keybind2; // Open Wasp Design Lab - Tab
    public TMP_InputField keybind3; // Quit to Main Menu - Escape - TEMPORARILY HIDDEN, AS IT CAUSES CONFLICTS
    public TMP_InputField keybind4; // 1x Simulation Speed - Alpha1
    public TMP_InputField keybind5; // 2x Simulation Speed - Alpha2
    public TMP_InputField keybind6; // 3x Simulation Speed - Alpha3

    public Button keybind1Button;
    public Button keybind2Button;
    public Button keybind3Button;
    public Button keybind4Button;
    public Button keybind5Button;
    public Button keybind6Button;
    public Button resetButton;

    private Resolution[] resolutions;
    private int initialResolutionIndex;
    private KeyCode boundKey1, boundKey2, boundKey3, boundKey4, boundKey5, boundKey6;

    private bool waitingForKey = false;
    private TMP_InputField currentInputField;
    private Action<KeyCode> onKeyDetected;

    // Filter only 16:9 resolutions
    private void PopulateResolutions()
    {
        Resolution[] allResolutions = Screen.resolutions;
        List<Resolution> validResolutions = new List<Resolution>();
        List<string> options = new List<string>();

        for (int i = 0; i < allResolutions.Length; i++)
        {
            Resolution res = allResolutions[i];
            if (res.width * 9 != res.height * 16)
                continue;

            string option = res.width + "x" + res.height;
            if (options.Contains(option))
                continue;  // Skip duplicate resolutions

            validResolutions.Add(res);
            options.Add(option);

            // Set 1920x1080 as default (if it exists)
            if (res.width == 1920 && res.height == 1080)
            {
                initialResolutionIndex = validResolutions.Count - 1;
            }
            // Otherwise, use the current resolution
            else if (res.width == Screen.currentResolution.width &&
                    res.height == Screen.currentResolution.height)
            {
                initialResolutionIndex = validResolutions.Count - 1;
            }
        }
        resolutions = validResolutions.ToArray();
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    void Start()
    {
       // PopulateResolutions();
        LoadSettings();

        resetButton.onClick.AddListener(ResetSettings);

        volumeSlider.onValueChanged.AddListener(delegate
        {
            SetGameVolume();
            PlayerPrefs.SetFloat("Volume", volumeSlider.value);
            PlayerPrefs.Save();
        });
        /*
        resolutionDropdown.onValueChanged.AddListener(delegate
        {
            SetGameResolution();
            PlayerPrefs.SetInt("Resolution", resolutionDropdown.value);
            PlayerPrefs.Save();
        });
        fullscreenToggle.onValueChanged.AddListener(delegate
        {
            SetGameResolution();
            PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);
            PlayerPrefs.Save();
        });
        */

        pauseWhenWDLIsOpen.onValueChanged.AddListener(delegate
        {
            PlayerPrefs.SetInt("PauseWhenWDLIsOpen", pauseWhenWDLIsOpen.isOn ? 1 : 0);
            PlayerPrefs.Save();
        });

        // Keybinds
        /*
        keybind1Button.onClick.AddListener(() => StartKeyBinding(keybind1, key =>
        {
            boundKey1 = key;
            PlayerPrefs.SetInt("Keybind1", (int)key);
            PlayerPrefs.Save();
        }));
        keybind2Button.onClick.AddListener(() => StartKeyBinding(keybind2, key =>
        {
            boundKey2 = key;
            PlayerPrefs.SetInt("Keybind2", (int)key);
            PlayerPrefs.Save();
        }));
        keybind3Button.onClick.AddListener(() => StartKeyBinding(keybind3, key =>
        {
            boundKey3 = key;
            PlayerPrefs.SetInt("Keybind3", (int)key);
            PlayerPrefs.Save();
        }));
        keybind4Button.onClick.AddListener(() => StartKeyBinding(keybind4, key =>
        {
            boundKey4 = key;
            PlayerPrefs.SetInt("Keybind4", (int)key);
            PlayerPrefs.Save();
        }));
        keybind5Button.onClick.AddListener(() => StartKeyBinding(keybind5, key =>
        {
            boundKey5 = key;
            PlayerPrefs.SetInt("Keybind5", (int)key);
            PlayerPrefs.Save();
        }));
        keybind6Button.onClick.AddListener(() => StartKeyBinding(keybind6, key =>
        {
            boundKey6 = key;
            PlayerPrefs.SetInt("Keybind6", (int)key);
            PlayerPrefs.Save();
        }));
        */
        SetGameVolume();
        //SetGameResolution();
    }

    void Update()
    {
        if (waitingForKey)
        {
            if (Input.anyKeyDown)
            {
                foreach (KeyCode kcode in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKeyDown(kcode))
                    {
                        waitingForKey = false;
                        onKeyDetected?.Invoke(kcode);
                        currentInputField.text = GetDisplayName(kcode);
                        break;
                    }
                }
            }
        }
    }

    void StartKeyBinding(TMP_InputField inputField, Action<KeyCode> callback)
    {
        waitingForKey = true;
        currentInputField = inputField;
        onKeyDetected = callback;
        inputField.text = "Press any key...";
    }

    public void ResetSettings()
    {
        volumeSlider.value = 0.75f;
        //resolutionDropdown.value = initialResolutionIndex;
        //fullscreenToggle.isOn = true;
        pauseWhenWDLIsOpen.isOn = true;

        /*
        boundKey1 = KeyCode.Space;
        boundKey2 = KeyCode.Tab;
        boundKey3 = KeyCode.Escape;
        boundKey4 = KeyCode.Alpha1;
        boundKey5 = KeyCode.Alpha2;
        boundKey6 = KeyCode.Alpha3;

        keybind1.text = GetDisplayName(boundKey1);
        keybind2.text = GetDisplayName(boundKey2);
        keybind3.text = GetDisplayName(boundKey3);
        keybind4.text = GetDisplayName(boundKey4);
        keybind5.text = GetDisplayName(boundKey5);
        keybind6.text = GetDisplayName(boundKey6);
        */

        SetGameVolume();
        //SetGameResolution();
        
        /*
        PlayerPrefs.SetInt("Keybind1", (int)boundKey1);
        PlayerPrefs.SetInt("Keybind2", (int)boundKey2);
        PlayerPrefs.SetInt("Keybind3", (int)boundKey3);
        PlayerPrefs.SetInt("Keybind4", (int)boundKey4);
        PlayerPrefs.SetInt("Keybind5", (int)boundKey5);
        PlayerPrefs.SetInt("Keybind6", (int)boundKey6);
        */
        PlayerPrefs.SetInt("PauseWhileWDLIsOpen", pauseWhenWDLIsOpen.isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 0.75f);
        //resolutionDropdown.value = PlayerPrefs.HasKey("Resolution") ? PlayerPrefs.GetInt("Resolution") : initialResolutionIndex;
        //fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        pauseWhenWDLIsOpen.isOn = PlayerPrefs.GetInt("PauseWhileWDLIsOpen", 1) == 1;

        /*
        boundKey1 = (KeyCode)PlayerPrefs.GetInt("Keybind1", (int)KeyCode.Space);
        boundKey2 = (KeyCode)PlayerPrefs.GetInt("Keybind2", (int)KeyCode.Tab);
        boundKey3 = (KeyCode)PlayerPrefs.GetInt("Keybind3", (int)KeyCode.Escape);
        boundKey4 = (KeyCode)PlayerPrefs.GetInt("Keybind4", (int)KeyCode.Alpha1);
        boundKey5 = (KeyCode)PlayerPrefs.GetInt("Keybind5", (int)KeyCode.Alpha2);
        boundKey6 = (KeyCode)PlayerPrefs.GetInt("Keybind6", (int)KeyCode.Alpha3);

        keybind1.text = GetDisplayName(boundKey1);
        keybind2.text = GetDisplayName(boundKey2);
        keybind3.text = GetDisplayName(boundKey3);
        keybind4.text = GetDisplayName(boundKey4);
        keybind5.text = GetDisplayName(boundKey5);
        keybind6.text = GetDisplayName(boundKey6);
        */
    }

    private void SetGameVolume()
    {
        AudioListener.volume = volumeSlider.value;
    }

    private void SetGameResolution()
    {
        // Use the resolution from the filtered list and set fullscreen based on the toggle.
        Resolution selectedResolution = resolutions[resolutionDropdown.value];
        Screen.SetResolution(selectedResolution.width, selectedResolution.height, fullscreenToggle.isOn);
    }
    
    // Convert Alpha keycodes to their corresponding digit string (e.g., Alpha1 -> "1")
    private string GetDisplayName(KeyCode key)
    {
        if(key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
        {
            int digit = key - KeyCode.Alpha0;
            return digit.ToString();
        }
        return key.ToString();
    }
}
