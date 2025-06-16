using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TimelineManager : MonoBehaviour
{
    // variables
    public RectTransform lines;
    public RectTransform[] lineIntervals;

    public float speed = 20f;
    public float interval = 1f;
    public float totalWidth = 600f;
    public float resetX = -300f;
    
    private float[] initialPositions;
    private const float cycleDuration = 24f;

    void Start()
    {
        lineIntervals = new RectTransform[lines.transform.childCount];
        initialPositions = new float[lines.transform.childCount];

        PopulateAndInitialize();
    }

    void Update()
    {
        float elapsedTime = GlobalTimer.Instance.timeElapsed;

        float normalizedPosition = (elapsedTime % cycleDuration) / cycleDuration;
        float xPositionOffset = -normalizedPosition * totalWidth;
        
        for (int i = 0; i < lineIntervals.Length; i++)
        {
            float newXPosition = initialPositions[i] + xPositionOffset;

            if (newXPosition < resetX)
            {
                newXPosition += totalWidth;
            }

            lineIntervals[i].anchoredPosition = new Vector2(newXPosition, lineIntervals[i].anchoredPosition.y);
        }
    }

    void PopulateAndInitialize()
    {
        for (int i = 0; i < lines.transform.childCount; i++)
        {
            lineIntervals[i] = (RectTransform)lines.transform.GetChild(i);
            initialPositions[i] = lineIntervals[i].anchoredPosition.x;
        }
    }
}
