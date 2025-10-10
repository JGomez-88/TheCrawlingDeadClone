using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scroller : MonoBehaviour
{
    [SerializeField] private RawImage img;
    [SerializeField] private float x,y;
    public bool isScrolling = false;

    // Update is called once per frame
    void Update()
    {
        if (isScrolling)
            img.uvRect = new Rect(img.uvRect.position + new Vector2(x, y) * Time.deltaTime, img.uvRect.size);
    }

    public void startScrolling()
    {
        isScrolling = true;
    }

    public void stopScrolling()
    {
        isScrolling = false;
    }
}
