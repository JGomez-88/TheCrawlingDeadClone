using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldMapBackground : MonoBehaviour
{
    [SerializeField] public GameObject RegionalInfoBox;
    
    
    void Update()
    {
    	PolygonCollider2D collider = GetComponent<PolygonCollider2D>();
    	
        if (GameManager.instance.menuOverlay)
        {
            collider.enabled = false;
        }
        else
        {
            collider.enabled = true;
        }
    }
    
    
    private void OnMouseDown()
    {
    	if (GameManager.instance.menuOverlay) return;
    
        if (GameManager.instance.isEventTriggered) return;

	Debug.Log("Pressed");

        this.RegionalInfoBox.SetActive(false);
    }
}
