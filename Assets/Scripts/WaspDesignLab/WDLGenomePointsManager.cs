using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WDLGenomePointsManager : MonoBehaviour
{
    // variables
    public TextMeshProUGUI genomePointsText;
    public int lastHostCount;
    
    RectTransform rectTransform;
    
    [Header("Position Offsets")]
    [SerializeField] private float phoneXOffset = -688f;
    [SerializeField] private float phoneYOffset = -100f;
    [SerializeField] private float tabletXOffset = -511f;
    [SerializeField] private float tabletYOffset = -160f;

    private void Start()
    {
        genomePointsText = GetComponentInChildren<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();

        if (genomePointsText != null)
            genomePointsText.text = GameManager.instance.genomePoints.ToString();
    }

    private void Update()
    {
        // Update the text on the UI
        genomePointsText.text = GameManager.instance.genomePoints.ToString();
        MoveWithTraits();
    }
    
    private void MoveWithTraits()
    {
        Vector3 newPosition = rectTransform.anchoredPosition;
        
        float aspect = Camera.main.aspect;
        
        if (aspect > 1.66f)
        {
            newPosition.x = phoneXOffset;
            newPosition.y = phoneYOffset;
        }
        else
        {
            newPosition.x = tabletXOffset;
            newPosition.y = tabletYOffset;
        }
        
        rectTransform.anchoredPosition = newPosition;
    }
}
