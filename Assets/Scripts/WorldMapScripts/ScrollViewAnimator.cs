using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewAnimator : MonoBehaviour
{
    public RectTransform scrollView;
    public float hiddenOffsetY = 100f;
    public float expandedOffsetY = 100f;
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

        scrollView.offsetMax = new Vector2(scrollView.offsetMax.x, hiddenY);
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
            LeanTween.value(scrollView.gameObject, expandedY, hiddenY, animationTime)
                .setEaseOutCubic()
                .setOnUpdate((float val) =>
                {
                    scrollView.offsetMax = new Vector2(scrollView.offsetMax.x, val);
                })
                .setOnComplete(() => {
                    buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
                });
            
            /*
            LeanTween.moveY(scrollView, hiddenY, animationTime).setEaseOutCubic().setOnComplete(() => {
                buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
            });
            */
        }
        else
        {
            LeanTween.value(scrollView.gameObject, hiddenY, expandedY, animationTime)
                .setEaseOutCubic()
                .setOnUpdate((float val) =>
                {
                    scrollView.offsetMax = new Vector2(scrollView.offsetMax.x, val);
                })
                .setOnComplete(() => {
                    buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
                });
            /*
            LeanTween.moveY(scrollView, expandedY, animationTime).setEaseOutCubic().setOnComplete(() => {
                buttonImage.rectTransform.localScale = new Vector3(1, -buttonImage.rectTransform.localScale.y, 1);
            });
            */
        }

        isExpanded = !isExpanded;
    }
}