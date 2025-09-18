using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class VariantManager : MonoBehaviour
{
    public static VariantManager instance;

    public List<Trait> allTraits;
    public List<Variant> variants = new List<Variant>(); // Stores all created variants

    public int variantID = 0;
    [SerializeField] InputHandler inputHandler;
    public CreateVariantButton cvb;
    private string[] defaultTitles = {"Alpha", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot", "Golf",
    "Hotel", "India", "Juliette", "Kilo", "Lima", "Mike", "November", "Oscar", "Papa",
    "Quebec", "Romeo", "Sierra", "Tango", "Uniform", "Victor", "Whisky", "X-ray", "Yankee", "Zulu"};

    private void Awake()
    {
        inputHandler.SetPlaceholderText("Species " + defaultTitles[variantID % 26]);
        instance = this;
    }
    void Start()
    {
        inputHandler.SetPlaceholderText("Species " + defaultTitles[variantID % 26]);
    }
    // Method to create a new variant when "Create Wasp Variant" is clicked
    public void CreateVariant(float a, float c, float b)
    {
        Dictionary<string, bool> currentTraits = new Dictionary<string, bool>();

        wasp tempWasp;
        tempWasp.location = new int[7];

        for (int i = 0; i < 7; i++)
        {
            tempWasp.location[i] = 0;
        }

        tempWasp.abilities = new bool[33];
        int num = 0;

        tempWasp.a = a;
        tempWasp.b = b;
        tempWasp.c = c;
        tempWasp.pop = new int[1];
        tempWasp.pop[0] = 1000;

        int traitCount = 0;
        // Iterates through each trait and records its purchased status
        foreach (Trait trait in allTraits)
        {
            bool isPurchased = (trait.status == TraitStatus.Purchased);
            currentTraits[trait.name] = isPurchased;
            tempWasp.abilities[num] = isPurchased;
            num++;
            if (isPurchased == true)
                traitCount++;
        }
        // Achievement checks
        if (traitCount == 16)
            AchievementManager.Instance.UnlockAchievementByName("Perfect Predator");
        if (currentTraits["FlexAb"] == true && currentTraits["InternalP"] == true && currentTraits["ZombieHost"] == true && currentTraits["MindControlI"] == true)
            AchievementManager.Instance.UnlockAchievementByName("Aphid Assassin");
        if (currentTraits["ScentTracking"] == true && currentTraits["AttachedP"] == true && currentTraits["ImmSuppression"] == true && currentTraits["MindControlK"] == true)
            AchievementManager.Instance.UnlockAchievementByName("Silk Slayer");
        if (currentTraits["DistantP"] == true && currentTraits["ZombieHost"] == true && currentTraits["MindControlI"] == true && (currentTraits["OviStrength"] == true || currentTraits["Vibrational"] == true))
            AchievementManager.Instance.UnlockAchievementByName("Beetle Buster");

        // Get variant name
        string title = "";
        if(!String.Equals(inputHandler.savedText, ""))
        {
            title = inputHandler.savedText;
        }
        else
        {
            title = "Species " + defaultTitles[variantID % 26];
        }
        // Set wasp savedata name
        tempWasp.name = title;

        // Create a new variant with the current traits and add it to the list
        Variant newVariant = new Variant(currentTraits, a, c, b, variantID, title);
        variantID++;
        inputHandler.savedText = ""; //Resets previous name
        inputHandler.inputField.text = ""; // This clears the visible text
        inputHandler.SetPlaceholderText("Species " + defaultTitles[variantID % 26]); // Queues next default name
        variants.Add(newVariant);

        Debug.Log($"Variant created with eff ratings of: {a}, {c}, {b}. Named: {title}");
        // Debug.Log("Variant created with traits:");
        // foreach (var kvp in currentTraits)
        // {
        //     Debug.Log($"Trait: {kvp.Key}, Purchased: {kvp.Value}");
        // }
         
        //Adding compatabile minigames to created variant
        foreach (var minigames in MiniGameHandler.instance.minigames)
        {
            //first check is for Ectoparastic Frenzy
            //Add your check for traits compataible with minigame and add it to the campatible minigames list
            if (newVariant.traits["Ecto"] && minigames.name == "Ectoparastic Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["One Egg"] && minigames.name == "LarvaeLunge Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Many Eggs"] && minigames.name == "CrackChitin Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Endo"] && minigames.name == "InsideOut Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Idio"] && minigames.name == "ArachnidAdventureMinigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Koino"] && minigames.name == "Virus Invaders MiniGame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
        }


        // Save Data set
        SaveData.current.prof.wasps.Add(tempWasp);

        // Debug.Log("Compatible Minigames: ");
        // foreach (var m in newVariant.compatibleMiniGames)
        // {
        //     Debug.Log(m.name);
        // }
    }

    public void UnloadVariant()
    {
        variantID = 0;
        variants.Clear();
    }

    public void LoadVariant(wasp t, List<Region> regions)
    {
        Dictionary<string, bool> currentTraits = new Dictionary<string, bool>();

        int num = 0;
        int traitCount = 0;
        // Iterates through each trait and records its purchased status
        foreach (Trait trait in allTraits)
        {
            currentTraits[trait.name] = t.abilities[num];
            if (t.abilities[num] == true)
            {
                // sets as 
                trait.status = TraitStatus.Purchased;
                trait.updateSprite();
                traitCount++;
            }
            num++;
        }

        // Get variant name
        string title = t.name;

 
        // Create a new variant with the current traits and add it to the list
        Variant newVariant = new Variant(currentTraits, t.a, t.c, t.b, variantID, title);

        // Adds Variant numbers
        for (int i = 0; i < 7; i++)
        {
            if (t.location[i] > 0)
            {
                newVariant.currentOccupiedRegion.Add(regions[i]);
                regions[i].regionVariantCounts[variantID] = t.location[i];
            }
        }
        newVariant.population = t.pop[0];

        variantID++;
        inputHandler.savedText = ""; //Resets previous name
        inputHandler.inputField.text = ""; // This clears the visible text
        inputHandler.SetPlaceholderText(title); // Queues next default name

        variants.Add(newVariant);

        Debug.Log($"Variant created with eff ratings of: {t.a}, {t.c}, {t.b}. Named: {title}");


        //Adding compatabile minigames to created variant
        foreach (var minigames in MiniGameHandler.instance.minigames)
        {
            //first check is for Ectoparastic Frenzy
            //Add your check for traits compataible with minigame and add it to the campatible minigames list
            if (newVariant.traits["Ecto"] && minigames.name == "Ectoparastic Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["One Egg"] && minigames.name == "LarvaeLunge Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Many Eggs"] && minigames.name == "CrackChitin Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Endo"] && minigames.name == "InsideOut Minigame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Idio"] && minigames.name == "ArachnidAdventureMinigame") //must change to include in popup chances
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
            if (newVariant.traits["Koino"] && newVariant.traits["Endo"] && minigames.name == "Virus Invaders MiniGame")
            {
                newVariant.compatibleMiniGames.Add(minigames);
            }
        }


        // Save Data set
       // SaveData.current.prof.wasps.Add(tempWasp);
    }


    public void RemoveVariantFromScrollView()
    {
        ScrollViewAdjuster adjuster = GameObject.Find("Scroll View").GetComponent<ScrollViewAdjuster>();
        adjuster.RemoveItems();
    }


    public void AddVariantToScrollView()
    {
        ScrollViewAdjuster adjuster = GameObject.Find("Scroll View").GetComponent<ScrollViewAdjuster>();
        adjuster.AddItem(variants[variants.Count-1]);
    }

    private void Update()
    {
        VariantMiniGamePopupHandler();
    }

    private void VariantMiniGamePopupHandler()
    {
        //Handles variant's mini game popup
        //Picks a random game within its comptaible minigame list and starts it
        for (int i =0; i<variants.Count; i++)
        {
            Variant currentVariant = variants[i];
            if (!GlobalTimer.Instance.isPaused && HasEfficiency(currentVariant))
                currentVariant.miniGamePopupTimer -= Time.deltaTime * GlobalTimer.Instance.mult;

            if (currentVariant.miniGamePopupTimer <= 0 && currentVariant.compatibleMiniGames.Count > 0)
            {
                int chosenMinigame = Random.Range(0, currentVariant.compatibleMiniGames.Count);

                if(currentVariant.currentOccupiedRegion.Count == 0)
                {
                    continue;
                }
                int currentPopUp = currentVariant.currentOccupiedRegion[Random.Range(0, currentVariant.currentOccupiedRegion.Count)].regionId-1;
                MiniGameHandler.instance.OpenAlert(currentPopUp, currentVariant.compatibleMiniGames[chosenMinigame], currentVariant);
                currentVariant.miniGamePopupTimer = currentVariant.miniGameCountDownDuration;
            }
        }
    }

    private bool HasEfficiency(Variant currentVariant) => currentVariant.aphidEff > 0 || currentVariant.beetleEff > 0 || currentVariant.caterpillarEff > 0;

    public void SetTraits(Variant t)
    {
        int i = 0;
        foreach (Trait trait in allTraits)
        {
            // sets as purchased for old wasps
            if (t.traits[trait.name] == true)
            {
                trait.status = TraitStatus.Purchased;
                trait.updateSprite();
                trait.LoadTrait();
                i++;
                Debug.Log(trait.name);
            }
        }
        
        Debug.Log(i + "traits Logged");
    }

    public void resetTraits()
    {
        // Resets tech tree before closing
        foreach (Trait trait in allTraits)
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
        cvb.waspCosm();
    }
}
