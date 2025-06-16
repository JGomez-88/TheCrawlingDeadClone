using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntroAndTutorialHandler : MonoBehaviour
{
    public static IntroAndTutorialHandler instance;
    [SerializeField]
    private GameObject openWDLTutorial;

    [SerializeField]
    private GameObject wdlIntro;

    [SerializeField]
    private GameObject WorldMapRegionInfoTutorial;

    [SerializeField]
    private GameObject WorldMapTimeInfo;

    [SerializeField]
    private GameObject worldMapReleaseWaspTutorial;

    [SerializeField]
    private GameObject worldMapRegionInfoTutorial;

    [SerializeField]
    private Button releaseWasp;

    [SerializeField]
    private Button closeWDLButton;
    [SerializeField]
    private Button exitRegionInfoBox;

    [SerializeField]
    private GameObject scrollViewFollowHighlight;

    private void Awake()
    {
        instance = this;
    }
    public void ContinueWorldMapTutorial()
    {
        if (WorldMapRegionInfoTutorial.activeSelf)
        {
            WorldMapTimeInfo.SetActive(true);
            WorldMapRegionInfoTutorial.SetActive(false);
            //releaseWasp.interactable = false;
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
