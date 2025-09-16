using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntroAndTutorialHandler : MonoBehaviour
{
    public static IntroAndTutorialHandler instance;
    
    [SerializeField]
    private GameObject[] minigamePopupRegions;
    
    [SerializeField]
    private GameObject[] minigamePopupHighlightRegions;
    
    [SerializeField]
    private GameObject minigameTutorial;
    
    [SerializeField]
    private GameObject openWDLTutorial;

    [SerializeField]
    private GameObject wdlIntro;

    [SerializeField]
    private GameObject worldMapRegionInfoTutorial;

    [SerializeField]
    private GameObject worldMapVariantTrackerTutorial;
    
    [SerializeField]
    private GameObject scrollViewHighlight;
    
    [SerializeField]
    private GameObject worldMapTimeTrackerTutorial;
    
    [SerializeField]
    private GameObject worldMapEndTutorial;

    [SerializeField]
    private GameObject worldMapReleaseWaspTutorial;

    [SerializeField]
    private Button releaseWasp;

    [SerializeField]
    private Button closeWDLButton;
    [SerializeField]
    private Button exitRegionInfoBox;

    [SerializeField]
    private GameObject scrollViewFollowHighlight;
    
    private int activeRegion = -1;

    private void Awake()
    {
        instance = this;
    }
    
    public void ContinueWorldMapTutorial()
    {
        if (worldMapRegionInfoTutorial.activeSelf)
        {
            worldMapVariantTrackerTutorial.SetActive(true);
            worldMapRegionInfoTutorial.SetActive(false);
            //releaseWasp.interactable = false;
        }
    }
    
    public void Update()
    {
    	
    	if (minigamePopupRegions.Length != minigamePopupHighlightRegions.Length)
            return;
    	    
        for (int i = 0; i < minigamePopupRegions.Length; i++)
        {
            if (minigamePopupRegions[i].activeSelf)
            {
            	GlobalTimer.Instance.isPaused = true;
            
                worldMapVariantTrackerTutorial.SetActive(false);
            	worldMapTimeTrackerTutorial.SetActive(false);
            	worldMapEndTutorial.SetActive(false);
            	scrollViewHighlight.SetActive(false);
            	
            	minigamePopupHighlightRegions[i].SetActive(true);
            	minigameTutorial.SetActive(true);
            	activeRegion = i;
            }
            else
            {
                // if active region gets deactivated
                if (i == activeRegion)
                {
                    minigameTutorial.SetActive(false);
                    minigamePopupHighlightRegions[i].SetActive(false);
            	    activeRegion = -1;
            	    
            	    this.gameObject.SetActive(false);
                }
            }
        }
    }

    public void WDLTutorial()
    {
        if (openWDLTutorial.activeSelf)
        {
            openWDLTutorial.SetActive(false);
            wdlIntro.SetActive(true);
            GameManager.instance.DisableMainGameInteractables();
            releaseWasp.interactable = false;
            closeWDLButton.interactable = false;
        }
    }

    public void RegionInfoTutorial()
    {
        worldMapReleaseWaspTutorial.SetActive(false);
        worldMapRegionInfoTutorial.SetActive(true);
    }

    public bool CheckRegionReleaseWaspTutorialOn()
    {
        return worldMapReleaseWaspTutorial.activeSelf;
    }

    public void ReleaseWaspButtonActive() => releaseWasp.interactable = true;

    public void ExitRegionInfoBoxInActive() => exitRegionInfoBox.interactable = false;

    public void FollowVariantInfoBox()
    {
        RectTransform rectTransform = scrollViewFollowHighlight.GetComponent<RectTransform>();
        scrollViewFollowHighlight.SetActive(true);
        scrollViewFollowHighlight.transform.SetParent(GameObject.Find("VariantInfoWrapper(Clone)").transform);
        Vector3 localScale = rectTransform.localScale;
        localScale.x = 100;
        localScale.y = 131;
        rectTransform.localScale = localScale;
        rectTransform.anchoredPosition = new Vector2(0, -1.4f);
    }
}
