using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Region : MonoBehaviour
{
    // variables
    [Header("Region Info")]
    public string regionName;
    public int regionId = 0;
    public string regionType = "Default Type";
    // this int array holds the counts for each variant contained in this region, used for decreasing hosts
    public int[] regionVariantCounts = new int[100];
    private int[,] waspEggs = new int[100, 10];
    private int waspEggsLastIndex = 0;
    public List<Region> neighboringRegions;
    public List<Variant> variantsInRegion = new List<Variant>();

    [Header("Hosts")]
    public int maxInsectsPerRegion;
    public int aphids;
    public int beetles;
    public int caterpillars;
    public int startingAphids;
    public int startingBeetles;
    public int startingCaterpillars;
    public int startingHosts;
    [SerializeField] private int minAphids;
    [SerializeField] private int minBeetles;
    [SerializeField] private int minCaterpillars;
    [SerializeField] private int maxAphids;
    [SerializeField] private int maxBeetles;
    [SerializeField] private int maxCaterpillars;

    [Header("Hover Color")]
    [SerializeField] private Color hoverColor = new Color(0.9f, 0.9f, 0.9f, 1f);
    [SerializeField] private float darkenDuration = 0.3f; // transition duration

    [Header("Other")]
    public GameObject tooltipBox;
    public Image regionImage;
    public TextMeshProUGUI textMesh;
    public RegionInfoBox regionInfoBox;
    public Button regionButton;

    public int populationThreshold = 300; // need at least this much before the variant can spread to another region
    private float lastDeclineTime = 0f;
    public float spreadRate = 0f;// How likely it is for a wasp to travel to this region from 0-1.00

    public List<GameObject> particlePrefabs;
    private List<ParticleSystem> psInstance = new List<ParticleSystem>();
    private Camera canvasCamera;
    private Canvas canvas;
    private RectTransform tooltipRect;

    private VariantManager variantManager;
    private float lastCallTime = 5.0f;//BleedVariant cooldown
    private float callInterval = 3.0f;//BleedVariant interval
    private float daysUntilBirths = 10f;//Days until new wasps are born
    private float daysUntilDeaths = 18f;//Days until wasps begin to die of old age
    private float baseEfficiencyMultiplier = 0.2f;//Directly adjusts how significant efficiency ratings are. 0 = no wasp kills, 0.5> = many wasp kills
    private Color normalColor = Color.white;
    // private float transitionSpeed = 0.1f;
    private Color targetColor;
    private Color savedColor;
    private Color originalColor;

    public Outline outline;
    public bool isBeingHighlighted = false;
    public TextMeshProUGUI waspPopulationInRegion;
    private Coroutine outlineCoroutine;
    private Coroutine tooltipCoroutine;
    private float tooltipDelay = 0.2f;
    private PlayerControls controls;
    public RectTransform regionRect;

    public float transitionDuration = 10f; // Duration for global transitionz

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
            regionRect,
            pos,
            Camera.main
        );
    }

    private void Start()
    {
        tooltipBox.SetActive(false);
        outline = GetComponent<Outline>();
        textMesh = tooltipBox.GetComponentInChildren<TextMeshProUGUI>();
        tooltipRect = tooltipBox.GetComponent<RectTransform>();
        canvas = GameObject.Find("WorldMap").GetComponent<Canvas>();
        canvasCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        regionImage = GetComponent<Image>();
        regionButton = GetComponent<Button>();
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();

        if (regionInfoBox == null)
        {
            Debug.LogError("Assign the region info box!");
        }

        DistributeInsects(GameManager.instance.maxHostCount);

        // save the starting insect counts
        startingAphids = aphids;
        startingBeetles = beetles;
        startingCaterpillars = caterpillars;

        startingHosts = startingAphids + startingBeetles + startingCaterpillars;

        // save original image colors and set all region colors to red starting out
        originalColor = regionImage.color;
        regionImage.color = Color.red;

        Invoke("UpdateRegionColor", 0.3f);

        // Difficulty settings adjustments
        if (GlobalSettings.difficulty == GameDifficulty.Easy)
        {
            baseEfficiencyMultiplier = 0.5f;
        }
        else if (GlobalSettings.difficulty == GameDifficulty.Hard)
        {
            baseEfficiencyMultiplier = 0.133f;
        }
        else // Normal difficulty
        {
            baseEfficiencyMultiplier = 0.2f;
        }
    }

    private void Update()
    {
        DecreaseHosts();
        HandleTooltip();

        UpdateRegionColor();

        // Calls BleedVariant() every 3s after a 10s cooldown
        if (GlobalTimer.Instance.timeElapsed - lastCallTime >= callInterval)
        {
            lastCallTime = GlobalTimer.Instance.timeElapsed;
            BleedVariant();
        }
        // Updates particle emmission rate and speed
        for (int i = 0; i < psInstance.Count; i++)
        {
            var e = psInstance[i].emission;
            e.rateOverTime = regionVariantCounts[i] / 10;//Emmision rate based on wasp[i] population in region

            var main = psInstance[i].main;
            if (GlobalTimer.Instance.isPaused)
            {
                main.simulationSpeed = 0f;
            }
            else
            {
                main.simulationSpeed = GlobalTimer.Instance.mult / 2;
            }
        }
    }

    // Continuously sends a random small percentage of wasps to neighbor regions depending on spreadChance
    public void BleedVariant()
    {
        // Bleeds some wasps in region to neighbor regions
        foreach (Variant variant in variantsInRegion)//For every variant in region, use variant.variantId instead of i
        {
            for (int i = 0; i < neighboringRegions.Count; i++)//For every neighbor region
            {
                // chanceToSpread generates numbers between (0.2 - 0.7)
                float chanceToSpread = ((spreadRate + neighboringRegions[i].spreadRate) / 2f);
                if (Random.Range(0.0f, 1.0f) < chanceToSpread && regionVariantCounts[variant.variantID] > populationThreshold)//Random chance to spread based on avg spread rate of both regions involved.
                {
                    int movingWasps = (int)System.Math.Floor(regionVariantCounts[variant.variantID] * 0.015f);//Size of wasp group moving to one neighbor region
                    neighboringRegions[i].regionVariantCounts[variant.variantID] += movingWasps; //Adds wasps to neighbor region

                    if (!neighboringRegions[i].variantsInRegion.Contains(variant))
                        neighboringRegions[i].variantsInRegion.Add(variant);

                    regionVariantCounts[variant.variantID] = System.Math.Max(0, regionVariantCounts[variant.variantID] - movingWasps);//Subtracts wasps from this region

                    // if the variant's occupied region does not contain the region the variant is moving to, add it to its occupied regions
                    if (!variantManager.variants[variant.variantID].currentOccupiedRegion.Contains(neighboringRegions[i]))
                    {
                        variantManager.variants[variant.variantID].currentOccupiedRegion.Add(neighboringRegions[i]);
                    }

                }
            }
        }
    }

    // Creates a particle for a wasp species in every region. Emmission rate represents current population
    public void CreateParticle(Color particleColor, float emissionRate)
    {
        // Get the position of the prefab in the scene
        Vector3 position = particlePrefabs[regionId - 1].transform.position;

        // Instantiate the prefab at its current position
        GameObject newParticle = Instantiate(particlePrefabs[regionId - 1], position, Quaternion.identity);
        newParticle.transform.SetParent(transform); // Attach to the region
        newParticle.transform.localPosition = position;
        Vector3 scale = new Vector3(0.27f, 0.27f, 0.27f);
        newParticle.transform.localScale = scale;

        // Stores particle in psInstance DB
        psInstance.Add(newParticle.GetComponent<ParticleSystem>());

        // Set particle colors and properties
        Debug.Log(variantManager.variants.Count - 1);
        var main = psInstance[variantManager.variants.Count - 1].main;
        main.startColor = particleColor;
        main.startLifetime = 5f;
        main.startSpeed = 1f;
        main.startSize = 0.18f;
        main.simulationSpeed = 0.5f;

        var collisionModule = psInstance[variantManager.variants.Count - 1].collision;
        collisionModule.radiusScale = 0.1f;

        // Set emission rate
        var emission = psInstance[variantManager.variants.Count - 1].emission;
        emission.rateOverTime = emissionRate;

        // Start the particle system
        psInstance[variantManager.variants.Count - 1].Play();
    }


    public void DestroyParticle()
    {
        int cnt  = psInstance.Count;
        for (int i = 0; i < cnt; i++)
        {
            Destroy(psInstance[i].gameObject);
        }

        psInstance.Clear();
        RemoveVariants();
    }

    public void RemoveVariants()
    {
        variantsInRegion.Clear();
    }

    // function decreases hosts based on the amount of variants and their current efficiency ratings against each host
    // also calculates wasp population change per day
    public void DecreaseHosts()
    {
        // calculates time since last decline
        float elapsedTime = GlobalTimer.Instance.timeElapsed;
        float adjustedInterval = 1f; // every 1 day

        // if enough time has passed since the last decline
        if (elapsedTime - lastDeclineTime >= adjustedInterval)
        {
            int variantPopChange = 0;
            int totalKills = 0;

            for (int i = 0; i < regionVariantCounts.Length; i++)
            {
                if (regionVariantCounts[i] > 0)//If wasps exist here
                {
                    Variant variant = variantManager.variants[i];

                    // Subtract hosts based on Eff ratings
                    float aphidK = variant.aphidEff * baseEfficiencyMultiplier * regionVariantCounts[i];
                    float caterpillarK = variant.caterpillarEff * baseEfficiencyMultiplier * regionVariantCounts[i];
                    float beetleK = variant.beetleEff * baseEfficiencyMultiplier * regionVariantCounts[i];

                    int aphidKills = (int)Mathf.Min(handleNumbersLessThanOne(aphidK), aphids);
                    int caterpillarKills = (int)Mathf.Min(handleNumbersLessThanOne(caterpillarK), caterpillars);
                    int beetleKills = (int)Mathf.Min(handleNumbersLessThanOne(beetleK), beetles);

                    aphids -= aphidKills;
                    caterpillars -= caterpillarKills;
                    beetles -= beetleKills;
                    // Debug.Log($"A:{aphidKills}, C:{caterpillarKills}, B:{beetleKills} Region {this.regionId}");
                    totalKills = aphidKills + caterpillarKills + beetleKills;

                    waspEggs[i, waspEggsLastIndex] = totalKills;//[i] = variantID, [j] = days looping from 0-9
                    waspEggsLastIndex = (waspEggsLastIndex + 1) % 10;

                    // Increase based on new wasps being born
                    if (GlobalTimer.Instance.timeElapsed - variant.timeReleased >= daysUntilBirths)
                    {
                        variantPopChange += waspEggs[i, waspEggsLastIndex];
                    }
                    // Decrease based on wasps dying of old age
                    if (GlobalTimer.Instance.timeElapsed - variant.timeReleased >= daysUntilDeaths)
                    {
                        variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.2f);
                    }
                    // Decrease based on starvation due to too many in one region
                    if (regionVariantCounts[i] > 6000)
                    {
                        variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.15f);
                    }
                    // Decrease more if flooding event is active
                    if (GameManager.instance.floodingSeverity != 0f)
                    {
                        if (GameManager.instance.floodingSeverity == 1f)//mild
                        {
                            if (variant.traits["HydroWings"] == true)
                            {
                                variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.04f);
                                Debug.Log("Mild,Hydro");
                            }
                            else
                            {
                                variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.1f);
                                Debug.Log("Mild,No Hydro");
                            }
                        }
                        else if (GameManager.instance.floodingSeverity == 2f)//moderate
                        {
                            if (variant.traits["HydroWings"] == true)
                            {
                                variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.07f);
                                Debug.Log("Mod,Hydro");
                            }
                            else
                            {
                                variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.175f);
                                Debug.Log("Mod,No Hydro");
                            }
                        }
                        else if (GameManager.instance.floodingSeverity == 3f)//severe
                        {
                            if (variant.traits["HydroWings"] == true)
                            {
                                variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.1f);
                                Debug.Log("Severe,Hydro");
                            }
                            else
                            {
                                variantPopChange = variantPopChange - (int)(regionVariantCounts[i] * 0.25f);
                                Debug.Log("Severe, No Hydro");
                            }
                        }
                    }
                    variantPopChange += Random.Range(1, 4) * -1;//Constant decrease by 1-3 (Predators)

                    if (regionVariantCounts[i] + variantPopChange < 0) // prevents negative numbers
                    {
                        variantPopChange = regionVariantCounts[i] * -1;
                    }
                    variant.population += variantPopChange;
                    regionVariantCounts[i] += variantPopChange;

                    // if all variants are gone from a region, remove it from the currently occupied regions in the variant
                    if (regionVariantCounts[i] <= 0)
                    {
                        variant.currentOccupiedRegion.Remove(this);
                    }
                    // Debug.Log($"popChange: {variantPopChange}");

                    //Debug.Log(regionVariantCounts[i]);
                }
            }

            GameManager.instance.currentHostCount -= totalKills;

            GameManager.instance.genomePoints += (int)(totalKills * GameManager.instance.genomePointsMult);

            lastDeclineTime = elapsedTime;
        }
    }



    // Save Wasp Data change region
    public void SaveWaspCounts()
    {
        for (int i = 0; i < 100; i++)
        {
            if (regionVariantCounts[i] > 0 && i < SaveData.current.prof.wasps.Count)
            {
                Debug.Log(i);
                SaveData.current.prof.wasps[i].location[regionId - 1] = regionVariantCounts[i];
            }
        }
    }


    public void UnloadWaspCounts()
    {
        for (int i = 0; i < 100; i++)
        {
            regionVariantCounts[i] = 0;
        }
    }

    // Save Host count data in region
    public void SaveHostCounts()
    {
        SaveData.current.prof.region[regionId - 1].aphidCount = aphids;
        SaveData.current.prof.region[regionId - 1].beetleCount = beetles;
        SaveData.current.prof.region[regionId - 1].caterCount = caterpillars;
    }

    // Load in save data host counts
    public void LoadHostCounts()
    {
        aphids = SaveData.current.prof.region[regionId - 1].aphidCount;
        beetles = SaveData.current.prof.region[regionId - 1].beetleCount;
        caterpillars = SaveData.current.prof.region[regionId - 1].caterCount;
    }



    // Helper function that removes wasted decimal places for lower populations of wasps
    private float handleNumbersLessThanOne(float num)
    {
        if (num >= 1f) return num;

        // Ex: If num is .6, there is a 60% chance that the wasps will kill one host on that day
        if (Random.Range(0f, 1f) < num)
        {
            num = 1f;
        }
        return num;
    }

    private void OnMouseOver()
    {
    	if (GameManager.instance.menuOverlay) return;
    	
        if (GameManager.instance.isEventTriggered) return;

        if (!GameManager.instance.needsToReleaseVariant)
        {
            // Start tooltip delay
            if (tooltipCoroutine == null)
            {
                tooltipCoroutine = StartCoroutine(ShowTooltipAfterDelay());
            }
        }

        regionImage.transform.SetSiblingIndex(regionImage.transform.parent.childCount - 1);

        if (outlineCoroutine != null) StopCoroutine(outlineCoroutine);
        outlineCoroutine = StartCoroutine(HighlightOutline(true));
    }


    private IEnumerator HighlightOutline(bool fadeIn)
    {
        float elapsedTime = 0f;
        Color startColor = outline.effectColor;
        Color endColor = fadeIn ? new Color(startColor.r, startColor.g, startColor.b, 1f) : new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsedTime < darkenDuration)
        {
            elapsedTime += Time.deltaTime;
            float lerpValue = elapsedTime / darkenDuration;

            outline.effectColor = Color.Lerp(startColor, endColor, lerpValue);

            yield return null;
        }

        outline.effectColor = endColor;
    }

    private void UpdateRegionColor()
    {
        if (isBeingHighlighted) return;

        float ratio = (aphids + beetles + caterpillars + 1.0f) / startingHosts;

        targetColor = Color.Lerp(Color.red, originalColor, 1 - ratio);

        regionImage.color = targetColor;
    }

    private void OnMouseExit()
    {
        tooltipBox.SetActive(false);

        if (tooltipCoroutine != null)
        {
            StopCoroutine(tooltipCoroutine);
            tooltipCoroutine = null;
        }

        if (outlineCoroutine != null) StopCoroutine(outlineCoroutine);
        outlineCoroutine = StartCoroutine(HighlightOutline(false));
    }


    private void OnMouseDownd()
    {
    	if (GameManager.instance.menuOverlay) return;
    
        if (GameManager.instance.isEventTriggered) return;

        regionInfoBox.gameObject.SetActive(true);
        regionInfoBox.SelectRegion(this);
        if (GameManager.instance.tutorialModeOn && IntroAndTutorialHandler.instance.CheckRegionReleaseWaspTutorialOn())
        {
            IntroAndTutorialHandler.instance.RegionInfoTutorial();
            IntroAndTutorialHandler.instance.ReleaseWaspButtonActive();
            IntroAndTutorialHandler.instance.ExitRegionInfoBoxInActive();
            IntroAndTutorialHandler.instance.FollowVariantInfoBox();
        }
    }

    private void UpdateInsectDisplay()
    {
        if (textMesh != null)
            textMesh.text = $"Aphids: {aphids}\nCaterpillars: {caterpillars}\nBeetles: {beetles}";
    }

    public void DistributeInsects(int totalInsects)
    {
        int bufferTotal = minAphids + minBeetles + minCaterpillars;

        if (totalInsects < bufferTotal)
        {
            totalInsects = bufferTotal;
        }

        // set minimum required insects first
        aphids = minAphids;
        beetles = minBeetles;
        caterpillars = minCaterpillars;

        int remainingInsects = totalInsects - bufferTotal;

        // calculate available space before reaching max
        int maxAdditionalAphids = maxAphids - aphids;
        int maxAdditionalBeetles = maxBeetles - beetles;
        int maxAdditionalCaterpillars = maxCaterpillars - caterpillars;

        int totalSpace = maxAdditionalAphids + maxAdditionalBeetles + maxAdditionalCaterpillars;

        // keep under max limit per region
        if (totalInsects > maxInsectsPerRegion)
        {
            totalInsects = maxInsectsPerRegion;
            remainingInsects = totalInsects - bufferTotal;
        }

        while (remainingInsects > 0 && totalSpace > 0)
        {
            // random chance to reduce insects to make it look more random
            if (Random.value < 0.15f)
            {
                remainingInsects--;
                continue;
            }

            // distribute based on available space
            float aphidRatio = maxAdditionalAphids / (float)totalSpace;
            float beetleRatio = maxAdditionalBeetles / (float)totalSpace;
            float caterpillarRatio = maxAdditionalCaterpillars / (float)totalSpace;

            float roll = Random.value;

            if (roll < aphidRatio && maxAdditionalAphids > 0)
            {
                aphids++;
                maxAdditionalAphids--;
            }
            else if (roll < aphidRatio + beetleRatio && maxAdditionalBeetles > 0)
            {
                beetles++;
                maxAdditionalBeetles--;
            }
            else if (maxAdditionalCaterpillars > 0)
            {
                caterpillars++;
                maxAdditionalCaterpillars--;
            }

            remainingInsects--;
            totalSpace = maxAdditionalAphids + maxAdditionalBeetles + maxAdditionalCaterpillars;
        }

        // ensure we still respect maxInsectsPerRegion
        int totalInsectsFinal = aphids + beetles + caterpillars;
        if (totalInsectsFinal > maxInsectsPerRegion)
        {
            int overflow = totalInsectsFinal - maxInsectsPerRegion;

            // reduce proportionally
            float aphidShare = (float)aphids / totalInsectsFinal;
            float beetleShare = (float)beetles / totalInsectsFinal;
            float caterpillarShare = (float)caterpillars / totalInsectsFinal;

            aphids -= Mathf.RoundToInt(overflow * aphidShare);
            beetles -= Mathf.RoundToInt(overflow * beetleShare);
            caterpillars -= Mathf.RoundToInt(overflow * caterpillarShare);
        }

        // update the UI display
        UpdateInsectDisplay();
    }

    public void HandleTooltip()
    {
        if (!tooltipBox.activeSelf) return;

        Vector2 screenPosition;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
        }
        else if (Mouse.current != null)
        {
            screenPosition = Mouse.current.position.ReadValue();
        }
        else
        {
            return; 
        }

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvas.GetComponent<RectTransform>(),
            screenPosition,
            canvasCamera,
            out Vector3 worldPosition))
        {
            Vector3 offset = new Vector3(1.5f, -1f, 0f); 
            tooltipRect.position = worldPosition + offset;
        }
    }
    private IEnumerator ShowTooltipAfterDelay()
    {
        yield return new WaitForSeconds(tooltipDelay);

        tooltipBox.SetActive(true);
        UpdateInsectDisplay();
        tooltipCoroutine = null;
    }

}

