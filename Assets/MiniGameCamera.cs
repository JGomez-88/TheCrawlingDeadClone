using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniGameCamera : MonoBehaviour
{
    public float targetAspect;
    
    public float viewportScale;
    public float viewportXOffset;
    

    void Start()
    {
    	targetAspect = 16f / 9f;
    	viewportXOffset = -0.04f;
        AdjustCamera();
    }
    
    void Update()
    {
    	AdjustCamera();
    }

    void AdjustCamera()
    {
        Camera cam = GetComponent<Camera>();

        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;
        float scaleWidth = 1f / scaleHeight;
        
        Rect rect = cam.rect;

        if (scaleHeight < 1.1f)
        {
            viewportScale = 0.82f;
            rect.width = viewportScale;
            rect.height = scaleHeight * viewportScale;
            rect.x = (1f - rect.width) / 2f + viewportXOffset;
            rect.y = (1f - rect.height) / 2f;
        }
        else
        {
            viewportScale = 0.86f;
            rect.width = scaleWidth * viewportScale;
            rect.height = viewportScale;
            rect.x = (1f - rect.width) / 2f + viewportXOffset;
            rect.y = (1f - rect.height) / 2f;
        }
        
        
        cam.rect = rect;
    }
}
