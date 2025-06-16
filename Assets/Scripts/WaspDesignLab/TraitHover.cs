using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class TraitHover : MonoBehaviour
{
    public GameObject tooltipBox;
    public string traitName;
    public string traitDescription;
    public int traitPrice;
    private Trait parentTrait;
    public LabEfficiencyBar bars;

    private void Start()
    {
        parentTrait = GetComponentInParent<Trait>();
        tooltipBox.SetActive(false);
    }

    private void OnMouseEnter()
    {
        tooltipBox.SetActive(true); // Show the tooltip
        UpdateTooltip();
        if(parentTrait.status != TraitStatus.Purchased)
        {
            bars.SetFillPreviewValues(parentTrait.aphidEff, parentTrait.caterpillarEff, parentTrait.beetleEff);
        }
    }

    private void OnMouseExit()
    {
        tooltipBox.SetActive(false); // Hide the tooltip
        bars.SetFillPreviewValues(0f, 0f, 0f);
    }

    private void OnMouseDown()
    {
        int res = parentTrait.purchaseTrait();
        if(res == 1)// If purchase is successful, add to bars
        {
            bars.SetFillValues(parentTrait.aphidEff, parentTrait.caterpillarEff, parentTrait.beetleEff);
        }
        else if(res == 2)// If trait was refunded, subtract from bars
        {
            bars.SubtractFillValues(parentTrait.aphidEff, parentTrait.caterpillarEff, parentTrait.beetleEff);
        }
        else if(res == 3)// If trait can't be sold due to subsequent traits being unlocked
        {
            foreach (Trait trait in parentTrait.unlocks)
            {
                if (trait.status == TraitStatus.Purchased)
                {
                    StartCoroutine(BlinkRoutine(trait.outline));
                }
            }
        }
    }

    // Update the tooltip with relevant data
    private void UpdateTooltip()
    {
        TextMeshProUGUI[] textFields = tooltipBox.GetComponentsInChildren<TextMeshProUGUI>();
        textFields[0].text = $"{traitName}";
        textFields[1].text = $"Cost: {traitPrice}";
        textFields[2].text = $"{traitDescription}";
    }

    public System.Collections.IEnumerator BlinkRoutine(GameObject obj)
    {
        float elapsedTime = 0f;
        float blinkDuration = 0.45f;
        obj.SetActive(true);

        while (elapsedTime < blinkDuration)
        {
            elapsedTime += Time.deltaTime;
            if(elapsedTime >= 0.25f)
            {
                obj.SetActive(true);
            }
            else if(elapsedTime >= 0.20f)
            {
                obj.SetActive(false);
            }
            yield return null;
        }
        obj.SetActive(false);
    }
}
