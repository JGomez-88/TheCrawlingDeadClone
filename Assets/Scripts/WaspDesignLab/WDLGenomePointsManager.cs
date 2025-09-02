using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WDLGenomePointsManager : MonoBehaviour
{
    // variables
    public TextMeshProUGUI genomePointsText;
    public int lastHostCount;

    private void Start()
    {
        genomePointsText = GetComponentInChildren<TextMeshProUGUI>();

        if (genomePointsText != null)
            genomePointsText.text = GameManager.instance.genomePoints.ToString();
    }

    private void Update()
    {
        // Update the text on the UI
        genomePointsText.text = GameManager.instance.genomePoints.ToString();
    }
}
