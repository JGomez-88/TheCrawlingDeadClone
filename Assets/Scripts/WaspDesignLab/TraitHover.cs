using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TraitHover : MonoBehaviour 
{
    public GameObject tooltipBox;
    public string traitName;
    public string traitDescription;
    public int traitPrice;
    private Trait parentTrait;
    public LabEfficiencyBar bars;


    private PlayerControls controls;
    private Coroutine tooltipHoldCoroutine;
    
    private void Awake()
    {
        controls = new PlayerControls();

        // Hook up the input actions
        controls.UI.TouchPress.performed += _ => Pressed();
    }

    private void OnEnable()
    {
        controls.UI.Enable();
        tooltipBox.SetActive(false);
        parentTrait = GetComponentInParent<Trait>();
    }

    public void OnDisable()
    {
        controls.UI.Disable();
    }

    // Tooltip logic reused for both mouse and touch
    private void ShowTooltip()
    {
        tooltipBox.SetActive(true);
        UpdateTooltip();

        if (parentTrait.status != TraitStatus.Purchased)
        {
            bars.SetFillPreviewValues(parentTrait.aphidEff, parentTrait.caterpillarEff, parentTrait.beetleEff);
        }
    }

    private void HideTooltip()
    {
        tooltipBox.SetActive(false);
        bars.SetFillPreviewValues(0f, 0f, 0f);
    }

    private void UpdateTooltip()
    {
        TextMeshProUGUI[] textFields = tooltipBox.GetComponentsInChildren<TextMeshProUGUI>();
        textFields[0].text = $"{traitName}";
        textFields[1].text = $"Cost: {traitPrice}";
        textFields[2].text = $"{traitDescription}";
    }

    public IEnumerator BlinkRoutine(GameObject obj)
    {
        float elapsedTime = 0f;
        float blinkDuration = 0.45f;
        obj.SetActive(true);

        while (elapsedTime < blinkDuration)
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= 0.25f)
            {
                obj.SetActive(true);
            }
            else if (elapsedTime >= 0.20f)
            {
                obj.SetActive(false);
            }
            yield return null;
        }
        obj.SetActive(false);
    }

    // Touch press handler
    private void Pressed()
    {
        if (IntroAndTutorialWDLIntro.active == true)
        {
            return;
        }

    	if (!IsTouchOverThisUI()) 
    	{
    	    HideTooltip();
    	    return;
    	}
    	
    	switch (parentTrait.purchaseTrait())
        {
            case TraitPurchaseStatus.Fail:
                ShowTooltip();
            	break;
            	
            case TraitPurchaseStatus.Success:
                ShowTooltip();
                bars.SetFillValues(parentTrait.aphidEff, parentTrait.caterpillarEff, parentTrait.beetleEff);
                break;
                
            case TraitPurchaseStatus.Refund:
                HideTooltip();
                bars.SubtractFillValues(parentTrait.aphidEff, parentTrait.caterpillarEff, parentTrait.beetleEff);
                break;
                
            case TraitPurchaseStatus.CantSell:
                ShowTooltip();
                foreach (Trait trait in parentTrait.unlocks)
                {
                    if (trait.status == TraitStatus.Purchased)
                    {
                        StartCoroutine(BlinkRoutine(trait.outline));
                    }
                }
                break;
        }
    }


    // Check if the touch is still over this UI element
    private bool IsTouchOverThisUI()
    {
       // if (Touchscreen.current == null) return false;

        Vector2 pos = controls.UI.TouchPos.ReadValue<Vector2>();  //Touchscreen.current.primaryTouch.position.ReadValue();

        return RectTransformUtility.RectangleContainsScreenPoint(
            GetComponent<RectTransform>(),
            pos,
            Camera.main
        );
    }
}
