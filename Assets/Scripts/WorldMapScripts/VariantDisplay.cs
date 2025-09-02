using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Runtime.CompilerServices;
using System.Linq;

public class VariantDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Variant variant;
    public VariantManager variantManager;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI popText;
    public EfficiencyBar aphidBar;
    public EfficiencyBar beetleBar;
    public EfficiencyBar caterpillarBar;

    public int variantNum;
    public int variantPop;

    public float dimAmount = 0.8f;
    public int visibleVariantThreshold;
    public GameObject scrollViewContent;
    private static Variant activeHoveredVariant = null; // Variant that is currently being hovered over

    private bool isDestroying = false;
    private HostPopulationManager hostPopulationManager;

    private bool pointerEntered = false;

    private Dictionary<Region, Color> colorList = new Dictionary<Region, Color>(); // to save each region's previous color
    private HashSet<Region> regionsToDim = new HashSet<Region>();  // To store regions that need dimming
    private Color[] particleColors = {Color.yellow, Color.magenta, Color.cyan, Color.green, Color.white, Color.red, Color.blue};
    private Image triangle;
    private int currentWaspPop;


    private void Awake()
    {
        nameText = transform.Find("WaspEfficiencyBars/VariantName").GetComponent<TextMeshProUGUI>();
        popText = transform.Find("WaspEfficiencyBars/VariantPopulation").GetComponent<TextMeshProUGUI>();
        aphidBar = transform.Find("WaspEfficiencyBars/Aphids").GetComponent<EfficiencyBar>();
        beetleBar = transform.Find("WaspEfficiencyBars/Beetles").GetComponent<EfficiencyBar>();
        caterpillarBar = transform.Find("WaspEfficiencyBars/Caterpillars").GetComponent<EfficiencyBar>();
        triangle = transform.Find("ColoredTriangle").GetComponent<Image>();
    }

    private void Start()
    {
        visibleVariantThreshold = 1;
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();
        hostPopulationManager = GameObject.Find("HostManager").GetComponent<HostPopulationManager>();
        scrollViewContent = GameObject.Find("VariantTrackerContent").gameObject;
    }

    public void SetVariantData(Variant variant, int variantNum)
    {
        variantManager = GameObject.Find("VariantManager").GetComponent<VariantManager>();
        this.variant = variant;
        this.variantNum = variantNum;
        variantPop = variant.population;
        nameText.text = variantManager.variants[variantManager.variantID-1].title;
        popText.text = $"Pop: {variantPop}";
        aphidBar.variantNum = variantNum;
        beetleBar.variantNum = variantNum;
        caterpillarBar.variantNum = variantNum;
        aphidBar.efficiencyPercent = variant.aphidEff;
        beetleBar.efficiencyPercent = variant.beetleEff;
        caterpillarBar.efficiencyPercent = variant.caterpillarEff;

        //Update triangle matching particle color
        int colorIndex = (variantManager.variants.Count - 1) % particleColors.Length;
        triangle.color = particleColors[colorIndex];
    }

    private void Update()
    {
        currentWaspPop = variantManager.variants[variantNum - 1].population;
        popText.text = $"Wasp Pop: {currentWaspPop}";

        // Achievements
        if (currentWaspPop >= 6000)
            AchievementManager.Instance.UnlockAchievementByName("Dominant Swarm");
        if (scrollViewContent.transform.childCount > 9)
            AchievementManager.Instance.UnlockAchievementByName("Ultimate Swarm");

        if (!isDestroying && variant.population <= 0)
            {
                isDestroying = true;
                StartCoroutine(DestroyVariant(2f));
            }

        if (activeHoveredVariant == variant)
        {
            UpdateRegionTexts(variant);
        }
        if (pointerEntered)
        {
            HighlightRegions();
        }
        else
        {
            ResetRegions();
        }
    }

    private IEnumerator DestroyVariant(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetRegions();
        Destroy(gameObject.transform.parent.gameObject);
    }

    public void HighlightRegions()
    {
        foreach (Region region in variant.currentOccupiedRegion)
        {
            if (region == null) continue;
            if (region.regionVariantCounts[variant.variantID] >= visibleVariantThreshold)
            {
                Image regionImage = region.GetComponent<Image>();
                if (regionImage != null)
                {
                    if (!regionsToDim.Contains(region))
                    {
                        regionsToDim.Add(region);
                        colorList[region] = regionImage.color;
                        regionImage.color *= dimAmount;
                        region.isBeingHighlighted = true;
                        region.waspPopulationInRegion.gameObject.SetActive(true);
                    }
                }
            }
        }
    }

    public void ResetRegions()
    {
        foreach (Region region in regionsToDim)
        {
            //Region region = hostPopulationManager.regions[n-1];
            if (region == null) continue;

            Image regionImage = region.GetComponent<Image>();
            if (regionImage != null && colorList.ContainsKey(region))
            {
                regionImage.color = colorList[region];
                region.isBeingHighlighted = false;
                region.waspPopulationInRegion.gameObject.SetActive(false);
            }
        }
        regionsToDim.Clear();
    }

    void UpdateRegionTexts(Variant v)
    {
        foreach (Region region in v.currentOccupiedRegion)
        {
            if (region == null) continue;

            if (region.regionVariantCounts[v.variantID] >= visibleVariantThreshold)
            {
                region.waspPopulationInRegion.text = region.regionVariantCounts[v.variantID].ToString();
            }
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerEntered = true;
        activeHoveredVariant = variant;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerEntered = false;
        if (activeHoveredVariant == variant)
        activeHoveredVariant = null;
    }
    
}
