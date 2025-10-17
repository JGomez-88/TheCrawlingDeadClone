using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class WorldMapBackground : MonoBehaviour
{
    [SerializeField] public GameObject RegionalInfoBox;
    
    private PlayerControls controls;
    private PolygonCollider2D myCollider;

    
    private void Awake()
    {
        controls = new PlayerControls();

        // Hook up the input actions
        controls.UI.TouchPress.performed += _ => StartTouchHold();

        myCollider = GetComponent<PolygonCollider2D>();
        Debug.Log(controls);
        Debug.Log(myCollider);
        Debug.Log(RegionalInfoBox);
    }

    private void OnEnable()
    {
        controls.UI.Enable();
    }

    private void OnDisable()
    {
        controls.UI.Disable();
    }

    void Update()
    {
        if (GameManager.instance.menuOverlay)
        {
            myCollider.enabled = false;
        }
        else
        {
            myCollider.enabled = true;
        }
    }
    
    private bool IsTouchOverThisUI()
    {
        Vector2 pos = controls.UI.TouchPos.ReadValue<Vector2>();

        return myCollider.OverlapPoint(Camera.main.ScreenToWorldPoint(pos));
    }
    
    private void StartTouchHold()
    {
    	if (GameManager.instance.menuOverlay) return;
    
        if (GameManager.instance.isEventTriggered) return;

        if (IsTouchOverThisUI()) 
        {
            this.RegionalInfoBox.SetActive(false);
        }
    }
}
