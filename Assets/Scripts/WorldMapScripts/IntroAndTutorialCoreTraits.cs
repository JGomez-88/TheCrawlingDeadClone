using UnityEngine;

public class IntroAndTutorialCoreTraits : MonoBehaviour
{
    [SerializeField] private CreateVariantButton cvb;
    [SerializeField] private GameObject currentTutorialPhase;
    [SerializeField] private GameObject nextTutorialPhase;

    void Update()
    {
        if (cvb.AreRequiredTraitsPurchased())
        {
            nextTutorialPhase.SetActive(true);
            currentTutorialPhase.SetActive(false);
        }
    }
}