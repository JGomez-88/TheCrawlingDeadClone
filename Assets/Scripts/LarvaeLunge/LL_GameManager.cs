using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LL_GameManager : MonoBehaviour
{
    public GameObject LL_LarvaPrefab;
    public Transform LL_LarvaContainer;

    public int baseLarvaCount = 25;
    public float spawnAreaWidth = 512f;
    public float spawnAreaHeight = 512f;
    public float larvaScale = 1f;

    private List<LL_Larva> larvae = new List<LL_Larva>();

    void Start()
    {
        SpawnInitialLarvae();
    }

    public void SpawnInitialLarvae()
    {
        ClearLarvae(); // Clear any existing larvae
        for (int i = 0; i < baseLarvaCount; i++)
        {
            SpawnLarva();
        }
    }

    void SpawnLarva()
    {
        float xOffset = Random.Range(-spawnAreaWidth / 2, spawnAreaWidth / 2);
        float yOffset = Random.Range(-spawnAreaHeight / 2, spawnAreaHeight / 2);

        Vector3 position = LL_LarvaContainer.position + new Vector3(xOffset, yOffset, 0);

        GameObject larvaObject = Instantiate(LL_LarvaPrefab, position, Quaternion.identity, LL_LarvaContainer);
        larvaObject.transform.localScale = new Vector3(larvaScale, larvaScale, larvaScale);

        LL_Larva larva = larvaObject.GetComponent<LL_Larva>();
        larvae.Add(larva);
    }

    public void ClearLarvae()
    {
        foreach (LL_Larva larva in larvae)
        {
            if (larva != null)
            {
                Destroy(larva.gameObject);
            }
        }
        larvae.Clear();
    }
}
