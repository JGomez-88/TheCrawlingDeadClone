using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReleaseVariantsTip : MonoBehaviour
{
    [SerializeField] private GameObject releaseTip;

    private void Update()
    {
        
        // if the player needs to release their variant, show image
        if (GameManager.instance.needsToReleaseVariant)
        {
            releaseTip.SetActive(true);
        }
        else
        {
            releaseTip.SetActive(false);
        }
        
    }
}
