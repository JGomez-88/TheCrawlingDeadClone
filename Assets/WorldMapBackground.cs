using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldMapBackground : MonoBehaviour
{
    [SerializeField] public GameObject RegionalInfoBox;
    
    private void OnMouseDown()
    {
    	if (GameManager.instance.menuOverlay) return;
    
        if (GameManager.instance.isEventTriggered) return;

	Debug.Log("Pressed");

        this.RegionalInfoBox.SetActive(false);
    }
}
