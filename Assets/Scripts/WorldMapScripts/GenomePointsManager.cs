using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GenomePointsManager : MonoBehaviour
{
    // variables
    public TextMeshProUGUI genomePointsText;
    public int lastHostCount;

    private void Start()
    {
        // Get the starting amount of hosts before incrementing genome points
        lastHostCount = GameManager.instance.maxHostCount;

        genomePointsText = GetComponentInChildren<TextMeshProUGUI>();

        if (genomePointsText != null)
            genomePointsText.text = GameManager.instance.genomePoints.ToString();
    }

    private void Update()
    {
        // Update the text on the UI
        genomePointsText.text = GameManager.instance.genomePoints.ToString();

        if (GameManager.instance.genomePoints >= 30000)// Achievement
            AchievementManager.Instance.UnlockAchievementByName("Research Surplus");
    }
}
