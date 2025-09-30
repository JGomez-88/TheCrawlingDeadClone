using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Popup : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GameManager.instance.menuOverlay = true;
    }
    
    private void OnDisable()
    {
    	GameManager.instance.menuOverlay = false;
    }
}
