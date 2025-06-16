using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HostPopulationManager : MonoBehaviour
{
    // variables
    public Region[] regions;

    public GameObject counterObject;
    public HostPopulationCounter counter;

    public bool isCorrected = false;

    private double percent = 0.0;

    private void Start()
    {
        if (regions.Length < 1)
        {
            Debug.LogError("Please assign at least one Region in the Inspector.");
            return;
        }

        if (counterObject == null)
        {
            Debug.LogError("Host Population Counter must not be null.");
        }

        DistributeInsects();
        UpdateNewGlobalInsectCounts();

        StartCoroutine(DelayedCorrectMaxCount());
    }

    private void Update()
    {
        if (isCorrected)
            UpdateDeclineInsectCounts();
    }
    
    private IEnumerator DelayedCorrectMaxCount()
    {
        yield return new WaitForSeconds(0.5f);
        CorrectMaxCount();
    }

    // set max host in the beginning of the game to the total amount distributed
    public void CorrectMaxCount()
    {
        UpdateNewGlobalInsectCounts();
        // has to be in here because of weird race condition
        GameManager.instance.maxHostCount = GameManager.instance.currentHostCount;
        isCorrected = true;
    }

    /*
    public void CorrectInsectCounts()
    {
        Debug.Log("Correcting insect counts");
        // ensure it matches maxHostCount
        if (GameManager.instance.currentHostCount != GameManager.instance.maxHostCount)
        {
            Debug.LogWarning($"Host count mismatch: {GameManager.instance.currentHostCount}, correcting to {GameManager.instance.maxHostCount}.");

            int difference = GameManager.instance.maxHostCount - GameManager.instance.currentHostCount;

            Debug.Log("difference: " + difference );

            // adjust the last region to correct the difference
            Region lastRegion = regions[regions.Length - 1];
            if (difference > 0)
            {
                // add missing insects to the last region
                lastRegion.aphids += difference;
            }
            else
            {
                // remove excess insects from the last region
                int excess = -difference;
                if (lastRegion.aphids >= excess) lastRegion.aphids -= excess;
                else if (lastRegion.beetles >= excess) lastRegion.beetles -= excess;
                else lastRegion.caterpillars -= excess;
            }

            // recalculate totals
            GameManager.instance.aphidCount = 0;
            GameManager.instance.beetleCount = 0;
            GameManager.instance.caterCount = 0;
            foreach (Region region in regions)
            {
                GameManager.instance.aphidCount += region.aphids;
                GameManager.instance.beetleCount += region.beetles;
                GameManager.instance.caterCount += region.caterpillars;
            }
            GameManager.instance.currentHostCount = GameManager.instance.aphidCount + GameManager.instance.beetleCount + GameManager.instance.caterCount;
        }
    }
    */

    void DistributeInsects()
    {
        Debug.Log("distributing insects");
        int remainingInsects = GameManager.instance.maxHostCount;
        int[] regionTotals = new int[regions.Length];

        for (int i = 0; i < regions.Length; i++)
        {
            int maxInsectsForThisRegion = regions[i].maxInsectsPerRegion;
            regionTotals[i] = Random.Range(maxInsectsForThisRegion / 2, Mathf.Min(maxInsectsForThisRegion, remainingInsects + 1));

            remainingInsects -= regionTotals[i];
            remainingInsects = Mathf.Max(0, remainingInsects);// - regionTotals[i]);
        }

        Debug.Log("Remaining insects: " +  remainingInsects);

        int lastIndex = regions.Length - 1;
        regionTotals[lastIndex] = Mathf.Min(regionTotals[lastIndex] + remainingInsects, regions[lastIndex].maxInsectsPerRegion);
        remainingInsects -= (regionTotals[lastIndex] - regions[lastIndex].maxInsectsPerRegion);

        int totalAssigned = 0;
        for (int i = 0; i < regions.Length; i++) totalAssigned += regionTotals[i];

        int adjustment = GameManager.instance.maxHostCount - totalAssigned;
        for (int i = 0; i < regions.Length && adjustment != 0; i++)
        {
            int spaceAvailable = regions[i].maxInsectsPerRegion - regionTotals[i];
            int adjustmentAmount = Mathf.Min(spaceAvailable, adjustment);
            regionTotals[i] += adjustmentAmount;
            adjustment -= adjustmentAmount;
        }
        
        for (int i = 0; i < regions.Length; i++)
        {
            regions[i].DistributeInsects(regionTotals[i]);
        }
    }

    // will need to call this type of function in an update function
    void UpdateNewGlobalInsectCounts()
    {
        // reset each to 0
        GameManager.instance.aphidCount = 0;
        GameManager.instance.beetleCount = 0;
        GameManager.instance.caterCount = 0;

        foreach (Region region in regions)
        {
            //Debug.Log($"Region {region.name} host counts: {region.aphids}, {region.beetles}, {region.caterpillars}, total: {region.aphids+region.beetles+region.caterpillars}");
            // add all the counts to their respective counts
            GameManager.instance.aphidCount += region.aphids;
            GameManager.instance.beetleCount += region.beetles;
            GameManager.instance.caterCount += region.caterpillars;
        }

        GameManager.instance.currentHostCount = GameManager.instance.aphidCount + GameManager.instance.beetleCount + GameManager.instance.caterCount;
        //Debug.Log("Current host count: " + GameManager.instance.currentHostCount);
    }

    void UpdateDeclineInsectCounts()
    {
        float elapsedTime = GlobalTimer.Instance.timeElapsed;

        if (GameManager.instance.currentHostCount > 0)
        {
            UpdateNewGlobalInsectCounts();
            //GameManager.instance.currentHostCount = GameManager.instance.aphidCount + GameManager.instance.beetleCount + GameManager.instance.caterCount;
            //Debug.Log("Current host count (in UpdateDecline): " + GameManager.instance.currentHostCount);

            percent = ((double)GameManager.instance.currentHostCount / GameManager.instance.maxHostCount) * 100;
            counter.UpdateTextValue(percent.ToString("n2") + "%");
            counter.UpdateFillValue();
        }

        //if (GameManager.instance.currentHostCount > 70000)
        //{
        //    GameManager.instance.currentHostCount = 70000;
        //}
    }
}
