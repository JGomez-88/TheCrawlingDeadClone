using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Popup : MonoBehaviour
{
    void OnEnable()
    {
        GameManager.instance.menuOverlay = true;
    }
    
    private void OnDisable()
    {
    	GameManager.instance.menuOverlay = false;
    }
}
