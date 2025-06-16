using System.Collections;
using System.Collections.Generic;
using System.Timers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EfficiencyBar : MonoBehaviour
{
    // variables
    TextMeshProUGUI textMeshPro;
    public Image fillImage;
    public HostId hostId;
    public int variantNum = 0;
    public float efficiencyPercent;

    // current value that dictates how much the button is filled (0 to 1)
    [Range(0, 1)]
    public float fillValue = 1f;

    public float declineSpeed = 1.0f;
    public float declineInterval = 1.2f;

    public float declineAmount = 0.01f;

    private float lastDeclineTime = 0f;

    private void Start()
    {
        textMeshPro = GetComponentInChildren<TextMeshProUGUI>();

        textMeshPro.text = (Mathf.Round(getOrSetEfficiency()*100)).ToString() + "%";

        UpdateFillValue();
    }

    private void Update()
    {
        
        // calculates time since last decline
        float elapsedTime = GlobalTimer.Instance.timeElapsed;

        float adjustedInterval = declineInterval / declineSpeed;

        // if enough time has passed since the last decline
        if (elapsedTime - lastDeclineTime >= adjustedInterval)
        {
            // decrease the host count
            // efficiencyPercent = getOrSetEfficiency(); 
            // efficiencyPercent -= declineAmount * GameManager.instance.floodingSeverity; // decrease
            // getOrSetEfficiency(efficiencyPercent);

            // lastDeclineTime = elapsedTime;

            // efficiencyPercent = getOrSetEfficiency();
            // efficiencyPercent = Mathf.Max(efficiencyPercent, 0);
            // getOrSetEfficiency(efficiencyPercent);

            if (textMeshPro.text != null)
            {
                // update the text of the efficiency bar
                // convert from decimal to whole number for a percent
                textMeshPro.text = (Mathf.Round(getOrSetEfficiency() * 100)).ToString() + "%";
            }

            UpdateFillValue();
        }
        
        if (fillImage != null)
        {
            fillImage.fillAmount = fillValue;
        }
        
    }

    // gets or sets the correct host efficiency depending on whether there's a parameter or not
    private float getOrSetEfficiency(float? newValue = null)
    {
        VariantManager variantManager = FindObjectOfType<VariantManager>();
        if (variantManager == null)
        {
            Debug.LogError("VariantManager not found in the scene");
            return 0f;
        }

        Variant currentVariant = variantManager.variants[variantNum-1];

        switch (hostId)
        {
            case HostId.Aphid:
                if (newValue.HasValue) currentVariant.aphidEff = newValue.Value;
                return currentVariant.aphidEff;

            case HostId.Beetle:
                if (newValue.HasValue) currentVariant.beetleEff = newValue.Value;
                return currentVariant.beetleEff;

            case HostId.Caterpillar:
                if (newValue.HasValue) currentVariant.caterpillarEff = newValue.Value;
                return currentVariant.caterpillarEff;

            default:
                return 0f;
        }
    }

    // method to update the fill value (and color) based on current and max hosts
    private void UpdateFillValue()
    {
        efficiencyPercent = getOrSetEfficiency()*100;
        if (efficiencyPercent > 0)
        {
            // calculate the fill value as the ratio of current hosts to max hosts
            fillValue = (float)efficiencyPercent / 100.0f;


            /*
            // color of fill color will be different based on the fill value
            if (fillValue <= 1f && fillValue >= 0.7f)
            {
                fillImage.color = Color.green;
            }
            else if (fillValue < 0.7f && fillValue > 0.4f)
            {
                fillImage.color = Color.yellow;
            }
            else
            {
                fillImage.color = Color.red;
            }

            */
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
