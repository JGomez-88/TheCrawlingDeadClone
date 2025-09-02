using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RegionInfoBox : MonoBehaviour
{
    [SerializeField] private GameObject regionInfo;
    [SerializeField] private GameObject regionInfoBox;
    [SerializeField] private Button releaseVariantButton;
    [SerializeField] private Button exitInfoButton;
    [SerializeField] private TextMeshProUGUI regionInfoMesh;
    [SerializeField] private VariantManager variantManager;
    [SerializeField] public List<Region> regions;
    [SerializeField] private Image regionPreview;
    public Sprite mountainPreview;
    public Sprite fieldPreview;
    public Sprite desertPreview;
    public Sprite forestPreview;

    private Region selectedRegion;
    private Color[] particleColors = {Color.yellow, Color.magenta, Color.cyan, Color.green, Color.white, Color.red, Color.blue};

    private void Start()
    {
        exitInfoButton.onClick.AddListener(ExitRegion);
        releaseVariantButton.onClick.AddListener(ReleaseVariant);
    }

    private void Update()
    {
        if (regionInfo.activeSelf == true)
        {
            PopulateRegionInfo();

            if (GameManager.instance.needsToReleaseVariant)
            {
                // make the button active if the region box is active and the player needs to release the variant
                releaseVariantButton.gameObject.SetActive(true);
            }
            else if (!GameManager.instance.needsToReleaseVariant)
            {
                // otherwise make the release button not active
                releaseVariantButton.gameObject.SetActive(false);
            }
        }
    }

    // select the region (parameter is the region that was selected)
    public void SelectRegion(Region region)
    {
        selectedRegion = region;

        // if not already active, set the region info to active
        if (!regionInfo.gameObject.activeSelf) {
            regionInfo.SetActive(true);
        }
    }

    // populate and update the region info box text with all the correct currently selected region info
    private void PopulateRegionInfo()
    {
        int totalHosts = selectedRegion.aphids + selectedRegion.beetles + selectedRegion.caterpillars;
        regionInfoMesh.text = $"{selectedRegion.regionName}\r\n" +
                              $"Region type: {selectedRegion.regionType}\r\n" +
                              $"Total host count: {totalHosts}\r\n" +
                              $"Aphids: {selectedRegion.aphids}/{selectedRegion.startingAphids}\r\n" +
                              $"Caterpillars: {selectedRegion.caterpillars}/{selectedRegion.startingCaterpillars}\r\n" +
                              $"Beetles: {selectedRegion.beetles}/{selectedRegion.startingBeetles}";
        
        switch (selectedRegion.regionType)
        {
            case "Mountain":
                regionPreview.sprite = mountainPreview;
                return;
            case "Forest":
                regionPreview.sprite = forestPreview;
                return;
            case "Field":
                regionPreview.sprite = fieldPreview;
                return;
            case "Desert":
                regionPreview.sprite = desertPreview;
                return;
            default:
                // default to a field
                regionPreview.sprite = fieldPreview;
                return;

        }
    }

    // when the player clicks on the exit button
    public void ExitRegion()
    {
        regionInfoBox.SetActive(false);
    }
    
    // release a variant into the selected region
    public void ReleaseVariant()
    {
        // get the last made variant and initialize that index spot to 1 since there is 1 wasp of that variant inside the region now
        selectedRegion.regionVariantCounts[variantManager.variants.Count - 1] = variantManager.variants[variantManager.variants.Count-1].population;
        variantManager.variants[variantManager.variants.Count - 1].currentOccupiedRegion.Add(selectedRegion);
        selectedRegion.variantsInRegion.Add(variantManager.variants[variantManager.variants.Count - 1]);
        variantManager.variants[variantManager.variants.Count - 1].timeReleased = GlobalTimer.Instance.timeElapsed;

        // creates particle in each region
        for(int i=0; i<regions.Count; i++)
        {
            int colorIndex = (variantManager.variants.Count - 1) % particleColors.Length;
            regions[i].CreateParticle(particleColors[colorIndex], 0f);
        }
        
        // allow user actions again and close region info
        GameManager.instance.needsToReleaseVariant = false;
        //if (!MiniGameHandler.instance.MiniGameTriggerCheck)
        GlobalTimer.Instance.SetPause(false);
        regionInfoBox.SetActive(false);

        // add variant into the scroll view
        //variantManager.AddVariantToScrollView();
    }

    public void LoadVariant(int i , int loc , Region select)
    {
        // get the last made variant and initialize that index spot to 1 since there is 1 wasp of that variant inside the region now
        select.regionVariantCounts[i] = SaveData.current.prof.wasps[i].location[loc];//variantManager.variants[i].population;
        variantManager.variants[i].currentOccupiedRegion.Add(selectedRegion);
        select.variantsInRegion.Add(variantManager.variants[i]);
        variantManager.variants[i].timeReleased = GlobalTimer.Instance.timeElapsed;

        //Debug.Log("gttttttttttttttttt");

        // creates particle in each region
        for (i = 0; i < regions.Count; i++)
        {
            int colorIndex = (i) % particleColors.Length;
            regions[i].CreateParticle(particleColors[colorIndex], 0f);
        }

        // allow user actions again and close region info
        GameManager.instance.needsToReleaseVariant = false;
        //if (!MiniGameHandler.instance.MiniGameTriggerCheck)
        GlobalTimer.Instance.SetPause(false);
        regionInfoBox.SetActive(false);

        // add variant into the scroll view
        //variantManager.AddVariantToScrollView();
    }


}
