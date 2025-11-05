using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Traits : MonoBehaviour
{
    RectTransform rectTransform;
    
    private float uniformScale;

    private float aspect;

    [SerializeField] private string popupBoxName;

    void Start()
    {
        aspect = Camera.main.aspect;
    	rectTransform = GetComponent<RectTransform>();
        
        FitPopupBoxes();
    }

    void Update()
    {
        FitSprite();
    }
    
    private bool FitPopupBoxes()
    {
        foreach (Transform traitTransform in transform)
        {
            foreach (Transform child in traitTransform)
            {
                if (child.gameObject.name == popupBoxName)
                {
                    Transform popupBoxTransform = child;
                    SpriteRenderer sr = popupBoxTransform.GetComponent<SpriteRenderer>();
                
                    float spriteWidth = sr.sprite.bounds.size.x;
                    float spriteHeight = sr.sprite.bounds.size.y;

                    float prevWidth = spriteWidth * popupBoxTransform.localScale.x;

                    float scale = Mathf.Lerp(1.0f, 1.6f, Mathf.InverseLerp(16f / 9f, 2.0f, Camera.main.aspect));
                    
                    popupBoxTransform.localScale = popupBoxTransform.localScale * scale;
                    
                    float currWidth = spriteWidth * popupBoxTransform.localScale.x;
                    
                    Vector3 offset = new Vector3((currWidth - prevWidth)/2, 0, 0);

                    popupBoxTransform.localPosition = popupBoxTransform.localPosition - offset;

                }
            }
        }

        return true;
    }
    private void FitSprite()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        
        aspect = Camera.main.aspect;

        float screenHeight = Camera.main.orthographicSize * 2f;
        float screenWidth = screenHeight * aspect;

        float spriteWidth = sr.sprite.bounds.size.x;
        float spriteHeight = sr.sprite.bounds.size.y;

        float scaleX = screenWidth / spriteWidth;
        float scaleY = screenHeight / spriteHeight;

        float uniformScale = 110f * Mathf.Min(scaleX, scaleY);

        rectTransform.localScale = new Vector3(uniformScale, uniformScale, 1f);
        
        Vector2 newPosition = rectTransform.anchoredPosition;
        
        if (aspect > 1.66f)
        {
            newPosition.x = -700f;
        }
        else
        {
            newPosition.x = -520f;
        }
        
        //newPosition.x = Mathf.Min(Mathf.Max(20f * uniformScale, 820f), 960f);
        
        rectTransform.anchoredPosition = newPosition;
    }
}
