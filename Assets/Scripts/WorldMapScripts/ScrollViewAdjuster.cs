using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewAdjuster : MonoBehaviour
{
    public RectTransform scrollView; 
    public RectTransform content;
    public GameObject itemPrefab;  
    public float itemHeight = 100f; 
    public int minItemsVisible = 1;
    public int maxItemsVisible = 2;
    public List<GameObject> instanceList = new List<GameObject>();

    public VariantManager variantManager;
    public WaspCamera waspCam;
    private int numberOfItems;

    void Start()
    {
        variantManager = GameObject.FindObjectOfType<VariantManager>();
    }

    void AdjustScrollViewSize()
    {
        float contentHeight = numberOfItems * itemHeight;

        if (numberOfItems <= minItemsVisible)
        {
            scrollView.sizeDelta = new Vector2(scrollView.sizeDelta.x, contentHeight);
        }
        else
        {
            float maxHeight = maxItemsVisible * itemHeight;
            scrollView.sizeDelta = new Vector2(scrollView.sizeDelta.x, Mathf.Min(contentHeight, maxHeight));
        }

        content.sizeDelta = new Vector2(content.sizeDelta.x, contentHeight);
    }

    public void AddItem(Variant variant)
    {
        GameObject objInstance = Instantiate(itemPrefab, content);
        objInstance.transform.SetSiblingIndex(0);

        VariantDisplay display = objInstance.GetComponentInChildren<VariantDisplay>();
        display.SetVariantData(variant, variantManager.variants.Count);

        // Capture wasp and assign it to the RawImage
        Texture2D capturedTexture = waspCam.CaptureAndShow();
        RawImage rawImage = objInstance.GetComponentInChildren<RawImage>();
        if (rawImage != null)
        {
            rawImage.texture = capturedTexture;
        }

        Canvas.ForceUpdateCanvases();
        scrollView.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;

        // add to the total instance variants list in the scroll view
        instanceList.Add(objInstance);
    }

    public void RemoveItems() 
    {
        for (int i = 0; i < instanceList.Count; i++) 
        {
            Destroy(instanceList[i].gameObject);
        }
        instanceList.Clear();
    }
}
