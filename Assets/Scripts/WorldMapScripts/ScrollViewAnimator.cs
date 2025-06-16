using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewAnimator : MonoBehaviour
{
    public RectTransform scrollView;
    public float hiddenY = -300f;
    public float visibleY = 0f;
    public float animationTime = 0.5f;
    public Image buttonImage;
    private bool isExpanded = false;

    void Start()
    {
        scrollView = GetComponent<RectTransform>();
        scrollView.anchoredPosition = new Vector2(scrollView.anchoredPosition.x, hiddenY);
    }

    public void ToggleScrollView()
    {
        if (isExpanded)
        {
            LeanTween.moveY(scrollView, hiddenY, animationTime).setEaseOutCubic().setOnComplete(() => {
                buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
            });
        }
        else
        {
            LeanTween.moveY(scrollView, visibleY, animationTime).setEaseOutCubic().setOnComplete(() => {
                buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
            });
        }

        isExpanded = !isExpanded;
    }
}