using UnityEngine;

public class IntroAndTutorialCoreTraits : MonoBehaviour
{
    [SerializeField] private CreateVariantButton cvb;
    [SerializeField] private GameObject currentTutorialPhase;
    [SerializeField] private GameObject nextTutorialPhase;

    void OnEnable()
    {
        GameManager.instance.menuOverlay = true;
    }

    private void OnDisable()
    {
    	GameManager.instance.menuOverlay = false;
    }

    void Update()
    {
        if (cvb.AreRequiredTraitsPurchased())
        {
            nextTutorialPhase.SetActive(true);
            currentTutorialPhase.SetActive(false);
        }
    }
}
