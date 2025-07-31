using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Traits : MonoBehaviour
{
    RectTransform rectTransform;
    
    public float uniformScale;
    
    public float aspect;
    
    void Start()
    {
    	rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        FitSprite();
    }
    
    private void FitSprite()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float screenHeight = Camera.main.orthographicSize * 2f;
        float screenWidth = screenHeight * Camera.main.aspect;

        float spriteWidth = sr.sprite.bounds.size.x;
        float spriteHeight = sr.sprite.bounds.size.y;

        float scaleX = screenWidth / spriteWidth;
        float scaleY = screenHeight / spriteHeight;

        float uniformScale = 110f * Mathf.Min(scaleX, scaleY);

        rectTransform.localScale = new Vector3(uniformScale, uniformScale, 1f);
        
        Vector3 newPosition = rectTransform.anchoredPosition;
        
        aspect = Camera.main.aspect;
        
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
