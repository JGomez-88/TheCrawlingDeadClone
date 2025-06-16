using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LabEfficiencyBar : MonoBehaviour
{
    public Image fillA;
    public Image fillPreviewA;
    public Image fillC;
    public Image fillPreviewC;
    public Image fillB;
    public Image fillPreviewB;
    public float fillValueA;
    public float fillPreviewValueA;
    public float fillValueC;
    public float fillPreviewValueC;
    public float fillValueB;
    public float fillPreviewValueB;

    private void Start()
    {
    }

    private void Update()
    {
        fillA.fillAmount = fillValueA;
        fillPreviewA.fillAmount = fillPreviewValueA;
        fillC.fillAmount = fillValueC;
        fillPreviewC.fillAmount = fillPreviewValueC;
        fillB.fillAmount = fillValueB;
        fillPreviewB.fillAmount = fillPreviewValueB;
    }

    public void SetFillValues(float a, float c, float b)
    {
        fillValueA += (a / 100f);
        fillValueC += (c / 100f);
        fillValueB += (b / 100f);
    }
    public void SetFillPreviewValues(float a, float c, float b)
    {
        fillPreviewValueA = fillValueA + (a / 100f); // Adds fillValue so fillPreviewValue will always be greater
        fillPreviewValueC = fillValueC + (c / 100f);
        fillPreviewValueB = fillValueB + (b / 100f);
    }
    // Subtracts values when traits are refunded
    public void SubtractFillValues(float a, float c, float b)
    {
        fillValueA -= (a / 100f);
        fillValueC -= (c / 100f);
        fillValueB -= (b / 100f);
    }
    public void ResetFillValues()
    {
        fillValueA = 0f;
        fillValueB = 0f;
        fillValueC = 0f;
        fillPreviewValueA = 0f;
        fillPreviewValueB = 0f;
        fillPreviewValueC = 0f;
    }
}
