using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewAnimator : MonoBehaviour
{
    public RectTransform scrollView;
    public float hiddenOffsetY = 100f;
    public float expandedOffsetY = 92f;
    public float animationTime = 0.5f;
    public Image buttonImage;
    private bool isExpanded = false;

    public float expandedY = 0f;
    public float hiddenY = 0f;
    
    public float parentHeight = 0f;

    void Start()
    {
        scrollView = GetComponent<RectTransform>();

        CalculateYValues();
        
        scrollView.anchoredPosition = new Vector2(scrollView.anchoredPosition.x, hiddenY);
    }

    void CalculateYValues()
    {
        parentHeight = scrollView.GetComponentInParent<Canvas>().GetComponent<RectTransform>().rect.height;

        expandedY = -expandedOffsetY;
        
        hiddenY = -parentHeight + hiddenOffsetY;
    }

    public void ToggleScrollView()
    {
        CalculateYValues();
        
        if (isExpanded)
        {
            LeanTween.moveY(scrollView, hiddenY, animationTime).setEaseOutCubic().setOnComplete(() => {
                buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
            });
        }
        else
        {
            LeanTween.moveY(scrollView, expandedY, animationTime).setEaseOutCubic().setOnComplete(() => {
                buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
            });
        }

        isExpanded = !isExpanded;
    }
}