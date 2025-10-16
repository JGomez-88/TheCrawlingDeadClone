using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using Unity.VisualScripting;

public enum ButtonStatus
{
    Deactive,
    Active,
    Pressed
}



public class CreateVariantButton : MonoBehaviour
{
    public Sprite[] images; // Array to hold the three images
    public ButtonStatus status;
    public VariantManager variantManager;
    private SpriteRenderer spriteRenderer;
    public Trait endo;
    public Trait ecto;
    public Trait oneEgg;
    public Trait manyEggs;
    public Trait koino;
    public Trait idio;
    public LabEfficiencyBar bars;
    public TextMeshProUGUI warning;
    public LabManager lab;
    private bool coroutineComplete;
    private PlayerControls controls;
    [SerializeField] private WaspCosmetics waspCosmetics;
    [SerializeField] private GameObject tutorialOn;
    [SerializeField] private GameObject continueTutorial;

    private void Awake()
    {
        controls = new PlayerControls();

        // Hook up the input actions
        controls.UI.TouchPress.performed += _ => StartTouchHold();
    }

    private void StartTouchHold()
    {
        if (IsTouchOverThisUI() == false)
        {
            return;
        }
        OnMouseDownd();
        OnMouseUpd();
    }

    private void OnEnable()
    {
        controls.UI.Enable();
    }

    public void OnDisable()
    {
        controls.UI.Disable();
    }

    private bool IsTouchOverThisUI()
    {

        Vector2 pos = controls.UI.TouchPos.ReadValue<Vector2>();  //Touchscreen.current.primaryTouch.position.ReadValue();

        return RectTransformUtility.RectangleContainsScreenPoint(
            GetComponent<RectTransform>(),
            pos,
            Camera.main
        );
    }


    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        status = ButtonStatus.Deactive;
        warning.enabled = false;
        coroutineComplete = true;
        updateSprite();
    }
    private void Update()
    {
        // Check if all required traits are purchased
        if (AreRequiredTraitsPurchased() && status == ButtonStatus.Deactive)
        {
            status = ButtonStatus.Active;
            updateSprite();
        }
        // If core trait was refunded then button will deactivate
        if(status == ButtonStatus.Active && !AreRequiredTraitsPurchased())
        {
            status = ButtonStatus.Deactive;
            updateSprite();
        }
    }
    public bool AreRequiredTraitsPurchased()
    {
        return (endo.status == TraitStatus.Purchased || ecto.status == TraitStatus.Purchased) &&
               (oneEgg.status == TraitStatus.Purchased || manyEggs.status == TraitStatus.Purchased) &&
               (koino.status == TraitStatus.Purchased || idio.status == TraitStatus.Purchased);
    }

    private void updateSprite()
    {
        if (spriteRenderer != null && images.Length == 3)
        {
            spriteRenderer.sprite = images[(int)status];
        }
    }
    // Begin click, cosmetic changes only
    private void OnMouseDownd()
    {
        if(status == ButtonStatus.Active)
        {
            status = ButtonStatus.Pressed;
            updateSprite();
        }
        else if(status == ButtonStatus.Deactive && coroutineComplete)
        {
            CoreTraitWarning();
        }
    }
    // Release click, functional changes
    private void OnMouseUpd()
    {
        if (status == ButtonStatus.Pressed)
        {
            // Creates variant and freezes game
            if (variantManager != null)
            {
                variantManager.CreateVariant(bars.fillValueA, bars.fillValueC, bars.fillValueB);
                variantManager.AddVariantToScrollView();
                GameManager.instance.noVariantsLeft = false;
                // Pause the global timer so the player can release their wasp (and can't unpause on their own)
                GlobalTimer.Instance.isPaused = true;
                GameManager.instance.DisableMainGameInteractables();
                GameManager.instance.needsToReleaseVariant = true;
                if (tutorialOn.activeSelf)
                {
                    tutorialOn.SetActive(false);
                    continueTutorial.SetActive(true);
                }
                // Check for active event and apply debuff if so
                string eventSeverity = FindObjectOfType<EventsManager>().severity;
                if (eventSeverity != "None")
                {
                    FindObjectOfType<EventsManager>().EfficiencyDebuff(0.1f, eventSeverity, FindObjectOfType<EventsManager>().eventType);
                }
            }

            // Resets tech tree before closing
            foreach (Trait trait in variantManager.allTraits)
            {
                if (trait.coreTrait)
                {
                    trait.status = TraitStatus.Available;
                }
                else
                {
                    trait.status = TraitStatus.Locked;
                }
                trait.updateSprite(); // Ensures the sprite updates to reflect the new status
            }
            status = ButtonStatus.Deactive;
            updateSprite();
            bars.ResetFillValues();
            // Resets wasp cosmetics
            waspCosmetics.setBaseCosmetics(true);
            waspCosmetics.setNonBaseCosmetics(false);

            // Finally closes tech tree
            lab.CloseWaspDesignLab();
        }
    }
    
    public void waspCosm()
    {
        updateSprite();
        bars.ResetFillValues();
        // Resets wasp cosmetics
        waspCosmetics.setBaseCosmetics(true);
        waspCosmetics.setNonBaseCosmetics(false);
    }

    private void CoreTraitWarning()
    {
        warning.enabled = true;
        // Fades out warning after 1.5 seconds
        StartCoroutine(FadeOutRoutine());
    }

    // Coroutine to make the warning fade out
    private System.Collections.IEnumerator FadeOutRoutine()
    {
        float elapsedTime = 0f;
        float fadeDuration = 1.5f;
        Color originalColor = warning.color;
        coroutineComplete = false;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(originalColor.a, 0f, elapsedTime / fadeDuration);
            warning.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        warning.enabled = false;
        warning.color = originalColor;
        coroutineComplete = true;
    }
}
