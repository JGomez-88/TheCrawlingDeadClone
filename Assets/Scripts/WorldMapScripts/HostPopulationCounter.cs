using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HostPopulationCounter : MonoBehaviour
{
    // variables
    public TextMeshProUGUI textMeshPro;
    public Image fillImage;
    public Button button;
    public GameObject statsDashboard;

    // current value that dictates how much the button is filled (0 to 1)
    [Range(0, 1)]
    public float fillValue = 1f;
    private double percent = 0.0;

    private void Start()
    {
        textMeshPro = GetComponentInChildren<TextMeshProUGUI>();
        textMeshPro.text = GameManager.instance.currentHostCount.ToString();

        UpdateFillValue();
        //button = GetComponent<Button>();
        //button.onClick.AddListener(ToggleStatsDashboard);
    }

    private void Update()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = fillValue;
        }

        UpdateFillValue();
        percent = ((double)GameManager.instance.currentHostCount / GameManager.instance.maxHostCount)* 100;
        UpdateTextValue(percent.ToString("n2") + "%");
    }

    
    public void ToggleStatsDashboard()
    {
        // if time is going and stats dashboard is not open THEN pause otherwise don't do anything
        if (!GlobalTimer.Instance.isPaused && !GameManager.instance.isStatsDashboardOpen)
        {
            GlobalTimer.Instance.SetPause(true);
        }
        else if (GlobalTimer.Instance.isPaused && GameManager.instance.isStatsDashboardOpen)
        {
            GlobalTimer.Instance.SetPause(false);
        }
        GameManager.instance.isStatsDashboardOpen = !GameManager.instance.isStatsDashboardOpen;
        statsDashboard.SetActive(!statsDashboard.activeSelf);
    }

    public void UpdateTextValue(string text)
    {
        textMeshPro.text = text;
    }

    // method to update the fill value (and color) based on current and max hosts
    public void UpdateFillValue()
    {
        if (GameManager.instance.currentHostCount > 0)
        {
            // calculate the fill value as the ratio of current hosts to max hosts
            fillValue = (float)GameManager.instance.currentHostCount / GameManager.instance.maxHostCount;

            // color of fill color will be different based on the fill value
            if (fillValue <= 1f && fillValue >= 0.7f)
            {
                fillImage.color = Color.red;
            }
            else if (fillValue < 0.7f && fillValue > 0.4f)
            {
                fillImage.color = Color.yellow;
            }
            else
            {
                fillImage.color = Color.green;
            }
        }
        else
        {
            // avoid division by zero, set fill to 0 if maxHostCount is zero or less
            fillValue = 0f;
        }
    }

    public void SetFillValue(float value)
    {
        fillValue = Mathf.Clamp01(value); // value must be between 0 and 1 
    }
}
