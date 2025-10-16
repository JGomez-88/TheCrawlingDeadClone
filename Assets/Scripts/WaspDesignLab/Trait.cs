using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public enum TraitStatus
{
    Locked,
    Available,
    Purchased
}

public class Trait : MonoBehaviour
{
    public TraitStatus status; // Locked, available, purchased
    public Sprite[] images; // Array to hold the three images
    public Trait pairedTrait; // Traits that are mutually exclusive
    public int price; // Price of this trait
    public List<Trait> unlocks; // Traits that will be unlocked when this one is purchased
    private SpriteRenderer spriteRenderer;
    public GameObject outline;
    public bool coreTrait;
    public float aphidEff;
    public float caterpillarEff;
    public float beetleEff;
    [SerializeField] private List<GameObject> cosmeticsActivating;
    [SerializeField] private List<GameObject> cosmeticsDeactivating;
    
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        status = TraitStatus.Locked;

        if (coreTrait == true)
        {
            status = TraitStatus.Available;
        }
        updateSprite();
    }

    // Update the sprite based on the current status
    public void updateSprite()
    {
        if (spriteRenderer != null && images.Length == 3)
        {
            spriteRenderer.sprite = images[(int)status];
        }
    }

    public void LoadTrait()
    {
        // Updates wasp cosmetics
        foreach (GameObject bodyPart in cosmeticsActivating)
        {
            bodyPart.SetActive(true); // Activate all body parts in list
        }
        foreach (GameObject bodyPart in cosmeticsDeactivating)
        {
            bodyPart.SetActive(false); // Deactivate all body parts in this list
        }
    }
    
    // Purchases trait if player has enough gp and its available. Returns: 0- Purchase failed, 1- Purchase success, 2- Refund, 3- Can't sell
    public int purchaseTrait()
    {
        // Available and can afford
        if (status == TraitStatus.Available && GameManager.instance.genomePoints >= price)
        {
            GameManager.instance.genomePoints -= price;
            status = TraitStatus.Purchased;
            updateSprite();
            
            // Disable the paired trait if it exists
            if (pairedTrait != null)
            {
                pairedTrait.status = TraitStatus.Locked;
                pairedTrait.updateSprite();
            }

            // Unlock traits that require this one as a prerequisite
            unlockTraits();

            // Updates wasp cosmetics
            foreach (GameObject bodyPart in cosmeticsActivating)
            {
                bodyPart.SetActive(true); // Activate all body parts in list
            }
            foreach (GameObject bodyPart in cosmeticsDeactivating)
            {
                bodyPart.SetActive(false); // Deactivate all body parts in this list
            }

            return 1; // Purchased
        }
        else if (status == TraitStatus.Available) // Available but can't afford
        {
            Debug.Log($"[purchaseFailed] {name} status is {status}. {GameManager.instance.genomePoints}");
            FindObjectOfType<AudioManager>().PlayCantAffordSound();
            return 0; // Can't afford
        }
        else if (status == TraitStatus.Purchased) // Already bought, initiate refund
        {
            // First, check if there are unlocked subsequent traits
            bool canSell = true;
            foreach (Trait trait in unlocks)
            {
                if (trait.status == TraitStatus.Purchased)
                {
                    canSell = false;
                }
            }
            if(canSell)
            {
                refundTrait();
                // Undo wasp cosmetic changes
                foreach (GameObject bodyPart in cosmeticsActivating)
                {
                    bodyPart.SetActive(false);
                    
                }
                foreach (GameObject bodyPart in cosmeticsDeactivating)
                {
                    bodyPart.SetActive(true);
                }

                // Add special cases here TODO

                return 2; // Refunded
            }
            return 3; // Can't sell
        }
        return 0;// Trait is locked
    }
    // Refunds the trait and resets associated traits accordingly
    private void refundTrait()
    {
        GameManager.instance.genomePoints += price;
        status = TraitStatus.Available;
        updateSprite();
        
        // Re-enable the paired trait if it exists
        if (pairedTrait != null)
        {
            pairedTrait.status = TraitStatus.Available;
            pairedTrait.updateSprite();
        }

        // Re-lock traits that require this one as a prerequisite
        lockTraits();
    }
    // Unlocks traits that are now available due to prereq being purchased
    private void unlockTraits()
    {
        foreach (Trait trait in unlocks)
        {
            if (trait.status == TraitStatus.Locked)
            {
                trait.status = TraitStatus.Available;
                trait.updateSprite();
            }
        }
    }
    // Locks all traits if prerequisite was refunded
    private void lockTraits()
    {
        foreach (Trait trait in unlocks)
        {
            if (trait.status == TraitStatus.Available)
            {
                trait.status = TraitStatus.Locked;
                trait.updateSprite();
            }
        }
    }
}
